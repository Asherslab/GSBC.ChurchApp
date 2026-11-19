---
version: 1
slug: "outreach-app-coverage-and-goals"
primary_target: "src/Features/Outreach/GSBC.ChurchApp.Features.Outreach.App/Pages/CoveragePage.razor"
related_targets: ["src/Features/Outreach/GSBC.ChurchApp.Features.Outreach.App/Components/OutreachGoalsCard.razor", "src/Features/Outreach/GSBC.ChurchApp.Features.Outreach.App/Components/OutreachCampaignOffer.razor", "src/Platform/GSBC.ChurchApp.Platform.Ui/wwwroot/map/map-view.js"]
---

# Coverage and goals on the phone

Scope: Outreach v2 slice E on the phone (Operate). The goal on the Outreach page, *See what's been done*
(`/outreach/done`), one goal framed on its area (`?goal=`), and the campaign offer. Audience: anyone with the app,
mostly walkers wanting to see how the church is going; read only, offline from the store, never who walked a street.
Decisions: docs/features/outreach.md, design questions 5 and 6.

## Direction contract

THESIS: Goals lead. The church's progress is a sentence and a bar; the map under each goal shows where, never leads.
Refuses the dashboard default (stat tiles and rings) and the map-app default (a full-screen map with a sheet).

OWN-WORLD: The bulletin of `each-gsbc-churchapp-features-outreach-app`: navy masthead, white page, a sand box for the
featured goal, hairline rows, Montserrat 700/600/400. Progress in the orange marker (`ProgressTrack`), streets done
lately in deep aqua fading to the land over the rest period, what a goal still has to do dotted in orange ink, a goal's
area dashed in navy.

STORY: On Outreach, under Got an hour?, the goal that matters to you: its name, a bar, "62% of 4,180 letterboxes · on
pace for 14 December", and *2 more goals*. *See what's been done* lists every goal with its sentence and bar, an area
goal with a small map of its area under it, then *Around you* on a bigger map. Tap a goal: its area fills the map, the
streets still to do dotted, the figure large, *Plan a walk here* (the sketch's *Walk from here*, renamed because a
goal outside where you are doesn't start from here; finish review 2026-11-19).

FIRST VIEWPORT: Outreach page: masthead, the start section, the featured goal's sand box. What's been done: masthead
"What's been done" with the campaigns shown and when it last synced, the campaign chips, the first goal and its map.
A goal: the map of its area, then the share at display size, the bar, the sentence and *Walk from here*.

FORM: Goals lead, the map under each (the assigned structure, index 3 of the dealt 3,4,2); owner's pick 2026-11-19
over *map with a tally* and *whole-screen map with a sheet*. `.impeccable/mocks/outreach-phone-coverage/goal-led.html`.
seed:27abd2af2678d6e3

FINISH: unreviewed and undocumented is unfinished; this build ends with the finish review, the verdict, DESIGN.md, and every shipping raster carrying its provenance
