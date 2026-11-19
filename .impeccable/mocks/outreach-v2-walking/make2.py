from pathlib import Path

_source = (Path(__file__).parent / "make.py").read_text()
exec(_source[:_source.index("\na_home = phone(")])

SKETCH_CSS_2 = """
.sk-big{display:grid;gap:10px}
.sk-big .btn{height:76px;border-radius:var(--radius-card);font-size:var(--text-title);font-weight:700;gap:10px}
.sk-big--two{grid-template-columns:1fr 1fr}
.sk-big--two .btn{height:96px;flex-direction:column;font-size:var(--text-label)}
.sk-softlinks{display:flex;justify-content:space-between;align-items:center;padding:2px 2px 0}
.sk-softlinks button{border:0;background:none;color:var(--ink-2);font-weight:600;font-size:var(--text-label);display:inline-flex;gap:6px;align-items:center;min-height:44px}
.sk-softlinks button.go{color:var(--accent)}
.sk-street{font-size:var(--text-headline);font-weight:700;letter-spacing:-.02em;line-height:1.1;color:var(--ink)}
.sk-start{display:grid;gap:12px;padding:18px;border-radius:var(--radius-card);background:var(--masthead);color:var(--on-masthead)}
.sk-start b{font-size:var(--text-headline);font-weight:700;letter-spacing:-.02em;line-height:1.1}
.sk-start p{font-size:var(--text-caption);color:var(--masthead-note)}
.sk-start .btn{background:var(--on-masthead);color:var(--masthead)}
.sk-start .sk-onrow{display:flex;justify-content:space-between;align-items:center;gap:12px;padding-top:12px;border-top:1px solid var(--masthead-chip);font-size:var(--text-label);font-weight:600}
.sk-start .sk-onrow span span{display:block;font-weight:400;font-size:var(--text-caption);color:var(--masthead-note)}
.sk-full{position:absolute;inset:0}
.sk-full .sk-map{position:absolute;inset:0}
.sk-chip{position:absolute;z-index:3;display:inline-flex;align-items:center;gap:6px;height:36px;padding:0 14px;border-radius:999px;background:var(--surface);color:var(--ink);font-size:var(--text-caption);font-weight:700;box-shadow:0 4px 14px rgb(0 0 0 / .14)}
.sk-chip--accent{background:var(--accent);color:var(--on-primary)}
.sk-dock{position:absolute;z-index:3;left:12px;right:12px;bottom:30px;padding:10px;border-radius:28px;background:var(--surface);box-shadow:0 10px 30px rgb(0 0 0 / .18);display:grid;gap:8px}
.sk-dock__street{display:flex;justify-content:space-between;align-items:baseline;padding:4px 8px 0}
.sk-dock__street b{font-size:var(--text-title);font-weight:700;letter-spacing:-.015em;color:var(--ink)}
.sk-dock__street span{font-size:var(--text-caption);color:var(--ink-2);font-variant-numeric:tabular-nums}
.sk-dock__btns{display:grid;grid-template-columns:1fr 1fr auto;gap:8px}
.sk-dock__btns .btn{height:64px;border-radius:20px;font-size:var(--text-label);font-weight:700}
.sk-dock__btns .icon-btn{width:52px;height:64px;border-radius:20px;background:var(--field)}
.sk-moments{list-style:none;margin:0;padding:0;display:grid}
.sk-moments li{display:grid;grid-template-columns:44px 1fr auto;gap:10px;align-items:center;padding:10px 0;border-bottom:1px solid var(--line)}
.sk-moments li .row__icon{background:var(--sand)}
.sk-moments b{display:block;font-size:var(--text-row);font-weight:600;color:var(--ink);line-height:1.3}
.sk-moments small{display:block;font-size:var(--text-caption);color:var(--ink-2)}
.sk-moments li.quiet b{font-weight:500;color:var(--ink-2)}
.sk-fab{position:absolute;z-index:3;left:50%;bottom:34px;transform:translateX(-50%);height:64px;padding:0 30px;border-radius:999px;border:0;background:var(--primary);color:var(--on-primary);font-size:var(--text-title);font-weight:700;display:inline-flex;align-items:center;gap:10px;box-shadow:0 10px 26px rgb(0 0 0 / .22)}
.sk-endlink{position:absolute;z-index:3;left:24px;bottom:50px;border:0;background:none;color:var(--ink-2);font-weight:600;font-size:var(--text-label)}
.sk-pick{display:grid;gap:8px}
.sk-pick .btn{height:68px;justify-content:flex-start;padding:0 18px;border-radius:var(--radius-card);font-size:var(--text-title);font-weight:700;gap:12px}
.sk-neg{display:flex;flex-wrap:wrap;gap:4px 14px;padding-top:6px;border-top:1px solid var(--line)}
.sk-neg span{font-size:var(--text-caption);color:var(--ink-2);font-weight:600;min-height:32px;display:inline-flex;align-items:center}
.sk-neg em{width:100%;font-style:normal;font-size:var(--text-micro);font-weight:600;letter-spacing:.08em;text-transform:uppercase;color:var(--ink-3)}
.sk-sum{font-size:var(--text-title-lg);font-weight:700;letter-spacing:-.02em;line-height:1.2;color:var(--ink)}
.sk-sum em{font-style:normal;color:var(--accent)}
.sk-endcard{position:absolute;z-index:3;left:0;right:0;bottom:0;border-radius:22px 22px 0 0;background:var(--surface);padding:16px var(--gutter) 30px;display:grid;gap:10px;box-shadow:0 -8px 24px rgb(0 0 0 / .12)}
.sk-line{display:flex;gap:8px;align-items:center;font-size:var(--text-caption);color:var(--ink-2)}
"""


