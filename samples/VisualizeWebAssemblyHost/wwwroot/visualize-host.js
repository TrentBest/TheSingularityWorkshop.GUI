import { createVisualizerBrowserRuntime } from "./visualize/browser-runtime.mjs";
import { parseVisualizerBrowserSubmission } from "./visualize/browser-submission.mjs";

let runtime;
let submission;

async function loadSubmission(url) {
  const response = await fetch(url, { cache: "no-store" });
  if (!response.ok) throw new Error("Could not load the Visualize frame fixture (" + response.status + ").");
  return parseVisualizerBrowserSubmission(await response.text());
}

export async function initialize(canvas, submissionUrl) {
  runtime = createVisualizerBrowserRuntime({
    canvas,
    onStateChange: ({ state, detail }) => {
      if (state === "unavailable") console.error("Visualize runtime unavailable:", detail);
    }
  });
  runtime.observeSize();
  submission = await loadSubmission(submissionUrl);
  await runtime.initialize();
  const delivery = await runtime.submit(submission);
  return describe(delivery);
}

export async function submitFrame() {
  if (!runtime || !submission) throw new Error("The Visualize host has not initialized.");
  return describe(await runtime.submit(submission));
}

function describe(delivery) {
  const result = delivery.result;
  return "SUBMITTED · frame " + delivery.sequence +
    " · source " + delivery.sourceId + " @ " + delivery.sourceRevision +
    " · ordered draw calls " + result.drawCalls +
    " · indices " + result.indexCount;
}

export async function dispose() {
  if (runtime) await runtime.dispose();
  runtime = undefined;
  submission = undefined;
}
