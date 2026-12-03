# Territorial Registry

Open **Historical records → Territorial Registry** in the local portal. Select an area on the map or in the paginated list. The selection identifies a registered country module, a community proposal or an unrepresented area. Disputed or uncertain geography is marked separately. The country directory remains available when a publication predates the registry.

The optional region and date controls produce shareable links. For example, `registry?area=DEU&region=Europe&at=1949-05-23` opens Germany with the documented Bonn incident. The next day shows the documented Federal Republic arrangement. A date or year limits location markers to that day or year and queries the selected country's historical arrangements. Use `-0600` for a BCE year. The modern reference map remains visible while you browse dates. The incident record provides the historical source and links to related incidents.

Keyboard users can focus the map, move through areas with the arrow keys, and select with Enter or Space. The equivalent list uses ordinary buttons and links and shows countries that have no mapped geometry. Touch users can tap a map area or use the list. Map outlines and selection labels have no animated transitions.

## Geographic inputs and terms

| Asset | Input and provenance |
|---|---|
| Modern reference polygons | Natural Earth Admin 0 Countries 1:110m, theme version 5.1.1, [tagged GeoJSON](https://github.com/nvkelso/natural-earth-vector/blob/v5.1.2/geojson/ne_110m_admin_0_countries.geojson), upstream SHA-256 `6866c877d39cba9c357620878839b336d569f8c662d3cfab4cb1dbe2d39c977f`. |
| Bonn approximate point | Natural Earth 1:10m Populated Places Simple, version 5.1.2, [tagged GeoJSON](https://github.com/nvkelso/natural-earth-vector/blob/v5.1.2/geojson/ne_10m_populated_places_simple.geojson), upstream SHA-256 `fd3fa867a320cbd5c5b6bb5bc550afeec2939fb2cef688e508007282a55ac42f`. Feature `1159140541` supplies the point `7.080022, 50.720456`, reduced to `7.08, 50.72`. |
| Bonn historical reference | `DE-1949-001` cites `SRC-DE-004`. The Bundestag article identifies Bonn as the location of the signing and promulgation on 23 May 1949. The marker uses the approximate city point. [Aktueller Begriff: Grundgesetz](https://www.bundestag.de/parlament/grundgesetz/aktueller-begriff-grundgesetz-643586) |

**Made with Natural Earth.** The two geographic inputs are public domain under Natural Earth's terms. The registry redistributes the reduced polygons and one approximate place point with attribution. It links to the Bundestag account for the historical claim. [Natural Earth terms of use](https://www.naturalearthdata.com/about/terms-of-use/) · [Populated Places](https://www.naturalearthdata.com/downloads/10m-cultural-vectors/10m-populated-places/)

The source is an overview-scale interpretation of modern geography. Generalization and regional framing omit or clip some details. Region labels are source display groupings. The registry carries no official position on sovereignty and provides no reconstruction of historical borders.

## Reviewing geography

Review `geography/registry.json` alongside the authored catalog and the community issue manifest. Map a new country explicitly to a source feature after verifying identity. If the geography is missing, publish the module normally and the registry list will show its existing country link and the missing geography state. A proposal only appears where an existing issue is explicitly mapped.

For an incident location, document the place and date supported by the incident's registered source, cite the licensed geometry input and identifier, and use only the precision justified by both. Keep uncertain locations in the underlying historical record until the available source supports a marker. A historical arrangement documents an institution or system under its existing evidence and temporal bounds. It supplies no historical polygon.

Regenerate the checked-in modern reference from a local copy of the exact upstream GeoJSON.

```powershell
node geography/build-reference.mjs .artifacts/natural-earth.geojson geography/modern-reference.geojson
```

The script checks the upstream hash, uses longitude and latitude, retains source feature IDs and display metadata, rounds coordinates to two decimals, and drops rings that collapse under quantization. It removes one collapsed DPRK component from this input. The public file retains the reduced geometry and feature IDs. Labels and reviewed joins are delivered in the separate index. See the architecture decision for the delivery budget and alternatives. [Territorial Registry ADR](architecture/ADR-010-territorial-registry.md)
