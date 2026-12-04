import test from "node:test";
import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";

const hostSource = await readFile(
    new URL("../../../samples/SoldierFieldHost/wwwroot/js/soldier-field-host.js", import.meta.url),
    "utf8"
);
const { attach, detach } = await import(
    "data:text/javascript;base64," + Buffer.from(hostSource).toString("base64")
);

class FakeTarget {
    listeners = new Map();

    addEventListener(name, callback) {
        const entries = this.listeners.get(name) ?? new Set();
        entries.add(callback);
        this.listeners.set(name, entries);
    }

    removeEventListener(name, callback) {
        this.listeners.get(name)?.delete(callback);
    }

    dispatch(name, event = {}) {
        for (const callback of this.listeners.get(name) ?? []) {
            callback({ preventDefault() {}, ...event });
        }
    }

    listenerCount(name) {
        return this.listeners.get(name)?.size ?? 0;
    }
}

class FakeCanvas extends FakeTarget {
    style = {};
    captures = new Set();

    constructor(rect = { left: 10, top: 20, width: 640, height: 360 }) {
        super();
        this.rect = rect;
    }

    getBoundingClientRect() {
        return this.rect;
    }

    setPointerCapture(pointerId) {
        this.captures.add(pointerId);
    }

    hasPointerCapture(pointerId) {
        return this.captures.has(pointerId);
    }

    releasePointerCapture(pointerId) {
        this.captures.delete(pointerId);
    }
}

class FakeResizeObserver {
    static instances = [];

    constructor(callback) {
        this.callback = callback;
        this.observed = null;
        this.disconnected = false;
        FakeResizeObserver.instances.push(this);
    }

    observe(target) {
        this.observed = target;
    }

    disconnect() {
        this.disconnected = true;
    }
}

class FakeIframe extends FakeTarget {
    constructor(canvas) {
        super();
        this.canvas = canvas;
        this.contentDocument = {
            readyState: "complete",
            querySelector: selector => selector === "canvas#view" ? this.canvas : null
        };
    }
}

globalThis.HTMLIFrameElement = FakeIframe;
globalThis.ResizeObserver = FakeResizeObserver;

function createHost() {
    FakeResizeObserver.instances = [];
    const canvas = new FakeCanvas();
    const iframe = new FakeIframe(canvas);
    const calls = [];
    const dotnet = {
        invokeMethodAsync(method, ...args) {
            calls.push({ method, args });
            return Promise.resolve();
        }
    };
    return { iframe, canvas, calls, dotnet };
}

test("captures and reports the complete pointer lifecycle in canvas-local coordinates", () => {
    const { iframe, canvas, calls, dotnet } = createHost();

    attach(iframe, dotnet);

    assert.equal(canvas.style.touchAction, "none");
    assert.equal(FakeResizeObserver.instances.length, 1);
    assert.equal(FakeResizeObserver.instances[0].observed, canvas);
    assert.deepEqual(calls[0], { method: "OnViewportResized", args: [640, 360] });

    canvas.dispatch("pointerdown", {
        pointerId: 7, clientX: 110, clientY: 95, pointerType: "pen", button: 0, buttons: 1
    });
    canvas.dispatch("pointermove", {
        pointerId: 7, clientX: 130, clientY: 105, pointerType: "pen", button: 0, buttons: 1
    });
    canvas.dispatch("pointerup", {
        pointerId: 7, clientX: 140, clientY: 115, pointerType: "pen", button: 0, buttons: 0
    });

    const pointerCalls = calls.filter(call => call.method === "OnPointerEvent");
    assert.deepEqual(pointerCalls.map(call => call.args.slice(0, 4)), [
        [7, "begin", 100, 75],
        [7, "update", 120, 85],
        [7, "commit", 130, 95]
    ]);
    assert.equal(canvas.hasPointerCapture(7), false);

    detach(iframe);
    assert.equal(canvas.listenerCount("pointerdown"), 0);
    assert.equal(FakeResizeObserver.instances[0].disconnected, true);
});

