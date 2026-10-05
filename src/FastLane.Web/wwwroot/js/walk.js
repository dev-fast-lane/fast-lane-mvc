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
// Convert to map pixels (480 x 270) when we need real distances.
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

// Place the marker at a point on the map
function placeMarker(point) {
    marker.style.left = point[0] + "%";
    marker.style.top = point[1] + "%";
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

// Full route: out of the start door, around the ring the short way, in to the target door
function makeRoute(from, to) {
    const a = ROAD.stops[from], b = ROAD.stops[to];
    const forward = ringPart(a.ring, b.ring, +1);
    const backward = ringPart(a.ring, b.ring, -1);
    const ring = pathLength(forward) <= pathLength(backward) ? forward : backward;

    return [...a.spur, ...ring.slice(1), ...[...b.spur].reverse().slice(1)];
}

// ------------------------------------------------------------ walk
function walk(points, durationMs, onArrive) {
    const total = pathLength(points);
    const start = performance.now();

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
                placeMarker(here);
                break;
            }
            left -= seg;
        }

        if (t < 1) requestAnimationFrame(frame);
        else onArrive();
    }
    requestAnimationFrame(frame);
}

// ------------------------------------------------------------ start
// Put the marker at the door of where we are now
const here = currentLocation();
sessionStorage.setItem("fastlane-location", here);
placeMarker(ROAD.stops[here].spur[0]);

// Clicking a building: walk there first, then open it
document.querySelectorAll(".building").forEach(link => {
    link.addEventListener("click", event => {
        event.preventDefault();                    // don't open the page yet
        if (walking) return;

        const target = link.getAttribute("href").split("/").pop();   // "/Game/Building/school_frontend" -> "school_frontend"
        const from = currentLocation();
        if (!ROAD.stops[target] || target === from) { window.location.href = link.href; return; }

        const route = makeRoute(from, target);
        const seconds = pathLength(route) / SPEED;   // same speed everywhere: time = distance / speed
        walking = true;
        walk(route, seconds * 1000, () => {
            sessionStorage.setItem("fastlane-location", target);
            window.location.href = link.href;
        });
    });
});
