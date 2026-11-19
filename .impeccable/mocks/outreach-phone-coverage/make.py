import pathlib
import random

HERE = pathlib.Path(__file__).parent
K = dict(page="#ffffff", ink="#18233a", ink2="#545e70", ink3="#626a79", navy="#2a3d5e", beige="#d5c9b7", sand="#f4efe7",
         sand2="#e9e1d4", aqua="#00776d", live="#008176", orange="#e7ae74", oink="#8a5422", line="rgba(42,61,94,.12)",
         land="#efece6", park="#dfe8d6", road="#ffffff", water="#cfe0ec")

CHEV = '<svg viewBox="0 0 24 24" width="16" height="16" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round"><path d="m9 18 6-6-6-6"/></svg>'
BACK = '<svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round"><path d="m15 18-6-6 6-6"/></svg>'
FLAG = '<svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M4 22V4c4-2 8 2 12 0v10c-4 2-8-2-12 0"/></svg>'
MAPI = '<svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m3 6 6-3 6 3 6-3v15l-6 3-6-3-6 3z"/><path d="M9 3v15M15 6v15"/></svg>'
FEET = '<svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round"><path d="M4 16v-2.4C4 11.5 3 10.5 3 8c0-2.7 1.5-6 4.5-6C9.4 2 10 3.8 10 5.5c0 3.1-2 5.7-2 8.7V16a2 2 0 1 1-4 0"/><path d="M20 20v-2.4c0-2.1 1-3.1 1-5.6 0-2.7-1.5-6-4.5-6C14.6 6 14 7.8 14 9.5c0 3.1 2 5.7 2 8.7V20a2 2 0 1 0 4 0"/></svg>'


def streets(seed, w, h):
    rnd = random.Random(seed)
    lines = []
    for y in range(18, h, 34):
        x = 0
        while x < w:
            length = rnd.randint(40, 110)
            lines.append((x, y + rnd.randint(-4, 4), x + length, y + rnd.randint(-4, 4)))
            x += length + rnd.randint(0, 14)
    for x in range(26, w, 52):
        y = 0
        while y < h:
            length = rnd.randint(30, 80)
            lines.append((x + rnd.randint(-5, 5), y, x + rnd.randint(-5, 5), y + length))
            y += length + rnd.randint(4, 30)
    return lines


def inside(x, y, poly):
    hit = False
    for i in range(len(poly)):
        (x1, y1), (x2, y2) = poly[i], poly[i - 1]
        if (y1 > y) != (y2 > y) and x < (x2 - x1) * (y - y1) / (y2 - y1) + x1:
            hit = not hit
    return hit


def map_svg(w, h, seed=7, look="ramp", goal=None, focus=False, you=True):
    rnd = random.Random(seed + 1)
    out = [f'<svg viewBox="0 0 {w} {h}" width="{w}" height="{h}" style="display:block">',
           f'<rect width="{w}" height="{h}" fill="{K["land"]}"/>',
           f'<path d="M{w*.62},0 C{w*.7},{h*.3} {w*.55},{h*.55} {w*.78},{h}" stroke="{K["water"]}" stroke-width="16" fill="none"/>',
           f'<rect x="{w*.08}" y="{h*.62}" width="{w*.18}" height="{h*.2}" rx="6" fill="{K["park"]}"/>']
    for x1, y1, x2, y2 in streets(seed, w, h):
        out.append(f'<line x1="{x1}" y1="{y1}" x2="{x2}" y2="{y2}" stroke="{K["road"]}" stroke-width="6" stroke-linecap="round"/>')
        mx, my = (x1 + x2) / 2, (y1 + y2) / 2
        in_goal = goal is not None and inside(mx, my, goal)
        age = rnd.random()
        done = age < (0.62 if in_goal else 0.38)
        if focus and goal is not None and not in_goal:
            continue
        if look == "ramp" and done:
            opacity = 1 - age * 1.3
            out.append(f'<line x1="{x1}" y1="{y1}" x2="{x2}" y2="{y2}" stroke="{K["aqua"]}" stroke-opacity="{max(opacity, .22):.2f}" stroke-width="3.2" stroke-linecap="round"/>')
        if look == "open" and not done:
            out.append(f'<line x1="{x1}" y1="{y1}" x2="{x2}" y2="{y2}" stroke="{K["navy"]}" stroke-width="2.6" stroke-linecap="round"/>')
        if look == "open" and done:
            out.append(f'<line x1="{x1}" y1="{y1}" x2="{x2}" y2="{y2}" stroke="{K["ink3"]}" stroke-opacity=".35" stroke-width="2.6" stroke-linecap="round"/>')
        if focus and in_goal and not done:
            out.append(f'<line x1="{x1}" y1="{y1}" x2="{x2}" y2="{y2}" stroke="{K["oink"]}" stroke-width="2.6" stroke-dasharray="1 5" stroke-linecap="round"/>')
    if goal is not None:
        pts = " ".join(f"{x},{y}" for x, y in goal)
        out.append(f'<polygon points="{pts}" fill="{K["navy"]}" fill-opacity="{.06 if focus else .03}" stroke="{K["navy"]}" stroke-width="2" stroke-dasharray="7 5"/>')
    if you:
        out.append(f'<circle cx="{w*.38}" cy="{h*.52}" r="11" fill="{K["orange"]}" fill-opacity=".25"/><circle cx="{w*.38}" cy="{h*.52}" r="6" fill="{K["orange"]}" stroke="#fff" stroke-width="2"/>')
    out.append("</svg>")
    return "".join(out)


