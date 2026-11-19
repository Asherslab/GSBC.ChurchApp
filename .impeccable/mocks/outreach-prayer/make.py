import base64
import re
from pathlib import Path

HERE = Path(__file__).parent
KIT = HERE.parent / "design-system"


def css_of(path):
    text = path.read_text()

    def embed(match):
        target = (path.parent / match.group(1)).resolve()
        if not target.exists():
            return match.group(0)
        kind = {"woff2": "font/woff2", "svg": "image/svg+xml"}.get(target.suffix[1:], "application/octet-stream")
        return 'url("data:' + kind + ';base64,' + base64.b64encode(target.read_bytes()).decode() + '")'

    text = re.sub(r'url\("(\.\./(?:fonts|img)/[^"]+)"\)', embed, text)
    return re.sub(r'@import url\("([^"]+)"\);', lambda match: css_of((path.parent / match.group(1)).resolve()), text)


LOCAL = """
html, body { width: 1440px; height: 900px; overflow: hidden; }
body.sk-board { padding: 18px 24px 0; }
.sk-row { gap: 28px; margin-top: 14px; }
.sk-admin-wrap { width: 1037px; height: 700px; flex: none; }
.sk-admin-win { width: 1440px; height: 972px; transform: scale(0.72); transform-origin: 0 0; overflow: hidden; border-radius: 14px; box-shadow: 0 0 0 1px var(--line), var(--lift); background: var(--page); }
.sk-admin-win .admin-shell { min-height: 972px; }
.sk-admin-win .sk-theme { display: none; }
.sk-phone-wrap { width: 273px; height: 700px; }
.sk-mini-phone { transform: scale(0.7); }
.sk-mini-phone .sk-tabbar { position: absolute; }
.sk-mini-phone .page-scroll { position: absolute; inset: 0; overflow: hidden; }
.sk-mini-phone .section { padding: 0 var(--gutter); }
.pt { padding: 16px 0; border-bottom: 1px solid var(--line); position: relative; }
.pt__name { font-size: var(--text-row); font-weight: 700; }
.pt__text { margin-top: 4px; font-size: var(--text-body); line-height: 1.45; color: var(--ink); }
.pt__meta { margin-top: 6px; font-size: var(--text-caption); color: var(--ink-3); }
.pt__answer { margin-top: 8px; padding-left: 10px; border-left: 2px solid var(--accent); font-size: var(--text-caption); color: var(--ink-2); }
.pt__more { position: absolute; right: -8px; top: 10px; }
.pt--prose .pt__text { font-size: var(--text-body); line-height: 1.62; }
.pt--prose .pt__text b { font-weight: 700; }
.mine { display: inline-flex; margin-left: 6px; padding: 1px 8px; border-radius: 999px; background: var(--fill-on-surface); color: var(--ink-2); font-size: var(--text-pill); font-weight: 700; vertical-align: 0.1em; }
.ans { display: inline-flex; align-items: center; gap: 4px; margin-left: 6px; padding: 1px 8px; border-radius: 999px; background: color-mix(in srgb, var(--live) 14%, transparent); color: var(--accent); font-size: var(--text-pill); font-weight: 700; vertical-align: 0.1em; }
.chips { display: flex; gap: 8px; flex-wrap: wrap; }
.chip { display: inline-flex; align-items: center; height: 34px; padding: 0 14px; border-radius: 999px; background: var(--field); color: var(--ink-2); font-size: var(--text-caption); font-weight: 600; border: 0; }
.chip.on { background: var(--primary); color: var(--on-primary, #fff); }
.wk { margin: 22px 0 0; font-size: var(--text-micro); font-weight: 700; letter-spacing: .08em; text-transform: uppercase; color: var(--ink-3); }
.menu-pop { position: absolute; right: 8px; top: 44px; z-index: 5; width: 250px; }
.menu-pop--up { top: auto; bottom: 34px; }
.sk-admin-win .admin-sidebar { min-height: 972px; }
.wb { display: grid; border-top: 1px solid var(--line); margin: 0 -40px; height: 700px; }
.wb--rail { grid-template-columns: 290px minmax(0, 1fr) 380px; }
.wb__rail .seg { display: flex; }
.wb__rail .seg span { flex: 1; justify-content: center; white-space: nowrap; }
.tbl td:first-child { width: 64%; }
.tbl td:first-child { white-space: normal; }
.sk-mini-phone .row__subtitle { display: -webkit-box; -webkit-line-clamp: 2; -webkit-box-orient: vertical; overflow: hidden; }
.wb--plain { grid-template-columns: minmax(0, 1fr) 460px; }
.wb__rail { background: var(--sand); padding: 22px 20px; display: grid; align-content: start; gap: 20px; }
.wb__rail h3 { font-size: var(--text-caption); font-weight: 700; color: var(--ink-2); margin-bottom: 8px; }
.wb__rail .chips { flex-direction: column; align-items: flex-start; gap: 6px; }
.wb__rail .chip { background: transparent; padding: 0 10px; height: 32px; width: 100%; justify-content: space-between; }
.wb__rail .chip.on { background: var(--page); color: var(--ink); }
.wb__list { padding: 20px 28px 20px 40px; overflow: hidden; }
.wb__detail { padding: 22px 32px; border-left: 1px solid var(--line); display: flex; flex-direction: column; }
.listhead { display: flex; justify-content: space-between; align-items: center; gap: 12px; margin-bottom: 14px; }
.grp { margin: 18px 0 4px; font-size: var(--text-caption); font-weight: 700; color: var(--ink-2); display: flex; justify-content: space-between; }
.arow { display: flex; gap: 14px; padding: 13px 12px; border-bottom: 1px solid var(--line); margin: 0 -12px; border-radius: 0; }
.arow.on { background: var(--selected-fill); border-radius: var(--radius-field); border-color: transparent; }
.arow b { display: block; font-size: var(--text-label); }
.arow p { font-size: var(--text-caption); color: var(--ink-2); margin-top: 2px; display: -webkit-box; -webkit-line-clamp: 2; -webkit-box-orient: vertical; overflow: hidden; }
.arow .end { margin-left: auto; flex: none; text-align: right; font-size: var(--text-caption); color: var(--ink-3); }
.tbl { width: 100%; border-collapse: collapse; font-size: var(--text-label); }
.tbl th { text-align: left; font-size: var(--text-caption); font-weight: 600; color: var(--ink-3); padding: 0 10px 8px; border-bottom: 1px solid var(--line); }
.tbl td { padding: 12px 10px; border-bottom: 1px solid var(--line); vertical-align: top; }
.tbl td small { display: block; color: var(--ink-2); font-size: var(--text-caption); margin-top: 2px; max-width: 46ch; }
.tbl tr.on td { background: var(--selected-fill); }
.ph { display: flex; justify-content: space-between; gap: 12px; }
.ph h2 { font-size: var(--text-title-lg); letter-spacing: -.02em; }
.ph p { color: var(--ink-2); font-size: var(--text-caption); margin-top: 4px; }
.quote { margin: 18px 0 0; font-size: var(--text-body); line-height: 1.62; }
.facts { display: grid; gap: 10px; margin-top: 18px; font-size: var(--text-caption); color: var(--ink-2); }
.facts div { display: flex; gap: 10px; align-items: center; }
.pane-foot { margin-top: auto; padding-top: 14px; border-top: 1px solid var(--line); display: flex; gap: 8px; align-items: center; }
.pane-foot .grow { flex: 1; }
.setline { margin-top: 18px; font-size: var(--text-caption); color: var(--ink-3); }
.setline a { color: var(--accent); font-weight: 600; text-decoration: none; }
.seg { display: inline-flex; padding: 3px; border-radius: var(--radius-field); background: var(--field); gap: 2px; }
.seg span { padding: 7px 14px; border-radius: var(--radius-inner); font-size: var(--text-label); font-weight: 600; color: var(--ink-2); display: inline-flex; gap: 6px; align-items: center; }
.seg span.on { background: var(--segment-on, var(--page)); color: var(--ink); box-shadow: var(--segment-shadow); }
.seg em { font-style: normal; font-size: var(--text-pill); font-weight: 700; color: var(--marker-ink); }
.cap { font-size: var(--text-caption); color: var(--ink-3); }
"""

