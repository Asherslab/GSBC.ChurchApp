import math, random, re
from pathlib import Path

HERE = Path(__file__).parent
_src = (HERE.parent / "outreach-workspace" / "make.py").read_text()
_g = {"__file__": str(HERE.parent / "outreach-workspace" / "make.py")}
exec(_src[:_src.index("def streets(")], _g)
ic, sidebar, BASE = _g["ic"], _g["sidebar"], _g["STYLE"]
ICONS = _g["ICONS"]
ICONS["scissors"] = '<circle cx="6" cy="6" r="3"/><path d="M8.12 8.12 12 12"/><path d="M20 4 8.12 15.88"/><circle cx="6" cy="18" r="3"/><path d="M14.8 14.8 20 20"/>'
ICONS["pentagon"] = '<path d="M10.83 2.38a2 2 0 0 1 2.34 0l8 5.74a2 2 0 0 1 .73 2.25l-3.04 9.26a2 2 0 0 1-1.9 1.37H7.04a2 2 0 0 1-1.9-1.37L2.1 10.37a2 2 0 0 1 .73-2.25z"/>'
ICONS["spline"] = '<circle cx="19" cy="5" r="2"/><circle cx="5" cy="19" r="2"/><path d="M5 17A12 12 0 0 1 17 5"/>'

W, H = 860, 750
NAVY, INK, INK3, AQUA, WATER = "#2a3d5e", "#18233a", "#626a79", "#00776d", "#b9d8dc"