def poly(w, h):
    return [(w * .2, h * .12), (w * .7, h * .08), (w * .82, h * .5), (w * .6, h * .9), (w * .18, h * .78)]


def bar(share, colour=None):
    return f'<div class="bar"><span style="width:{share}%;background:{colour or K["aqua"]}"></span></div>'


def ring(share, size=64):
    r = size / 2 - 5
    c = 2 * 3.14159 * r
    return (f'<svg width="{size}" height="{size}" viewBox="0 0 {size} {size}" class="ring"><circle cx="{size/2}" cy="{size/2}" r="{r}" stroke="{K["sand2"]}" stroke-width="7" fill="none"/>'
            f'<circle cx="{size/2}" cy="{size/2}" r="{r}" stroke="{K["aqua"]}" stroke-width="7" fill="none" stroke-dasharray="{c*share/100:.1f} {c:.1f}" transform="rotate(-90 {size/2} {size/2})" stroke-linecap="round"/>'
            f'<text x="50%" y="54%" text-anchor="middle" dominant-baseline="middle" font-size="15" font-weight="700" fill="{K["ink"]}">{share}%</text></svg>')


def row(icon, title, sub):
    return f'<div class="row"><span class="ico">{icon}</span><span class="rt"><b>{title}</b><span>{sub}</span></span>{CHEV}</div>'


def mast(title, note, back="More"):
    return f'<div class="mast"><p class="back">{BACK} {back}</p><p class="mt">{title}</p><p class="mn">{note}</p></div>'


def topbar(title, back="Outreach"):
    return f'<div class="topbar"><span class="tb-back">{BACK} {back}</span><b>{title}</b><span></span></div>'


def start_box():
    return '<div class="ask ghost"><p class="askt">Start outreach</p><p class="askb">The Walking station\'s start section sits here.</p><div class="btn">Plan my walk</div></div>'


def links():
    return f'<div class="rows">{row(MAPI, "See what\'s been done", "Streets done lately and what\'s open")}{row(FEET, "My outreach", "Your walks and your totals")}</div>'


def phone(body, caption, tabs=True):
    t = '<div class="tabs"><span>Home</span><span>Sermons</span><span>Calendar</span><span>Ministries</span><span class="on">More</span></div>' if tabs else ""
    return f'<figure class="phone"><div class="screen">{body}</div>{t}<figcaption>{caption}</figcaption></figure>'