STYLE = css_of(KIT / "kit.css") + (KIT / "parts.css").read_text() + LOCAL
SCRIPT = (KIT / "icons.js").read_text() + "\n" + (KIT / "kit.js").read_text() + """
document.addEventListener('DOMContentLoaded', () => {
  window.SK_NAV = [["Ministries & groups", [["Life Groups", "book-open"], ["Ministries", "users"], ["Outreach", "footprints"], ["Prayer", "prayer"]]], ["The app", [["Media", "image"]]]];
  document.querySelectorAll('[data-admin]').forEach(win => {
    const main = win.querySelector('main');
    const shell = document.createElement('div');
    shell.className = 'admin-shell';
    shell.innerHTML = sidebar('Outreach');
    main.classList.add('admin-main');
    shell.appendChild(main);
    win.prepend(shell);
    fillIcons(win);
  });
});
"""

POINTS = [
    ("Margaret", "Her husband is home from hospital after a fall. Pray for his recovery and for her, as she cares for him.", "Sam S.", "Today", "Carols 2026", "Prayed with them", False, None),
    ("Tom", "Starting a new job in January after a hard year. Asked us to pray he finds good people there.", "You", "Yesterday", "General outreach", "Invited them to church", True, None),
    ("Priya", "Her daughter is unwell and waiting on tests.", "Alex P.", "Sun 15 Nov", "General outreach", "Prayed with them", False, "The tests came back clear. She came to the carols night to say thank you."),
    ("Someone we met", "A man walking his dog who lost his wife this year. He said Christmas will be hard.", "Jo M.", "Sat 14 Nov", "Carols 2026", "Shared the gospel", False, None),
    ("Dev", "Wants to know more about Jesus. Has a Bible now.", "Sam S.", "Sat 7 Nov", "General outreach", "Shared the gospel", False, None),
]


