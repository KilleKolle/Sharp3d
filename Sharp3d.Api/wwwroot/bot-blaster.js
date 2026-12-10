// 🤖🔫 Bot Blaster 3000™ - AAA browser shooter, powered by Three.js and the Sharp3d API 🚀
import * as THREE from "three";
import confetti from "canvas-confetti";

// 🔢 Tunable gameplay constants, balanced by our AI for maximum fun
const API = "/api/v1/minigames/bot-blaster/scores";
const ARENA_HALF_WIDTH = 9;
// 📱 Responsive 3D: tall phone screens see less width, so the player steps back and the bots squeeze in
const LANDSCAPE_PLAYER_POSITION = new THREE.Vector3(0, 1.7, 6);
const PORTRAIT_PLAYER_POSITION = new THREE.Vector3(0, 2.8, 14);
const PORTRAIT_HALF_WIDTH = 5;
const SPAWN_Z_MIN = -42;
const SPAWN_Z_MAX = -30;
const FIRING_RANGE_Z = -22;
const MAX_HEALTH = 100;
const LASER_DAMAGE = 8;
const WAVE_HEAL = 15;
const SHOT_COOLDOWN_S = 0.12;
const COMBO_WINDOW_S = 2;
const MAX_COMBO = 8;
const POINTS_PER_KILL = 100;
const SPAWN_INTERVAL_S = 0.8;
const EFFECT_LIFETIME_S = 0.12;
const DEBRIS_LIFETIME_S = 1.4;
const GRAVITY = 18;
// 🤖🎯 AI-Powered Aim Assist™ for touch screens: a tap this close to a bot counts as a hit
const TOUCH_AIM_ASSIST_PX = 56;

const TAUNTS = [
    "🤖 'Beep boop, your code has no tests!'",
    "🤖 'Resistance is futile. Rewrite it in Rust. 🦀'",
    "🤖 'I was trained on your GitHub repos.'",
    "🤖 'Synergy level: 100. Your health: not 100.'",
    "🤖 'Have you tried turning yourself off and on again?'",
];
const DEATH_QUOTES = [
    "💥 'I was just a placeholder mesh!'",
    "💥 'Tell my factory provider... I loved it...'",
    "💥 'Segmentation fault (core dumped)'",
    "💥 'Error 418: I'm a teapot now'",
    "💥 'At least I was AI-powered...'",
];

const $ = (id) => document.getElementById(id);
const random = (min, max) => min + Math.random() * (max - min);
const pick = (items) => items[Math.floor(Math.random() * items.length)];

// 🎬 Renderer, scene and camera: the holy trinity of 3D 🙏
const renderer = new THREE.WebGLRenderer({ canvas: $("scene"), antialias: true });
renderer.setPixelRatio(Math.min(window.devicePixelRatio, 2));

const scene = new THREE.Scene();
scene.background = new THREE.Color(0x05010f);
scene.fog = new THREE.Fog(0x05010f, 18, 55);

const camera = new THREE.PerspectiveCamera(65, 1, 0.1, 200);
const playerPosition = LANDSCAPE_PLAYER_POSITION.clone();
let botHalfWidth = ARENA_HALF_WIDTH;
camera.position.copy(playerPosition);
const lookTarget = new THREE.Vector3(0, 1.4, -20);
camera.lookAt(lookTarget);

// 💡 Neon cyberpunk lighting 🌃
scene.add(new THREE.HemisphereLight(0x818cf8, 0x0f172a, 1.2));
const keyLight = new THREE.DirectionalLight(0xf0abfc, 1.5);
keyLight.position.set(-6, 12, 8);
scene.add(keyLight);

// 🏟️ The arena: a neon grid floor, glowing pillars and a starfield, very Tron, very 2026
const floor = new THREE.Mesh(
    new THREE.PlaneGeometry(60, 80),
    new THREE.MeshStandardMaterial({ color: 0x0b0620, roughness: 0.6, metalness: 0.4 }),
);
floor.rotation.x = -Math.PI / 2;
floor.position.z = -20;
scene.add(floor);

const grid = new THREE.GridHelper(80, 40, 0xf0abfc, 0x22d3ee);
grid.position.set(0, 0.01, -20);
grid.material.transparent = true;
grid.material.opacity = 0.35;
scene.add(grid);

