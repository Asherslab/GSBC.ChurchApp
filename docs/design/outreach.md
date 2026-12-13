# Outreach

Detail behind [DESIGN.md](../../DESIGN.md) for the admin panel's Outreach page and the walker's side on the phone. Read DESIGN.md first; its rules win.

## Outreach page (admin)
`/outreach` and `/outreach/{tab}`, for the leaders of the ministry that runs outreach. Every tab opens on the title band "Outreach" with a lead (none on Map, so the map gets the room), then a `TabStrip`: Campaigns, Map (counting new reports), Days, Numbers, Follow-ups (counted), Settings (`OutreachHead`). The old tab addresses (`/outreach/coverage`, `/places`, `/areas`, `/reports`) open the Map with that job. The page draws the head once, outside the tab it swaps in, so it stays put while a tab loads; each tab puts its own buttons (*New campaign* …) in the band through `SectionContent` (`OutreachHead.ActionsSection`), and its body remembers what it last showed (`Remember`), so a tab opened again draws at once and refreshes in place. With no ministry running outreach, the page is the title band over an `EmptyState` that says where to turn it on.

## Campaigns
A `Board` like Life Groups' (owner, 2026-11-15, #108; decision page `.impeccable/mocks/outreach-campaign-stages/`, the owner
picked B, *cards open in place*). *New campaign* sits in the title band's actions and as the Preparing column's add,
for those who may plan.
- **Always on:** General outreach in a sand strip above the board: the label ruled off on the left, its name (opens it),
  bundles, letterboxes this month, its next outreach day ("No outreach day planned" when there's none) and a small
  quiet *Open* button.
- **Columns:** Preparing, Ongoing, Wrapping up, and *Finished in* a year (narrow; a `Segmented` year switch when there's
  more than one year). Empty columns say what lands there.
- **A card:** the name (the whole card opens it; a stretched link) with its ⋯ (*Move to* each other stage, Delete last
  and red), what's handed out and its bundles, the dates and a countdown in ink at 600 ("starts in 11 weeks", "wraps up
  7 Dec", "ends in 5 days"), a `SpanLine` (start to end, today's dot in deep aqua, the wrap-up stretch in the marker) for
  every dated card (Preparing's has no dot, since today is before it starts), an area line on Preparing cards ("No
  area yet" in marker ink), "Church told 13 Nov" once told, letterboxes and this week's, "About 38 of 60 bundles out",
  and the next outreach day under a hairline, in marker ink when there's none ("No outreach day before it ends").
  Cards drag between columns (or Alt and an arrow) for those who may plan. A finished campaign is a line: name,
  letterboxes, dates.
- **Opening a campaign** widens its column (`BoardColumn Wide`; on this board up to 480px, at least 400px) and the card becomes the
  record, ringed in the marker: `PaneHead` (Delete in its ⋯, Close), the `StagePipeline` (moves at once), the three
  quiet `StatTile`s, then Name; What's handed out and Bundle size; Starts and Ends; Wrap up before it ends (days, its hint
  naming the day it moves and that the church is told) and Bundles made; *Show a leaderboard*; Cancel and Save in the
  card's foot. General outreach opens in its strip instead (no dates, stages or wrap-up). A finished campaign's dates,
  bundle size and wrap-up are disabled with a line saying to move it back to Ongoing. A new campaign opens as a card at
  the top of Preparing. `?campaign=<id>` opens one directly. While another campaign is open, Finished folds into the board's folded strip.
- **At 1100px and under** the columns and the closed cards tighten (less padding, the card's name at label size).
- **At 1024px** the four columns fit; with a record open the board scrolls sideways, as boards do.
- **Deleting** asks in a `Sheet` that says what goes with it, or why it can't go yet; *Keep it* is the quiet way out.

## Follow-ups
The same `Workbench` shape. Each table has the item over a caption (the place), when it came in, and a `Pill` for its state (the usual pill while it needs doing, quiet once done). Its `Empty` slot says what arrives here and when.
- **Record pane:** a `PaneHead` (Delete in its ⋯), a `FactList` (Contact, Where, Campaign; or Where and Now), the walker's note at body size, a hint, and the actions.
- **A follow-up** has one action: *Mark as followed up*, or a quiet *Mark as not followed up* once done.
- **Follow-ups and the Prayer list** are switched by a `Segmented` in the table's toolbar (*Follow-ups* with its open
  count, *Prayer list*), as the owner picked on 2026-11-19 (`.impeccable/mocks/outreach-prayer/`, C). The prayer list
  is the same `Workbench`: *On the list* and *Retired* `FilterChips` beside the switch; each row the first name with an
  *Answered* pill over the point clipped to two lines, then the day over the campaign (kept to one line); under the table one caption line,
  "The list reaches back N months. Change it in Settings". The record pane: `PaneHead` (Delete this conversation in its
  ⋯), the point at body size, the answer under a hairline with its pill, a `FactList` (What we did, Campaign, Taken
  off the list), then quiet *Mark answered* and *Retire it* side by side at its foot; a retired point has *Bring it back* alone.

## Settings
The settings in the work area, each group a `Section Grouped` card with short fields two to a line (`ui-pair--wide`), each number's unit inside its field (`Unit`) and a hint under it saying what it's for. Seven groups: Rest period and what's kept, How long a walk takes, Doorknocking (in pairs), Walking between streets, Telling walkers about the length, What counts as a walk, whose lead says why: a walk left running in a car or on a bus marks nothing done (#104), and The prayer list (how far back it reaches, in months). There are no walking hours: people may walk at any time (owner, 2026-11-15, #103).
- **Each group saves by itself:** its own `SaveBar` in its own sand foot, saving or cancelling only that group's fields, with its own warning. A group still being changed keeps what was typed when the page reloads.
- **Read only:** fields are disabled and each foot says "Only outreach leaders can change these."
- **Leaving with changes** asks first (`UnsavedGuard`), on Settings and on a campaign.

## The Map tab: one workspace for everything on the map
`/outreach/map` (`OutreachMap`, on the shared `MapWorkspace`), chosen on the decision page
`.impeccable/mocks/outreach-workspace/` (*A dock of jobs down the map's left edge*; owner, 2026-11-15, after #107: "a
single large map admin panel … a map, with a good overlay with tools/etc, collapsable panes … all in one place"). It
replaced the Coverage, Places, Areas and Reports tabs, the Map areas pages under Settings and the planner's own page.

- **The dock** (80px, white, ruled off): Coverage, Places, Goals, Saved areas, Reports (counting new ones), Map areas,
  then a rule and Plan a day. Each shows only to those who may use it (Places: settings or review; Goals, Saved areas and
  Plan a day: plan; Reports: review; Map areas: `outreach.maps.manage`). The open job is in Selected Fill with an orange bar at its
  edge; pressing it again folds its drawer away, and the drawer's own chevron does too.
- **The drawer** (320px, 280px at 1200px and under; planning a day 440px, 380px at 1360px and under, 340px at 1200px
  and under; white, ruled off): a `PaneHead` naming the job, its list or settings, and a white foot ruled off by a
  hairline for its actions (*Draw round streets*, *Draw an area* and *Pick a letterbox*, *Draw a new
  area*, *Add a map area*, a change's `SaveBar`).
- **The map** fills the rest to the window's foot, every built region as one map (below). Floating on it: *Layers* top
  left (a `Popover` of `ToggleRow`s, each layer but Coverage with its count: Coverage, Places outreach skips, No junk mail and
  hostile, Saved areas, Walkers' reports; only the layers the person may see; hidden while drawing), the coverage legend
  and figures bottom left whenever coverage is shown and its drawer isn't, and the attribution bottom right.
- **The card** (`MapCard`, top right, 22rem): whatever was clicked on the map or in a drawer's list (a street or the
  streets drawn round, a skipped place, a mark, a report, a saved area) with its `PaneHead` and ⋯, and its Save or
  decision in the card's white foot, ruled off by a hairline. One thing is chosen at a time across every layer; a click goes to the open job
  first, then reports, places, saved areas and coverage.
- **Drawing** shows the navy `MapDrawBar` top centre: what to do ("Skip area: click each corner"), *Undo last point*,
  *Cancel* and a white *Finish* (enabled at three corners). Instructions never sit in the attribution's grey (#106).
  On a map narrower than 700px the bar spans the map and wraps. Escape, Backspace and Enter still work.
- **Remembered on this computer** (`OutreachMapMemory`, local storage): the job, whether its drawer is out, the layers,
  the view and the campaign (owner, 2026-11-15: "whatever I had last"; the first time, Coverage with coverage, places,
  marks and reports on).
- **At 760px and under** the dock runs across the top, the map comes next and the drawer under it; on a map narrower
  than 640px (and always at 760px and under) the card sits along the map's foot, and while drawing the card is hidden.
- **Planning a day keeps its own map** (*Claude's default*, 2026-11-15): the planner's route labels, brush and lasso
  previews and hover facts belong to its map, so choosing a day swaps in the planner's map inside the same dock and
  drawer; Layers and the coverage legend aren't shown there (streets done recently show grey on the planner's map).
  Folding the planner into the one map is open.
- **Full map** (owner's pick, 2026-11-17, #123; `.impeccable/mocks/outreach-map-max/drag.html`): an icon-only button top
  right of the map; once full it reads *Leave full map · Esc*. Full (`:root[data-full-map]`) hides the admin sidebar,
  the title band, the tabs and the dock, so the map reaches every edge. The drawer becomes a panel floating 16px in
  (its usual width, 440px for planning a day; on the map's Pop shadow), top to just above the attribution. Its head is
  one row: the job as a `Menu` (icon, name, chevron; every job, then *Move the panel right* or *left* last, the
  keyboard way to move it), a grip, and the fold chevron; folded, only the head shows. Dragging the head carries the
  panel to either side: it lifts with an accent edge and a dashed accent drop place shows on the far side; the map
  never reloads. Esc leaves full unless a menu, sheet or drawing is open (Esc is theirs then). Full lasts the browser
  tab (session storage); the panel's side is kept on the computer (local storage). Tools, cards, legends and pins keep
  clear of the panel, the card sits below *Leave full map*, and the button moves beside the panel when it's on the
  right. Framing leaves room for the panel (see *Where it looks* in [maps.md](maps.md)).

### Goals, and entering the old paper maps (2026-11-19)
The owner's pick *Old maps as a Coverage tab; goals in sections by pace* (`.impeccable/mocks/outreach-v2-admin-map/`,
`sitting-tab.html`). Product detail: [outreach.md](../features/outreach.md), *Admin map v2*.

- **Coverage's two tabs:** under its `PaneHead`, a `TabStrip` *What's done* | *Old maps*, the second only with
  `outreach.coverage.expire`. Changing tab with streets chosen asks first.
- **Old maps** is a sitting through a pile: *Campaign* and *Month on the map* stay set from one paper map to the next.
  Below them, a white panel ruled in a hairline holds the map in hand: its name in bold (the suburb most of its streets
  are in and the month, "Albany Creek, March 2025") with a small quiet pencil (*Name it*) at its right that opens *Name
  in the list*, the count in caption ("12 street sides · 340 letterboxes · *Undo*", the link taking back the last
  click, stroke or loop; or how to choose before any), then *Brush streets* and *Draw round* as small quiet buttons sharing
  one row where the drawer is wide enough, so the first old maps entered show at 1440×900.
  A click toggles a street; chosen streets draw as `MapLineStyle.Chosen`. Brushing goes a stroke at a time and the
  `MapDrawBar`'s Cancel reads *Done* (`CancelLabel`). The foot is the `SaveBar` `New`: *Clear* and *Save, next map*;
  after a save its status line says "Saved Albany Creek, March 2025."
- **Old maps entered** (a group heading under the panel) lists every batch as a `ListRow`, newest month first (name
  over month, campaign and letterboxes); a row shows its area dashed in ink on the map, and its ⋯ has *Delete these
  old records…* (red, asking once in a `Sheet`: who entered it, what loses its date, that walks aren't touched).
- **Goals** is a dock job (`outreach.plan`), after Places. The drawer lists goals as `ListRow`s (name over campaign, the bar below)
  in sections by pace: *Behind*, *On pace*, *Too early to tell*, *No date*, then *Reached · 3* folded behind a chevron
  link. *Add a goal* sits in the foot. A goal's card is its record, with the large `GoalProgress` (the share at display
  size, "done since …") over its fields.
- **`GoalProgress`** (Outreach.Client) is shared by the phone and the panel: a `ProgressTrack` with a `Mark`, an ink
  tick for where it should be by now (titled so), then the share and the pace in caption. The panel's bars are deep
  aqua (`Accent`), the phone's stay in the marker; a goal behind has its line in marker ink at 600.
- **Cut along a line** is on every drawn area (a saved area, a skipped area, an area round a report, a goal's, a
  campaign's, a day's) with `MapCutBar`. After a cut along a line drawn by hand, the card shows `SavedLineOffer`: a sand
  box with *Name of the line*, *Not now* (link, left) and *Save the line* (small quiet, right). Saved lines are listed
  under *Lines that cut areas* in Saved areas, each with *Delete this line…* in its ⋯.
- **A campaign's area** is a hidden job (`?job=campaign-area&campaign=…`) opened from the campaign record's *Where it's
  for*: draw it, cut it, or *Or use an area already drawn* (a saved area or a goal's); *Clear the area* makes it a
  campaign for anywhere; the `SaveBar` saves the campaign and Cancel goes back to it.
- **The drawer's fold chevron** now sits inside the drawer body and scrolls with it, so a tab strip or long head never
  runs under it.

## Days
The same `Workbench` as Campaigns. *New outreach day* in the title band.
- **The table** has two columns. *Outreach day* is the weekday and date with a `Pill` for its state beside it (To plan
  in marker, On now in accent, Ready and Done quiet) over a caption: the times and the campaign. *Routes* is how many
  over a caption of letterboxes, or "Being planned" / "None yet". Days still to come first, soonest first, then past days, newest first.
- **The record pane:** `PaneHead` (Delete in its ⋯), three quiet `StatTile`s (routes, letterboxes, claims), then the way
  in: one primary button, *Plan the routes*, *Carry on planning* or *Open the routes*, over a hint that says where the
  day stands. Then Campaign, Day, Starts and Ends two to a line, Where people meet, What people do (`Segmented`), Note
  for walkers, and the `SaveBar` in the pane's foot.

## The day's routes (the planner)
A mode of the Map tab (owner, 2026-11-15), `/outreach/map?day={id}` (the old `/outreach/days/{id}/plan` forwards there):
the dock stays, *Plan a day* is open, and the drawer (440px, 380px at 1360px and under, 340px at 1200px and under;
it folds away like any job's) heads with the day ("Outreach Saturday 6 December" over the
times, meeting place, campaign and totals) and *Leave this day's routes*. `SaveStatus` ("Saves as you go", "Draft saved")
and *Print the maps* sit in the title band's actions. *Plan a day* without a day lists the days to come, with *New day, under Days* in its foot.
- **The map:** the brand base map; each route in its colour, solid where it delivers and round dots where its walk
  only passes through to join its parts (owner's pick, 2026-11-17, #125, `.impeccable/mocks/route-map-feel/`: *numbers
  on the map, chips in a strip*). One mark per route: a disc in its colour with its number (`MapLabel.Badge`); from
  zoom 14 its figures sit beside it on a quiet plate ("546 · 2 h 48 min · needs review"), zoomed out the disc alone.
  Every route keeps its disc and no two overlap; they keep clear of the chips, the rail and "Meet here" (`MapSketch`,
  [maps.md](maps.md)). Choosing a route fills its figures' plate in its colour at every zoom, on top, and keeps the
  others to their disc; their lines fade toward grey, as do all but an area's routes while the pointer is on its chip. Streets left out or done recently in ink-3; the
  area at 12%; the meeting point (the map's navy place marker, *Claude's adaptation*: orange means "you" on the phone)
  and the chosen route's start.
- **Areas** (2026-11-17, #124, the owner's pick on `.impeccable/mocks/route-areas/`): a split area is a dashed outline
  with a faint fill (see below); a route drawn by hand is outlined in its route colour, no fill. Each area has a chip in one strip
  along the top of the map, from the rail to the top-right button, wrapping onto a second line when there are many
  (`MapChipStrip`, 2026-11-17; a `map-chip` `Menu`: white pill on the map shadow, icon, "Faheys Rd · split into 6" or,
  for a route drawn by hand, "Route 7" ringed in its colour and, on a map under 1100px wide, its numbered disc alone;
  chevron; under 480px the numbered chips tighten so three share a line, 2026-11-18). The chip is a control: its facts stay in the table and its menu, and no hover card opens beside it. Its menu: Split it into routes / Make it one route (the current one ticked, with
  how many routes or letterboxes), Redraw the outline, Save for next time…, and Take it off the day or Delete this route
  (red, last). Where areas overlap the overlap is hatched in marker ink (warm brown, its own hatch, apart from the grey one for
  closed or rested ground) with "Route 8 keeps these" in an ink ring, placed clear of the chips. Split areas are
  dashed in primary (navy; aqua at night); a route drawn by hand is a 2.5px solid in its colour, the strongest outline.
  An area not saved is named after its main streets ("Kingfisher St & Wren Ct · split into 6"). A key bottom
  left names what's on the map (dashed: an area the app splits; solid: a route drawn as one; hatched: overlap; and,
  when a route walks through, "Delivers letterboxes" and "Walked through, no letterboxes"), hidden
  on a map under 640px. Chips and key hide while drawing. The nine route colours
  (`RouteColours`) each hold 4.5:1 with white text and 3:1 against the dark map and pane.
- **The rail** (top left, a white panel on the Pop shadow): select, draw a route (pencil), draw an area to split
  (pentagon), scissors, brush, lasso, eraser, start pin, meeting point, a rule, undo, redo; the tool in use is navy. Tools that need a chosen route are disabled until
  there is one. Each tool's one-line instruction shows as a navy capsule top centre; drawing the area shows the `MapDrawBar` instead, beside the rail, with *Undo last point*, *Cancel* and *Finish*.
- **Hover** (top right, below *Leave full map* on the full map): the route's number, name, letterboxes, km, time, bundles, its claims on the day, and why it
  needs review in marker ink.
- **The chosen route** (bottom centre, above the map's credits): its dot, number, letterboxes and time; Lock, Split in
  two, and a ⋯ with Rename, Merge with route N and Leave its streets out (red, last). On a map narrower than 640px the
  bar and the hint sit beside the rail instead of centred.
- **A route's time** is the same number everywhere (the planner's labels, table and hover, the printed sheet, the phone's day
  list and route page): walking the route and delivering to its letterboxes, by the settings' *How long a walk takes*.
  It leaves out the walk from the meeting place and back, as its distance does (2026-11-15).
- **The drawer:** `Segmented` Plan / On the day. Plan with no routes: a `PaneHead` "Plan the routes", *Draw the area on the
  map*, *Or start from a saved area*, and how big each route is (`RouteSize`: by letterboxes, minutes or bundles, in a
  sand box). With routes: one caption line (where they came from, the size, and *5 need a look* as a link that picks the
  next flagged route), *Include streets done recently* when there are any, the routes `DataTable` (dot, number and name
  over a *Needs review* pill and the reason, letterboxes, time; at 1200px and under, while the drawer is docked, letterboxes and time leave their columns for a caption
  under the name, "301 letterboxes · 2 h 42 min", 2026-11-18), then
  *Change how big routes are* and *Save this area for next time* as links.
- **The foot:** a status line at the right ("Not published yet: walkers can't see these routes."), then Rebalance and
  Regenerate as small quiet buttons (left) and *Publish 9 routes* or *Publish the changes* (right). Publishing asks in a `Sheet`, listing
  routes that still need a look.
- **On the day:** three quiet `StatTile`s (walking now, % of letterboxes done, routes with no one), an info `Notice`
  naming the open routes, and the routes table with who has each and a state `Pill` (Open in marker, Walking in accent, Claimed and
  Done quiet) with a ringed `ProgressTrack` in live aqua once walking (and when done); open routes first. The draft's save status hides.
  What's walked is drawn on the map.
- **At 760px and under** the map sits above the drawer and hover facts don't show.

## Saved areas (Map tab)
The drawer lists them as `ListRow`s (name over its note); *Draw a new area* in its foot starts drawing. Saved areas
draw dashed in deep aqua under the Saved areas layer; a click inside one, or its row, opens its card: Name and Note,
*Draw it again* and *Delete this area…* in the ⋯, the `SaveBar` in the card's foot. The chosen area draws solid.

## Printed route maps
One A4 page a route, black on white: the route number at 26pt and its name, the day's line, the facts in bold, the QR
code top right with "Scan to open it in the app" and the code; the map in a ruled frame (route 3.4pt black, stretches
walked through as round 2.4pt dots, drawn once where a walk-through goes out and back, and keyed "Walked through, no
letterboxes" (2026-11-17),
streets 1pt grey, main roads 2.4pt grey, arrows, Start and Meet here, street names with a white halo (the
route's own in bold beside the line, or level beside a short street; every other named street in view along its
straightest stretch, never over the route or another name), scale,
north, a key under it); the streets in order in two columns; a hairline over the notes; the attribution at the foot.

## How the day is going (phone)
Masthead "How the day is going" with the day and "on now". Two quiet `StatTile`s, an info `Notice` with the open routes,
then a `Section` *Routes* of `ListRow`s (route title, who and letterboxes, a state `Pill`, a `ProgressTrack` below),
open routes first; a row opens the route.

## The admin maps: one map of everywhere we have
Every outreach map in the admin panel (Coverage, a place or a report, a saved area, the planner, map areas) draws every built
region as one seamless map (`OutreachAtlas.Source`, one map file per region; owner, 2026-11-15: "i should be able to
scroll around the whole map we have"). Where our maps end is plain (`MapReach`): everything outside the built regions'
squares sits under the map veil over a low-zoom map of all of Australia (deeper and hatched outside Queensland, where areas
can't be added), the edge is a thin ink line, and squares still to build or switched off show in the Map areas page's
dashed looks with "Waiting to build", "Building…", "Switched off" or "No homes" (to people who look after maps). A key,
"Where walkers have maps", sits bottom left while the view reaches past our maps, and when the view is mostly beyond them
a note top centre says "Past the edge of our maps" (`OutreachMapKey`, `OutreachMapOutside`; owner's pick, 2026-11-16).
Detail: [maps.md](maps.md), *Past the edge of our maps*. Before the overview is built, the map is held to our regions,
hatched beyond, with "No map here yet". The phone keeps one region at a time (offline downloads).

## Coverage
A job on the Map tab. Each region's streets load as it comes into view. The drawer, top to bottom: Campaign, the
legend, two quiet `StatTile`s (streets done of those on the map in view, share of the letterboxes in view; "Counting…"
until every region in view has its streets, never a part count); its foot has a hint and *Draw round streets*. With the
drawer away, a floating legend bottom left names the campaign and the streets done in view over the ramp.
What's drawn is under *Layers*.
- **The ramp** is the signature: covered sides are drawn in deep aqua (bright aqua at night) fading to the map's own
  ground (`--map-land`, the base map's land colour in each scheme) as the rest period ends (`MapLineStyle.Covered` with an
  age), and the legend is the same ramp with "This week",
  half the rest period and "open again". Each side is drawn 3.5 m off the centre line, so a half-done street shows which.
- **Choosing:** a click picks a street, outlined in ink with its coverage still showing inside (`MapLineStyle.Chosen`); *Draw round streets* turns on the lasso with the `MapDrawBar`
  ("Drag a loop round the streets", Cancel); the drawn area shows dashed in ink. The card: the streets' title, their
  sides, letterboxes and when they were done, then Clear (quiet, left) and *Mark as not done* (right) in its foot.
  Marking applies at once and the card then says they're open again with *Undo*.
- **Exclusion areas** draw in danger at 12% with a dashed edge (`MapArea Dashed`); Don't letterbox, No junk mail and hostile marks are the
  map's own markers.

## Numbers
Two rows of `FilterChips` (when; which campaign), five `StatTile`s (letterboxes, walked, walks, conversations, handed
out) with the change on the period before (at 1272px and under, two over three), a quiet line when old records add
letterboxes in the period, then two columns (one at 1272px and under): the main one holds *Letterboxes* (a `TrendLine`
with the period before dashed) over *Outreach days* (a `DataTable`: the day over its campaign, letterboxes, km, walkers,
conversations); the narrow one (280 to 360px) holds *Walkers* (a `RankedList` of those counted by name, then one quiet
line for everyone else).

## Places
A job on the Map tab. The drawer: *Type an address to skip* (`SearchField`; three letters or more search the
addresses of the built regions, "3/12 Smith St" and "12 smith street albany" both work; matches as `ListRow`s, and a
match opens a new address card with its letterbox pinned and the map on it; #105), `FilterChips` (Everything, Areas,
Addresses, No junk mail, Hostile, with counts), then the places as `ListRow`s (title over kind and why). Its foot:
*Draw an area* and *Pick a letterbox*. On the map, areas draw in danger at 12% with a dashed edge, addresses and marks
as the map's markers; a click on one, or inside an area, opens its card: an area's Name, why and Note (*Draw it again*
and *Delete this area…* in its ⋯), an address's why, Who asked, Note and *Show walkers a Don't letterbox marker*, or a
mark's facts with *Clear* in its ⋯; the `SaveBar` in the card's foot. A new address takes a click on its letterbox too.

**Adding an address** (owner's pick, 2026-11-17, #118; `.impeccable/mocks/outreach-skip-address/pins.html`): the new
address's card has its own *Find the address* search above the form (hint: or click its letterbox on the map), so
the drawer's search is only for places already skipped. Up to three matches within 15 km of the view are listed in the
card as `ListRow`s with their number as the `Leading`, and shown as the same numbers on accent pins with a page ring
(`MapMarkerKind.Match`), the map framed on them; the rest are named by suburb as off the map, and when none are near,
the three nearest are shown and framed instead. Choosing one fills the address; until then the card's foot says
"Choose the address first."

## Reports (Map tab)
New reports are orange markers with "!" (the Marker Rule: new) under the Walkers' reports layer; the chosen one is
ringed. The drawer: `Segmented` *To look at* / *Dealt with*, the reports as `ListRow`s (reason over place and when,
a *To review* `Pill`). The card: reason, place and when, *Delete this report…* in its ⋯, the photo (`PictureOpen`), the
walker's note and a hint; in its foot *Never deliver there* (block), *Skip an area round it…* (draws with the
`MapDrawBar`, then *Skip this area* and Back), and *It's been fixed* and *Dismiss it* side by side.
Notifications open `/outreach/reports`, the Map with Reports out; `?report={id}` opens one.

## Map areas (Map tab)
Moved from Settings into the Map tab on 2026-11-15 (owner: "can also be used to expand and change "Map Areas""); built
first on the decision page's *A map desk per area* (`.impeccable/mocks/outreach-areas/`, C). An area is a set of
squares (regions of about 10 km), so it is worked on the map, never typed in as a latitude. Only for those who manage
maps; its squares show on the map only while its drawer is out.

- **The list** (the drawer): each area a `ListRow` with its state as the subtitle, a `ProgressTrack` while it builds and
  its regions' counts and size; ⋯ with Rebuild, Rename and Delete (`MapAreaSheets`; Delete asks once). *Add a map area*
  in the foot. A click on a square on the map opens its area.
- **An area** (`?job=map-areas&area={id}`): *All map areas* back, its `PaneHead` with the regions as the lead and the
  same ⋯, the state `Pill` with its detail, a `ProgressTrack` while building (Try again if it failed), a key drawn with
  the squares' own looks, a warning `Notice` *Still in use* naming each campaign or day that uses a region being
  switched off, then the regions grouped *Changes*, *On (n)* and *Off (n)*, each a `ToggleRow` with its facts (hovering
  one outlines its square). On the map, a click on a square switches it off or on and a + square on the edge adds one;
  square names are quiet notes in their corners. The foot says what the change frees and builds over the `SaveBar`
  (*Switch off 2 regions*, *Add 1 region*); switching off asks once in a `Sheet` saying what phones drop, its size, what
  uses it, and that coverage and history stay. `UnsavedGuard` holds the change.
- **Square looks** (`MapAreaDrawing`): built in live, solid; waiting to build in live, dashed; off in ink 3, dashed with
  the 12% wash; no homes an ink 3 outline; can be added an ink 3 dashed outline with a "+"; adding in orange ink;
  switching off in danger, dashed. The drawer's key lists every look, adding and switching off included.
- **Add a map area** (`?job=map-areas&area=new`): a `SearchField` (*Find a town or suburb*) with the matches as
  `ListRow`s (kind, distance and direction from the church), or a click on the map to set the middle (a pin); *How far
  around it* (1 to 30 km) and *Name*; a status line with the regions that have homes, letterboxes and the download; the
  squares with each one's estimated size. While Map areas is out the map pans freely, so a town far from our maps can
  be reached. The foot is the `SaveBar` `New` *Add and build it*.
## On the phone

The walker's side of Outreach (`Features.Outreach.App`). The walk itself is the owner's pick *The map and one bar*
(`.impeccable/mocks/outreach-v2-walking/`, board E, 2026-11-19): the map fills the screen and one floating bar carries
the street and the marks, with the positives (+ Spoke, + Handed out) a tap away and every negative in ⋯. Maps are
`MapView` ([maps.md](maps.md)).

- **Outreach** (`/outreach`): the masthead, then your walk if one is on (a masthead `Card`, *Your walk is on* or *Your
  walk is waiting to be saved*), or, just after saving one, *Your walk is saved* (a `Card` with a tick, the distance and
  letterboxes and *See it in My outreach*; shown until you leave the page; #116), while no walk is on a *Finish your route* card for each kept route (see *Finish your route* below), the outreach day if one is on (a
  section with *Pick a route*), then the campaign offer, then, while no walk is on, the start box: one navy card (`outreach-start`, the
  masthead's navy) with *Go for a walk* at headline size, a caption line on how it works, the *Letterboxing* `ToggleRow`
  over a hairline (asked before every start) and *Start walking* as a white block, which starts a Just walk where you
  are. Under the card, *Plan a route* and *Log tracts* as quiet links at either end. Then the next outreach days and the
  rows My outreach and Offline maps. No map here (#110).
- **Goals and the offer on Outreach** (owner's pick *Goals lead, the map under each*,
  `.impeccable/mocks/outreach-phone-coverage/goal-led.html`, 2026-11-19): the campaign offer sits above the start section
  as a sand `Card` (the outreach icon, "You're in the Carols area", "Carry Carols invitations too?", a small *Carry it* and
  a quiet *Not today*). Under the start section, the goal that leads is a sand `Card` linking to the goal: its name at
  title size, the campaign (or *Every campaign*) in ink 2, an 8px orange `ProgressTrack`, the share in bold then on pace
  ("7% · at this pace 1 July, aiming for 20 December"), and the counts in ink 2 (`GoalProgress`); *N more goals* follows
  as a link button. The *See what's been done* row (the `AppIcons.Coverage` layers icon) sits in the links group.
- **See what's been done** (`/outreach/done`, a masthead page: *What's been done*, the campaigns shown as its note):
  `ToggleChips` for the campaigns, then each goal as a title (the whole entry its link), `GoalProgress`, and for an area
  goal a 10rem rounded map of its area that doesn't move (the street sides done since the goal started, by its campaign,
  in deep aqua, newest strongest; the area dashed), a key under the first one, goals for a campaign switched off hidden;
  then *Around you* with its sentence as the lead, the map edge to edge (38% of the screen), you, the goals'
  areas dashed, and a key under it (a deep-aqua-to-land ramp: "Done today, fading to open again after 13 weeks").
- **A goal** (`/outreach/done?goal=…`, solid top bar, ‹ Back): the map first, framed on the area, the letterboxes still to
  do as round dots in orange ink (`MapLineStyle.ToDo`, light orange in dark), the sides done since it started solid,
  each side drawn once; then the name at title-lg, the campaign, the share at display size with "done since 1 November",
  the bar, the pace sentence ("Behind: at this pace done by 1 July 2027, aiming for 20 December"; a year only when it
  isn't this year, a date never split over two lines), the counts, "659 letterboxes to go, dotted on the map" in orange
  ink at 600, and the block *Plan a walk here*. ‹ Outreach when opened from the Outreach page, ‹ What's been done
  otherwise.
- **Who we're praying for** (`/outreach/praying-for`): the masthead, campaign `FilterChips` when there's more than one
  campaign, then one `ListGroup` of `ListRow`s with the prayer icon: the first name (with *Yours* and *Answered* pills),
  the point clipped to two lines (`SubtitleLines`), the day at the right; newest first. Its row on the Outreach page is
  the first of the links, above My outreach. A row opens the point's page: the first name in the masthead with "Met
  yesterday by Sam S.", the point at lead size, the answer under a hairline, a `FactList` (What we did, Campaign), and
  for your own *Yours to look after*: *Mark it answered* as the one wide button with *Take it off the list* in its ⋯
  (owner's pick C, 2026-11-19, `.impeccable/mocks/outreach-prayer/`).
- **Your walk** (`/outreach/walk`, solid top bar): the map full width (38% of the screen, at least 14rem), framed on
  the walk, connectors as round dots, a long walk dotted and labelled, recent coverage and the start; then the figures (distance and time at headline size,
  letterboxes, bundles and *back by* in a caption), the reach note in a sand box with its two ways to get more as link
  buttons, warnings as `Notice`s, and *Start the walk*. *Change the walk* holds the length, letterboxes or doorknocking,
  *I'm walking with someone*, where you start (tap the map, or find a street in a `Sheet` with a `SearchField`), and what
  you carry: a row (the campaigns, what's handed out) opening *What you're carrying*, a `Sheet` of `ToggleRow`s (turning off the last one
  leaves it on and says "Keep at least one on"); doorknocking opens *What you're knocking for*, one campaign in
  `Segmented Rows`. Either redraws the plan at once (owner, 2026-11-17, #113). Empty
  states say why there's no plan (no location, no maps yet, outside the area, getting the map, no street near).
- **Walking** (`/outreach/walking`, a full-screen task: `Page Focused` with a solid top bar, so the tab bar steps aside
  while a walk is on and ‹ Outreach is the way back, the walk carrying on): the map fills everything under the top bar
  (`outreach-walk`), centred on you at street level while it follows you. Along its top, one `MapChipStrip`: the time
  (tap to pause; *Paused · Carry on* while paused), *Letterboxing* as a filled aqua chip while it's on or a *Start
  letterboxing* chip while it's off (one tap), and *Follow me* once the map is dragged. **The bar** (`outreach-bar`)
  floats over the map's foot, inset and above the home indicator, on the surface colour with the map's float shadow:
  what you just marked with *Undo* (12 seconds), a line if location is off, the street at title size with the distance
  (of the plan's) at the right, on a planned walk the side, letterboxes to go and the next turn with its arrow over the
  orange `ProgressTrack`, then the marks: **+ Spoke** and **+ Handed out** as two 4rem buttons and a ⋯ `Menu` beside
  them. ⋯ holds every negative and the rest: *At a door*, *No junk mail* (while letterboxing), *Not a home, or wrong on
  the map*, *Skipped this bit* (planned walks), *Stop letterboxing*, then *Follow me* or *Stop following me*, then
  *Finish the walk*. With no map yet, the chips and bar sit on plain map land.
- **Spoke to someone** (`ConversationSheet`): + Spoke counts it at once and opens a short `Sheet` (*Counted. Add what
  happened if you like.*): *What happened* as wrapping `ToggleChips`, *Their first name*, and a link *A prayer point, or
  get in touch* that opens the prayer point, *They'd like someone to get in touch*, then consent and the phone or email.
  On a walk, closing it keeps what was typed. *At a door* (`DoorSheet`) offers *Spoke with them* (which opens the same
  sheet for that door), *Knocked, no answer* and *They want nothing to do with it* (explained, then *Don't come back
  here*). *Tell staff about this place* (a stacked `Segmented` reason, a required note, an optional photo, *Send for
  review*) asks before losing what was typed.
- **The end** (`WalkEnd`, on the walking page once finished): the walk on the map, framed, with one card over its foot in
  the bar's place (`outreach-bar--end`): *Well walked* (or *Thanks for knocking*) at headline size, the good news in one
  line at title size, distance · time · what you carried, a car line when part was driven (left out, the dotted line),
  a `Notice` if parts are waiting to send, on a planned route with streets left the *Finish the rest another day*
  `ToggleRow` (on by default; see *Finish your route*), a *Check the streets* row saying how many are ticked (the switch
  and the row share one hairline), and the `SaveBar` with *Keep walking* and *Save the walk*. *Check the streets* is a `Sheet` of the streets as a line of stops, each a
  `ToggleRow` to untick, and *Done*.
- **Finish your route** (#54; the owner's pick *Choose to keep it when you finish*, `.impeccable/mocks/outreach-resume/`
  card B, 2026-12-13; brief `.impeccable/surfaces/outreach-finish-the-rest.md`). The rest of a day route or Walk now plan
  is kept on the phone only, for 7 days; nothing is held, so its streets stay open to anyone and those walked meanwhile
  drop out.
  - *On the end card:* the switch's description carries the real count and date, and swaps when flipped: on, "Keeps the
    other 23 letterboxes for you till Sun 20 Dec. Carry on from the Outreach page; others can still walk them."; off,
    "The other 23 letterboxes stay open for someone else." (doors when doorknocking; one letterbox reads "the other
    letterbox … walk it"). No switch on a just-walking walk or a route walked to the end.
  - *On Outreach:* one `Card Tone="Masthead"` per kept route, titled *Finish your route*, above the start box: "{the
    streets} · 23 letterboxes left · kept till Sun 20 Dec" (each fact kept whole) and *See the rest* as a block
    `OnMasthead` button. A kept Walk now route is named by its streets.
  - *The rest* (`/outreach/rest/{id}`, solid top bar *Finish your route*, ‹ Outreach): the map on top (`outreach-plan-map`)
    with the rest in the walk's aqua and a start marker labelled *The rest starts here*; the route's title (its streets);
    the figures line ("23 letterboxes left · about 1.1 km · 20 min · Take 1 bundle of 50"), each fact unbroken
    (`OutreachPhoneWords.Fact`); the `CoverageKey` *Walked lately by anyone* only when grey walked stretches are on the
    map; a caption sentence (`outreach-rest__note`, ink 2, 65ch) on when you started and which street the rest starts
    at; *I'm walking with someone* when doorknocking in pairs; *Start the rest* as the one block primary (disabled with
    a `Notice` while another walk is on); *The streets left* as `ListRow`s (sides · letterboxes); and at the foot, apart
    from the primary so a thumb aiming at it can't hit it, a quiet block *Let this route go* with "Otherwise it waits
    till {date}. The streets stay open for someone else either way." under it. Empty states: getting the map, nothing
    left (*Done with it*), and gone after the week.
- **Log tracts** (`LogOutreachSheet`, from Outreach and My outreach): a `Sheet` with *Tracts handed out*, *For* (only
  with more than one campaign), *When* (a `SelectField` of recent days, not a calendar) and *Add a conversation*, which
  opens the conversation sheet and lists what was added as rows.
- **The Live Activity** (iOS, the `WalkActivity` widget extension, SwiftUI; *Turn sign*,
  `.impeccable/mocks/outreach-live-activity/`, 2026-11-17, its buttons cut to two on 2026-11-19): a walk on the Lock
  Screen and in the Dynamic Island, built from the walking screen's own words (`WalkActivityWords`). **Lock Screen**
  (the masthead's navy): a top line in white at 76% (the status left, the totals right, tabular); a 58pt white sign at
  24% radius holding the next turn's arrow in navy (footprints on a Just walk or while finding you, a tick at the end,
  a flag on the last street; beige when paused) beside the street in Montserrat Bold 22, the side line (on a planned
  walk with *· 13 to go*; *Paused ·* first when paused) in SemiBold 14 and the next turn in beige Regular 12.5; then
  **+ Spoke** and **+ Handed out**, two 48pt capsules in white at 14% sharing the row. Pause and Finish live in the app.
  Each button runs the screen's own action (`WalkActions`). A mark replaces the top line with its line and an
  underlined *Undo* for 12 seconds; text is capped at xLarge; in Always-On the sign turns to an outline; a stale card
  reads *Open the app to keep marking streets*. **Dynamic Island** (on black): held open, the sign in bright aqua
  (white at 16% when paused), street and side, the count to go at the right (a 44pt bright aqua *Undo* in its place
  for a mark's 12 seconds, away from the marks), and the same two buttons in white at 16%; compact, the arrow and
  count with the street (*Paused* while paused); minimal, the arrow. The whole card opens the walking screen. Fonts
  ship in the extension and icons are generated from `IconPaths.cs` (`tools/ios/walk-activity-icons.py`).
- **An outreach day** (`/outreach/days/{id}`): masthead with the campaign and when, a `FactList` (meet at, what it is,
  what's handed out), the day's note, *How the day is going* for leaders, and the routes as `ListRow`s: the route's
  number in a 34px disc of its colour, its name, distance · time · letterboxes in tabular figures, then who's on it
  ("Sam and Jo are on it", or *Open: no one on it yet* in deep aqua) and a *Yours* `Pill` on your own. **A route** (`/outreach/r/{code}`, the QR's link): the map with the route and the meeting
  point, the route's title and figures, *Start this route*, *Who's taking it* (first name and *I'll take this route*),
  and its streets.
- **My outreach** (`/outreach/mine`): the masthead, a waiting line with *Try again* if anything hasn't sent, the good
  news in one line over the totals and *Log tracts*; then *People you spoke to* and *Tracts you logged*, newest first,
  as `ListRow`s that open the conversation sheet or the log sheet to change them, each with ⋯ *Change* and *Delete*
  (asking once in a `Sheet`, the red action on top); then *Your walks* as rows.
- **Offline maps**: a masthead page; each region a row with its size and Keep or Remove.
