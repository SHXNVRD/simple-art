const cancelledResult = "__simple_art_cancelled__";
const errorResultPrefix = "__simple_art_error__:";

let workerExports = {};
let startupError = null;
let currentJob = null;
let isProcessing = false;
const pendingJobs = [];
const cancelledRequests = new Set();

async function initialize(dotnetJsUrl, assemblyName) {
    try {
        const { dotnet } = await import(dotnetJsUrl);
        const { getAssemblyExports, getConfig } = await dotnet.create();
        const mainAssemblyName = getConfig().mainAssemblyName;

        workerExports = { ...await getAssemblyExports(mainAssemblyName) };

        if (assemblyName && assemblyName !== mainAssemblyName) {
            workerExports = { ...workerExports, ...await getAssemblyExports(assemblyName) };
        }

        self.postMessage({ type: "ready" });
    } catch (err) {
        const errorMessage = err?.message ?? String(err);
        startupError = errorMessage;
        console.error("[Worker] Failed to initialize .NET:", err);
        self.postMessage({ type: "ready", error: errorMessage });
    }
}

function resolveExport(method) {
    return method.split('.').reduce((obj, part) => obj?.[part], workerExports);
}

async function processQueue() {
    if (isProcessing)
        return;

    isProcessing = true;

    try {
        while (pendingJobs.length > 0) {
            const job = pendingJobs.shift();

            if (cancelledRequests.delete(job.requestId)) {
                self.postMessage({
                    type: "result",
                    requestId: job.requestId,
                    error: "Generation cancelled"
                });
                continue;
            }

            currentJob = job;

            try {
                if (Object.keys(workerExports).length === 0) {
                    throw new Error(startupError || "Worker .NET runtime not loaded");
                }

                const fn = resolveExport(job.method);
                if (typeof fn !== 'function') {
                    throw new Error(`Method not found: ${job.method}`);
                }

                const result = await fn(...job.args, job.requestId);

                if (result === cancelledResult) {
                    throw new Error("Generation cancelled");
                }

                if (typeof result === "string" && result.startsWith(errorResultPrefix)) {
                    throw new Error(result.slice(errorResultPrefix.length));
                }

                self.postMessage({ type: "result", requestId: job.requestId, result }, collectTransferables(result));
            } catch (err) {
                self.postMessage({ type: "result", requestId: job.requestId, error: err?.message ?? String(err) });
            } finally {
                currentJob = null;
            }
        }
    } finally {
        isProcessing = false;
    }
}

function cancelJob(requestId) {
    if (currentJob?.requestId !== requestId) {
        cancelledRequests.add(requestId);
        return;
    }

    try {
        const cancel = resolveExport("Client.Worker.WorkerMethods.CancelGeneration");
        if (typeof cancel === "function") {
            cancel(requestId);
        }
    } catch (err) {
        console.error("[Worker] Failed to cancel generation:", err);
    }
}

self.addEventListener('message', async (e) => {
    if (e.data.type === 'init') {
        await initialize(e.data.dotnetJsUrl, e.data.assemblyName);
        return;
    }

    if (e.data.type === 'cancel') {
        cancelJob(e.data.requestId);
        return;
    }

    pendingJobs.push({
        method: e.data.method,
        args: e.data.args,
        requestId: e.data.requestId
    });
    void processQueue();
});

function collectTransferables(value) {
    if (ArrayBuffer.isView(value)) return [value.buffer];
    if (value instanceof ArrayBuffer) return [value];
    return [];
}