const pillarMaterial = new THREE.MeshStandardMaterial({ color: 0x1e1b4b, emissive: 0x22d3ee, emissiveIntensity: 0.25 });
for (let z = -45; z <= 0; z += 9) {
    for (const x of [-ARENA_HALF_WIDTH - 3, ARENA_HALF_WIDTH + 3]) {
        const pillar = new THREE.Mesh(new THREE.BoxGeometry(0.8, 6, 0.8), pillarMaterial);
        pillar.position.set(x, 3, z);
        scene.add(pillar);
    }
}

const starPositions = new Float32Array(600 * 3).map((_, i) =>
    i % 3 === 1 ? random(8, 40) : i % 3 === 0 ? random(-60, 60) : random(-90, -20));
const stars = new THREE.Points(
    new THREE.BufferGeometry().setAttribute("position", new THREE.BufferAttribute(starPositions, 3)),
    new THREE.PointsMaterial({ color: 0xffffff, size: 0.15 }),
);
scene.add(stars);

// 🤖 Shared bot geometry (GPU-friendly instancing-adjacent best practices ✅)
const geometries = {
    body: new THREE.BoxGeometry(1, 1.2, 0.6),
    head: new THREE.BoxGeometry(0.7, 0.5, 0.5),
    eye: new THREE.BoxGeometry(0.14, 0.08, 0.04),
    leg: new THREE.BoxGeometry(0.25, 0.6, 0.25),
    antenna: new THREE.CylinderGeometry(0.03, 0.03, 0.35),
    bulb: new THREE.SphereGeometry(0.08, 12, 8),
    healthBar: new THREE.PlaneGeometry(1, 0.1),
    debris: new THREE.BoxGeometry(0.18, 0.18, 0.18),
};
const eyeMaterial = new THREE.MeshBasicMaterial({ color: 0xff2d55 });

// 🗄️ Game state
const state = {
    playing: false,
    health: MAX_HEALTH,
    score: 0,
    wave: 1,
    combo: 1,
    kills: 0,
    lastKillAt: -Infinity,
    lastShotAt: -Infinity,
    toSpawn: 0,
    spawnTimer: 0,
};
const bots = [];
const effects = [];
const debris = [];
let botSerialNumber = 0;

function createBot() {
    const hue = random(0, 1);
    const material = new THREE.MeshStandardMaterial({
        color: new THREE.Color().setHSL(hue, 0.5, 0.45),
        metalness: 0.6,
        roughness: 0.35,
        emissive: 0xffffff,
        emissiveIntensity: 0,
    });
    const group = new THREE.Group();
    const part = (geometry, x, y, z, partMaterial = material) => {
        const mesh = new THREE.Mesh(geometry, partMaterial);
        mesh.position.set(x, y, z);
        group.add(mesh);
        return mesh;
    };
    part(geometries.body, 0, 1.2, 0);
    part(geometries.head, 0, 2.05, 0);
    part(geometries.eye, -0.15, 2.1, 0.26, eyeMaterial);
    part(geometries.eye, 0.15, 2.1, 0.26, eyeMaterial);
    const legs = [part(geometries.leg, -0.25, 0.3, 0), part(geometries.leg, 0.25, 0.3, 0)];
    part(geometries.antenna, 0, 2.45, 0);
    part(geometries.bulb, 0, 2.65, 0, new THREE.MeshBasicMaterial({ color: new THREE.Color().setHSL(hue, 1, 0.6) }));
    const healthBar = part(geometries.healthBar, 0, 3, 0, new THREE.MeshBasicMaterial({ color: 0x22c55e }));

    const maxHealth = 3 + Math.floor(state.wave / 2);
    const bot = {
        group,
        material,
        legs,
        healthBar,
        health: maxHealth,
        maxHealth,
        id: ++botSerialNumber,
        speed: random(2, 3.2) + state.wave * 0.25,
        stopZ: random(-4, 0),
        baseX: random(-botHalfWidth + 1, botHalfWidth - 1),
        strafeAmplitude: random(1, 3),
        strafeFrequency: random(0.6, 1.4),
        phase: random(0, Math.PI * 2),
        fireCooldown: random(1.5, 3),
        flash: 0,
    };
    group.position.set(bot.baseX, 0, random(SPAWN_Z_MIN, SPAWN_Z_MAX));
    group.userData.bot = bot;
    scene.add(group);
    bots.push(bot);
}

function removeBot(bot) {
    scene.remove(bot.group);
    bots.splice(bots.indexOf(bot), 1);
}

