from pathlib import Path

HERE = Path(__file__).parent

STYLE = """
*{box-sizing:border-box;margin:0;padding:0}
:root{--navy:#2a3d5e;--navy-deep:#22334f;--aqua:#009c8f;--accent:#00776d;--orange:#e7ae74;--oink:#8a5422;--beige:#d5c9b7;
--white:#fff;--sand:#f4efe7;--sand2:#e9e1d4;--ink:#18233a;--ink2:#545e70;--ink3:#626a79;--line:rgb(42 61 94/.12);--land:#f2efe9;--danger:#b4372f}
html,body{width:1440px;height:900px;overflow:hidden;background:var(--white);color:var(--ink);font:400 15px/1.4 Montserrat,-apple-system,system-ui,sans-serif}
.side{position:absolute;left:0;top:0;bottom:0;width:248px;background:var(--navy);color:#fff;padding:20px 16px}
.side b{display:block;font-size:15px;margin-bottom:22px}
.side p{font-size:13px;color:rgb(255 255 255/.76);padding:7px 10px;border-radius:9px}
.side p.on{background:rgb(255 255 255/.12);color:#fff;box-shadow:inset 3px 0 0 var(--orange)}
.work{position:absolute;left:248px;top:0;right:0;bottom:0}
.band{height:66px;padding:16px 28px 0;border-bottom:1px solid var(--line)}
.band h1{font-size:22px;font-weight:700;letter-spacing:-.02em}
.tabs{position:absolute;left:28px;top:66px;display:flex;gap:22px;font-size:13px;font-weight:600;color:var(--ink2)}
.tabs span{padding:10px 0}.tabs .on{color:var(--ink);box-shadow:inset 0 -2px 0 var(--orange)}
.ws{position:absolute;left:0;right:0;top:106px;bottom:0;border-top:1px solid var(--line)}
.dock{position:absolute;left:0;top:0;bottom:0;width:84px;background:var(--white);border-right:1px solid var(--line);padding:8px 6px}
.dock div{font-size:11px;font-weight:600;text-align:center;padding:9px 2px;border-radius:9px;color:var(--ink2);margin-bottom:2px}
.dock div i{display:block;width:20px;height:20px;margin:0 auto 4px;border:1.6px solid var(--ink3);border-radius:6px}
.dock div.on{background:var(--sand);color:var(--ink);box-shadow:inset 3px 0 0 var(--orange)}
.dock div.on i{border-color:var(--ink)}
.dock hr{border:0;border-top:1px solid var(--line);margin:6px 4px}
.drawer{position:absolute;left:84px;top:0;bottom:0;width:340px;background:var(--white);border-right:1px solid var(--line);display:flex;flex-direction:column}
.dbody{flex:1;overflow:hidden;padding:18px 20px}
.dbody h2{font-size:20px;font-weight:700;letter-spacing:-.02em}
.lead{font-size:13px;color:var(--ink2);margin:4px 0 14px}
.dfoot{border-top:1px solid var(--line);padding:12px 20px}
.btn{display:inline-flex;align-items:center;justify-content:center;gap:6px;border-radius:999px;padding:9px 16px;font-size:13px;font-weight:700}
.primary{background:var(--navy);color:#fff}.quiet{background:var(--sand);color:var(--ink)}.block{display:flex;width:100%}
.grp{font-size:11px;font-weight:700;letter-spacing:.06em;text-transform:uppercase;color:var(--ink3);margin:14px 0 4px}
.goal{padding:11px 12px;margin:0 -12px;border-bottom:1px solid var(--line);border-radius:12px}
.goal.on{background:var(--sand);border-color:transparent}
.goal b{font-size:14px;font-weight:600;display:block}
.goal small{display:block;font-size:12px;color:var(--ink2);margin-top:3px;font-variant-numeric:tabular-nums}
.bar{height:6px;border-radius:3px;background:var(--sand2);margin-top:7px;position:relative;overflow:hidden}
.bar span{position:absolute;left:0;top:0;bottom:0;background:var(--accent);border-radius:3px}
.bar.pace::after{content:"";position:absolute;top:-2px;bottom:-2px;width:2px;background:var(--ink)}
.late{color:var(--oink);font-weight:600}
.reached{color:var(--accent);font-weight:600}
.map{position:absolute;left:424px;top:0;right:0;bottom:0;background:var(--land);overflow:hidden}
.map svg{position:absolute;inset:0}
.card{position:absolute;right:68px;top:16px;width:340px;background:#fff;border-radius:14px;box-shadow:0 10px 30px rgb(24 35 58/.18);overflow:hidden}
.cb{padding:16px 18px}
.cb h3{font-size:17px;font-weight:700;letter-spacing:-.015em;display:flex;justify-content:space-between}
.cb h3 em{font-style:normal;color:var(--ink3);font-weight:600;letter-spacing:.1em}
.big{font-size:32px;font-weight:700;letter-spacing:-.02em;font-variant-numeric:tabular-nums;margin-top:8px}
.cf{border-top:1px solid var(--line);padding:10px 18px;display:flex;justify-content:space-between;background:#fff}
.facts{display:grid;grid-template-columns:auto 1fr;gap:4px 14px;font-size:13px;margin-top:10px}
.facts dt{color:var(--ink3)}.facts dd{font-variant-numeric:tabular-nums}
.full{position:absolute;right:16px;top:16px;width:38px;height:38px;border-radius:50%;background:#fff;box-shadow:0 6px 18px rgb(24 35 58/.16)}
.layers{position:absolute;left:16px;top:16px;background:#fff;border-radius:999px;padding:8px 14px;font-size:13px;font-weight:600;box-shadow:0 6px 18px rgb(24 35 58/.16)}
.chip{position:absolute;display:inline-flex;align-items:center;gap:7px;background:#fff;border-radius:999px;padding:6px 12px 6px 7px;font-size:13px;font-weight:600;box-shadow:0 6px 18px rgb(24 35 58/.16);white-space:nowrap}
.ring{width:22px;height:22px;border-radius:50%}
.key{position:absolute;left:16px;bottom:30px;background:#fff;border-radius:12px;padding:10px 12px;font-size:12px;box-shadow:0 6px 18px rgb(24 35 58/.16)}
.key p{display:flex;align-items:center;gap:8px;margin:3px 0}
.sw{width:22px;height:4px;border-radius:2px;display:inline-block}
.attr{position:absolute;right:8px;bottom:4px;font-size:10px;color:var(--ink3)}
.inset{position:absolute;right:16px;bottom:30px;width:470px;height:300px;background:#fff;border-radius:14px;box-shadow:0 14px 40px rgb(24 35 58/.28);overflow:hidden;border:1px solid var(--line)}
.inset .tag{position:absolute;left:0;top:0;right:0;background:var(--navy);color:#fff;font-size:12px;font-weight:700;padding:6px 12px;z-index:3}
.inset .idrawer{position:absolute;left:0;top:28px;bottom:0;width:220px;border-right:1px solid var(--line);padding:10px 12px;font-size:12px;background:#fff;z-index:2}
.inset .imap{position:absolute;left:220px;top:28px;right:0;bottom:0;background:var(--land)}
.inset h4{font-size:14px;font-weight:700;margin-bottom:6px}
.seg{display:flex;background:var(--sand);border-radius:10px;padding:2px;font-size:11px;font-weight:600;margin:4px 0 8px}
.seg span{flex:1;text-align:center;padding:5px 2px;border-radius:8px;color:var(--ink2)}.seg .on{background:#fff;color:var(--ink);box-shadow:0 1px 3px rgb(24 35 58/.14)}
.field{background:var(--sand);border:1px solid rgb(98 106 121/.7);border-radius:10px;padding:5px 8px;font-size:12px;margin:2px 0 6px}
.lbl{font-size:11px;font-weight:600;color:var(--ink2)}
.batch{display:flex;justify-content:space-between;align-items:baseline;border-bottom:1px solid var(--line);padding:6px 0}
.batch b{font-weight:600}.batch small{color:var(--ink3)}
.icard{position:absolute;right:10px;top:10px;width:200px;background:#fff;border-radius:12px;box-shadow:0 8px 22px rgb(24 35 58/.18);padding:10px 12px;font-size:12px}
.icard .btn{padding:6px 10px;font-size:11px}
.drawbar{position:absolute;left:50%;transform:translateX(-50%);top:10px;background:var(--navy);color:#fff;border-radius:999px;padding:5px 10px;font-size:11px;font-weight:600;white-space:nowrap}
"""

