import base64
import re
from pathlib import Path

HERE = Path(__file__).parent
MOCKS = HERE.parent
ROOT = MOCKS.parent.parent


def _css(path):
    text = path.read_text()

    def embed(m):
        target = (path.parent / m.group(1)).resolve()
        if not target.exists():
            return m.group(0)
        kind = {"woff2": "font/woff2", "svg": "image/svg+xml"}.get(target.suffix[1:], "application/octet-stream")
        return 'url("data:' + kind + ';base64,' + base64.b64encode(target.read_bytes()).decode() + '")'

    text = re.sub(r'url\("(\.\./(?:fonts|img)/[^"]+)"\)', embed, text)
    return re.sub(r'@import url\("([^"]+)"\);', lambda m: _css((path.parent / m.group(1)).resolve()), text)


SKETCH_CSS = """
html,body{width:1440px;height:900px;overflow:hidden}
body.sk-board{background:var(--sand-strong);padding:18px 30px 0}
.sk-board__head{display:flex;align-items:baseline;gap:18px;margin:0 0 14px 6px}
.sk-board__head h1{font-size:1.25rem;font-weight:700;letter-spacing:-.02em;color:var(--ink)}
.sk-board__head p{font-size:var(--text-caption);color:var(--ink-2)}
.sk-row{display:flex;gap:16px;justify-content:center}
.sk-slot{width:258px}
.sk-slot figcaption{margin-top:12px;font-size:var(--text-caption);font-weight:600;color:var(--ink-2);text-align:center;line-height:1.3}
.sk-mini{position:relative;width:390px;height:844px;overflow:hidden;border-radius:40px;background:var(--page);transform:scale(.66);transform-origin:top left;box-shadow:0 0 0 12px var(--device-bezel,#000);--sat:47px;margin-bottom:-287px}
.sk-mini .page-scroll{position:absolute;inset:0;overflow:hidden}
.sk-mini .section{padding:0 var(--gutter)}
.sk-mini .sk-tabbar{position:absolute}
.sk-mini--light-status .sk-status{color:var(--ink)}
.sk-cap{font-size:var(--text-caption);color:var(--ink-2);line-height:1.35}
.sk-micro{font-size:var(--text-micro);font-weight:600;letter-spacing:.08em;text-transform:uppercase;color:var(--ink-3)}
.sk-stack{display:grid;gap:var(--space-md)}
.sk-foot{position:absolute;left:0;right:0;bottom:0;padding:12px var(--gutter) 30px;background:var(--bar);border-top:1px solid var(--line);backdrop-filter:blur(20px);display:grid;gap:10px}
.sk-dim{position:absolute;inset:0;z-index:40;background:rgb(8 12 22 / .38)}
.sk-sheet{position:absolute;z-index:41;left:0;right:0;bottom:0;background:var(--surface);border-radius:22px 22px 0 0;padding:10px var(--gutter) 30px;display:grid;gap:12px}
.sk-sheet .sheet__grabber{margin:0 auto 2px}
.sk-sheet h2{font-size:var(--text-title-lg);font-weight:700;letter-spacing:-.02em;color:var(--ink)}
.sk-btnrow{display:flex;justify-content:space-between;gap:10px}
.sk-btnrow .btn{flex:1}
.sk-map{position:relative;overflow:hidden;background:var(--map-land)}
.sk-map svg{position:absolute;inset:0;width:100%;height:100%}
.sk-attrib{font-size:.55rem;color:var(--ink-3);padding:4px var(--gutter) 0}
.sk-chips{display:flex;flex-wrap:wrap;gap:8px}
.sk-chips .filter-chip{height:40px;padding:0 14px;font-size:var(--text-label)}
.sk-follow{position:absolute;right:12px;bottom:12px}

.sk-now{background:var(--masthead);color:var(--on-masthead);padding:calc(var(--sat) + 10px) var(--gutter) 16px}
.sk-now__top{display:flex;justify-content:space-between;align-items:center;gap:10px;font-size:var(--text-caption);font-weight:600;color:var(--masthead-note)}
.sk-now h2{margin:12px 0 2px;font-size:var(--text-headline);font-weight:700;letter-spacing:-.02em;line-height:1.08}
.sk-now__side{font-size:var(--text-label);font-weight:600;color:var(--masthead-note)}
.sk-now--quiet{background:var(--sand);color:var(--ink)}
.sk-now--quiet .sk-now__top,.sk-now--quiet .sk-now__side{color:var(--ink-2)}
.sk-pill{display:inline-flex;align-items:center;gap:6px;height:30px;padding:0 12px;border-radius:999px;background:var(--masthead-chip);color:var(--on-masthead);font-size:var(--text-caption);font-weight:600}
.sk-pill--off{background:var(--on-masthead);color:var(--masthead)}
.sk-switchline{display:flex;align-items:center;justify-content:space-between;gap:12px;margin-top:12px;padding-top:12px;border-top:1px solid var(--masthead-chip)}
.sk-switchline b{font-size:var(--text-label);font-weight:600}
.sk-switchline span{display:block;font-size:var(--text-caption);color:var(--masthead-note);font-weight:400}
.sk-walkfoot{position:absolute;left:0;right:0;bottom:0;padding:12px var(--gutter) 30px;background:var(--page);border-top:1px solid var(--line);display:grid;gap:10px}
.sk-walkfoot__bar{display:grid;grid-template-columns:1fr auto 1fr;align-items:center}
.sk-walkfoot__bar .btn--link{border:0;background:none;color:var(--accent);font-weight:600;font-size:var(--text-label);display:inline-flex;gap:6px;align-items:center}
.sk-two{display:grid;grid-template-columns:1fr 1fr;gap:8px}
.sk-two .btn{height:52px;border-radius:var(--radius-card);font-size:var(--text-label)}
.sk-figline{display:flex;justify-content:space-between;font-size:var(--text-caption);color:var(--ink-2);font-variant-numeric:tabular-nums}
.sk-menu{position:absolute;right:16px;bottom:118px;width:270px;background:var(--surface);border-radius:var(--radius-field);box-shadow:var(--pop, 0 12px 32px rgb(0 0 0 / .2));padding:6px}
.sk-menu div{display:flex;align-items:center;gap:10px;min-height:44px;padding:8px;border-radius:var(--radius-inner);font-size:var(--text-row);font-weight:600;color:var(--ink)}
.sk-menu div small{display:block;font-weight:400;font-size:var(--text-caption);color:var(--ink-2)}
.sk-menu div.on{background:var(--selected-fill)}

.sk-lock{background:radial-gradient(120% 70% at 30% 20%,#3a4a63 0%,#1b2333 55%,#121824 100%);color:#fff}
.sk-lock .sk-status{color:#fff}
.sk-clock{text-align:center;padding-top:70px}
.sk-clock p{font-size:17px;font-weight:600;opacity:.9}
.sk-clock h1{font-size:84px;font-weight:600;letter-spacing:-.02em;line-height:1;margin-top:2px}
.sk-la{margin:30px 12px 0;border-radius:22px;background:#2a3d5e;padding:14px 14px 12px;color:#fff}
.sk-la__top{display:flex;justify-content:space-between;font-size:12.5px;font-weight:600;color:#d5c9b7}
.sk-la__street{font-size:21px;font-weight:700;letter-spacing:-.02em;margin-top:6px}
.sk-la__side{font-size:13.5px;color:rgb(255 255 255 / .78);margin-top:2px}
.sk-la__btns{display:flex;gap:6px;margin-top:12px}
.sk-la__btn{flex:1;display:grid;justify-items:center;gap:4px;padding:8px 2px 7px;border-radius:14px;background:rgb(255 255 255 / .12);font-size:10.5px;font-weight:600;text-align:center;line-height:1.15}
.sk-la__btn--on{background:#fff;color:#2a3d5e}
.sk-la__btn b{font-size:16px;font-weight:700}
.sk-la__label{font-size:10.5px;font-weight:600;letter-spacing:.08em;text-transform:uppercase;color:#9ca2b1;margin:22px 0 7px 22px}
.sk-island{margin:0 10px;border-radius:40px;background:#000;padding:14px 18px;color:#fff}
.sk-island .sk-la__btns{margin-top:10px}
.sk-island .sk-la__btn{background:rgb(255 255 255 / .14)}
.sk-island .sk-la__top{color:#2ec4b6}

.sk-order{list-style:none;margin:0;padding:0}
.sk-order li{position:relative;display:grid;grid-template-columns:26px 1fr auto;gap:10px;padding:9px 0;align-items:start}
.sk-order li::before{content:"";position:absolute;left:12px;top:0;bottom:0;width:3px;background:var(--accent)}
.sk-order li:first-child::before{top:18px}
.sk-order li:last-child::before{bottom:calc(100% - 18px)}
.sk-order li.drive::before{background:none;border-left:3px dashed var(--ink-3);width:0}
.sk-order li.plain::before{background:var(--ink-3)}
.sk-stop{position:relative;z-index:1;width:16px;height:16px;margin:2px 0 0 6px;border-radius:50%;background:var(--accent);box-shadow:0 0 0 3px var(--page)}
.sk-stop--off{background:var(--page);box-shadow:inset 0 0 0 3px var(--ink-3),0 0 0 3px var(--page)}
.sk-stop--link{width:10px;height:10px;margin:5px 0 0 9px;background:var(--ink-3)}
.sk-step b{display:block;font-size:var(--text-row);font-weight:600;line-height:1.3;color:var(--ink)}
.sk-step span{display:block;font-size:var(--text-caption);color:var(--ink-2)}
.drive .sk-step b,.plain .sk-step b{font-weight:500;color:var(--ink-2)}
.sk-tick{width:24px;height:24px;border-radius:7px;background:var(--accent);color:var(--on-primary);display:grid;place-items:center}
.sk-tick--off{background:none;box-shadow:inset 0 0 0 2px var(--field-edge)}
.sk-time{font-size:var(--text-caption);color:var(--ink-3);font-variant-numeric:tabular-nums;padding-top:2px}

.sk-tallies{display:grid;grid-template-columns:repeat(3,1fr);gap:8px}
.sk-tally{display:grid;gap:2px;justify-items:start;padding:10px 12px 12px;border-radius:var(--radius-card);background:var(--field);border:1px solid var(--field-edge)}
.sk-tally b{font-size:var(--text-headline);font-weight:700;letter-spacing:-.02em;line-height:1;font-variant-numeric:tabular-nums;color:var(--ink)}
.sk-tally span{font-size:var(--text-caption);font-weight:600;color:var(--ink);line-height:1.2}
.sk-tally .icon{color:var(--accent)}
.sk-stepper{display:flex;align-items:center;gap:0;border-radius:var(--radius-touch);background:var(--field);border:1px solid var(--field-edge)}
.sk-stepper button{width:48px;height:44px;border:0;background:none;color:var(--accent);font-size:22px;font-weight:600}
.sk-stepper b{min-width:42px;text-align:center;font-size:var(--text-title);font-variant-numeric:tabular-nums}
.sk-logcard{display:grid;gap:12px;padding:16px;border-radius:var(--radius-card);background:var(--sand)}
.sk-logcard__row{display:flex;align-items:center;justify-content:space-between;gap:12px}
.sk-ways{display:grid;gap:8px}
.sk-way{display:grid;grid-template-columns:auto 1fr auto;gap:12px;align-items:center;padding:14px;border-radius:var(--radius-card);background:var(--sand)}
.sk-way b{display:block;font-size:var(--text-title);font-weight:700;letter-spacing:-.015em;color:var(--ink)}
.sk-way span{display:block;font-size:var(--text-caption);color:var(--ink-2)}
.sk-way .row__icon{background:var(--surface)}
.sk-tiles{display:grid;grid-template-columns:1fr 1fr;gap:8px}
.sk-tile{display:grid;gap:6px;align-content:start;min-height:76px;padding:12px;border-radius:var(--radius-card);background:var(--field);border:1px solid var(--field-edge);font-size:var(--text-label);font-weight:600;color:var(--ink)}
.sk-tile .icon{color:var(--accent)}
.sk-tile.on{background:var(--primary);color:var(--on-primary);border-color:var(--primary)}
.sk-tile.on .icon{color:var(--on-primary)}
.sk-notcounted{display:grid;grid-template-columns:auto 1fr;gap:10px;padding:12px 14px;border-radius:var(--radius-field);background:var(--sand);font-size:var(--text-caption);color:var(--ink-2)}
.sk-notcounted b{display:block;color:var(--ink);font-size:var(--text-label)}
"""