LOCAL = """
.ws{position:relative;height:calc(900px - 150px);margin:0 calc(-1 * var(--wa-gutter, 40px));border-top:1px solid var(--line);overflow:hidden;display:flex}
.drawer{width:300px;flex:none;background:var(--surface,#fff);border-right:1px solid var(--line);display:flex;flex-direction:column}
.drawer .in{padding:18px 20px;flex:1;overflow:hidden}.drawer h2{font-size:var(--text-title)}
.drawer .lead{color:var(--ink-2);font-size:var(--text-caption);margin-top:4px;line-height:1.4}
.dfoot{padding:12px 20px;border-top:1px solid var(--line);display:flex;justify-content:space-between;gap:8px}
.field{display:grid;gap:6px;margin-top:14px;font-size:var(--text-label);font-weight:600}
.input{height:40px;border-radius:var(--radius-field);background:var(--field);border:1px solid var(--field-edge);display:flex;align-items:center;padding:0 12px;font-weight:400}
.input.typed{border-color:var(--accent);box-shadow:0 0 0 3px rgb(0 119 109/.18)}
.shape{display:flex;align-items:center;gap:10px;margin-top:14px;padding:10px 12px;border-radius:var(--radius-field);background:var(--fill-on-surface);font-size:var(--text-label)}
.shape small{display:block;color:var(--ink-3);font-size:var(--text-caption)}
.bar{position:absolute;left:50%;top:14px;transform:translateX(-50%);display:flex;align-items:center;gap:8px;padding:6px 6px 6px 14px;border-radius:14px;background:#2a3d5e;color:#fff;font-size:var(--text-label);font-weight:600;white-space:nowrap;box-shadow:0 6px 20px rgb(24 35 58/.28);z-index:3}
.bar .t{font-weight:600}.bar .t small{font-weight:400;opacity:.8;margin-left:6px}
.bar .wbtn{background:#fff;color:#18233a;border:0;border-radius:10px;padding:0 14px;height:34px;font-weight:600;display:inline-flex;align-items:center;gap:6px}
.bar .gbtn{background:rgb(255 255 255/.14);box-shadow:inset 0 0 0 1px rgb(255 255 255/.4);color:#fff;border:0;border-radius:10px;padding:0 12px;height:34px;font-weight:600;display:inline-flex;align-items:center;gap:6px}
.bar .gbtn.off{background:transparent;opacity:.55}
.bar .sep{width:1px;height:22px;background:rgb(255 255 255/.25)}
.lmenu{position:absolute;background:var(--surface,#fff);border-radius:12px;box-shadow:0 6px 24px rgb(24 35 58/.22),0 0 0 1px var(--line);padding:6px;font-size:var(--text-label);z-index:4}
.lmenu .mi{padding:8px 10px;border-radius:8px;display:flex;align-items:center;gap:10px}.lmenu .mi.on{background:var(--selected-fill)}
.lmenu .mi small{display:block;color:var(--ink-3);font-size:var(--text-caption)}.lmenu hr{border:0;border-top:1px solid var(--line);margin:4px 0}
.lmenu .lbl{margin:6px 10px 4px}
.card{position:absolute;right:60px;top:12px;width:340px;background:var(--surface,#fff);border-radius:14px;box-shadow:0 2px 10px rgb(24 35 58/.18),0 0 0 1px var(--line);z-index:3;display:flex;flex-direction:column}
.card .ci{padding:16px 18px}.card h3{font-size:var(--text-title)}.card .cp{color:var(--ink-2);font-size:var(--text-caption);margin-top:2px}
.step{display:grid;grid-template-columns:24px 1fr;gap:10px;padding:12px 0;border-top:1px solid var(--line)}
.step .n{width:24px;height:24px;border-radius:50%;display:grid;place-items:center;font-size:var(--text-caption);font-weight:700;background:var(--fill-on-surface);color:var(--ink-2)}
.step .n.done{background:#2a3d5e;color:#fff}.step .n.now{background:#e7ae74;color:#2a1a08}
.step b{font-size:var(--text-label)}.step p{color:var(--ink-2);font-size:var(--text-caption);margin-top:2px;line-height:1.4}
.radio{display:flex;align-items:center;gap:10px;padding:8px 10px;border-radius:10px;font-size:var(--text-label);margin-top:4px}
.radio i{width:16px;height:16px;border-radius:50%;border:2px solid var(--field-edge);flex:none}.radio.on{background:var(--selected-fill)}.radio.on i{border:5px solid #2a3d5e}
.radio small{margin-left:auto;color:var(--ink-3);font-size:var(--text-caption)}
.cfoot{padding:12px 18px;border-top:1px solid var(--line);display:flex;justify-content:space-between;gap:8px;border-radius:0 0 14px 14px}
.tag{position:absolute;display:inline-flex;align-items:center;gap:6px;padding:4px 10px;border-radius:999px;font-size:var(--text-caption);font-weight:600;white-space:nowrap;box-shadow:0 2px 8px rgb(24 35 58/.2);z-index:2}
.tag.keep{background:#2a3d5e;color:#fff}.tag.goes{background:#fff;color:var(--ink-2);box-shadow:0 0 0 1px var(--line),0 2px 8px rgb(24 35 58/.15)}
.tag.snap{background:#18233a;color:#fff}
.tag.big{padding:8px 14px;font-size:var(--text-label)}
.inset{position:absolute;left:12px;bottom:34px;width:300px;background:var(--surface,#fff);border-radius:14px;box-shadow:0 2px 10px rgb(24 35 58/.18),0 0 0 1px var(--line);overflow:hidden;z-index:2}
.inset .it{padding:8px 12px;font-size:var(--text-caption);font-weight:600;color:var(--ink-2);border-bottom:1px solid var(--line)}
.cursor{position:absolute;z-index:3}
.zoom{position:absolute;right:12px;top:12px;display:grid;overflow:hidden;background:#fff;border-radius:12px;box-shadow:0 2px 10px rgb(24 35 58/.18),0 0 0 1px var(--line)}.zoom span{width:36px;height:36px;display:grid;place-items:center;border-bottom:1px solid var(--line)}
.note{font-size:var(--text-caption);color:var(--ink-3);margin-top:8px;line-height:1.4}
"""
STYLE = BASE + re.sub(r"\s*\n\s*", " ", LOCAL)


def river_y(x):
    return 330 + 85 * math.sin((x - 60) / 120) + 0.12 * (x - 400)


RIVER = [(x, river_y(x)) for x in range(-340, W + 340, 8)]
CLICKS = [(x, river_y(x)) for x in (250, 330, 410, 490, 570, 640)]
AREA = [(170, 110), (520, 70), (720, 150), (705, 610), (430, 680), (190, 600), (140, 360)]


def ext(a, b, length=400):
    dx, dy = b[0] - a[0], b[1] - a[1]
    d = math.hypot(dx, dy)
    return (b[0] + dx / d * length, b[1] + dy / d * length)


def cut_path():
    start, end = ext(CLICKS[1], CLICKS[0]), ext(CLICKS[-2], CLICKS[-1])
    return [start, *CLICKS, end]


def pts(ps):
    return " ".join(f"{x:.0f},{y:.0f}" for x, y in ps)


def side(top):
    line = cut_path()
    return line + ([(W + 400, -400), (-400, -400)] if top else [(W + 400, H + 400), (-400, H + 400)])


