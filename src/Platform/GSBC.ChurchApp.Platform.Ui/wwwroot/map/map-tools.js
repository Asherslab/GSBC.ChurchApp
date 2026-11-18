const empty = { type: "FeatureCollection", features: [] };
const fullLabelsFrom = 15;
const figuresFromZoom = 14;
const token = (name) => getComputedStyle(document.documentElement).getPropertyValue(name).trim();
const colourOf = (value) => (value?.startsWith("--") ? token(value) : value);
const closeEnoughPixels = 12;
const snapPixels = 12;
const savedLinePixels = 8;
const samePointPixels = 10;
const nameRoomPixels = 120;
const lineRoomPixels = 70;
const litReachPixels = 60;
const snapLayers = /^(minor|major|service|paths|waterways|water)(-\d+)?$/;
const spacingPixels = 4;
const drawingEveryMs = 80;
const hoverEveryMs = 60;
const labelHeight = 24;
const labelSides = 18;
const labelGap = 8;
const discRadius = 12;
const placeRoom = 12;
const figuresFrom = 1.6;
const plateFor = (text) => ["case", ["==", ["get", text], ""], "", ["get", "image"]];
const figuresPlate = ["step", ["zoom"], plateFor("short"), figuresFromZoom, plateFor("text")];
const figuresText = ["step", ["zoom"], ["get", "short"], figuresFromZoom, ["get", "text"]];
const labelShifts = [[0, 0], ...[16, 30, 46, 64, 84].flatMap((r) =>
  Array.from({ length: 8 }, (_, a) => [Math.round(Math.cos((a * Math.PI) / 4) * r), Math.round(Math.sin((a * Math.PI) / 4) * r * 0.7)]))];
let measurer;

function labelWidth(text) {
  measurer ??= document.createElement("canvas").getContext("2d");
  measurer.font = "600 12px Montserrat, sans-serif";
  return measurer.measureText(text).width + labelSides + labelGap;
}

function labelBox(label, full) {
  const text = full ? label.text : label.short ?? label.text;
  if (label.badge == null) {
    const w = labelWidth(text);
    return { w, lead: w / 2 };
  }
  return { w: 2 * discRadius + labelGap + (text ? labelWidth(text) : 0), lead: discRadius };
}

const overlap = (a, b) =>
  Math.max(0, Math.min(a.x + a.w, b.x + b.w) - Math.max(a.x, b.x)) * Math.max(0, Math.min(a.y + a.h, b.y + b.h) - Math.max(a.y, b.y));

function placeLabels(map, labels) {
  const zoom = map.getZoom();
  const canvas = map.getCanvas();
  const shown = { x: 0, y: 0, w: canvas.clientWidth, h: canvas.clientHeight };
  const outside = (box) => box.w * box.h - overlap(box, shown);
  const from = canvas.getBoundingClientRect();
  const taken = [...document.querySelectorAll("[data-map-cover]")].map((cover) => {
    const at = cover.getBoundingClientRect();
    return { x: at.left - from.left, y: at.top - from.top, w: at.width, h: at.height };
  });
  const places = map.getLayer("place-labels") ? map.queryRenderedFeatures({ layers: ["place-labels"] }) : [];
  for (const place of places) {
    const at = map.project(place.geometry.coordinates), w = labelWidth(place.properties.label ?? "");
    taken.push({ x: at.x - w / 2, y: at.y - placeRoom, w, h: 2 * placeRoom + labelHeight });
  }
  const placed = new Array(labels.length);
  const topFirst = labels.map((label, i) => ({ label, i, order: label.order ?? i })).sort((a, b) => b.order - a.order);
  for (const { label, i } of topFirst) {
    const { w, lead } = labelBox(label, zoom >= (label.badge == null ? fullLabelsFrom : figuresFromZoom)), h = labelHeight + labelGap;
    const spots = [label.point, ...(label.places ?? [])].map((point) => map.project(point));
    let best = null, least = Infinity;
    search: for (const [dx, dy] of labelShifts) {
      for (const spot of spots) {
        const box = { x: spot.x + dx - lead, y: spot.y + dy - h / 2, w, h };
        const clash = taken.reduce((sum, other) => sum + overlap(box, other), outside(box));
        if (clash < least) [best, least] = [box, clash];
        if (clash === 0) break search;
      }
    }
    taken.push(best);
    placed[i] = map.unproject([best.x + lead, best.y + h / 2]).toArray();
  }
  return placed;
}