def r2board(title, line, phones):
    return board(title, line, phones).replace("</style>", SKETCH_CSS_2 + "</style>", 1)


def btn(label, icon="", kind="primary", style=""):
    st = f' style="{style}"' if style else ""
    return f'<button class="btn btn--{kind}"{st}>{i(icon, "md") if icon else ""}{label}</button>'


def outreach_page(start, rest_rows, sheet=""):
    return phone(
        '<div class="page-scroll">' + topbar(solid=False, end=BELL) + '<div class="page">'
        + masthead("Outreach", "General outreach · Carols 2026")
        + f'<section class="section section--first">{start}</section>'
        + '<section class="section"><div class="list">' + rest_rows + "</div></section></div></div>" + sheet,
        "", tabs=True)


def with_caption(fig, caption):
    return fig.replace("<figcaption></figcaption>", f"<figcaption>{caption}</figcaption>")


LOWER_ROWS = (row("Outreach days", "Next: Saturday 13 December, 8:30", "calendar")
              + row("My outreach", "Your walks, logs and conversations", "list"))

TALK_FIELDS = (field("Their first name", "Mel", hint="Optional.")
               + field("A prayer point", "Her mum is in hospital.", True, "Optional. It goes on the team's prayer list."))


a_home = with_caption(outreach_page(
    '<div class="sk-big">' + btn("Start walking", "footprints") + "</div>"
    + '<div class="sk-softlinks"><button>' + i("route") + 'Plan a route</button><button>' + i("pencil") + "Log tracts</button></div>",
    LOWER_ROWS,
    '<div class="sk-dim"></div><div class="sk-sheet"><div class="sheet__grabber"></div><h2>Letterboxing as you go?</h2>'
    + '<div class="sk-big">' + btn("Yes, letterboxing", "mailbox") + btn("No, just walking", "footprints", "quiet") + "</div></div>"),
    "1 · Outreach: one big Start walking. It asks about letterboxing with two big answers; Plan and Log are quiet links")