FONT = '<link rel="preconnect" href="https://fonts.googleapis.com"><link href="https://fonts.googleapis.com/css2?family=Montserrat:wght@400;600;700&display=swap" rel="stylesheet">'

DOCK_JOBS = ["Coverage", "Places", "Saved areas", "Reports", "Map areas"]


def dock(current, extra):
    jobs = DOCK_JOBS[:1] + extra + DOCK_JOBS[1:]
    items = "".join(f'<div class="{"on" if j == current else ""}"><i></i>{j}</div>' for j in jobs)
    return f'<div class="dock">{items}<hr><div><i></i>Plan a day</div></div>'


def shell(title, dock_html, drawer, map_inner, card, inset):
    return f"""<!doctype html><html lang="en-AU"><head><meta charset="utf-8"><title>{title}</title>{FONT}<style>{STYLE}</style></head><body>
<div class="side"><b>Good Shepherd</b><p>This week</p><p>Calendar</p><p>Church news</p><p>Ministries &amp; groups</p><p class="on">Outreach</p><p>People</p><p>Media</p><p>App styling</p></div>
<div class="work"><div class="band"><h1>Outreach</h1></div>
<div class="tabs"><span>Campaigns</span><span class="on">Map</span><span>Days</span><span>Numbers</span><span>Follow-ups</span><span>Settings</span></div>
<div class="ws">{dock_html}{drawer}<div class="map">{map_inner}<div class="full"></div>{card}<span class="attr">© OpenStreetMap · Protomaps ⓘ</span>{inset}</div></div></div>
</body></html>"""


