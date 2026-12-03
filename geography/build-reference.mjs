import { createHash } from "node:crypto";
import { readFileSync, writeFileSync } from "node:fs";

const [source, destination] = process.argv.slice(2);
if (!source || !destination) throw Error("Usage: node geography/build-reference.mjs <upstream-geojson> <output>");
const bytes = readFileSync(source);
const expected = "6866c877d39cba9c357620878839b336d569f8c662d3cfab4cb1dbe2d39c977f";
if (createHash("sha256").update(bytes).digest("hex") !== expected) throw Error("Unexpected Natural Earth input.");

const disputed = new Set(["CYN", "FLK", "ISR", "KOS", "PSX", "SAH", "SOL", "TWN"]);
const features = JSON.parse(bytes).features.map(({ properties, geometry }) => ({
    type: "Feature",
    id: properties.ADM0_A3,
    properties: {
        name: properties.NAME_EN || properties.NAME,
        region: properties.CONTINENT,
        disputed: disputed.has(properties.ADM0_A3)
    },
    geometry: {
        type: geometry.type,
        coordinates: geometry.type === "Polygon" ? roundPolygon(geometry.coordinates)
            : geometry.coordinates.map(roundPolygon).filter(polygon => polygon.length)
    }
})).sort((left, right) => left.id.localeCompare(right.id, "en"));

function roundPolygon(polygon) {
    const rings = polygon.map(ring => ring.map(point => point.map(value => Math.round(value * 100) / 100)));
    const survives = ring => new Set(ring.map(point => point.join(","))).size >= 3;
    return survives(rings[0]) ? rings.filter(survives) : [];
}

writeFileSync(destination, '{"type":"FeatureCollection","features":[\n' +
    features.map(feature => JSON.stringify(feature)).join(",\n") + "\n]}\n");