a_walk = phone(
    '<div class="page-scroll">' + topbar("", "Walking · 24 min", end='<button class="icon-btn">' + i("ellipsis", "md") + "</button>")
    + map_svg(372, JUST, "walk", (250, 150)) + "</div>"
    + '<div class="sk-walkfoot" style="gap:12px;padding-top:16px"><div><p class="sk-street">Kingfisher Street</p>'
    + '<p class="sk-cap">Letterboxing · 1.6 km · 2 spoken to · 6 handed out</p></div>'
    + '<div class="sk-big sk-big--two">' + btn("Spoke to someone", "message-square") + btn("Handed one out", "hand", "quiet") + "</div>"
    + '<div class="sk-softlinks"><button>' + i("pause") + 'Pause</button><button class="go">' + i("check") + "Finish</button></div></div>",
    "2 · The walk: the street and two big buttons, both good news. No junk mail, no answer, letterboxing off and the rest sit in ⋯")

a_lock = lock(
    '<div class="sk-la"><div class="sk-la__top"><span>Walking · 24 min</span><span>1.6 km</span></div>'
    + '<div class="sk-la__street">Kingfisher Street</div><div class="sk-la__side">Letterboxing · 2 spoken to · 6 handed out</div>'
    + '<div class="sk-la__btns">' + la_btn("message-square", "Spoke to someone") + la_btn("hand", "Handed one out") + la_btn("check", "Finish") + "</div></div>",
    '<div class="sk-island"><div class="sk-la__top"><span>Kingfisher Street</span><span>24 min</span></div>'
    + '<div class="sk-la__btns">' + la_btn("message-square", "Spoke") + la_btn("hand", "Handed out") + la_btn("check", "Finish") + "</div></div>",
    "3 · Live Activity: the same two good-news buttons, and Finish")

a_talk = phone(
    '<div class="page-scroll">' + topbar("", "Walking · 25 min") + map_svg(200, JUST) + "</div>"
    + '<div class="sk-dim"></div><div class="sk-sheet"><div class="sheet__grabber"></div><h2>Spoke to someone</h2>'
    + chips([("Shared the gospel", True), ("Invited them to church", False), ("Prayed with them", True), ("At their door", True)])
    + TALK_FIELDS
    + toggle_row("They'd like someone to get in touch", "Then add their phone or email.", False)
    + '<button class="btn btn--primary btn--block">Done</button></div>',
    "4 · The conversation: already counted. Tick what happened (At their door is one of them), a name, a prayer point, Done")

a_end = phone(
    '<div class="page-scroll">' + topbar(solid=False) + '<div class="page">'
    + masthead("Well walked", "Tuesday from 3:58 · Carols 2026")
    + '<section class="section section--first"><p class="sk-sum">You letterboxed <em>96 homes</em>, spoke to <em>2 people</em> and handed out <em>6 tracts</em>.</p>'
    + '<p class="sk-line" style="margin-top:10px">' + i("car") + "3.2 km driven, left out · 4.2 km walked</p></section>"
    + '<section class="section"><h2 class="section__title">Streets letterboxed</h2><div class="list">'
    + toggle_row("Kingfisher St, both sides", "28 letterboxes", True) + toggle_row("Robin Ct, left side", "9 letterboxes", True)
    + toggle_row("Flamingo Dr, right side", "12 letterboxes", True) + "</div></section></div></div>"
    + '<div class="sk-foot"><button class="btn btn--primary btn--block">Save the walk</button></div>',
    "5 · The end: one sentence of good news, driving in one quiet line, the streets ticked (untick one only if it's wrong)")


b_home = with_caption(outreach_page(
    '<div class="sk-start"><b>Go for a walk</b><p>The app follows you and marks the streets you letterbox.</p>'
    + '<div class="sk-onrow"><span>Letterboxing<span>Asked each time; on for this walk</span></span>' + switch(True) + "</div>"
    + '<button class="btn btn--block">' + i("footprints") + "Start walking</button></div>"
    + '<div class="sk-softlinks"><button>' + i("route") + 'Plan a route</button><button>' + i("pencil") + "Log tracts</button></div>",
    LOWER_ROWS),
    "1 · Outreach: one card to start, the Letterboxing switch on it, always in view before you go")