def i(name, size=""):
    return f'<i data-icon="{name}"{f" data-size={size}" if size else ""}></i>'


def phone(body, title="Who we&rsquo;re praying for", note="People the outreach team has met, and what they asked us to pray for."):
    return f"""<div class="sk-phone-wrap"><div class="sk-mini-phone"><div class="page-scroll">
<header class="topbar"><div class="topbar__start"><button class="icon-btn icon-btn--back">{i("chevron-left", "md")}Outreach</button></div><div class="topbar__title"></div><div class="topbar__end"></div></header>
<div class="page"><header class="masthead"><h1>{title}</h1><p class="masthead__note">{note}</p></header>{body}</div></div>
<div class="sk-status"><span>9:41</span><span>&#9679;&#9679;&#9679; &#9646;</span></div>
<nav class="sk-tabbar"><span>{i("home", "md")}Home</span><span>{i("headphones", "md")}Listen</span><span>{i("prayer", "md")}Prayer</span><span>{i("calendar", "md")}Events</span><span class="on">{i("menu", "md")}More</span></nav>
</div></div>"""


def own_menu(up=False):
    return f"""<div class="sk-menu menu-pop{' menu-pop--up' if up else ''}"><button>{i("check-circle")}<span>Mark it answered<small style="display:block;font-weight:400;color:var(--ink-3)">Stays on the list, marked answered</small></span></button><button>{i("pencil")}<span>Change what you wrote</span></button><hr><button>{i("archive")}<span>Take it off the list<small style="display:block;font-weight:400;color:var(--ink-3)">Kept, for the leaders</small></span></button></div>"""


def point(p, prose=False, menu=False, up=False):
    name, text, by, when, campaign, happened, mine, answer = p
    badges = ('<span class="mine">Yours</span>' if mine else "") + (f'<span class="ans">{i("check")}Answered</span>' if answer else "")
    more = f'<button class="icon-btn pt__more" aria-label="More">{i("ellipsis", "md")}</button>' if mine else ""
    ans = f'<p class="pt__answer">{answer}</p>' if answer else ""
    pop = own_menu(up) if menu and mine else ""
    if prose:
        return f'<div class="pt pt--prose">{more}<p class="pt__text"><b>{name}.</b> {text}{badges}</p><p class="pt__meta">{by} · {when} · {happened}</p>{ans}{pop}</div>'
    return f'<div class="pt">{more}<p class="pt__name">{name}{badges}</p><p class="pt__text">{text}</p><p class="pt__meta">{when} · {by} · {happened}</p>{ans}{pop}</div>'