def _inline():
    css = _css(MOCKS / "design-system" / "kit.css")
    css += _css(ROOT / "src/Features/Outreach/GSBC.ChurchApp.Features.Outreach.Client/wwwroot/css/outreach.css")
    css += SKETCH_CSS
    js = (MOCKS / "design-system" / "icons.js").read_text() + "\n" + EXTRA_ICONS + "\n" + (MOCKS / "design-system" / "kit.js").read_text()
    return "<style>" + css + "</style><script>" + js + "</script>"


EXTRA_ICONS = """Object.assign(window.ICONS, {
"mailbox": '<path d="M22 17a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2V9.5C2 7 4 5 6.5 5H18c2.2 0 4 1.8 4 4v8Z"/><polyline points="15,9 18,9 18,11"/><path d="M6.5 5C9 5 11 7 11 9.5V17a2 2 0 0 1-2 2"/><line x1="6" x2="7" y1="10" y2="10"/>',
"car": '<path d="M19 17h2c.6 0 1-.4 1-1v-3c0-.9-.7-1.7-1.5-1.9C18.7 10.6 16 10 16 10s-1.3-1.4-2.2-2.3c-.5-.4-1.1-.7-1.8-.7H5c-.6 0-1.1.4-1.4.9l-1.4 2.9A3.7 3.7 0 0 0 2 12v4c0 .6.4 1 1 1h2"/><circle cx="7" cy="17" r="2"/><path d="M9 17h6"/><circle cx="17" cy="17" r="2"/>',
"route": '<circle cx="6" cy="19" r="3"/><path d="M9 19h8.5a3.5 3.5 0 0 0 0-7h-11a3.5 3.5 0 0 1 0-7H15"/><circle cx="18" cy="5" r="3"/>'
});"""


