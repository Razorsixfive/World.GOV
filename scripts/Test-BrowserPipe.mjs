import assert from "node:assert/strict";
import { EventEmitter } from "node:events";
import { PassThrough } from "node:stream";
import test from "node:test";
import { connect, diagnostic, withBrowser } from "./BrowserPipe.mjs";

function harness() {
    const child = new EventEmitter();
    const writer = new PassThrough(), reader = new PassThrough();
    child.stdio = [null, null, null, writer, reader];
    child.stderr = new PassThrough();
    child.pid = 1;
    child.exitCode = child.signalCode = null;
    function exit(code) {
        child.exitCode = code;
        child.emit("exit", code, null);
        child.emit("close", code, null);
    }
    child.kill = () => exit(1);
    const pipe = connect(child, () => {});
    const methods = [];
    writer.on("data", data => {
        const { method, id } = JSON.parse(data.toString().slice(0, -1));
        methods.push(method);
        if (method === "Browser.getVersion" || method === "Browser.close") {
            const frame = JSON.stringify({ id, result: { product: "Chrome/1.2" } }) + "\0";
            reader.write(frame.slice(0, 3));
            reader.write(frame.slice(3));
            if (method === "Browser.close") queueMicrotask(() => exit(0));
        }
    });
    return { pipe, writer, reader, exit, child, methods };
}

test("readiness precedes probes and shutdown requires a reply and exit", async () => {
    const { pipe, methods } = harness();
    await pipe.run(async (_, version) => {
        assert.equal(version.product, "Chrome/1.2");
        assert.deepEqual(methods, ["Browser.getVersion"]);
    });
    assert.deepEqual(methods, ["Browser.getVersion", "Browser.close"]);
});

for (const [name, interrupt] of [
    ["process exit", h => h.exit(42)],
    ["early zero exit", h => h.exit(0)],
    ["read reset", h => h.reader.emit("error", { code: "ECONNRESET" })],
    ["broken write", h => h.writer.emit("error", { code: "EPIPE" })],
    ["unexpected EOF", h => h.reader.emit("end")],
    ["closed pipe", h => h.writer.emit("close")],
    ["corrupt frame", h => h.reader.write("invalid\0")]
]) {
    test(name + " rejects all pending and subsequent commands", async () => {
        const h = harness();
        let outcomes;
        await assert.rejects(h.pipe.run(async send => {
            const a = send("Page.enable"), b = send("Runtime.enable");
            interrupt(h);
            outcomes = Promise.allSettled([a, b, send("Page.navigate")]);
            await outcomes;
        }), /Chromium verification/);
        assert.ok((await outcomes).every(x => x.status === "rejected"));
        assert.equal(h.methods.length, 3);
    });
}

test("a hung command fails promptly", async () => {
    const h = harness();
    await assert.rejects(h.pipe.run(send => send("Page.enable", {}, null, 10)), /timed out/);
});

test("spawn failure never reaches checks", async () => {
    await assert.rejects(withBrowser("worldgov-missing-browser-682", () => {}, () => assert.fail()), /ENOENT/);
});

test("a crash after the last check invalidates the run", async () => {
    const h = harness();
    h.writer.on("data", data => {
        if (data.includes("Browser.close")) h.exit(23);
    });
    await assert.rejects(h.pipe.run(async () => {}), /Chromium shutdown/);
});

test("diagnostics never echo browser-controlled content", () => {
    const secret = "/private/profile\n::error::token";
    assert.equal(diagnostic(secret), "unclassified Chromium stderr");
    assert.match(diagnostic(secret + " No usable sandbox!"), /^sandbox unavailable/);
    assert.equal(diagnostic(secret + " error while loading shared libraries"), "missing native dependency");
});
