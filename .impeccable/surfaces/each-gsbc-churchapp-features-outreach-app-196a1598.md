---
version: 1
slug: "each-gsbc-churchapp-features-outreach-app-196a1598"
primary_target: "src/Features/Outreach/GSBC.ChurchApp.Features.Outreach.App"
related_targets: ["src/Platform/GSBC.ChurchApp.Platform.Ui/Maps"]
---

# Outreach on the phone

Scope: the walker's side of Outreach in the app (Operate). Outreach page (`/outreach`), plan a walk, the walk, the end of
a walk, doorknocking, outreach days and a route opened from a printed QR code, Offline maps, My outreach; the shared
map they all draw on. Audience: anyone with the app, signed in or not, often walking with the phone in a pocket,
outdoors in daylight, one hand busy with flyers. Job: get a route that avoids what the church walked recently, walk
it without ticking houses, mark the few things worth marking, and leave an honest record. Decisions: docs/features/outreach.md.

## Direction contract

THESIS: Out walking, the map is the screen and the good news is one tap. The map fills the walk edge to edge; one
floating bar in the thumb zone carries the street and + Spoke and + Handed out. Everything negative or rare (No junk mail,
no answer at a door, not a home, letterboxing off, skipping) and Finish wait in its ⋯. Refuses a screen of equal
buttons where a "no" costs the same as a "yes" (owner, 2026-11-19: "Positives should be *much* easier to put in than
negatives").

OWN-WORLD: The bulletin: navy masthead, white page, sand boxes, hairline rows, Montserrat 700/600/400; deep aqua for the
walk and actions, orange only for "you" and progress; the base map from mapStyle. Marks are two wide quiet buttons in
the thumb zone.

STORY: Got an hour, or just going? Start walking from the card (Letterboxing on it, seen before every start) or plan a
route; put the phone away; tap + Spoke or + Handed out (on the Lock Screen too); tell what happened in half a sheet if
you like; finish from ⋯ and see the walk on the map with the good news in one card, fixing the streets only if needed.

FIRST VIEWPORT: Walking: the map edge to edge with you and the walk; a time chip (taps to pause) and a Letterboxing chip
at the top; the floating bar at the foot: the street (and, on a plan, the side and next turn), + Spoke, + Handed out, ⋯.
Outreach page: masthead, the navy start card (Go for a walk, the Letterboxing switch, Start walking), then Plan a route
and Log tracts as quiet links.

FORM: The map and one bar, second of three dealt in a re-roll (seed:e96104065ef087d0), replacing words first for the
walk (2026-11-19). Before: words first, first of three dealt (structure 3 on the ordered list); raised from the running order (end of a walk
and day routes as a line of stops). seed:8513cbb11e29b7c1

FINISH: unreviewed and undocumented is unfinished; this build ends with the finish review, the verdict, DESIGN.md, and every shipping raster carrying its provenance

## Decided 2026-11-17 (owner, #110–#115)

- No *Around you* map on the Outreach page: the first map you see is Your walk's, which knows where you are.
- What you carry is chosen on Your walk only (its *Change the walk* row opens the sheet; a doorknock picks one campaign
  in `Segmented Rows`), and the plan redraws at once.
- Your dot carries a soft orange fan for the way you face (`.impeccable/mocks/outreach-heading/`, A): from the course
  while you walk, otherwise the compass; it widens and fades as the compass gets less sure and goes when it has no idea.
  It sits under the drawn walk, the dot on top.

## Decided 2026-11-19 (owner, Walking v2 decision page)

- First hand (running order, thumb reach, pocket tally) re-rolled: "while powerful, this feels convoluted. I'd like
  these things to be more streamlined and simple. Positives should be *much* easier to put in than negatives (no junk
  mail, etc)". Picked **The map and one bar** (`.impeccable/mocks/outreach-v2-walking/e-map-and-bar.html`), no steer.
- The walk: full-screen map, a floating bar with the street, + Spoke, + Handed out and ⋯. ⋯ holds Finish, At a door
  (no answer, they want nothing to do with it), No junk mail, Not a home, Skipped this bit, Stop letterboxing, Follow me.
  The Letterboxing chip turns letterboxing on with one tap; turning it off is in ⋯.
- The conversation: half a sheet, what happened as chips and a first name; *Prayer point, or get in touch* opens the rest.
- The Live Activity: just + Spoke and + Handed out. Pause and Finish are in the app.
- The end: the walk on the map, driving dotted; one card with the good news, the driving line, *Check the streets* (the
  list to untick, in a sheet) and Save the walk.
- Outreach page: one navy start card with the Letterboxing switch (asked each time, as the owner chose in the
  interview), then Plan a route and Log tracts as quiet links.