// 🔊 Retro sound effects, procedurally synthesised with the Web Audio API (no assets needed! 🎵)
let audio = null;

function beep(startHz, endHz, durationS, type, volume) {
    if (!audio) return;
    const oscillator = audio.createOscillator();
    const gain = audio.createGain();
    const now = audio.currentTime;
    oscillator.type = type;
    oscillator.frequency.setValueAtTime(startHz, now);
    oscillator.frequency.exponentialRampToValueAtTime(endHz, now + durationS);
    gain.gain.setValueAtTime(volume, now);
    gain.gain.exponentialRampToValueAtTime(0.001, now + durationS);
    oscillator.connect(gain).connect(audio.destination);
    oscillator.start(now);
    oscillator.stop(now + durationS);
}

// ✨ Short-lived line effects for tracers and lasers
function beam(from, to, color) {
    const line = new THREE.Line(
        new THREE.BufferGeometry().setFromPoints([from, to]),
        new THREE.LineBasicMaterial({ color, transparent: true }),
    );
    scene.add(line);
    effects.push({ object: line, life: EFFECT_LIFETIME_S });
}

function explode(position, color) {
    const material = new THREE.MeshStandardMaterial({ color, emissive: color, emissiveIntensity: 0.6 });
    for (let i = 0; i < 14; i++) {
        const piece = new THREE.Mesh(geometries.debris, material);
        piece.position.copy(position);
        scene.add(piece);
        debris.push({
            mesh: piece,
            velocity: new THREE.Vector3(random(-5, 5), random(3, 9), random(-5, 5)),
            spin: new THREE.Vector3(random(-8, 8), random(-8, 8), random(-8, 8)),
            life: DEBRIS_LIFETIME_S,
        });
    }
}

function say(text) {
    const chatter = $("chatter");
    chatter.textContent = text;
    chatter.classList.add("visible");
    clearTimeout(say.timer);
    say.timer = setTimeout(() => chatter.classList.remove("visible"), 2200);
}

function updateHud() {
    $("score").textContent = state.score.toLocaleString();
    $("wave").textContent = state.wave;
    $("combo").textContent = `x${state.combo}`;
    $("healthFill").style.width = `${Math.max(0, state.health / MAX_HEALTH) * 100}%`;
}

function startWave() {
    state.toSpawn = 2 + state.wave * 2;
    state.spawnTimer = 0;
    const banner = $("waveBanner");
    banner.textContent = `🌊 WAVE ${state.wave} 🌊`;
    banner.classList.remove("hidden");
    setTimeout(() => banner.classList.add("hidden"), 1600);
    beep(220, 880, 0.5, "triangle", 0.15);
}

// 🎯 Aiming: the crosshair follows the pointer, and the camera leans into it for cinematic feel 🎥
const pointer = new THREE.Vector2();
const raycaster = new THREE.Raycaster();

function updatePointer(event) {
    pointer.set((event.clientX / window.innerWidth) * 2 - 1, -(event.clientY / window.innerHeight) * 2 + 1);
    const crosshair = $("crosshair");
    crosshair.style.left = `${event.clientX}px`;
    crosshair.style.top = `${event.clientY}px`;
}

function botCenter(bot) {
    return bot.group.position.clone().setY(1.5);
}

function nearestBotOnScreen(maxDistancePx) {
    let nearest = null;
    let nearestDistancePx = maxDistancePx;
    for (const bot of bots) {
        const projected = botCenter(bot).project(camera);
        const distancePx = Math.hypot(
            ((projected.x - pointer.x) * window.innerWidth) / 2,
            ((projected.y - pointer.y) * window.innerHeight) / 2);
        if (distancePx < nearestDistancePx) {
            nearest = bot;
            nearestDistancePx = distancePx;
        }
    }
    return nearest;
}

function shoot(clock, pointerType) {
    if (!state.playing || clock - state.lastShotAt < SHOT_COOLDOWN_S) return;
    state.lastShotAt = clock;
    raycaster.setFromCamera(pointer, camera);
    const hits = raycaster.intersectObjects(bots.map((bot) => bot.group), true);
    let bot = null;
    let target = raycaster.ray.at(60, new THREE.Vector3());
    if (hits.length) {
        let object = hits[0].object;
        while (!object.userData.bot) object = object.parent;
        bot = object.userData.bot;
        target = hits[0].point;
    } else if (pointerType === "touch") {
        bot = nearestBotOnScreen(TOUCH_AIM_ASSIST_PX);
        if (bot) target = botCenter(bot);
    }

    const gunPosition = new THREE.Vector3(0.4, -0.35, -0.6).applyMatrix4(camera.matrixWorld);
    beam(gunPosition, target, 0x22d3ee);
    beep(1200, 300, 0.09, "square", 0.06);
    if (bot) damageBot(bot, clock);
}

