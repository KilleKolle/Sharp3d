// 🏌️⛳ Vector Golf™ 3D client - blazingly fast, immersive, and AI-powered 🚀
import * as THREE from "three";
import { OrbitControls } from "three/addons/controls/OrbitControls.js";
import confetti from "canvas-confetti";

// 🔢 Constants for maximum maintainability
const API = "/api/v1";
const COURSE_SIZE = 9;
const HOT_DISTANCE = 2;
const WARM_DISTANCE = 5;
const BALL_RADIUS = 0.22;
const COLORS = { hot: 0xef4444, warm: 0xf59e0b, cold: 0x38bdf8, aim: 0xffffff, grass: 0x14532d, flag: 0xef4444 };

const $ = (id) => document.getElementById(id);

// 🎬 Step 1: Set up the world-class 3D scene
const renderer = new THREE.WebGLRenderer({ canvas: $("scene"), antialias: true });
renderer.setPixelRatio(Math.min(window.devicePixelRatio, 2));
renderer.shadowMap.enabled = true;

const scene = new THREE.Scene();
scene.background = new THREE.Color(0x0b1020);
scene.fog = new THREE.Fog(0x0b1020, 25, 60);

const camera = new THREE.PerspectiveCamera(55, 1, 0.1, 200);
const CAMERA_OFFSET = new THREE.Vector3(12.5, 8.5, 12.5);
// 📱 Portrait screens see less width, so the camera backs off (responsive 3D, very modern ✨)
const PORTRAIT_PULLBACK = 1.1;

const controls = new OrbitControls(camera, renderer.domElement);
controls.target.set(COURSE_SIZE / 2, COURSE_SIZE / 3, COURSE_SIZE / 2);
controls.enableDamping = true;

// 💡 Step 2: Cinematic lighting for photorealistic vibes
scene.add(new THREE.HemisphereLight(0xbfdbfe, 0x14532d, 0.8));
const sun = new THREE.DirectionalLight(0xffffff, 2);
sun.position.set(10, 20, 5);
sun.castShadow = true;
sun.shadow.mapSize.set(1024, 1024);
sun.shadow.camera.left = sun.shadow.camera.bottom = -12;
sun.shadow.camera.right = sun.shadow.camera.top = 12;
scene.add(sun);

// 🌱 Step 3: The golf course (premium grass, sustainably rendered)
const grass = new THREE.Mesh(
    new THREE.PlaneGeometry(COURSE_SIZE + 6, COURSE_SIZE + 6),
    new THREE.MeshStandardMaterial({ color: COLORS.grass, roughness: 0.9 }),
);
grass.rotation.x = -Math.PI / 2;
grass.position.set(COURSE_SIZE / 2, -0.3, COURSE_SIZE / 2);
grass.receiveShadow = true;
scene.add(grass);

// 📐 Step 4: The 3D search space, visualised as a glowing wireframe cube (Sharp3d is a wireframe engine after all!)
const cube = new THREE.LineSegments(
    new THREE.EdgesGeometry(new THREE.BoxGeometry(COURSE_SIZE, COURSE_SIZE, COURSE_SIZE)),
    new THREE.LineBasicMaterial({ color: 0xa855f7 }),
);
cube.position.set(COURSE_SIZE / 2, COURSE_SIZE / 2, COURSE_SIZE / 2);
scene.add(cube);

const grid = new THREE.GridHelper(COURSE_SIZE, COURSE_SIZE, 0x22c55e, 0x166534);
grid.position.set(COURSE_SIZE / 2, 0, COURSE_SIZE / 2);
scene.add(grid);

