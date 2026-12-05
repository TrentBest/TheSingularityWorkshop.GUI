import test from "node:test";
import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";

const bridgeSource = await readFile(
    new URL("../../../src/Blazor/wwwroot/js/soldier-field-observer.js", import.meta.url),
    "utf8"
);
const { getObserverState, updateViewport } = await import(
    "data:text/javascript;base64," + Buffer.from(bridgeSource).toString("base64")
);

const observerState = {
    schemaVersion: 1,
    sceneId: "soldier-field.exoskeleton",
    coordinateSpaceId: "soldier-field.world",
    observerId: "soldier-field.default",
    position: [0, 0.95, -8],
    orientation: [0, 0, 0, 1],
    projection: {
        kind: "perspective",
        verticalFieldOfViewRadians: 0.86,
        near: 0.1,
        far: 1000
    },
    viewport: { width: 1280, height: 800 }
};

function createRunner(overrides = {}) {
    const calls = { getCapabilities: 0, getObserverState: 0, setObserverState: [] };
    const capabilities = {
        schemaVersion: 1,
        sceneId: "soldier-field.exoskeleton",
        coordinateSpaceId: "soldier-field.world",
        status: "ready",
        capabilities: { observerPoseUpdate: "supported", perspectiveProjection: "supported", viewportResize: "supported" },
        ...overrides.capabilities
    };
    const api = {
        getCapabilities() {
            calls.getCapabilities++;
            return capabilities;
        },
        getObserverState(observerId) {
            calls.getObserverState++;
            return overrides.observer === undefined
                ? observerId === observerState.observerId ? observerState : null
                : overrides.observer;
        },
        setObserverState(snapshot) {
            calls.setObserverState.push(snapshot);
            return overrides.result ?? { accepted: true, status: "applied", snapshot };
        }
    };
    return {
        iframe: { contentWindow: { SoldierFieldObserver: api } },
        calls
    };
}

test("updates only viewport dimensions and preserves renderer-owned pose and projection", () => {
    const { iframe, calls } = createRunner();

    const result = updateViewport(iframe, observerState.observerId, 1920, 1080);

    assert.equal(result.accepted, true);
    assert.equal(calls.getCapabilities, 1);
    assert.equal(calls.getObserverState, 1);
    assert.equal(calls.setObserverState.length, 1);
    assert.deepEqual(calls.setObserverState[0], {
        ...observerState,
        viewport: { width: 1920, height: 1080 }
    });
    assert.deepEqual(observerState.viewport, { width: 1280, height: 800 });
});

test("fails closed for mismatched observer identity, readiness, or resize capability", () => {
    const cases = [
        [{ capabilities: { sceneId: "other.scene" } }, "unsupported"],
        [{ capabilities: { coordinateSpaceId: "other.world" } }, "unsupported"],
        [{ capabilities: { status: "not-ready" } }, "not-ready"],
        [{ capabilities: { capabilities: { viewportResize: "unknown" } } }, "unsupported"]
    ];

    for (const [overrides, expectedStatus] of cases) {
        const { iframe, calls } = createRunner(overrides);
        const result = updateViewport(iframe, observerState.observerId, 1600, 900);
        assert.equal(result.status, expectedStatus);
        assert.equal(calls.getObserverState, 0);
        assert.equal(calls.setObserverState.length, 0);
    }
});

test("rejects invalid observer IDs and viewport dimensions before reading observer state", () => {
    const invalidCalls = [
        ["", 100, 100],
        ["bad observer", 100, 100],
        [observerState.observerId, 0, 100],
        [observerState.observerId, 100, Number.POSITIVE_INFINITY],
        [observerState.observerId, Number.NaN, 100]
    ];

    for (const [observerId, width, height] of invalidCalls) {
        const { iframe, calls } = createRunner();
        assert.equal(updateViewport(iframe, observerId, width, height).status, "invalid");
        assert.equal(calls.getObserverState, 0);
        assert.equal(calls.setObserverState.length, 0);
    }
});

test("does not submit a snapshot for an unknown observer", () => {
    const { iframe, calls } = createRunner({ observer: null });

    const result = updateViewport(iframe, observerState.observerId, 1600, 900);

    assert.equal(result.status, "unknown-observer");
    assert.equal(calls.setObserverState.length, 0);
});

test("converts inaccessible iframe and renderer exceptions into explicit failures", () => {
    const inaccessible = {};
    Object.defineProperty(inaccessible, "contentWindow", {
        get() { throw new Error("cross-origin access denied"); }
    });
    assert.equal(updateViewport(inaccessible, observerState.observerId, 1600, 900).status, "unavailable");

    const { iframe } = createRunner();
    iframe.contentWindow.SoldierFieldObserver.getCapabilities = () => {
        throw new Error("renderer failure");
    };
    assert.equal(updateViewport(iframe, observerState.observerId, 1600, 900).status, "error");
});

test("reads a registered observer snapshot only from the matching ready Visualize contract", () => {
    const { iframe, calls } = createRunner();

    assert.deepEqual(getObserverState(iframe, observerState.observerId), observerState);
    assert.equal(calls.getCapabilities, 1);
    assert.equal(calls.getObserverState, 1);

    assert.equal(getObserverState(iframe, "missing.observer"), null);
    assert.equal(calls.getObserverState, 2);
});

test("fails closed when reading observer state from an unready or mismatched runner", () => {
    for (const overrides of [
        { capabilities: { status: "not-ready" } },
        { capabilities: { sceneId: "other.scene" } },
        { capabilities: { coordinateSpaceId: "other.world" } },
        { capabilities: { capabilities: { observerPoseUpdate: "unknown" } } },
        { capabilities: { capabilities: { perspectiveProjection: "unsupported" } } }
    ]) {
        const { iframe, calls } = createRunner(overrides);
        assert.equal(getObserverState(iframe, observerState.observerId), null);
        assert.equal(calls.getObserverState, 0);
    }
});