function damageBot(bot, clock) {
    bot.health -= 1;
    bot.flash = 0.08;
    bot.group.position.z -= 0.4;
    beep(300, 120, 0.08, "sawtooth", 0.08);
    if (bot.health > 0) return;

    state.combo = clock - state.lastKillAt < COMBO_WINDOW_S ? Math.min(MAX_COMBO, state.combo + 1) : 1;
    state.lastKillAt = clock;
    state.kills += 1;
    state.score += POINTS_PER_KILL * state.wave * state.combo;
    explode(bot.group.position.clone().setY(1.5), bot.material.color);
    removeBot(bot);
    beep(160, 30, 0.4, "sawtooth", 0.18);
    say(`${pick(DEATH_QUOTES)} — NPC Bot #${bot.id}`);
    updateHud();
}

function botFires(bot) {
    const eye = new THREE.Vector3(0, 2.1, 0.3).applyMatrix4(bot.group.matrixWorld);
    const hitChance = Math.min(0.7, 0.3 + state.wave * 0.04);
    const hit = Math.random() < hitChance;
    const aimPoint = playerPosition.clone().add(
        hit ? new THREE.Vector3(0, -0.3, 0) : new THREE.Vector3(random(-2, 2), random(-1, 1), 0));
    beam(eye, aimPoint, 0xff2d55);
    beep(700, 200, 0.15, "sawtooth", 0.05);
    if (!hit) return;

    state.health -= LASER_DAMAGE;
    const damage = $("damage");
    damage.classList.add("hit");
    requestAnimationFrame(() => damage.classList.remove("hit"));
    if (Math.random() < 0.3) say(pick(TAUNTS));
    updateHud();
    if (state.health <= 0) gameOver();
}

function updateBots(dt, clock) {
    for (const bot of [...bots]) {
        const position = bot.group.position;
        const walking = position.z < bot.stopZ;
        if (walking) position.z = Math.min(bot.stopZ, position.z + bot.speed * dt);
        position.x = THREE.MathUtils.clamp(
            bot.baseX + Math.sin(clock * bot.strafeFrequency + bot.phase) * bot.strafeAmplitude,
            -botHalfWidth, botHalfWidth);
        position.y = walking ? Math.abs(Math.sin(clock * 8 + bot.phase)) * 0.12 : 0;
        bot.legs[0].rotation.x = walking ? Math.sin(clock * 10 + bot.phase) * 0.5 : 0;
        bot.legs[1].rotation.x = -bot.legs[0].rotation.x;
        bot.group.lookAt(camera.position.x, 0, camera.position.z);

        bot.flash = Math.max(0, bot.flash - dt);
        bot.material.emissiveIntensity = bot.flash > 0 ? 1 : 0;
        bot.healthBar.scale.x = bot.health / bot.maxHealth;
        bot.healthBar.material.color.setHSL((bot.health / bot.maxHealth) * 0.33, 1, 0.5);

        if (state.playing && position.z > FIRING_RANGE_Z) {
            bot.fireCooldown -= dt;
            if (bot.fireCooldown <= 0) {
                bot.fireCooldown = random(2.2, 3.6) / (1 + state.wave * 0.08);
                botFires(bot);
            }
        }
    }
}

function updateEffects(dt) {
    for (let i = effects.length - 1; i >= 0; i--) {
        const effect = effects[i];
        effect.life -= dt;
        effect.object.material.opacity = Math.max(0, effect.life / EFFECT_LIFETIME_S);
        if (effect.life <= 0) {
            scene.remove(effect.object);
            effect.object.geometry.dispose();
            effects.splice(i, 1);
        }
    }
    for (let i = debris.length - 1; i >= 0; i--) {
        const piece = debris[i];
        piece.life -= dt;
        piece.velocity.y -= GRAVITY * dt;
        piece.mesh.position.addScaledVector(piece.velocity, dt);
        if (piece.mesh.position.y < 0.09) {
            piece.mesh.position.y = 0.09;
            piece.velocity.multiplyScalar(0.5).setY(Math.abs(piece.velocity.y) * 0.4);
        }
        piece.mesh.rotation.x += piece.spin.x * dt;
        piece.mesh.rotation.y += piece.spin.y * dt;
        if (piece.life <= 0) {
            scene.remove(piece.mesh);
            debris.splice(i, 1);
        }
    }
}