TABS = "Home:home,Sermons:sermons,Calendar:calendar,Outreach:footprints,More:menu"
STATUS = '<div class="sk-status"><span>4:41</span><span>●●● ▮</span></div>'
BELL = '<button class="icon-btn"><i data-icon="bell" data-size="md"></i></button>'


def i(name, size="sm"):
    return f'<i data-icon="{name}" data-size="{size}"></i>'


def tabbar(on="Outreach"):
    return '<nav class="sk-tabbar">' + "".join(
        f'<span class="{"on" if label == on else ""}">{i(icon, "md")}{label}</span>'
        for label, icon in (t.split(":") for t in TABS.split(","))) + "</nav>"


def phone(body, caption, tabs=False, light_status=False, extra=""):
    cls = "sk-mini" + (" sk-mini--light-status" if light_status else "") + (" " + extra if extra else "")
    return (f'<figure class="sk-slot"><div class="{cls}">{body}{STATUS}{tabbar() if tabs else ""}</div>'
            f"<figcaption>{caption}</figcaption></figure>")


def board(title, line, phones):
    return f"""<!doctype html>
<html lang="en"><head><meta charset="utf-8"><title>{title}</title>{_inline()}</head>
<body class="sk-board"><div class="sk-board__head"><h1>{title}</h1><p>{line}</p></div>
<div class="sk-row">{"".join(phones)}</div></body></html>"""