function capsule(map, colour, filled) {
  const id = `tools-capsule-${colour}-${filled ? "filled" : "ring"}`;
  if (map.hasImage(id)) return id;
  const size = 40, scale = 2;
  const canvas = document.createElement("canvas");
  canvas.width = canvas.height = size * scale;
  const g = canvas.getContext("2d");
  g.scale(scale, scale);
  g.beginPath();
  g.roundRect(5, 8, size - 10, 24, 12);
  g.fillStyle = filled ? colour : token("--surface");
  g.fill();
  g.lineWidth = 2.5;
  g.strokeStyle = colour;
  g.stroke();
  map.addImage(id, g.getImageData(0, 0, size * scale, size * scale), {
    pixelRatio: scale, stretchX: [[18 * scale, 22 * scale]], stretchY: [[18 * scale, 22 * scale]], content: [12 * scale, 10 * scale, 28 * scale, 30 * scale],
  });
  return id;
}

function plate(map, colour, filled) {
  const id = `tools-plate-${filled ? colour : "plain"}`;
  if (map.hasImage(id)) return id;
  const size = 40, scale = 2;
  const canvas = document.createElement("canvas");
  canvas.width = canvas.height = size * scale;
  const g = canvas.getContext("2d");
  g.scale(scale, scale);
  g.beginPath();
  g.roundRect(5.5, 8.5, size - 11, 23, 8);
  g.fillStyle = filled ? colour : token("--surface");
  g.fill();
  if (!filled) {
    g.lineWidth = 1;
    g.strokeStyle = token("--line");
    g.stroke();
  }
  map.addImage(id, g.getImageData(0, 0, size * scale, size * scale), {
    pixelRatio: scale, stretchX: [[18 * scale, 22 * scale]], stretchY: [[18 * scale, 22 * scale]], content: [12 * scale, 10 * scale, 28 * scale, 30 * scale],
  });
  return id;
}

function namePill(map, colour, lit) {
  const id = `tools-name-pill-${lit ? "lit" : "quiet"}`;
  if (map.hasImage(id)) return id;
  const size = 40, scale = 2;
  const canvas = document.createElement("canvas");
  canvas.width = canvas.height = size * scale;
  const g = canvas.getContext("2d");
  g.scale(scale, scale);
  g.beginPath();
  g.roundRect(6, 9, size - 12, 22, 11);
  g.fillStyle = token("--surface");
  g.fill();
  g.lineWidth = lit ? 2 : 1;
  g.strokeStyle = lit ? colour : token("--line");
  g.stroke();
  map.addImage(id, g.getImageData(0, 0, size * scale, size * scale), {
    pixelRatio: scale, stretchX: [[18 * scale, 22 * scale]], stretchY: [[18 * scale, 22 * scale]], content: [12 * scale, 11 * scale, 28 * scale, 29 * scale],
  });
  return id;
}

const addLayer = (map, layer) => {
  if (map.getLayer(layer.id)) return;
  try {
    map.addLayer(layer);
  } catch {
  }
};

