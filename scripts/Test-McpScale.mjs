import assert from "node:assert/strict";
import { execFileSync, spawn } from "node:child_process";
import { once } from "node:events";
import { cp, mkdtemp, readFile, realpath, rm, stat, utimes, writeFile } from "node:fs/promises";
import { tmpdir } from "node:os";
import { basename, dirname, join, resolve } from "node:path";
import { createInterface } from "node:readline";

const [dllPath, fixturePath] = process.argv.slice(2);
if (!dllPath || !fixturePath) throw Error("Usage: node scripts/Test-McpScale.mjs <Release MCP DLL> <seed 4202 fixture>");
const dll = resolve(dllPath);
const fixture = await realpath(fixturePath);
assert.equal(basename(dirname(fixture)), "content-lab");
assert.equal(basename(dirname(dirname(fixture))), ".artifacts");
const metadata = JSON.parse(await readFile(join(fixture, ".worldgov-fixture.json"), "utf8"));
assert.equal(metadata.seed, 4202);
assert.ok(["small", "medium", "large"].includes(metadata.profile));
const countryFolder = "countries/synthetic-fixture-qaa";
const incidentPath = join(countryFolder, "incidents/QAA-1400-003.json");
const detail = "metadata";
const deepOffset = metadata.incidents - 10;

async function withServer(root, staging, run) {
    const start = performance.now();
    const child = spawn("dotnet", [dll, "--root", root, "--draft-staging", staging], { stdio: ["pipe", "pipe", "inherit"], windowsHide: true });
    const exit = once(child, "close");
    const lines = createInterface({ input: child.stdout });
    const waiting = new Map();
    lines.on("line", line => {
        const reply = JSON.parse(line);
        waiting.get(reply.id)?.(reply, Buffer.byteLength(line) + 1);
    });
    lines.once("close", () => { for (const fail of waiting.values()) fail(null, 0); });
    let id = 0;
    const send = message => {
        const frame = JSON.stringify({ jsonrpc: "2.0", ...message }) + "\n";
        child.stdin.write(frame);
        return Buffer.byteLength(frame);
    };
    const call = (method, params) => new Promise((resolve, reject) => {
        const sequence = ++id;
        const started = performance.now();
        const label = `${params?.name || method} (request ${sequence})`;
        const timeout = setTimeout(() => {
            reject(Error(`MCP did not respond to ${label} within 60 seconds`));
            child.kill();
        }, 60_000);
        waiting.set(sequence, (response, responseBytes) => {
            clearTimeout(timeout);
            waiting.delete(sequence);
            if (!response) reject(Error(`MCP closed before ${label}`));
            else resolve({ data: response.result?.structuredContent, code: response.result?.structuredContent?.code,
                error: response.result?.isError ?? Boolean(response.error), ms: performance.now() - started, requestBytes, responseBytes });
        });
        const requestBytes = send({ id: sequence, method, params });
    });
    const tool = (name, args) => call("tools/call", { name, arguments: args });
    try {
        const ready = await call("initialize", { protocolVersion: "2025-11-25", capabilities: {},
            clientInfo: { name: "worldgov-scale", version: "1" } });
        assert.ok(!ready.error);
        const startupMs = performance.now() - start;
        send({ method: "notifications/initialized", params: {} });
        const result = await run(tool, startupMs, child.pid);
        child.stdin.end();
        assert.deepEqual(await exit, [0, null]);
        return result;
    } finally {
        if (child.exitCode === null && child.signalCode === null) child.kill();
        await exit;
    }
}

function peakBytes(pid) {
    if (process.platform === "win32") return Number(execFileSync("powershell.exe", ["-NoProfile", "-Command",
        `(Get-Process -Id ${pid}).PeakWorkingSet64`], { encoding: "utf8", windowsHide: true }).trim());
    if (process.platform === "linux") return execFileSync("awk", ["/^VmHWM:/ { print $2 * 1024 }", `/proc/${pid}/status`],
        { encoding: "utf8" }).trim() * 1;
    return null;
}