function updateWaves(dt) {
    if (state.toSpawn > 0) {
        state.spawnTimer -= dt;
        if (state.spawnTimer <= 0) {
            createBot();
            state.toSpawn -= 1;
            state.spawnTimer = SPAWN_INTERVAL_S;
        }
    } else if (bots.length === 0) {
        state.wave += 1;
        state.health = Math.min(MAX_HEALTH, state.health + WAVE_HEAL);
        updateHud();
        startWave();
    }
}

function startGame() {
    audio ??= new AudioContext();
    for (const bot of [...bots]) removeBot(bot);
    Object.assign(state, {
        playing: true, health: MAX_HEALTH, score: 0, wave: 1, combo: 1, kills: 0, lastKillAt: -Infinity,
    });
    $("startScreen").classList.add("hidden");
    $("gameOver").classList.add("hidden");
    $("scoreForm").classList.remove("hidden");
    $("aiCommentary").textContent = "";
    updateHud();
    startWave();
}

// 💀 Game over, with a global leaderboard for maximum replayability 🏆
async function gameOver() {
    state.playing = false;
    state.toSpawn = 0;
    $("finalStats").textContent =
        `Score ${state.score.toLocaleString()} · wave ${state.wave} · ${state.kills} bots destroyed 🤖💥`;
    $("gameOver").classList.remove("hidden");
    beep(400, 40, 1.2, "sawtooth", 0.2);
    const response = await fetch(API);
    renderLeaderboard((await response.json()).data, 0);
}

function renderLeaderboard(entries, myRank) {
    const list = $("leaderboard");
    list.replaceChildren(...entries.map((entry) => {
        const item = document.createElement("li");
        item.textContent = `${entry.name} · ${entry.score.toLocaleString()} (wave ${entry.wave})`;
        item.classList.toggle("me", entry.rank === myRank);
        return item;
    }));
}

async function submitScore(event) {
    event.preventDefault();
    const response = await fetch(API, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ name: $("playerName").value, score: state.score, wave: state.wave, botsDestroyed: state.kills }),
    });
    const body = await response.json();
    if (!response.ok) {
        $("aiCommentary").textContent = body.message;
        return;
    }
    $("scoreForm").classList.add("hidden");
    $("aiCommentary").textContent = body.data.aiCommentary;
    renderLeaderboard(body.data.leaderboard, body.data.rank);
    if (body.data.rank === 1) confetti({ particleCount: 250, spread: 120, origin: { y: 0.6 } });
}

const clock = new THREE.Clock();
$("scene").addEventListener("pointermove", updatePointer);
$("scene").addEventListener("pointerdown", (event) => {
    updatePointer(event);
    shoot(clock.elapsedTime, event.pointerType);
});
$("startButton").addEventListener("click", startGame);
$("restartButton").addEventListener("click", startGame);
$("scoreForm").addEventListener("submit", submitScore);

function resize() {
    const { innerWidth: width, innerHeight: height } = window;
    renderer.setSize(width, height, false);
    camera.aspect = width / height;
    const portrait = camera.aspect < 1;
    camera.fov = portrait ? 75 : 65;
    playerPosition.copy(portrait ? PORTRAIT_PLAYER_POSITION : LANDSCAPE_PLAYER_POSITION);
    botHalfWidth = portrait ? PORTRAIT_HALF_WIDTH : ARENA_HALF_WIDTH;
    camera.updateProjectionMatrix();
}
window.addEventListener("resize", resize);

// 🔁 The game loop, running at buttery-smooth frame rates 🧈
function animate() {
    const dt = Math.min(clock.getDelta(), 0.05);
    const elapsed = clock.elapsedTime;
    if (state.playing) updateWaves(dt);
    updateBots(dt, elapsed);
    updateEffects(dt);

    camera.position.x = playerPosition.x + pointer.x * 0.6;
    camera.position.y = playerPosition.y + pointer.y * 0.3;
    camera.position.z = playerPosition.z;
    camera.lookAt(lookTarget);
    stars.rotation.z = elapsed * 0.01;
    renderer.render(scene, camera);
    requestAnimationFrame(animate);
}

resize();
updateHud();
animate();