STREETS = """
<g stroke="#fff" stroke-width="7" fill="none" stroke-linecap="round">
<path d="M-20 120 C 200 140 420 100 1020 150"/><path d="M-20 300 L 1020 330"/><path d="M-20 520 C 300 500 600 560 1020 540"/>
<path d="M140 -20 L 180 820"/><path d="M380 -20 C 360 300 420 500 400 820"/><path d="M640 -20 L 620 820"/><path d="M860 -20 C 880 300 840 600 870 820"/>
<path d="M180 200 L 380 210"/><path d="M400 420 L 620 410"/><path d="M200 640 L 400 660"/><path d="M640 220 L 860 240"/><path d="M620 650 L 860 670"/>
</g>
<path d="M-20 720 C 200 690 330 760 520 730 S 820 690 1020 760" stroke="#bcd6df" stroke-width="22" fill="none"/>
<rect x="690" y="420" width="120" height="90" rx="6" fill="#dfe8d6"/>
<g fill="#626a79" font-size="12" font-family="Montserrat,sans-serif"><text x="210" y="290">Albany Creek Rd</text><text x="660" y="470" fill="#4b6b45">Bunya Park</text><text x="560" y="752" fill="#4d7a8c">South Pine River</text></g>
"""


def area(points, stroke, dash=False, fill="none", width=3):
    d = "M" + " L".join(f"{x} {y}" for x, y in points) + " Z"
    da = ' stroke-dasharray="10 7"' if dash else ""
    return f'<path d="{d}" fill="{fill}" stroke="{stroke}" stroke-width="{width}"{da}/>'


NORTH = [(150, 90), (650, 110), (660, 430), (390, 440), (150, 400)]
BRIDGEMAN = [(660, 120), (980, 140), (990, 520), (660, 520)]

DONE = """<g stroke="#00776d" stroke-width="5" fill="none" stroke-linecap="round">
<path d="M150 125 C 300 132 420 110 640 128"/><path d="M160 300 L 640 314"/><path d="M180 200 L 380 210"/><path d="M380 100 C 372 220 380 330 390 430"/></g>"""
TODO = """<g stroke="#e7ae74" stroke-width="5" fill="none" stroke-linecap="round" stroke-dasharray="2 8">
<path d="M150 100 L 165 400"/><path d="M400 420 L 620 410"/><path d="M640 120 L 630 420"/></g>"""


def ring(share, colour="#00776d"):
    deg = int(share * 360)
    return f'<span class="ring" style="background:conic-gradient({colour} {deg}deg,#e9e1d4 0);-webkit-mask:radial-gradient(circle,transparent 6px,#000 7px);mask:radial-gradient(circle,transparent 6px,#000 7px)"></span>'


def goal_row(name, line, share, current=False, late=False, reached=False, pace=None):
    cls = "late" if late else "reached" if reached else ""
    pace_style = f' style="--p:{pace}"' if pace else ""
    marker = f'<i style="position:absolute;left:{pace}%;top:-2px;bottom:-2px;width:2px;background:#18233a"></i>' if pace else ""
    return f'<div class="goal{" on" if current else ""}"><b>{name}</b><div class="bar"{pace_style}><span style="width:{share}%"></span>{marker}</div><small class="{cls}">{line}</small></div>'