CSS = f'''*{{box-sizing:border-box;margin:0}}body{{font-family:Montserrat,-apple-system,system-ui,sans-serif;background:#e9e4da;padding:22px 18px;display:flex;gap:26px;justify-content:center;color:{K["ink"]};width:1240px;height:860px;overflow:hidden}}
.phone{{width:375px;height:800px;border-radius:36px;overflow:hidden;position:relative;background:{K["page"]};box-shadow:0 10px 30px rgba(0,0,0,.16);display:flex;flex-direction:column}}
.screen{{flex:1;overflow:hidden;display:flex;flex-direction:column;position:relative}}
figcaption{{position:absolute;bottom:-1px;left:0;right:0;text-align:center;font-size:11px;color:{K["ink3"]};padding:0 0 6px;display:none}}
.mast{{background:{K["navy"]};padding:50px 20px 20px;color:#fff;flex:none}}.back{{font-size:15px;display:flex;align-items:center;gap:2px;margin-bottom:10px}}.mt{{font-size:34px;font-weight:700;letter-spacing:-.6px}}.mn{{font-size:14px;font-weight:600;margin-top:5px;color:{K["beige"]};line-height:1.35}}
.topbar{{background:{K["navy"]};color:#fff;padding:50px 14px 12px;display:grid;grid-template-columns:1fr auto 1fr;align-items:center;font-size:16px;flex:none}}.tb-back{{display:flex;align-items:center;gap:2px;font-size:15px}}
.body{{padding:20px;display:flex;flex-direction:column;gap:22px}}
.ask{{border-radius:16px;padding:16px;background:{K["sand"]}}}.ask.ghost{{opacity:.45}}.askt{{font-size:18px;font-weight:700}}.askb{{font-size:13px;color:{K["ink2"]};margin:6px 0 12px}}.btn{{border-radius:14px;padding:13px;text-align:center;font-weight:700;font-size:15px;background:{K["navy"]};color:#fff}}
.rows{{border-top:1px solid {K["line"]}}}.row{{display:flex;gap:12px;align-items:center;padding:11px 0;border-bottom:1px solid {K["line"]};color:{K["ink3"]}}}.ico{{width:34px;height:34px;border-radius:10px;display:grid;place-items:center;background:{K["sand"]};color:{K["navy"]};flex:none}}.rt{{flex:1;display:flex;flex-direction:column;font-size:13px;gap:2px;color:{K["ink2"]}}}.rt b{{font-size:15px;color:{K["ink"]};font-weight:600}}
.h2{{font-size:20px;font-weight:700;letter-spacing:-.3px}}.lead{{font-size:13px;color:{K["ink2"]};margin-top:3px}}
.bar{{height:8px;border-radius:99px;background:{K["sand2"]};overflow:hidden}}.bar span{{display:block;height:100%;border-radius:99px}}
.cap{{font-size:13px;color:{K["ink2"]};font-variant-numeric:tabular-nums}}.cap b{{color:{K["ink"]}}}.link{{font-size:14px;font-weight:600;color:{K["aqua"]}}}
.goal{{background:{K["sand"]};border-radius:14px;padding:16px;display:flex;flex-direction:column;gap:10px}}.goal .gt{{font-size:17px;font-weight:700}}.kick{{font-size:11px;font-weight:700;letter-spacing:.06em;text-transform:uppercase;color:{K["ink3"]}}}
.big{{font-size:28px;font-weight:700;letter-spacing:-.5px;font-variant-numeric:tabular-nums}}
.chips{{display:flex;gap:6px;flex-wrap:wrap}}.chip{{font-size:13px;font-weight:600;padding:7px 12px;border-radius:99px;background:{K["sand"]};color:{K["ink"]}}}.chip.on{{background:{K["navy"]};color:#fff}}
.seg{{display:flex;background:{K["sand"]};border-radius:12px;padding:3px;font-size:13px;font-weight:600}}.seg span{{flex:1;text-align:center;padding:7px 4px;border-radius:9px;color:{K["ink2"]}}}.seg .on{{background:#fff;color:{K["ink"]};box-shadow:0 1px 3px rgba(0,0,0,.12)}}
.tiles{{display:grid;grid-template-columns:1fr 1fr 1fr;gap:8px}}.tile{{background:{K["sand"]};border-radius:12px;padding:10px}}.tile b{{display:block;font-size:20px;font-variant-numeric:tabular-nums}}.tile span{{font-size:11.5px;color:{K["ink2"]};line-height:1.25;display:block;margin-top:2px}}
.key{{display:flex;gap:14px;font-size:12px;color:{K["ink2"]};align-items:center;flex-wrap:wrap}}.ramp{{width:70px;height:6px;border-radius:9px;background:linear-gradient(90deg,{K["aqua"]},{K["land"]})}}.sw{{display:inline-block;width:18px;height:4px;border-radius:4px;vertical-align:middle;margin-right:5px}}
.attr{{font-size:9px;color:{K["ink3"]};text-align:right;padding:2px 6px}}
.grow{{display:flex;gap:12px;align-items:center;padding:11px 0;border-bottom:1px solid {K["line"]}}}.grow .gtx{{flex:1;display:flex;flex-direction:column;gap:5px}}.grow b{{font-size:15px;font-weight:600}}
.mapwrap{{position:relative;flex:none}}.mapchips{{position:absolute;top:10px;left:10px;right:10px;display:flex;gap:6px}}.mapchips .chip{{box-shadow:0 2px 8px rgba(0,0,0,.15);background:#fff}}.mapchips .chip.on{{background:{K["navy"]}}}
.sheet{{position:absolute;left:0;right:0;bottom:0;background:#fff;border-radius:22px 22px 0 0;box-shadow:0 -6px 24px rgba(0,0,0,.14);padding:8px 20px 18px;display:flex;flex-direction:column;gap:12px}}.grip{{width:40px;height:5px;border-radius:9px;background:{K["sand2"]};margin:0 auto 4px}}
.tabs{{display:flex;justify-content:space-around;font-size:10.5px;font-weight:600;padding:10px 0 24px;border-top:1px solid {K["line"]};color:{K["ink2"]};background:#fff;flex:none}}.tabs .on{{color:{K["aqua"]}}}
.mini{{border-radius:12px;overflow:hidden;flex:none}}.ring{{flex:none}}
.fold{{display:flex;justify-content:space-between;align-items:center;font-size:14px;font-weight:600;color:{K["aqua"]};padding-top:2px}}'''


