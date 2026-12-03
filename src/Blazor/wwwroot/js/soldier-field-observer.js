function inspectApi(iframe) {
    if (!iframe)
        return { api: null, status: "unavailable", error: "A runner iframe is required." };

    try {
        const frameWindow = iframe.contentWindow;
        if (!frameWindow)
            return { api: null, status: "unavailable", error: "The runner iframe has no content window." };

        const api = frameWindow.SoldierFieldObserver;
        if (!api?.getCapabilities)
            return { api: null, status: "not-ready", error: "The runner has not exposed its observer API yet." };

        return { api, status: "ready", error: null };
    } catch {
        return { api: null, status: "unavailable", error: "The runner must be hosted on the same origin as the Blazor host." };
    }
}

function unavailable(status, error) {
    return {
        schemaVersion: 1,
        sceneId: "soldier-field.exoskeleton",
        coordinateSpaceId: "soldier-field.world",
        status,
        capabilities: {
            observerPoseUpdate: "unknown",
            perspectiveProjection: "unknown",
            orthographicProjection: "unsupported",
            viewportResize: "unknown",
            multipleObserverIdentities: "unknown"
        },
        activeObserverId: null,
        observerCount: 0,
        error
    };
}

export function getCapabilities(iframe) {
    const inspected = inspectApi(iframe);
    if (!inspected.api)
        return unavailable(inspected.status, inspected.error);

    try {
        return inspected.api.getCapabilities();
    } catch (error) {
        return unavailable("error", String(error?.message ?? error));
    }
}

export async function waitForReady(iframe, timeoutMilliseconds) {
    const deadline = Date.now() + timeoutMilliseconds;
    do {
        const capabilities = getCapabilities(iframe);
        if (capabilities.status === "ready" || capabilities.status === "error" ||
            capabilities.status === "unavailable")
            return capabilities;
        await new Promise(resolve => setTimeout(resolve, 100));
    } while (Date.now() < deadline);

    return { ...getCapabilities(iframe), status: "timeout", error: "The WebGPU observer API did not become ready before the host timeout." };
}

export function setObserverState(iframe, snapshot) {
    const inspected = inspectApi(iframe);
    if (!inspected.api)
        return { accepted: false, status: inspected.status, error: inspected.error };

    try {
        return inspected.api.setObserverState(snapshot);
    } catch (error) {
        return { accepted: false, status: "error", error: String(error?.message ?? error) };
    }
}

export function selectObserver(iframe, observerId) {
    const inspected = inspectApi(iframe);
    if (!inspected.api)
        return { accepted: false, status: inspected.status, error: inspected.error };

    try {
        return inspected.api.selectObserver(observerId);
    } catch (error) {
        return { accepted: false, status: "error", error: String(error?.message ?? error) };
    }
}
