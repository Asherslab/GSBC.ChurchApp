from make import HERE, STREETS, NORTH, DONE, INSET_MAP, area, dock, shell

EXTRA = """
.ctabs{display:flex;gap:18px;border-bottom:1px solid var(--line);margin:8px -20px 14px;padding:0 20px;font-size:13px;font-weight:600;color:var(--ink2)}
.ctabs span{padding:8px 0}.ctabs .on{color:var(--ink);box-shadow:inset 0 -2px 0 var(--orange)}
.flab{font-size:12px;font-weight:600;color:var(--ink2);margin-top:10px}
.fld{background:var(--sand);border:1px solid rgb(98 106 121/.7);border-radius:10px;padding:8px 11px;font-size:14px;margin-top:4px;display:flex;justify-content:space-between}
.now{background:var(--sand);border-radius:12px;padding:12px 14px;margin:14px 0}
.now b{font-size:15px}.now p{font-size:13px;color:var(--ink2);margin-top:2px;font-variant-numeric:tabular-nums}
.row{display:flex;justify-content:space-between;align-items:baseline;padding:9px 0;border-bottom:1px solid var(--line);font-size:13px}
.row b{font-weight:600}.row small{color:var(--ink3);font-variant-numeric:tabular-nums}
.sec{font-size:11px;font-weight:700;letter-spacing:.06em;text-transform:uppercase;color:var(--ink3);margin:12px 0 2px}
.dbar{position:absolute;left:50%;transform:translateX(-50%);top:16px;background:var(--navy);color:#fff;border-radius:999px;padding:8px 8px 8px 16px;font-size:13px;font-weight:600;display:flex;gap:12px;align-items:center;box-shadow:0 6px 18px rgb(24 35 58/.2);white-space:nowrap}
.dbar .btn{padding:6px 12px;background:#fff;color:var(--ink)}
.gl{padding:6px 0;border-bottom:1px solid var(--line)}
.gl b{font-size:12px;font-weight:600;display:flex;justify-content:space-between}
.gl small{display:block;font-size:11px;color:var(--ink2);font-variant-numeric:tabular-nums}
.mb{height:5px;border-radius:3px;background:var(--sand2);position:relative;margin:4px 0 3px}
.mb span{position:absolute;left:0;top:0;bottom:0;background:var(--accent);border-radius:3px}
.mb i{position:absolute;top:-2px;bottom:-2px;width:2px;background:var(--ink)}
.tbl{width:100%;border-collapse:collapse;font-size:11px;font-variant-numeric:tabular-nums}
.tbl th{text-align:left;font-weight:600;color:var(--ink3);padding:3px 4px;border-bottom:1px solid var(--line)}
.tbl td{padding:6px 4px;border-bottom:1px solid var(--line)}
.strip{position:absolute;left:16px;width:440px;bottom:30px;background:#fff;border-radius:14px;box-shadow:0 6px 18px rgb(24 35 58/.16);padding:10px 14px}
.strip p{font-size:12px;font-weight:600;color:var(--ink2);margin-bottom:6px}
.months{display:flex;gap:3px;align-items:flex-end;height:46px}
.months span{flex:1;background:var(--sand2);border-radius:3px 3px 0 0;position:relative}
.months span.on{background:var(--navy)}
.months span.has{background:var(--accent)}
.mlab{display:flex;justify-content:space-between;font-size:11px;color:var(--ink3);margin-top:4px}
"""


def inset_shell(tag, body):
    return f'<div class="inset"><div class="tag">{tag}</div><div style="position:absolute;left:0;right:0;top:28px;bottom:0;padding:10px 14px">{body}</div></div>'


def gl(name, line, share, pace=None, cls=""):
    tick = f'<i style="left:{pace}%"></i>' if pace else ""
    return f'<div class="gl"><b>{name}<span>{share}%</span></b><div class="mb"><span style="width:{share}%"></span>{tick}</div><small class="{cls}">{line}</small></div>'


def map_entering():
    m = f'<svg width="1016" height="794" viewBox="0 0 1016 794">{STREETS}{DONE}{area(NORTH, "#18233a", dash=True, width=2)}</svg><div class="layers">Layers</div>'
    return m + '<div class="dbar">Click or brush along streets · 38 street sides<span class="btn">Undo</span></div>'


def sitting():
    drawer = """<div class="drawer"><div class="dbody"><h2>Coverage</h2><div class="ctabs"><span>What's done</span><span class="on">Old maps</span></div>
<p class="lead" style="margin:0">Enter a pile of paper maps in one go. The campaign and month stay for the next map.</p>
<p class="flab">Campaign</p><div class="fld">General<span>▾</span></div><p class="flab">Month on the map</p><div class="fld">March 2025<span>▾</span></div>
<div class="now"><b>Albany Creek, March 2025</b><p>38 street sides · 412 letterboxes</p></div>
<p class="sec">Entered</p><div class="row"><span><b>Albany Creek</b> · Mar 2025</span><small>412 ⋯</small></div>
<div class="row"><span><b>Bridgeman Downs</b> · Feb 2025</span><small>980 ⋯</small></div><div class="row"><span><b>Carols streets</b> · Nov 2024</span><small>1,206 ⋯</small></div>
</div><div class="dfoot" style="display:flex;gap:8px"><span class="btn quiet">Cancel</span><span class="btn primary" style="flex:1">Save, start the next map</span></div></div>"""
    goals = inset_shell("Goals · in sections by pace", '<p class="sec" style="margin-top:0">Behind</p>'
                        + gl("5,000 tracts handed out", "2,050 of 5,000 · at this rate 14 Jan, after 24 Dec", 41, 55, "late")
                        + '<p class="sec">On pace</p>' + gl("Albany Creek north", "3,104 of 5,020 letterboxes · on pace for 30 Nov", 62, 55)
                        + gl("200 conversations", "71 of 200 · no date", 36)
                        + '<p class="sec">Reached · 1 ▸</p>')
    return shell("Old maps as a Coverage tab", dock("Coverage", ["Goals"]), drawer, map_entering(), "", goals)