function layers(map) {
  if (map.getLayer("tools-disc-numbers")) return;
  const accent = token("--accent"), surface = token("--surface");
  for (const id of ["tools-sketch", "tools-labels", "tools-cut"]) {
    if (!map.getSource(id)) map.addSource(id, { type: "geojson", data: empty });
  }
  const cutWhere = (role) => ["==", ["get", "role"], role];
  addLayer(map, { id: "tools-cut-piece", type: "fill", source: "tools-cut", filter: ["any", cutWhere("lit"), cutWhere("area")],
    paint: { "fill-color": token("--primary"), "fill-opacity": ["case", cutWhere("lit"), 0.26, 0.06] } });
  addLayer(map, { id: "tools-cut-area", type: "line", source: "tools-cut", filter: ["any", cutWhere("area"), cutWhere("edge")],
    layout: { "line-join": "round" }, paint: { "line-color": token("--primary"), "line-width": 2.5 } });
  addLayer(map, { id: "tools-cut-saved", type: "line", source: "tools-cut", filter: ["any", cutWhere("saved"), cutWhere("saved-lit")],
    layout: { "line-cap": "round", "line-join": "round" },
    paint: { "line-color": token("--map-saved-line"), "line-width": ["case", cutWhere("saved-lit"), 5, 3.5], "line-dasharray": [0, 2] } });
  const savedColour = token("--map-saved-line");
  addLayer(map, { id: "tools-cut-saved-names", type: "symbol", source: "tools-cut", filter: ["any", cutWhere("saved-name"), cutWhere("saved-name-lit")],
    layout: { "text-field": ["get", "name"], "text-font": ["montserrat-semibold"], "text-size": 12, "text-allow-overlap": true, "icon-allow-overlap": true,
      "icon-image": ["case", cutWhere("saved-name-lit"), namePill(map, savedColour, true), namePill(map, savedColour, false)],
      "icon-text-fit": "both", "icon-text-fit-padding": [3, 9, 3, 9] },
    paint: { "text-color": savedColour } });
  addLayer(map, { id: "tools-cut-snap", type: "line", source: "tools-cut", filter: cutWhere("snap"),
    layout: { "line-cap": "round", "line-join": "round" }, paint: { "line-color": accent, "line-width": 6, "line-opacity": 0.45 } });
  addLayer(map, { id: "tools-cut-snap-ring", type: "circle", source: "tools-cut", filter: cutWhere("snap-point"),
    paint: { "circle-radius": 9, "circle-color": "rgba(0,0,0,0)", "circle-stroke-color": accent, "circle-stroke-width": 3 } });
  for (const id of ["tools-sketch-fill", "tools-sketch-casing", "tools-sketch-edge", "tools-sketch-points"]) {
    if (map.getLayer(id)) map.removeLayer(id);
  }
  addLayer(map, { id: "tools-sketch-fill", type: "fill", source: "tools-sketch", filter: ["==", ["geometry-type"], "Polygon"],
    paint: { "fill-color": accent, "fill-opacity": 0.1 } });
  addLayer(map, { id: "tools-sketch-casing", type: "line", source: "tools-sketch", filter: ["==", ["get", "cased"], true],
    layout: { "line-cap": "round", "line-join": "round" }, paint: { "line-color": surface, "line-width": 6 } });
  addLayer(map, { id: "tools-sketch-edge", type: "line", source: "tools-sketch", filter: ["!=", ["geometry-type"], "Point"],
    layout: { "line-cap": "round", "line-join": "round" },
    paint: { "line-color": ["coalesce", ["get", "colour"], accent], "line-width": ["coalesce", ["get", "width"], 2.5],
      "line-dasharray": ["case", ["==", ["get", "dashed"], true], ["literal", [2, 1.5]], ["literal", [1, 0]]] } });
  addLayer(map, { id: "tools-sketch-points", type: "circle", source: "tools-sketch", filter: ["==", ["geometry-type"], "Point"],
    paint: { "circle-radius": 5, "circle-color": surface, "circle-stroke-color": ["coalesce", ["get", "colour"], accent], "circle-stroke-width": 2 } });
  const labelLayout = (overlap) => ({
    "icon-image": ["get", "image"], "icon-text-fit": "both", "icon-text-fit-padding": [3, 9, 3, 9], "icon-allow-overlap": overlap, "text-allow-overlap": overlap, "symbol-z-order": "source",
    "text-field": ["step", ["zoom"], ["get", "short"], fullLabelsFrom, ["get", "text"]], "text-font": ["montserrat-semibold"], "text-size": 12, "text-max-width": 24, "symbol-sort-key": ["get", "order"],
  });
  const capsules = ["!", ["has", "badge"]], discs = ["has", "badge"];
  addLayer(map, { id: "tools-labels-quiet", type: "symbol", source: "tools-labels", filter: ["all", capsules, ["==", ["get", "quiet"], true]], layout: labelLayout(false), paint: { "text-color": ["get", "ink"] } });
  addLayer(map, { id: "tools-labels", type: "symbol", source: "tools-labels", filter: ["all", capsules, ["!=", ["get", "quiet"], true]], layout: labelLayout(true), paint: { "text-color": ["get", "ink"] } });
  addLayer(map, { id: "tools-disc-figures", type: "symbol", source: "tools-labels", filter: discs,
    layout: { ...labelLayout(true), "icon-image": figuresPlate, "text-field": figuresText, "icon-text-fit-padding": [3, 8, 3, 8], "text-anchor": "left", "text-offset": [figuresFrom, 0] },
    paint: { "text-color": ["get", "ink"] } });
  addLayer(map, { id: "tools-discs", type: "circle", source: "tools-labels", filter: discs,
    paint: { "circle-radius": discRadius - 1, "circle-color": ["get", "disc"], "circle-stroke-color": surface, "circle-stroke-width": 2 } });
  addLayer(map, { id: "tools-disc-numbers", type: "symbol", source: "tools-labels", filter: discs,
    layout: { "text-field": ["get", "badge"], "text-font": ["montserrat-semibold"], "text-size": 12, "text-allow-overlap": true, "text-ignore-placement": true },
    paint: { "text-color": "#ffffff" } });
}