def topbar(back="", title="", solid=True, end=""):
    start = f'<button class="icon-btn icon-btn--back">{i("chevron-left", "md")}{back}</button>' if back else ""
    return (f'<header class="topbar {"topbar--solid" if solid else ""}"><div class="topbar__start">{start}</div>'
            f'<div class="topbar__title">{title}</div><div class="topbar__end">{end}</div></header>')


def masthead(title, note):
    return f'<header class="masthead"><h1>{title}</h1><p class="masthead__note">{note}</p></header>'


def row(title, sub="", icon="", trail=""):
    ic = f'<span class="row__icon">{i(icon)}</span>' if icon else ""
    tr = f'<span class="row__trail">{trail}{i("chevron-right")}</span>'
    sb = f'<span class="row__subtitle">{sub}</span>' if sub else ""
    return f'<a class="row">{ic}<span class="row__body"><span class="row__title">{title}</span>{sb}</span>{tr}</a>'


def seg(options, on):
    return '<div class="segmented" role="radiogroup">' + "".join(
        f'<button role="radio" aria-checked="{"true" if o == on else "false"}">{o}</button>' for o in options) + "</div>"


def switch(on):
    return f'<span class="switch"><input type="checkbox" role="switch" {"checked" if on else ""}><span aria-hidden="true"></span></span>'


def toggle_row(title, desc, on):
    return (f'<label class="toggle-row"><span class="toggle-row__body"><span class="toggle-row__title">{title}</span>'
            f'<span class="toggle-row__description">{desc}</span></span>{switch(on)}</label>')


def field(label, value="", multiline=False, hint=""):
    h = f'<span class="field__hint">{hint}</span>' if hint else ""
    box = (f'<textarea class="field__input field__input--multiline" rows="2">{value}</textarea>' if multiline
           else f'<input class="field__input" value="{value}">')
    return f'<div class="field"><label class="field__label">{label}</label>{h}{box}</div>'


def chips(items):
    return '<div class="sk-chips">' + "".join(
        f'<button class="filter-chip {"filter-chip--on" if on else ""}">{i("check") if on else ""}{label}</button>'
        for label, on in items) + "</div>"


def save_bar(save, cancel="Cancel"):
    return (f'<div class="sk-btnrow"><button class="btn btn--quiet">{cancel}</button>'
            f'<button class="btn btn--primary">{save}</button></div>')


ATTRIB = '<p class="sk-attrib">© OpenStreetMap contributors</p>'

STREETS = ("M-10 60 H420 M-10 170 H420 M-10 300 H420 M-10 420 H420 M60 -10 V520 M190 -10 V520 M320 -10 V520 "
           "M190 170 L320 60 M60 300 C120 340 150 380 190 420")


def map_svg(height, line, line_kind="walk", you=(250, 150), extra=""):
    stroke = {"walk": "var(--accent)", "plain": "var(--ink-3)"}[line_kind]
    dash = ' stroke-dasharray="1 0"' if line_kind == "walk" else ""
    return (f'<div class="sk-map" style="height:{height}px"><svg viewBox="0 0 390 {height}" preserveAspectRatio="xMidYMid slice">'
            f'<path d="{STREETS}" stroke="var(--surface)" stroke-width="14" fill="none" stroke-linecap="round"/>'
            f'<path d="M-10 230 Q200 250 420 200" stroke="var(--ink-3)" stroke-opacity=".25" stroke-width="22" fill="none"/>'
            f'<path d="{line}" stroke="var(--surface)" stroke-width="10" fill="none" stroke-linecap="round" stroke-linejoin="round"/>'
            f'<path d="{line}" stroke="{stroke}" stroke-width="6" fill="none" stroke-linecap="round" stroke-linejoin="round"{dash}/>'
            f'{extra}'
            f'<path d="M{you[0]} {you[1]} l-26 -40 a48 48 0 0 1 52 0z" fill="var(--marker)" fill-opacity=".22"/>'
            f'<circle cx="{you[0]}" cy="{you[1]}" r="9" fill="var(--marker)" stroke="var(--surface)" stroke-width="3"/></svg></div>')


WALKED = "M60 300 V230 H190 V150 H320 V60"
JUST = "M60 300 V230 H190 V150 H250"


def lock(card, island, caption):
    body = ('<div class="page-scroll sk-lock"><div class="sk-clock"><p>Tuesday 18 November</p><h1>4:41</h1></div>'
            f'{card}<p class="sk-la__label">Dynamic Island, held</p>{island}</div>')
    return phone(body, caption, extra="sk-mini--lock")


