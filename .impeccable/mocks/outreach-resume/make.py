from pathlib import Path

_source = (Path(__file__).parent.parent / "outreach-v2-walking" / "make.py").read_text()
exec(_source[:_source.index("\na_home = phone(")].replace("HERE = Path(__file__).parent", "HERE = Path(__file__).parent.parent / 'outreach-v2-walking'"))
HERE = Path(__file__).parent

SKETCH_CSS += """
.rs-card{display:grid;gap:10px;padding:18px;border-radius:var(--radius-card);background:var(--masthead);color:var(--on-masthead)}
.rs-card b{font-size:var(--text-title);font-weight:700;letter-spacing:-.015em;line-height:1.2}
.rs-card p{font-size:var(--text-caption);color:var(--masthead-note);line-height:1.4}
.rs-card .btn{background:var(--on-masthead);color:var(--masthead)}
.rs-card .rs-let{border:0;background:none;color:var(--masthead-note);font-weight:600;font-size:var(--text-caption);min-height:40px;text-align:center}
.rs-unfinished{display:grid;gap:8px;padding:12px 14px 14px;border-radius:16px;background:var(--surface-2,var(--sand,#f4efe7))}
.rs-unfinished__top{display:flex;justify-content:space-between;align-items:baseline;gap:10px}
.rs-unfinished__top b{font-size:var(--text-label);font-weight:700}
.rs-unfinished__top span{font-size:var(--text-caption);color:var(--ink-2)}
.rs-track{height:6px;border-radius:3px;background:var(--line,rgba(42,61,94,.14));overflow:hidden}.rs-track i{display:block;height:100%;width:21%;background:var(--accent)}
.rs-unfinished p{font-size:var(--text-caption);color:var(--ink-2)}
.rs-unfinished .btn{height:44px}
.rs-figs{display:grid;gap:4px}
.rs-figs b{font-size:var(--text-headline);font-weight:700;letter-spacing:-.02em}
.rs-figs span{font-size:var(--text-caption);color:var(--ink-2)}
.rs-key{display:flex;gap:16px;font-size:var(--text-caption);color:var(--ink-2)}
.rs-key span{display:inline-flex;gap:6px;align-items:center}.rs-key i{display:inline-block;width:18px;height:5px;border-radius:3px}
"""

DONE_PATH = "M60 300 V230 H190 V170"
REST_PATH = "M190 170 H320 V60 H190 V170 M190 300 H320 V420 H190 V300 M60 420 H190"


def route_map(height):
    extra = (f'<path d="{DONE_PATH}" stroke="var(--surface)" stroke-width="10" fill="none" stroke-linecap="round" stroke-linejoin="round"/>'
             f'<path d="{DONE_PATH}" stroke="var(--ink-3)" stroke-width="6" fill="none" stroke-linecap="round" stroke-linejoin="round"/>')
    return map_svg(height, REST_PATH, "walk", you=(190, 170), extra=extra)


def rest_page(caption, back="Outreach"):
    return phone(
        '<div class="page-scroll">' + topbar(back, "The rest of your route") + '<div class="page">'
        + route_map(300)
        + '<section class="section section--first"><div class="rs-figs"><b>Creekside Tce &amp; Greensill Rd</b>'
        + '<span>334 letterboxes left · about 4.1 km · 1 hr 25 min · take 7 bundles</span></div>'
        + '<div class="rs-key" style="margin-top:10px"><span><i style="background:var(--accent)"></i>Still to do</span><span><i style="background:var(--ink-3)"></i>Done Sat 12 Dec</span></div>'
        + '<p class="sk-cap" style="margin-top:10px">Starts at Greensill Rd, where you stopped. Streets someone else has walked since are left out.</p>'
        + '<button class="btn btn--primary btn--block" style="margin-top:14px">' + i("footprints") + ' Start the rest</button>'
        + "</section></div></div>" + ATTRIB,
        caption)


def end_screen(caption, extra):
    return phone(
        '<div class="page-scroll">' + topbar(solid=False) + '<div class="page">'
        + masthead("Well walked", "Saturday from 9:41 · General outreach")
        + '<section class="section section--first"><div class="sk-tallies"><span class="sk-tally"><b>63</b><span>Letterboxes</span></span><span class="sk-tally"><b>0</b><span>Conversations</span></span><span class="sk-tally"><b>0</b><span>Handed out</span></span></div>'
        + '<p class="sk-cap" style="margin-top:8px">2.1 km walked in 32 min · 91 of 425 letterboxes on the route.</p></section>'
        + extra
        + '<section class="section"><div class="list">' + row("Check the streets", "12 of 27 streets ticked", "check") + "</div></section>"
        + "</div></div>"
        + '<div class="sk-foot">' + save_bar("Save the walk", "Keep walking") + "</div>",
        caption)


