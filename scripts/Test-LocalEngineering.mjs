// Run against the local Content or Laboratory launcher with the matching mode.
import assert from "node:assert/strict";
import { createHash } from "node:crypto";
import { setTimeout as delay } from "node:timers/promises";
import { withBrowser } from "./BrowserPipe.mjs";

const [port, mode, browser] = process.argv.slice(2);
assert.ok(/^\d+$/.test(port) && ["trusted", "offline", "lab", "lab-offline"].includes(mode) && browser,
    "Expected PORT trusted|offline|lab|lab-offline CHROMIUM_EXECUTABLE");
const laboratory = mode.startsWith("lab");
const origin = "http://127.0.0.1:" + port;
const read = async file => (await fetch(origin + "/data/" + file)).json();
const manifest = await read("manifest.json");
const { content } = await read("engineering-v1.json");
assert.equal(content.publicationId, manifest.publicationId);
assert.equal(content.incidents, (await read("api-v1/index.json")).incidentCount);
const pack = manifest.editorial;
if (laboratory) {
    assert.ok(manifest.datasets.includes("research-v1.json"));
    assert.equal(manifest.research, undefined);
    const bytes = await (await fetch(origin + "/data/research-v1.json")).arrayBuffer();
    assert.equal(createHash("sha256").update(new Uint8Array(bytes)).digest("hex"),
        "1472d267cec92b29002edb3144d5499daa95f0253c06a82fb80803171ad3e785");
}
if (!mode.endsWith("offline")) {
    assert.equal(pack.repository, "Razorsixfive/World.GOV.Content");
    assert.equal(pack.lockSha256, content.selectionDigest);
    assert.equal(pack.version, content.externalVersion);
    assert.ok(content.externalIncidents > 0 && content.packs.length > 0);
} else {
    assert.equal(pack, undefined);
    assert.equal(content.profile, "reference");
    assert.deepEqual(content.packs, []);
}

await withBrowser(browser, () => {}, async send => {
    const { targetId } = await send("Target.createTarget", { url: "about:blank" });
    const { sessionId } = await send("Target.attachToTarget", { targetId, flatten: true });
    await send("Page.navigate", { url: origin + "/engineering" }, sessionId);
    for (let i = 0; i < 120; i++) {
        const { result } = await send("Runtime.evaluate", {
            expression: `[document.querySelectorAll('.repository-status')[1]?.textContent,
                document.querySelector('.engineering')?.textContent]`, returnByValue: true
        }, sessionId);
        const [status, page] = result.value;
        if (status && page.includes("Selected packs")) {
            assert.ok(status.includes("Deployment evidence unavailable"));
            if (pack) {
                for (const value of [pack.version, pack.revision, pack.sha256, pack.lockSha256,
                    "Trusted repository", "Automated validation passed",
                    pack.discovery === "main" ? "Automatic discovery" : "Pinned recovery"])
                    assert.ok(status.includes(value), value);
                for (const id of content.packs) assert.ok(page.includes(id), id);
            } else {
                assert.ok(status.includes("Not selected") && status.includes("Not included"));
                assert.match(page, /Selected packs\s*None/);
            }
            console.log(mode, content.incidents, content.sources, status.trim());
            if (laboratory) {
                assert.ok(page.includes("Local preview · expected pack · council-1.0.0"));
                assert.ok(!page.includes("No research pack selected"));
                await send("Page.navigate", { url: origin + "/laboratory" }, sessionId);
                for (let n = 0; n < 100; n++) {
                    await delay(200);
                    const { result: trial } = await send("Runtime.evaluate", {
                        expression: `document.querySelectorAll('.research tbody tr').length === 10 &&
                            Array.from(document.querySelectorAll('.outcomes strong'), node => Number(node.textContent))`,
                        returnByValue: true
                    }, sessionId);
                    if (trial.value) {
                        assert.deepEqual(trial.value, [4211, 2, 0, 1]);
                        console.log("Laboratory playback loaded", trial.value);
                        return;
                    }
                }
                assert.fail("Laboratory did not load the trial");
            }
            return;
        }
        await delay(250);
    }
    assert.fail("Engineering did not display the local catalog");
}, 45000);