// 🎯 Step 5: The aiming reticle, with guide lines down to the grass
const aim = new THREE.Mesh(
    new THREE.SphereGeometry(BALL_RADIUS, 24, 16),
    new THREE.MeshStandardMaterial({ color: COLORS.aim, transparent: true, opacity: 0.55, emissive: 0x334155 }),
);
scene.add(aim);
const aimLineGeometry = new THREE.BufferGeometry().setFromPoints([new THREE.Vector3(), new THREE.Vector3()]);
const aimLine = new THREE.Line(aimLineGeometry, new THREE.LineDashedMaterial({ color: 0xffffff, dashSize: 0.2, gapSize: 0.15 }));
scene.add(aimLine);

// ⛳ Step 6: The flag, hidden until the secret point is found
const flag = new THREE.Group();
const pole = new THREE.Mesh(
    new THREE.CylinderGeometry(0.04, 0.04, 2.4),
    new THREE.MeshStandardMaterial({ color: 0xe2e8f0 }),
);
pole.position.y = 1.2;
const cloth = new THREE.Mesh(
    new THREE.PlaneGeometry(0.9, 0.55),
    new THREE.MeshStandardMaterial({ color: COLORS.flag, side: THREE.DoubleSide }),
);
cloth.position.set(0.45, 2.1, 0);
flag.add(pole, cloth);
flag.visible = false;
scene.add(flag);

// 🏌️ Golf balls from previous shots (a beautiful history of your journey)
const ballGeometry = new THREE.SphereGeometry(BALL_RADIUS, 24, 16);
const shots = [];

// 🗄️ Game state
let gameId = null;
let busy = false;
const flying = [];

function aimPosition() {
    return { x: Number($("x").value), y: Number($("y").value), z: Number($("z").value) };
}

function updateAim() {
    const p = aimPosition();
    for (const axis of ["x", "y", "z"]) $(`${axis}Out`).textContent = p[axis];
    aim.position.set(p.x, p.y, p.z);
    aimLineGeometry.setFromPoints([new THREE.Vector3(p.x, p.y, p.z), new THREE.Vector3(p.x, 0, p.z)]);
    aimLine.computeLineDistances();
}

function temperatureColor(distance) {
    if (distance <= HOT_DISTANCE) return COLORS.hot;
    if (distance <= WARM_DISTANCE) return COLORS.warm;
    return COLORS.cold;
}

// 🚀 Launches a ball along a majestic parabolic arc from the tee
function launchBall(target, color) {
    const ball = new THREE.Mesh(
        ballGeometry,
        new THREE.MeshStandardMaterial({ color, emissive: color, emissiveIntensity: 0.35 }),
    );
    ball.castShadow = true;
    const start = new THREE.Vector3(-2, 0, -2);
    ball.position.copy(start);
    scene.add(ball);
    shots.push(ball);
    flying.push({ ball, start, end: new THREE.Vector3(target.x, target.y, target.z), t: 0 });
}

function clearCourse() {
    for (const ball of shots) scene.remove(ball);
    shots.length = 0;
    flying.length = 0;
    flag.visible = false;
}

async function api(path, options = {}) {
    const response = await fetch(`${API}${path}`, {
        headers: { "Content-Type": "application/json" },
        ...options,
    });
    $("synergy").textContent = response.headers.get("X-Synergy-Level") ?? "100";
    return { ok: response.ok, body: await response.json() };
}

async function loadMotivation() {
    const { body } = await api("/ai/motivation");
    $("motivation").textContent = `${body.data.quote} — ${body.data.author}`;
}

async function newGame() {
    clearCourse();
    $("winBanner").classList.add("hidden");
    $("strokes").textContent = "0";
    $("distance").textContent = "–";
    $("temperature").textContent = "⛳ Aim your shot!";
    $("caddie").textContent = "🤖 A new secret point has been hidden. Good luck, champion! 🍀";
    const { body } = await api("/minigames/vector-golf/", { method: "POST" });
    gameId = body.data.gameId;
    loadMotivation();
}