const pointOf = (e) => [e.lngLat.lng, e.lngLat.lat];

function nearestOnSegment(p, a, b) {
  const dx = b.x - a.x, dy = b.y - a.y, length = dx * dx + dy * dy;
  const t = length === 0 ? 0 : Math.max(0, Math.min(1, ((p.x - a.x) * dx + (p.y - a.y) * dy) / length));
  const x = a.x + dx * t, y = a.y + dy * t;
  return { x, y, off: Math.hypot(p.x - x, p.y - y) };
}

function reachAlong(line, start, step, from) {
  const reached = [];
  let left = litReachPixels, at = from;
  for (let i = start; i >= 0 && i < line.length && left > 0; i += step) {
    const next = line[i], gap = Math.hypot(next.x - at.x, next.y - at.y);
    if (gap >= left) {
      reached.push({ x: at.x + ((next.x - at.x) * left) / gap, y: at.y + ((next.y - at.y) * left) / gap });
      break;
    }
    reached.push(next);
    left -= gap;
    at = next;
  }
  return reached;
}

function linesOf(geometry) {
  switch (geometry.type) {
    case "LineString": return [geometry.coordinates];
    case "MultiLineString": case "Polygon": return geometry.coordinates;
    case "MultiPolygon": return geometry.coordinates.flat();
    default: return [];
  }
}

function snapTo(map, at) {
  const layers = map.getStyle().layers.map((l) => l.id).filter((id) => snapLayers.test(id));
  if (layers.length === 0) return null;
  const box = [[at.x - snapPixels, at.y - snapPixels], [at.x + snapPixels, at.y + snapPixels]];
  let best = null;
  for (const feature of map.queryRenderedFeatures(box, { layers })) {
    for (const line of linesOf(feature.geometry)) {
      const projected = line.map((c) => map.project(c));
      for (let i = 0; i + 1 < projected.length; i++) {
        const near = nearestOnSegment(at, projected[i], projected[i + 1]);
        if (near.off <= snapPixels && (!best || near.off < best.off)) best = { ...near, line: projected, at: i };
      }
    }
  }
  if (!best) return null;
  const from = { x: best.x, y: best.y };
  const lit = [...reachAlong(best.line, best.at, -1, from).reverse(), from, ...reachAlong(best.line, best.at + 1, 1, from)];
  return { point: map.unproject([best.x, best.y]).toArray(), lit: [lit.map((p) => map.unproject([p.x, p.y]).toArray())] };
}

function insideRing(ring, [x, y]) {
  let inside = false;
  for (let i = 0, j = ring.length - 1; i < ring.length; j = i++) {
    const [xi, yi] = ring[i], [xj, yj] = ring[j];
    if (yi > y !== yj > y && x < ((xj - xi) * (y - yi)) / (yj - yi) + xi) inside = !inside;
  }
  return inside;
}

