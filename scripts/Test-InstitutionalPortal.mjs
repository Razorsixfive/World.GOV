import assert from "node:assert/strict";
import { spawn } from "node:child_process";
import { createReadStream, existsSync } from "node:fs";
import { mkdtemp, rm } from "node:fs/promises";
import http from "node:http";
import os from "node:os";
import path from "node:path";
import { setTimeout as delay } from "node:timers/promises";

const [webRoot, executable] = process.argv.slice(2);
if (!webRoot || !executable) throw Error("Usage: node scripts/Test-InstitutionalPortal.mjs <published-wwwroot> <chromium-executable>");
const root = path.resolve(webRoot);
const types = { ".html": "text/html", ".js": "text/javascript", ".css": "text/css", ".wasm": "application/wasm", ".json": "application/json", ".svg": "image/svg+xml" };
const server = http.createServer((request, response) => {
    const route = new URL(request.url, "http://localhost").pathname;
    const file = path.resolve(root, path.extname(route) ? "." + route : "index.html");
    if (path.relative(root, file).startsWith("..") || !existsSync(file)) {
        response.writeHead(404).end();
        return;
    }
    response.setHeader("Content-Type", types[path.extname(file)] ?? "application/octet-stream");
    createReadStream(file).on("error", () => response.destroy()).pipe(response);
});
await new Promise(resolve => server.listen(0, "127.0.0.1", resolve));
const origin = "http://127.0.0.1:" + server.address().port;
const profile = await mkdtemp(path.join(os.tmpdir(), "worldgov-browser-"));
const browser = spawn(executable, ["--headless=new", "--no-first-run", "--disable-background-networking",
    "--remote-debugging-pipe", "--user-data-dir=" + profile], { stdio: ["ignore", "ignore", "ignore", "pipe", "pipe"], windowsHide: true });
const exited = new Promise((resolve, reject) => browser.once("exit", resolve).once("error", reject));

// Chromium's private debugging pipe carries null-delimited JSON. No debugger port is exposed.
let sequence = 0, session, buffer = "";
const replies = new Map();
browser.stdio[4].setEncoding("utf8").on("data", chunk => {
    buffer += chunk;
    let end;
    while ((end = buffer.indexOf("\0")) >= 0) {
        const message = JSON.parse(buffer.slice(0, end));
        buffer = buffer.slice(end + 1);
        replies.get(message.id)?.(message);
    }
});
function command(method, params = {}, sessionId = session) {
    const id = ++sequence;
    return new Promise((resolve, reject) => {
        const timeout = setTimeout(() => { replies.delete(id); reject(Error(method + " timed out")); }, 15000);
        replies.set(id, message => {
            clearTimeout(timeout);
            replies.delete(id);
            if (message.error) reject(Error(message.error.message));
            else resolve(message.result);
        });
        browser.stdio[3].write(JSON.stringify({ id, method, params, sessionId }) + "\0");
    });
}
async function evaluate(expression) {
    const { result, exceptionDetails } = await command("Runtime.evaluate", { expression, returnByValue: true });
    if (exceptionDetails) throw Error(exceptionDetails.text);
    return result.value;
}
async function waitFor(expression) {
    for (let i = 0; i < 200; i++) {
        if (await evaluate(expression)) return;
        await delay(100);
    }
    throw Error("Portal did not render " + expression);
}
async function check() {
    const { targetId } = await command("Target.createTarget", { url: "about:blank" });
    session = (await command("Target.attachToTarget", { targetId, flatten: true })).sessionId;
    await command("Page.enable");
    for (const [route, selector] of [
        ["patterns", ".government-pattern"], ["cases/INT-001", ".institutional-findings"],
        ["cases/APP-001", ".institutional-findings"], ["investigations", ".government-row .government-values"]
    ]) {
        await command("Page.navigate", { url: origin + "/government/" + route });
        await waitFor(`document.querySelector(${JSON.stringify(selector)}) !== null`);
        if (route.startsWith("cases/")) await waitFor(`document.querySelector('.eyebrow') && document.body.innerText.includes('${route.slice(6)}')`);
        if (route === "patterns") {
            const setFilter = value => evaluate(`(() => { const field = document.querySelector('input[type=search]');
                field.value = ${JSON.stringify(value)}; field.dispatchEvent(new Event('input', { bubbles:true })); })()`);
            await setFilter("CircularSourceVerification");
            await waitFor("document.querySelectorAll('.government-pattern').length === 1 && document.querySelector('.government-pattern').id === 'ADP-034'");
            await setFilter("");
            await waitFor("document.querySelectorAll('.government-pattern').length > 1");
            await evaluate("document.querySelectorAll('details').forEach(section => section.open = true)");
        }
        for (const width of [320, 375, 768, 1280]) {
            await command("Emulation.setDeviceMetricsOverride", { width, height: 800, deviceScaleFactor: 1, mobile: false });
            const fits = await evaluate(`(() => { const section = document.querySelector('${selector}').closest('section');
                return section.scrollWidth <= section.clientWidth + 1 && section.getBoundingClientRect().right <= innerWidth + 1; })()`);
            assert.ok(fits, route + " overflows at " + width + "px");
        }
        console.log(route + " passed at 320, 375, 768 and 1280 CSS pixels.");
    }
}
try {
    await Promise.race([check(), exited.then(() => { throw Error("Browser exited during verification"); })]);
} finally {
    if (browser.pid && browser.exitCode === null) {
        await command("Browser.close").catch(() => browser.kill());
        await exited;
    }
    server.close();
    if (path.dirname(profile) === path.resolve(os.tmpdir()) && path.basename(profile).startsWith("worldgov-browser-"))
        await rm(profile, { recursive: true, force: true, maxRetries: 5, retryDelay: 200 });
}
