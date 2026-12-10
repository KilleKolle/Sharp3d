// 🧊 Sharp3d Core Viewer - streams frames rendered by the genuine Sharp3d C# core, live over REST 🚀
const API = "/api/v1";
const SPIN_DEGREES_PER_SECOND = 40;
const DRAG_DEGREES_PER_PIXEL = 0.5;
const FPS_SAMPLE_MS = 1000;

const $ = (id) => document.getElementById(id);
const pixels = $("pixels");
const context = pixels.getContext("2d");
const offscreen = document.createElement("canvas");
const offscreenContext = offscreen.getContext("2d");

// 🗄️ Viewer state
const view = { rotationX: 25, rotationY: 35, dragging: null };
let framesThisSample = 0;
let sampleStartedAt = performance.now();

async function loadPresets() {
    const response = await fetch(`${API}/meshes/presets`);
    const presets = (await response.json()).data;
    $("preset").replaceChildren(...presets.map((name) => new Option(name, name)));
}

function resolution() {
    const [width, height] = $("resolution").value.split("x").map(Number);
    return { width, height };
}

async function renderFrame() {
    const { width, height } = resolution();
    const response = await fetch(`${API}/frames/render`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
            width,
            height,
            preset: $("preset").value,
            rotationXDegrees: view.rotationX,
            rotationYDegrees: view.rotationY,
        }),
    });
    return (await response.json()).data;
}

// 🖼️ Paints the core FrameBuffer's RGBA pixels, scaled up with crisp retro pixels
function drawPixels(frame) {
    const bytes = Uint8ClampedArray.from(atob(frame.rgbaBase64), (char) => char.charCodeAt(0));
    offscreen.width = frame.width;
    offscreen.height = frame.height;
    offscreenContext.putImageData(new ImageData(bytes, frame.width, frame.height), 0, 0);

    pixels.width = pixels.clientWidth * devicePixelRatio;
    pixels.height = pixels.clientHeight * devicePixelRatio;
    const scale = Math.min(pixels.width / frame.width, pixels.height / frame.height);
    context.imageSmoothingEnabled = false;
    context.clearRect(0, 0, pixels.width, pixels.height);
    context.drawImage(offscreen,
        (pixels.width - frame.width * scale) / 2, (pixels.height - frame.height * scale) / 2,
        frame.width * scale, frame.height * scale);
}

function showFrame(frame) {
    const ascii = $("mode").value === "ascii";
    pixels.classList.toggle("hidden", ascii);
    $("ascii").classList.toggle("hidden", !ascii);
    if (ascii) {
        $("ascii").textContent = frame.asciiArt.join("\n");
    } else {
        drawPixels(frame);
    }
    $("edges").textContent = frame.edgesDrawn;
    $("lit").textContent = frame.pixelsLit.toLocaleString();
}

function countFrame(now) {
    framesThisSample += 1;
    if (now - sampleStartedAt < FPS_SAMPLE_MS) return;
    $("fps").textContent = Math.round((framesThisSample * 1000) / (now - sampleStartedAt));
    framesThisSample = 0;
    sampleStartedAt = now;
}

// 🔁 One request at a time, so the server is never flooded (responsible streaming™ 🌱)
async function renderLoop() {
    let previous = performance.now();
    for (;;) {
        const now = performance.now();
        if ($("spin").checked && !view.dragging) {
            view.rotationY = (view.rotationY + ((now - previous) / 1000) * SPIN_DEGREES_PER_SECOND) % 360;
        }
        previous = now;
        try {
            showFrame(await renderFrame());
            countFrame(performance.now());
        } catch {
            await new Promise((resolve) => setTimeout(resolve, FPS_SAMPLE_MS));
        }
        await new Promise((resolve) => requestAnimationFrame(resolve));
    }
}

// 👆 Drag to rotate, with mouse or touch
const stage = $("stage");
stage.addEventListener("pointerdown", (event) => {
    view.dragging = { x: event.clientX, y: event.clientY };
    stage.setPointerCapture(event.pointerId);
});
stage.addEventListener("pointermove", (event) => {
    if (!view.dragging) return;
    view.rotationY += (event.clientX - view.dragging.x) * DRAG_DEGREES_PER_PIXEL;
    view.rotationX = Math.max(-89, Math.min(89, view.rotationX + (event.clientY - view.dragging.y) * DRAG_DEGREES_PER_PIXEL));
    view.dragging = { x: event.clientX, y: event.clientY };
});
stage.addEventListener("pointerup", () => { view.dragging = null; });
stage.addEventListener("pointercancel", () => { view.dragging = null; });

await loadPresets();
renderLoop();
