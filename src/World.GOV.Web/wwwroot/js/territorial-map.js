// Coordinates are longitude and latitude from the local publication. The overview uses
// an equirectangular view with regional framing and no tiles or external requests.
const world = [-180, -90, 180, 90];
const frames = {
    Africa: [-28, -40, 60, 42],
    Antarctica: [-180, -90, 180, -55],
    Asia: [20, -14, 180, 83],
    Europe: [-27, 31, 55, 74],
    "North America": [-170, 5, -45, 85],
    "South America": [-89, -60, -29, 17],
    Oceania: [105, -55, 190, 15]
};

function projector(region, width, height, density) {
    const [west, south, east, north] = Object.hasOwn(frames, region) ? frames[region] : world;
    const padding = 12 * density;
    const scale = Math.min((width - padding * 2) / (east - west), (height - padding * 2) / (north - south));
    const left = (width - (east - west) * scale) / 2;
    const top = (height - (north - south) * scale) / 2;
    return (lon, lat, offset = 0) => [left + (lon + offset - west) * scale, top + (north - lat) * scale];
}

function shapePath(geometry, project, wrap) {
    const path = new Path2D();
    const polygons = geometry.type === "Polygon" ? [geometry.coordinates] : geometry.coordinates;
    for (const polygon of polygons) {
        const offset = wrap && polygon[0][0][0] < -120 ? 360 : 0;
        for (const ring of polygon) {
            path.moveTo(...project(...ring[0], offset));
            for (const [lon, lat] of ring.slice(1)) path.lineTo(...project(lon, lat, offset));
            path.closePath();
        }
    }
    return path;
}

export function createMap(canvas, cursor, callback, geometry) {
    const context = canvas.getContext("2d");
    if (!context) throw Error("Canvas is unavailable.");
    let areas = new Map(), places = [], paths = [], markers = [], region, selected, focused, hovered, project;
    let density = 1;

    function resize() {
        const bounds = canvas.getBoundingClientRect();
        density = Math.min(2, window.devicePixelRatio || 1);
        canvas.width = Math.max(32, Math.round(bounds.width * density));
        canvas.height = Math.max(32, Math.round(bounds.height * density));
        project = projector(region, canvas.width, canvas.height, density);
        paths = geometry.features.map(({ id, geometry: shape }) => ({
            id, path: shapePath(shape, project, region === "Oceania")
        }));
        placeMarkers();
        draw();
    }

    function placeMarkers() {
        markers = places.map(place => {
            const wrap = region === "Oceania" && place.longitude < -120 ? 360 : 0;
            const [x, y] = project(place.longitude, place.latitude, wrap);
            return { id: place.featureId, label: place.label, x, y };
        });
    }

    const styles = getComputedStyle(canvas);
    function draw() {
        const color = key => styles.getPropertyValue("--map-" + key).trim();
        const registered = color("registered"), proposed = color("proposed");
        const outside = color("outside"), unsupported = color("unsupported");
        const disputed = color("disputed"), border = color("border");
        const place = color("place"), ring = color("ring");
        context.clearRect(0, 0, canvas.width, canvas.height);
        context.lineJoin = "round";
        for (const { id, path } of paths) {
            const area = areas.get(id);
            context.fillStyle = !area ? outside : area.registered ? registered : area.proposed ? proposed : unsupported;
            context.fill(path, "evenodd");
            context.strokeStyle = area?.disputed ? disputed : border;
            context.lineWidth = (area?.disputed ? 1.6 : 0.65) * density;
            if (area?.disputed) context.setLineDash([3 * density, 2 * density]);
            context.stroke(path);
            context.setLineDash([]);
        }
        for (const id of new Set([selected, focused, hovered?.id])) {
            const path = paths.find(item => item.id === id)?.path;
            if (!path) continue;
            context.strokeStyle = id === selected ? styles.getPropertyValue("--heading").trim() : disputed;
            context.lineWidth = (id === selected ? 2.7 : 1.8) * density;
            context.stroke(path);
        }
        for (const marker of markers) {
            context.beginPath();
            context.arc(marker.x, marker.y, 4.5 * density, 0, Math.PI * 2);
            context.fillStyle = place;
            context.fill();
            context.lineWidth = 1.5 * density;
            context.strokeStyle = ring;
            context.stroke();
        }
    }

    function hit(event) {
        const bounds = canvas.getBoundingClientRect();
        const x = (event.clientX - bounds.left) * canvas.width / bounds.width;
        const y = (event.clientY - bounds.top) * canvas.height / bounds.height;
        const marker = markers.find(item => Math.hypot(x - item.x, y - item.y) <= 9 * density);
        if (marker) return marker;
        for (let i = paths.length - 1; i >= 0; --i) {
            const { id, path } = paths[i];
            const area = areas.get(id);
            if (area && context.isPointInPath(path, x, y, "evenodd")) return area;
        }
        return null;
    }

    function showCursor() {
        const label = hovered?.label ?? areas.get(focused ?? selected)?.label ?? "";
        if (cursor.textContent !== label) cursor.textContent = label;
    }

    function point(event) {
        const next = event.type === "pointerleave" || event.pointerType === "touch" ? null : hit(event);
        if (next === hovered) return;
        hovered = next;
        canvas.style.cursor = hovered ? "pointer" : "";
        showCursor();
        draw();
    }

    function select(id) {
        if (!id) return;
        focused = id;
        showCursor();
        callback.invokeMethodAsync("SelectOnMap", id);
    }

    function click(event) { select(hit(event)?.id); }

    function keyboard(event) {
        const ids = [...areas.keys()];
        if (!ids.length || event.altKey || event.ctrlKey || event.metaKey) return;
        const current = ids.indexOf(focused ?? selected);
        switch (event.key) {
            case "ArrowRight":
            case "ArrowDown": focused = ids[(current + 1) % ids.length]; break;
            case "ArrowLeft":
            case "ArrowUp": focused = ids[current <= 0 ? ids.length - 1 : current - 1]; break;
            case "Home": focused = ids[0]; break;
            case "End": focused = ids[ids.length - 1]; break;
            case " ":
            case "Enter": select(focused ?? selected ?? ids[0]); break;
            default: return;
        }
        event.preventDefault();
        hovered = null;
        showCursor();
        draw();
    }

    const observer = new ResizeObserver(resize);
    observer.observe(canvas);
    const theme = new MutationObserver(draw);
    theme.observe(document.documentElement, { attributes: true, attributeFilter: ["data-theme"] });
    canvas.addEventListener("pointermove", point);
    canvas.addEventListener("pointerleave", point);
    canvas.addEventListener("click", click);
    canvas.addEventListener("keydown", keyboard);

    return {
        update(nextAreas, nextPlaces, nextRegion, nextSelected) {
            areas = new Map(nextAreas.map(area => [area.id, area]));
            places = nextPlaces;
            const needsResize = !project || region !== nextRegion;
            region = nextRegion;
            if (selected !== nextSelected || !areas.has(focused)) focused = undefined;
            selected = nextSelected;
            if (hovered) hovered = areas.get(hovered.id);
            showCursor();
            if (needsResize) resize();
            else {
                placeMarkers();
                draw();
            }
            canvas.dataset.ready = "true";
        },
        dispose() {
            theme.disconnect();
            observer.disconnect();
            canvas.removeEventListener("pointermove", point);
            canvas.removeEventListener("pointerleave", point);
            canvas.removeEventListener("click", click);
            canvas.removeEventListener("keydown", keyboard);
        }
    };
}
