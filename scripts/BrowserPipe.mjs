import { spawn } from "node:child_process";
import { mkdtemp, rm } from "node:fs/promises";
import os from "node:os";
import path from "node:path";

// Chrome can log paths, URLs, page data and terminal control codes. Keep only
// fixed diagnostic categories from a bounded prefix. Always drain the stream.
export function diagnostic(stderr) {
    for (const [pattern, category] of [
        [/no usable sandbox|failed to move to new namespace|zygote.*operation not permitted/i, "sandbox unavailable (check user namespaces and AppArmor)"],
        [/running as root/i, "refused root launch"],
        [/error while loading shared libraries|cannot open shared object/i, "missing native dependency"],
        [/user.data.dir|singletonlock|profile.*(lock|denied)/i, "profile inaccessible or locked"],
        [/permission denied/i, "permission denied"],
        [/no space left/i, "storage exhausted"],
        [/fatal:/i, "fatal Chromium diagnostic"]
    ]) if (pattern.test(stderr)) return category;
    return stderr ? "unclassified Chromium stderr" : "no Chromium stderr";
}

export class BrowserFailure extends Error {}

export function connect(child, onEvent) {
    const [writer, reader] = child.stdio.slice(3);
    const pending = new Map();
    const stopped = Promise.withResolvers();
    const failure = Promise.withResolvers();
    let buffer = "", stderr = "", sequence = 0, fault, closing = false, acknowledged = false;
    let stage = "startup";

    function fail(reason) {
        if (fault) return;
        fault = new BrowserFailure("Chromium " + stage + ": " + reason);
        for (const item of pending.values()) {
            clearTimeout(item.timer);
            item.reject(fault);
        }
        pending.clear();
        failure.reject(fault);
    }

    child.stderr.on("data", chunk => {
        if (stderr.length < 8192) stderr += chunk.subarray(0, 8192 - stderr.length).toString("utf8");
    });
    child.stderr.on("error", () => fail("diagnostics stream failed"));
    child.on("error", error => fail("process error " + error.code));
    child.once("exit", (code, signal) => {
        if (!closing || code !== 0 || signal) fail("unexpected process exit");
    });
    child.once("close", (code, signal) => {
        if (!acknowledged || code !== 0 || signal) fail("process closed without clean shutdown");
        stopped.resolve();
    });
    for (const [name, stream] of [["write", writer], ["read", reader]]) {
        stream.on("error", error => fail("CDP " + name + " " + error.code));
        stream.on("close", () => { if (!acknowledged) fail("CDP " + name + " closed"); });
    }
    reader.on("end", () => { if (!acknowledged) fail("CDP unexpected EOF"); });
    reader.setEncoding("utf8").on("data", chunk => {
        if (fault) return;
        buffer += chunk;
        let end;
        while ((end = buffer.indexOf("\0")) >= 0) {
            let message;
            try { message = JSON.parse(buffer.slice(0, end)); }
            catch { return fail("malformed CDP frame"); }
            buffer = buffer.slice(end + 1);
            if (!message || typeof message !== "object") return fail("invalid CDP message");
            const item = pending.get(message.id);
            if (item) {
                pending.delete(message.id);
                clearTimeout(item.timer);
                if (message.error) item.reject(Error(item.method + ": CDP error " + message.error.code));
                else {
                    if (item.method === "Browser.close") acknowledged = true;
                    item.resolve(message.result);
                }
            } else if (message.method) {
                try { onEvent(message); }
                catch { return fail("invalid CDP event"); }
            }
        }
        if (buffer.length > 32 * 1024 * 1024) fail("oversized CDP frame");
    });

    function command(method, params = {}, sessionId, timeout = 15000) {
        if (fault || closing) return Promise.reject(fault ?? Error("Chromium closing"));
        if (method === "Browser.close") closing = true;
        const id = ++sequence;
        return new Promise((resolve, reject) => {
            const timer = setTimeout(() => fail(method + " timed out"), timeout);
            pending.set(id, { method, timer, resolve, reject });
            try {
                writer.write(JSON.stringify({ id, method, params, sessionId: sessionId ?? undefined }) + "\0",
                    error => { if (error) fail("CDP write " + error.code); });
            } catch { fail("CDP write failed"); }
        });
    }

    async function run(check, deadline) {
        const watchdog = deadline && setTimeout(() => fail("verification deadline"), deadline);
        const interrupt = () => fail("interrupted");
        process.once("SIGTERM", interrupt);
        process.once("SIGINT", interrupt);
        try {
            const guard = operation => Promise.race([operation, failure.promise]);
            const version = await guard(command("Browser.getVersion"));
            if (!version?.product) throw Error("Missing browser identity");
            stage = "verification";
            await guard(check(command, version));
            stage = "shutdown";
            await guard(command("Browser.close"));
            const timer = setTimeout(() => fail("process did not exit"), 5000);
            try { await guard(stopped.promise); }
            finally { clearTimeout(timer); }
            if (fault) throw fault;
        } catch (error) {
            if (child.pid && child.exitCode === null && child.signalCode === null) child.kill();
            const kill = setTimeout(() => child.kill("SIGKILL"), 2000);
            // A descendant can inherit stderr even after the browser has died.
            // Do not wait indefinitely for that descriptor to be released.
            const release = setTimeout(() => {
                for (const stream of [reader, writer, child.stderr]) stream.destroy();
                stopped.resolve();
            }, 4000);
            try { await stopped.promise; }
            finally { clearTimeout(kill); clearTimeout(release); }
            console.error("Chromium %s: exit=%s signal=%s; %s", stage, child.exitCode, child.signalCode, diagnostic(stderr));
            throw error;
        } finally {
            clearTimeout(watchdog);
            process.off("SIGTERM", interrupt);
            process.off("SIGINT", interrupt);
        }
    }
    return { run };
}

export async function withBrowser(executable, onEvent, check, deadline) {
    const profile = await mkdtemp(path.join(os.tmpdir(), "worldgov-browser-"));
    try {
        const child = spawn(executable, ["--headless=new", "--no-first-run", "--disable-background-networking",
            "--remote-debugging-pipe", "--user-data-dir=" + profile],
            { stdio: ["ignore", "ignore", "pipe", "pipe", "pipe"], windowsHide: true });
        await connect(child, onEvent).run((send, version) => check(send, version, profile), deadline);
    } finally {
        await rm(profile, { recursive: true, force: true, maxRetries: 5, retryDelay: 200 });
    }
}