function nameSpot(map, points, ring, taken, others) {
  const steps = 24;
  let run = [], best = [];
  for (let i = 0; i + 1 < points.length; i++) {
    for (let k = 0; k <= steps; k++) {
      if (k === steps && i + 2 < points.length) continue;
      const t = k / steps, at = [points[i][0] + (points[i + 1][0] - points[i][0]) * t, points[i][1] + (points[i + 1][1] - points[i][1]) * t];
      if (ring.length < 3 || insideRing(ring, at)) run.push({ at });
      else {
        if (run.length > best.length) best = run;
        run = [];
      }
    }
  }
  if (run.length > best.length) best = run;
  if (best.length < 2) return null;
  const offLines = (spot) => Math.min(Infinity, ...others.flatMap((line) =>
    line.slice(1).map((b, i) => nearestOnSegment(spot, line[i], b).off)));
  const clearness = (spot) => Math.min(1, ...taken.map((p) => Math.hypot(p.x - spot.x, p.y - spot.y) / nameRoomPixels), offLines(spot) / lineRoomPixels);
  const middle = [0.5, 0.35, 0.65, 0.25, 0.75, 0.15, 0.85, 0.08, 0.92].map((f) => best[Math.floor((best.length - 1) * f)])
    .map((c) => ({ ...c, clear: clearness(map.project(c.at)) }))
    .reduce((chosen, c) => (chosen.clear >= 1 || c.clear <= chosen.clear ? chosen : c));
  taken.push(map.project(middle.at));
  return middle.at;
}

function savedLineNear(map, lines, at) {
  let best = null;
  for (const line of lines) {
    const projected = line.points.map((c) => map.project(c));
    for (let i = 0; i + 1 < projected.length; i++) {
      const near = nearestOnSegment(at, projected[i], projected[i + 1]);
      if (near.off <= savedLinePixels && (!best || near.off < best.off)) best = { id: line.id, off: near.off };
    }
  }
  return best?.id ?? null;
}