def la_btn(icon, label, on=False, count=""):
    c = f"<b>{count}</b>" if count else i(icon, "md")
    return f'<span class="sk-la__btn {"sk-la__btn--on" if on else ""}">{c}{label}</span>'



a_home = phone(
    '<div class="page-scroll">' + topbar(solid=False, end=BELL) + '<div class="page">'
    + masthead("Outreach", "General outreach · Carols 2026")
    + '<section class="section section--first"><h2 class="section__title">Go out</h2><div class="list" style="margin-top:6px">'
    + row("Just walk", "Start now, no plan. The app follows you.", "footprints")
    + row("Plan a walk from here", "30 min, 1 hr, 2 hr or a distance", "route")
    + row("Log outreach", "Tracts handed out, or a conversation, without a walk", "pencil")
    + "</div></section>"
    + '<section class="section"><div class="list">' + row("Outreach days", "Next: Saturday 13 December, 8:30", "calendar")
    + row("My outreach", "Your walks, logs and conversations", "list") + row("Offline maps", "The maps kept on this phone", "map")
    + "</div></section></div></div>"
    + '<div class="sk-dim"></div><div class="sk-sheet"><div class="sheet__grabber"></div><h2>Letterboxing as you go?</h2>'
    + '<p class="sk-cap">With letterboxing on, every street you walk is marked done for the campaigns you carry. You can change it on the walk.</p>'
    + '<button class="btn btn--primary btn--block">Yes, I’m letterboxing</button><button class="btn btn--quiet btn--block">No, I’m just walking</button></div>',
    "1 · Outreach: three ways out, as rows. Just walk asks first.", tabs=True)

a_walk = phone(
    '<header class="sk-now"><div class="sk-now__top"><span>Just walking · 24 min</span><span>Carols 2026</span></div>'
    + '<h2>Kingfisher Street</h2><div class="sk-now__side">Not marking streets · 1.6 km so far</div>'
    + '<div class="sk-switchline"><div><b>Letterboxing</b><span>Off: nothing is marked done</span></div>' + switch(False) + "</div></header>"
    + map_svg(300, JUST, "plain", (250, 150)) + ATTRIB
    + '<div class="sk-walkfoot"><div class="sk-figline"><span>2 conversations · 6 handed out</span><span>1.6 km</span></div>'
    + '<div class="sk-two"><button class="btn btn--quiet">' + i("door-open") + 'At a door</button><button class="btn btn--quiet">' + i("message-square") + 'Spoke to someone</button></div>'
    + '<div class="sk-walkfoot__bar"><button class="btn--link" style="justify-self:start">' + i("pause") + 'Pause</button><button class="icon-btn">' + i("ellipsis", "md") + '</button><button class="btn--link" style="justify-self:end">' + i("check") + 'Finish</button></div></div>'
    + '<div class="sk-menu"><div class="on">' + i("hand") + '<span>Handed one out<small>6 so far on this walk</small></span></div><div>' + i("flag") + '<span>Not a home, or wrong on the map</span></div><div>' + i("redo") + '<span>Skipped this bit</span></div></div>',
    "2 · The walk, letterboxing off: the switch under the street; the line is grey; Handed one out in ⋯")

a_lock = lock(
    '<div class="sk-la"><div class="sk-la__top"><span>Just walking · 24 min</span><span>1.6 km</span></div>'
    + '<div class="sk-la__street">Kingfisher Street</div><div class="sk-la__side">Letterboxing is off</div>'
    + '<div class="sk-la__btns">' + la_btn("mailbox", "Letter-boxing") + la_btn("door-open", "At a door") + la_btn("message-square", "Spoke")
    + la_btn("pause", "Pause") + la_btn("check", "Finish") + "</div></div>",
    '<div class="sk-island"><div class="sk-la__top"><span>Kingfisher Street</span><span>24 min</span></div>'
    + '<div class="sk-la__btns">' + la_btn("mailbox", "Letter-boxing") + la_btn("door-open", "At a door") + la_btn("message-square", "Spoke")
    + la_btn("pause", "Pause") + la_btn("check", "Finish") + "</div></div>",
    "3 · Live Activity: five buttons. The first is No junk mail while letterboxing, Letterboxing (turn it on) while not")

a_talk = phone(
    '<div class="page-scroll">' + topbar("Outreach", "Walking") + map_svg(240, JUST, "plain") + "</div>"
    + '<div class="sk-dim"></div><div class="sk-sheet"><div class="sheet__grabber"></div><h2>A conversation</h2>'
    + '<div class="field"><label class="field__label">What happened</label>'
    + chips([("Shared the gospel", True), ("Invited them to church", False), ("Prayed with them", True), ("Other", False)]) + "</div>"
    + field("Their first name", "Mel", hint="Optional.")
    + field("A note or prayer point", "Her mum is in hospital.", True, "Optional. A prayer point goes on the team's prayer list, without their address.")
    + toggle_row("They'd like someone to get in touch", "Then the outreach leaders get their phone or email.", False)
    + save_bar("Save the conversation") + "</div>",
    "4 · The conversation: tick, name, a line, save. Everything optional")