INSET_MAP = """<svg width="250" height="272" viewBox="0 0 250 272"><g stroke="#fff" stroke-width="5" fill="none"><path d="M0 60 L250 70"/><path d="M0 170 L250 160"/><path d="M60 0 L70 272"/><path d="M170 0 L160 272"/></g>
<g stroke="#00776d" stroke-width="4" fill="none" stroke-linecap="round"><path d="M0 60 L250 70"/><path d="M60 0 L66 170"/></g>
<path d="M30 40 C 120 30 210 120 190 220" stroke="#18233a" stroke-width="2" stroke-dasharray="4 4" fill="none"/></svg>"""


def own_jobs():
    drawer = f"""<div class="drawer"><div class="dbody"><h2>Goals</h2><p class="lead">What the church is aiming for, and how it's going. Worked out every 15 minutes.</p>
<p class="grp">Christmas 2026</p>
{goal_row("Albany Creek north", "62% · 3,104 of 5,020 letterboxes · on pace for 30 Nov", 62, current=True, pace=55)}
{goal_row("5,000 tracts handed out", "41% · 2,050 of 5,000 · behind: at this rate 14 Jan, after 24 Dec", 41, late=True, pace=58)}
<p class="grp">General</p>
{goal_row("Bridgeman Downs", "Reached 2 Nov · 2,880 letterboxes", 100, reached=True)}
</div><div class="dfoot"><span class="btn primary block">Add a goal</span></div></div>"""
    mapi = f'<svg width="1016" height="794" viewBox="0 0 1016 794">{STREETS}{area(NORTH, "#18233a", fill="rgb(0 119 109/.06)")}{DONE}{TODO}</svg>'
    mapi += '<div class="layers">Layers</div><div class="key"><p><span class="sw" style="background:#00776d"></span>Done since 1 Oct</p><p><span class="sw" style="background:repeating-linear-gradient(90deg,#e7ae74 0 3px,transparent 3px 8px)"></span>Still to do</p></div>'
    card = """<div class="card"><div class="cb"><h3>Albany Creek north <em>⋯</em></h3><p class="lead" style="margin:2px 0 0">Christmas 2026 · every letterbox, from 1 Oct</p>
<div class="big">62%</div><div class="bar"><span style="width:62%"></span><i style="position:absolute;left:55%;top:-2px;bottom:-2px;width:2px;background:#18233a"></i></div>
<dl class="facts"><dt>Done</dt><dd>3,104 of 5,020 letterboxes</dd><dt>Target</dt><dd>24 Dec · on pace for 30 Nov</dd><dt>Regions</dt><dd>Albany Creek, Bridgeman Downs</dd></dl></div>
<div class="cf"><span class="btn quiet">Close</span><span class="btn quiet">Edit the goal</span></div></div>"""
    inset = f"""<div class="inset"><div class="tag">Old maps job · entering a pile</div><div class="idrawer"><h4>Old maps</h4>
<div class="batch"><span><b>Mar 2025</b> Albany Creek</span><small>412</small></div><div class="batch"><span><b>Nov 2024</b> Carols</span><small>1,206</small></div><div class="batch"><span><b>Aug 2024</b> General</span><small>388</small></div>
<p style="margin-top:10px"><span class="btn primary" style="padding:6px 10px;font-size:11px">Enter an old map</span></p></div>
<div class="imap">{INSET_MAP}<div class="icard"><b>An old map</b><p class="lbl" style="margin-top:6px">Campaign</p><div class="field">General</div><p class="lbl">Month</p><div class="field">April 2025</div><p style="color:#545e70">0 street sides · click or brush streets</p></div></div></div>"""
    return shell("Each its own job", dock("Goals", ["Goals", "Old maps"]), drawer, mapi, card, inset)