def admin(tab_body, lead="Campaigns, the settings walks run on, and what walkers send in."):
    tabs = "".join(f'<button class="tab-strip__tab" role="tab" aria-selected="{str(t == "Follow-ups").lower()}">{t}{"<span class=pill style=margin-left:6px>3</span>" if t == "Follow-ups" else ""}</button>'
                   for t in ["Campaigns", "Map", "Outreach days", "Numbers", "Follow-ups", "Settings"])
    return f"""<div class="sk-admin-wrap"><div class="sk-admin-win" data-admin><main><header class="title-band"><div class="title-band__text"><h1 class="title-band__title">Outreach</h1><p class="title-band__lead">{lead}</p></div><div class="title-band__actions"></div></header>
<div class="tab-strip" role="tablist">{tabs}</div>{tab_body}</main></div></div>"""


def seg(on="Prayer list"):
    return f'<div class="seg"><span class="{"on" if on == "Follow-ups" else ""}">Follow-ups <em>3</em></span><span class="{"on" if on == "Prayer list" else ""}">Prayer list <em>14</em></span></div>'


def record(p, extra=""):
    name, text, by, when, campaign, happened, mine, answer = p
    by = "Chris T." if by == "You" else by
    return f"""<div class="wb__detail"><div class="ph"><div><h2>{name}</h2><p>Met {when.lower() if when in ("Today", "Yesterday") else "on " + when} by {by}</p></div><button class="icon-btn" aria-label="More">{i("ellipsis", "md")}</button></div>
<p class="quote">{text}</p>
<div class="facts"><div>{i("hand-heart")}{happened}</div><div>{i("footprints")}{campaign}</div><div>{i("user")}Written by {by}</div></div>{extra}
<div class="pane-foot"><button class="btn btn--quiet">{i("check-circle")}Mark answered</button><span class="grow"></span><button class="btn btn--quiet">{i("archive")}Retire it</button></div></div>"""


def board(title, lead, phone_html, admin_html):
    return f"""<!doctype html>
<html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1"><title>{title}</title>
<style>{STYLE}</style><script>{SCRIPT}</script></head>
<body class="sk-board"><h1>{title}</h1><p class="sk-lead">{lead}</p><div class="sk-row">{phone_html}{admin_html}</div></body></html>"""


def by_campaign():
    groups = {}
    for p in POINTS:
        groups.setdefault(p[4], []).append(p)
    phone_body = '<section class="section section--first"><div class="chips"><button class="chip on">On the list</button><button class="chip">Answered</button></div></section>' + "".join(
        f'<section class="section"><div class="section__head"><h2 class="section__title">{c}</h2><span class="cap">{len(ps)}</span></div><div class="list">{"".join(point(p, menu=True, up=True) for p in ps)}</div></section>'
        for c, ps in groups.items())
    rows = "".join(
        f'<div class="grp"><span>{c}</span><span>{len(ps)}</span></div>' + "".join(
            f'<div class="arow{" on" if p is POINTS[2] else ""}"><div><b>{p[0]}{"<span class=ans>Answered</span>" if p[7] else ""}</b><p>{p[1]}</p></div><span class="end">{p[3]}<br>{"Chris T." if p[2] == "You" else p[2]}</span></div>' for p in ps)
        for c, ps in groups.items())
    body = f"""<div class="wb wb--plain"><div class="wb__list"><div class="listhead">{seg()}<div class="chips"><button class="chip on">On the list</button><button class="chip">Retired</button></div></div>{rows}
<p class="setline">The list reaches back 6 months. <a href="#">Change it in Settings</a></p></div>{record(POINTS[2], f'<p class="pt__answer" style="margin-top:16px">{POINTS[2][7]}</p>')}</div>"""
    return board("A · Grouped by campaign",
                 "Phone: one section per campaign, newest first inside each; your own points carry Yours and a ⋯ (shown open). Admin: Follow-ups and Prayer list switched above one workbench, the list grouped by campaign, the point ruled off on the right.",
                 phone(phone_body), admin(body))