a_end = phone(
    '<div class="page-scroll">' + topbar(solid=False) + '<div class="page">'
    + masthead("Well walked", "Tuesday from 3:58 · Carols 2026")
    + '<section class="section section--first"><p class="outreach-figures__big">4.2 km · 1 hr 10 min</p><p class="sk-cap">96 letterboxes · 2 conversations · 6 handed out</p></section>'
    + '<section class="section"><h2 class="section__title">Check what the app saw</h2><p class="sk-cap" style="margin:4px 0 8px">Untick a street it got wrong; it stays open for someone else.</p><ol class="sk-order">'
    + '<li><span class="sk-stop"></span><span class="sk-step"><b>Kingfisher St, both sides</b><span>3:58 · 28 letterboxes</span></span><span class="sk-tick">' + i("check") + "</span></li>"
    + '<li><span class="sk-stop"></span><span class="sk-step"><b>Robin Ct, left side</b><span>4:09 · 9 letterboxes</span></span><span class="sk-tick">' + i("check") + "</span></li>"
    + '<li class="drive"><span class="sk-stop sk-stop--link"></span><span class="sk-step"><b>Driven or on transport, not counted</b><span>4:15 to 4:24 · 3.2 km</span></span><span></span></li>'
    + '<li class="plain"><span class="sk-stop sk-stop--link"></span><span class="sk-step"><b>Just walking, letterboxing off</b><span>4:24 to 4:40 · 1.1 km</span></span><span></span></li>'
    + '<li><span class="sk-stop sk-stop--off"></span><span class="sk-step"><b>Flamingo Dr, right side</b><span>4:41 · 12 letterboxes</span></span><span class="sk-tick sk-tick--off"></span></li>'
    + "</ol></section></div></div>"
    + '<div class="sk-foot">' + save_bar("Save the walk", "Keep walking") + "</div>",
    "5 · The end of a Just walk: what the app saw, in order. Driving and walking with letterboxing off are links, not stops")


b_home = phone(
    '<div class="page-scroll">' + topbar(solid=False, end=BELL) + '<div class="page">'
    + masthead("Outreach", "General outreach · Carols 2026")
    + '<section class="section section--first"><div class="sk-ways">'
    + '<div class="sk-way"><span class="row__icon">' + i("footprints") + '</span><span><b>Just walk</b><span>Start now. The app follows you.</span></span>' + i("chevron-right") + "</div>"
    + '<div class="sk-way"><span class="row__icon">' + i("route") + '</span><span><b>Plan a walk</b><span>A loop from here: 30 min to 2 hr</span></span>' + i("chevron-right") + "</div>"
    + '<div class="sk-way"><span class="row__icon">' + i("pencil") + '</span><span><b>Log outreach</b><span>Tracts handed out without a walk</span></span>' + i("chevron-right") + "</div>"
    + "</div></section>"
    + '<section class="section"><div class="list">' + row("Outreach days", "Next: Saturday 13 December, 8:30", "calendar")
    + row("My outreach", "Your walks, logs and conversations", "list") + "</div></section></div></div>"
    + '<div class="sk-dim"></div><div class="sk-sheet"><div class="sheet__grabber"></div><h2>Just walk</h2>'
    + toggle_row("Letterboxing as I go", "Streets you walk are marked done for Carols 2026 and General outreach.", True)
    + '<p class="sk-cap">Off, the app only counts your distance, conversations and tracts handed out.</p>'
    + '<button class="btn btn--primary btn--block">Start walking</button></div>',
    "1 · Outreach: three big ways out. Just walk opens a short sheet with the switch, then Start", tabs=True)

b_walk = phone(
    '<div class="page-scroll">' + topbar("Outreach", "Just walking · 24 min", end='<button class="icon-btn">' + i("ellipsis", "md") + "</button>")
    + map_svg(390, JUST, "plain", (250, 150)) + "</div>"
    + '<div class="sk-walkfoot" style="gap:8px"><div class="sk-figline"><span><b style="color:var(--ink)">Kingfisher Street</b> · not marking</span><span>1.6 km</span></div>'
    + toggle_row("Letterboxing", "Off: no streets are marked done.", False)
    + '<div class="sk-tiles"><span class="sk-tile">' + i("door-open", "md") + 'At a door</span><span class="sk-tile">' + i("message-square", "md") + 'Spoke to someone</span>'
    + '<span class="sk-tile">' + i("hand", "md") + 'Handed one out · 6</span><span class="sk-tile" style="color:var(--ink-3)">' + i("circle-off", "md") + 'No junk mail<small class="sk-cap">Letterboxing only</small></span></div>'
    + '<div class="sk-two"><button class="btn btn--quiet">' + i("pause") + 'Pause</button><button class="btn btn--primary">' + i("check") + "Finish</button></div></div>",
    "2 · The walk: the map up top, every control in the thumb's half. Handed one out is a main button")