b_walk = phone(
    '<div class="sk-full">' + map_svg(844, JUST, "walk", (220, 300)) + "</div>"
    + '<span class="sk-chip" style="left:16px;top:58px">' + i("pause") + "24 min</span>"
    + '<span class="sk-chip sk-chip--accent" style="right:16px;top:58px">' + i("mailbox") + "Letterboxing</span>"
    + '<div class="sk-dock"><div class="sk-dock__street"><b>Kingfisher Street</b><span>1.6 km</span></div>'
    + '<div class="sk-dock__btns">' + btn("+ Spoke", "", "primary") + btn("+ Handed out", "", "primary")
    + '<button class="icon-btn">' + i("ellipsis", "md") + "</button></div></div>",
    "2 · The walk: the map fills the screen; one floating bar with + Spoke and + Handed out. ⋯ holds Finish and every negative", light_status=True)

b_lock = lock(
    '<div class="sk-la"><div class="sk-la__top"><span>Kingfisher Street</span><span>24 min · 1.6 km</span></div>'
    + '<div class="sk-la__btns" style="margin-top:10px">' + la_btn("", "Spoke", count="+") + la_btn("", "Handed out", count="+") + "</div></div>",
    '<div class="sk-island"><div class="sk-la__top"><span>Kingfisher Street</span><span>24 min</span></div>'
    + '<div class="sk-la__btns">' + la_btn("", "Spoke", count="+") + la_btn("", "Handed out", count="+") + "</div></div>",
    "3 · Live Activity: just the two + buttons. Finishing is in the app")

b_talk = phone(
    '<div class="sk-full">' + map_svg(844, JUST, "walk", (220, 300)) + "</div>"
    + '<div class="sk-dim"></div><div class="sk-sheet"><div class="sheet__grabber"></div><h2>Spoke to someone ✓</h2>'
    + chips([("Shared the gospel", True), ("Invited them", False), ("Prayed", True)])
    + field("Their first name", "Mel", hint="Optional.")
    + '<div class="sk-softlinks"><button>' + i("plus") + 'Prayer point, or get in touch</button><button class="go">Done</button></div></div>',
    "4 · The conversation: half a sheet, three chips and a name. A prayer point or follow-up opens only if you want it")

b_end = phone(
    '<div class="sk-full">' + map_svg(844, WALKED, "walk", (320, 60),
        '<path d="M60 300 V420" stroke="var(--ink-3)" stroke-width="5" stroke-dasharray="2 9" stroke-linecap="round" fill="none"/>') + "</div>"
    + '<div class="sk-endcard"><div class="sheet__grabber" style="margin:0 auto"></div><p class="sk-sum">96 letterboxes · 2 spoken to · 6 handed out</p>'
    + '<p class="sk-line">' + i("car") + "The dotted bit was driving, 3.2 km, left out</p>"
    + row("Check the streets", "3 streets letterboxed, all ticked", "check")
    + '<button class="btn btn--primary btn--block">Save the walk</button></div>',
    "5 · The end: the walk on the map, driving dotted; one card of good news. Unticking streets is one row away", light_status=True)


c_home = with_caption(outreach_page(
    '<div class="list">' + row("Start walking", "Letterboxing or just walking, you choose next", "footprints")
    + row("Plan a route", "A loop from here", "route") + row("Log tracts", "Handed out without a walk", "pencil") + "</div>",
    LOWER_ROWS),
    "1 · Outreach: plain rows, Start walking first")

c_walk = phone(
    '<div class="page-scroll">' + topbar("", "Walking · 24 min", end='<button class="icon-btn">' + i("ellipsis", "md") + "</button>")
    + map_svg(230, JUST, "walk", (250, 150))
    + '<div class="page"><section class="section" style="margin-top:12px"><p class="sk-street">Kingfisher Street</p><p class="sk-cap">Letterboxing · 1.6 km</p></section>'
    + '<section class="section"><ul class="sk-moments">'
    + '<li><span class="row__icon">' + i("message-square") + '</span><span><b>Spoke to Mel</b><small>4:31 · Prayed with her</small></span><span class="sk-time">Edit</span></li>'
    + '<li><span class="row__icon">' + i("hand") + '</span><span><b>Handed one out</b><small>4:26</small></span><span class="sk-time"></span></li>'
    + '<li><span class="row__icon">' + i("hand") + '</span><span><b>Handed one out</b><small>4:20</small></span><span class="sk-time"></span></li>'
    + "</ul></section></div></div>"
    + '<button class="sk-fab">' + i("plus", "md") + "Add</button>"
    + '<div class="sk-dim"></div><div class="sk-sheet"><div class="sheet__grabber"></div><h2>Add</h2><div class="sk-pick">'
    + btn("Spoke to someone", "message-square") + btn("Handed one out", "hand") + "</div>"
    + '<div class="sk-neg"><em>Less often</em><span>No junk mail</span><span>No answer at a door</span><span>Not a home</span><span>Stop letterboxing</span></div></div>',
    "2 · The walk: your moments so far, and one + Add. The sheet puts the two good things first; the rest is small print")