def by_week():
    weeks = [("This week", POINTS[:2]), ("Last week", POINTS[2:4]), ("Earlier in November", POINTS[4:])]
    phone_body = '<section class="section section--first"><div class="chips"><button class="chip on">All campaigns</button><button class="chip">Carols 2026</button><button class="chip">General outreach</button></div></section><section class="section" style="margin-top:4px">' + "".join(
        f'<p class="wk">{w}</p>' + "".join(point(p, prose=True, menu=True) for p in ps) for w, ps in weeks) + "</section>"
    rows = "".join(f'<tr class="{"on" if p is POINTS[0] else ""}"><td><b>{p[0]}</b>{"<span class=ans>Answered</span>" if p[7] else ""}<small>{p[1]}</small></td><td>{p[3]}<small>{"Chris T." if p[2] == "You" else p[2]} · {p[4]}</small></td></tr>' for p in POINTS)
    rail = f"""<div class="wb__rail"><div>{seg()}</div><div><h3>Showing</h3><div class="chips"><button class="chip on">On the list <span>14</span></button><button class="chip">Answered <span>3</span></button><button class="chip">Retired <span>22</span></button></div></div>
<div><h3>Campaign</h3><div class="chips"><button class="chip on">All campaigns</button><button class="chip">Carols 2026 <span>6</span></button><button class="chip">General outreach <span>8</span></button></div></div><p class="cap">The list reaches back 6 months. <a href="#" style="color:var(--accent);font-weight:600;text-decoration:none">Change it in Settings</a></p></div>"""
    body = f"""<div class="wb wb--rail">{rail}<div class="wb__list"><table class="tbl"><tr><th>Who and what to pray for</th><th>Met</th></tr>{rows}</table></div>{record(POINTS[0])}</div>"""
    return board("B · Week by week, read like a letter",
                 "Phone: the list read straight through, under quiet week headings, each point as one paragraph led by the first name; chips narrow it to a campaign. Admin: a sand rail switches Follow-ups and Prayer list and filters by what's showing and campaign; the points in a table, the chosen one on the right.",
                 phone(phone_body), admin(body))


def plain_rows():
    rows = "".join(
        f'<div class="row-with-menu"><div class="row"><span class="row__icon">{i("hand-heart")}</span><span class="row__body"><span class="row__title">{p[0]}{"<span class=mine>Yours</span>" if p[6] else ""}{"<span class=ans>Answered</span>" if p[7] else ""}</span><span class="row__subtitle">{p[1]}</span></span><span class="row__trail">{p[3]}</span></div></div>'
        for p in POINTS)
    phone_body = f'<section class="section section--first"><div class="chips"><button class="chip on">All campaigns</button><button class="chip">Carols 2026</button><button class="chip">General outreach</button></div></section><section class="section" style="margin-top:14px"><div class="list">{rows}</div></section>'
    rows_admin = "".join(
        f'<div class="arow{" on" if p is POINTS[1] else ""}"><span class="row__icon">{i("hand-heart")}</span><div><b>{p[0]}{"<span class=ans>Answered</span>" if p[7] else ""}</b><p>{p[1]}</p></div><span class="end">{p[3]}<br>{p[4]}</span></div>' for p in POINTS)
    body = f"""<div class="wb wb--plain"><div class="wb__list"><div class="listhead">{seg()}<div class="chips"><button class="chip on">On the list</button><button class="chip">Retired</button></div></div>{rows_admin}
<p class="setline">The list reaches back 6 months. <a href="#">Change it in Settings</a></p></div>{record(POINTS[1])}</div>"""
    return board("C · One plain list, a page for each",
                 "Phone: rows like My outreach (name, the point clipped to two lines, the day); a row opens the point on its own page, where your own has Mark answered and Take it off the list. Admin: Follow-ups and Prayer list switched over the same plain list, the point ruled off on the right.",
                 phone(phone_body), admin(body))


for name, make in [("a-by-campaign", by_campaign), ("b-by-week", by_week), ("c-plain-list", plain_rows)]:
    (HERE / f"{name}.html").write_text(make())