def outreach_home(top, caption):
    return phone(
        '<div class="page-scroll">' + topbar(solid=False, end=BELL) + '<div class="page">'
        + masthead("Outreach", "Letterboxing with the church, at your own pace")
        + '<section class="section section--first">' + top + "</section>"
        + '<section class="section"><div class="outreach-start"><h2 class="outreach-start__title">Go for a walk</h2>'
        + '<p class="outreach-start__body">The app follows you. With letterboxing on, the streets you walk are marked done.</p>'
        + '<button class="btn btn--primary btn--block">' + i("footprints") + ' Start walking</button></div></section>'
        + '<section class="section"><div class="list">' + row("My outreach", "Your walks, logs and conversations", "footprints")
        + row("Offline maps", "The maps kept on this phone", "map") + "</div></section></div></div>",
        caption, tabs=True)


UNFINISHED = ('<div class="rs-unfinished"><div class="rs-unfinished__top"><b>Creekside Tce &amp; Greensill Rd</b><span>Sat 12 Dec</span></div>'
              '<div class="rs-track"><i></i></div><p>91 of 425 letterboxes done · 334 left · waits till Sat 19 Dec</p>'
              '<button class="btn btn--tinted btn--block">' + i("route") + ' Finish the rest</button></div>')

a_mine = phone(
    '<div class="page-scroll">' + topbar("Outreach", "My outreach") + '<div class="page">'
    + masthead("My outreach", "Your walks, logs and conversations, on this phone and wherever you're signed in")
    + '<section class="section section--first"><p class="outreach-figures__big">63 letterboxes</p><p class="outreach-figures__line">1 walk · 2.1 km</p></section>'
    + '<section class="section"><h2 class="section__title">Not finished</h2>' + UNFINISHED + "</section>"
    + '<section class="section"><h2 class="section__title">Your walks</h2><div class="list">'
    + row("Sat 12 Dec", "2.1 km · 63 letterboxes · General outreach", "footprints") + "</div></section></div></div>",
    "1 · My outreach keeps the route you didn't finish above your walks, with how far you got")
a_end = end_screen("3 · Saving a part-done route says where the rest went",
                   '<section class="section"><p class="sk-cap">' + i("route") + ' The other 334 letterboxes wait in My outreach till Sat 19 Dec. Nobody else is kept off them.</p></section>')

b_end = end_screen("1 · At the end of a part-done route you choose to keep the rest",
                   '<section class="section"><div class="list">' + toggle_row("Finish the rest another day", "Keeps the 334 letterboxes you didn't get to for a week, to carry on from Outreach. Others can still walk them.", True) + "</div></section>")
b_home = outreach_home('<div class="rs-card"><b>Finish your route</b><p>Creekside Tce &amp; Greensill Rd · 334 letterboxes left · till Sat 19 Dec</p>'
                       '<button class="btn btn--block">' + i("route") + ' See the rest</button></div>',
                       "2 · Outreach shows the kept route until you finish it or the week is up")

c_home = outreach_home('<div class="rs-card"><b>Carry on where you stopped</b><p>Creekside Tce &amp; Greensill Rd: 91 of 425 letterboxes done on Sat 12 Dec. The rest waits till Sat 19 Dec.</p>'
                       '<button class="btn btn--block">' + i("footprints") + ' Carry on</button><button class="rs-let">Let it go</button></div>',
                       "1 · Any route left part-done comes back at the top of Outreach, with Let it go")
c_end = end_screen("3 · The end screen is unchanged; the offer appears on Outreach after saving", "")

(HERE / "a-my-outreach.html").write_text(board(
    "Pick it up from My outreach", "A part-done route waits in My outreach for a week, above your walks; Finish the rest opens just the streets still to do.",
    [a_mine, rest_page("2 · Just the streets still to do, starting where you stopped", "My outreach"), a_end]))
(HERE / "b-keep-at-the-end.html").write_text(board(
    "Choose to keep it when you finish", "The end screen asks whether to finish the rest another day; a kept route then waits on Outreach for a week.",
    [b_end, b_home, rest_page("3 · See the rest, then Start the rest")]))
(HERE / "c-carry-on-card.html").write_text(board(
    "Carry on from the top of Outreach", "Every part-done route comes back as a navy card at the top of Outreach for a week, with Carry on and Let it go.",
    [c_home, rest_page("2 · Carry on opens the rest of the route, starting where you stopped"), c_end]))
for f in ("a-my-outreach.html", "b-keep-at-the-end.html", "c-carry-on-card.html"):
    print(f, (HERE / f).stat().st_size // 1024, "KB")