def page(phones):
    return f'<!doctype html><html><head><meta charset="utf-8"><meta name="viewport" content="width=1240"><link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Montserrat:wght@400;600;700&display=swap"><style>{CSS}</style></head><body>{"".join(phones)}</body></html>'


def key(look):
    if look == "open":
        return f'<div class="key"><span><i class="sw" style="background:{K["navy"]}"></i>Open</span><span><i class="sw" style="background:{K["ink3"]};opacity:.4"></i>Done lately</span></div>'
    return f'<div class="key"><span class="ramp"></span><span>Done this week → open again</span></div>'


def goal_led():
    w, h = 335, 150
    p1 = mast("Outreach", "Letterboxing with the church, at your own pace") + f'''<div class="body">{start_box()}
<div class="goal"><span class="kick">Goal · Carols 2026</span><span class="gt">Albany Creek before Christmas</span>{bar(62)}
<span class="cap"><b>62%</b> of 4,180 letterboxes · on pace for 14 December</span><div class="fold"><span>2 more goals</span>{CHEV}</div></div>{links()}</div>'''
    goal = poly(w, h)
    p2 = mast("What's been done", "Carols 2026 and General · updated 10 minutes ago", "Outreach") + f'''<div class="body" style="gap:16px">
<div class="chips"><span class="chip on">Carols 2026</span><span class="chip on">General</span></div>
<div><p class="h2">Albany Creek before Christmas</p><p class="lead">62% of 4,180 letterboxes · on pace for 14 December</p></div>
<div class="mini">{map_svg(w, h, 11, "ramp", goal, you=False)}</div>{key("ramp")}{bar(62)}
<div><p class="h2">2,000 letterboxes of tracts</p><p class="lead">1,240 handed out since 1 November · by 31 December</p></div>{bar(62, K["navy"])}
<div><p class="h2">Around you</p><p class="lead">38% of the streets in view done lately</p></div></div>'''
    big = poly(375, 420)
    p3 = topbar("Goal") + f'''<div class="mapwrap">{map_svg(375, 420, 11, "ramp", big, focus=True)}<div class="attr">© OpenStreetMap</div></div>
<div class="body" style="gap:12px"><div class="big">62% <span style="font-size:15px;font-weight:600;color:{K["ink2"]}">done since 1 November</span></div>{bar(62)}
<span class="cap">2,590 of 4,180 letterboxes · on pace for 14 December · <b>1,590 to go</b>, dotted on the map</span>
<div class="btn">Walk from here</div></div>'''
    return page([phone(p1, "Outreach"), phone(p2, "See what's been done"), phone(p3, "A goal")])


