// sky.js - birds and planes that now and then fly across the town map. Only decoration.
// Sprites are in images/Sky. All sizes and positions are in map pixels (the map is 480 x 270)
// and converted to %, so everything scales with the map.
// Flights are saved in sessionStorage when the page changes, so a bird keeps flying
// when the player opens a building instead of disappearing.

// Wrapped in a function so names like 'town' do not clash with walk.js (same global scope)
(() => {
    const MAP_W = 480, MAP_H = 270;
    const SKY_IMG = "/images/Sky/";
    const STORAGE_KEY = "fastlane-sky";

    // The town is drawn at an angle (you see the front and a bit of the roof).
    // Squashing the sprites vertically makes them lie in that same tilted view.
    const TILT = 0.6;

    // w/h = size of one frame, frames = frames side by side in the image (wings up/down, propeller).
    // scale = map pixels per sprite pixel, speed = map pixels per second.
    const TYPES = {
        dark:    { img: "bird_dark.png",    w: 7,  h: 4,  frames: 2, flap: 0.28, scale: 1, spacing: 1,   speed: [25, 45], shadow: 2 },
        gull:    { img: "bird_gull.png",    w: 7,  h: 11, frames: 2, flap: 0.45, scale: 1, spacing: 1.6, speed: [25, 40], shadow: 2 },
        sparrow: { img: "bird_sparrow.png", w: 5,  h: 5,  frames: 2, flap: 0.16, scale: 1, spacing: 0.9, speed: [30, 50], shadow: 2 },
        prop:    { img: "plane_prop.png",   w: 13, h: 11, frames: 2, flap: 0.08, scale: 2, speed: [45, 60],  shadow: 8 },
        jet:     { img: "plane_jet.png",    w: 69, h: 15, frames: 1,             scale: 2, speed: [90, 120], shadow: 8 },
        // Only flies to the right, otherwise the banner text would be mirrored
        banner:  { img: "plane_banner.png", w: 71, h: 11, frames: 2, flap: 0.08, scale: 2, speed: [30, 40],  shadow: 8, rightOnly: true },
        // Rare special event: a bearded fairy in shorts with a star wand, slow and wobbly.
        // Drawn standing up, so it stays upright instead of turning and tilting like the rest.
        fairy: { img: "oddity_fairy.png", w: 34, h: 34, frames: 2, flap: 0.4, scale: 1.25, speed: [15, 22], shadow: 5, bob: 4, upright: true }
    };
    const BIRDS = ["dark", "gull", "sparrow"];
    const PLANES = ["prop", "jet", "banner"];

    // Offsets for each bird in a formation, in sprite pixels. Negative x = behind the leader.
    const FORMATIONS = {
        single: () => [[0, 0]],
        v:      () => [[0, 0], [-7, -6], [-7, 6], [-14, -12], [-14, 12]],
        line:   () => [[0, 0], [-11, 1], [-22, 2]],
        flock:  () => Array.from({ length: randInt(4, 7) }, (_, i) => i === 0 ? [0, 0] : [rand(-24, 0), rand(-14, 14)])
    };

    const random = list => list[Math.floor(Math.random() * list.length)];
    function rand(min, max) { return min + Math.random() * (max - min); }
    function randInt(min, max) { return Math.floor(rand(min, max + 1)); }

    const town = document.querySelector(".town");
    let sky = null;
    let flights = [];
    const next = { birds: 0, planes: 0, rare: 0 }; // time (ms since 1970) of the next launch

    // A random point just outside one edge of the map (0 left, 1 right, 2 top, 3 bottom)
    function edgePoint(edge, margin) {
        if (edge === 0) return [-margin, rand(0, MAP_H)];
        if (edge === 1) return [MAP_W + margin, rand(0, MAP_H)];
        if (edge === 2) return [rand(0, MAP_W), -margin];
        return [rand(0, MAP_W), MAP_H + margin];
    }

    // In over one edge, out over another: straight across, diagonal or along a corner
    function makePath(margin, rightOnly) {
        while (true) {
            const from = randInt(0, 3);
            const to = random([0, 1, 2, 3].filter(e => e !== from));
            const [x0, y0] = edgePoint(from, margin);
            const [x1, y1] = edgePoint(to, margin);
            const length = Math.hypot(x1 - x0, y1 - y0);
            // Skip tiny trips over a corner, and steep or leftward trips for the banner
            if (length < MAP_H) continue;
            if (rightOnly && (x1 - x0) < Math.abs(y1 - y0)) continue;
            return { x0, y0, x1, y1 };
        }
    }

    // One sprite on the map. The outer element casts the shadow on the ground (not rotated,
    // so the shadow always falls the same way); the inner element is the turned sprite.
    function makeSprite(type, transform) {
        const outer = document.createElement("div");
        outer.className = "sky-flyer";
        outer.style.width = (type.w * type.scale / MAP_W * 100) + "%";
        outer.style.aspectRatio = type.w + " / " + type.h;
        outer.style.filter = `drop-shadow(${type.shadow}px ${type.shadow * 1.5}px 0 rgba(26, 28, 44, 0.3))`;

        const inner = document.createElement("div");
        inner.className = "sky-sprite";
        inner.style.backgroundImage = `url('${SKY_IMG}${type.img}')`;
        inner.style.backgroundSize = (type.frames * 100) + "% 100%";
        inner.style.transform = transform;
        if (type.frames > 1) {
            // Random start so birds in a flock do not flap in sync
            inner.style.animation = `sky-frames ${type.flap * 2}s steps(2) ${-rand(0, 1)}s infinite`;
        }

        outer.appendChild(inner);
        sky.appendChild(outer);
        return outer;
    }

    // Builds the elements for a flight. Used both for new flights and for flights
    // restored from sessionStorage after a page change.
    function show(flight) {
        const type = TYPES[flight.type];
        const { x0, y0, x1, y1 } = flight.path;
        const angle = Math.atan2(y1 - y0, x1 - x0);

        // Sprites face right. Flying left they are mirrored instead of upside down.
        // Order (right to left): mirror, turn to the flight direction, then tilt into the town view.
        const left = x1 < x0;
        let deg = (left ? Math.atan2(y0 - y1, x0 - x1) : angle) * 180 / Math.PI;
        let transform = `scaleY(${TILT}) rotate(${deg}deg)` + (left ? " scaleX(-1)" : "");
        if (type.upright) {
            // Only lean a little into the flight direction, never upside down or squashed
            deg = Math.max(-15, Math.min(15, deg));
            transform = `rotate(${deg}deg)` + (left ? " scaleX(-1)" : "");
        }

        const cos = Math.cos(angle), sin = Math.sin(angle);
        flight.bob = type.bob ?? 0.6;
        flight.members = flight.offsets.map(([ox, oy], i) => ({
            el: makeSprite(type, transform),
            // Turn the formation so it follows the flight direction, tilted like the sprites
            dx: ox * cos - oy * sin,
            dy: (ox * sin + oy * cos) * TILT,
            phase: flight.phases[i]
        }));
        flights.push(flight);
    }

    function launch(typeKey, offsets) {
        const type = TYPES[typeKey];
        const reach = Math.max(...offsets.map(o => Math.hypot(o[0], o[1])));
        const path = makePath(Math.max(type.w, type.h) * type.scale + reach + 10, type.rightOnly);
        const length = Math.hypot(path.x1 - path.x0, path.y1 - path.y0);
        show({
            type: typeKey,
            path,
            offsets,
            phases: offsets.map(() => rand(0, 6)),
            start: Date.now(),
            duration: length / rand(...type.speed) * 1000
        });
    }

    function launchBirds() {
        const typeKey = random(BIRDS);
        const type = TYPES[typeKey];
        const formation = FORMATIONS[random(["single", "v", "v", "line", "flock", "flock"])]();
        launch(typeKey, formation.map(([x, y]) => [x * type.spacing * type.scale, y * type.spacing * type.scale]));
    }

    function launchPlane() {
        launch(random(PLANES), [[0, 0]]);
    }

    // Moves every flight to where it should be now and removes the ones that have left the map.
    // Uses the clock (Date.now), so a restored flight continues exactly where it was.
    function frame() {
        const now = Date.now();
        flights = flights.filter(f => {
            const t = (now - f.start) / f.duration;
            if (t >= 1) {
                f.members.forEach(m => m.el.remove());
                return false;
            }
            const x = f.path.x0 + (f.path.x1 - f.path.x0) * t;
            const y = f.path.y0 + (f.path.y1 - f.path.y0) * t;
            f.members.forEach(m => {
                const bob = Math.sin(now / 400 + m.phase) * f.bob; // bobbing up and down, so it looks alive
                m.el.style.left = ((x + m.dx) / MAP_W * 100) + "%";
                m.el.style.top = ((y + m.dy + bob) / MAP_H * 100) + "%";
            });
            return true;
        });

        // Launch when it is time. Skipped while the tab is hidden, so flights do not pile up.
        if (!document.hidden) {
            if (now >= next.birds) { launchBirds(); next.birds = now + rand(6, 16) * 1000; }
            if (now >= next.planes) { launchPlane(); next.planes = now + rand(25, 60) * 1000; }
            if (now >= next.rare) { launch("fairy", [[0, 0]]); next.rare = now + rand(120, 300) * 1000; }
        }
        requestAnimationFrame(frame);
    }

    // Saves flights and launch times when the player leaves the page (opens a building etc.)
    function save() {
        const data = {
            next,
            flights: flights.map(({ type, path, offsets, phases, start, duration }) => ({ type, path, offsets, phases, start, duration }))
        };
        try { sessionStorage.setItem(STORAGE_KEY, JSON.stringify(data)); } catch { /* storage full or blocked: skip */ }
    }

    function restore() {
        try {
            const data = JSON.parse(sessionStorage.getItem(STORAGE_KEY));
            if (!data) return false;
            Object.assign(next, data.next);
            data.flights.filter(f => TYPES[f.type] && Date.now() < f.start + f.duration).forEach(show);
            return true;
        } catch {
            return false;
        }
    }

    // Start, unless the player has asked the system for reduced motion
    if (town && !window.matchMedia("(prefers-reduced-motion: reduce)").matches) {
        sky = document.createElement("div");
        sky.className = "sky";
        town.appendChild(sky);

        // First visit in this tab: first birds soon, first plane a bit later
        if (!restore()) {
            next.birds = Date.now() + rand(1.5, 4) * 1000;
            next.planes = Date.now() + rand(8, 20) * 1000;
        }
        // The rare event comes after a while, and only every 2-5 minutes after that
        if (!next.rare) next.rare = Date.now() + rand(45, 120) * 1000;
        window.addEventListener("pagehide", save);
        requestAnimationFrame(frame);
    }
})();
