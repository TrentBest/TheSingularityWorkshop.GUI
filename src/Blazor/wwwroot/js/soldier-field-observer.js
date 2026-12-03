const unavailable = status => ({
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
    error: "The same-origin Soldier Field observer API is not available."
});

function getApi(iframe) {
    try {
        return iframe?.contentWindow?.SoldierFieldObserver ?? null;
    } catch {
        return null;
    }
}

export function getCapabilities(iframe) {
    const api = getApi(iframe);
    if (!api?.getCapabilities)
        return unavailable("unavailable");

    try {
        return api.getCapabilities();
    } catch (error) {
        return { ...unavailable("error"), error: String(error?.message ?? error) };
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
    const api = getApi(iframe);
    if (!api?.setObserverState)
        return { accepted: false, status: "unavailable", error: "The same-origin Soldier Field observer API is not available." };

    try {
        return api.setObserverState(snapshot);
    } catch (error) {
        return { accepted: false, status: "error", error: String(error?.message ?? error) };
    }
}

export function selectObserver(iframe, observerId) {
    const api = getApi(iframe);
    if (!api?.selectObserver)
        return { accepted: false, status: "unavailable", error: "The same-origin Soldier Field observer API is not available." };

    try {
        return api.selectObserver(observerId);
    } catch (error) {
        return { accepted: false, status: "error", error: String(error?.message ?? error) };
    }
}