test("preserves secondary mouse-button identity for host pan routing", () => {
    const { iframe, canvas, calls, dotnet } = createHost();
    attach(iframe, dotnet);

    canvas.dispatch("pointerdown", {
        pointerId: 41, clientX: 40, clientY: 50, pointerType: "mouse", button: 2, buttons: 2
    });
    canvas.dispatch("pointermove", {
        pointerId: 41, clientX: 52, clientY: 61, pointerType: "mouse", button: 2, buttons: 2
    });
    canvas.dispatch("pointerup", {
        pointerId: 41, clientX: 52, clientY: 61, pointerType: "mouse", button: 2, buttons: 0
    });

    const pointerCalls = calls.filter(call => call.method === "OnPointerEvent");
    assert.equal(pointerCalls[0].args[5], 2);
    assert.equal(pointerCalls[1].args[5], 2);
    assert.equal(pointerCalls[1].args[6], 2);

    detach(iframe);
});

test("forwards wheel input in logical pixels and suppresses the native context menu", () => {
    const { iframe, canvas, calls, dotnet } = createHost();
    canvas.clientHeight = 360;
    attach(iframe, dotnet);

    let prevented = 0;
    canvas.dispatch("wheel", {
        deltaY: 2, deltaMode: 1,
        preventDefault() { prevented++; }
    });
    canvas.dispatch("contextmenu", {
        preventDefault() { prevented++; }
    });

    const wheel = calls.find(call => call.method === "OnWheelEvent");
    assert.deepEqual(wheel, { method: "OnWheelEvent", args: [32] });
    assert.equal(prevented, 2);

    detach(iframe);
    assert.equal(canvas.listenerCount("wheel"), 0);
    assert.equal(canvas.listenerCount("contextmenu"), 0);
});

test("reports browser cancellation and lost capture as terminal cancel intents", () => {
    const { iframe, canvas, calls, dotnet } = createHost();
    attach(iframe, dotnet);

    canvas.dispatch("pointerdown", {
        pointerId: 11, clientX: 20, clientY: 30, pointerType: "touch", button: 0, buttons: 1
    });
    canvas.dispatch("pointercancel", {
        pointerId: 11, clientX: 25, clientY: 35, pointerType: "touch", button: 0, buttons: 0
    });

    canvas.dispatch("pointerdown", {
        pointerId: 12, clientX: 20, clientY: 30, pointerType: "mouse", button: 0, buttons: 1
    });
    // The browser has already relinquished capture when it dispatches lostpointercapture.
    canvas.captures.delete(12);
    canvas.dispatch("lostpointercapture", {
        pointerId: 12, clientX: 22, clientY: 32, pointerType: "mouse", button: 0, buttons: 0
    });

    const terminalCalls = calls
        .filter(call => call.method === "OnPointerEvent")
        .filter(call => call.args[1] === "cancel");
    assert.deepEqual(terminalCalls.map(call => call.args[0]), [11, 12]);
    assert.equal(canvas.hasPointerCapture(11), false);
    assert.equal(canvas.hasPointerCapture(12), false);

    detach(iframe);
});

test("cancels active interactions before rebinding a replaced runner canvas", () => {
    const { iframe, canvas: firstCanvas, calls, dotnet } = createHost();
    attach(iframe, dotnet);

    firstCanvas.dispatch("pointerdown", {
        pointerId: 21, clientX: 40, clientY: 50, pointerType: "mouse", button: 0, buttons: 1
    });

    const secondCanvas = new FakeCanvas({ left: 0, top: 0, width: 800, height: 450 });
    iframe.canvas = secondCanvas;
    iframe.dispatch("load");

    assert.ok(calls.some(call =>
        call.method === "OnPointerCaptureCancelled" && call.args[0] === 21
    ));
    assert.equal(firstCanvas.hasPointerCapture(21), false);
    assert.equal(firstCanvas.listenerCount("pointerdown"), 0);
    assert.equal(secondCanvas.listenerCount("pointerdown"), 1);
    assert.equal(FakeResizeObserver.instances[0].disconnected, true);
    assert.equal(FakeResizeObserver.instances[1].observed, secondCanvas);

    detach(iframe);
});

test("does not emit pointer intents when browser pointer capture fails", () => {
    const { iframe, canvas, calls, dotnet } = createHost();
    canvas.setPointerCapture = () => { throw new Error("capture denied"); };

    attach(iframe, dotnet);
    canvas.dispatch("pointerdown", {
        pointerId: 31, clientX: 20, clientY: 30, pointerType: "mouse", button: 0, buttons: 1
    });

    assert.equal(calls.some(call => call.method === "OnPointerEvent"), false);
    assert.ok(calls.some(call =>
        call.method === "OnHostError" && String(call.args[0]).includes("capture denied")
    ));

    detach(iframe);
});
