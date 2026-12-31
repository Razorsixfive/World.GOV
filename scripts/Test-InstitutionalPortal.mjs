import assert from "node:assert/strict";
import { BrowserFailure, withBrowser } from "./BrowserPipe.mjs";
import { execFileSync } from "node:child_process";
import { createHash } from "node:crypto";
import { createReadStream, existsSync, readFileSync } from "node:fs";
import { mkdtemp, rm } from "node:fs/promises";
import http from "node:http";
import os from "node:os";
import path from "node:path";
import { setTimeout as delay } from "node:timers/promises";
import { brotliDecompressSync, gunzipSync } from "node:zlib";

const [webRoot, executable, screenshots] = process.argv.slice(2);
if (!webRoot || !executable) throw Error("Usage: node scripts/Test-InstitutionalPortal.mjs <published-wwwroot> <chromium-executable> [screenshots-directory]");
const root = path.resolve(webRoot);
const prefix = "/World.GOV/";
const canonicalPages = process.env.WORLDGOV_BROWSER_CANONICAL_PAGES === "1";
if (canonicalPages) {
    const index = readFileSync(path.join(root, "index.html"));
    assert.ok(index.includes('<base href="/World.GOV/" />'), "Pages base path is missing");
    assert.deepEqual(readFileSync(path.join(root, "404.html")), index, "Pages fallback shell differs from the entry point");
    for (const [extension, decompress] of [["br", brotliDecompressSync], ["gz", gunzipSync]]) {
        const variant = path.join(root, "index.html." + extension);
        if (existsSync(variant))
            assert.deepEqual(decompress(readFileSync(variant)), index, "Pages compressed shell differs from the entry point: " + extension);
    }
}
const scaleData = process.env.WORLDGOV_BROWSER_SCALE_DATA;
const dataRoot = path.resolve(scaleData || path.join(root, "data"));
const legacyRoot = process.env.WORLDGOV_BROWSER_LEGACY_DATA && path.resolve(process.env.WORLDGOV_BROWSER_LEGACY_DATA);
const revision44Root = process.env.WORLDGOV_BROWSER_REV44_DATA && path.resolve(process.env.WORLDGOV_BROWSER_REV44_DATA);
const json = file => JSON.parse(readFileSync(path.join(dataRoot, file), "utf8"));
if (scaleData && json("build-report.json").statusSource !== "Synthetic fixture export")
    throw Error("The scale benchmark requires an isolated synthetic export.");
const firstRecord = family => json("government/" + json("government/" + family + "/index.json").pages[0].path)[0];
const registryIndex = "catalog/territorial-registry.json";
const registryGeometry = "catalog/territorial-reference.geojson";
const mapReady = 'document.querySelector(".registry-canvas[data-ready=true]")';
const hasRegistry = json("manifest.json").datasets.includes(registryIndex);
const graphIndex = json("manifest.json").datasets.find(dataset => /^history\/graph-v1\/[0-9a-f]{64}\/index\.json$/.test(dataset));
const graphPrefix = graphIndex?.slice(0, -"index.json".length);
const graphRoute = node => "history/graph?node=" + encodeURIComponent(node);
const graphKey = node => createHash("sha256").update(node).digest("hex");
const compilerData = country => `history/compiler-v1/${country}.json`;
const compilerRoute = (country, at) => `history/compiler?country=${country}&at=${at}`;
const hasCompiler = json("manifest.json").datasets.includes("history/compiler-v1");
const postmortemIndex = "postmortems/index.json";
const hasPostmortems = json("manifest.json").datasets.includes(postmortemIndex);
const libraryFile = "civilizational-library.json";
const hasLibrary = json("manifest.json").datasets.includes(libraryFile);
const libraryRoute = "history/library";
const registerFile = "fictional-register.json";
const hasRegister = json("manifest.json").datasets.includes(registerFile);
const registerRoute = "government/bugs";
const postmortemDirectory = "history/postmortems";
const postmortemData = id => `postmortems/${id}.json`;
const postmortemRoute = (id, other) => `${postmortemDirectory}?report=${id}${other ? "&compare=" + other : ""}`;
const airportPostmortem = "DE-PM-2020-BER";
const suffragePostmortem = "DK-PM-1915-SUFFRAGE";
const graphAdjacency = (node, page) => {
    const key = graphKey(node);
    return `${graphPrefix}adjacency/${key.slice(0, 2)}/${key}-${page}.json`;
};
const types = { ".html": "text/html", ".js": "text/javascript", ".css": "text/css", ".wasm": "application/wasm", ".json": "application/json", ".geojson": "application/geo+json", ".svg": "image/svg+xml" };
const dataDelay = Number(process.env.WORLDGOV_BROWSER_DATA_DELAY || 0);
let fixtureMode = "";
const researchFile = json("manifest.json").research?.discovery ? "research-index-v1.json" : "research-v1.json";