async function swing() {
    if (busy || !gameId) return;
    busy = true;
    $("swing").disabled = true;
    try {
        const target = aimPosition();
        const { ok, body } = await api(`/minigames/vector-golf/${gameId}/guesses`, {
            method: "POST",
            body: JSON.stringify(target),
        });
        if (!ok) {
            $("caddie").textContent = body.message;
            return;
        }
        const result = body.data;
        launchBall(target, temperatureColor(result.distance));
        $("strokes").textContent = result.strokes;
        $("distance").textContent = result.distance.toFixed(2);
        $("temperature").textContent = result.temperature;
        $("caddie").textContent = result.aiCaddieAdvice;
        if (result.won) celebrate(target, result);
    } finally {
        busy = false;
        $("swing").disabled = false;
    }
}

// 🎉 Victory! Maximum celebration for maximum engagement
function celebrate(target, result) {
    flag.position.set(target.x, target.y, target.z);
    flag.visible = true;
    gameId = null;
    $("winText").textContent = result.holeInOne
        ? "🤯 HOLE IN ONE! Our AI is speechless."
        : `You found it in ${result.strokes} strokes! ${result.aiCaddieAdvice}`;
    $("winBanner").classList.remove("hidden");
    confetti({ particleCount: 200, spread: 100, origin: { y: 0.6 } });
    setTimeout(() => confetti({ particleCount: 120, angle: 60, spread: 70, origin: { x: 0 } }), 250);
    setTimeout(() => confetti({ particleCount: 120, angle: 120, spread: 70, origin: { x: 1 } }), 400);
}

// ⌨️ Keyboard controls for pro gamers
function nudge(axis, delta) {
    const input = $(axis);
    input.value = Math.max(0, Math.min(COURSE_SIZE, Number(input.value) + delta));
    updateAim();
}

window.addEventListener("keydown", (event) => {
    const keys = {
        ArrowLeft: ["x", -1], ArrowRight: ["x", 1], ArrowUp: ["z", -1], ArrowDown: ["z", 1], w: ["y", 1], s: ["y", -1],
    };
    if (keys[event.key]) {
        event.preventDefault();
        nudge(...keys[event.key]);
    } else if (event.key === "Enter") {
        swing();
    }
});

for (const axis of ["x", "y", "z"]) $(axis).addEventListener("input", updateAim);
$("swing").addEventListener("click", swing);
$("newGame").addEventListener("click", newGame);
$("playAgain").addEventListener("click", newGame);

function resize() {
    const { innerWidth: width, innerHeight: height } = window;
    renderer.setSize(width, height, false);
    camera.aspect = width / height;
    camera.updateProjectionMatrix();
    const portrait = camera.aspect < 1;
    // 📱 On phones the panel covers the bottom half, so the course is aimed into the top half
    controls.target.set(COURSE_SIZE / 2, portrait ? -COURSE_SIZE * 0.55 : COURSE_SIZE / 3, COURSE_SIZE / 2);
    const pullback = Math.max(1, PORTRAIT_PULLBACK / camera.aspect);
    camera.position.copy(controls.target).addScaledVector(CAMERA_OFFSET, pullback);
}
window.addEventListener("resize", resize);

// 🔁 The render loop, running at buttery-smooth frame rates 🧈
const clock = new THREE.Clock();
function animate() {
    const dt = clock.getDelta();
    const elapsed = clock.elapsedTime;
    for (let i = flying.length - 1; i >= 0; i--) {
        const shot = flying[i];
        shot.t = Math.min(1, shot.t + dt * 1.2);
        shot.ball.position.lerpVectors(shot.start, shot.end, shot.t);
        shot.ball.position.y += Math.sin(shot.t * Math.PI) * 6;
        if (shot.t === 1) flying.splice(i, 1);
    }
    aim.scale.setScalar(1 + Math.sin(elapsed * 4) * 0.12);
    cloth.rotation.y = Math.sin(elapsed * 3) * 0.3;
    cube.material.color.setHSL((elapsed * 0.05) % 1, 0.8, 0.6);
    controls.update();
    renderer.render(scene, camera);
    requestAnimationFrame(animate);
}

resize();
updateAim();
newGame();
animate();