def paper_tray():
    drawer = f"""<div class="drawer"><div class="dbody"><h2>Goals</h2><p class="lead">Every active goal is outlined on the map, with its ring along the top.</p>
<div class="goal on" style="display:flex;gap:10px;align-items:center">{ring(.62)}<span><b>Albany Creek north</b><small>Christmas 2026 · on pace for 30 Nov</small></span></div>
<div class="goal" style="display:flex;gap:10px;align-items:center">{ring(.41, "#8a5422")}<span><b>5,000 tracts handed out</b><small class="late">Christmas 2026 · behind: 14 Jan at this rate</small></span></div>
<div class="goal" style="display:flex;gap:10px;align-items:center">{ring(1)}<span><b>Bridgeman Downs</b><small class="reached">General · reached 2 Nov</small></span></div>
</div><div class="dfoot"><span class="btn primary block">Add a goal</span></div></div>"""
    mapi = f'<svg width="1016" height="794" viewBox="0 0 1016 794">{STREETS}{area(NORTH, "#00776d")}{area(BRIDGEMAN, "#00776d", dash=True)}</svg><div class="layers">Layers</div>'
    mapi += f'<span class="chip" style="left:110px;top:16px">{ring(.62)}Albany Creek north 62%</span><span class="chip" style="left:330px;top:16px">{ring(.41, "#8a5422")}5,000 tracts 41%</span><span class="chip" style="left:500px;top:16px">{ring(1)}Bridgeman Downs ✓</span>'
    card = ""
    inset = f"""<div class="inset"><div class="tag">Coverage · Change what's done</div><div class="idrawer"><h4>Coverage</h4><div class="seg"><span>Mark not done</span><span class="on">Done in a month</span></div>
<p class="lbl">Old maps entered</p><div class="batch"><span><b>Mar 2025</b> Albany Creek</span><small>412</small></div><div class="batch"><span><b>Nov 2024</b> Carols</span><small>1,206</small></div></div>
<div class="imap">{INSET_MAP}<div class="drawbar">Brush along streets · Finish</div><div class="icard" style="top:40px"><b>March 2025 · General</b><p style="margin:4px 0 8px;color:#545e70">38 street sides · 412 letterboxes</p><span class="btn primary">Save and start the next map</span></div></div></div>"""
    return shell("Goal rings on the map", dock("Goals", ["Goals"]), drawer, mapi, card, inset)


def coverage_mode():
    drawer = f"""<div class="drawer"><div class="dbody"><h2>Goals</h2><p class="lead">What the church is aiming for. Choose one to see its area and what's left.</p>
{goal_row("Albany Creek north", "3,104 of 5,020 letterboxes · on pace for 30 Nov", 62, current=True)}
{goal_row("5,000 tracts handed out", "2,050 of 5,000 · behind: 14 Jan at this rate", 41, late=True)}
<p class="grp">Reached</p><div class="goal"><b>Bridgeman Downs</b><small class="reached">Reached 2 Nov</small></div>
</div><div class="dfoot"><span class="btn primary block">Add a goal</span></div></div>"""
    mapi = f'<svg width="1016" height="794" viewBox="0 0 1016 794">{STREETS}{area(NORTH, "#18233a", dash=True)}{DONE}</svg><div class="layers">Layers</div>'
    card = """<div class="card"><div class="cb"><h3>Albany Creek north <em>⋯</em></h3><p class="lead" style="margin:2px 0 8px">Christmas 2026 · from 1 Oct · by 24 Dec</p>
<div class="bar" style="height:10px;border-radius:5px"><span style="width:62%"></span></div><p style="font-size:14px;margin-top:8px"><b>62%</b> · 3,104 of 5,020 letterboxes</p><p class="lead" style="margin:2px 0 0">On pace for 30 Nov, before the target.</p></div>
<div class="cf"><span class="btn quiet">Close</span><span class="btn quiet">Edit</span></div></div>"""
    inset = f"""<div class="inset"><div class="tag">Coverage · Mark done in a month</div><div class="idrawer"><h4>Coverage</h4><div class="seg"><span>Look</span><span>Not done</span><span class="on">Done in a month</span></div>
<p class="lbl">Campaign</p><div class="field">General</div><p class="lbl">Month</p><div class="field">March 2025</div>
<p class="lbl" style="margin-top:6px">Entered</p><div class="batch"><span><b>Mar 2025</b> General</span><small>412 ⋯</small></div><div class="batch"><span><b>Nov 2024</b> Carols</span><small>1,206 ⋯</small></div></div>
<div class="imap">{INSET_MAP}<div class="icard"><b>38 street sides · 412 letterboxes</b><p style="margin:4px 0 8px;color:#545e70">Done in March 2025, General</p><span class="btn primary">Mark as done</span></div></div></div>"""
    return shell("Goals as a list", dock("Goals", ["Goals"]), drawer, mapi, card, inset)


for name, make in [("own-jobs", own_jobs), ("paper-tray", paper_tray), ("coverage-mode", coverage_mode)]:
    (HERE / f"{name}.html").write_text(make())