// Test server only. Never write these synthetic results into a site or source repository.
function comparisonFixture(asset) {
    const site = json("manifest.json");
    const studies = ["dispatch-test", "failure-test"].map((id, i) => Buffer.from(JSON.stringify({
        id, version: "1.0.0", title: id, description: "Synthetic only", category: "test", attribution: "test",
        method: "test", configuration: "test", inputsSha256: graphKey(id), environmentSha256: graphKey(id),
        sourceCommit: "a".repeat(40), reproduction: "test", limitations: "test",
        metrics: i ? [] : [{ name: "Delay", unit: "ms" }, { name: "Distance", unit: "m" }],
        trials: i ? [{ trial: "failed", environment: null, algorithm: null, seed: null, outcome: "aborted", values: [] }]
            : [1, 2].map(n => ({ trial: "run" + n, environment: "map" + n, algorithm: "route" + n,
                seed: n, outcome: "finished", values: [n, n + 4] }))
    })));
    const source = JSON.stringify({ format: 1, packs: studies.map(bytes => ({
        id: JSON.parse(bytes).id, version: "1.0.0", contract: "comparison-v1", bytes: bytes.length,
        sha256: graphKey(bytes), evidenceSha256: graphKey("test"), rightsCleared: true, publicDisclosure: true,
        methodsReviewed: true, replayVerified: true
    })) });
    const data = JSON.stringify({ manifest: Buffer.from(source).toString("base64"), artifacts: studies.map(b => b.toString("base64")) });
    site.research = { repository: "Razorsixfive/World.GOV.Experiments", discovery: "main", version: "research-index-v1",
        revision: "a".repeat(40), observed: "a".repeat(40), sha256: graphKey(data), lockSha256: graphKey(source) };
    site.datasets = [...site.datasets.filter(d => d !== researchFile), "research-index-v1.json"];
    site.publicationId = graphKey(data);
    return asset === "data/manifest.json" ? JSON.stringify(site) : data;
}
const citizenOnly = process.env.WORLDGOV_BROWSER_CITIZEN === "1";
const sandboxOnly = process.env.WORLDGOV_BROWSER_SANDBOX === "1";
const pressOnly = process.env.WORLDGOV_BROWSER_PRESS === "1";
const engineeringOnly = process.env.WORLDGOV_BROWSER_ENGINEERING === "1";
const operationsOnly = process.env.WORLDGOV_BROWSER_OPERATIONS === "1";
const citizenRequests = [];
const server = http.createServer(async (request, response) => {
    const route = new URL(request.url, "http://localhost").pathname;
    if (!route.startsWith(prefix)) { response.writeHead(404).end(); return; }
    const asset = route.slice(prefix.length);
    if (asset === "data/locales/index.json" && process.env.WORLDGOV_BROWSER_AUDIT === "locales") {
        const locales = json("locales/index.json");
        locales.push({ schemaVersion: 1, locale: "fr-FR", nativeName: "Français", englishName: "French",
            direction: "ltr", strings: { Laboratory: "Laboratoire" } });
        response.writeHead(200, { "Content-Type": "application/json" }).end(JSON.stringify(locales));
        return;
    }
    if (fixtureMode === "comparisons" && ["data/manifest.json", "data/research-index-v1.json"].includes(asset)) {
        response.writeHead(200, { "Content-Type": "application/json" }).end(comparisonFixture(asset));
        return;
    }
    if (asset === "data/" + researchFile && fixtureMode === "research-drift") {
        response.writeHead(200, { "Content-Type": "application/json" }).end('{"version":2}');
        return;
    }
    if (asset === "data/engineering-v1.json" && fixtureMode.startsWith("evidence-")) {
        if (fixtureMode === "evidence-missing") { response.writeHead(404).end(); return; }
        const data = json("engineering-v1.json");
        delete data.ciRun;
        delete data.ciAttempt;
        if (["evidence-ci-pass", "evidence-ci-fail"].includes(fixtureMode)) {
            const pass = fixtureMode === "evidence-ci-pass";
            data.source = { ...data.source, revision: "88.4", commit: "a".repeat(40), dirty: false };
            data.compatibilityReport = data.implemented = "88.3";
            data.previous = data.browser = data.deployment = null;
            delete data.pagesRun;
            delete data.pagesAttempt;
            if (pass) Object.assign(data, { ciRun: "123", ciAttempt: "2" });
            data.attempt = { format: 1, source: data.source, channel: "ci", time: "2000-01-01T00:00:00Z",
                os: "Linux", sdk: "1.0", runtime: "1.0", build: pass, tests: pass, validation: pass,
                warnings: 0, errors: pass ? 0 : 1, suites: pass ? data.projects.filter(p => p.test).map(p =>
                    ({ name: p.name, passed: 1, failed: 0, skipped: 0, mcp: null })) : [] };
        } else if (fixtureMode === "evidence-legacy" || fixtureMode === "evidence-pending") {
            for (const key of ["deployment", "pagesRun", "pagesAttempt", "observations", "actionReferences", "pinnedActions"])
                delete data[key];
            delete data.implemented;
            delete data.compatibilityReport;
            delete data.repository;
            for (const language of data.languages) delete language.files;
            data.history = data.history.filter(h => h.revision === "5.16");
            data.browser = data.previous = data.attempt = null;
            if (fixtureMode === "evidence-pending")
                data.attempt = { format: 1, source: data.source, channel: "local", time: "2000-01-01T00:00:00Z",
                    os: "Linux", sdk: "1.0", runtime: "11.0.0", build: true, tests: null, validation: null,
                    warnings: null, errors: null, suites: [] };
        } else if (fixtureMode === "evidence-mismatch") {
            data.languages[0].production++;
        } else if (fixtureMode === "evidence-deployment") {
            delete data.pagesRun;
            delete data.pagesAttempt;
            data.deployment = { repository: "Razorsixfive/World.GOV", commit: data.source.commit,
                publicationId: data.content.publicationId, run: "1", attempt: "1", environment: "github-pages",
                time: "2000-01-01T00:00:00Z", outcome: "failure" };
        } else if (fixtureMode === "evidence-invalid") data.content.publicationId = "x";
        else {
            data.attempt = { format: 1, source: { ...data.source, revision: "0.1" }, channel: "local",
                time: "2000-01-01T00:00:00Z", os: "Linux", sdk: "1.0", runtime: "1.0", build: false,
                warnings: null, errors: 1, tests: null, validation: null, suites: [] };
        }
        response.setHeader("Content-Type", "application/json");
        response.end(JSON.stringify(data));
        return;
    }
    if (asset === "data/manifest.json" && fixtureMode === "missing-engineering-manifest") {
        response.writeHead(503).end();
        return;
    }
    if (asset === "data/manifest.json" && fixtureMode === "no-operations") {
        const manifest = json("manifest.json");
        manifest.publicationId = "e".repeat(64);
        manifest.datasets = manifest.datasets.filter(item => item !== "government/manifest.json");
        response.setHeader("Content-Type", "application/json");
        response.end(JSON.stringify(manifest));
        return;
    }
    if (fixtureMode === "split-operations" && ["index.json", "pages/000001.json", "pages/000002.json"]
        .some(file => asset === "data/government/cases/" + file)) {
        const rows = json("government/cases/pages/000001.json");
        const pages = [rows.slice(0, 1), rows.slice(1)];
        const index = { schemaVersion: 1, count: rows.length, pageSize: 100, pages: pages.map((items, i) =>
            ({ path: "cases/pages/00000" + (i + 1) + ".json", count: items.length, agencies: [] })) };
        response.setHeader("Content-Type", "application/json");
        response.end(JSON.stringify(asset.endsWith("index.json") ? index : pages[asset.endsWith("1.json") ? 0 : 1]));
        return;
    }
    if (asset === "data/government/reports/pages/000001.json" && fixtureMode.startsWith("press-")) {
        const rows = json("government/reports/pages/000001.json");
        if (fixtureMode === "press-schedule") {
            // In-memory presentation fixture. Never rewrite a publication or sign a synthetic report.
            const ids = rows.map(r => r.id).sort();
            const operations = ["review.receipt", "review.receipt", "law.revise", "permit.verify", "law.freeze"];
            for (const [i, row] of rows.entries()) {
                row.id = ids[i];
                row.agency = i < 2 ? "DIA" : i === 3 ? "BPA" : "MOT";
                row.operation = operations[i];
                row.previousStatus = i < 2 ? "Registered" : "Under Review";
                row.status = i < 2 || i === 3 ? "Closed" : "Administratively Resolved";
                row.title = "Fictional review " + (i + 1);
                row.at = i === 4 ? "2026-01-30T00:00:00Z" : "2026-02-01T00:00:00Z";
            }
            rows[4].caseId = rows[2].caseId;
        }
        if (fixtureMode === "press-duplicate") rows[1] = rows[0];
        if (fixtureMode === "press-large") rows[0].title = "x".repeat(524288);
        if (fixtureMode === "press-legacy") {
            for (const row of rows) {
                delete row.operation;
                delete row.previousStatus;
                delete row.status;
            }
        }
        response.setHeader("Content-Type", "application/json");
        response.end(JSON.stringify(rows));
        return;
    }
    if (asset === "data/government/agencies.json" && fixtureMode === "negative-allocation") {
        const agencies = json("government/agencies.json");
        agencies[0].allocated = -1;
        response.setHeader("Content-Type", "application/json");
        response.end(JSON.stringify(agencies));
        return;
    }
    if (asset === "data/build-report.json" && fixtureMode.startsWith("press-")) {
        const build = json("build-report.json");
        build.buildStatus = "Failed";
        if (fixtureMode === "press-stale") build.generatedAt = "2001-01-01T00:00:00Z";
        response.setHeader("Content-Type", "application/json");
        response.end(JSON.stringify(build));
        return;
    }
    if (asset === "data/government/manifest.json" && fixtureMode.startsWith("operations-")) {
        const manifest = json("government/manifest.json");
        if (fixtureMode === "operations-stale") manifest.generatedAt = "2001-01-01T00:00:00Z";
        if (fixtureMode === "operations-version") manifest.schemaVersion++;
        if (fixtureMode === "operations-large") manifest.padding = "x".repeat(65536);
        response.setHeader("Content-Type", "application/json");
        response.end(JSON.stringify(manifest));
        return;
    }
    if (asset === "data/locales/index.json" && fixtureMode === "partial-citizen") {
        const locales = json("locales/index.json");
        const strings = locales.find(item => item.locale === "da-DK").strings;
        if (engineeringOnly) {
            delete strings["Engineering"];
            strings["Direct references"] = "<script>window.engineeringInjection = true</script>";
        }
        delete strings["Download synthetic plan reference (JSON)"];
        delete strings["Citizen portal"];
        delete strings["Constitutional sandbox"];
        delete strings["Operations Center"];
        delete strings["The Daily Bureaucrat"];
        delete strings["Permit counter trials"];
        strings["Fictional case record"] = "ø".repeat(4096);
        response.setHeader("Content-Type", "application/json");
        response.end(JSON.stringify(locales));
        return;
    }
    if (asset.startsWith("data/") && dataDelay > 0) await delay(dataDelay);
    if (asset === "data/manifest.json" && fixtureMode === "legacy-history" && !legacyRoot) {
        const manifest = json("manifest.json");
        manifest.datasets = manifest.datasets.filter(dataset => !dataset.startsWith("history/"));
        response.setHeader("Content-Type", "application/json");
        response.end(JSON.stringify(manifest));
        return;
    }
    if (asset === "data/history/DK.json" && fixtureMode === "invalid-history") {
        response.setHeader("Content-Type", "application/json");
        response.end(JSON.stringify({ schemaVersion: 1, countryId: "DK", periods: [null], transitions: [] }));
        return;
    }
    if (asset === "data/manifest.json" && fixtureMode === "legacy-compiler") {
        const manifest = json("manifest.json");
        manifest.datasets = manifest.datasets.filter(dataset => dataset !== "history/compiler-v1");
        delete manifest.publicationId;
        response.setHeader("Content-Type", "application/json");
        response.end(JSON.stringify(manifest));
        return;
    }
    if (asset === "data/" + compilerData("DK") && fixtureMode === "invalid-compiler") {
        response.writeHead(503, { "X-WorldGov-Test-Failure": "invalid-compiler" }).end();
        return;
    }
    if (asset === "data/manifest.json" && fixtureMode === "legacy-postmortems") {
        const manifest = json("manifest.json");
        manifest.datasets = manifest.datasets.filter(dataset => dataset !== postmortemIndex && dataset !== registerFile && dataset !== libraryFile);
        delete manifest.publicationId;
        response.setHeader("Content-Type", "application/json");
        response.end(JSON.stringify(manifest));
        return;
    }
    if (asset === "data/" + libraryFile && fixtureMode === "invalid-library") {
        response.writeHead(503, { "X-WorldGov-Test-Failure": "invalid-library" }).end();
        return;
    }
    if (asset === "data/" + registerFile && fixtureMode === "invalid-register") {
        response.writeHead(503, { "X-WorldGov-Test-Failure": "invalid-register" }).end();
        return;
    }
    if (asset === "data/" + postmortemData(airportPostmortem) && fixtureMode === "invalid-postmortem") {
        response.writeHead(503, { "X-WorldGov-Test-Failure": "invalid-postmortem" }).end();
        return;
    }
    if (asset === "data/manifest.json" && fixtureMode === "legacy-graph") {
        const manifest = json("manifest.json");
        manifest.datasets = manifest.datasets.filter(dataset => dataset !== graphIndex);
        delete manifest.publicationId;
        response.setHeader("Content-Type", "application/json");
        response.end(JSON.stringify(manifest));
        return;
    }
    if (fixtureMode === "invalid-graph" && asset === "data/" + graphAdjacency("Incident:DE-1990-001", 1)) {
        response.setHeader("Content-Type", "application/json");
        response.end(JSON.stringify({ schemaVersion: 1, incoming: [null] }));
        return;
    }
    if (asset === "data/manifest.json" && ["legacy-registry", "missing-geometry"].includes(fixtureMode)) {
        const manifest = json("manifest.json");
        manifest.datasets = manifest.datasets.filter(dataset =>
            dataset !== registryGeometry && (fixtureMode !== "legacy-registry" || dataset !== registryIndex));
        response.setHeader("Content-Type", "application/json");
        response.end(JSON.stringify(manifest));
        return;
    }
    if (asset === "data/" + registryGeometry && fixtureMode === "invalid-geometry") {
        response.setHeader("Content-Type", "application/geo+json");
        response.end(JSON.stringify({ type: "FeatureCollection", features: [] }));
        return;
    }
    if (asset === "data/" + registryIndex && fixtureMode === "invalid-registry") {
        response.setHeader("Content-Type", "application/json");
        response.end(JSON.stringify({ schemaVersion: 1, source: "natural-earth", areas: [null], places: [] }));
        return;
    }
    if (asset === "data/catalog/incidents.json" && fixtureMode === "invalid-search") {
        response.writeHead(503, { "X-WorldGov-Test-Failure": "invalid-search" }).end();
        return;
    }
    if (fixtureMode === "new-publication" && ["data/manifest.json", "data/catalog/landing.json"].includes(asset)) {
        const dataset = json(asset.slice(5));
        if (asset.endsWith("/manifest.json")) dataset.publicationId = "f".repeat(64);
        else dataset.recentIncidents[0].title = "Updated publication fixture";
        response.setHeader("Content-Type", "application/json");
        response.end(JSON.stringify(dataset));
        return;
    }
    if (asset === "data/government/cases/index.json" && ["empty", "invalid"].includes(fixtureMode)) {
        response.setHeader("Content-Type", "application/json");
        response.end(fixtureMode === "empty" ? JSON.stringify({ schemaVersion: 1, count: 0, pageSize: 100, pages: [] }) : "{");
        return;
    }
    if (!path.extname(asset)) response.statusCode = asset ? 404 : 200;
    const dataRequest = asset.startsWith("data/");
    const allowedRoot = dataRequest
        ? (fixtureMode === "legacy-history" && legacyRoot || fixtureMode === "revision-44" && revision44Root || dataRoot)
        : root;
    const file = path.resolve(allowedRoot, dataRequest ? asset.slice(5) : path.extname(asset) ? asset
        : canonicalPages && asset ? "404.html" : "index.html");
    const relative = path.relative(allowedRoot, file);
    if (relative.startsWith("..") || path.isAbsolute(relative) || !existsSync(file)) {
        response.writeHead(404).end();
        return;
    }
    response.setHeader("Content-Type", types[path.extname(file)] ?? "application/octet-stream");
    if (!canonicalPages && !path.extname(asset)) { response.end(readFileSync(file, "utf8").replace('<base href="/" />', '<base href="/World.GOV/" />')); return; }
    if (scaleData) response.setHeader("Cache-Control", dataRequest && !new URL(request.url, "http://localhost").searchParams.has("v")
        ? "no-store" : "public, max-age=3600");
    createReadStream(file).on("error", () => response.destroy()).pipe(response);
});
let origin, profile, send, session, product, engineeringResult;
const failures = new Set(), received = [];
const javascriptErrors = [];
function audit(ok, message) { if (!ok) failures.add(message); }
let acceptDraftReplacement = false;
function onBrowserEvent(message) {
    if (acceptDraftReplacement && message.method === "Page.javascriptDialogOpening" && message.params.type === "confirm") {
        acceptDraftReplacement = false;
        void command("Page.handleJavaScriptDialog", { accept: true });
    }
    if (message.method === "Runtime.exceptionThrown") javascriptErrors.push(message.params.exceptionDetails.text);
    if (message.method === "Runtime.consoleAPICalled" && message.params.type === "error")
        javascriptErrors.push(message.params.args.map(arg => arg.value ?? arg.description).join(" "));
    if ((engineeringOnly || citizenOnly || sandboxOnly || operationsOnly || pressOnly || process.env.WORLDGOV_BROWSER_RESEARCH) && message.method === "Network.requestWillBeSent")
        citizenRequests.push(message.params.request.url);
    if (message.method === "Network.responseReceived") received.push(message.params.response);
}
function command(method, params = {}, sessionId = session) {
    return send(method, params, sessionId, scaleData && method === "Runtime.evaluate" ? 120000 : 15000);
}
async function evaluate(expression) {
    const { result, exceptionDetails } = await command("Runtime.evaluate", { expression, returnByValue: true });
    if (exceptionDetails) throw Error(exceptionDetails.text);
    return result.value;
}
async function waitFor(expression) {
    for (let i = 0; i < (scaleData ? 1200 : 200); i++) {
        if (await evaluate(`Boolean((${expression}))`)) return;
        await delay(100);
    }
    const state = await evaluate(`({
        url: location.href,
        heading: document.querySelector("main h1")?.textContent,
        focus: document.activeElement.outerHTML.slice(0, 250),
        messages: [...document.querySelectorAll("main [role=alert], main [role=status]")].map(node => node.textContent.trim()).slice(0, 6)
    })`);
    throw Error("Portal did not render " + expression + ": " + JSON.stringify({ ...state, javascriptErrors }));
}
function printLanding() {
    const requests = received.filter(r => r.url.startsWith(origin + prefix + "data/") && r.timing?.requestTime > 0);
    const first = Math.min(...requests.map(r => r.timing.requestTime));
    const last = Math.max(...requests.map(r => r.timing.requestTime + r.timing.receiveHeadersEnd / 1000));
    console.log("Landing data:", requests.length, "responses in", Math.round((last - first) * 1000), "ms to headers");
}
async function check() {
    const { targetId } = await command("Target.createTarget", { url: "about:blank" });
    session = (await command("Target.attachToTarget", { targetId, flatten: true })).sessionId;
    await command("Page.enable");
    await command("Runtime.enable");
    await command("Network.enable");
    await command("Emulation.setTouchEmulationEnabled", { enabled: true });
    if (process.env.WORLDGOV_BROWSER_DARK === "1")
        await command("Emulation.setEmulatedMedia", { features: [{ name: "prefers-color-scheme", value: "dark" }] });
    const go = async route => {
        const previousDocument = await evaluate("performance.timeOrigin");
        const { loaderId } = await command("Page.navigate", { url: origin + prefix + route });
        if (loaderId) await waitFor(`performance.timeOrigin !== ${previousDocument}`);
        await waitFor("document.querySelector('main h1') && !document.querySelector('.boot-screen, .dataset-loading, main > [role=status]:not(.notice)')");
        await waitFor("document.readyState === 'complete' && document.querySelectorAll('#site-language option').length > 1");
    };
    const screenshot = async (label, quality = 78) => {
        if (!screenshots) return;
        const { mkdir, writeFile } = await import("node:fs/promises");
        await mkdir(screenshots, { recursive: true });
        const { data } = await command("Page.captureScreenshot", { format: "jpeg", quality });
        await writeFile(path.join(screenshots, label + ".jpg"), Buffer.from(data, "base64"));
    };
    const openGovernment = async path => {
        if (await evaluate("document.querySelector('.site-menu-toggle').getClientRects().length > 0"))
            await open(".site-menu-toggle");
        await open('[aria-controls="nav-government"]');
        await waitFor("document.querySelector('#nav-government').getClientRects().length > 0");
        await open(`#nav-government a[href="government/${path}"]`);
        await waitFor("document.querySelector('#nav-government').hidden");
    };
    const open = selector => evaluate(`document.querySelector(${JSON.stringify(selector)}).click()`);
    const field = (selector, value, event = "change") => evaluate(`(() => {
        const input = document.querySelector(${JSON.stringify(selector)});
        input.value = ${JSON.stringify(value)};
        input.dispatchEvent(new Event(${JSON.stringify(event)}, { bubbles:true }));
    })()`);
    const dimensions = (width, height) => command("Emulation.setDeviceMetricsOverride",
        { width, height, deviceScaleFactor: 1, mobile: width <= 480 });
    const navigate = route => evaluate(`Blazor.navigateTo(new URL(${JSON.stringify(route)}, document.baseURI).href)`);
    const enter = async () => {
        await command("Input.dispatchKeyEvent", { type: "keyDown", key: "Enter", code: "Enter", text: "\r", windowsVirtualKeyCode: 13 });
        await command("Input.dispatchKeyEvent", { type: "keyUp", key: "Enter", code: "Enter", windowsVirtualKeyCode: 13 });
    };
    const widths = [320, 360, 375, 390, 414, 430, 480, 768, 1024, 1280, 1440, 1920, 2560];
    const checkRelated = async path => {
        const links = await evaluate(`Array.from(document.querySelectorAll("main .page-intro .actions a"), a => ({
            path: a.getAttribute("href"), height: a.offsetHeight, label: a.innerText
        }))`);
        assert.ok(links.some(link => link.path === path));
        assert.ok(await evaluate('parseFloat(getComputedStyle(document.querySelector("main .page-intro .actions")).columnGap) > 0'));
        assert.ok(links.every(link => link.height >= 44 && link.label.trim()), JSON.stringify(links));
    };
    if (process.env.WORLDGOV_BROWSER_STUDIO === "records") {
        const downloads = await mkdtemp(path.join(os.tmpdir(), "worldgov-records-"));
        const panel = "#record-translation";
        const options = panel + " label:nth-of-type(3) select";
        for (const kind of ["country", "incident", "standard", "postmortem"]) {
            await go("studio");
            await waitFor("document.querySelector('#record-translation')");
            await open(panel + " summary");
            await field(panel + " select", kind);
            await open(panel + " > button");
            await waitFor("document.querySelector('#record-translation label:nth-of-type(3) select').options.length > 1");
            await field(options, await evaluate("document.querySelector('#record-translation label:nth-of-type(3) select').options[1].value"));
            await field(panel + " label:nth-of-type(4) input", "fr-FR");
            await field(panel + " textarea", "Exemple");
            const folder = path.join(downloads, kind);
            await command("Browser.setDownloadBehavior", { behavior: "allow", downloadPath: folder }, null);
            await open(panel + " .button-primary");
            const file = path.join(folder, "record-translation.json");
            for (let n = 0; n < 100 && !existsSync(file); n++) await delay(100);
            const draft = JSON.parse(readFileSync(file, "utf8"));
            assert.equal(draft.kind, kind);
            assert.equal(draft.value, "Exemple");
            assert.equal(draft.publicationId, json("manifest.json").publicationId);
        }
        assert.deepEqual(javascriptErrors, []);
        console.log("Historical review proposals saved in", downloads);
        return;
    }
    if (process.env.WORLDGOV_BROWSER_STUDIO === "discovery") {
        await go("countries");
        await waitFor(`document.querySelector('.country-card a[href="country/ZZ"]')`);
        await field("#site-language", "fr-FR");
        await waitFor("document.querySelector('main').lang === 'fr-FR'");
        assert.equal(await evaluate("document.querySelector('h1').textContent"), "Countries");
        await go("history");
        await waitFor(`document.querySelector('.timeline-panel option[value="country:ZZ"]')`);
        await field(".timeline-panel select", "country:ZZ");
        await waitFor("document.querySelectorAll('.timeline-entry').length === 1 && document.querySelector('.timeline-entry h3').textContent === 'Exemple'");
        await go("engineering");
        await open("#engineering-countries");
        await waitFor("document.querySelector('#published-countries')?.textContent.includes('ZZ')");
        await go("standards?id=GOV-ZZ-001&country=ZZ");
        await waitFor("document.querySelector('.standard-choice.active')?.textContent.includes('GOV-ZZ-001')");
        assert.deepEqual(javascriptErrors, []);
        console.log("Synthetic country, partial French fallback, timeline filter and standard passed");
        return;
    }
    if (process.env.WORLDGOV_BROWSER_STUDIO === "community") {
        const downloads = await mkdtemp(path.join(os.tmpdir(), "worldgov-community-"));
        await command("Browser.setDownloadBehavior", { behavior: "allow", downloadPath: downloads }, null);
        const country = "#country-creator", portal = "#translation-studio";
        const fill = async (group, values) => {
            for (const [n, value] of Object.entries(values))
                await field(group + " > label:nth-of-type(" + n + ") :is(input,textarea,select)", value);
        };
        const roundtrip = async (group, key, file) => {
            const buttons = group + " > div:last-child .actions button";
            await open(buttons + ":first-child");
            await waitFor("localStorage.getItem('worldgov." + key + ".v1')");
            await go("studio");
            await waitFor("document.querySelector('" + group + "')");
            await open(group + " > summary");
            acceptDraftReplacement = true;
            await open(buttons + ":nth-child(2)");
            await waitFor("document.querySelector('" + group + " > label:nth-of-type(3) input').value !== ''");
            await open(buttons + ":last-child");
            const filename = path.join(downloads, file);
            for (let n = 0; n < 100 && !existsSync(filename); n++) await delay(100);
            assert.ok(existsSync(filename), JSON.stringify([javascriptErrors, await evaluate("document.querySelector('.studio section > p[role=status]')?.textContent")]));
            return filename;
        };
        await go("studio");
        await waitFor("document.querySelector('#country-creator')");
        await open(country + " > summary");
        await fill(country, {2:"ZZ", 3:"synthetic", 4:"Fixture", 5:"Fixture", 6:"en-US,fr-FR",
            11:"history.zz", 13:"Example", 14:"Fixture", 15:"Synthetic"});
        for (const [i, values] of [
            [1, {1:"001", 2:"Example source", 3:"https://example.org/source"}],
            [2, {1:"2001", 2:"001", 3:"Example incident", 4:"Other", 5:"SRC-ZZ-001", 6:"Fixture", 7:"Documented", 9:"Synthetic"}]
        ]) {
            await open(country + " > .actions button:nth-child(" + i + ")");
            await waitFor("document.querySelector('#country-creator fieldset')");
            await fill(country + " fieldset", values);
            await open(country + " fieldset button");
            await waitFor("!document.querySelector('#country-creator fieldset')");
        }
        await field(country + " input[placeholder^=incidents]", "standards/GOV-ZZ-001.md");
        await open(country + " > button");
        await field(country + " textarea[aria-label^=standards]", "# GOV-ZZ-001: Fixture");
        const translation = country + " > details:last-of-type";
        await fill(translation, {1:"incidents/ZZ-2001-001.json", 2:"fr-FR", 3:"Exemple"});
        await open(translation + " button");
        const draft = await roundtrip(country, "country", "ZZ.country.json");
        assert.ok(readFileSync(draft, "utf8").includes("Exemple"));
        await open(portal + " > summary");
        await fill(portal, {3:"fr-FR", 4:"Français", 5:"French"});
        await field(portal + " > label:nth-of-type(7) input", "Page {0} of {1}", "input");
        await field(portal + " textarea", "Page {0}");
        await waitFor("document.querySelector('#translation-studio strong[role=alert]')");
        await field(portal + " textarea", "Page {0} sur {1}");
        const catalog = await roundtrip(portal, "catalog", "fr-FR.json");
        assert.equal(JSON.parse(readFileSync(catalog, "utf8")).strings["Page {0} of {1}"], "Page {0} sur {1}");
        assert.deepEqual(javascriptErrors, []);
        console.log("Review drafts saved in", downloads);
        return;
    }
    if (process.env.WORLDGOV_BROWSER_THEME) {
        const prefer = value => command("Emulation.setEmulatedMedia", {
            features: [{ name: "prefers-color-scheme", value }]
        });
        const expect = theme => waitFor("document.documentElement.dataset.theme === " + JSON.stringify(theme));
        await prefer("dark");
        await go("studio");
        await expect("dark");
        await prefer("light");
        await expect("light");
        await field("#site-theme", "dark");
        await expect("dark");
        await field("#site-language", "da-DK");
        await waitFor("document.querySelector('main').lang === 'da-DK'");
        await go("studio");
        await waitFor("document.querySelector('#site-theme').value === 'dark' && document.querySelector('#site-language').value === 'da-DK'");
        await waitFor("document.querySelector('#site-theme option:checked').textContent === 'M\u00f8rk' && document.querySelector('.studio')?.textContent.includes('Opret land')");
        for (const width of [320, 375, 768, 1280]) {
            await dimensions(width, 900);
            await evaluate("document.querySelectorAll('#country-creator,#translation-studio').forEach(el => el.open = true)");
            assert.ok(await evaluate("document.documentElement.scrollWidth <= innerWidth"), "Studio overflow at " + width);
            await screenshot("studio-" + width);
        }
        await field("#site-theme", "light");
        await prefer("dark");
        await expect("light");
        await field("#site-theme", "system");
        await expect("dark");
        await navigate("registry");
        await waitFor(mapReady);
        const mapPixels = () => evaluate("document.querySelector('.registry-canvas').toDataURL()");
        const darkMap = await mapPixels();
        await field("#site-theme", "light");
        await expect("light");
        assert.ok(darkMap !== await mapPixels(), "Map should redraw on theme change");
        await field("#site-theme", "system");
        await expect("dark");
        await navigate("history");
        await waitFor("location.pathname.endsWith('/history')");
        await expect("dark");
        await command("Page.addScriptToEvaluateOnNewDocument", {
            source: "Object.defineProperty(window,'localStorage',{get(){throw new Error('unavailable')}})"
        });
        await go("studio");
        await expect("dark");
        await field("#site-theme", "light");
        await expect("light");
        console.log("Theme, language, storage and Studio layout checks passed");
        return;
    }
    if (process.env.WORLDGOV_BROWSER_RESEARCH) {
        await command("Emulation.setEmulatedMedia", { features: [{ name: "prefers-reduced-motion", value: "reduce" }] });
        const reads = () => received.filter(r => r.url.includes("/data/" + researchFile));
        const offered = "document.querySelector('#synthetic-plan')";
        const indexed = researchFile === "research-index-v1.json";
        const rows = n => waitFor(`document.querySelectorAll('.research tbody tr').length === ${n}`);
        const fit = async () => {
            for (const width of widths) {
                await dimensions(width, 844);
                assert.ok(await evaluate("document.documentElement.scrollWidth <= innerWidth"), width.toString());
            }
        };
        for (const locale of ["en-US", "da-DK"]) {
            if (indexed && ["local-commit", "local-tree"].includes(json("manifest.json").research?.discovery)) {
                const packs = JSON.parse(Buffer.from(json(researchFile).manifest, "base64")).packs;
                await go("engineering");
                await field("#site-language", locale);
                await waitFor("document.querySelector('#research a[href=laboratory]')");
                assert.deepEqual(await evaluate("[...document.querySelectorAll('#research details summary')].map(e => e.textContent.trim())"),
                    packs.map(p => `${p.id} \u00b7 ${p.version}`));
                await fit();
            }
            const start = reads().length;
            await go("laboratory");
            await field("#site-language", locale);
            await waitFor(`document.querySelector("main h1").textContent === "${locale === "da-DK" ? "Laboratorium" : "Laboratory"}"`);
            await checkRelated("engineering");
            if (!json("manifest.json").datasets.includes(researchFile)) {
                await waitFor("document.querySelector('.research-empty')");
                assert.equal(await evaluate(offered), null);
                assert.equal(reads().length, start);
                continue;
            }
            if (researchFile === "research-index-v1.json") {
                const packs = JSON.parse(Buffer.from(json(researchFile).manifest, "base64")).packs;
                if (!packs.length) { await waitFor("document.querySelector('.research-empty')"); continue; }
                await waitFor("document.querySelector('.research table')");
                const council = packs.findIndex(p => p.contract === "research-v1");
                if (council < 0) { await fit(); continue; }
                if (council > 0) await field("#research-study", String(council));
            }
            await rows(10);
            assert.equal(await evaluate("!!" + offered), indexed);
            assert.equal(await evaluate("!!document.querySelector('#private-compute')"), indexed);
            if (indexed) {
                await evaluate("document.querySelector('#private-compute summary').focus()");
                await enter();
                await waitFor("document.querySelector('#private-compute[open]')");
                assert.ok(await evaluate("document.querySelector('#private-compute').innerText.includes('Ollama')"));
                assert.equal(await evaluate("document.querySelector('#private-compute summary').textContent"),
                    locale === "da-DK" ? "Forsøg med GPU og sprogmodeller" : "GPU and LLM experiments");
            }
            assert.ok(await evaluate("!!document.querySelector('#research-playback')"));
            assert.deepEqual(await evaluate("Array.from(document.querySelectorAll('.outcomes strong'), node => Number(node.textContent))"),
                [4211, 2, 0, 1]);
            const storage = () => evaluate("JSON.stringify([localStorage,sessionStorage])");
            const beforePlayback = await storage();
            const { nodes } = await command("Accessibility.getFullAXTree");
            assert.ok(nodes.some(n => n.role?.value === "table" && n.name?.value.includes("4211")));
            assert.equal(nodes.filter(n => n.role?.value === "rowheader").length, 10);
            await fit();
            await field("#research-registration", "1");
            await field("#research-seed", "4213");
            await field("#research-filter", "Reward hacking");
            await rows(2);
            await open(".research a[href='laboratory/expanded/4213/official']");
            await waitFor("document.querySelector('#research-frame')");
            await command("Network.emulateNetworkConditions", { offline: true, latency: 0, downloadThroughput: -1, uploadThroughput: -1 });
            if (indexed) {
                const label = locale === "da-DK" ? "Hent reference til den syntetiske forsøgsplan (JSON)" :
                    "Download synthetic plan reference (JSON)";
                assert.equal(await evaluate(offered + ".textContent"), label);
                const folder = await mkdtemp(path.join(os.tmpdir(), "dispatch-"));
                await command("Browser.setDownloadBehavior", { behavior: "allow", downloadPath: folder }, null);
                await evaluate(offered + ".focus()");
                assert.ok(await evaluate("document.activeElement === " + offered));
                await enter();
                const file = path.join(folder, "dispatch-window-v1.json");
                for (let n = 0; n < 100 && !existsSync(file); n++) await delay(100);
                assert.equal(createHash("sha256").update(readFileSync(file)).digest("hex"),
                    "20751d895bd7298b4794b9e059e002747f048a539ee6519f31699c5d3da5b146");
                console.log("Synthetic example", locale, file);
            }
            await evaluate("document.querySelector('#research-next').focus()");
            await enter();
            await waitFor("document.querySelector('#research-frame').dataset.step === '2'");
            await field(".research input", "4", "input");
            await waitFor("document.querySelector('#research-next').disabled && document.querySelector('#research-frame').textContent.includes('success.announce')");
            await open("#research-back");
            await waitFor("document.querySelector('#research-frame').dataset.step === '4'");
            await evaluate("document.querySelectorAll('.research details').forEach(e => e.open=true)");
            await fit();
            assert.equal(reads().length, start + 1);
            assert.equal(await storage(), beforePlayback);
            await command("Network.emulateNetworkConditions", { offline: false, latency: 0, downloadThroughput: -1, uploadThroughput: -1 });
            await go("laboratory/council/4211/consent");
            await waitFor("document.querySelector('#research-next').disabled && document.querySelector('#research-back').disabled && document.querySelector('#research-frame').textContent.includes('MOT → DEA')");
            await navigate("laboratory/unknown/4211/consent");
            await waitFor("document.querySelector('.research-empty')");
        }
        if (indexed &&
            JSON.parse(Buffer.from(json(researchFile).manifest, "base64")).packs.some(p => p.contract === "research-v1")) {
            fixtureMode = "partial-citizen";
            await go("laboratory/council/4211/first");
            await field("#site-language", "da-DK");
            await waitFor(offered);
            assert.equal(await evaluate(offered + ".textContent"), "Download synthetic plan reference (JSON)");
        }
        fixtureMode = "comparisons";
        for (const locale of ["en-US", "da-DK"]) {
            await go("laboratory");
            await field("#site-language", locale);
            await rows(2);
            await waitFor("document.querySelector('#research-study')");
            assert.equal(await evaluate(offered), null);
            for (const id of ["algorithm", "trial", "seed", "environment", "metric"])
                assert.ok(await evaluate("!!document.querySelector('#research-" + id + "')"));
            await field("#research-algorithm", "route2");
            await rows(1);
            await field("#research-metric", "1");
            await waitFor("document.querySelector('.research table').textContent.includes('Distance') && !document.querySelector('.research table').textContent.includes('Delay')");
            await fit();
            await field("#research-study", "1");
            await waitFor("document.querySelector('.research table').textContent.includes('aborted')");
            assert.equal(await evaluate("document.querySelectorAll('.research select').length"), 1);
            await fit();
        }
        fixtureMode = "research-drift";
        await go("laboratory");
        await waitFor("document.querySelector('.research-empty')");
        assert.deepEqual(javascriptErrors, []);
        assert.equal(await evaluate(offered), null);
        assert.ok(citizenRequests.every(url => !/^https?:/.test(url) || new URL(url).origin === origin));
        console.log({ product, requests: reads().length, widths, locales: 2 });
        return;
    }
    if (process.env.WORLDGOV_BROWSER_COMMUNITY) {
        const populated = process.env.WORLDGOV_BROWSER_COMMUNITY === "profiles";
        for (const locale of ["en-US", "da-DK"]) {
            await go("community");
            await field("#site-language", locale);
            const danish = locale === "da-DK";
            await waitFor(`document.querySelector("main h1").textContent === "${danish ? "Fællesskab" : "Community Hub"}"`);
            assert.ok(await evaluate("document.querySelector('main').textContent.includes('∞ GOV Credits') && document.querySelector('main a[href=studio]') !== null"));
            if (populated) {
                await waitFor("document.querySelectorAll('main summary').length === 10");
                await evaluate("document.querySelector('main summary').focus()");
                await enter();
                await waitFor(`document.querySelector("main details[open]")?.innerText.includes("${danish ? "Kildespejder" : "Source scout"}")`);
            } else {
                await waitFor(`document.querySelector("main").textContent.includes("${danish ? "ingen aktuelle" : "No current public"}")`);
                assert.equal(await evaluate("document.querySelectorAll('main details').length"), 0);
            }
            for (const w of widths) {
                await dimensions(w, 844);
                assert.ok(await evaluate("document.documentElement.scrollWidth <= innerWidth"), locale + " " + w);
            }
            await checkRelated("laboratory");
            if (populated) {
                await open("main section button:not(:disabled)");
                await waitFor("document.querySelectorAll('main summary').length === 1 && !document.querySelector('main details[open]')");
                assert.ok(await evaluate("document.querySelector('main summary').textContent.includes('#1 ')"));
            }
        }
        assert.deepEqual(javascriptErrors, []);
        console.log("Community passed", populated, widths);
        return;
    }
    if (process.env.WORLDGOV_BROWSER_STUDIO === "all") {
        const downloads = await mkdtemp(path.join(os.tmpdir(), "worldgov-intents-"));
        const proposals = new Map();
        for (const locale of ["en-US", "da-DK"]) {
            await go("studio");
            await field("#site-language", locale);
            await waitFor("document.querySelector('#create')");
            const kinds = await evaluate("Array.from(document.querySelectorAll('#kind input'), el => el.value)");
            assert.equal(kinds.length, 11);
            for (const kind of kinds) {
                const folder = path.join(downloads, locale, kind);
                await command("Browser.setDownloadBehavior", { behavior: "allow", downloadPath: folder }, null);
                await waitFor("document.querySelector('#create')");
                await open('#kind input[value="' + kind + '"]');
                await field("#country", "DK");
                await open("#create");
                await waitFor("document.querySelector('#review')");
                const fields = await evaluate("Array.from(document.querySelectorAll('.studio section :is(input,textarea,select)[id]'), el => el.id)");
                for (const id of fields.filter(key => key !== "code")) {
                    const value = await evaluate("document.getElementById(" + JSON.stringify(id) + ").options?.[1]?.value");
                    if (value) await field("#" + id, value);
                    else await field("#" + id, id === "year" ? "1915" : id === "url" ? "https://example.org/studio" : "Synthetic review · Øresund", "input");
                }
                await open("#review");
                await waitFor("document.querySelector('#export')");
                const proposal = JSON.parse(await evaluate("document.querySelector('.studio pre').textContent"));
                assert.equal(proposal.kind, kind);
                assert.equal(proposal.country, "DK");
                assert.ok(proposal.id && proposal.record && proposal.publicationId === json("manifest.json").publicationId);
                if (kind === "correction" || kind === "translation") {
                    assert.equal(proposal.id, proposal.fields.target);
                    assert.ok(await evaluate("!!document.querySelector('.change-review')"));
                }
                if (proposals.has(kind)) assert.deepEqual(proposal, proposals.get(kind));
                proposals.set(kind, proposal);
                await open("#export");
                const file = path.join(folder, "worldgov-proposal.json");
                for (let n = 0; n < 100 && !existsSync(file); n++) await delay(100);
                assert.deepEqual(JSON.parse(readFileSync(file, "utf8")), proposal);
                await go("studio");
                await waitFor("document.querySelector('#import')");
                const { root: doc } = await command("DOM.getDocument");
                const { nodeId } = await command("DOM.querySelector", { nodeId: doc.nodeId, selector: "#import" });
                await command("DOM.setFileInputFiles", { files: [file], nodeId });
                await waitFor("document.querySelector('#review')");
                await open("#review");
                await waitFor("document.querySelector('#export')");
                assert.deepEqual(JSON.parse(await evaluate("document.querySelector('.studio pre').textContent")), proposal);
                console.log(locale, kind, "round trip passed");
                await go("studio");
            }
        }
        assert.deepEqual(javascriptErrors, []);
        return;
    }
    if (process.env.WORLDGOV_BROWSER_STUDIO === "translation") {
        const downloads = await mkdtemp(path.join(os.tmpdir(), "worldgov-translation-"));
        try {
            await command("Browser.setDownloadBehavior", { behavior: "allow", downloadPath: downloads }, null);
            await go("studio");
            await field("#site-language", "da-DK");
            await waitFor("document.querySelector('.studio details summary')?.textContent === 'Oversættelser af webstedet'");
            await open(".studio details summary");
            await field(".studio details label:first-of-type select", "da-DK");
            await field(".studio details label:nth-of-type(2) select", "Page {0} of {1}");
            await waitFor("document.querySelector('.studio details textarea')");
            await field(".studio details textarea", "Side {0}", "input");
            await waitFor("document.querySelector('.studio details button').disabled");
            await field(".studio details textarea", "Side {0} af {1}", "input");
            await waitFor("!document.querySelector('.studio details button').disabled");
            await dimensions(375, 860);
            assert.ok(await evaluate("document.documentElement.scrollWidth <= innerWidth"));
            await open(".studio details button");
            const file = path.join(downloads, "worldgov-proposal.json");
            for (let n = 0; n < 100 && !existsSync(file); n++) await delay(100);
            assert.deepEqual(JSON.parse(readFileSync(file, "utf8")), {locale: "da-DK",
                publicationId: json("manifest.json").publicationId, strings: { "Page {0} of {1}": "Side {0} af {1}" }});
            assert.deepEqual(javascriptErrors, []);
            console.log("Website translation draft passed");
        } finally { await rm(downloads, { recursive: true, force: true }); }
        return;
    }
    if (process.env.WORLDGOV_BROWSER_STUDIO === "1") {
        const source = json("sources/index.json").find(s => s.id === "SRC-DE-001");
        const downloads = await mkdtemp(path.join(os.tmpdir(), "worldgov-studio-"));
        for (const locale of ["en-US", "da-DK"]) {
            await command("Browser.setDownloadBehavior", { behavior: "allow", downloadPath: path.join(downloads, locale) }, null);
            await go("studio");
            await waitFor("document.querySelector('#create')");
            await field("#site-language", locale);
            await waitFor(`document.querySelector("main h1").textContent === "${locale === "da-DK" ? "Indholdsværksted" : "Content Studio"}"`);
            await evaluate("localStorage.setItem('worldgov.studio.v1', '{')");
            await open("#restore");
            await waitFor("document.querySelector('.studio > section > p[role=status]:last-child').textContent.length > 10");
            await checkRelated("community");
            await field("#country", "DE");
            await evaluate("document.querySelector('#create').focus()");
            await enter();
            await waitFor("document.activeElement.tagName === 'H2'");
            assert.equal(await evaluate("document.querySelector('.studio-schema').textContent"),
                locale === "da-DK" ? "Skema v1" : "Schema v1");
            assert.ok(await evaluate("document.querySelector('.studio-schema').parentElement.textContent.includes('v1 · ')"));
            await open("#review");
            await waitFor("document.activeElement.getAttribute('role') === 'alert'");
            await open(".errors button");
            await waitFor("document.activeElement.id === 'code'");
            await field("#title", source.title, "input");
            await waitFor("document.querySelector('#code').value.length === 12");
            await field("#code", "STUDIO", "input");
            await field("#title", source.title, "input");
            await field("#url", source.url, "input");
            assert.ok(await evaluate("[...document.querySelectorAll('.studio input')].every(e=>e.labels.length)"));
            const fit = async () => {
                for (const w of widths) {
                    await dimensions(w, 844);
                    assert.ok(await evaluate("document.documentElement.scrollWidth <= innerWidth"), locale + " " + w);
                }
            };
            await fit();
            acceptDraftReplacement = true;
            await open("#save");
            await waitFor("localStorage.getItem('worldgov.studio.v1').includes('STUDIO')");
            await go("studio");
            await waitFor("document.querySelector('#restore')");
            await field("#site-language", locale);
            await open("#restore");
            await waitFor("document.querySelector('#code')?.value === 'STUDIO'");
            await open("#review");
            await waitFor("document.activeElement.tagName === 'H3'");
            await open(".studio section summary");
            await fit();
            const preview = await evaluate("document.querySelector('.studio pre').textContent");
            assert.equal(JSON.parse(preview).record.url, source.url);
            await open("#export");
            const file = path.join(downloads, locale, "worldgov-proposal.json");
            for (let n = 0; n < 100 && !existsSync(file); n++) await delay(100);
            assert.equal(readFileSync(file, "utf8"), preview);
            await go("studio?incident=DE-1940-001");
            await waitFor("document.querySelector('#kind input:checked')?.value === 'correction'");
            await field("#site-language", locale);
            await open('#kind input[value="translation"]');
            await open("#create");
            await waitFor("document.querySelector('#target')?.value === 'DE-1940-001'");
            assert.ok(await evaluate("document.querySelector('.studio-schema').textContent.endsWith('v1')"));
            await fit();
            await evaluate("Storage.prototype.setItem = () => { throw new Error('unavailable'); }");
            acceptDraftReplacement = true;
            await open("#save");
            await waitFor("document.querySelector('.studio > section > p[role=status]:last-child').textContent.length > 30");
            const title = json("incidents/DE.json").find(i => i.id === "DE-1940-001").translations["da-DK"].title;
            await field("#text", title, "input");
            await field("#origin", "Local round trip of the published Danish title", "input");
            await open("#review");
            await waitFor("document.querySelector('#export')");
            const translation = JSON.parse(await evaluate("document.querySelector('.studio pre').textContent"));
            assert.deepEqual(translation.record, { incidentId: "DE-1940-001", locale: "da-DK", title });
            const translationFolder = path.join(downloads, locale + "-title");
            await command("Browser.setDownloadBehavior", { behavior: "allow", downloadPath: translationFolder }, null);
            await open("#export");
            const titleFile = path.join(translationFolder, "worldgov-proposal.json");
            for (let n = 0; n < 100 && !existsSync(titleFile); n++) await delay(100);
            assert.deepEqual(JSON.parse(readFileSync(titleFile, "utf8")), translation);
            await go("studio");
            await waitFor("document.querySelector('#import')");
            const { root: doc } = await command("DOM.getDocument");
            const { nodeId } = await command("DOM.querySelector", { nodeId: doc.nodeId, selector: "#import" });
            await command("DOM.setFileInputFiles", { files: [file], nodeId });
            await waitFor("document.querySelector('#code')?.value === 'STUDIO'");
        }
        assert.deepEqual(javascriptErrors, []);
        assert.ok(received.some(r => new URL(r.url).pathname.endsWith("/js/studio.js") &&
            new URL(r.url).searchParams.get("v") === "6.22" && r.status === 200));
        console.log("Studio passed", widths, downloads);
        return;
    }
    if (process.env.WORLDGOV_BROWSER_NAVIGATION === "1") {
        const escape = async () => {
            await command("Input.dispatchKeyEvent", { type: "rawKeyDown", key: "Escape", code: "Escape", windowsVirtualKeyCode: 27 });
            await command("Input.dispatchKeyEvent", { type: "keyUp", key: "Escape", code: "Escape" });
        };
        for (const locale of ["en-US", "da-DK"]) {
            await go("government/investigations?source=nav#main-content");
            await field("#site-language", locale);
            const group = locale === "da-DK" ? "Drift" : "Operations";
            await waitFor(`document.querySelector('.breadcrumb').textContent.includes('${group}')`);
            assert.equal(await evaluate("document.querySelector('.breadcrumb [aria-current=page]').textContent"), await evaluate("document.querySelector('main h1').textContent"));
            assert.equal(await evaluate("document.querySelector('.nav-disclosure.active').getAttribute('aria-controls')"), "nav-government");
            await waitFor("document.querySelector('.government-filters')");
            const before = received.length, times = [];
            for (const [width, height] of [...widths.map(w => [w, 900]), [667, 375], [844, 390], [820, 600], [821, 600]]) {
                await dimensions(width, height);
                if (width <= 820) await open(".site-menu-toggle");
                await evaluate("document.querySelector('[aria-controls=nav-government]').focus()");
                const start = performance.now();
                await enter();
                await waitFor("document.querySelector('#nav-government').getClientRects().length > 0");
                times.push(Math.round(performance.now() - start));
                if (width === 1440 || width === 320) {
                    await command("Input.dispatchKeyEvent", { type: "rawKeyDown", key: "Tab", code: "Tab", windowsVirtualKeyCode: 9 });
                    await command("Input.dispatchKeyEvent", { type: "keyUp", key: "Tab", code: "Tab", windowsVirtualKeyCode: 9 });
                    await waitFor("document.activeElement === document.querySelector('#nav-government a')");
                    const { nodes } = await command("Accessibility.getFullAXTree");
                    const name = await evaluate("document.querySelector('[aria-controls=nav-government]').textContent.trim()");
                    assert.ok(nodes.some(n => n.role?.value === "button" && n.name?.value === name &&
                        n.properties.some(p => p.name === "expanded" && p.value.value)));
                    assert.ok(nodes.filter(n => n.role?.value === "navigation" && n.name?.value).length >= 2);
                    await screenshot(`navigation-${locale}-${width}`);
                }
                assert.ok(await evaluate(`(() => {
                    const menu = document.querySelector('#nav-government');
                    const links = [...menu.querySelectorAll('a')];
                    links.at(-1).focus();
                    const rect = links.at(-1).getBoundingClientRect();
                    return links.length === 24 && rect.bottom <= innerHeight + 1 && rect.top >= 0 &&
                        links.every(a => a.offsetHeight >= 44 && a.scrollWidth <= a.clientWidth + 1) &&
                        document.documentElement.scrollWidth <= innerWidth && menu.scrollWidth <= menu.clientWidth;
                })()`), locale + " menu at " + width);
                await escape();
                await waitFor("document.querySelector('#nav-government').hidden && document.activeElement.getAttribute('aria-controls') === 'nav-government'");
                if (width <= 820) {
                    await escape();
                    await waitFor("document.activeElement.matches('.site-menu-toggle[aria-expanded=false]')");
                }
            }
            assert.deepEqual(received.slice(before).filter(r => r.url.includes("/data/")), []);
            await open('[aria-controls=nav-government]');
            await evaluate("document.querySelector('#site-language').focus()");
            await waitFor("document.querySelector('#nav-government').hidden");
            await open('[aria-controls=nav-government]');
            await open('main h1');
            await waitFor("document.querySelector('#nav-government').hidden");
            await openGovernment("reports");
            await waitFor("document.querySelector('.breadcrumb [aria-current=page]') && location.pathname.endsWith('/reports')");
            await evaluate("history.back()");
            await waitFor("location.search === '?source=nav' && document.querySelector('#nav-government [aria-current=page]')?.pathname.endsWith('/investigations')");
            await evaluate("history.forward()");
            await waitFor("document.querySelector('#nav-government [aria-current=page]')?.pathname.endsWith('/reports')");
            await go("government/cases/unlisted-test-value");
            assert.ok(await evaluate("document.querySelector('.breadcrumb a[href$=cases]') && !document.querySelector('.breadcrumb').textContent.includes('unlisted-test-value')"));
            await go("government");
            await waitFor("document.querySelector('.government-grid')");
            await evaluate("document.querySelector('.skip-link').focus()");
            await enter();
            await waitFor("document.activeElement.id === 'main-content'");
            await dimensions(1440, 900);
            await screenshot(`dashboard-${locale}`);
            if (json("manifest.json").editorial?.discovery) {
                for (const country of ["DK", "DE"]) {
                    const { id } = json("incidents/" + country + ".json").find(row => row.schemaVersion === 2);
                    await go("incidents");
                    await waitFor("document.querySelector('.filter-search input')");
                    await field(".filter-search input", id, "input");
                    await waitFor(`document.querySelector('.incident-title small')?.textContent === '${id}'`);
                    await open(`a[href="incident/${id}"]`);
                    await waitFor(`location.pathname.endsWith('/incident/${id}') && document.querySelector('main h1')`);
                }
            }
            console.log({ locale, viewports: times.length, menuMs: times });
        }
        assert.deepEqual(javascriptErrors, []);
        return;
    }
    if (engineeringOnly) {
        const locales = ["en-US", "da-DK"];
        const sizes = [...widths.map(w => [w, w < 481 ? 844 : 900]), [667, 375], [844, 390]];
        for (const locale of locales) {
            const start = citizenRequests.length;
            await go("engineering");
            await field("#site-language", locale);
            const title = locale === "da-DK" ? "Teknik" : "Engineering";
            await waitFor(`document.querySelector("main h1").textContent === "${title}"`);
            assert.equal(await evaluate('document.querySelector("#nav-developer [href=engineering]").textContent'), title);
            const reads = citizenRequests.slice(start).filter(url => url.includes("/data/"));
            assert.ok(reads.length <= 3 && reads.every(url => /\/data\/(manifest|locales\/index|engineering-v1)\.json/.test(url)), reads);
            await command("Network.emulateNetworkConditions", { offline: true, latency: 0, downloadThroughput: -1, uploadThroughput: -1 });
            const count = await evaluate('document.querySelectorAll("main details").length');
            const evidence = json("engineering-v1.json");
            const runs = [evidence.attempt, evidence.previous].filter(Boolean).length;
            assert.equal(count, evidence.projects.length + 4 + runs + Number(!!evidence.repository) +
                Number(json("manifest.json").datasets.some(name => ["research-v1.json", "research-index-v1.json"].includes(name))));
            const format = n => n.toLocaleString(locale);
            const total = evidence.languages.reduce((n, l) => n + l.production + l.tests, 0);
            assert.deepEqual(await evaluate("Array.from(document.querySelectorAll('.repository-status'), el => el.querySelectorAll('dt').length)"), [7, 7, 7]);
            const rows = await evaluate("Array.from(document.querySelectorAll('.repository-status'), el => el.textContent)");
            assert.ok(rows[0].includes(evidence.source.commit) && rows[0].includes(evidence.source.revision));
            assert.ok(!rows.join("").includes("6.24") && !rows.join("").includes("f45c9956cb35"));
            const pageText = await evaluate("document.querySelector('main').textContent");
            assert.ok(pageText.includes(locale === "da-DK" ? "Eksporttidspunkt" : "Export time"));
            const section = await evaluate("document.querySelector('.repository-status').closest('section').textContent");
            assert.ok(!/18 (December|december) 2026/.test(section));
            for (const [index, field] of [[1, "editorial"], [2, "research"]]) {
                const pack = json("manifest.json")[field];
                if (pack) assert.ok(rows[index].includes(pack.version) && rows[index].includes(pack.revision));
                else assert.ok(rows[index].includes(locale === "da-DK" ? "Dokumentation mangler" : "Evidence unavailable"));
            }
            const research = json("manifest.json").research;
            if (research?.discovery) {
                const status = await evaluate("document.querySelectorAll('.repository-status')[2].textContent");
                for (const value of [research.observed, research.revision, research.sha256, research.lockSha256])
                    assert.ok(status.includes(value), "Missing trusted research identity");
            }
            const editorial = json("manifest.json").editorial;
            if (editorial?.discovery) {
                const status = await evaluate("document.querySelectorAll('.repository-status')[1].textContent");
                for (const value of [editorial.observed, editorial.revision, editorial.sha256, editorial.lockSha256])
                    assert.ok(status.includes(value), "Missing trusted editorial identity");
            }
            const bars = await evaluate(`Array.from(document.querySelectorAll(".source-list li"), li => ({
                name: li.dataset.language, share: li.querySelector("b").textContent,
                widths: Array.from(li.querySelectorAll("i"), el => parseFloat(el.style.width)),
                values: Array.from(li.querySelectorAll(".source-values span"), el => el.textContent)
            }))`);
            assert.equal(bars.length, evidence.languages.length);
            for (const l of evidence.languages) {
                const bar = bars.find(item => item.name === l.language);
                assert.ok(bar.values[0].endsWith(format(l.production)) && bar.values[1].endsWith(format(l.tests)));
                if (l.files != null) assert.ok(bar.values[2].startsWith(format(l.files) + " "));
                if (total) {
                    const share = (100 * (l.production + l.tests) / total).toLocaleString(locale,
                        { minimumFractionDigits: 1, maximumFractionDigits: 1 });
                    assert.equal(bar.share, share + "%");
                    for (const [i, n] of [l.production, l.tests].entries())
                        assert.ok(Math.abs(bar.widths[i] - 100 * n / total) < 0.0001);
                }
            }
            if (evidence.attempt?.coverage) {
                const c = evidence.attempt.coverage;
                for (const fraction of [format(c.covered) + "/" + format(c.lines), format(c.taken) + "/" + format(c.branches)])
                    assert.ok(await evaluate('document.querySelector("main").textContent.includes(' + JSON.stringify(fraction) + ')'));
            }
            if (evidence.browser?.checks)
                assert.ok(await evaluate('document.querySelector("main").textContent.includes(' + JSON.stringify(evidence.browser.checks.version) + ')'));
            assert.ok(await evaluate('document.querySelector("main").textContent.includes(' + JSON.stringify(evidence.source.revision) + ')'));
            for (const suite of evidence.attempt?.suites ?? []) {
                const expected = suite.passed.toLocaleString(locale) + (locale === "da-DK" ? " best" : " passed");
                assert.ok(await evaluate('document.querySelector("main").textContent.includes(' + JSON.stringify(expected) + ')'));
            }
            assert.ok(await evaluate('document.querySelector("main").textContent.includes(' + JSON.stringify(evidence.source.commit) + ')'));
            assert.ok(await evaluate('document.querySelector("main").textContent.includes("5.16")'));
            for (let i = 0; i < count; i++) {
                await evaluate(`document.querySelectorAll("main summary")[${i}].focus()`);
                await enter();
                await waitFor(`document.querySelectorAll("main details")[${i}].open`);
            }
            const { nodes } = await command("Accessibility.getFullAXTree");
            assert.ok(nodes.some(n => n.role?.value === "heading" && n.name?.value === title));
            assert.equal(nodes.filter(n => n.role?.value === "DisclosureTriangle" && n.name?.value &&
                n.properties.some(p => p.name === "expanded" && p.value.value)).length, count);
            for (const [width, height] of sizes) {
                await dimensions(width, height);
                assert.ok(await evaluate("document.documentElement.scrollWidth <= innerWidth"), "engineering " + width);
            }
            await dimensions(1440, 900);
            assert.equal(citizenRequests.slice(start).filter(url => url.includes("/data/")).length, reads.length);
            await command("Network.emulateNetworkConditions", { offline: false, latency: 0, downloadThroughput: -1, uploadThroughput: -1 });
            console.log({ locale, requests: reads.length, disclosures: count, viewports: widths.length + 2 });
        }
        const assets = received.filter(r => r.url.startsWith(origin + prefix) && path.extname(new URL(r.url).pathname));
        assert.ok(assets.length && assets.every(r => r.status < 400), "Static response failure");
        for (const pass of [false, true]) {
            fixtureMode = pass ? "evidence-ci-pass" : "evidence-ci-fail";
            await go("engineering");
            await field("#site-language", "en-US");
            await waitFor('document.querySelector(".repository-status")?.textContent.includes("88.4")');
            const repo = await evaluate('document.querySelector(".repository-status").textContent');
            assert.ok(repo.includes("a".repeat(40)) && repo.includes("Deployment evidence unavailable"));
            assert.ok((await evaluate('document.querySelector(".repository-status a[href*=implementation]").href'))
                .endsWith("/revision-88.3-implementation.md"));
            const status = await evaluate('document.querySelector(".engineering section").textContent');
            assert.equal(status.includes("CI-verified source"), pass);
            assert.equal(await evaluate('document.querySelector(".engineering dd[role=status]").textContent'), pass ? "Verified" : "Failed");
            assert.equal(status.includes("Deployment succeeded"), false);
        }
        for (const mode of ["missing", "invalid", "failed", "deployment", "legacy", "pending", ...(json("engineering-v1.json").repository ? ["mismatch"] : [])]) {
            fixtureMode = "evidence-" + mode;
            await go("engineering");
            await field("#site-language", "en-US");
            const status = mode === "legacy" ? "Archived local verification" :
                mode === "pending" ? "Legacy CLI host 11.0.0" : mode === "deployment" ? "Deployment failed" : mode === "failed" ? "Failed · Outdated" : "Engineering evidence is unavailable";
            await waitFor('document.querySelector("main").textContent.includes(' + JSON.stringify(status) + ')');
            if (mode === "pending" || mode === "legacy") {
                assert.equal(await evaluate('document.querySelector(".engineering dd[role=status]").textContent'), "Pending verification");
                assert.equal(await evaluate('document.querySelector("main").textContent.includes("Deployment succeeded")'), false);
            }
        }
        fixtureMode = "partial-citizen";
        await go("engineering");
        await field("#site-language", "da-DK");
        await waitFor('document.querySelector("main h1").textContent === "Engineering"');
        await waitFor('document.querySelector("main").textContent.includes("<script>window.engineeringInjection")');
        assert.equal(await evaluate("window.engineeringInjection"), undefined);
        if (legacyRoot) {
            fixtureMode = "legacy-history";
            await go("engineering");
            await waitFor('document.querySelector("main h1").textContent === "Engineering"');
        }
        fixtureMode = "missing-engineering-manifest";
        await command("Page.navigate", { url: origin + prefix + "engineering?missing" });
        await waitFor('document.querySelector("main [role=alert]") && document.querySelectorAll("main details").length === 4');
        fixtureMode = "";
        await go("engineering");
        assert.equal(await evaluate('document.querySelectorAll("main [role=alert]").length'), 0);
        assert.deepEqual(javascriptErrors, []);
        engineeringResult = { engine: "Chromium", version: product.split("/")[1], route: "/engineering",
            locales, sizes: sizes.map(pair => pair.join("x")), errors: javascriptErrors.length,
            assets: new Set(assets.map(r => r.url.split("?")[0])).size };
        return;
    }
    if (pressOnly) {
        const pages = json("government/reports/index.json").pages;
        const layout = async () => {
            for (const [width, height] of [...widths.map(w => [w, w < 481 ? 844 : 900]), [667, 375], [844, 390]]) {
                await dimensions(width, height);
                assert.ok(await evaluate("document.documentElement.scrollWidth <= innerWidth"), "press " + width);
            }
            await dimensions(1440, 900);
        };
        for (const locale of ["en-US", "da-DK"]) {
            await go("government");
            await field("#site-language", locale);
            const start = performance.now(), before = citizenRequests.length;
            await openGovernment("press");
            await waitFor('document.querySelector("[data-report]") && document.querySelector("#reviewed-history select")');
            const loadMs = Math.round(performance.now() - start);
            const reads = citizenRequests.slice(before).filter(url => url.includes("/data/"));
            assert.ok(reads.length <= 9);
            assert.equal(await evaluate('document.querySelector("main h1").textContent'),
                locale === "da-DK" ? "Den Daglige Bureaukrat" : "The Daily Bureaucrat");
            await evaluate('document.querySelector("#reviewed-history summary").focus()');
            await enter();
            await waitFor('document.querySelector("#reviewed-history details[open]")');
            await field("#reviewed-history select", "DK");
            await waitFor('document.querySelector("#reviewed-history select")?.value === "DK"');
            await field("#reviewed-history input", "2026-06-05");
            await waitFor('document.querySelector("#reviewed-history a[href*=DK-1849]")');
            assert.equal(await evaluate('document.querySelectorAll("#reviewed-history [data-report], .edition a[href*=incident]").length'), 0);
            await open(".edition summary");
            await waitFor('document.querySelector(".edition details[open] [data-report]")');
            await layout();
            for (const desk of ["press", "gazette"]) {
                const seen = new Set();
                for (const [i, page] of pages.entries()) {
                    await navigate("government/" + desk + "?batch=" + (i + 1));
                    if (desk === "gazette") await waitFor('document.querySelector(".edition details[open]") && !document.querySelector("#reviewed-history")');
                    const expected = json("government/" + page.path).map(row => row.id);
                    await waitFor('document.querySelector("[data-report]")?.dataset.report === ' + JSON.stringify(expected[0]));
                    const ids = await evaluate('Array.from(document.querySelectorAll("[data-report]"), row => row.dataset.report)');
                    assert.deepEqual(ids, expected);
                    for (const id of ids) { assert.ok(!seen.has(id)); seen.add(id); }
                }
                assert.equal(seen.size, json("government/manifest.json").reports);
                await layout();
            }
            await navigate("government/status");
            await waitFor('document.querySelector("#fictional-status")');
            const allocated = json("government/agencies.json").reduce((total, agency) => total + agency.allocated, 0);
            assert.equal(await evaluate('document.querySelector("#fictional-status dd:nth-of-type(3)").textContent.split(" ")[0]'),
                String(allocated));
            await layout();
            await navigate("government/jobs");
            await waitFor('document.querySelector("#local-office button")');
            const count = citizenRequests.length;
            await evaluate('document.querySelector("#local-office button").focus()');
            assert.notEqual(await evaluate("getComputedStyle(document.activeElement).outlineStyle"), "none");
            await enter();
            await open("#local-office button + button");
            await waitFor('document.querySelectorAll("#local-office blockquote").length === 2');
            await layout();
            assert.deepEqual(citizenRequests.slice(count), []);
            const doc = json("government/documents/pages/000001.json")[0];
            await navigate("government/documents/" + doc.id);
            await waitFor('document.querySelector("main .government-report")');
            const body = await evaluate('document.querySelector("main .government-report").textContent');
            await open("main details input[type=checkbox]");
            await waitFor('document.querySelector("main .government-report").textContent === "████████"');
            assert.ok(!await evaluate("document.querySelector('main').textContent.includes(" + JSON.stringify(body) + ")"));
            await layout();
            console.log({ locale, loadMs, requests: reads.length, pages: pages.length, viewports: widths.length + 2 });
        }
        await command("Emulation.setEmulatedMedia", { features: [{ name: "prefers-reduced-motion", value: "reduce" }] });
        for (const locale of ["en-US", "da-DK"]) {
            const da = locale === "da-DK";
            const offices = json("government/agencies.json").map(a => a.id).sort();
            assert.equal(new Set(offices).size, 11);
            await go("government/agencies");
            await field("#site-language", locale);
            await waitFor('document.querySelector(".government-organization strong")');
            assert.deepEqual(await evaluate('Array.from(document.querySelectorAll(".government-organization strong"), e => e.textContent).sort()'), offices);
            await layout();
            await screenshot("agencies-" + locale);
            for (const office of ["MSC", "MAS", "MPTS", "MDT"]) {
                await go("government/agencies/" + office);
                await waitFor('document.querySelector(".agency-detail .eyebrow")?.textContent.startsWith(' + JSON.stringify(office) + ')');
                assert.ok(await evaluate('document.querySelectorAll(".agency-detail code").length > 0'));
                assert.ok(await evaluate('document.querySelector(".agency-detail a[href*=service-examples]") !== null'));
                await screenshot("agency-" + office + "-" + locale);
                await layout();
            }
            for (const [office, count, text] of [
                ["MAS", 4, da ? "fem trin" : "five steps"],
                ["MPTS", 3, da ? "annullerer forlængelsen" : "cancels the renewal"],
                ["MDT", 3, da ? "Opbevaring afvist" : "Retention refused"]
            ]) {
                await go("government/service-examples/" + office);
                await field("#site-language", locale);
                await waitFor('document.querySelector("main h1").textContent === ' + JSON.stringify(da ? "Forsøg ved tilladelsesskranken" : "Permit counter trials"));
                assert.equal(await evaluate('document.querySelector("[data-service]").dataset.service'), office);
                assert.equal(await evaluate('document.querySelectorAll("[data-trial]").length'), count);
                assert.equal(await evaluate('document.querySelector("main [aria-current=page] [role=img]").getAttribute("aria-label")'),
                    office + (da ? " — fiktivt myndighedsemblem" : " — fictional agency emblem"));
                assert.ok(await evaluate('matchMedia("(prefers-reduced-motion: reduce)").matches'));
                await command("Network.emulateNetworkConditions", { offline: true, latency: 0, downloadThroughput: -1, uploadThroughput: -1 });
                await evaluate('document.querySelector("[data-trial] summary").focus()');
                assert.notEqual(await evaluate("getComputedStyle(document.activeElement).outlineStyle"), "none");
                await enter();
                await waitFor('document.querySelector("[data-trial][open]")');
                await evaluate('document.querySelectorAll("[data-trial]").forEach(d => d.open = true)');
                assert.ok(await evaluate('document.querySelector("[data-service]").innerText.includes(' + JSON.stringify(text) + ')'));
                await layout();
                await dimensions(320, 844);
                await screenshot(office + "-" + locale);
                await dimensions(1440, 900);
                await command("Network.emulateNetworkConditions", { offline: false, latency: 0, downloadThroughput: -1, uploadThroughput: -1 });
                console.log({ office, locale, count, offline: true, reduced: true });
            }
        }
        await command("Emulation.setEmulatedMedia", { features: [] });
        fixtureMode = "press-schedule";
        await command("Emulation.setEmulatedMedia", { features: [{ name: "prefers-reduced-motion", value: "reduce" }] });
        for (const locale of ["en-US", "da-DK"]) {
            await go("government/press?batch=1");
            await field("#site-language", locale);
            await waitFor('document.querySelector(".press-group summary")');
            await open(".edition summary");
            await evaluate('document.querySelector(".press-group summary").focus()');
            assert.notEqual(await evaluate("getComputedStyle(document.activeElement).outlineStyle"), "none");
            await command("Network.emulateNetworkConditions", { offline: true, latency: 0, downloadThroughput: -1, uploadThroughput: -1 });
            await enter();
            await waitFor('document.querySelector(".press-group[open]")');
            assert.equal(await evaluate('document.querySelectorAll(".press-group a[href*=reports]").length'), 2);
            assert.equal(await evaluate('document.querySelector(".press-reason strong").innerText'), locale === "da-DK" ? "Hvorfor nu?" : "Why now?");
            assert.equal(await evaluate('document.querySelector(".press-earlier").getAttribute("href")'),
                "government/reports/" + json("government/reports/pages/000001.json").map(r => r.id).sort()[4]);
            assert.ok(await evaluate('document.querySelector(".press-group summary").innerText.endsWith("2")'));
            await layout();
            await dimensions(320, 844);
            await screenshot("schedule-" + locale);
            await dimensions(1440, 900);
            await command("Network.emulateNetworkConditions", { offline: false, latency: 0, downloadThroughput: -1, uploadThroughput: -1 });
            console.log({ locale, schedule: true, offline: true, widths: widths.length + 2 });
        }
        await command("Emulation.setEmulatedMedia", { features: [] });
        for (const mode of ["press-duplicate", "press-large", "operations-stale"]) {
            fixtureMode = mode;
            await go("government/gazette");
            await waitFor('document.querySelector("main [role=alert] button")');
            assert.equal(await evaluate('document.querySelectorAll("[data-report]").length'), 0);
        }
        fixtureMode = "press-legacy";
        await go("government/gazette");
        await waitFor('document.querySelector("[data-report]")');
        assert.equal(await evaluate('document.querySelectorAll("[data-report] code").length'), 0);
        fixtureMode = "partial-citizen";
        await go("government/service-examples/MDT");
        await waitFor('document.querySelector("main h1").textContent === "Permit counter trials" && document.querySelector("[data-service] h2").textContent === "Ministeriet for Digital Omstilling"');
        await go("government/press");
        await waitFor('document.querySelector("main h1").textContent === "The Daily Bureaucrat" && document.querySelector(".edition")');
        fixtureMode = "no-operations";
        await go("government/press");
        await waitFor('document.querySelector("#reviewed-history select")');
        assert.equal(await evaluate('document.querySelectorAll("[data-report]").length'), 0);
        fixtureMode = "negative-allocation";
        await go("government/status");
        await waitFor('document.querySelector("main [role=alert] button")');
        assert.equal(await evaluate('!!document.querySelector("#fictional-status")'), false);
        fixtureMode = "press-failure";
        await go("government/status");
        await waitFor('document.querySelector("#publication-status .notice-warning")');
        fixtureMode = "press-stale";
        await go("government/status");
        await waitFor('document.querySelector("#publication-status [role=alert]")');
        console.log("Press failure, limits, missing government, legacy registry and locale fallback passed");
        assert.deepEqual(javascriptErrors, []);
        return;
    }
    if (operationsOnly) {
        const rows = json("government/" + json("government/cases/index.json").pages[0].path);
        const sample = rows.find(row => row.eventTypes.length > 4);
        const layout = async () => {
            for (const [width, height] of [...widths.map(w => [w, w < 481 ? 844 : 900]), [667, 375], [844, 390]]) {
                await dimensions(width, height);
                assert.ok(await evaluate("document.documentElement.scrollWidth <= innerWidth"), "operations " + width);
            }
        };
        for (const [locale, title] of [["en-US", "Operations Center"], ["da-DK", "Driftscenter"]]) {
            await dimensions(1440, 900);
            await go("government");
            await field("#site-language", locale);
            const start = performance.now();
            await openGovernment("operations");
            await waitFor('document.querySelector(".operations-window strong")');
            assert.equal(await evaluate("document.querySelector('main h1').textContent"), title);
            const windowMs = Math.round(performance.now() - start);
            const debt = rows.reduce((sum, row) => sum + Number(!row.problemSolved) + row.deadlineExtensions, 0);
            assert.ok((await evaluate("document.querySelector('.operations-window strong').textContent")).includes("= " + debt + " "));
            await open("main details summary");
            await layout();
            const before = performance.now();
            await open('main a[href="government/trace/' + sample.id + '"]');
            await waitFor('document.querySelector(".trace-child")');
            const traceMs = Math.round(performance.now() - before);
            await layout();
            await evaluate('document.querySelector(".trace-child").focus()');
            assert.notEqual(await evaluate("getComputedStyle(document.activeElement).outlineStyle"), "none");
            const count = citizenRequests.length;
            await command("Network.emulateNetworkConditions", { offline: true, latency: 0, downloadThroughput: -1, uploadThroughput: -1 });
            await enter();
            await waitFor('document.activeElement.matches(".case-trace h3") && document.querySelector(".case-trace select").value !== "0"');
            await open(".case-trace article button");
            await waitFor('document.querySelector(".case-trace select").value === "0"');
            assert.deepEqual(citizenRequests.slice(count), []);
            await command("Network.emulateNetworkConditions", { offline: false, latency: 0, downloadThroughput: -1, uploadThroughput: -1 });
            console.log({ locale, windowMs, traceMs, debt, viewports: widths.length + 2 });
        }
        for (const row of rows) {
            await navigate("government/trace/" + row.id);
            await waitFor('document.querySelector(".case-trace code")?.textContent === ' + JSON.stringify(row.id));
            assert.equal(await evaluate("document.querySelectorAll('.case-trace option').length"),
                json("government/cases/" + row.id + ".json").timeline.length);
        }
        await open('.case-trace a[href="government/operations"]');
        await waitFor('document.querySelector(".operations-window")');
        await navigate("government/cases/" + sample.id);
        await waitFor('document.querySelector("main a[href^=\'government/trace/\']")');
        await open('main a[href^="government/trace/"]');
        await waitFor('document.querySelector(".case-trace")');
        fixtureMode = "no-operations";
        await navigate("government/operations");
        await waitFor('document.querySelector("main h1").textContent === "Driftscenter" && document.querySelector("main > p:not([role])")');
        assert.equal(await evaluate("!!document.querySelector('.operations-window, .case-trace')"), false);
        fixtureMode = "split-operations";
        await go("government/operations");
        await waitFor('document.querySelectorAll(".operations-window li").length === 1');
        await open('.operations-window a[href$="batch=2"]');
        await waitFor('document.querySelectorAll(".operations-window li").length === ' + (rows.length - 1));
        await open('.operations-window a[href$="batch=1"]');
        await waitFor('document.querySelectorAll(".operations-window li").length === 1');
        fixtureMode = "partial-citizen";
        await go("government/operations");
        await waitFor('document.querySelector("main h1").textContent === "Operations Center" && document.querySelector(".operations-window")');
        for (const mode of ["operations-stale", "operations-version", "operations-large"]) {
            fixtureMode = mode;
            await go("government/operations");
            await waitFor("document.querySelector('main [role=alert] button')");
            assert.equal(await evaluate("!!document.querySelector('.operations-window')"), false);
        }
        fixtureMode = "";
        await open("main [role=alert] button");
        await waitFor('document.querySelector(".operations-window")');
        assert.deepEqual(javascriptErrors, []);
        console.log(rows.length, "case traces, fallback, offline navigation and recovery passed");
        return;
    }
    if (sandboxOnly) {
        const route = "history/what-if?country=DK&at=1849-06-05";
        const first = session;
        const ready = () => waitFor("document.querySelector('[data-branch=B]') && document.querySelector('.compiler-result details')");
        const count = slot => evaluate(`document.querySelectorAll('[data-branch=${slot}] li').length`);
        const run = async slot => {
            await evaluate(`document.querySelector('[data-branch=${slot}] .button-primary').focus()`);
            assert.notEqual(await evaluate("getComputedStyle(document.activeElement).outlineStyle"), "none");
            await enter();
            await waitFor(`document.activeElement.matches('[data-branch=${slot}] [role=status]')`);
        };
        for (const [locale, title] of [["en-US", "Constitutional sandbox"], ["da-DK", "Forfatningslaboratorium"]]) {
            await dimensions(1440, 900);
            await go("government/sandbox");
            await field("#site-language", locale);
            await waitFor('document.querySelector("main h1").textContent === ' + JSON.stringify(title));
            await run("A");
            assert.equal(await count("A"), 9);
            const start = performance.now();
            await open('main a[href="history/what-if"]');
            await waitFor("document.querySelector('.government-filters input')");
            await field(".government-filters select", "DK");
            await field(".government-filters input", "1849-06-05");
            await open(".government-filters button");
            await ready();
            const startupMs = Math.round(performance.now() - start);
            await open(".compiler-result summary");
            await waitFor("document.querySelector('.compiler-result details[open] a')");
            const history = await evaluate("document.querySelector('.compiler-result').innerText");
            const storage = "JSON.stringify([localStorage, sessionStorage])";
            const initial = await evaluate(storage);
            const requests = citizenRequests.length;
            const begin = performance.now();
            await run("A");
            assert.equal(await count("B"), 0);
            for (const key of ["Crown", "ShiftSeat", "Supermajority"])
                await open("[data-branch=B] [name=" + key + "]");
            await run("B");
            const runMs = Math.round(performance.now() - begin);
            assert.equal(await count("A"), 9);
            assert.equal(await count("B"), 12);
            const strings = json("locales/index.json").find(item => item.locale === locale).strings;
            for (const [slot, outcome] of [["A", "Confidence retained"], ["B", "Confidence lost"]]) {
                const status = await evaluate(`document.querySelector('[data-branch=${slot}] [role=status]').innerText`);
                assert.ok(status.includes(strings[outcome]), status);
                assert.ok(await evaluate(`[...document.querySelectorAll('[data-branch=${slot}] li')].every(li=>li.innerText.includes(${JSON.stringify(strings.Counterfactual)}))`));
            }
            const uri = await evaluate("document.querySelector('[data-branch=B] a[download]').href");
            assert.match(uri, /^data:text\/plain;charset=utf-8;base64,/);
            const bytes = Buffer.from(uri.split(",")[1], "base64");
            assert.ok(bytes.length <= 2048);
            assert.match(bytes.toString(), /^WORLD.GOV · COUNTERFACTUAL · SIM-SANDBOX-v1 · B/);
            assert.ok(bytes.toString().includes(json("manifest.json").publicationId + " · DK · 1849-06-05"));
            assert.ok(bytes.toString().includes("Crown=True"));
            assert.equal(await evaluate("document.querySelector('.compiler-result').innerText"), history);
            assert.deepEqual(citizenRequests.slice(requests), []);
            assert.equal(await evaluate(storage), initial);
            for (const [width, height] of [...widths.map(w => [w, w < 481 ? 844 : 900]), [667, 375], [844, 390]]) {
                await dimensions(width, height);
                assert.ok(await evaluate("document.documentElement.scrollWidth <= innerWidth"), locale + " " + width);
            }
            const downloadPath = path.join(profile, locale);
            await command("Browser.setDownloadBehavior", { behavior: "allow", downloadPath }, null);
            await open("[data-branch=B] a[download]");
            const file = path.join(downloadPath, "counterfactual-B.txt");
            for (let attempt = 0; attempt < 100 && !existsSync(file); attempt++) await delay(50);
            assert.deepEqual(readFileSync(file), bytes);
            console.log({ locale, startupMs, runMs, bytes: bytes.length, viewports: widths.length + 2 });
            const { targetId: other } = await command("Target.createTarget", { url: "about:blank" }, null);
            session = (await command("Target.attachToTarget", { targetId: other, flatten: true }, null)).sessionId;
            await command("Page.enable");
            await go(route);
            await ready();
            assert.equal(await count("B"), 0);
            await run("B");
            assert.equal(await count("B"), 9);
            await command("Target.closeTarget", { targetId: other }, null);
            session = first;
            assert.equal(await count("B"), 12);
            await open("[data-branch=B] .button-secondary");
            await waitFor("!document.querySelector('[data-branch=B] a[download]')");
            assert.equal(await count("A"), 9);
            for (const key of ["Crown", "Ranked", "Seed", "FullQuorum", "Oversight", "Regional", "SecondChamber", "AppealCourt"])
                await open("[data-branch=B] [name=" + key + "]");
            await run("B");
            const decisions = await evaluate("[...document.querySelectorAll('[data-branch=B] li strong')].map(e=>e.innerText)");
            for (const [index, label] of [[1, "Accession recorded"], [2, "Authority denied"], [3, "Election unresolved"],
                [5, "Authority denied"], [7, "Action authorized"], [9, "Action authorized"], [11, "Authority denied"]])
                assert.ok(decisions[index].includes(strings[label]), decisions[index]);
            assert.equal(await count("A"), 9);
            fixtureMode = "new-publication";
            await navigate(route + "&refresh=1");
            await waitFor("document.querySelector('.experiments code')?.textContent === 'f'.repeat(64)");
            assert.equal(await count("A"), 0);
            fixtureMode = "";
            await navigate("history/what-if?country=DK&at=-0600");
            await waitFor("document.querySelector('.compiler-result .notice') && !document.querySelector('.experiment li')");
            await navigate("history/what-if?country=DK&at=0000");
            await waitFor("document.querySelector('main [role=alert]')");
            assert.equal(await evaluate("!!document.querySelector('.experiment')"), false);
        }
        fixtureMode = "partial-citizen";
        await go("government/sandbox?fallback");
        await waitFor('document.querySelector("main h1").textContent === "Constitutional sandbox" && document.querySelector(".experiment h2").textContent.includes("Kontrafaktisk")');
        for (const mode of ["legacy-compiler", "invalid-compiler"]) {
            fixtureMode = mode;
            await go(route);
            await waitFor("document.querySelector('main [role=alert]')");
            assert.equal(await evaluate("!!document.querySelector('.experiment')"), false);
        }
        fixtureMode = "";
        await open("main [role=alert] button");
        await ready();
        assert.deepEqual(javascriptErrors, []);
        console.log("Sandbox, reference, isolation, navigation, limits and recovery passed");
        return;
    }
    if (citizenOnly) {
        const route = "government/citizen";
        const ready = action => waitFor('document.querySelector("[data-action=' + action + ']")');
        const actions = ["File", "Retry", "Extend", "RetryAgain", "Refer", "Pay", "Review", "Complain", "Appeal", "AttachA", "Submit"];
        const layout = async () => assert.equal(await evaluate("document.documentElement.scrollWidth <= innerWidth"), true);
        const first = session;
        for (const [locale, title] of [["en-US", "Citizen portal"], ["da-DK", "Borgerportal"]]) {
            await dimensions(locale === "da-DK" ? 320 : 1440, locale === "da-DK" ? 568 : 900);
            const start = performance.now();
            await go(route);
            await field("#site-language", locale);
            await waitFor('document.querySelector("main h1").textContent === ' + JSON.stringify(title));
            await ready("File");
            const startupMs = Math.round(performance.now() - start);
            const storage = "JSON.stringify([localStorage, sessionStorage])";
            const initial = await evaluate(storage);
            const requests = citizenRequests.length;
            const begin = performance.now();
            for (const [index, action] of actions.entries()) {
                await ready(action);
                assert.equal(await evaluate("!!document.querySelector('.citizen-desk input, .citizen-desk textarea, [download^=fictional-permit]')"), false);
                await evaluate(`document.querySelector('[data-action=${action}]').focus()`);
                assert.notEqual(await evaluate("getComputedStyle(document.activeElement).outlineStyle"), "none");
                if (action === "Pay")
                    await evaluate("(() => { const b = document.activeElement; b.click(); b.click(); })()");
                else await enter();
                assert.equal(await evaluate("document.querySelectorAll('.progress-steps [aria-current=step]').length"), 1);
                await waitFor(`document.querySelectorAll('.citizen-desk .case-journal li').length === ${index + 1}`);
                await waitFor("document.activeElement.matches('.citizen-desk [role=status]')");
                await layout();
            }
            const journeyMs = Math.round(performance.now() - begin);
            assert.equal(await evaluate("document.querySelectorAll('[data-action]').length"), 0);
            const files = await evaluate("[...document.querySelectorAll('.citizen-desk a[download]')].map(a => [a.download,a.href])");
            assert.equal(files.length, 2);
            const sizes = {};
            const downloadPath = path.join(profile, locale);
            await command("Browser.setDownloadBehavior", { behavior: "allow", downloadPath }, null);
            for (const [name, uri] of files) {
                assert.match(uri, /^data:text\/plain;charset=utf-8;base64,/);
                const bytes = Buffer.from(uri.split(",")[1], "base64");
                assert.ok(["fictional-permit.txt", "fictional-case.txt"].includes(name));
                const file = path.join(downloadPath, name);
                await open('[download="' + name + '"]');
                for (let attempt = 0; attempt < 100 && !existsSync(file); attempt++) await delay(50);
                assert.deepEqual(readFileSync(file), bytes);
                sizes[name] = bytes.length;
                assert.ok(bytes.length <= 8192);
                const text = bytes.toString();
                assert.ok(text.startsWith("WORLD.GOV · FICTION · SIM-APP-001"));
                assert.ok(text.includes("2028-01-01") && text.includes(locale === "da-DK" ? "84,01" : "84.01"));
                if (name === "fictional-case.txt") assert.equal(text.match(/^\d+\. /gm).length, 11);
            }
            assert.deepEqual(Object.keys(sizes).sort(), ["fictional-case.txt", "fictional-permit.txt"]);
            assert.deepEqual(citizenRequests.slice(requests), []);
            assert.equal(await evaluate(storage), initial);
            for (const [width, height] of [...widths.map(w => [w, w < 481 ? 844 : 900]), [667, 375], [844, 390]]) {
                await dimensions(width, height);
                await layout();
            }
            console.log({ locale, startupMs, journeyMs, sizes, viewports: widths.length + 2 });
            const { targetId: other } = await command("Target.createTarget", { url: "about:blank" }, null);
            session = (await command("Target.attachToTarget", { targetId: other, flatten: true }, null)).sessionId;
            await command("Page.enable");
            await go(route);
            await ready("File");
            await open("[data-action=File]");
            await ready("Refer");
            await command("Target.closeTarget", { targetId: other }, null);
            session = first;
            assert.equal(await evaluate("document.querySelectorAll('.citizen-desk .case-journal li').length"), 11);
            await open(".citizen-desk button.button-secondary");
            await ready("File");
            assert.equal(await evaluate("document.querySelectorAll('.citizen-desk a').length"), 0);
            await open("[data-action=File]");
            await ready("Refer");
            await navigate("government/cases");
            await waitFor("!document.querySelector('.citizen-desk')");
            await evaluate("history.back()");
            await ready("File");
            await open("[data-action=File]");
            await ready("Refer");
            await command("Page.reload");
            await ready("File");
        }
        fixtureMode = "partial-citizen";
        await go(route + "?fallback");
        await ready("File");
        await waitFor(`document.querySelector("main h1").textContent === "Citizen portal" && document.querySelector("[data-action=File]").textContent.includes("Ansøg")`);
        await open("[data-action=File]");
        await ready("Refer");
        await waitFor("document.querySelector('.citizen-desk [role=alert]') && !document.querySelector('.citizen-desk a')");
        assert.deepEqual(javascriptErrors, []);
        console.log("Citizen isolation, navigation, fallback and resource checks passed");
        return;
    }
    if (scaleData) {
        const constrained = process.env.WORLDGOV_BROWSER_CONSTRAINED === "1";
        const viewport = constrained ? [390, 844] : [1440, 900];
        await dimensions(...viewport);
        if (constrained) {
            await command("Network.emulateNetworkConditions", { offline: false, latency: 60,
                downloadThroughput: 1_875_000, uploadThroughput: 625_000, connectionType: "cellular4g" });
            await command("Emulation.setCPUThrottlingRate", { rate: 2 });
        }
        await command("Page.addScriptToEvaluateOnNewDocument", { source: "performance.setResourceTimingBufferSize(2000)" });
        const { countries, datasets } = json("manifest.json");
        const country = countries[0];
        const incident = json(`incidents/${country}.json`)[0].id;
        const time = async run => {
            const start = performance.now();
            await run();
            return Math.round(performance.now() - start);
        };
        const resourceMetrics = timings => ({
            requests: timings.length, networkRequests: timings.filter(([, transfer]) => transfer > 0).length,
            transferred: timings.reduce((sum, [, transfer]) => sum + transfer, 0),
            decoded: timings.reduce((sum, [, , decoded]) => sum + decoded, 0),
            paths: timings.map(([url]) => url)
        });
        const dataResources = `performance.getEntriesByType('resource').filter(entry =>
            entry.name.startsWith(location.origin + '/World.GOV/data/'))`;
        const dataTimings = () => evaluate(`${dataResources}.map(entry =>
            [new URL(entry.name).pathname.split('/data/')[1], entry.transferSize, entry.decodedBodySize])`);
        const routes = {};
        const route = async (name, run, expected) => {
            const count = (await dataTimings()).length;
            const ms = await time(async () => {
                await run();
                if (expected?.length) await waitFor(`${dataResources}.length >= ${count + expected.length}`);
            });
            const data = resourceMetrics((await dataTimings()).slice(count));
            if (expected) assert.deepEqual([...data.paths].sort(), [...expected].sort(), `${name} data dependencies`);
            routes[name] = { ms, ...data };
            return ms;
        };
        const landing = async () => {
            received.length = 0;
            const previousDocument = await evaluate("performance.timeOrigin");
            const homeMs = await time(async () => {
                await go("");
                await waitFor(`performance.timeOrigin !== ${previousDocument} && document.querySelector('.incident-list a') !== null`);
            });
            const responses = received.filter(r => r.url.startsWith(origin + prefix + "data/"));
            assert.ok(responses.every(r => r.status === 200));
            const data = resourceMetrics(await dataTimings());
            assert.deepEqual([...data.paths].sort(), ["catalog/landing.json", "locales/index.json", "manifest.json"]);
            assert.equal(responses.length, 3);
            return { homeMs, startupMs: await evaluate("performance.getEntriesByType('resource').find(entry => entry.name.includes('/data/manifest.json'))?.startTime"),
                ...data };
        };
        const cold = await landing();
        const warm = await landing();
        const directoryMs = await route("directory", async () => {
            await navigate("countries");
            const expected = json("manifest.json").datasets.includes("catalog/landing.json") ? Math.min(countries.length, 24) : countries.length;
            await waitFor(`document.querySelectorAll('.country-card').length === ${expected}`);
        }, ["manifest.json", "catalog/countries.json"]);
        const countryMs = await route("country", async () => {
            await open(`.country-card a[href="country/${country}"]`);
            await waitFor(`document.querySelector('main h1')?.textContent.includes('${country}') && document.querySelector('.incident-row')`);
        }, ["manifest.json", `incidents/${country}.json`]);
        const incidentMs = await route("incident", async () => {
            await navigate("incident/" + incident);
            await waitFor("document.querySelector('.sources-panel .source-row')");
        });
        if (hasPostmortems) {
            const first = "QAA-PM-FIXTURE", second = "QAB-PM-FIXTURE";
            await route("postmortemDirectory", async () => {
                await navigate(postmortemDirectory);
                await waitFor(`document.querySelectorAll('.postmortem-directory li').length === ${countries.length}`);
            }, ["manifest.json", postmortemIndex]);
            await route("postmortemDetail", async () => {
                await navigate(postmortemRoute(first));
                await waitFor(`document.querySelector('[data-postmortem-section=interpretations]')?.textContent.includes('Synthetic second account')`);
                assert.ok(await evaluate(`Array.from(document.querySelectorAll('[data-postmortem-section=interpretations] a'))
                    .some(a => a.href.endsWith('SRC-QAB-FIXTURE-001')) &&
                    document.querySelector('[data-postmortem-section=impact]').textContent.includes('no usable impact measurement') &&
                    document.querySelector('.postmortem-report a[href*="history/graph?node="]').textContent.includes('QAA-ENTITY-FIXTURE-OFFICE') &&
                    document.querySelector('.postmortem-report').textContent.includes('QAA-REL-FIXTURE-DISPUTED')`));
            }, ["manifest.json", postmortemData(first)]);
            await route("postmortemComparison", async () => {
                await navigate(postmortemRoute(first, second));
                await waitFor("document.querySelectorAll('.postmortem-report').length === 2");
                assert.ok(await evaluate(`[...document.querySelectorAll('.postmortem-report header')].every((item, i) =>
                    item.textContent.includes(['Synthetic setting QAA', 'Synthetic setting QAB'][i]))`));
            }, ["manifest.json", postmortemData(second)]);
            await route("postmortemFiction", async () => {
                await open(".postmortem-fiction summary");
                await waitFor(`document.querySelector('.postmortem-fiction[open] a[href="government/patterns#ADP-901"]')`);
            }, []);
            assert.ok(await evaluate(`document.documentElement.scrollWidth <= ${viewport[0] + 1}`), "Postmortems overflow the viewport.");
        }
        const historyMs = await route("historicalState", async () => {
            await navigate("history/state?country=" + country + "&at=1400");
            await waitFor("document.querySelector('.historical-result')");
            if (datasets.includes(`history/${country}.json`)) {
                await waitFor(`document.querySelector('.historical-result').textContent.includes('Synthetic later period')`);
            }
        }, ["manifest.json", ...datasets.filter(path => path === `history/${country}.json`)]);
        if (hasCompiler) {
            await route("museumLanding", async () => {
                await navigate("museum");
                await waitFor("document.querySelector('.museum-filters select option[value=QAA]')");
            }, ["manifest.json"]);
            await route("museumDiagram", async () => {
                await navigate("museum?country=QAA&at=1400-05-01");
                await waitFor(`document.querySelector('.museum-period .museum-branches') &&
                    document.querySelector('.museum-period h3').textContent === 'Synthetic later period'`);
            }, ["manifest.json", compilerData("QAA")]);
            const museumSection = ".museum-section-control select";
            await route("museumTimeline", async () => {
                await field(museumSection, "Timeline");
                await waitFor("document.querySelector('.museum-timeline li a')");
                assert.ok(await evaluate("document.querySelectorAll('.museum-timeline > li').length <= 10"));
            }, []);
            await route("museumGeography", async () => {
                await field(museumSection, "Geography");
                await waitFor("document.querySelector('.museum-snapshot a[href=\"registry?area=XAA&at=-0600\"]')");
                assert.ok(await evaluate("!document.querySelector('.registry-canvas')"));
            }, []);
            await route("museumComparison", async () => {
                await navigate("museum?country=QAA&at=1400-05-01&compare=0900&with=QAB");
                await waitFor("document.querySelectorAll('.museum-snapshot').length === 2 && document.querySelector('.museum-changes li')");
            }, ["manifest.json", compilerData("QAB")]);
            await field(museumSection, "Relationships");
            await waitFor(`Array.from(document.querySelectorAll('.museum-relationship summary'))
                .some(node => node.textContent.includes('Disputed'))`);
            const dispute = await evaluate(`(() => {
                const row = Array.from(document.querySelectorAll('.museum-relationship')).find(node => node.querySelector('summary').textContent.includes('Disputed'));
                row.open = true;
                return { text: row.textContent, sources: row.querySelectorAll('.historical-sources a').length };
            })()`);
            assert.match(dispute.text, /Timing unknown.*Two invented accounts disagree/s);
            assert.equal(dispute.sources, 2);
            assert.ok(await evaluate(`document.documentElement.scrollWidth <= ${viewport[0] + 1}`), "The museum overflows.");
            await route("compilerComparison", async () => {
                await navigate(compilerRoute(country, "0900") + "&compare=1400-05-01");
                await waitFor("document.querySelectorAll('.compiler-result').length === 2");
            }, ["manifest.json"]);
            await route("compilerRelationships", async () => {
                await field(".compiler-result select", "Relationships");
                await waitFor("document.querySelector('.compiler-result details')");
            }, []);
            const edgeCount = json(compilerData(country)).relationships.length;
            if (edgeCount > 20) {
                const first = await evaluate("document.querySelector('.compiler-result summary').textContent");
                await evaluate("document.querySelector('.compiler-result .pagination button:last-child').focus()");
                await enter();
                await waitFor(`document.querySelector('.compiler-result summary').textContent !== ${JSON.stringify(first)}`);
                assert.equal(await evaluate("document.querySelectorAll('.compiler-result:first-child details').length"), 20);
            }
            assert.ok(await evaluate("document.documentElement.scrollWidth") <= viewport[0] + 1,
                "The historical compiler overflows the viewport.");
        }
        const searchMs = await route("search", async () => {
            await navigate("incidents");
            await waitFor("document.querySelector('.incident-table-row')");
        }, ["manifest.json", "catalog/incidents.json"]);
        const incidentFilterMs = await route("incidentFilter", async () => {
            await field(".filter-search input", incident, "input");
            await waitFor(`document.querySelectorAll('.incident-table-row').length === 1 &&
                document.querySelector('.incident-table-row').getAttribute('href') === 'incident/${incident}'`);
        }, []);
        await field(".filter-search input", "", "input");
        await waitFor("document.querySelectorAll('.incident-table-row').length > 1");
        const dateFilterMs = await route("dateFilter", async () => {
            await field(".filter-year input", "900", "input");
            await waitFor("document.querySelector('.incident-table-row .incident-date')?.textContent.includes('900')");
        }, []);
        const queue = await evaluate("document.documentElement.scrollWidth");
        assert.ok(queue <= viewport[0] + 1, "The synthetic incident list overflows.");
        const timelineMs = await route("timeline", async () => {
            await navigate("history");
            await waitFor("document.querySelector('.timeline-entry')");
        }, ["manifest.json", "catalog/timeline.json"]);
        if (json("manifest.json").datasets.includes("catalog/landing.json") && countries.length > 24) {
            const first = await evaluate("document.querySelector('.timeline-entry a').getAttribute('href')");
            await evaluate("document.querySelector('.timeline-panel .pagination button:last-child').focus()");
            await enter();
            await waitFor(`document.querySelector('.timeline-entry a').getAttribute('href') !== ${JSON.stringify(first)}`);
            assert.equal(await evaluate("document.querySelectorAll('.timeline-entry').length"), 24);
            await navigate("countries");
            await waitFor("document.querySelectorAll('.country-card').length === 24");
            await open(".pagination button:last-child");
            await waitFor(`!document.querySelector('.country-card a[href="country/${country}"]')`);
            assert.equal(await evaluate("document.querySelectorAll('.country-card').length"), 24);
        }
        if (graphIndex) {
            const node = "Institution:QAA-ENTITY-FIXTURE-OFFICE";
            const home = graphRoute(node);
            await route("graphDirect", async () => {
                await navigate(home);
                await waitFor("document.querySelectorAll('.historical-graph-edges li.historical-entry').length === 3");
            }, ["manifest.json", graphIndex, `${graphPrefix}nodes/${graphKey(node).slice(0, 2)}.json`, graphAdjacency(node, 1)]);
            assert.ok(await evaluate("document.querySelector('.historical-graph-edges').textContent.includes('Two invented accounts disagree')"));
            await route("graphDisputed", async () => {
                await navigate(home + "&evidence=Disputed");
                await waitFor("document.querySelectorAll('.historical-graph-edges li.historical-entry').length === 1");
            }, ["manifest.json"]);
            await route("graphCrossCountry", async () => {
                await navigate(home + "&direction=Outgoing&cross=1&reviewed=1");
                await waitFor("document.querySelector('.historical-graph-edges h3')?.textContent.includes('Influenced')");
            }, ["manifest.json"]);
            const dense = "Institution:QAA-ENTITY-DENSE-00";
            if (existsSync(path.join(dataRoot, graphAdjacency(dense, 2)))) {
                await route("graphHighDegree", async () => {
                    await navigate(graphRoute(dense) + "&direction=Outgoing");
                    await waitFor("document.querySelectorAll('.historical-graph-edges li.historical-entry').length === 32");
                }, ["manifest.json", `${graphPrefix}nodes/${graphKey(dense).slice(0, 2)}.json`, graphAdjacency(dense, 1)]);
                const next = '.historical-panel nav a[href*="page=2"]';
                await route("graphNextPage", async () => {
                    await evaluate(`document.querySelector(${JSON.stringify(next)}).focus()`);
                    await enter();
                    await waitFor("document.querySelectorAll('.historical-graph-edges li.historical-entry').length === 11");
                }, ["manifest.json", graphAdjacency(dense, 2)]);
                await route("graphDense", async () => {
                    await navigate(graphRoute(dense) + "&depth=4");
                    await waitFor("document.querySelector('.historical-panel')?.textContent.includes('traversal reached a work')");
                });
                const data = routes.graphDense;
                assert.ok(data.requests <= 27 && data.decoded <= 24 * 1024 * 1024 + 512 * 1024 + 4096);
                assert.ok(data.paths.every(file => file === "manifest.json" || file.startsWith(graphPrefix)));
                assert.ok(await evaluate("document.querySelector('.historical-panel').textContent.includes('directed cycle')"));
            }
            assert.ok(await evaluate(`document.documentElement.scrollWidth <= ${viewport[0] + 1}`), "The graph overflows.");
        }
        let registryMs;
        if (hasRegistry) {
            registryMs = await route("registry", async () => {
                await navigate("registry");
                await waitFor(`${mapReady} && document.querySelector('.registry-area')`);
            }, ["manifest.json", registryIndex, registryGeometry]);
            await route("registryPlace", async () => {
                await navigate("registry?area=XAA&at=-0600");
                await waitFor(`${mapReady} && document.querySelector('.registry-places a[href="incident/QAA-0600-001"]')`);
            }, ["manifest.json"]);
            await route("registryFallback", async () => {
                await navigate("registry?area=country-QAB");
                await waitFor(`document.querySelector('[data-area=country-QAB][aria-pressed=true]') &&
                    document.querySelector('.registry-selection').textContent.includes('Reference geography is unavailable') &&
                    document.querySelector('.registry-selection a[href="country/QAB"]')`);
                if (datasets.includes("history/QAB.json")) await waitFor("document.querySelector('.registry-periods')");
            }, ["manifest.json", ...datasets.filter(path => path === "history/QAB.json")]);
            assert.ok(await evaluate(`document.documentElement.scrollWidth <= ${viewport[0] + 1}`), "The synthetic registry overflows.");
            assert.ok(await evaluate("document.querySelectorAll('.registry-area').length <= 12"), "The registry list did not paginate.");
        }
        let governmentMetadata = ["government/manifest.json", "government/agencies.json"];
        for (const family of ["cases", "reports"]) {
            const index = json(`government/${family}/index.json`);
            if (index.pages.length < 2) continue;
            const notice = "main .notice-info:has(> button)";
            const pager = notice + " > button";
            await route(`${family}FirstPage`, async () => {
                await navigate(`government/${family}`);
                await waitFor(`document.querySelector('${notice}')?.textContent.includes('${index.pages[0].count} /')`);
            }, ["manifest.json", ...governmentMetadata, `government/${family}/index.json`, "government/" + index.pages[0].path]);
            governmentMetadata = [];
            await route(`${family}NextPage`, async () => {
                await open(pager);
                const loaded = index.pages[0].count + index.pages[1].count;
                await waitFor(index.pages.length === 2 ? `!document.querySelector('${pager}')` :
                    `document.querySelector('${notice}')?.textContent.includes('${loaded} /')`);
            }, ["government/" + index.pages[1].path]);
        }
        assert.deepEqual(javascriptErrors, []);
        const { processInfo } = await command("SystemInfo.getProcessInfo", {}, null);
        const renderers = processInfo.filter(process => process.type === "renderer").map(process => process.id);
        let rendererPeakBytes;
        if (renderers.length && process.platform === "win32") {
            rendererPeakBytes = Number(execFileSync("powershell.exe", ["-NoProfile", "-Command",
                `(Get-Process -Id ${renderers.join(",")} -ErrorAction SilentlyContinue | Measure-Object PeakWorkingSet64 -Maximum).Maximum`],
                { encoding: "utf8", windowsHide: true }).trim());
        } else if (renderers.length && process.platform === "linux") {
            rendererPeakBytes = Math.max(...renderers.map(id =>
                Number(readFileSync(`/proc/${id}/status`, "utf8").match(/^VmHWM:\s+(\d+)/m)?.[1]) * 1024));
        }
        console.log(JSON.stringify({ countries: countries.length, viewport: viewport.join("x"), constrained, cold, warm,
            directoryMs, countryMs, incidentMs, historyMs, timelineMs, searchMs, incidentFilterMs, dateFilterMs, registryMs, routes, rendererPeakBytes }));
        return;
    }
    if (process.env.WORLDGOV_BROWSER_MEASURE === "1") {
        await go("");
        await waitFor("document.querySelectorAll('.incident-list a').length > 0");
        printLanding();
        return;
    }
    if (process.env.WORLDGOV_BROWSER_AUDIT === "selected") {
        for (const route of ["studio", "community", "laboratory", "engineering"]) {
            await go(route);
            for (const width of [1280, 768, 375]) {
                await dimensions(width, 860);
                await delay(80);
                await screenshot(route + "-" + width);
                assert.ok(await evaluate("document.documentElement.scrollWidth <= innerWidth"));
            }
        }
        assert.deepEqual(javascriptErrors, []);
        return;
    }
    const historyRoutes = ["history/state", "history/state?country=DK", "history/state?country=DK&at=1849-06-05",
        "history/state?country=DE&at=1949-05-23&compare=1990-10-03"];
    const registryRoutes = hasRegistry ? ["registry", "registry?area=DEU&region=Europe&at=1949-05-23",
        "registry?area=SAH&region=Africa"] : [];
    const publishedCase = firstRecord("cases");
    const caseRoutes = (canonicalPages ? [publishedCase.id] : ["APP-001", "INT-001", "EFF-001", "LAW-001"])
        .map(id => "government/cases/" + id);
    const routes = ["", "start", "countries", "country/DK", "country/DE", "history", ...historyRoutes, "incidents",
        ...(graphIndex ? [graphRoute("Incident:DE-1990-001")] : []),
        ...(hasCompiler ? [compilerRoute("DK", "1849-06-05"), compilerRoute("DE", "1949-05-23") + "&compare=1990-10-03",
            "museum", "museum?exhibit=june-constitution", "museum?exhibit=voting-rights-1915",
            "museum?country=DE&at=1990-10-03&compare=1849-06-05&with=DK", "incident/DK-1915-001?view=history"] : []),
        ...(hasLibrary ? [libraryRoute, libraryRoute + "?id=ACH-DK-SUFFRAGE", libraryRoute + "?id=CDP-FIRST-USE"] : []),
        ...(hasRegister ? [registerRoute, registerRoute + "?id=GOV-BUG-0002", registerRoute + "?id=GOV-VULN-0001"] : []),
        ...(hasPostmortems ? [postmortemDirectory, postmortemRoute(airportPostmortem),
            postmortemRoute(suffragePostmortem, airportPostmortem)] : []),
        ...registryRoutes, ...(canonicalPages ? ["incident/DE-1989-001"] : []),
        "incident/DK-2025-001", "incident/DK-1963-001", "incident/DE-1990-001", "standards", "build", "about",
        "government", "government/executive", "government/agencies", "government/agencies/DIA",
        "government/cases", ...caseRoutes, "government/cases/" + publishedCase.publicReference, "government/activity", "government/reports",
        "government/reports/" + firstRecord("reports").id, "government/investigations", "government/budgets",
        "government/deadlines", "government/news", "government/transparency",
        "government/documents/" + firstRecord("documents").id, "government/revolutions", "government/community",
        "government/patterns", "government/constitutions", "government/cases/NO-SUCH-CASE", "not-found"];
    if (process.env.WORLDGOV_BROWSER_AUDIT) {
        const picks = ["", "studio", "community", "laboratory", "engineering", "history/postmortems", "museum", "history/library", "start", "government/citizen", "government", "history", "community#leaderboard"];
        const expanded = json("catalog/incidents.json").some(i => i.id === "DK-1993-001");
        if (expanded) picks.push("incident/DK-1993-001", "incident/DE-1990-011",
            "standards?id=GOV-DK-103&country=DK", "standards?id=GOV-DE-104&country=DE");
        const languages = process.env.WORLDGOV_BROWSER_AUDIT === "locales" ? ["fr-FR", "da-DK", "en-US"] : [null];
        for (const language of languages) {
            if (language) {
                await go("laboratory");
                await field("#site-language", language);
                await waitFor("document.querySelector('main').lang === " + JSON.stringify(language));
                if (language === "fr-FR") {
                    await go("laboratory");
                    assert.equal(await evaluate("document.querySelector('main h1').innerText"), "Laboratoire");
                    await go("engineering");
                    assert.equal(await evaluate("document.querySelector('main h1').innerText"), "Engineering");
                    assert.match(await evaluate("document.querySelector('main').innerText"), /Français · fr-FR \u00b7 Available in the language menu\s+1 \/ /);
                    continue;
                }
            }
            for (const route of new Set([...picks, ...routes, "government/operations", "government/trace/" + publishedCase.id, "government/status", "government/jobs", "government/gazette", "government/press", "government/sandbox", "history/what-if"])) {
                const start = Date.now(), index = received.length;
                await go(route);
                if (language) assert.equal(await evaluate("document.querySelector('main').lang"), language, route);
                if (process.env.WORLDGOV_BROWSER_DARK === "1")
                    assert.equal(await evaluate("document.documentElement.dataset.theme"), "dark", route);
                if (expanded && route === "incidents") {
                    await waitFor("document.querySelector('.filter-search input')");
                    await field(".filter-search input", "DE-1990-011", "input");
                    await waitFor("document.querySelector('main a[href*=DE-1990-011]')");
                }
                if (expanded && route.startsWith("standards?"))
                    await waitFor("document.querySelector('.standard-content')?.innerText.includes('Fiktiv procedure')");
                if (expanded && ["incident/DK-1993-001", "incident/DE-1990-011"].includes(route)) {
                    const item = json("catalog/incidents.json").find(i => route.endsWith(i.id));
                    const title = item.translations[language]?.title ?? item.title;
                    await waitFor("document.querySelector('main').innerText.includes(" + JSON.stringify(title) + ")");
                }
                for (const width of [1280,768,375]) {
                    await dimensions(width, 860);
                    await delay(55);
                    const result = await evaluate(`[document.querySelector("main h1")?.innerText,document.documentElement.scrollWidth,document.querySelectorAll("main a").length,document.querySelectorAll("main select").length]`);
                    console.log(JSON.stringify({route,language,width,result,elapsed:Date.now()-start,requests:received.length-index}));
                    if (picks.includes(route)) await screenshot((route || "overview").replace(/[/#]/g,"-")+"-"+width);
                    assert.ok(result[1] <= width, language + " " + route + " " + width + " " + result);
                }
            }
        }
        assert.deepEqual(javascriptErrors, []);
        return;
    }
    const checkWidths = async (route, locale, variant = "") => {
        for (const [width, height] of [...widths.map(w => [w, w < 481 ? 844 : 900]), [667, 375], [844, 390]]) {
            await dimensions(width, height);
            const result = await evaluate(`(() => {
                const width = document.documentElement.clientWidth;
                const actual = document.documentElement.scrollWidth;
                const outside = Array.from(document.querySelectorAll('header *, main *')).filter(el => {
                    const box = el.getBoundingClientRect();
                    return box.width > 0 && box.right > width + 2 && el.getClientRects().length &&
                        !el.closest('pre, .skip-link, .visually-hidden');
                });
                return { width, actual, offender: outside.slice(0, 3).map(e => e.className || e.tagName).join(", ") };
            })()`);
            audit(result.actual <= width + 1, `${route || "/"} ${locale} ${variant} ${width}×${height}: ${result.actual}px (${result.offender})`);
        }
    };
    const dataPathsSince = start => received.slice(start).map(response => new URL(response.url).pathname)
        .filter(route => route.startsWith(prefix + "data/")).map(route => route.slice(prefix.length + 5)).sort();
    const checkRegistry = async () => {
        await dimensions(1440, 900);
        const start = received.length;
        const startedAt = performance.now();
        await go("registry");
        await waitFor(mapReady);
        console.log("Registry map ready:", Math.round(performance.now() - startedAt), "ms from page navigation");
        const registryPaths = dataPathsSince(start);
        audit(JSON.stringify(registryPaths) === JSON.stringify([registryGeometry, registryIndex, "locales/index.json", "manifest.json"]),
            "Registry requested unrelated data: " + registryPaths.join(", "));
        audit(received.slice(start).some(response => new URL(response.url).pathname.endsWith("/js/territorial-map.js")),
            "Registry renderer was not requested by its route");
        for (const [locale, title] of [["en-US", "Territorial Registry"], ["da-DK", "Territorialregister"]]) {
            await field("#site-language", locale);
            await waitFor(`document.querySelector('main').lang === '${locale}' && document.querySelector('main h1').textContent === '${title}'`);
        }
        await checkWidths("registry", "da-DK", "map and list");
        await field("#registry-region", "Europe");
        await field("#registry-date", "1949-05-23");
        await open(".registry-filters button");
        await waitFor("location.search.includes('region=Europe') && location.search.includes('at=1949-05-23')");
        await waitFor(mapReady);
        await evaluate("document.querySelector('.registry-canvas').focus()");
        audit(await evaluate("getComputedStyle(document.activeElement).outlineStyle !== 'none'"), "Map keyboard focus has no outline");
        await command("Input.dispatchKeyEvent", { type: "rawKeyDown", key: "Home", code: "Home", windowsVirtualKeyCode: 36 });
        await command("Input.dispatchKeyEvent", { type: "keyUp", key: "Home", code: "Home" });
        await enter();
        await waitFor("document.querySelector('[data-area=DNK][aria-pressed=true]')");
        await waitFor("document.querySelector('.registry-map-cursor').textContent.includes('Danmark')");
        const { nodes } = await command("Accessibility.getFullAXTree");
        audit(nodes.some(node => node.name?.value.includes("Danmark") && node.role?.value.includes("button") &&
            node.properties?.some(property => property.name === "pressed" && property.value.value === "true")),
            "The area list did not expose the selected area in the accessibility tree");
        await open('[data-area="DEU"]');
        await waitFor(`document.querySelector('[data-area=DEU][aria-pressed=true]') && document.querySelector('.registry-places a[href="incident/DE-1949-001"]')`);
        audit(await evaluate(`document.querySelector('.registry-selection a[href="country/DE"]') && document.querySelector('.registry-selection a[href="history/state?country=DE&at=1949-05-23"]')`),
            "Registry omitted the country or historical state link");
        const reload = await evaluate("performance.timeOrigin");
        await command("Page.reload");
        await waitFor(`performance.timeOrigin !== ${reload} && document.querySelector('[data-area=DEU][aria-pressed=true]')`);
        await waitFor(mapReady);
        await waitFor(`document.querySelector('.registry-places a[href="incident/DE-1949-001"]')`);
        await field("#registry-date", "1949-05-24");
        await open(".registry-filters button");
        await waitFor("document.querySelector('.registry-periods a')?.textContent.includes('Forbundsrepublikken før genforeningen') && !document.querySelector('.registry-places')");
        await field("#registry-date", "0000");
        await open(".registry-filters button");
        await waitFor("document.querySelector('main [role=alert]')?.textContent.includes('gyldigt')");
        audit(await evaluate("location.search.includes('at=1949-05-24')"), "An invalid date changed the active registry filter");
        await dimensions(390, 844);
        await command("Emulation.setEmulatedMedia", { features: [{ name: "prefers-reduced-motion", value: "reduce" }] });
        await waitFor("matchMedia('(prefers-reduced-motion: reduce)').matches");
        const point = await evaluate(`(() => {
            const canvas = document.querySelector('.registry-canvas');
            canvas.scrollIntoView({block:'center', behavior:'instant'});
            const {left, top, width, height} = canvas.getBoundingClientRect();
            const scale = Math.min((width-24)/82, (height-24)/43);
            return {x:left+(width-82*scale)/2+(10+27)*scale, y:top+(height-43*scale)/2+(74-56)*scale};
        })()`);
        await command("Input.dispatchTouchEvent", { type: "touchStart", touchPoints: [point] });
        await command("Input.dispatchTouchEvent", { type: "touchEnd", touchPoints: [] });
        await waitFor("document.querySelector('[data-area=DNK][aria-pressed=true]')");
        await command("Emulation.setEmulatedMedia", { features: [] });
        await go("registry?area=SWE&region=Europe");
        await waitFor(`document.querySelector('.registry-selection a[href^="https://github.com/"]')`);
        audit(!await evaluate(`!!document.querySelector('.registry-selection a[href^="country/"]')`), "Proposal displayed as a registered module");
        await go("registry?area=SAH&region=Africa");
        await waitFor("document.querySelector('.registry-selection .notice') && document.querySelector('[data-area=SAH][aria-pressed=true]')");
        await go("registry?area=missing");
        await waitFor("document.querySelector('.registry-selection [aria-live]')?.textContent.includes('ikke tilgængeligt')");
        await open(".registry-directory .pagination button:last-child");
        await waitFor("!document.querySelector('[data-area=DNK]')");
        for (const mode of ["legacy-registry", "missing-geometry", "invalid-geometry", "invalid-registry"]) {
            fixtureMode = mode;
            const before = received.length;
            await go("registry");
            if (mode === "legacy-registry") {
                await waitFor("document.querySelector('main > [role=status]')?.textContent.includes('ingen geografiske data')");
                audit(!dataPathsSince(before).some(asset => asset.startsWith("catalog/territorial-")),
                    "Older publication triggered a geography request: " + dataPathsSince(before).join(", "));
            } else if (mode === "missing-geometry") {
                await waitFor("document.querySelector('.registry-map [role=status]') && document.querySelector('.registry-area')");
                audit(!dataPathsSince(before).includes(registryGeometry), "An unadvertised geometry file was requested");
            } else {
                await waitFor("document.querySelector('main [role=alert] button')");
                if (mode === "invalid-geometry")
                    audit(await evaluate("!!document.querySelector('.registry-area')"), "Geometry failure disabled the equivalent list");
                fixtureMode = "";
                await open("main [role=alert] button");
                await waitFor(mapReady);
            }
            fixtureMode = "";
        }
        if (screenshots) {
            await dimensions(1440, 900);
            await go(registryRoutes[1]);
            await waitFor(mapReady);
            await screenshot("danish-territorial-registry");
            await dimensions(390, 844);
            await screenshot("mobile-territorial-registry");
        }
    };
    const interactionOnly = process.env.WORLDGOV_BROWSER_INTERACTION_ONLY === "1";
    if (interactionOnly) {
        await go("");
        await field("#site-language", "da-DK");
        await waitFor("document.querySelector('main').lang === 'da-DK'");
    }
    for (const locale of interactionOnly ? [] : ["en-US", "da-DK"]) {
        await dimensions(1280, 900);
        await go("");
        await field("#site-language", locale);
        await waitFor(`document.querySelector('main').lang === '${locale}'`);
        if (locale === "en-US") {
            printLanding();
            audit(!received.some(response => response.url.includes("/data/history/")), "Landing fetched constitutional history");
            audit(!received.some(response => /territorial-(registry|reference|map)/.test(response.url)), "Landing fetched registry assets");
        }
        for (const route of routes) {
            await go(route);
            if (route.startsWith("history/") && route.includes("&at=")) await waitFor("document.querySelector('.historical-results')");
            if (route.startsWith("registry")) await waitFor(mapReady);
            if (route === "history/state?country=DK") await waitFor("document.querySelector('.historical-entry')");
            await checkWidths(route, locale);
            if (route === "government/executive") {
                const title = locale === "da-DK" ? "Øverste diktator" : "Supreme Dictator";
                const privilege = title + ": ∞ GOV Credits · Razorsixfive";
                audit(await evaluate(`document.querySelector("main").textContent.includes(${JSON.stringify(privilege)})`),
                    "Missing constitutional credits in " + locale);
            }
            if (route === historyRoutes[2]) {
                const heading = locale === "da-DK" ? "Historiske oplysninger for 1849-06-05" : "Historical state at 1849-06-05";
                const leader = locale === "da-DK" ? "Frederik 7." : "Frederik VII";
                audit(await evaluate(`document.querySelector('.historical-result h2').textContent.trim() === ${JSON.stringify(heading)}
                    && Array.from(document.querySelectorAll('.historical-entry strong')).some(el => el.textContent === ${JSON.stringify(leader)})
                    && !!document.querySelector('.historical-entry a[href="incident/DK-1849-001"]')
                    && !!document.querySelector('.historical-sources a[href*="kongehuset.dk"]')`), "Missing historical source or localized period in " + locale);
                await open(".view-switch button:last-child");
                await waitFor("document.querySelector('.historical-result [lang=en] code')?.textContent.includes('worldgov historical checkout DK --at 1849-06-05')");
                await checkWidths(route, locale, "developer");
            }
            if (route === historyRoutes[3])
                audit(await evaluate("document.querySelectorAll('.historical-comparison .historical-result').length === 2"), "Missing historical comparison");
            if (route === graphRoute("Incident:DE-1990-001")) {
                const title = locale === "da-DK" ? "Historiske relationer" : "Historical relationships";
                audit(await evaluate(`document.querySelector('main h1').textContent === ${JSON.stringify(title)} &&
                    document.querySelectorAll('.historical-graph-edges a').length >= 2`), "Graph links or localization missing");
            }
            if (route === "government/cases/APP-001") {
                const closingBalance = locale === "da-DK" ? "84,01" : "84.01";
                audit(await evaluate(`Array.from(document.querySelectorAll('.institutional-findings dd')).some(value => value.textContent === '${closingBalance}')`),
                    "Incorrect " + locale + " formatting for the fictional closing balance");
            }
            if (route === "government/constitutions") {
                await go("government/constitutions#constitution-federal-coalition");
                await waitFor("document.querySelector('#constitution-federal-coalition')?.open");
                const title = locale === "da-DK" ? "Et flertal på papiret" : "A Majority on Paper";
                const outcome = locale === "da-DK" ? "Koalitionens vilkår er uforenelige" : "Coalition terms conflict";
                audit(await evaluate(`document.querySelector('#constitution-federal-coalition summary').textContent.trim() === ${JSON.stringify(title)}
                    && Array.from(document.querySelectorAll('#constitution-federal-coalition li')).some(el => el.textContent.includes(${JSON.stringify(outcome)}))`),
                    "Missing localized constitutional demonstration: " + locale);
                await checkWidths(route, locale, "expanded");
                await dimensions(320, 844);
                await open('#constitution-federal-coalition a[href="incident/DE-1949-001"]');
                await waitFor("location.pathname.endsWith('/incident/DE-1949-001')");
            }
            if (route.startsWith("incident/DK-")) {
                await open(".view-switch button[lang=en]");
                await waitFor("document.querySelector('.view-switch button[lang=en]').classList.contains('selected')");
                audit(await evaluate("document.querySelector('.view-switch button[lang=en]').getAttribute('aria-pressed') === 'true'"), "Missing selected state: " + route);
                audit(await evaluate("!!document.querySelector('.developer-panel[lang=en][dir=ltr] .diagnostic-box')"),
                    "Developer diagnostics lost their English language boundary: " + route);
                await checkWidths(route, locale, "developer");
            }
        }
        console.log(locale + ": " + routes.length + " route samples checked at " + (widths.length + 2) + " viewport sizes.");
    }
    if (canonicalPages) {
        if (hasPostmortems) {
            fixtureMode = "legacy-postmortems";
            let start = received.length;
            await go(postmortemRoute(airportPostmortem));
            await waitFor("/no historical postmortem collection|ingen samling af historiske efteranalyser/.test(document.querySelector('main [role=status]')?.textContent)");
            audit(!dataPathsSince(start).some(file => file.startsWith("postmortems/")), "An older publication requested postmortem files");
            if (hasLibrary) {
                await go(libraryRoute);
                await waitFor("document.querySelector('main [role=status].notice')");
                audit(!dataPathsSince(start).includes(libraryFile), "Legacy publication requested the library");
                fixtureMode = "invalid-library";
                await go(libraryRoute);
                await waitFor("document.querySelector('main [role=alert] button')");
                fixtureMode = "";
                await open("main [role=alert] button");
                await waitFor("document.querySelector('a[href$=ACH-DK-SUFFRAGE]')");
                for (const [locale, heading] of [["en-US", "Civilizational Library"], ["da-DK", "Civilisationens bibliotek"]]) {
                    start = received.length;
                    await go(libraryRoute);
                    await field("#site-language", locale);
                    await waitFor(`document.querySelector('main h1').textContent === '${heading}'`);
                    await evaluate("document.querySelector('a[href$=ACH-DK-SUFFRAGE]').focus()");
                    await enter();
                    await waitFor("document.querySelector('.postmortem-report h2')?.lang === 'en'");
                    audit(await evaluate(`document.querySelector('[data-postmortem-section=impact]').textContent.includes('fixed residence') &&
                        document.querySelectorAll('.historical-sources a').length >= 2 &&
                        !document.querySelector('.postmortem-report').textContent.includes('Premature Closure') &&
                        !document.querySelector('.postmortem-fiction').open`), "Missing limitations, evidence or fiction boundary");
                    await evaluate("document.querySelector('.postmortem-fiction summary').focus()");
                    await enter();
                    await waitFor("document.querySelector('.postmortem-fiction[open]')?.textContent.includes('Premature Closure')");
                    await checkWidths(libraryRoute, locale, "expanded review");
                    await open("a[href$=CDP-FIRST-USE]");
                    await waitFor("document.querySelector('#pattern-title')");
                    audit(await evaluate(`!!document.querySelector('a[href$=ADP-011]') &&
                        !!document.querySelector('a[href*="history/graph?node="]')`), "Missing library references");
                    audit(dataPathsSince(start).every(path => ["manifest.json", "locales/index.json", postmortemIndex,
                        postmortemData(suffragePostmortem), libraryFile].includes(path)), "Unrelated library data requested");
                }
                await go(libraryRoute + "?id=UNKNOWN");
                await waitFor("document.querySelector('main [role=status].notice')");
                console.log("Bilingual library journeys passed.");
                fixtureMode = "legacy-postmortems";
                start = received.length;
            }
            if (hasRegister) {
                await go(registerRoute);
                await waitFor("document.querySelector('main [role=status].notice')");
                audit(!dataPathsSince(start).includes(registerFile), "Legacy publication requested the fictional register");
                fixtureMode = "invalid-register";
                await go(registerRoute);
                await waitFor("document.querySelector('main [role=alert] button')");
                fixtureMode = "";
                await open("main [role=alert] button");
                await waitFor("document.querySelector('a[href$=GOV-BUG-0002]')");
                for (const [locale, heading] of [["en-US", "Government bug tracker"], ["da-DK", "Offentlig fejlregistrering"]]) {
                    start = received.length;
                    await go(registerRoute);
                    await field("#site-language", locale);
                    await waitFor(`document.querySelector('main h1').textContent === '${heading}'`);
                    const demo = "#GOV-EXP-OriginalOverrunDisclosure";
                    await evaluate(`document.querySelector('${demo} summary').focus()`);
                    await enter();
                    await waitFor(`document.querySelector('${demo}').open`);
                    audit(await evaluate(`document.querySelector('${demo}').innerText.includes('case.reopen') &&
                        document.querySelector('${demo}').scrollWidth <= document.querySelector('${demo}').clientWidth + 1`),
                        "Missing or overflowing institutional replay");
                    await evaluate("document.querySelector('a[href$=GOV-BUG-0002]').focus()");
                    await enter();
                    await waitFor("document.querySelector('#bug-title')?.lang === 'en'");
                    await open("a[href$=GOV-VULN-0002]");
                    await waitFor("document.querySelector('#vulnerability-title')");
                    audit(await evaluate("!!document.querySelector('a[href$=DK-PM-1915-SUFFRAGE]') && !!document.querySelector('a[href$=ADP-010]')"),
                        "Missing historical or pattern link");
                    audit(dataPathsSince(start).every(path => ["manifest.json", "locales/index.json", postmortemIndex, registerFile].includes(path)),
                        "Unrelated register data requested");
                }
            }
            fixtureMode = "invalid-postmortem";
            await go(postmortemRoute(airportPostmortem));
            await waitFor("document.querySelector('main [role=alert] button')");
            fixtureMode = "";
            await open("main [role=alert] button");
            await waitFor("document.querySelector('.postmortem-report')");
            for (const [locale, title] of [["en-US", "Historical postmortems"], ["da-DK", "Historiske efteranalyser"]]) {
                start = received.length;
                await go(postmortemRoute(suffragePostmortem, airportPostmortem));
                await waitFor("document.querySelectorAll('.postmortem-report').length === 2");
                audit(JSON.stringify(dataPathsSince(start)) === JSON.stringify(
                    ["locales/index.json", "manifest.json", postmortemIndex, postmortemData(suffragePostmortem), postmortemData(airportPostmortem)].sort()),
                    "Postmortem comparison requested unrelated data: " + dataPathsSince(start).join(", "));
                await field("#site-language", locale);
                await waitFor(`document.querySelector('main').lang === '${locale}' && document.querySelector('main h1').textContent === '${title}'`);
                audit(await evaluate(`Array.from(document.querySelectorAll('.postmortem-report')).every((article, i) =>
                    article.querySelector('header').textContent.includes(['1908–1918', '2010–2020'][i]) &&
                    article.querySelector('h2').lang === 'en' &&
                    Array.from(article.querySelectorAll('.historical-sources a')).every(a =>
                        a.protocol === 'https:' && a.hostname.includes(i === 0 ? 'ft.dk' : 'berlin-airport.de') ||
                        i === 1 && a.hostname === 'www.bundesregierung.de'))`), "Comparison lost its original dates, language or sources");
                const { nodes } = await command("Accessibility.getFullAXTree");
                audit(nodes.filter(node => node.role?.value === "article" && /suffrage reform|Airport’s delayed opening/.test(node.name?.value)).length === 2,
                    "The accessibility tree did not distinguish the reports");
                await evaluate("document.querySelector('.postmortem-fiction summary').focus()");
                await enter();
                await waitFor("document.querySelector('.postmortem-fiction[open]')");
                audit(await evaluate(`!document.querySelector('.postmortem-claim p').textContent.includes('Calendar Office') &&
                    document.querySelector('.postmortem-fiction p').textContent.includes('Calendar Office')`), "Fictional response was not isolated");
                await checkWidths(postmortemDirectory, locale, "comparison with the fictional response expanded");
                await open(`.postmortem-report a[href="incident/DK-1915-001?view=history"]`);
                await waitFor("document.querySelector('.sources-panel a')");
                await open(`a[href="history/postmortems?incident=DK-1915-001"]`);
                await waitFor("document.querySelectorAll('.postmortem-directory li').length === 1");
                await field(".postmortem-filters select:first-of-type", suffragePostmortem);
                await field(".postmortem-filters label:nth-child(2) select", airportPostmortem);
                await evaluate("document.querySelector('.postmortem-filters button').focus()");
                await enter();
                await waitFor("document.querySelectorAll('.postmortem-report').length === 2 && new URLSearchParams(location.search).has('compare')");
            }
            await go(postmortemRoute("UNKNOWN"));
            await waitFor("document.querySelector('.postmortem-directory') && document.querySelector('main [role=status]')");
            console.log("Historical postmortem journeys passed in English and Danish.");
        }
        if (hasCompiler) {
            const museumRoute = "museum?exhibit=june-constitution";
            fixtureMode = "invalid-compiler";
            await go(museumRoute);
            await waitFor("document.querySelector('main [role=alert] button')");
            fixtureMode = "";
            await open("main [role=alert] button");
            await waitFor("document.querySelectorAll('.museum-snapshot').length === 2");
            fixtureMode = "legacy-compiler";
            const legacyStart = received.length;
            await go(museumRoute);
            await waitFor("/snapshots are unavailable|øjebliksbilleder er ikke tilgængelige/.test(document.querySelector('main [role=status]')?.textContent)");
            audit(!dataPathsSince(legacyStart).includes(compilerData("DK")), "Older publication requested a museum snapshot");
            fixtureMode = "";

            for (const [locale, title] of [["en-US", "Historical Museum"], ["da-DK", "Historisk museum"]]) {
                await dimensions(390, 844);
                const start = received.length;
                await go(museumRoute);
                await field("#site-language", locale);
                await waitFor(`document.querySelector('main h1').textContent === ${JSON.stringify(title)} &&
                    document.querySelector('.museum-featured .historical-sources a') && document.querySelector('.museum-branches')`);
                audit(JSON.stringify(dataPathsSince(start)) === JSON.stringify(
                    ["catalog/countries.json", compilerData("DK"), "locales/index.json", "manifest.json"].sort()),
                    "Museum exhibit requested unrelated data");
                audit(await evaluate("document.querySelector('.museum-branches').textContent.includes('Rigsdag')"), "Museum omitted a recorded institution");
                const { nodes } = await command("Accessibility.getFullAXTree");
                audit(nodes.some(node => node.role?.value === "combobox" && /Explore the records|Udforsk optegnelserne/.test(node.name?.value)),
                    "Museum record views are absent from the accessibility tree");
                audit(nodes.some(node => node.role?.value === "DisclosureTriangle" && /Rigsdag/.test(node.name?.value)),
                    "The institutional diagram's claim is missing from the accessibility tree");
                await evaluate("document.querySelector('.museum-featured summary').focus()");
                await enter();
                await waitFor("document.querySelector('.museum-featured details[open] .historical-sources a')");
                audit(await evaluate(`Array.from(document.querySelectorAll('.museum-changes details .historical-sources a')).every(a => a.protocol === 'https:') &&
                    document.querySelectorAll('.museum-changes details .historical-sources a').length > 0`),
                    "Museum comparison lost its source links");
                await field(".museum-section-control select", "Evolution");
                await waitFor("document.querySelector('.museum-timeline li')");
                await field(".museum-section-control select", "Timeline");
                await waitFor("document.querySelector('.museum-timeline a[aria-current=true]')");
                await checkWidths(museumRoute, locale, "timeline and expanded evidence");
                await dimensions(390, 844);
                await open(".museum-timeline li a[href*='event=']");
                await waitFor("new URLSearchParams(location.search).has('event') && document.querySelector('.museum-featured')");
                await evaluate("history.back()");
                await waitFor("new URLSearchParams(location.search).has('exhibit') && document.querySelector('.museum-featured')");
                await open(".museum-featured a[href$='?view=history']");
                await waitFor("document.querySelector('.museum-view-switch') && document.querySelector('.sources-panel a')");
                audit(await evaluate("!document.querySelector('.public-note, .diagnostic-box, .archive-dossier')"),
                    "Museum incident showed fictional material before a view was selected");
                await open(".museum-view-switch button[lang=en]");
                await waitFor("document.querySelector('.diagnostic-box')");
                audit(await evaluate("document.querySelector('.diagnostic-box').closest('[lang=en]') !== null"), "Developer output lost its English boundary");
                await open(".museum-view-switch button:last-child");
                await waitFor("document.querySelector('.public-note') && !document.querySelector('.diagnostic-box')");
                await open(".museum-view-switch button:first-child");
                await waitFor("!document.querySelector('.public-note') && document.querySelector('.fact-panel')");

                await go("museum?exhibit=voting-rights-1915");
                await waitFor(`document.querySelector('.museum-featured h3')?.textContent === ${JSON.stringify(locale === "en-US"
                    ? "The 1915 Constitutional Reform" : "Grundlovsændringen i 1915")}`);
                await open(".museum-featured a[href$='?view=history']");
                await waitFor("document.querySelector('.related-list a[href=\"incident/DK-1953-001?view=history\"]')");

                await go("museum?country=DE&at=1949-05-23&compare=1850&with=DK");
                await waitFor("document.querySelectorAll('.museum-snapshot').length === 2");
                await field(".museum-section-control select", "Geography");
                await waitFor("document.querySelector('.museum-snapshot a[href=\"registry?area=DEU&at=1949-05-23\"]')");
                audit(await evaluate(`document.querySelector('.museum-snapshot .registry-periods').textContent.includes('Bonn') &&
                    !document.querySelector('.registry-canvas')`), "Museum geography replaced the sourced place with a map");
                audit(await evaluate(`document.querySelector('.museum-selection-links a').getAttribute('href') ===
                    'history/compiler?country=DE&at=1949-05-23&compare=1850&with=DK'`), "Museum lost the comparison in its compiler link");
            }
            await go("museum?country=DK&at=1849&event=DK-1915-001");
            await waitFor("/outside this selection|ligger uden for/.test(document.querySelector('main > [role=status]')?.textContent)");
            audit(await evaluate("!document.querySelector('.museum-featured')"), "Museum presented an event after the selected interval");
            await go("museum?country=DK&at=-0600");
            await waitFor("/Government arrangement unknown|Styreformen er ukendt/.test(document.querySelector('.museum-snapshot')?.textContent)");
            await go("museum?country=DK&at=0000");
            await waitFor("/Enter a valid year|Indtast et gyldigt år/.test(document.querySelector('main > [role=status]')?.textContent)");
            await go("museum");
            await field(".museum-filters select", "DE");
            await field(".museum-filters input", "1990-10-03");
            await evaluate("document.querySelector('.museum-filters button').focus()");
            await enter();
            await waitFor("new URLSearchParams(location.search).get('at') === '1990-10-03' && document.querySelector('.museum-period')");
            console.log("Historical Museum journeys passed in English and Danish.");

            fixtureMode = "invalid-compiler";
            await go(compilerRoute("DK", "1849-06-05"));
            await waitFor("document.querySelector('main [role=alert] button')");
            fixtureMode = "";
            await open("main [role=alert] button");
            await waitFor("document.querySelector('.compiler-result details summary')");
            fixtureMode = "legacy-compiler";
            const start = received.length;
            await go(compilerRoute("DK", "1849-06-05"));
            await waitFor("/no compiler dataset|ingen data til kompilatoren/.test(document.querySelector('main [role=status]')?.textContent)");
            audit(!dataPathsSince(start).includes(compilerData("DK")), "Older publication requested a compiler file");
            fixtureMode = "";
            for (const locale of ["en-US", "da-DK"]) {
                const start = received.length;
                await go(compilerRoute("DE", "1949-05-23") + "&compare=1850&with=DK");
                await waitFor("document.querySelectorAll('.compiler-result').length === 2");
                audit(JSON.stringify(dataPathsSince(start).sort()) === JSON.stringify(
                    ["catalog/countries.json", compilerData("DE"), compilerData("DK"), "locales/index.json", "manifest.json"].sort()),
                    "Compiler compared countries through unrelated datasets");
                await field("#site-language", locale);
                await field(".compiler-result select", "Locations");
                await waitFor("document.querySelector('.compiler-result li a[href=\"incident/DE-1949-001\"]')");
                const { nodes } = await command("Accessibility.getFullAXTree");
                audit(nodes.some(node => node.role?.value === "combobox" && /Snapshot records|Oplysninger i øjebliksbilledet/.test(node.name?.value)),
                    "The compiler's record selector is absent from the accessibility tree");
                audit(await evaluate("document.querySelector('.compiler-result li').textContent.includes('Bonn')"), "Compiler lost a reviewed incident location");
            }
        }
        if (graphIndex) {
            fixtureMode = "invalid-graph";
            await go(graphRoute("Incident:DE-1990-001"));
            await waitFor("document.querySelector('main [role=alert] button')");
            fixtureMode = "";
            await open("main [role=alert] button");
            await waitFor("document.querySelector('.historical-graph-edges a')");
            const { nodes } = await command("Accessibility.getFullAXTree");
            audit(nodes.some(node => node.role?.value === "list" && /Recorded relationships|Registrerede relationer/.test(node.name?.value)),
                "The graph's relationship list is absent from the accessibility tree");
            await field(".historical-graph-filters input", "Country:DE");
            await evaluate("document.querySelector('.historical-graph-filters button').focus()");
            await enter();
            await waitFor(`/Coverage is unknown|Dækningen er ukendt/.test(document.querySelector('.historical-panel [role=status]')?.textContent)`);
            await navigate(graphRoute("Incident:DE-9999-999"));
            await waitFor(`/absent from the graph|findes ikke i grafen/.test(document.querySelector('main > [role=status]')?.textContent)`);
            fixtureMode = "legacy-graph";
            const start = received.length;
            await navigate(graphRoute("Incident:DE-1990-001"));
            await waitFor(`/has no historical graph|indeholder ingen historisk graf/.test(document.querySelector('main > [role=status]')?.textContent)`);
            audit(!dataPathsSince(start).some(file => file.startsWith(graphPrefix)), "Older publication requested graph files");
            fixtureMode = "";
        }
        for (const locale of ["en-US", "da-DK"]) {
            await dimensions(1280, 900);
            await go("");
            await field("#site-language", locale);
            await waitFor(`document.querySelector('main').lang === '${locale}'`);
            await open('[aria-controls="nav-history"]');
            await open('#nav-history a[href="countries"]');
            await waitFor("document.activeElement.id === 'main-content' && document.querySelector('.country-card')");
            await open('main a[href="registry"]');
            await waitFor(mapReady);
            await open('[data-area="DEU"]');
            await waitFor(`document.querySelector('.registry-selection a[href="country/DE"]')`);
            await open('.registry-selection a[href="country/DE"]');
            await waitFor(`document.querySelector('main a[href="history/state?country=DE"]')`);
            const bornholmerLink = 'a[href="incident/DE-1989-001"]';
            await waitFor(`document.querySelector('main ${bornholmerLink}')`);
            await open(`main ${bornholmerLink}`);
            await waitFor(`document.querySelector('main h1')?.textContent === 'The Berlin Wall Opens at Bornholmer Straße' &&
                document.querySelector('.fact-summary')?.textContent.includes('opened the barrier') &&
                document.querySelector('.public-note')?.textContent.includes('fictional release office') &&
                document.querySelector('.sources-panel a[href$="mauerfall-337756"]') &&
                document.querySelector('.sources-panel a[href$="wir-fluten-jetzt"]') &&
                document.querySelector('.related-list a[href="incident/DE-1990-001"]')`);
            audit(await evaluate(`Boolean(document.querySelector('.language-fallback-note')) === ${locale === "da-DK"}`),
                locale + " Bornholmer Straße fallback notice");
            await open('.related-list a[href="incident/DE-1990-001"]');
            await waitFor(`document.querySelector('main h1')?.textContent === ${JSON.stringify(
                locale === "da-DK" ? "Tysklands genforening" : "German Reunification")}`);
            await go("incidents");
            await waitFor("document.querySelector('.filter-search input')");
            await field(".filter-search input", "Bornholmer", "input");
            await waitFor(`document.querySelectorAll('.incident-table-row').length === 1 &&
                document.querySelector('.incident-table-row')?.matches('${bornholmerLink}')`);
            await go("history");
            await waitFor("document.querySelector('.timeline-panel select option[value=\"country:DE\"]')");
            await field(".timeline-panel select", "country:DE");
            await waitFor(`document.querySelector('.timeline-entry ${bornholmerLink}')`);
            await open(`.timeline-entry ${bornholmerLink}`);
            await waitFor(`location.pathname.endsWith('/incident/DE-1989-001') && document.querySelector('.fact-summary')`);
            await go("history/state?country=DE&at=1989-11-08&compare=1989-11-09");
            await waitFor("document.querySelectorAll('.historical-result').length === 2");
            audit(await evaluate(`(() => {
                const [before, after] = document.querySelectorAll('.historical-result');
                return !before.querySelector('${bornholmerLink}') && !!after.querySelector('${bornholmerLink}');
            })()`), locale + " Bornholmer Straße historical date cutoff");
            await go("country/DE");
            await waitFor('document.querySelector(\'main a[href="history/state?country=DE"]\')');
            await open('main a[href="history/state?country=DE"]');
            await waitFor(`document.querySelector('.historical-entry a[href="history/state?country=DE&at=1949-05-24"]')`);
            await open('.historical-entry a[href="history/state?country=DE&at=1949-05-24"]');
            await waitFor(`document.querySelector('.historical-result a[href="incident/DE-1949-001"]')`);
            await open('.historical-result a[href="incident/DE-1949-001"]');
            await waitFor(`document.querySelector('.fact-panel') && document.querySelector('.public-note') &&
                document.querySelector('.sources-panel a[href^="https:"]')`);

            await open('header .brand');
            await waitFor(`document.querySelector('.hero-actions a[href="government"]')`);
            await open('.hero-actions a[href="government"]');
            await waitFor(`document.querySelector('.government-status strong') && document.querySelector('main a[href="government/cases"]')`);
            await open('main a[href="government/cases"]');
            const caseLink = `.government-row a[href="government/cases/${publishedCase.id}"]`;
            await waitFor(`document.querySelector('.government-filters') && document.querySelector('${caseLink}')`);
            await open(caseLink);
            await waitFor("document.querySelector('.government-mode input')");
            await open(".government-mode input");
            await waitFor("document.querySelector('main [lang=en] code')?.parentElement.textContent.includes('Canonical ID')");
            await openGovernment("reports");
            await waitFor(`document.querySelector('.government-row a[href^="government/reports/"]')`);
            await open('.government-row a[href^="government/reports/"]');
            await waitFor(`document.querySelector('.government-report[lang=en][dir=ltr]') &&
                document.querySelector('main article a[href^="government/cases/"]')`);
        }
        console.log("Canonical Pages visitor and fictional government journeys passed in English and Danish.");
    }
    {
        await dimensions(320, 844);
        await go("country/DK");
        await waitFor("document.querySelector('main a[href=\"history/state?country=DK\"]')");
        await open('main a[href="history/state?country=DK"]');
        await waitFor("document.querySelector('.historical-entry a[href*=\"at=1849-06-05\"]')");
        await open('.historical-entry a[href*="at=1849-06-05"]');
        await waitFor("document.querySelector('.historical-result h2')?.textContent.includes('1849-06-05')");
        await field(".government-filters input:first-of-type", "0000");
        await evaluate("document.querySelector('.government-filters input').focus()");
        await enter();
        await waitFor("document.querySelector('main [role=alert]')?.textContent.includes('gyldigt')");
        await field(".government-filters input", "1849");
        await field(".government-filters label:nth-of-type(3) input", "1850");
        await enter();
        await waitFor("location.search.includes('at=1849&compare=1850') && document.querySelectorAll('.historical-result').length === 2");
        const navigationTime = await evaluate("performance.timeOrigin");
        await command("Page.reload");
        await waitFor(`performance.timeOrigin !== ${navigationTime} && document.querySelectorAll('.historical-result').length === 2`);
        const history = await command("Page.getNavigationHistory");
        await command("Page.navigateToHistoryEntry", { entryId: history.entries[history.currentIndex - 1].id });
        await waitFor("location.search.includes('at=1849-06-05') && document.querySelectorAll('.historical-result').length === 1");
        await command("Page.navigateToHistoryEntry", { entryId: history.entries[history.currentIndex].id });
        await waitFor("location.search.includes('compare=1850') && document.querySelectorAll('.historical-result').length === 2");
        await field("#site-language", "en-US");
        await waitFor("document.querySelector('.historical-result h2')?.textContent.includes('Historical state at 1849')");
        await field("#site-language", "da-DK");
        await waitFor("document.querySelector('.historical-result h2')?.textContent.includes('Historiske oplysninger')");
        fixtureMode = "legacy-history";
        const start = received.length;
        await go("history/state?country=DK&at=1849-06-05");
        const unknown = legacyRoot ? "Government arrangement unknown." : "Styreformen er ukendt.";
        await waitFor(`document.querySelector('.historical-results')?.textContent.includes(${JSON.stringify(unknown)})`);
        audit(!received.slice(start).some(response => response.url.includes("/data/history/")), "Legacy manifest triggered a historical sidecar request");
        audit(await evaluate("!!document.querySelector('.historical-incidents a[href=\"incident/DK-1849-001\"]')"), "Legacy export lost historical incidents");
        fixtureMode = "invalid-history";
        await go("history/state?country=DK&at=1849");
        await waitFor("document.querySelector('main [role=alert]')?.textContent.includes('kunne ikke indlæses')");
        fixtureMode = "";
        await open("main [role=alert] button");
        await waitFor("document.querySelector('.historical-result')");
    }
    if (hasRegistry) await checkRegistry();
    if (json("manifest.json").datasets.includes("catalog/landing.json")) {
        const pathsSince = start => received.slice(start).map(response => new URL(response.url).pathname)
            .filter(route => route.startsWith(prefix + "data/")).map(route => route.slice(prefix.length + 5)).sort();
        let start = received.length;
        await go("");
        await waitFor("document.querySelector('.incident-list a')");
        audit(JSON.stringify(pathsSince(start)) === JSON.stringify(["catalog/landing.json", "locales/index.json", "manifest.json"]),
            "Landing requested a dataset outside its summary, manifest and locale catalog");
        start = received.length;
        await go("country/DK");
        await waitFor("document.querySelector('.incident-list a')");
        audit(JSON.stringify(pathsSince(start)) === JSON.stringify(["catalog/countries.json", "incidents/DK.json", "locales/index.json", "manifest.json"]),
            "Country detail requested unrelated data");
        start = received.length;
        await go("history/state?country=DK&at=1849");
        await waitFor("document.querySelector('.historical-result')");
        const historyPaths = pathsSince(start);
        audit(JSON.stringify(historyPaths) === JSON.stringify(["catalog/countries.json", "catalog/evidence/DK.json",
            "history/DK.json", "incidents/DK.json", "locales/index.json", "manifest.json"]),
            "Unexpected historical state requests: " + historyPaths.join(", "));
        fixtureMode = "invalid-search";
        await go("incidents");
        await waitFor("document.querySelector('main [role=alert] button')");
        fixtureMode = "";
        await open("main [role=alert] button");
        await waitFor("document.querySelector('.incident-table-row')");
        const firstResult = await evaluate("document.querySelector('.incident-table-row').getAttribute('href')");
        await evaluate("document.querySelector('.pagination button:last-child').focus()");
        await enter();
        await waitFor(`document.querySelector('.incident-table-row').getAttribute('href') !== ${JSON.stringify(firstResult)}`);
        await waitFor("document.querySelector('.pagination [role=status]')?.textContent.includes('Side 2 /')");
        audit(await evaluate("document.activeElement === document.querySelector('.pagination button:last-child')"),
            "The incident pager lost keyboard focus while another page remained");
        const unfilteredStatus = await evaluate("document.querySelector('.list-toolbar [role=status]')?.textContent");
        await field(".filter-panel select", "DE");
        await waitFor("!document.querySelector('.incident-table-row[href^=\"incident/DK-0965\"]') && document.querySelector('.incident-table-row[href^=\"incident/DE-\"]')");
        audit(await evaluate(`document.querySelector('.list-toolbar [role=status]')?.textContent.includes('matchende hændelser') &&
            document.querySelector('.list-toolbar [role=status]').textContent !== ${JSON.stringify(unfilteredStatus)}`),
            "The incident filter did not update its Danish live result count");
        await navigate("history");
        await waitFor("document.querySelector('.timeline-entry')");
        await field(".timeline-panel select", "country:DE");
        await waitFor("!document.querySelector('.timeline-entry a[href=\"incident/DK-0965-001\"]') && document.querySelector('.timeline-entry a[href=\"incident/DE-1940-001\"]')");
        audit(await evaluate("!!document.querySelector('.timeline-entry a[href=\"incident/DK-1940-001\"]')"), "Country-scoped timeline lost a shared event perspective");
        await field("#site-language", "en-US");
        await waitFor("document.querySelector('main').lang === 'en-US'");
        await navigate("");
        await waitFor("document.querySelector('.incident-list a')");
        await navigate("countries");
        await waitFor("document.querySelector('.country-card')");
        fixtureMode = "new-publication";
        await navigate("");
        await waitFor("document.querySelector('.incident-list a')?.textContent.includes('Updated publication fixture')");
        fixtureMode = "";
        await field("#site-language", "da-DK");

        for (const [mode, artifact] of [["revision-44", revision44Root], ["legacy-history", legacyRoot]]) {
            if (!artifact) continue;
            fixtureMode = mode;
            for (const [route, selector] of [["", ".incident-list a"], ["countries", ".country-card"], ["country/DK", ".incident-row"],
                ["incident/dk-1963-001", ".sources-panel .source-row"], ["history", ".timeline-entry"], ["incidents", ".incident-table-row"],
                ["history/state?country=DK&at=1849-06-05", ".historical-result"]]) {
                await go(route);
                await waitFor(`document.querySelector(${JSON.stringify(selector)})`);
            }
            if (mode === "revision-44") await waitFor("document.querySelector('.historical-entry .historical-sources a')");
            if (hasRegistry) {
                const before = received.length;
                await go("registry");
                await waitFor("document.querySelector('main > .notice[role=status]')?.textContent.includes('Geography is unavailable')");
                audit(!pathsSince(before).some(asset => asset.startsWith("catalog/territorial-")),
                    "A pre-registry artifact triggered a geography request");
            }
        }
        fixtureMode = "";
    }
    {
        await go("government/patterns#ADP-034");
        await waitFor("document.querySelector('#ADP-034')?.open");
        await go("government/cases");
        await dimensions(320, 580);
        await openGovernment("reports");
        await waitFor("location.pathname.endsWith('/government/reports') && document.querySelector('.site-menu-toggle').getAttribute('aria-expanded') === 'false'");
    }
    await go("government/patterns");
    await field("input[type=search]", "CircularSourceVerification", "input");
    await waitFor("document.querySelectorAll('.government-pattern').length === 1 && document.querySelector('.government-pattern').id === 'ADP-034'");
    {
        for (const term of ["DE-1990-001", "legislative-modernization"]) {
            await field("input[type=search]", term, "input");
            await waitFor("document.querySelector('#ADP-010') !== null");
        }
    }
    await field("input[type=search]", "", "input");
    const patternCount = json("government/patterns.json").length;
    await waitFor(`document.querySelectorAll('.government-pattern').length === ${patternCount}`);
    await evaluate("document.querySelectorAll('.government-pattern, .government-pattern details').forEach(section => section.open = true)");
    await checkWidths("government/patterns", "da-DK", "expanded");
    await go("");
    await field("#site-language", "en-US");
    audit(await evaluate("!!document.querySelector('link[rel=stylesheet][href^=\"css/app.css?v=\"]')?.sheet"),
        "The versioned portal stylesheet did not load.");
    for (const width of [1920, 1024, 821, 820, 390]) {
        await dimensions(width, 900);
        const visibility = await evaluate(`(() => {
            const visible = selector => document.querySelector(selector).getClientRects().length > 0;
            return { menu: visible('.site-menu-toggle'), nav: visible('#primary-navigation'),
                history: visible('#nav-history'), developer: visible('#nav-developer') };
        })()`);
        audit(visibility.menu === (width <= 820) && visibility.nav === (width > 820), "Wrong header navigation at " + width + "px.");
        audit(!visibility.history && !visibility.developer, "A header dropdown starts open at " + width + "px.");
    }
    await dimensions(1920, 900);
    await open("#primary-navigation button[aria-controls=nav-history]");
    await waitFor("document.querySelector('#nav-history').getClientRects().length > 0");
    await open("#primary-navigation button[aria-controls=nav-developer]");
    await waitFor("document.querySelector('#nav-developer').getClientRects().length > 0");
    audit(await evaluate("document.querySelector('#nav-history').getClientRects().length === 0"), "Opening Developer should close Historical records.");
    await open("main h1");
    await waitFor("document.querySelector('#nav-developer').getClientRects().length === 0");
    await dimensions(320, 580);
    for (const selector of ["#primary-navigation button[aria-controls=nav-government]", "#primary-navigation button[aria-controls=nav-history]", "#primary-navigation button[aria-controls=nav-developer]"]) {
        if (await evaluate("!!document.querySelector('.site-menu-toggle')")) {
            await open(".site-menu-toggle");
            await waitFor("document.querySelector('.site-menu-toggle').getAttribute('aria-expanded') === 'true'");
        }
        await open(selector);
        await waitFor(`document.querySelector(${JSON.stringify(selector)}).getAttribute("aria-expanded") === "true"`);
        audit(await evaluate("document.documentElement.scrollWidth <= 320"), "Opened site dropdown overflows at 320px: " + selector);
        await open("main h1");
        await waitFor("!document.querySelector('.nav-disclosure[aria-expanded=true]')");
    }
    {
        await open(".site-menu-toggle");
        await waitFor("document.querySelector('.site-menu-toggle').getAttribute('aria-expanded') === 'true'");
        await evaluate("document.querySelector('#primary-navigation button[aria-controls=nav-history]').focus()");
        await command("Input.dispatchKeyEvent", { type: "keyDown", key: "Enter", code: "Enter", text: "\r", windowsVirtualKeyCode: 13 });
        await command("Input.dispatchKeyEvent", { type: "keyUp", key: "Enter", code: "Enter", windowsVirtualKeyCode: 13 });
        await waitFor("document.querySelector('.nav-disclosure[aria-controls=nav-history]').getAttribute('aria-expanded') === 'true'");
        await evaluate("document.querySelector('#nav-history a').focus()");
        await command("Input.dispatchKeyEvent", { type: "rawKeyDown", key: "Escape", code: "Escape", windowsVirtualKeyCode: 27 });
        await command("Input.dispatchKeyEvent", { type: "keyUp", key: "Escape", code: "Escape" });
        await waitFor("!document.querySelector('.nav-disclosure[aria-expanded=true]') && document.activeElement.getAttribute('aria-controls') === 'nav-history'");
        await open("#primary-navigation button[aria-controls=nav-history]");
        await waitFor("!document.querySelector('#nav-history').hidden");
        await open("#nav-history a");
        await waitFor("location.pathname.endsWith('/incidents') && document.querySelector('.site-menu-toggle').getAttribute('aria-expanded') === 'false'");
        const history = await command("Page.getNavigationHistory");
        await command("Page.navigateToHistoryEntry", { entryId: history.entries[history.currentIndex - 1].id });
        await waitFor("location.pathname.endsWith('/World.GOV/')");
        await command("Page.navigateToHistoryEntry", { entryId: history.entries[history.currentIndex].id });
        await waitFor("location.pathname.endsWith('/incidents')");
    }
    {
        fixtureMode = "empty";
        await go("government/cases");
        await waitFor("document.querySelector('.empty-state') !== null");
        fixtureMode = "invalid";
        await go("government/cases?pattern=ADP-003");
        await waitFor("document.querySelector('main [role=alert]') !== null");
        fixtureMode = "";
    }
    if (screenshots) {
        await dimensions(1440, 950); await go(""); await screenshot("portal-overview");
        await go("government"); await screenshot("government-overview");
        await go("incident/DK-2025-001");
        await field("#site-language", "da-DK");
        await waitFor("document.querySelector('main').lang === 'da-DK'");
        await open(".view-switch button:last-child");
        await waitFor("document.querySelector('.developer-panel') !== null");
        await screenshot("danish-developer-view");
        await dimensions(390, 844); await go(canonicalPages ? caseRoutes[0] : "government/cases/INT-001"); await screenshot("mobile-case");
    }
    const simulatedFailures = new Map([
        ["data/catalog/incidents.json", "invalid-search"],
        ["data/" + compilerData("DK"), "invalid-compiler"],
        ["data/" + libraryFile, "invalid-library"],
        ["data/" + registerFile, "invalid-register"],
        ["data/" + postmortemData(airportPostmortem), "invalid-postmortem"]
    ]);
    for (const response of received.filter(r => r.status >= 400 && r.url.startsWith(origin + prefix))) {
        const relative = new URL(response.url).pathname.slice(prefix.length);
        if (response.status === 503 && simulatedFailures.has(relative) &&
            Object.entries(response.headers).some(([name, value]) =>
                name.toLowerCase() === "x-worldgov-test-failure" && value === simulatedFailures.get(relative)))
            continue;
        if (path.extname(relative) && !relative.endsWith("/NO-SUCH-CASE.json"))
            failures.add("Missing static asset " + relative);
    }
    for (const error of javascriptErrors) failures.add(error);
    console.log(JSON.stringify({ failures: [...failures] }, null, 2));
    assert.equal(failures.size, 0, [...failures].join("\n"));
}
try {
    await new Promise((resolve, reject) => {
        server.once("error", reject);
        server.listen(0, "127.0.0.1", resolve);
    });
    origin = "http://127.0.0.1:" + server.address().port;
    await withBrowser(executable, onBrowserEvent, (commandPipe, version, directory) => {
        send = commandPipe;
        product = version.product;
        profile = directory;
        return check();
    }, engineeringOnly ? 285000 : undefined);
} catch (error) {
    if (!(error instanceof BrowserFailure)) throw error;
    console.error(error.message);
    process.exitCode = 1;
} finally {
    server.close();
    server.closeAllConnections();
}
// Nothing resembling a passing receipt is emitted before clean process exit.
if (!process.exitCode && engineeringResult) console.log(JSON.stringify(engineeringResult));