b_lock = lock(
    '<div class="sk-la"><div class="sk-la__top"><span>Just walking · 24 min</span><span>1.6 km · 6 handed out</span></div>'
    + '<div class="sk-la__street">Kingfisher Street</div><div class="sk-la__side">Letterboxing is off · tap the mailbox to turn it on</div>'
    + '<div class="sk-la__btns">' + la_btn("door-open", "Door") + la_btn("message-square", "Spoke") + la_btn("hand", "Handed out")
    + la_btn("mailbox", "Letter-box") + la_btn("ellipsis", "Pause, Finish") + "</div></div>",
    '<div class="sk-island"><div class="sk-la__top"><span>Kingfisher Street</span><span>24 min</span></div>'
    + '<div class="sk-la__btns">' + la_btn("door-open", "Door") + la_btn("message-square", "Spoke") + la_btn("hand", "Handed out")
    + la_btn("mailbox", "Letter-box") + la_btn("ellipsis", "More") + "</div></div>",
    "3 · Live Activity: the marks first, Pause and Finish behind one button that opens the app")

b_talk = phone(
    '<div class="page-scroll">' + topbar("Outreach", "Walking") + map_svg(150, JUST, "plain") + "</div>"
    + '<div class="sk-dim"></div><div class="sk-sheet"><div class="sheet__grabber"></div><h2>Spoke to someone</h2>'
    + '<p class="sk-cap">Counted. Add what happened if you like.</p>'
    + '<div class="sk-tiles"><span class="sk-tile on">' + i("book-open", "md") + 'Shared the gospel</span><span class="sk-tile">' + i("church", "md") + 'Invited them to church</span>'
    + '<span class="sk-tile on">' + i("prayer", "md") + 'Prayed with them</span><span class="sk-tile">' + i("ellipsis", "md") + "Other</span></div>"
    + field("Their first name", "Mel", hint="Optional.")
    + field("A note or prayer point", "Her mum is in hospital.", True, "Optional. It goes on the team's prayer list.")
    + toggle_row("They'd like someone to get in touch", "Then you'll be asked for their phone or email.", False)
    + save_bar("Done", "Undo the count") + "</div>",
    "4 · The conversation: counted on the tap; big tiles for what happened, in thumb reach")

b_end = phone(
    '<div class="page-scroll">' + topbar("", "Your walk") + map_svg(230, WALKED, "walk", (320, 60),
        '<path d="M60 300 V250" stroke="var(--ink-3)" stroke-width="5" stroke-dasharray="2 9" stroke-linecap="round" fill="none"/>')
    + '<div class="page"><section class="section" style="margin-top:12px"><p class="outreach-figures__big">4.2 km · 1 hr 10 min</p><p class="sk-cap">96 letterboxes · 2 conversations · 6 handed out</p>'
    + '<div class="sk-notcounted" style="margin-top:10px">' + i("car") + '<span><b>3.2 km driven or on transport, not counted</b>4:15 to 4:24, the dotted line on the map.</span></div></section>'
    + '<section class="section" style="margin-top:14px"><h2 class="section__title">Streets the app saw</h2>'
    + toggle_row("Kingfisher St, both sides", "28 letterboxes · walked", True) + toggle_row("Robin Ct, left side", "9 letterboxes · walked", True)
    + toggle_row("Flamingo Dr, right side", "Walked, but taken back · stays open", False) + "</section></div></div>"
    + '<div class="sk-foot">' + save_bar("Save the walk", "Keep walking") + "</div>",
    "5 · The end: the walk on a map with driving dotted, a note for what wasn't counted, then the streets to untick")


c_home = phone(
    '<div class="page-scroll">' + topbar(solid=False, end=BELL) + '<div class="page">'
    + masthead("Outreach", "General outreach · Carols 2026")
    + '<section class="section section--first"><div class="sk-two"><button class="btn btn--primary">' + i("footprints") + 'Just walk</button><button class="btn btn--quiet">' + i("route") + "Plan a walk</button></div></section>"
    + '<section class="section"><div class="sk-logcard"><div class="sk-logcard__row"><span><b style="font-size:var(--text-title)">Handed out today</b><span class="sk-cap" style="display:block">Without a walk · Carols 2026</span></span>'
    + '<span class="sk-stepper"><button>−</button><b>6</b><button>+</button></span></div>'
    + '<div class="sk-logcard__row"><button class="btn btn--link" style="padding:0">Add a conversation</button><button class="btn btn--primary">Log 6 tracts</button></div></div></section>'
    + '<section class="section"><div class="list">' + row("Outreach days", "Next: Saturday 13 December, 8:30", "calendar")
    + row("My outreach", "This week: 2 walks, 18 tracts, 3 conversations", "list") + "</div></section></div></div>",
    "1 · Outreach: two buttons to walk; tracts logged right on the page with a counter", tabs=True)

