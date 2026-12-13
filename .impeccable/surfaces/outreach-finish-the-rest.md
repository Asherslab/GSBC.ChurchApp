---
version: 1
slug: "outreach-finish-the-rest"
primary_target: "src/Features/Outreach/GSBC.ChurchApp.Features.Outreach.App/Components/WalkEnd.razor"
related_targets: ["src/Features/Outreach/GSBC.ChurchApp.Features.Outreach.App/Pages/OutreachPage.razor", "src/Features/Outreach/GSBC.ChurchApp.Features.Outreach.App/Pages/RestPage.razor"]
---

# Outreach: finish a route on another day (phone, #54)

**Mode:** Operate. **Audience:** people letterboxing or doorknocking for the church, on their phone, at the end of a
walk (tired, standing on the footpath) and days later at home deciding to go out again. **Job:** keep what's left of
a planned route (an outreach day's route or a Walk now plan) and walk just that later.

Settled by the owner (2026-12-13 interview): the rest is the streets still to do, planned from the nearest one;
nothing is held (others may walk them meanwhile and those are left out); a kept route waits a week.

**States:** end screen with a part-done route (switch on by default), fully done route (no switch), a just-walking
walk (no switch); Outreach with no kept route, one, several; the rest page ready, the map still downloading, nothing
left (others walked it all), a walk already on; letting a kept route go.

**Chosen:** card B, "Choose to keep it when you finish" (decision page `.impeccable/mocks/outreach-resume/`).

## Direction contract

THESIS: Keeping the rest is decided where the walk ends, by one switch, and then waits where walks start. Refuses a
separate "unfinished walks" list buried in history and a nag after saving.

OWN-WORLD: The app's bulletin look: navy masthead band, white work area, sand for shading, the aqua-teal switch and
route line; route lines in the walk's teal, what's done in the quiet grey of the coverage key.

STORY: The walker sees what they got done, sees that the rest will wait a week for them (and that others can still
walk it), saves; on another day Outreach shows "Finish your route" and one tap shows the rest on the map and starts it.

FIRST VIEWPORT: End card: title, totals, distance line, then the "Finish the rest another day" ToggleRow with its
plain sentence, Check the streets, SaveBar at the foot. Outreach: a Masthead-tone card "Finish your route" (name,
letterboxes left, till date, See the rest) above Go for a walk. The rest page: map on top, route title, figures line,
coverage key, the sentence on where it starts, Start the rest (primary), Let it go (quiet).

FORM: structure 2 of 3 on my ordered list, dealt card B. seed:b126939e93d07ee9 (rolled at the finish review; the decision round dealt its three cards before a seed was printed)
Signature move: the switch's sentence carries the real count left and the date it lasts till, so the decision needs
no second screen.

FINISH: unreviewed and undocumented is unfinished; this build ends with the finish review, the verdict, DESIGN.md, and every shipping raster carrying its provenance

Placement, recorded at the finish review (2026-12-13): *Let this route go* sits at the foot of the rest page, after the streets left, as the quiet leave action kept well apart from *Start the rest*, so a thumb aiming for the primary can't let the route go; its line says the streets stay open either way. The map marks where the rest starts, and the coverage key shows only when grey walked stretches are on the map.