def map_card():
    drawer = """<div class="drawer"><div class="dbody"><h2>Coverage</h2><p class="lead">Streets done since the last walks, by campaign.</p>
<p class="flab">This sitting · General, March 2025</p>
<div class="row"><span><b>Albany Creek</b></span><small>412 ⋯</small></div><div class="row"><span><b>Eatons Hill west</b></span><small>596 ⋯</small></div><div class="row"><span><b>Warner Rd</b></span><small>196 ⋯</small></div>
<p class="lead" style="margin-top:8px">3 maps · 1,204 letterboxes</p>
<p class="sec">Earlier old maps</p><div class="row"><span><b>Bridgeman Downs</b> · Feb 2025</span><small>980 ⋯</small></div><div class="row"><span><b>Carols streets</b> · Nov 2024</span><small>1,206 ⋯</small></div>
</div><div class="dfoot"><span class="btn primary block">Enter old maps</span></div></div>"""
    card = """<div class="card"><div class="cb"><h3>Map 4 of this sitting <em>⋯</em></h3><p class="lead" style="margin:2px 0 6px">General · done in March 2025</p>
<div class="fld" style="font-size:13px">Name: Eatons Hill east</div><p class="big" style="font-size:26px">27 street sides</p><p class="lead" style="margin:0">318 letterboxes · click or brush streets</p></div>
<div class="cf"><span class="btn quiet">Finish sitting</span><span class="btn primary">Save, next map</span></div></div>"""
    m = f'<svg width="1016" height="794" viewBox="0 0 1016 794">{STREETS}{DONE}</svg><div class="layers">Layers</div>'
    goals = inset_shell("Goals · a table you can sort", '<table class="tbl"><tr><th>Goal ▾</th><th>Campaign</th><th>Done</th><th>By</th><th>Pace</th></tr>'
                        '<tr><td><b>Albany Creek north</b></td><td>Christmas</td><td>62%</td><td>24 Dec</td><td>On pace</td></tr>'
                        '<tr><td><b>5,000 tracts</b></td><td>Christmas</td><td>41%</td><td>24 Dec</td><td class="late">Behind</td></tr>'
                        '<tr><td><b>200 conversations</b></td><td>General</td><td>36%</td><td>—</td><td>No date</td></tr>'
                        '<tr><td><b>Bridgeman Downs</b></td><td>General</td><td>100%</td><td>—</td><td class="reached">Reached</td></tr></table>')
    return shell("Old maps as a sitting on the map", dock("Coverage", ["Goals"]), drawer, m, card, goals)


def month_strip():
    drawer = """<div class="drawer"><div class="dbody"><h2>Coverage</h2><div class="ctabs"><span>What's done</span><span class="on">Old maps</span></div>
<p class="flab">Month on the map</p><div class="fld">March 2025<span>▾</span></div><p class="lead" style="margin:4px 0 0">Or choose it on the strip under the map.</p>
<p class="flab">Campaign</p><div class="fld">General<span>▾</span></div>
<div class="now"><b>38 street sides · 412 letterboxes</b><p>Done in March 2025</p></div>
<p class="sec">Entered for March 2025</p><div class="row"><span><b>Albany Creek</b></span><small>412 ⋯</small></div>
</div><div class="dfoot"><span class="btn primary block">Save this old map</span></div></div>"""
    bars = "".join(
        f'<span class="{"on" if i == 14 else "has" if h else ""}" style="height:{14 + h * 8 if h else 8}px"></span>'
        for i, h in enumerate([0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 2, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0]))
    strip = f'<div class="strip"><p>Old maps entered, by month · March 2025 chosen</p><div class="months">{bars}</div><div class="mlab"><span>Jan 2024</span><span>Jan 2025</span><span>Jan 2026</span></div></div>'
    goals = inset_shell("Goals · soonest date first", gl("5,000 tracts handed out", "By 24 Dec · at this rate 14 Jan", 41, 55, "late")
                        + gl("Albany Creek north", "By 24 Dec · on pace for 30 Nov", 62, 55)
                        + gl("200 conversations", "No date · since 1 Sep", 36)
                        + gl("Bridgeman Downs", "Reached 2 Nov", 100, cls="reached"))
    return shell("Old maps by month", dock("Coverage", ["Goals"]), drawer, map_entering() + strip, "", goals)


for name, make in [("sitting-tab", sitting), ("sitting-card", map_card), ("month-strip", month_strip)]:
    (HERE / f"{name}.html").write_text(make().replace("</style>", EXTRA + "</style>", 1))
