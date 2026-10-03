// walk.js - moves the player marker along the road to the building you click.
// Needs road.js (the ROAD object) to be loaded first.

const SPEED = 300;                     // walking speed in map pixels per second (the map is 480 wide)
const START_BUILDING = "housing_tent"; // where a new player starts

const town = document.querySelector(".town");
const marker = document.querySelector(".map-marker");
let walking = false;

// ------------------------------------------------------------ where is the player?
// Inside a building, _Town tells us with data-current. On the front page we use
// the last building we visited (saved in the browser while the tab is open).
function currentLocation() {
    return town.dataset.current || sessionStorage.getItem("fastlane-location") || START_BUILDING;
}

// ------------------------------------------------------------ helpers
// Map positions are in %, but % of width and % of height are not the same length.
// Convert to map pixels (480 x 270) when we need real distances or angles.
function toPx(p) { return [p[0] * 4.8, p[1] * 2.7]; }

function distance(a, b) {
    const [ax, ay] = toPx(a), [bx, by] = toPx(b);
    return Math.hypot(bx - ax, by - ay);
}

function pathLength(points) {
    let total = 0;
    for (let i = 1; i < points.length; i++) total += distance(points[i - 1], points[i]);
    return total;
}

// Place the marker at a point and turn it to face an angle (0 = up)
function placeMarker(point, angle) {
    marker.style.left = point[0] + "%";
    marker.style.top = point[1] + "%";
}

// The angle (in degrees) to walk from a to b. The sprite faces up, so up = 0.
function angleBetween(a, b) {
    const [ax, ay] = toPx(a), [bx, by] = toPx(b);
    return Math.atan2(by - ay, bx - ax) * 180 / Math.PI + 90;
}

// ------------------------------------------------------------ build the route
// Ring points from index i to index j, walking in direction step (+1 or -1)
function ringPart(i, j, step) {
    const n = ROAD.ring.length;
    const points = [];
    for (let k = i; ; k = (k + step + n) % n) {
        points.push(ROAD.ring[k]);
        if (k === j) break;
    }
    return points;
}

// How many buildings are on the ring between index i and j (walking in direction step)
function buildingsBetween(i, j, step) {
    const n = ROAD.ring.length;
    let count = 0;
    for (const stop of Object.values(ROAD.stops)) {
        // distance along the ring from i to this stop, and from i to j
        const toStop = ((stop.ring - i) * step + n) % n;
        const toEnd = ((j - i) * step + n) % n;
        if (toStop > 0 && toStop < toEnd) count++;
    }
    return count;
}

// Full route: out of the start door, around the ring the short way, in to the target door
function makeRoute(from, to) {
    const a = ROAD.stops[from], b = ROAD.stops[to];
    const forward = ringPart(a.ring, b.ring, +1);
    const backward = ringPart(a.ring, b.ring, -1);
    const useForward = pathLength(forward) <= pathLength(backward);
    const ring = useForward ? forward : backward;
    const passed = buildingsBetween(a.ring, b.ring, useForward ? +1 : -1);

    const points = [...a.spur, ...ring.slice(1), ...[...b.spur].reverse().slice(1)];
    return { points, passed };
}

// ------------------------------------------------------------ walk
function walk(points, durationMs, onArrive) {
    const total = pathLength(points);
    const start = performance.now();
    marker.classList.add("walking");

    function frame(now) {
        const t = Math.min((now - start) / durationMs, 1);  // 0 -> 1 over the whole walk
        let left = t * total;                                 // how far along we should be

        // find the segment we are on
        for (let i = 1; i < points.length; i++) {
            const seg = distance(points[i - 1], points[i]);
            if (left <= seg || i === points.length - 1) {
                const f = seg === 0 ? 1 : Math.min(left / seg, 1);
                const a = points[i - 1], b = points[i];
                const here = [a[0] + (b[0] - a[0]) * f, a[1] + (b[1] - a[1]) * f];
                placeMarker(here, angleBetween(a, b));
                break;
            }
            left -= seg;
        }

        if (t < 1) requestAnimationFrame(frame);
        else { marker.classList.remove("walking"); onArrive(); }
    }
    requestAnimationFrame(frame);
}

// ------------------------------------------------------------ start
// Put the marker at the door of where we are now, facing down the side road
const here = currentLocation();
sessionStorage.setItem("fastlane-location", here);
const door = ROAD.stops[here].spur;
placeMarker(door[0], angleBetween(door[1], door[0]));

// Clicking a building: walk there first, then open it
document.querySelectorAll(".building").forEach(link => {
    link.addEventListener("click", event => {
        event.preventDefault();                    // don't open the page yet
        if (walking) return;

        const target = link.getAttribute("href").split("/").pop();   // "/Game/Building/school_frontend" -> "school_frontend"
        const from = currentLocation();
        if (!ROAD.stops[target] || target === from) { window.location.href = link.href; return; }

        const route = makeRoute(from, target);
        const seconds = pathLength(route.points) / SPEED;   // same speed everywhere: time = distance / speed
            walking = true;
            walk(route.points, seconds * 1000, () => {
            sessionStorage.setItem("fastlane-location", target);
            window.location.href = link.href;
        });
    });
});