def basemap(w=W, h=H, seed=11, river_name=True, highway=True):
    rng = random.Random(seed)
    w, h = w + 300, h + 300
    o = [f'<rect x="-300" y="-300" width="{w+600}" height="{h+600}" fill="#f7f4ee"/>',
         f'<rect x="40" y="520" width="110" height="140" rx="16" fill="#d9e6cf"/><rect x="600" y="40" width="120" height="70" rx="10" fill="#d9e6cf"/>']
    lines = []
    for row in range(-6, h // 52 + 2):
        y0, x = row * 52 + rng.uniform(-8, 8), -300
        while x < w + 20:
            seg, y1 = rng.uniform(70, 150), y0 + rng.uniform(-12, 12)
            lines.append((x, y0, x + seg, y1)); x += seg; y0 = y1
    for col in range(-4, w // 96 + 2):
        x0, y = col * 96 + rng.uniform(-14, 14), -300
        while y < h + 20:
            seg = rng.uniform(46, 120)
            if rng.random() < .7:
                lines.append((x0, y, x0 + rng.uniform(-10, 10), y + seg))
            y += seg
    lines = [l for l in lines if min(abs(l[1] - river_y(l[0])), abs(l[3] - river_y(l[2]))) > 26]
    for c, sw in (("#ddd5c7", 7), ("#ffffff", 5)):
        o.extend(f'<line x1="{a:.0f}" y1="{b:.0f}" x2="{c2:.0f}" y2="{d:.0f}" stroke="{c}" stroke-width="{sw}" stroke-linecap="round"/>' for a, b, c2, d in lines)
    o.append(f'<polyline points="{pts(RIVER)}" fill="none" stroke="{WATER}" stroke-width="34" stroke-linejoin="round"/>')
    if highway:
        o.append(f'<path d="M 790 -10 C 770 200, 800 420, 760 {h+10}" stroke="#a99c88" stroke-width="13" fill="none"/><path d="M 790 -10 C 770 200, 800 420, 760 {h+10}" stroke="#fbf6ee" stroke-width="10" fill="none"/>')
        o.append(f'<line x1="780" y1="{river_y(780)-24:.0f}" x2="780" y2="{river_y(780)+24:.0f}" stroke="#a99c88" stroke-width="13"/><line x1="780" y1="{river_y(780)-26:.0f}" x2="780" y2="{river_y(780)+26:.0f}" stroke="#fbf6ee" stroke-width="10"/>')
    if river_name:
        o.append(f'<text x="96" y="{river_y(96)+4:.0f}" font-size="12" font-style="italic" fill="#4f7f88" font-weight="600" transform="rotate(14 96 {river_y(96):.0f})">South Pine River</text>')
        o.append('<text x="808" y="590" font-size="11" fill="#7a6e5c" font-weight="600" transform="rotate(-86 808 590)">Gympie Rd</text>')
    return "".join(o)


def defs():
    return f"""<defs><pattern id="goes" width="9" height="9" patternUnits="userSpaceOnUse" patternTransform="rotate(45)"><rect width="9" height="9" fill="rgb(247 244 238/.55)"/><line x1="0" y1="0" x2="0" y2="9" stroke="{INK3}" stroke-width="1.3" opacity=".55"/></pattern>
<clipPath id="area"><polygon points="{pts(AREA)}"/></clipPath><clipPath id="top"><polygon points="{pts(side(True))}"/></clipPath><clipPath id="bottom"><polygon points="{pts(side(False))}"/></clipPath></defs>"""


def area(stroke=NAVY):
    return f'<polygon points="{pts(AREA)}" fill="rgb(42 61 94/.08)" stroke="{stroke}" stroke-width="2.5"/>'


def pieces(keep="top", hover=None):
    o = []
    for name in ("top", "bottom"):
        if name == keep:
            o.append(f'<g clip-path="url(#{name})"><polygon points="{pts(AREA)}" fill="rgb(42 61 94/.16)" stroke="{NAVY}" stroke-width="3"/></g>')
        else:
            o.append(f'<g clip-path="url(#{name})"><polygon points="{pts(AREA)}" fill="url(#goes)" stroke="{INK3}" stroke-width="2" stroke-dasharray="6 5"/></g>')
    return "".join(o)


def cut_line(points=True, snapped=True, extension=True, colour=INK):
    o = []
    line = cut_path()
    if extension:
        o.append(f'<g clip-path="url(#area)"><polyline points="{pts([line[0], line[1]])}" stroke="{colour}" stroke-width="2.5" stroke-dasharray="7 6" fill="none"/><polyline points="{pts([line[-2], line[-1]])}" stroke="{colour}" stroke-width="2.5" stroke-dasharray="7 6" fill="none"/></g>')
    o.append(f'<polyline points="{pts(CLICKS)}" stroke="#fff" stroke-width="6" fill="none" stroke-linejoin="round"/><polyline points="{pts(CLICKS)}" stroke="{colour}" stroke-width="3" fill="none" stroke-linejoin="round"/>')
    if points:
        for x, y in CLICKS:
            o.append(f'<circle cx="{x:.0f}" cy="{y:.0f}" r="5.5" fill="{"#fff"}" stroke="{colour}" stroke-width="2.5"/>')
            if snapped:
                o.append(f'<circle cx="{x:.0f}" cy="{y:.0f}" r="2" fill="{colour}"/>')
    return "".join(o)


MAPW, MAPH = 816, 750
VB = [0, 0, W, H]


def px(x, y):
    vx, vy, vw, vh = VB
    k = max(MAPW / vw, MAPH / vh)
    return round((x - vx) * k - (vw * k - MAPW) / 2), round((y - vy) * k - (vh * k - MAPH) / 2)


def tag(cls, x, y, text, style=""):
    a, b = px(x, y)
    return f'<span class="tag {cls}" style="left:{a}px;top:{b}px;transform:translate(-50%,-50%);{style}">{text}</span>'


def map_svg(inner, w=W, h=H, **kw):
    return f'<svg viewBox="{" ".join(map(str, VB))}" preserveAspectRatio="xMidYMid slice" style="position:absolute;inset:0;width:100%;height:100%">{defs()}{basemap(w, h, **kw)}{inner}</svg>'


def at(i):
    return CLICKS[i]


def drawing_inset(title, extra=""):
    x0, y0 = 300, 170
    partial = CLICKS[:3]
    hover = (476, river_y(476) - 3)
    snap = (476, river_y(476))
    inner = (f'<polygon points="{pts(AREA)}" fill="rgb(42 61 94/.08)" stroke="{NAVY}" stroke-width="2.5"/>'
             f'<polyline points="{pts(partial)}" stroke="{INK}" stroke-width="3" fill="none"/>'
             f'<line x1="{partial[-1][0]:.0f}" y1="{partial[-1][1]:.0f}" x2="{snap[0]:.0f}" y2="{snap[1]:.0f}" stroke="{INK}" stroke-width="2.5" stroke-dasharray="6 5"/>'
             + "".join(f'<circle cx="{x:.0f}" cy="{y:.0f}" r="5.5" fill="#fff" stroke="{INK}" stroke-width="2.5"/>' for x, y in partial)
             + f'<circle cx="{snap[0]:.0f}" cy="{snap[1]:.0f}" r="11" fill="none" stroke="{AQUA}" stroke-width="3"/><circle cx="{snap[0]:.0f}" cy="{snap[1]:.0f}" r="4" fill="{AQUA}"/>'
             + extra)
    vb = f"{x0} {y0} 320 190"
    return f'<div class="inset"><div class="it">{title}</div><svg viewBox="{vb}" preserveAspectRatio="xMidYMid slice">{defs()}{basemap(river_name=False)}{inner}</svg></div>'


def page(name, drawer, mapinner, title):
    tabs = "".join(f'<button class="tab-strip__tab" role="tab" aria-selected="{str(t == "Map").lower()}">{t}</button>' for t in ("Campaigns", "Map", "Days", "Numbers", "Follow-ups", "Settings"))
    items = [("Coverage", "layers", False), ("Places", "map-pin", False), ("Goals", "flag", True), ("Saved areas", "shapes", False), ("Reports", "flag", False), ("Map areas", "grid", False)]
    dock = "".join(f'<a class="{"on" if on else ""}">{ic(i, "")}{t}</a>' for t, i, on in items)
    html = f"""<!doctype html>
<html lang="en" data-scheme="light"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1"><title>Cut along a line: {title}</title>
<style>{STYLE}</style></head>
<body style="height:900px;overflow:hidden"><div class="admin-shell">{sidebar()}
<main class="admin-main"><header class="title-band"><div class="title-band__text"><h1 class="title-band__title">Outreach</h1></div></header>
<div class="tab-strip" role="tablist">{tabs}</div>
<div class="ws"><div class="dock">{dock}</div>{drawer}<div class="map" style="position:relative;flex:1;min-width:0;overflow:hidden">{mapinner}</div></div>
</main></div></body></html>
"""
    (HERE / f"{name}.html").write_text(html)


def drawer(extra=""):
    return f"""<div class="drawer"><div class="in"><h2>New goal</h2><p class="lead">An area to cover by a date.</p>
<div class="field">Name<div class="input">Albany Creek north of the river</div></div>
<div class="field">Its area<div class="shape">{ic("pentagon")}<div><b>Drawn on the map</b><small>Being cut along a line</small></div></div></div>{extra}</div>
<div class="dfoot"><button class="btn btn--quiet">Cancel</button><button class="btn btn--primary" disabled>Save goal</button></div></div>"""


ATTR = '<span class="attr" style="position:absolute;right:10px;bottom:8px;font-size:.6rem;color:var(--ink-3);background:rgb(247 244 238/.9);padding:2px 6px;border-radius:6px">© OpenStreetMap contributors · Protomaps</span>'
ZOOM = '<div class="zoom" style="right:12px;top:12px"><span>+</span><span>−</span></div>'


def pointer(x, y):
    x, y = px(x, y)
    return f'<div class="cursor" style="left:{x}px;top:{y}px;width:18px;height:22px"><svg width="18" height="22" viewBox="0 0 18 22"><path d="M1 1 L1 17 L5.5 13 L8.5 20 L11 19 L8 12 L14 12 Z" fill="#fff" stroke="#18233a" stroke-width="1.4" stroke-linejoin="round"/></svg></div>'


SAVED = [("South Pine River", "From Bald Hills to Lawnton · 31 points", True), ("Gympie Rd", "Strathpine to Aspley · 12 points", False), ("Railway line", "Petrie to Bald Hills · 18 points", False)]


def drawing_card(title, extra_svg="", bar=""):
    partial = CLICKS[:3]
    snap = (476, river_y(476))
    inner = (area() + f'<polyline points="{pts(partial)}" stroke="{INK}" stroke-width="3" fill="none"/>'
             f'<line x1="{partial[-1][0]:.0f}" y1="{partial[-1][1]:.0f}" x2="{snap[0]:.0f}" y2="{snap[1]:.0f}" stroke="{INK}" stroke-width="2.5" stroke-dasharray="6 5"/>'
             + "".join(f'<circle cx="{x:.0f}" cy="{y:.0f}" r="5.5" fill="#fff" stroke="{INK}" stroke-width="2.5"/>' for x, y in partial)
             + extra_svg
             + f'<circle cx="{snap[0]:.0f}" cy="{snap[1]:.0f}" r="11" fill="none" stroke="{AQUA}" stroke-width="3"/><circle cx="{snap[0]:.0f}" cy="{snap[1]:.0f}" r="4" fill="{AQUA}"/>')
    return (f'<div class="inset" style="width:{"720px" if bar else "300px"}"><div class="it">{title}</div><div style="position:relative;height:{"250px" if bar else "180px"};overflow:hidden">'
            f'<svg viewBox="{"150 150 690 240" if bar else "330 190 300 180"}" preserveAspectRatio="xMidYMid slice" style="position:absolute;inset:0;width:100%;height:100%">{defs()}{basemap(river_name=False)}{inner}</svg>'
            f'<span class="tag snap" style="left:{"318px" if bar else "86px"};top:{"170px" if bar else "84px"}">Snaps to the river</span>{bar}</div></div>')


SAVED = [("South Pine River", "Bald Hills to Lawnton · 31 points"), ("Gympie Rd", "Strathpine to Aspley · 12 points"), ("Railway line", "Petrie to Bald Hills · 18 points")]
TOP_AT, BOTTOM_AT = (420, 190), (470, 560)


def card_led():
    VB[:] = [100, -60, 1300, 1196]
    svg = map_svg(pieces("top") + cut_line())
    bar = f'<div class="bar" style="left:calc(50% - 170px)">{ic("scissors")}<span class="t">Click the side to keep</span><button class="gbtn">Cancel</button></div>'
    def radio(n, s, on):
        sub = f'<small style="display:block;margin:0;color:var(--ink-3);font-size:var(--text-caption)">{s}</small>' if s else ""
        return f'<div class="radio{" on" if on else ""}"><i></i><div>{n}{sub}</div></div>'
    radios = radio("Draw a new line", "", False) + radio(*SAVED[0], True) + radio(*SAVED[1], False)
    card = f"""<div class="card"><div class="ci"><h3>Cut along a line</h3><p class="cp">Keeps one side of the area.</p>
<div class="step" style="margin-top:12px"><span class="n done">1</span><div><b>The line</b><p>Pick a saved line, or draw one by clicking along it on the map.</p>{radios}</div></div>
<div class="step"><span class="n now">2</span><div><b>The side to keep</b><p>Click it on the map; the other side is hatched.</p></div></div></div>
<div class="cfoot"><button class="btn btn--quiet">Cancel</button><button class="btn btn--primary">{ic("scissors")}Cut the area</button></div></div>"""
    tags = tag("keep big", *TOP_AT, f'{ic("check")}Keep this side') + tag("goes", *BOTTOM_AT, "Goes")
    inner = svg + bar + tags + card + drawing_card("Drawing a new line: a point snaps to the river") + pointer(445, 220) + ATTR
    page("card", drawer(), inner, "a card beside the map")


def bar_led():
    VB[:] = [60, 10, 860, 790]
    svg = map_svg(pieces("top") + cut_line())
    bar = f'<div class="bar">{ic("scissors")}<span class="t">Click the side to keep</span><button class="gbtn">{ic("undo")}Back to the line</button><button class="gbtn">Cancel</button></div>'
    tags = tag("keep big", *TOP_AT, f'{ic("check")}Keep this side') + tag("goes", *BOTTOM_AT, "Goes")
    drawbar = f'<div class="bar" style="top:10px;font-size:var(--text-caption)">{ic("scissors")}<span class="t">Click along the line</span><button class="gbtn">{ic("spline")}Saved lines {ic("chevron-down")}</button><button class="gbtn">{ic("undo")}Undo</button><button class="gbtn">Cancel</button><button class="wbtn">{ic("check")}Finish line</button></div>'
    items = "".join(f'<div class="mi{" on" if i == 0 else ""}">{ic("spline")}<div>{n}<small>{s}</small></div></div>' for i, (n, s) in enumerate(SAVED))
    menu = f'<div class="lmenu" style="left:200px;top:58px;width:280px">{items}</div>'
    inner = svg + bar + tags + drawing_card("Before: drawing, with Saved lines open", bar=drawbar + menu) + pointer(445, 220) + ZOOM + ATTR
    page("bar", drawer(), inner, "everything in the drawing bar")


def piece_chips():
    VB[:] = [60, -40, 860, 790]
    rail = [(120, 10), (300, 60), (420, 95), (560, 80), (760, 20)]
    saved = f'<polyline points="{pts(rail)}" stroke="#7b5ea7" stroke-width="3.5" stroke-dasharray="1 7" stroke-linecap="round" fill="none"/>'
    svg = map_svg(f'<g clip-path="url(#top)"><polygon points="{pts(AREA)}" fill="rgb(42 61 94/.18)"/></g>' + area() + cut_line() + saved)
    bar = f'<div class="bar">{ic("scissors")}<span class="t">Choose the side to keep</span><button class="gbtn">{ic("undo")}Back to the line</button><button class="gbtn">Cancel</button></div>'
    chips = tag("keep big", *TOP_AT, f'{ic("check")}Keep this side') + tag("goes big", *BOTTOM_AT, "Keep this side")
    savedtag = tag("goes", 620, 62, f'{ic("spline")}Railway line', "color:#5d4387")
    lit = f'<polyline points="{pts([p for p in RIVER if 380 < p[0] < 580])}" stroke="{AQUA}" stroke-width="6" stroke-opacity=".45" fill="none"/>'
    note = f'<div style="position:absolute;left:12px;top:12px;width:280px;background:#fff;border-radius:14px;box-shadow:0 2px 10px rgb(24 35 58/.18),0 0 0 1px var(--line);padding:10px 14px;z-index:2;font-size:var(--text-caption);color:var(--ink-2);line-height:1.4"><b style="color:var(--ink)">Saved lines show on the map while you cut,</b> dotted in purple with their names. Click one to cut along it instead of drawing.</div>'
    inner = svg + bar + chips + savedtag + drawing_card("Drawing: the river lights where a point will snap", lit) + note + pointer(445, 230) + ZOOM + ATTR
    page("chips", drawer(), inner, "a choice on each side")


card_led()
bar_led()
piece_chips()