export function attach(handle, receiver) {
  if (handle.gone) return null;
  const map = handle.map;
  const canvas = map.getCanvasContainer();
  let tool = "none";
  let points = [];
  let pressed = false;
  let lastDrawing = 0;
  let lastHover = 0;
  let labels = empty;
  let shownLabels = [];
  let savedLines = [];
  let cut = null;
  let area = [];
  let snapped = null;
  let nearSaved = null;
  let lastSnap = 0;
  const labelFeatures = () => {
    const loud = shownLabels.filter((l) => !l.quiet);
    const moved = placeLabels(map, loud);
    const placed = shownLabels.map((l) => (l.quiet ? l.point : moved[loud.indexOf(l)]));
    return { type: "FeatureCollection", features: shownLabels.map((l, i) => ({
      type: "Feature",
      properties: { text: l.text, short: l.short ?? l.text, quiet: !!l.quiet, order: l.order ?? i,
        image: l.badge == null ? capsule(map, colourOf(l.colour), l.filled) : plate(map, colourOf(l.colour), l.filled), ink: l.filled ? "#ffffff" : token("--ink"),
        ...(l.badge == null ? {} : { badge: l.badge, disc: colourOf(l.colour) }) },
      geometry: { type: "Point", coordinates: placed[i] } })) };
  };
  let relabelling = 0;
  const relabel = () => {
    relabelling = 0;
    if (!map.getSource("tools-labels") || shownLabels.length === 0) return;
    labels = labelFeatures();
    map.getSource("tools-labels").setData(labels);
  };
  const relabelSoon = () => { if (!relabelling) relabelling = requestAnimationFrame(relabel); };
  map.on("zoom", relabelSoon);
  map.on("zoomend", relabel);
  map.on("pinschanged", relabelSoon);

  const sketch = (features) => map.getSource("tools-sketch")?.setData({ type: "FeatureCollection", features });
  const ensure = () => {
    if (!map.getLayer("areas-fill")) return;
    layers(map);
    labels = labelFeatures();
    map.getSource("tools-labels")?.setData(labels);
  };
  map.on("style.load", ensure);
  map.on("styledata", ensure);
  handle.ready().then(ensure);
  ensure();

  const cutSource = () => map.getSource("tools-cut");
  const drawCut = () => {
    const features = [];
    if (tool === "cut" && area.length >= 3)
      features.push({ type: "Feature", properties: { role: cut?.pieces.length ? "edge" : "area" }, geometry: { type: "Polygon", coordinates: [[...area, area[0]]] } });
    if (tool === "cut") {
      if (!cut) {
        const taken = [];
        for (const line of savedLines) {
          const lit = line.id === nearSaved;
          features.push({ type: "Feature", properties: { role: lit ? "saved-lit" : "saved" }, geometry: { type: "LineString", coordinates: line.points } });
          const others = savedLines.filter((other) => other !== line).map((other) => other.points.map((c) => map.project(c)));
          const name = nameSpot(map, line.points, area, taken, others);
          if (name) features.push({ type: "Feature", properties: { role: lit ? "saved-name-lit" : "saved-name", name: line.name }, geometry: { type: "Point", coordinates: name } });
        }
        if (snapped) {
          for (const run of snapped.lit) features.push({ type: "Feature", properties: { role: "snap" }, geometry: { type: "LineString", coordinates: run } });
          features.push({ type: "Feature", properties: { role: "snap-point" }, geometry: { type: "Point", coordinates: snapped.point } });
        }
      } else {
        cut.pieces.forEach((ring, i) => {
          if (i === cut.lit) features.push({ type: "Feature", properties: { role: "lit" }, geometry: { type: "Polygon", coordinates: [[...ring, ring[0]]] } });
        });
      }
    }
    cutSource()?.setData({ type: "FeatureCollection", features });
  };

  const ink = () => token("--ink");
  const drawCutLine = (hover) => {
    if (cut) {
      const line = cut.line, features = [];
      const solid = line.slice(cut.carried[0] ? 1 : 0, cut.carried[1] ? line.length - 1 : line.length);
      if (cut.carried[0]) features.push({ type: "Feature", properties: { dashed: true, colour: ink() }, geometry: { type: "LineString", coordinates: line.slice(0, 2) } });
      if (cut.carried[1]) features.push({ type: "Feature", properties: { dashed: true, colour: ink() }, geometry: { type: "LineString", coordinates: line.slice(-2) } });
      if (solid.length >= 2) features.push({ type: "Feature", properties: { cased: true, colour: ink(), width: 3 }, geometry: { type: "LineString", coordinates: solid } });
      for (const p of solid) features.push({ type: "Feature", properties: { colour: ink() }, geometry: { type: "Point", coordinates: p } });
      return sketch(features);
    }
    const features = [];
    if (points.length >= 2) features.push({ type: "Feature", properties: { cased: true, colour: ink(), width: 3 }, geometry: { type: "LineString", coordinates: points } });
    if (hover && points.length >= 1) features.push({ type: "Feature", properties: { dashed: true, colour: ink() }, geometry: { type: "LineString", coordinates: [points[points.length - 1], hover] } });
    for (const p of points) features.push({ type: "Feature", properties: { colour: ink() }, geometry: { type: "Point", coordinates: p } });
    sketch(features);
  };

  const reset = () => {
    points = [];
    pressed = false;
    snapped = null;
    nearSaved = null;
    sketch([]);
  };

  const drawPolygon = (hover) => {
    const ring = hover ? [...points, hover] : points;
    const features = points.map((p) => ({ type: "Feature", properties: {}, geometry: { type: "Point", coordinates: p } }));
    if (ring.length >= 3) features.unshift({ type: "Feature", properties: {}, geometry: { type: "Polygon", coordinates: [[...ring, ring[0]]] } });
    else if (ring.length === 2) features.unshift({ type: "Feature", properties: { dashed: true }, geometry: { type: "LineString", coordinates: ring } });
    sketch(features);
  };

  const drawStroke = () => {
    if (points.length < 2) return sketch([]);
    const closed = tool === "lasso";
    const brush = tool === "brush";
    sketch([{ type: "Feature", properties: { dashed: !brush, width: brush ? 9 : 2.5, colour: brush ? handle.brushColour ?? null : null },
      geometry: closed && points.length >= 3 ? { type: "Polygon", coordinates: [[...points, points[0]]] } : { type: "LineString", coordinates: points } }]);
  };

  const finish = (kind, coordinates) => {
    reset();
    receiver.invokeMethodAsync("OnDrawn", kind, JSON.stringify(coordinates));
  };

  const nearFirst = (e) => {
    if (points.length < 3) return false;
    const first = map.project(points[0]);
    return Math.hypot(first.x - e.point.x, first.y - e.point.y) <= closeEnoughPixels;
  };

  const cutPoint = (e) => snapTo(map, e.point)?.point ?? pointOf(e);

  const apart = (a, b) => {
    const p = map.project(a), q = map.project(b);
    return Math.hypot(p.x - q.x, p.y - q.y) > samePointPixels;
  };

  const placedCut = () => receiver.invokeMethodAsync("OnDrawing", "cut", JSON.stringify(points));

  const finishCut = () => {
    const line = points.filter((p, i) => i === 0 || apart(p, points[i - 1]));
    if (line.length < 2) return;
    points = [];
    snapped = null;
    drawCut();
    receiver.invokeMethodAsync("OnDrawn", "cut", JSON.stringify(line));
  };

  const onCutClick = (e) => {
    if (cut) {
      if (cut.lit != null) receiver.invokeMethodAsync("OnCutChosen", cut.lit);
      return;
    }
    if (points.length === 0 && nearSaved) return receiver.invokeMethodAsync("OnCutPicked", nearSaved);
    const next = cutPoint(e);
    if (points.length > 0 && !apart(next, points[points.length - 1])) return;
    points.push(next);
    snapped = null;
    drawCutLine();
    drawCut();
    placedCut();
  };

  const onCutMove = (e) => {
    if (cut) {
      const at = pointOf(e);
      const lit = cut.pieces.findIndex((ring) => insideRing(ring, at));
      const next = lit < 0 ? null : lit;
      if (next === cut.lit) return;
      cut.lit = next;
      canvas.dataset.over = next == null ? "" : "piece";
      drawCut();
      receiver.invokeMethodAsync("OnCutLit", next ?? -1);
      return;
    }
    const now = performance.now();
    if (now - lastSnap < hoverEveryMs / 2) return;
    lastSnap = now;
    nearSaved = points.length === 0 ? savedLineNear(map, savedLines, e.point) : null;
    snapped = nearSaved ? null : snapTo(map, e.point);
    canvas.dataset.over = nearSaved ? "saved" : "";
    drawCut();
    drawCutLine(snapped ? snapped.point : pointOf(e));
  };

  const onClick = (e) => {
    if (tool === "cut") return onCutClick(e);
    if (tool === "pin") return finish("pin", [pointOf(e)]);
    if (tool !== "polygon") return;
    if (nearFirst(e)) return finish("polygon", points);
    points.push(pointOf(e));
    drawPolygon();
    placed();
  };

  const placed = () => receiver.invokeMethodAsync("OnDrawing", "polygon", JSON.stringify(points));

  const undoPoint = () => {
    if (tool === "cut" && !cut && points.length > 0) {
      points.pop();
      drawCutLine();
      return placedCut();
    }
    if (tool !== "polygon" || points.length === 0) return;
    points.pop();
    drawPolygon();
    placed();
  };

  const finishPolygon = () => {
    if (tool === "cut" && !cut) return finishCut();
    if (tool === "polygon" && points.length >= 3) finish("polygon", points);
  };

  const onDoubleClick = (e) => {
    if (tool === "cut") {
      e.preventDefault();
      if (!cut) finishCut();
      return;
    }
    if (tool !== "polygon") return;
    e.preventDefault();
    if (points.length >= 3) finish("polygon", points);
  };

  const onDown = (e) => {
    if (!["lasso", "line", "brush"].includes(tool)) return;
    if (e.originalEvent.button !== undefined && e.originalEvent.button !== 0) return;
    e.preventDefault();
    pressed = true;
    points = [pointOf(e)];
  };

  const onMove = (e) => {
    const now = performance.now();
    if (tool === "none" && now - lastHover > hoverEveryMs) {
      lastHover = now;
      receiver.invokeMethodAsync("OnHover", e.lngLat.lat, e.lngLat.lng);
      return;
    }
    if (tool === "cut") return onCutMove(e);
    if (tool === "polygon" && points.length > 0) return drawPolygon(pointOf(e));
    if (!pressed) return;
    const last = map.project(points[points.length - 1]);
    if (Math.hypot(last.x - e.point.x, last.y - e.point.y) < spacingPixels) return;
    points.push(pointOf(e));
    drawStroke();
    if (tool !== "lasso" && now - lastDrawing > drawingEveryMs) {
      lastDrawing = now;
      receiver.invokeMethodAsync("OnDrawing", tool, JSON.stringify(points));
    }
  };

  const onUp = () => {
    if (!pressed) return;
    pressed = false;
    if (points.length >= (tool === "lasso" ? 3 : 2)) finish(tool, points);
    else reset();
  };

  const onLeave = () => {
    if (tool === "none") receiver.invokeMethodAsync("OnHoverEnded");
    if (tool === "cut" && !cut && (snapped || nearSaved)) {
      snapped = nearSaved = null;
      drawCut();
      drawCutLine();
    }
  };

  const onKey = (e) => {
    if (tool === "none" || e.target?.closest?.("input, textarea, [contenteditable]")) return;
    if (e.key === "Escape" && (points.length > 0 || pressed || tool === "cut")) {
      e.stopPropagation();
      reset();
      receiver.invokeMethodAsync("OnCancelled");
    } else if (e.key === "Backspace" && (tool === "polygon" || tool === "cut") && points.length > 0) {
      e.preventDefault();
      undoPoint();
    } else if (e.key === "Enter") {
      finishPolygon();
    }
  };

  map.on("click", onClick);
  map.on("dblclick", onDoubleClick);
  map.on("mousedown", onDown);
  map.on("touchstart", onDown);
  map.on("mousemove", onMove);
  map.on("touchmove", onMove);
  map.on("mouseup", onUp);
  map.on("touchend", onUp);
  map.on("mouseout", onLeave);
  document.addEventListener("keydown", onKey, true);

  return {
    setTool: (next) => {
      tool = next;
      cut = null;
      reset();
      drawCut();
      const drags = ["lasso", "line", "brush"].includes(next);
      if (drags) map.dragPan.disable(); else map.dragPan.enable();
      if (next === "polygon" || next === "cut") map.doubleClickZoom.disable(); else map.doubleClickZoom.enable();
      canvas.dataset.tool = next;
      canvas.dataset.over = "";
    },
    setCutLines: (json) => {
      savedLines = JSON.parse(json);
      drawCut();
    },
    setCut: (json) => {
      const next = JSON.parse(json);
      area = next.area ?? [];
      snapped = nearSaved = null;
      if (next.pieces) {
        cut = { ...next, lit: next.lit ?? null };
        points = [];
      } else {
        cut = null;
        points = next.points ?? [];
      }
      canvas.dataset.over = "";
      drawCut();
      drawCutLine();
    },
    lightPiece: (index) => {
      if (!cut || cut.lit === index) return;
      cut.lit = index;
      drawCut();
    },
    setBrushColour: (colour) => { handle.brushColour = colour; },
    undoPoint,
    finish: finishPolygon,
    setLabels: (json) => {
      shownLabels = JSON.parse(json);
      if (!map.getSource("tools-labels")) return;
      labels = labelFeatures();
      map.getSource("tools-labels").setData(labels);
    },
    preview: (json) => {
      const lines = JSON.parse(json);
      sketch(lines.map((l) => ({ type: "Feature", properties: { colour: l.colour, width: l.width ?? 7 },
        geometry: { type: "LineString", coordinates: l.points } })));
    },
    dispose: () => {
      document.removeEventListener("keydown", onKey, true);
      for (const [name, fn] of [["click", onClick], ["dblclick", onDoubleClick], ["mousedown", onDown], ["touchstart", onDown], ["mousemove", onMove],
        ["touchmove", onMove], ["mouseup", onUp], ["touchend", onUp], ["mouseout", onLeave], ["styledata", ensure], ["style.load", ensure],
        ["zoom", relabelSoon], ["zoomend", relabel]]) map.off(name, fn);
      cancelAnimationFrame(relabelling);
      if (handle.gone) return;
      map.dragPan.enable();
      map.doubleClickZoom.enable();
    },
  };
}