def tally():
    p1 = mast("Outreach", "Letterboxing with the church, at your own pace") + f'''<div class="body">{start_box()}
<div><p class="h2">Goals</p></div><div class="grow" style="border-top:1px solid {K["line"]};padding-top:12px">{ring(62)}<span class="gtx"><b>Albany Creek before Christmas</b><span class="cap">Carols 2026 · on pace for 14 December</span></span>{CHEV}</div>
<div class="fold" style="margin-top:-12px"><span>All 3 goals</span>{CHEV}</div>{links()}</div>'''
    goal = poly(375, 300)
    p2 = mast("What's been done", "Updated 10 minutes ago", "Outreach") + f'''<div style="padding:14px 20px 10px"><div class="seg"><span class="on">Carols 2026</span><span>General</span><span>Both</span></div></div>
<div class="mapwrap">{map_svg(375, 300, 5, "open", goal)}<div class="attr">© OpenStreetMap</div></div>
<div class="body" style="gap:14px;padding-top:12px">{key("open")}<div class="tiles"><div class="tile"><b>412</b><span>letterboxes this week</span></div><div class="tile"><b>38%</b><span>of the streets in view done</span></div><div class="tile"><b>2,030</b><span>letterboxes open in view</span></div></div>
<div class="grow" style="border-top:1px solid {K["line"]}">{ring(62, 48)}<span class="gtx"><b>Albany Creek before Christmas</b><span class="cap">on pace for 14 December</span></span>{CHEV}</div></div>'''
    p3 = mast("What's been done", "Updated 10 minutes ago", "Outreach") + f'''<div style="padding:14px 20px 10px"><div class="seg"><span class="on">Carols 2026</span><span>General</span><span>Both</span></div></div>
<div class="mapwrap">{map_svg(375, 300, 5, "open", goal, focus=True)}<div class="attr">© OpenStreetMap</div></div>
<div class="body" style="gap:12px;padding-top:12px"><div class="grow" style="border-bottom:0;padding:0">{ring(62, 56)}<span class="gtx"><b>Albany Creek before Christmas</b><span class="cap">2,590 of 4,180 letterboxes since 1 November · on pace for 14 December</span></span></div>
<div class="btn">Walk from here</div><div class="fold"><span>Back to every goal</span></div></div>'''
    return page([phone(p1, "Outreach"), phone(p2, "See what's been done"), phone(p3, "A goal")])


def sheet():
    goal = poly(335, 120)
    p1 = mast("Outreach", "Letterboxing with the church, at your own pace") + f'''<div class="body">{start_box()}
<div class="goal" style="padding:0;overflow:hidden;gap:0"><div>{map_svg(335, 120, 3, "ramp", goal, you=False)}</div><div style="padding:14px 16px;display:flex;flex-direction:column;gap:8px"><span class="gt">Albany Creek before Christmas</span>{bar(62)}<span class="cap"><b>62%</b> · on pace for 14 December</span></div></div>
<div class="fold" style="margin-top:-10px"><span>2 more goals</span>{CHEV}</div>{links()}</div>'''
    big = poly(375, 560)
    p2 = topbar("What's been done") + f'''<div class="mapwrap">{map_svg(375, 700, 3, "ramp", big)}<div class="mapchips"><span class="chip on">Carols 2026</span><span class="chip on">General</span></div></div>
<div class="sheet"><div class="grip"></div><div><p class="big">1,240 <span style="font-size:15px;font-weight:600;color:{K["ink2"]}">letterboxes this month</span></p><p class="cap">38% of the streets in view done lately · updated 10 minutes ago</p></div>{key("ramp")}
<div class="grow" style="border-top:1px solid {K["line"]}"><span class="gtx"><b>Albany Creek before Christmas</b>{bar(62)}<span class="cap">62% · on pace for 14 December</span></span>{CHEV}</div></div>'''
    p3 = topbar("What's been done") + f'''<div class="mapwrap">{map_svg(375, 700, 3, "ramp", big, focus=True)}<div class="mapchips"><span class="chip on">Carols 2026</span><span class="chip on">General</span></div></div>
<div class="sheet"><div class="grip"></div><span class="link">‹ Every goal</span><div><p class="h2">Albany Creek before Christmas</p><p class="cap">2,590 of 4,180 letterboxes since 1 November</p></div>{bar(62)}<span class="cap"><b>62%</b> · on pace for 14 December · 1,590 to go, dotted</span><div class="btn">Walk from here</div></div>'''
    return page([phone(p1, "Outreach"), phone(p2, "See what's been done", tabs=False), phone(p3, "A goal", tabs=False)])


(HERE / "goal-led.html").write_text(goal_led())
(HERE / "tally.html").write_text(tally())
(HERE / "sheet.html").write_text(sheet())