c_walk = phone(
    '<header class="sk-now sk-now--quiet"><div class="sk-now__top"><span>Just walking · 24 min</span><span>1.6 km</span></div>'
    + '<h2>Kingfisher Street</h2><div class="sk-now__side">Letterboxing is off, so the walk is drawn on sand, not navy</div></header>'
    + map_svg(250, JUST, "plain", (250, 150))
    + '<div class="sk-walkfoot">' + toggle_row("Letterboxing", "Off. Turn it on to mark the streets you walk.", False)
    + '<div class="sk-tallies"><span class="sk-tally">' + i("door-open") + '<b>3</b><span>At a door</span></span><span class="sk-tally">' + i("message-square") + '<b>2</b><span>Spoke</span></span><span class="sk-tally">' + i("hand") + "<b>6</b><span>Handed out</span></span></div>"
    + '<div class="sk-walkfoot__bar"><button class="btn--link" style="justify-self:start">' + i("pause") + 'Pause</button><button class="icon-btn">' + i("ellipsis", "md") + '</button><button class="btn--link" style="justify-self:end">' + i("check") + "Finish</button></div></div>",
    "2 · The walk: counters you tap. Off, the head turns sand; on, it's the navy masthead with No junk mail as a fourth counter")

c_lock = lock(
    '<div class="sk-la"><div class="sk-la__top"><span>Just walking · 24 min</span><span>1.6 km</span></div>'
    + '<div class="sk-la__street">Kingfisher Street</div>'
    + '<div class="sk-la__btns">' + la_btn("", "At a door", count="3") + la_btn("", "Spoke", count="2") + la_btn("", "Handed out", count="6") + "</div>"
    + '<div class="sk-la__btns" style="margin-top:6px">' + la_btn("mailbox", "Letterboxing off") + la_btn("pause", "Pause") + la_btn("check", "Finish") + "</div></div>",
    '<div class="sk-island"><div class="sk-la__top"><span>Kingfisher Street</span><span>24 min</span></div>'
    + '<div class="sk-la__btns">' + la_btn("", "Door", count="3") + la_btn("", "Spoke", count="2") + la_btn("", "Handed", count="6") + "</div></div>",
    "3 · Live Activity: three counters, then Letterboxing, Pause and Finish on a second row")

c_talk = phone(
    '<header class="sk-now sk-now--quiet"><div class="sk-now__top"><span>Just walking · 25 min</span><span>1.7 km</span></div><h2>Kingfisher Street</h2></header>'
    + map_svg(200, JUST, "plain")
    + '<div class="sk-dim"></div><div class="sk-sheet"><div class="sheet__grabber"></div><h2>Conversation 3, counted</h2>'
    + '<p class="sk-cap">Add what happened now, or later from My outreach.</p>'
    + chips([("Shared the gospel", True), ("Invited them to church", False), ("Prayed with them", True), ("Other", False)])
    + field("Their first name", "Mel", hint="Optional.")
    + field("A note or prayer point", "", True, "Optional. A prayer point goes on the team's prayer list.")
    + toggle_row("They'd like someone to get in touch", "Then you'll be asked for their phone or email.", False)
    + save_bar("Save", "Later") + "</div>",
    "4 · The conversation: the counter goes up first; the sheet fills in the detail, or Later")

c_end = phone(
    '<div class="page-scroll">' + topbar(solid=False) + '<div class="page">'
    + masthead("Well walked", "Tuesday from 3:58 · Carols 2026")
    + '<section class="section section--first"><div class="sk-tallies"><span class="sk-tally"><b>96</b><span>Letterboxes</span></span><span class="sk-tally"><b>2</b><span>Conversations</span></span><span class="sk-tally"><b>6</b><span>Handed out</span></span></div>'
    + '<p class="sk-cap" style="margin-top:8px">4.2 km walked in 1 hr 10 min.</p>'
    + '<div class="sk-notcounted" style="margin-top:10px">' + i("car") + '<span><b>Driven or on transport: 3.2 km, not counted</b>4:15 to 4:24. Nothing was marked on the way.</span></div></section>'
    + '<section class="section"><h2 class="section__title">Streets the app saw</h2><div class="list">'
    + toggle_row("Kingfisher St, both sides", "28 letterboxes · walked", True) + toggle_row("Robin Ct, left side", "9 letterboxes · walked", True)
    + toggle_row("Flamingo Dr, right side", "12 letterboxes · walked", True) + "</div></section></div></div>"
    + '<div class="sk-foot">' + save_bar("Save the walk", "Keep walking") + "</div>",
    "5 · The end: the counts first, the driving note, then the streets to untick")

(HERE / "a-running-order.html").write_text(board(
    "The walk as a running order", "Ways out as rows; the walk's head keeps the street; the end lists what the app saw in order, with driving as a dashed link.",
    [a_home, a_walk, a_lock, a_talk, a_end]))
(HERE / "b-thumb-reach.html").write_text(board(
    "Everything in thumb reach", "Big ways out; the walking controls all in the lower half; the conversation is counted on the tap and filled in with big tiles.",
    [b_home, b_walk, b_lock, b_talk, b_end]))
(HERE / "c-pocket-tally.html").write_text(board(
    "The pocket tally", "Doors, conversations and tracts are counters you tap; letterboxing off turns the head sand; tracts are logged on the Outreach page itself.",
    [c_home, c_walk, c_lock, c_talk, c_end]))
for f in ("a-running-order.html", "b-thumb-reach.html", "c-pocket-tally.html"):
    print(f, (HERE / f).stat().st_size // 1024, "KB")
