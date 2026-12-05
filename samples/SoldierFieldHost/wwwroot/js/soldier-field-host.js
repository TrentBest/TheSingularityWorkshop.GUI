const hosts = new WeakMap();

export function attach(iframe, dotnet) {
  if (!(iframe instanceof HTMLIFrameElement)) {
    throw new TypeError("Soldier Field host requires an iframe element.");
  }

  detach(iframe);

  let canvas = null;
  let resizeObserver = null;
  let disposed = false;
  const activePointers = new Set();
  const listenerOptions = { passive: false };

  const reportError = message => {
    if (!disposed) dotnet.invokeMethodAsync("OnHostError", String(message)).catch(() => {});
  };

  const reportResize = () => {
    if (!canvas || disposed) return;
    const rect = canvas.getBoundingClientRect();
    if (rect.width > 0 && rect.height > 0) {
      dotnet.invokeMethodAsync("OnViewportResized", rect.width, rect.height).catch(reportError);
    }
  };

  const reportPointer = (phase, event) => {
    if (!canvas || disposed) return;
    const rect = canvas.getBoundingClientRect();
    const x = event.clientX - rect.left;
    const y = event.clientY - rect.top;
    dotnet.invokeMethodAsync(
      "OnPointerEvent",
      event.pointerId,
      phase,
      x,
      y,
      event.pointerType || "unknown",
      event.button,
      event.buttons
    ).catch(reportError);
  };

  const onWheel = event => {
    if (!canvas || disposed) return;
    event.preventDefault();
    const multiplier = event.deltaMode === 1 ? 16 : event.deltaMode === 2 ? canvas.clientHeight : 1;
    dotnet.invokeMethodAsync("OnWheelEvent", event.deltaY * multiplier).catch(reportError);
  };

  const onContextMenu = event => event.preventDefault();

  const onPointerDown = event => {
    if (!canvas || disposed || activePointers.has(event.pointerId)) return;
    event.preventDefault();
    try {
      canvas.setPointerCapture(event.pointerId);
      activePointers.add(event.pointerId);
      reportPointer("begin", event);
    } catch (error) {
      reportError("Pointer capture failed: " + (error?.message || error));
    }
  };

  const onPointerMove = event => {
    if (!activePointers.has(event.pointerId)) return;
    event.preventDefault();
    reportPointer("update", event);
  };

  const finishPointer = (phase, event) => {
    if (!activePointers.has(event.pointerId)) return;
    activePointers.delete(event.pointerId);
    reportPointer(phase, event);
    if (canvas?.hasPointerCapture(event.pointerId)) {
      try { canvas.releasePointerCapture(event.pointerId); } catch {}
    }
  };

  const onPointerUp = event => finishPointer("commit", event);
  const onPointerCancel = event => finishPointer("cancel", event);
  const onLostPointerCapture = event => {
    if (!activePointers.has(event.pointerId)) return;
    activePointers.delete(event.pointerId);
    reportPointer("cancel", event);
  };

  const unbindCanvas = () => {
    if (!canvas) return;
    canvas.removeEventListener("pointerdown", onPointerDown, listenerOptions);
    canvas.removeEventListener("pointermove", onPointerMove, listenerOptions);
    canvas.removeEventListener("pointerup", onPointerUp, listenerOptions);
    canvas.removeEventListener("pointercancel", onPointerCancel, listenerOptions);
    canvas.removeEventListener("lostpointercapture", onLostPointerCapture, listenerOptions);
    canvas.removeEventListener("wheel", onWheel, listenerOptions);
    canvas.removeEventListener("contextmenu", onContextMenu);
    resizeObserver?.disconnect();
    resizeObserver = null;
    const pointerIds = [...activePointers];
    activePointers.clear();
    if (!disposed) {
      for (const pointerId of pointerIds) {
        dotnet.invokeMethodAsync("OnPointerCaptureCancelled", pointerId).catch(reportError);
      }
    }
    for (const pointerId of pointerIds) {
      try { if (canvas.hasPointerCapture(pointerId)) canvas.releasePointerCapture(pointerId); } catch {}
    }
    canvas = null;
  };

  const bindCanvas = () => {
    if (disposed) return;
    try {
      const document = iframe.contentDocument;
      if (!document) throw new Error("Runner document is unavailable.");
      const nextCanvas = document.querySelector("canvas#view");
      if (!nextCanvas) throw new Error("Visualize runner canvas#view was not found.");
      if (canvas === nextCanvas) return;
      unbindCanvas();
      canvas = nextCanvas;
      canvas.style.touchAction = "none";
      canvas.addEventListener("pointerdown", onPointerDown, listenerOptions);
      canvas.addEventListener("pointermove", onPointerMove, listenerOptions);
      canvas.addEventListener("pointerup", onPointerUp, listenerOptions);
      canvas.addEventListener("pointercancel", onPointerCancel, listenerOptions);
      canvas.addEventListener("lostpointercapture", onLostPointerCapture, listenerOptions);
      canvas.addEventListener("wheel", onWheel, listenerOptions);
      canvas.addEventListener("contextmenu", onContextMenu);
      resizeObserver = new ResizeObserver(reportResize);
      resizeObserver.observe(canvas);
      reportResize();
    } catch (error) {
      reportError(error?.message || error);
    }
  };

  const onLoad = () => bindCanvas();
  iframe.addEventListener("load", onLoad);
  hosts.set(iframe, () => {
    disposed = true;
    iframe.removeEventListener("load", onLoad);
    unbindCanvas();
  });

  if (iframe.contentDocument?.readyState === "complete") bindCanvas();
}

export function detach(iframe) {
  const dispose = hosts.get(iframe);
  if (!dispose) return;
  hosts.delete(iframe);
  dispose();
}