const metrics = ({ ms, requestBytes, responseBytes, code }) => ({ ms, requestBytes, responseBytes, code });
async function ok(tool, name, args) {
    const result = await tool(name, args);
    assert.ok(!result.error, `${name}: ${JSON.stringify(result.data)}`);
    return result;
}
async function stage(tool, kind, recordId, record) {
    const { data } = await ok(tool, "draft_" + kind, { country: "QAA", recordId, record });
    return { draftId: data.draftId, version: data.version };
}
const parse = async path => JSON.parse(await readFile(path, "utf8"));
const tempRoot = await realpath(tmpdir());
const sandbox = await mkdtemp(join(tempRoot, "worldgov-mcp-scale-"));
try {
    for (let sample = 1; sample <= 3; sample++) {
        const staging = await mkdtemp(join(sandbox, "stage-"));
        const result = await withServer(fixture, staging, async (tool, startupMs, pid) => {
            const first = await ok(tool, "list_countries", { limit: 1, detail });
            const country = first.data.items[0].id;
            const reads = { lookup: [], countrySearch: [], shallow: [], deep: [] };
            const shallow = { limit: 10, offset: 0, detail };
            const deep = { ...shallow, offset: deepOffset };
            for (let repeat = 0; repeat < 12; repeat++) {
                reads.lookup.push(metrics(await ok(tool, "get_country_context", { country, detail })));
                reads.countrySearch.push(metrics(await ok(tool, "search_incidents", { ...shallow, country, year: 1400 })));
                const front = await ok(tool, "search_incidents", shallow);
                const end = await ok(tool, "search_incidents", deep);
                assert.equal(front.data.items.length, 10);
                assert.equal(end.data.items.length, 10);
                assert.equal(end.data.nextOffset, null);
                assert.ok(!front.data.items.some(row => end.data.items.some(other => other.id === row.id)));
                reads.shallow.push(metrics(front));
                reads.deep.push(metrics(end));
            }
            const claims = await ok(tool, "research_history", { section: "claims", offset: deepOffset, limit: 10 });
            assert.equal(claims.data.page.items.length, 10);
            const coverage = await ok(tool, "research_history", { offset: metadata.countries - 1, limit: 1 });
            assert.equal(coverage.data.page.nextOffset, null);
            const tasks = await ok(tool, "research_history", { section: "tasks", finding: "missingSource" });
            assert.deepEqual(tasks.data.page.items, []);
            const reports = await ok(tool, "research_history", { section: "postmortems", limit: 1 });
            console.error(JSON.stringify({ sample, claims: metrics(claims), coverage: metrics(coverage),
                tasks: metrics(tasks), reports: metrics(reports) }));
            const incident = await parse(join(fixture, incidentPath));
            const source = (await parse(join(fixture, countryFolder, "sources.json"))).sources[2];
            incident.id = "QAA-1400-999";
            source.id = "SRC-QAA-DRAFT-SCALE";
            source.url = "https://worldgov-fixture.invalid/sources/draft-scale";
            incident.historical.sources = [source.id];
            incident.satire.standards = ["GOV-DRAFT-SCALE"];
            incident.satire.administrativePatterns = [];
            const standard = { markdown: "# GOV-DRAFT-SCALE: Synthetic review\n\nSynthetic fixture only." };
            const typical = [await stage(tool, "incident", incident.id, incident), await stage(tool, "source", source.id, source),
                await stage(tool, "standard", "GOV-DRAFT-SCALE", standard)];
            const maximum = [];
            for (let index = 0; index < 16; index++) {
                const id = "GOV-DRAFT-MAX-" + index;
                const record = { markdown: `# ${id}: Synthetic maximum ${index}\n\n` };
                record.markdown += "x".repeat(3072 - Buffer.byteLength(JSON.stringify(record)));
                maximum.push(await stage(tool, "standard", id, record));
            }
            const firstReview = await ok(tool, "validate_draft_batch", { drafts: typical });
            assert.equal(firstReview.data.valid, true);
            console.error(`${metadata.profile} sample ${sample} first review completed in ${Math.round(firstReview.ms)} ms`);
            const baseRevision = firstReview.data.baseRevision;
            const review = [];
            for (let repeat = 0; repeat < 3; repeat++) {
                for (const [size, drafts] of [["typical", typical], ["maximum", maximum]]) {
                    for (const method of ["validate_draft_batch", "preview_draft_batch"]) {
                        const checked = await ok(tool, method, { drafts, baseRevision, limit: 16 });
                        assert.equal(checked.data.valid, true);
                        assert.equal(checked.data.baseRevision, baseRevision);
                        review.push({ repeat, size, method, ...metrics(checked) });
                    }
                }
            }
            const over = await stage(tool, "standard", "GOV-DRAFT-OVER", { markdown: "# GOV-DRAFT-OVER: Synthetic boundary" });
            const overflow = await tool("validate_draft_batch", { drafts: [...maximum, over] });
            assert.equal(overflow.code, "batch_limit");
            const concurrent = await Promise.all([tool("preview_draft_batch", { drafts: maximum }), tool("validate_draft_batch", { drafts: maximum })]);
            assert.equal(concurrent.filter(item => item.code === "workspace_busy").length, 1);
            assert.equal(concurrent.filter(item => item.data?.valid).length, 1);
            return { startupMs, first: metrics(first), firstReview: metrics(firstReview), reads, review,
                overflow: metrics(overflow), concurrent: concurrent.map(metrics), peakBytes: peakBytes(pid), baseRevision };
        });
        console.log(JSON.stringify({ profile: metadata.profile, sample, ...result }));
    }
    if (metadata.profile === "small") {
        const edited = join(sandbox, "small-copy");
        await cp(fixture, edited, { recursive: true, filter: path => !basename(path).startsWith("published-") });
        const target = join(edited, incidentPath);
        const staging = await mkdtemp(join(sandbox, "edit-stage-"));
        const before = await withServer(edited, staging, async tool => {
            const args = { id: "QAA-1400-003", detail };
            const original = await ok(tool, "get_incident", args);
            const draft = await stage(tool, "standard", "GOV-DRAFT-EDIT", { markdown: "# GOV-DRAFT-EDIT: Synthetic edit check" });
            const checked = await ok(tool, "validate_draft_batch", { drafts: [draft] });
            const times = await stat(target);
            const bytes = await readFile(target, "utf8");
            const modified = bytes.replace("Synthetic fixture QAA #3", "Synthetic fixture QAA #4");
            assert.notEqual(modified, bytes);
            assert.equal(Buffer.byteLength(modified), Buffer.byteLength(bytes));
            await writeFile(target, modified);
            await utimes(target, times.atime, times.mtime);
            const cached = await ok(tool, "get_incident", args);
            assert.equal(cached.data.title, original.data.title);
            const changed = await tool("validate_draft_batch", { drafts: [draft], baseRevision: checked.data.baseRevision });
            assert.equal(changed.code, "base_changed");
            return { args, previousTitle: original.data.title, previousBase: checked.data.baseRevision, draft, changed: metrics(changed) };
        });
        const after = await withServer(edited, staging, async (tool, startupMs) => {
            const current = await ok(tool, "get_incident", before.args);
            assert.notEqual(current.data.title, before.previousTitle);
            const checked = await ok(tool, "validate_draft_batch", { drafts: [before.draft] });
            assert.notEqual(checked.data.baseRevision, before.previousBase);
            return { startupMs, changed: before.changed, firstRead: metrics(current), firstReview: metrics(checked) };
        });
        console.log(JSON.stringify({ profile: metadata.profile, editAndRestart: after }));
    }
} finally {
    assert.equal(dirname(await realpath(sandbox)), tempRoot);
    await rm(sandbox, { recursive: true, force: true });
}