c_lock = lock(
    '<div class="sk-la"><div class="sk-la__top"><span>Walking · 24 min</span><span>1.6 km</span></div>'
    + '<div class="sk-la__street">Kingfisher Street</div><div class="sk-la__side">Last: spoke to Mel, 4:31</div>'
    + '<div class="sk-la__btns">' + la_btn("plus", "Add") + la_btn("pause", "Pause") + la_btn("check", "Finish") + "</div></div>",
    '<div class="sk-island"><div class="sk-la__top"><span>Kingfisher Street</span><span>24 min</span></div>'
    + '<div class="sk-la__btns">' + la_btn("plus", "Add") + la_btn("check", "Finish") + "</div></div>",
    "3 · Live Activity: Add opens the same sheet in the app; Pause and Finish beside it")

c_talk = phone(
    '<div class="page-scroll">' + topbar("", "Walking · 25 min") + map_svg(200, JUST) + "</div>"
    + '<div class="sk-dim"></div><div class="sk-sheet"><div class="sheet__grabber"></div><h2>Spoke to someone</h2>'
    + chips([("Shared the gospel", True), ("Invited them to church", False), ("Prayed with them", True), ("Other", False)])
    + TALK_FIELDS
    + toggle_row("They'd like someone to get in touch", "Then add their phone or email.", False)
    + save_bar("Add it", "Back") + "</div>",
    "4 · The conversation: everything optional; Add it puts it in your moments")

c_end = phone(
    '<div class="page-scroll">' + topbar(solid=False) + '<div class="page">'
    + masthead("Well walked", "Tuesday from 3:58 · 1 hr 10 min")
    + '<section class="section section--first"><ul class="sk-moments">'
    + '<li><span class="row__icon">' + i("mailbox") + '</span><span><b>96 homes letterboxed</b><small>3 streets · all ticked</small></span>' + i("chevron-right") + "</li>"
    + '<li><span class="row__icon">' + i("message-square") + '</span><span><b>2 conversations</b><small>Mel, and one more</small></span>' + i("chevron-right") + "</li>"
    + '<li><span class="row__icon">' + i("hand") + '</span><span><b>6 tracts handed out</b><small>Through the walk</small></span><span></span></li>'
    + '<li class="quiet"><span class="row__icon">' + i("car") + '</span><span><b>3.2 km driven, left out</b><small>4:15 to 4:24</small></span><span></span></li>'
    + "</ul></section></div></div>"
    + '<div class="sk-foot"><button class="btn btn--primary btn--block">Save the walk</button></div>',
    "5 · The end: one list of what you did, good news first; the streets open from the first row to untick")


BOARDS = {
    "d-two-buttons.html": ("Two big buttons", "The walk is the street and two big good-news buttons. Every negative waits in ⋯.",
                           [a_home, a_walk, a_lock, a_talk, a_end]),
    "e-map-and-bar.html": ("The map and one bar", "The map fills the walk; a floating bar has + Spoke and + Handed out.",
                           [b_home, b_walk, b_lock, b_talk, b_end]),
    "f-one-add.html": ("One Add button", "The walk lists your moments; one + Add puts the good things first and the rest in small print.",
                       [c_home, c_walk, c_lock, c_talk, c_end]),
}
for name, (title, line, phones) in BOARDS.items():
    (HERE / name).write_text(r2board(title, line, phones))
    print(name, (HERE / name).stat().st_size // 1024, "KB")
