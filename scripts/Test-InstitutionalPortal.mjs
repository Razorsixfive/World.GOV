import assert from "node:assert/strict";
import { spawn } from "node:child_process";
import { createReadStream, existsSync, readFileSync } from "node:fs";
import { mkdtemp, rm } from "node:fs/promises";
import http from "node:http";
import os from "node:os";
import path from "node:path";
import { setTimeout as delay } from "node:timers/promises";

const [webRoot, executable, screenshots] = process.argv.slice(2);
if (!webRoot || !executable) throw Error("Usage: node scripts/Test-InstitutionalPortal.mjs <published-wwwroot> <chromium-executable> [screenshots-directory]");
const root = path.resolve(webRoot);
const prefix = "/World.GOV/";
const json = file => JSON.parse(readFileSync(path.join(root, "data", file), "utf8"));
const firstRecord = family => json("government/" + json("government/" + family + "/index.json").pages[0].path)[0];
const types = { ".html": "text/html", ".js": "text/javascript", ".css": "text/css", ".wasm": "application/wasm", ".json": "application/json", ".svg": "image/svg+xml" };
const dataDelay = Number(process.env.WORLDGOV_BROWSER_DATA_DELAY || 0);
let fixtureMode = "";
const server = http.createServer(async (request, response) => {
    const route = new URL(request.url, "http://localhost").pathname;
    if (!route.startsWith(prefix)) { response.writeHead(404).end(); return; }
    const asset = route.slice(prefix.length);
    if (asset.startsWith("data/") && dataDelay > 0) await delay(dataDelay);
    if (asset === "data/government/cases/index.json" && fixtureMode) {
        response.setHeader("Content-Type", "application/json");
        response.end(fixtureMode === "empty" ? JSON.stringify({ schemaVersion: 1, count: 0, pageSize: 100, pages: [] }) : "{");
        return;
    }
    if (!path.extname(asset)) response.statusCode = asset ? 404 : 200;
    const file = path.resolve(root, path.extname(asset) ? asset : "index.html");
    if (path.relative(root, file).startsWith("..") || !existsSync(file)) {
        response.writeHead(404).end();
        return;
    }
    response.setHeader("Content-Type", types[path.extname(file)] ?? "application/octet-stream");
    if (!path.extname(asset)) { response.end(readFileSync(file, "utf8").replace('<base href="/" />', '<base href="/World.GOV/" />')); return; }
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
const failures = new Set(), received = [];
const javascriptErrors = [];
function audit(ok, message) { if (!ok) failures.add(message); }
const replies = new Map();
browser.stdio[4].setEncoding("utf8").on("data", chunk => {
    buffer += chunk;
    let end;
    while ((end = buffer.indexOf("\0")) >= 0) {
        const message = JSON.parse(buffer.slice(0, end));
        buffer = buffer.slice(end + 1);
        replies.get(message.id)?.(message);
        if (message.method === "Runtime.exceptionThrown") javascriptErrors.push(message.params.exceptionDetails.text);
        if (message.method === "Runtime.consoleAPICalled" && message.params.type === "error")
            javascriptErrors.push(message.params.args.map(arg => arg.value ?? arg.description).join(" "));
        if (message.method === "Network.responseReceived") received.push(message.params.response);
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
    throw Error("Portal did not render " + expression + " at " + await evaluate("location.href + ' focus: ' + document.activeElement.outerHTML.slice(0, 250)"));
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
    const go = async route => {
        await command("Page.navigate", { url: origin + prefix + route });
        await waitFor("document.querySelector('main h1') && !document.querySelector('.boot-screen, main > [role=status]')");
        await waitFor("document.readyState === 'complete' && document.querySelectorAll('#site-language option').length > 1");
    };
    const open = selector => evaluate(`document.querySelector(${JSON.stringify(selector)}).click()`);
    const field = (selector, value, event = "change") => evaluate(`(() => {
        const input = document.querySelector(${JSON.stringify(selector)});
        input.value = ${JSON.stringify(value)};
        input.dispatchEvent(new Event(${JSON.stringify(event)}, { bubbles:true }));
    })()`);
    const dimensions = (width, height) => command("Emulation.setDeviceMetricsOverride",
        { width, height, deviceScaleFactor: 1, mobile: width <= 480 });
    if (process.env.WORLDGOV_BROWSER_MEASURE === "1") {
        await go("");
        await waitFor("document.querySelectorAll('.incident-list a').length > 0");
        printLanding();
        return;
    }
    const screenshot = async (label, quality = 78) => {
        if (!screenshots) return;
        const { mkdir, writeFile } = await import("node:fs/promises");
        await mkdir(screenshots, { recursive: true });
        const { data } = await command("Page.captureScreenshot", { format: "jpeg", quality });
        await writeFile(path.join(screenshots, label + ".jpg"), Buffer.from(data, "base64"));
    };
    const routes = ["", "start", "countries", "country/DK", "country/DE", "history", "incidents",
        "incident/DK-2025-001", "incident/DK-1963-001", "incident/DE-1990-001", "standards", "build", "about",
        "government", "government/executive", "government/agencies", "government/agencies/DIA",
        "government/cases", "government/cases/APP-001", "government/cases/INT-001", "government/cases/EFF-001",
        "government/cases/LAW-001", "government/cases/" + firstRecord("cases").publicReference, "government/activity", "government/reports",
        "government/reports/" + firstRecord("reports").id, "government/investigations", "government/budgets",
        "government/deadlines", "government/news", "government/transparency",
        "government/documents/" + firstRecord("documents").id, "government/revolutions", "government/community",
        "government/patterns", "government/cases/NO-SUCH-CASE", "not-found"];
    const widths = [320, 360, 375, 390, 414, 430, 480, 768, 1024, 1280, 1440, 1920];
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
    for (const locale of process.env.WORLDGOV_BROWSER_INTERACTION_ONLY === "1" ? [] : ["en-US", "da-DK"]) {
        await dimensions(1280, 900);
        await go("");
        await field("#site-language", locale);
        await waitFor(`document.querySelector('main').lang === '${locale}'`);
        if (locale === "en-US") printLanding();
        for (const route of routes) {
            await go(route);
            await checkWidths(route, locale);
            if (route === "government/cases/APP-001") {
                const closingBalance = locale === "da-DK" ? "84,01" : "84.01";
                audit(await evaluate(`Array.from(document.querySelectorAll('.institutional-findings dd')).some(value => value.textContent === '${closingBalance}')`),
                    "Incorrect " + locale + " formatting for the fictional closing balance");
            }
            if (route.startsWith("incident/DK-")) {
                await open(".view-switch button:last-child");
                await waitFor("document.querySelector('.view-switch button:last-child').classList.contains('selected')");
                audit(await evaluate("document.querySelector('.view-switch button:last-child').getAttribute('aria-pressed') === 'true'"), "Missing selected state: " + route);
                await checkWidths(route, locale, "developer");
            }
        }
        console.log(locale + ": " + routes.length + " route samples checked at " + (widths.length + 2) + " viewport sizes.");
    }
    {
        await go("government/patterns#ADP-034");
        await waitFor("document.querySelector('#ADP-034')?.open");
        await go("government/cases");
        await dimensions(320, 580);
        await open(".government-menu-toggle");
        await waitFor("document.querySelector('.government-menu-toggle').getAttribute('aria-expanded') === 'true'");
        await open('#government-sections a[href="government/reports"]');
        await waitFor("location.pathname.endsWith('/government/reports') && document.querySelector('.government-menu-toggle').getAttribute('aria-expanded') === 'false'");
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
    await waitFor("document.querySelectorAll('.government-pattern').length === 40");
    await evaluate("document.querySelectorAll('.government-pattern, .government-pattern details').forEach(section => section.open = true)");
    await checkWidths("government/patterns", "da-DK", "expanded");
    await go("");
    await field("#site-language", "en-US");
    await dimensions(320, 580);
    for (const selector of ["#primary-navigation button[aria-controls=nav-history]", "#primary-navigation button[aria-controls=nav-developer]"]) {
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
        await dimensions(390, 844); await go("government/cases/INT-001"); await screenshot("mobile-case");
    }
    for (const response of received.filter(r => r.status >= 400 && r.url.startsWith(origin + prefix))) {
        const relative = new URL(response.url).pathname.slice(prefix.length);
        if (path.extname(relative) && !relative.endsWith("/NO-SUCH-CASE.json"))
            failures.add("Missing static asset " + relative);
    }
    for (const error of javascriptErrors) failures.add(error);
    console.log(JSON.stringify({ failures: [...failures] }, null, 2));
    assert.equal(failures.size, 0, [...failures].join("\n"));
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
