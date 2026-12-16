import assert from "node:assert/strict";
import { chromium } from "playwright";

const baseUrl = process.env.GUI_BROWSER_ACCEPTANCE_URL ?? "http://127.0.0.1:5055";
const browser = await chromium.launch({ headless: true });
const page = await browser.newPage({ viewport: { width: 1280, height: 900 } });
const pageErrors = [];

page.on("pageerror", error => pageErrors.push(error.message));
await page.addInitScript(() => {
    const NativeResizeObserver = window.ResizeObserver;
    window.__guiObserverDisconnects = 0;

    window.ResizeObserver = function (callback) {
        const observer = new NativeResizeObserver(callback);
        const targets = [];
        const nativeObserve = observer.observe.bind(observer);
        const nativeDisconnect = observer.disconnect.bind(observer);

        observer.observe = (target, options) => {
            targets.push(target);
            return nativeObserve(target, options);
        };
        observer.disconnect = () => {
            if (targets.some(target => target.hasAttribute("data-gui-adaptive-layout"))) {
                window.__guiObserverDisconnects += 1;
            }
            return nativeDisconnect();
        };

        return observer;
    };
});

try {
    const response = await page.goto(`${baseUrl}/adaptive-layout-acceptance`, { waitUntil: "networkidle" });
    assert.equal(response?.status(), 200, "acceptance host must return HTTP 200");

    const host = page.locator("#layout-host");
    const adaptive = page.locator("[data-gui-adaptive-layout]");
    const root = page.locator("#acceptance-root");

    await assert.doesNotReject(async () => {
        await page.waitForFunction(() => {
            const element = document.querySelector("[data-gui-adaptive-layout]");
            return element && element.dataset.guiLayoutState === "awaiting-measurement";
        }, null, { timeout: 15000 });
    }, "hidden host should mount before its first positive measurement");

    await page.locator("#reveal-host").click();
    await page.waitForFunction(() => {
        const element = document.querySelector("#acceptance-root");
        return element?.style.width === "720px";
    }, null, { timeout: 15000 });
    assert.equal(await adaptive.getAttribute("data-gui-layout-state"), "measured");

    await page.locator("#hide-host").click();
    await page.locator("#resize-narrow").click();
    assert.equal(await host.evaluate(element => getComputedStyle(element).display), "none");

    await page.locator("#reveal-host").click();
    await page.waitForFunction(() => {
        const element = document.querySelector("#acceptance-root");
        return element?.style.width === "320px";
    }, null, { timeout: 15000 });
    assert.equal(await root.evaluate(element => element.style.width), "320px",
        "revealing a resized host must produce a fresh .NET plan and DOM geometry");

    await page.locator("#resize-wide").click();
    await page.waitForFunction(() => {
        const element = document.querySelector("#acceptance-root");
        return element?.style.width === "560px";
    }, null, { timeout: 15000 });

    await page.locator("#unmount-layout").click();
    await page.waitForFunction(() => !document.querySelector("[data-gui-adaptive-layout]"));
    await page.waitForFunction(() => window.__guiObserverDisconnects > 0);
    assert.equal(await page.locator("#host-state").innerText().then(text => text.includes("unmounted")), true);
    assert.deepEqual(pageErrors, [], "browser must not report unhandled page errors");

    console.log("PASS: real ResizeObserver measurement, hidden-to-visible replan, resize-driven DOM geometry, and observer disposal.");
} finally {
    await browser.close();
}
