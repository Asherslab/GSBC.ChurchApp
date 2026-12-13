# Outreach

Status: interviewed 2026-11-14 (*The interview*, below: it supersedes the draft where they differ); being built from
2026-11-14 in stages. **Outreach v2** interviewed 2026-11-18 (its own section, below; it wins where it differs, and has
the build plan). Draft 2026-10-27. Extends [SPEC.md](../../SPEC.md). A POC is in the PWA spike
(`spikes/app-poc`, More → Outreach and the Hub tile): its engine and planner tools are the starting point, its rough
edges are not.

## The interview (owner, 2026-11-14)

The owner: "The POC was decent, but it definitely had some rough edges and felt very POC." Two parts:

**A) Casual outreach.** "An app user has X amount of time, or wants to go for a walk for X amount of km. Opens the app,
goes to outreach, and wants to walk from where they are (most likely), maybe a select from location they're driving to
... The app gives them a route, and they start walking while the app has a continuous interaction throughout the walk.
needs to be able to handle the user not constantly interacting (shouldn't have to tick off every house, etc), but should
allow marking houses / etc as makes sense." The heart of it is **a shared record with the church**: what has been
outreached, how recently and how much, so casual walks quietly collaborate by avoiding recently done streets. "Sometimes
(especially if a user is frequently walking around their house area), the area around is already outreached, in which
case, the app will need to advise them about that and where to go to start."

**B) Planned outreach.** A monthly outreach Saturday with pre-planned routes, in pairs. Today a ministry member
screenshots Google Maps into Illustrator and draws each route by hand ("That's a lot of work"). People arrive, get a
paper map with a QR code to a PDF copy; **the QR code now opens the route in the app**, and walkers are asked to use it
so the church can see which parts of each route did or didn't get done.

Decided:

- **Tracking: GPS marks streets.** While a walk is on, the phone's position marks each street side as covered as you
  pass it, including with the phone locked in a pocket (iOS background location for the length of a walk only, started
  and stopped by the walker). Nobody ticks houses; you can correct the record at the end.
- **Marks along the way:** No junk mail; Spoke to someone (a count, nothing about the people); Not a home / wrong on
  the map (a report for staff review); Skipped this bit (stays open for someone else even though you walked past it).
- **Start:** from here by default, or anywhere (search an address or drop a pin, e.g. where you'll park). When the
  streets around you are already done, the app says so and suggests the nearest good start and how far it is.
- **Rest period: configurable, default 3 months.** An admin **settings screen** holds this and the other tunables
  (pace, seconds per letterbox, bundle size, connector limits …), and an admin **coverage map** shows
  everything recently done and lets staff mark coverage expired by hand.
- **Outreach days:** printable route maps (one A4 PDF per route: the route drawn, start and meeting point, letterboxes
  and bundles, a street list and the route's QR code), replacing the Illustrator work; the **QR opens the route** in
  the app ready to start (a web page with the map without the app); a **live day board** for organisers (claimed or
  not, progress, what's done, so late arrivals go to gaps). People pick routes themselves; no pre-assigned pairs.
- **Planners:** Outreach is a **ministry**; its leaders (a role) plan days and routes in the admin panel; on the phone
  they see the day and the live board.
- **Areas: both** a coverage map (what's open and what's done, which casual routes aim at) and saved, named areas
  planners can reuse.
- **Sign-in optional.** Anyone with the app can walk, visitors on a day included. Signed-in walkers' totals are
  **counted by name, with an opt-out** (one switch; then counted anonymously), so the church can recognise people who
  do a lot (prizes, competitions); leaderboards are a per-campaign switch for staff. Which streets someone walked is
  never shown to others, only totals; each walker sees their own history.
- **Campaigns.** A campaign is what's handed out and where: *General outreach* (always on), *Carols 2026*, a mission
  like Gympie or the south side. Each has its own flyer, dates, area and **its own coverage**, so a carols drop ignores
  general coverage and the other way round. Outreach days and casual walks belong to a campaign; the app picks the
  active one near you and you can switch. **A walker may carry more than one campaign at once** (carols flyers and
  general tracts): the walk then records coverage for each. No junk mail and the doorknock "hostile" mark are shared
  across campaigns.
- **Data area:** about **20 km around church** by default, cut into **regions**; a campaign far away (Gympie, the south
  side) adds its own region. A phone downloads the region it's walking in automatically and the active campaign's
  region before an outreach day; *Offline maps* lets anyone keep or remove regions, with sizes.
- **Map tiles: self-hosted.** One static PMTiles file (vector map) per region, stored in R2 and read by HTTP range
  requests from the media host; the owner approved this path (AGENTS.md). Styled to the church brand; works offline.
- **Doorknocking: planned in now.** A doorknock walk has its own pace per door, pairs required, and a
  check-in at start and finish. At a door: *Knocked, no answer* (so a later doorknock can try again, never shown as
  anything about the household); *Spoke, follow-up wanted* (a first name and contact details only with their consent,
  sent to the outreach leaders' inbox); *Hostile*: "wants absolutely nothing to do with it", not merely dismissive;
  that address is then skipped for doorknocking and letterboxing.
- **Reporting:** the coverage map with expiry; totals over time (letterboxes, km, walks, conversations, per week, month,
  outreach day and campaign); each walker's own history.

## Outreach v2 (interviewed 2026-11-18)

The owner tried Outreach in UAT on the admin panel and their phone and sent ten ideas (UAT feedback #39–#45, #47–#49;
#46 is a bug fixed on its own). This section is the design for them; it wins over anything earlier in this doc where
they differ. The owner's answers are theirs; *Claude's default* marks what the owner hasn't decided and may change.
Nothing here is built yet: *Building v2* at the end is the plan.

### Where things stood (checked in the code, 2026-11-18)

| # | The owner asked | What was there |
|---|---|---|
| 39 | Seed outreach from old records | Nothing: coverage comes only from walks, and coverage over a year old is deleted |
| 40 | Letterbox and doorknock in one walk | A walk is one `WalkMode`; *At a door* shows only on a doorknock walk |
| 41 | Coverage in the app | The phone draws streets done recently faintly on a walk's plan only; the coverage map is admin only |
| 42 | Tracts handed out without a walk | Nothing: the only record of outreach is a walk |
| 43 | Track everything whether a leaderboard is on or not | Already true for walks: totals, Numbers and *My outreach* count every walk; the switch only publishes `outreach.leaderboards`, and **the phone shows no leaderboard anywhere** |
| 44 | Record single conversations during the week | *Spoke to someone* is a count on a walk; *Spoke, follow-up wanted* (doorknocking only) keeps a first name, contact and note with consent |
| 45 | "Who are we praying for" from those | Nothing; Prayer (the pastoral team and the prayer wall) is separate and dropped contact details on 2026-11-16 |
| 47 | Campaigns define the areas they're for | `Campaign.Area` (polygon) and `Regions` are in the contract and saved by the server, but **the admin panel has nowhere to set them** (the form passes them through; the card always says *No area yet*) and **the phone ignores them** (it doesn't pick the campaign near you, as the 2026-11-14 interview meant) |
| 48 | Goals; boundaries drawn as lines (a river) | Neither: every area is a polygon drawn by clicking corners |
| 49 | Freeform walking, like Strava | Every walk starts from a plan (`WalkStart` carries the plan's summary); the follower already marks whatever streets you actually walk, plan or not |

### The owner's answers (2026-11-18)

- **Old records (#39) are paper maps marked by hand.** Seeding gives **old coverage plus saved areas**: streets get their
  real "last done" date, so the coverage map shows the history and anything inside the rest period is avoided, and the
  areas the church used become saved areas. Staff put it in by **marking streets done on a date, on the map** (the
  same tools as *Mark as not done*).
- **One walk does both (#40):** letterboxing is on by default and *At a door* is always there, on any walk (planned,
  freeform, a day's route). Choosing doorknocking when planning only changes the pace the route is sized by.
- **Coverage on the phone (#41), for everyone with the app,** read only: what's done recently and what's open, for the
  campaigns you carry, and goals; never who walked it.
- **Tracts handed out without a walk (#42)** are a quick *Log outreach* entry from the Outreach page: how many, which
  campaign, when (today by default), and optionally a conversation. No place is kept.
- **Leaderboards go (#43).** The owner: "we're going to remove the leaderboards. instead - everything is totaled and
  tracked, and we'll make dashboards out of it as needed/desired later on. delete nothing historical, keep it all. i'll
  likely point my metabase instance at the DB". And on contact details from follow-ups: **keep those too**. *Count me
  by name* goes as well: **signed-in walkers are always counted by name** (staff see who did what).
- **A conversation (#44)** keeps when, the campaign, what happened (shared the gospel, invited to church, prayed with
  them, other), an optional first name and an optional short note or prayer point. No address or contact, unless they
  asked to be contacted.
- **The prayer list (#45) is the whole outreach ministry's:** every conversation with a prayer point is on it, for
  members of a ministry running outreach, **on the phone and in the admin panel**. Points stay until **admins retire
  them**, and admins decide how far back the list reaches ("let admins decide when they retire them, how long back
  that time, etc.").
- **Follow-ups are admin only** (owner: "follow ups is admin only, but should likely include the prayer list stuff, etc
  if that makes sense?"): they're worked in the admin panel, beside the prayer list.
- **A goal (#48) is either kind,** an area to cover or a number to reach, **with an optional date**. A number counts
  letterboxes, tracts handed out (letterboxes plus tracts logged) or conversations.
- **Boundaries are lines that cut (#48):** draw a line (along the river, a highway) across an area; the side you pick is
  kept. Drawn by clicking points, snapping to the map's streets and water where close; saved lines can be reused.
- **A campaign's area (#47) is set on the map and steers the phone:** inside it the campaign is offered, Walk now
  prefers its open streets, and its coverage and progress are measured over it. Outside it the campaign can still be
  carried.
- **A freeform walk (#49) marks streets only while *Letterboxing* is on:** on, streets you pass are marked done as on any
  walk; off, you're just walking (a commute), and tracts handed out and conversations still count. Pause for driving as
  now; fix it at the end.
- **Metabase:** the owner left the shape to Claude ("whatever you recommend based on the schema"): *Reporting*, below.

### Ways of doing outreach

Three ways in, one walking screen, and one entry for outreach that isn't a walk:

| | Starts with | Streets marked | Ends with |
|---|---|---|---|
| **Walk now** | A plan: time or distance, from here or a place | While *Letterboxing* is on | The line of stops, as now |
| **Just walk** (new, #49) | Nothing: Start | While *Letterboxing* is on | The streets the app saw, to untick |
| **A day's route** | The route | While *Letterboxing* is on | The line of stops |
| **Log outreach** (new, #42) | A sheet | None | Saved at once |

- **Just walk** (*Claude's default* name, for the decision page to settle): Start from the Outreach page, no plan, no
  route on the map; the map follows you and shows what's open and done around you (the coverage of the campaigns you
  carry). Everything else is the walking screen and Live Activity as they are.
- **Letterboxing on or off** is a switch on every walk (and a button on the Live Activity), on to start (*Claude's
  default*; the decision page may make Just walk ask). Off, the follower still counts distance and time but marks no
  street done and the walk's line is drawn plainly, not as delivered.
- **Driving and buses are left out by themselves** (*Claude's default*): today the server flags a whole walk as doubtful
  when it averages faster than the fastest setting (9 km/h), and a commute with a drive in it would trip it. The phone
  now leaves out any stretch between fixes faster than that (it isn't walked, isn't counted in metres and marks
  nothing), shows it on the end screen as "Driven or on transport, not counted", and the server's check stays as it
  is. Pause still works.
- **Crossing regions:** a planned walk stays in one region. A Just walk may go further (a commute): when you leave the
  region's bounds the phone switches to the region you're now in (downloading it if needed and allowed), and each piece
  names its region (*Claude's default*; regions overlap by 2 km, so nothing is lost at the seam).
- **At a door, on every walk (#40):** *At a door* sits beside *No junk mail* and *Spoke to someone* on every walk, and on
  the Live Activity it's always there. A walk's `Mode` stays only as the pace a plan was sized by; a doorknock plan still
  asks for pairs when settings say so. A walk that recorded any doors counts as doorknocking in Numbers as well as
  letterboxing.
- **Tracts handed out on a walk** (*Claude's default*): a *Handed one out* count on the walking screen's ⋯ (not
  a main button: letterboxes are counted from streets), so a commute with letterboxing off can still say "gave out 6".
- **Log outreach** (#42): from the Outreach page and My outreach. Tracts handed out (a number, 0 allowed), the campaign
  (the ones you carry, first by default), the day (today, or back up to a week), and *Add a conversation* (the same
  sheet as on a walk). No place. Sent through the outbox with a phone-made id; it shows in My outreach and counts in
  Numbers, goals and Reporting. The sender can change or delete it from My outreach (create means delete).

### Conversations and the prayer list

- **A conversation** (`Conversation`, a record of its own): a phone-made id; when; the campaign; the walk it was on, if
  any, and the address only when it was at a door; **what happened**, one or more of *Shared the gospel*, *Invited them
  to church*, *Prayed with them*, *Other*; an optional **first name**; an optional **note or prayer point** (300
  characters, *Claude's default*). Recorded from a walk (*Spoke to someone* opens the sheet; one tap with nothing filled
  still counts, as now), at a door (*Spoke with them*), or in *Log outreach*. *Spoke to someone* on the Live Activity
  stays one tap: it counts a conversation with nothing filled, which the walker can fill in from My outreach later
  (*Claude's default*).
- **They'd like someone to get in touch** is a tick on any conversation, not just at a door: then a phone or email is
  asked for, kept only when *They agreed to be contacted* is on, as now. That's a **follow-up**.
- **Who sees what:**

  | Who | Sees |
  |---|---|
  | The walker | Their own conversations, in My outreach (`outreach.mine`) |
  | Members of a ministry running outreach (`outreach.prayer.view`, new) | **The prayer list:** each conversation with a prayer point, its first name, what happened, when, the campaign and who wrote it ("Sam S."); never contacts or addresses |
  | `outreach.review` | Follow-ups with their contact details, in the admin panel only; retiring prayer points |
  | Reporting (Metabase) | Every conversation, without contacts (*Reporting*) |

  `outreach.prayer.view` is a ministry permission given to the ministry's Team, Leader and Admin roles (Team is how
  Ministries names members; `AddToSystemRole`, as today). *Claude's default*: a member sees the list at every ministry
  running outreach they belong to (they share one set of campaigns, so one list).
- **The prayer list** (`outreach.prayer` feed, audience `outreach.prayer.view` at the ministry): on the phone, *Who we're
  praying for* on the Outreach page for those who hold it (read from Sync, works offline); in the admin panel, on the
  Follow-ups tab beside follow-ups. Newest first; filter by campaign.
  - **Retired by admins** (`outreach.review`): *Retire* takes a point off the list (kept, not deleted); *Bring back*
    restores it. The walker can retire their own (*Claude's default*).
  - **How far back the list reaches** is a setting (*Prayer list shows the last …*, default 6 months, *Claude's
    default*); older points leave the list and stay in the database.
  - *Answered* (*Claude's default*: a point can be marked answered by its walker or an admin, with an optional line, and
    stays on the list marked so until retired).
- **Follow-ups** (`outreach.review`, admin panel only): the Follow-ups tab lists every follow-up (open first, then done)
  with what happened, the prayer point and the contact; *Mark followed up* as now. The leaders' notification stays and
  opens the admin panel's Follow-ups (*Claude's default*). **The `outreach.follow-ups` feed stops syncing to phones**, so
  no contact details sit on anyone's phone (*Claude's default*, from "admin only"). The walker still sees their own
  conversation in My outreach, without the contact once sent (*Claude's default*).
- **Prayer and the outreach prayer list stay apart** (*Claude's default*): Prayer is people asking the church to pray for
  them (the pastoral team, the wall, approved by staff); the outreach list is the ministry praying for people they've
  met, who never asked the app for anything. Mixing them would put strangers' names in front of the church without their
  say. Later, if wanted: a leader's *Ask the church to pray* turns a point into a Prayer request written at the desk
  (Prayer's existing *Writing a request at the desk*), with no name, through Prayer's own approval.
- **Deleting an account** (`IPersonData`): their conversations stay, without who wrote them (the list shows "Someone
  from the team"); their logged outreach stays in totals without them. **The person met is not an account**, so
  nothing about them is forgotten by itself (owner: keep contacts too); staff delete a follow-up or conversation by hand
  from its ⋯ if someone asks (create means delete).

### Goals (#48)

- **A goal:** a name; a campaign or *any campaign* (*Claude's default*: any, unless chosen); **an area, a number, or
  both**; an optional start date (default the day it's made) and an optional target date.
  - **An area goal's progress** is the share of the area's letterboxes done **at least once since the goal started**,
    by any walk of its campaign (or any campaign), so it keeps climbing past the rest period. Old records marked done
    before the start don't count toward it (*Claude's default*).
  - **A number goal** counts letterboxes, tracts handed out (letterboxes plus tracts logged) or conversations since its
    start.
  - With a target date, it says whether it's on pace ("62% · on pace for 30 June").
- **Where it shows:** the admin panel's Map tab (a *Goals* job: list, draw, progress on the map) and Campaigns (a
  campaign's goals in its record); the phone's Outreach page (active goals with their progress) and the coverage view
  (the area's streets still to do). How it looks is for the decision page.
- **Steering walks** (*Claude's default*): Walk now plans as it does; when nearby is done, *Start where there's more*
  prefers a start inside an active area goal, and the phone's coverage view shows the goal's streets not done since it
  started. No goal ever overrides the rest period.
- **Worked out on the server** by the keeping job (every 15 minutes), with the route engine over the regions' street
  files (the server reads them from the media bucket as the admin panel does), and published in `outreach.goals`
  (everyone). Coverage is now kept for good (*Keeping everything*), so a goal can look back as far as it needs.
- **Finishing and deleting:** a goal is done when it reaches its target (it says so, and stays shown for 14 days,
  *Claude's default*); staff can delete a goal from its ⋯ (its coverage and walks are untouched).
- **Permission:** `outreach.plan` (planning work, admin panel only).

### Lines that cut an area (#48)

- **Every polygon drawn on the admin map** (a goal's area, a campaign's area, a saved area, a skip area, a day's area)
  gets **Cut along a line** in its drawing bar: draw a line across the shape by clicking points, or pick a saved line;
  then click the side to keep. Points snap to a street or a river's edge within about 12 pixels (from the base map's
  own lines, *Claude's default*). The result is stored as an ordinary polygon, so nothing that reads areas changes.
- **Saved lines** (`Boundary`: name and points, `outreach.plan`) can be saved from the cut and reused: "Brisbane River"
  drawn once cuts every area after. Deleting a line leaves areas cut by it as they are.
- **Map squares stay squares** (*Claude's default*): a region is a square of map files; a line can't make a phone
  download half a square. A goal or campaign area cut by the river is what reaches walkers.

- **Built (2026-11-18, slice C, in Platform.Ui):** the owner's answers on the interview: points are **straight between
  clicks** (each click snaps; no tracing along the river), **one piece is kept**, and a line that stops short is
  **carried on straight to the edge**. The owner picked *Keep this side* on each piece with saved lines drawn on the map
  (`.impeccable/mocks/map-cut-line/`, design question 8). Saving a line and the `Boundary` records are slice G's: the cut
  hands back the line and which saved line was used. How it looks and works: [maps.md](../design/maps.md), *Cutting an
  area along a line*.

### Campaign areas (#47)

- **Set on the Map tab:** the campaign's record gets *Draw its area* (or *Use a saved area* / *Use a goal's area*),
  which opens the Map tab drawing it, with the line cut above. Regions are no longer picked by hand: a campaign's
  regions are the squares its area touches (worked out on save; `Campaign.Regions` stays, filled by the server, and
  `IRegionUses` reads it as now). Clearing the area makes it a campaign for anywhere again.
- **On the phone:**
  - **Offered where it applies:** on the Outreach page, when you're inside the area of an ongoing campaign you don't
    carry: "You're in the Carols area. Carry Carols invitations too?" with *Carry it* (*Claude's default* words). Not
    shown again for that campaign that day once dismissed.
  - **Walk now prefers its streets:** for a campaign with an area, a letterbox outside the area counts as already done
    for that campaign, so carrying only Carols plans inside the Carols area, and carrying Carols and General walks where
    either is open. (In the engine, one rule where openness is worked out.)
  - **Its region comes first:** the phone keeps an ongoing campaign's regions when the campaign is carried (as for an
    outreach day's region).
- **Coverage and numbers** for a campaign with an area are measured over its area (the admin coverage figures, goals).

### Coverage on the phone (#41)

- **For everyone with the app,** from the Outreach page (*See what's been done*, *Claude's default* words): the map of
  where you are, each street side drawn as done recently (fading over the rest period, as in the admin panel) or open,
  for the campaigns you carry (switchable there), the active goals' areas, and your own walks lightly if you choose.
  Never who walked a street. No junk mail, hostile and skip marks are not drawn (*Claude's default*: they're for the
  walking screen at the letterbox).
- **Read from Sync only:** the `outreach.coverage`, `outreach.goals`, `outreach.campaigns` feeds and the region's
  streets file the phone already keeps. Offline it shows what it has, with when it was last updated.
- **From the map,** *Walk from here* plans a Walk now from the place you tap.

### Old records (#39)

- **Mark as done on a date** joins *Mark as not done* in the Map tab's Coverage job (`outreach.coverage.expire`, renamed
  in the UI *Change what's done*; *Claude's default*: the same people who can undo coverage can add it). Choose the
  campaign and the date (in the past), then click streets, brush along them or draw round them (the same tools); the
  rail says how many sides and letterboxes. *Save as a saved area too* keeps the shape drawn as a named saved area.
- **Stored as coverage** with source *From old records* (`CoverageSource.OldRecords`) and a batch id; each batch is listed
  in the job ("Albany Creek, March 2025 · 412 letterboxes · entered by Sam") with *Delete* in its ⋯, which takes
  exactly that batch away (create means delete).
- **It counts as coverage** for the rest period, the coverage map and the phone, like a walk on that day. It is **not a
  walk**: no walker, no totals in Numbers' walks or a person's history; Numbers shows it apart as "from old records"
  (*Claude's default*), and Reporting has it as its own source.
- Only streets inside built regions can be marked (the streets must be on the map); the paper maps' areas outside them
  need a map area first.

### Keeping everything (#43)

The owner: "delete nothing historical, keep it all". What the code deletes today, and what changes:

| Today | From v2 |
|---|---|
| Coverage over a year old is deleted | Kept. Feeds still carry only the rest period |
| *Knocked, no answer* deleted after the rest period | Kept; only the rest period's reopen doors |
| No junk mail marks expire after two years | Kept as history; a mark older than the setting stops skipping (as now) but isn't deleted |
| Done follow-ups deleted after 90 days, open after a year | Kept, contacts too (owner) |
| Resolved reports and their photos deleted after 90 days | Kept, photos too |
| Claims deleted when the day ends | Kept (off the feed when the day ends) |
| Deleting a campaign deletes its coverage, no-answer doors and past days | *Claude's default*: deleting a campaign takes it out of every list, feed and choice, and keeps its history (coverage, days, walks) under its name in Reporting and Numbers ("Carols 2025, deleted") |
| Leaderboards and *Count me by name* | Gone (below) |

- **What still deletes:** what staff delete by hand from a ⋯ (a report, a follow-up, a conversation, a skip, an old
  records batch, a goal, a line), which is what create means delete asks for; and a deleted account's link to its
  walks, conversations and logs (`IPersonData`, required by the app's rules).
- **Settings that only deleted** (how long done follow-ups are kept) go; *how long No junk mail marks skip* stays.
- **A timelapse later** (owner, 2026-11-18: "we do not at all need to build it now ... church might want to do
  something like a timelapse video to show the progress the church made on the map"). Not built; the data must allow
  it. Coverage is one row per walk's stretch with its date (`CoverageRecord.At`), never merged into "newest only" or
  overwritten, and old records carry the map's date, so the map can be replayed day by day. Streets are stable
  OpenStreetMap keys, so they draw from today's region files. Keep it that way: no change may aggregate, overwrite or
  thin out coverage rows. Walks' GPS tracks aren't kept and aren't needed for it.

### Leaderboards and *Count me by name* go (#43)

- Gone: the campaign's *Show a leaderboard* switch and `Campaign.Leaderboard`, the `outreach.leaderboards` feed (its
  records published as deleted so phones drop them), the leaderboard job, Numbers' line on which campaigns show one;
  `Counting` (`CountingSave`, `YourCounting`) and *Count me by name* on My outreach.
- **Signed-in walkers are always counted by name** (owner). A walker who had turned it off is named from the change
  (*Claude's default*: the release note says so; the Settings group *Counting* goes). Signed-out walks stay anonymous,
  as there's no name.
- Numbers keeps its walkers list (everyone signed in, by letterboxes) and gains tracts logged and conversations.

### Reporting (Metabase)

*Claude's default* (owner: "whatever you recommend based on the schema"):

- **A `reporting` schema of plain views,** made by migrations and kept working across them (a test reads every view after
  migrating): `reporting.outreach_walks` (one row per walk: when, campaigns, mode, letterboxing share, metres,
  letterboxes, doors, conversations, tracts, day, route, walker's name or blank), `reporting.outreach_coverage` (per
  street side, campaign, date, source, suburb, region), `reporting.outreach_conversations` (what happened, campaign,
  when, first name, prayer point, follow-up wanted and done; **no contact details**), `reporting.outreach_logged`,
  `reporting.outreach_days`, `reporting.outreach_goals` (with progress), `reporting.outreach_campaigns` (deleted ones
  included). Names are people's display names, never emails.
- **A read-only login** (`reporting_reader`) granted `SELECT` on the `reporting` schema only. Other features can add
  their own views later.
- **Connecting Metabase** in UAT and production (the cluster, the login's password as a secret) is the owner's: nothing
  in this repo touches the cluster.

### Hard rules, checked

- **gRPC only:** every new call is a gRPC method; no new HTTP path.
- **The app reads through Sync and writes through the outbox:** conversations, logged outreach, retiring one's own
  prayer point and freeform walks' pieces go through the outbox with phone-made ids; the coverage view, goals, the
  prayer list and campaign areas come from feeds. No new direct calls.
- **Access:** `outreach.prayer.view` (new) for the list; `outreach.review` for follow-ups and retiring;
  `outreach.plan` for goals, lines and campaign areas; `outreach.coverage.expire` for old records.
- **Create means delete:** logged outreach, conversations, goals, lines and old-records batches each have a delete.
- **Where tools live:** goals, lines, campaign areas, old records and follow-ups are admin only (planning, and the owner
  for follow-ups); the prayer list is on the phone because praying is the ministry's day-to-day.

### Design questions for the decision pages

Each build station puts its own on the impeccable decision page (never in chat):

1. **Starting outreach on the Outreach page:** how *Just walk*, Walk now, today's outreach day and *Log outreach* sit
   together (and the campaign offer).
2. **The walking screen with *Letterboxing* off and *At a door* always there:** where the switch lives, how a walk that
   isn't letterboxing looks on the map, *Handed one out*, and the Live Activity's buttons with a fifth action.
3. **The conversation sheet** (on a walk, at a door, in Log outreach): what happened, first name, prayer point, *They'd
   like someone to get in touch*, one-handed.
4. **The end of a Just walk:** the streets seen with no plan to compare to, and the driven stretches left out.
5. **Coverage on the phone:** how done and open read on a small screen, the campaign switch, goals over it.
6. **Goals:** a goal's progress on the phone's Outreach page and in the admin panel (card, ring, bar, map), and on pace.
7. **Who we're praying for** on the phone, and the Follow-ups tab with the prayer list in the admin panel.
8. **Cut along a line:** drawing the line, choosing the side, snapping, saved lines.
9. **Mark as done on a date** in the Coverage job, and the batches list.

### Building v2

Two waves. Wave 1's three slices run in parallel (they touch different projects); wave 2 starts once **A** and **B**
have merged, and its four slices run in parallel with the file boundaries below. Every slice: release note
(`added:` its date), tests for the real rules, impeccable for any UI.

**Wave 1**

- **A. Foundations v2 (backend, no screens beyond removals).** Contracts, records, migrations, services, feeds and
  rules for all of v2, so wave 2 never edits `OutreachMessages.cs`, `OutreachDbContext` or migrations at once.
  - Contracts (`Outreach.Contracts`): new files `OutreachConversationMessages.cs`, `OutreachGoalMessages.cs`,
    `OutreachLogMessages.cs`; `WalkPiece` gains `Letterboxing`, `Tracts`, `Region`, a freeform flag and `Driven`
    metres; `CoverageSource.OldRecords`; `OutreachPermissions.PrayerView`; feeds `outreach.prayer`, `outreach.goals`;
    `outreach.mine` adds conversations and logs; remove `Leaderboard`, `Counting`, `YourCounting`.
  - Api: `Conversations` (record, edit, delete, retire, answered), `LoggedOutreach`, `Goals` + `Boundaries` (save,
    delete), `OldRecords` (mark done on a date, list batches, delete a batch), the campaign area's regions worked out
    on save; `OutreachKeeping` stops every automatic delete in *Keeping everything*; campaign delete keeps history;
    `OutreachLeaderboards` and counting removed; follow-ups from any conversation; the follow-ups feed admin only;
    `OutreachPersonData` for conversations and logs; goal progress in the keeping job (calls **B**'s
    `GoalProgress`, so A stubs it behind an interface until B merges, or merges after B).
  - The `reporting` schema views and `reporting_reader` role (a migration, plus a test that every view reads).
  - Removals in the UI (no design): the campaign's leaderboard switch, Numbers' leaderboard line, *Count me by name*,
    the Settings *Counting* group and the done-follow-ups keep setting.
  - Projects: `Outreach.Contracts`, `Outreach.Api` (+ Data/Migrations), small edits in `Outreach.Admin` and
    `Outreach.App` for the removals; tests in the Outreach test projects.
- **B. Engine v2 (`Outreach.Routing` only).** The follower without a plan (Just walk), *Letterboxing* off (distance
  without marking), stretches faster than walking left out and reported, a region hand-over for a walk that leaves its
  region, openness masked by a campaign's area, `GoalProgress` (an area's letterboxes done since a date, from coverage),
  and *Start where there's more* preferring an active goal's area. Tests over the fixture. No screens; no other project.
- **C. Cut along a line (`Platform.Ui` map drawing).** The drawing bar's *Cut along a line*, snapping to base-map streets
  and water, choosing the side, the polygon clip, and picking a saved line (lines passed in by the caller). Gallery
  entry and DESIGN.md pattern-map row. Decision page: question 8. Projects: `Platform.Ui` (`wwwroot/map/`, the
  `MapSketch` drawing tools, `MapView`), the gallery. Doesn't touch Outreach.

**Wave 2** (after A and B)

- **D. Walking on the phone (#40, #42, #49).** *Just walk*, the *Letterboxing* switch, *At a door* on every walk,
  *Handed one out*, driven stretches on the end screen, region hand-over, the conversation sheet (with the follow-up
  tick), *Log outreach*, editing and deleting your own in My outreach, the Live Activity's buttons. Decision pages:
  questions 1–4. Projects: `Outreach.App` (`OutreachPage`'s start section, `PlanWalkPage`, `WalkingPage`,
  `MyOutreachPage`, a new `LogOutreachPage` or sheet), `Outreach.Client/Phone` (`WalkSession`, `WalkActions`,
  `WalkState`, `WalkCompanion`, `WalkPlans`), the iOS `WalkActivity` extension. **Owns `OutreachPage.razor`**: E and F
  add their cards through components D leaves a place for, or merge after D.
- **E. Seeing coverage and goals on the phone (#41, #47 phone side, #48 phone side).** The coverage view, goals on the
  Outreach page, the campaign offer, an ongoing campaign's regions kept. Decision pages: questions 5 and 6 (the phone
  half). Projects: `Outreach.App` (a new `CoveragePage`, a goals card component), `Outreach.Client/Phone`
  (`OutreachNearby`, `OutreachStore` for the goals feed, `OfflineMaps`/`OutreachLocations` for campaign regions).
  Adds its cards to `OutreachPage` as one line each after D merges (or D adds the slots).
- **F. People we meet (#44, #45 screens).** The phone's *Who we're praying for* (retire your own, answered), the admin
  Follow-ups tab with the prayer list (retire, bring back, answered, the *how far back* setting), Numbers' new totals
  (tracts logged, conversations, old records apart). Decision page: question 7. Projects: `Outreach.App` (a new
  `PrayerListPage`), `Outreach.Client/Phone` (a prayer list reader), `Outreach.Admin` (`FollowUpsDesk`, `NumbersDesk`,
  `SettingsDesk`'s one field). Its Outreach page link goes in after D.
- **G. The admin map v2 (#39, #47 admin side, #48 admin side).** The Map tab's *Goals* job and a campaign's goals in
  its record, *Draw its area* for campaigns, saved lines, and *Mark as done on a date* with its batches in the Coverage
  job; all using C's cut. Decision pages: questions 6 (the admin half) and 9. Projects: `Outreach.Admin` (a new
  `GoalsJob.razor`, `CoverageJob.razor`, `CampaignsDesk.razor`, `OutreachMap.razor`'s dock). Doesn't touch
  `FollowUpsDesk`, `NumbersDesk` or `SettingsDesk` (F's).

**Order and overlap:** A and B and C in parallel; A's goal progress waits on B's function (merge B first). D, E, F and G
in parallel; the only shared file is `OutreachPage.razor` (D's), and `OutreachStore.cs` (E reads goals, F the prayer
list: each adds its own reader class instead of editing the store's list, or they merge in turn). G and F both edit
`Outreach.Admin` but different components; `OutreachTab.cs` is left alone (no new tabs). The doc and
`docs/design/outreach.md` get each slice's decisions in its own subsection.

**For the owner, outside the repo:** connecting Metabase to the `reporting` views in UAT and production (the cluster and
the login's secret).

### Walking on the phone (built 2026-11-19, slice D)

Design questions 1–4 went to the decision page. The owner re-rolled the first hand ("while powerful, this feels
convoluted. I'd like these things to be more streamlined and simple. Positives should be *much* easier to put in than
negatives (no junk mail, etc)") and picked **The map and one bar** (`.impeccable/mocks/outreach-v2-walking/`, board E).
That replaces some of the defaults above:

- **Starting (question 1):** the Outreach page has one navy *Go for a walk* card with the *Letterboxing* switch on it
  (so the walker sees it before every start, the interview's "ask each time") and *Start walking*, which starts a Just
  walk where you are (`JustWalking`). Under it, *Plan a route* (the plan page, where the length is chosen) and *Log
  tracts*. The "Got an hour?" box and its length choice moved to the plan page. The card is hidden while a walk is on.
- **The walking screen (question 2), on every walk, planned or not:** the map fills the screen under a navy top bar.
  Chips along the map's top: the time (tap to pause; "Paused · Carry on" while paused), *Letterboxing* in aqua while
  it's on, or a *Start letterboxing* button while it's off, and *Follow me* once the map is dragged. One floating bar
  at the foot: the street and distance, a planned walk's side, letterboxes to go and next turn with its progress, then
  **+ Spoke** and **+ Handed out** as the two big buttons, and ⋯. ⋯ holds *Finish the walk*, *At a door*, *No junk
  mail* (letterboxing only), *Not a home, or wrong on the map*, *Skipped this bit* (planned walks), *Stop
  letterboxing* and *Follow me*. **Handed one out is a main button, not in ⋯** (the default above), and *At a door* is
  in ⋯, since the positives come first. Turning letterboxing on is one tap; turning it off is in ⋯. A Just walk's
  line is drawn as walked while letterboxing, plain grey (the walked colour) while not, and in dots where it was driven
  (`WalkTrack`).
- **At a door:** *Spoke with them* (first), *Knocked, no answer*, *They want nothing to do with it* (asks once).
  *Spoke with them* counts the door and the conversation and opens the conversation sheet with the address; the
  follow-up is the sheet's *They'd like someone to get in touch*, so the door sheet no longer asks for contacts itself.
- **The conversation (question 3):** half a sheet. *What happened* as four chips and *Their first name*; *A prayer
  point, or get in touch* opens the prayer point and *They'd like someone to get in touch* (then *They agreed to us
  keeping their details* and the phone or email). Every **+ Spoke** records a conversation at once (an empty one,
  with the walk's id), and the sheet fills it in, so a tap on the Lock Screen can be filled in from My outreach later.
  *Undo* takes the count back and deletes that conversation. Closing the sheet on a walk keeps what was typed.
- **The end of a walk (question 4), every walk:** the walk on the map, with one card: *Well walked*, the good news in
  one line (letterboxes, doors, spoken to, handed out), distance and time, "3.2 km driven or on transport, left out
  (the dotted line)" when there was any, *Check the streets* (a sheet with each street to untick: the streets the app
  saw on a Just walk, the plan's streets on a planned one) and *Save the walk*.
- **Log tracts** is a sheet from the Outreach page and My outreach: how many, *For* (the campaigns you carry first,
  only when there's more than one), *When* (today, yesterday or a day in the last week, as a choice rather than a
  calendar), and *Add a conversation* (the same sheet).
- **My outreach** lists *People you spoke to* and *Tracts you logged*, newest first, each opening to change it and
  with ⋯ *Change* and *Delete* (asking once; deleting a log deletes its conversations), then your walks. Totals add
  tracts handed out.
- **The Live Activity:** just **+ Spoke** and **+ Handed out** (the owner accepted Pause and Finish living in the app).
  A Just walk shows the street, "Letterboxing" or "Not letterboxing" and its distance and counts, with no "to go".

### The first real walk (UAT feedback, 2026-12-13, #50–#54)

The owner's first walk (Sat 12 Dec, a day route of 425 letterboxes, about two-thirds left undone) handed out 59 tracts
but recorded 127 letterboxes, 1.7 km against the phone's 2.1 km, and showed nothing in admin Numbers.

- **One cause for all three (#51, #52, #53).** The phone re-sent a street every time more of it was walked (0–500 m,
  then 0–1000 m), and the server added its letterboxes each time. One re-send then tripped "marks more street done than
  was walked", which made the walk doubtful: a doubtful piece's metres weren't added (so 1.7 km; the phone's 2.1 km was
  right) and Numbers leaves doubtful walks out (the zeros). The streets walked hold 80 homes, 17 of which the walker
  marked No junk mail, so the right count was about 63.
- **Fixed on the phone:** a piece sends only the part of a street not sent before (`WalkState.SentParts`), counts
  letterboxes without the addresses marked No junk mail, not a home or never deliver (`OutreachMarks.Delivers`, also
  used by the street check), and a No junk mail marked on a letterbox already sent goes on the next piece as
  `NotDelivered` (taken back again by Undo). The end screen's figures are what the server will count, and its distance
  is the distance saved.
- **Fixed on the server:** a re-sent street replaces the walk's earlier copy instead of adding to it; the street check
  is over the whole walk; distance always counts. The keeping job repairs walks the bug already caught (it recounts their
  distance from the pieces, drops the repeated streets, takes off No junk mail marked during the walk, and puts the
  walk back in the totals).
- **Townhouses (#51, open):** the app counts one letterbox per address in the Queensland address register, which lists
  each unit; the seven complexes on that route matched the register exactly (254 units). The owner will add photos of
  how the letterboxes are actually laid out to the ticket.
- **Shake to undo (#50, *Claude's default*):** iOS's shake-to-undo ("Undo Typing") is off while the Walking screen is
  open (the native shell's `shakeToUndo`), and on everywhere else.
- **Finish the rest another day (#54, owner, 2026-12-13).** The interview: the rest is *the streets still to do*, as a
  planned walk from the nearest one, for day routes and Walk now plans; *nothing is held* (others may walk them in the
  meantime, and those are left out when the rest is planned); a kept route *waits a week*. The owner picked *Choose to
  keep it when you finish* on the decision page (`.impeccable/mocks/outreach-resume/`, card B): the end of a planned walk
  with letterboxes left has *Finish the rest another day* (on to start), naming how many and till when. Kept, Outreach
  shows a navy *Finish your route* card above *Go for a walk* until it is walked or the week is up; *See the rest* opens
  the rest on the map with *Start the rest* and *Let this route go*. It is kept on the phone only (`KeptRoutes`), so it
  needs no new server path. *Claude's defaults:* streets ticked off as *Skipped this bit* or unticked at the end are part
  of the rest; walking the rest and keeping what's still left starts a fresh week; a resumed walk isn't counted toward
  the old outreach day (it counts toward one on that day, as any walk does).

### Coverage and goals on the phone (built 2026-11-19, slice E)

- **The decision page** (questions 5 and the phone half of 6, `.impeccable/mocks/outreach-phone-coverage/`): the owner
  picked *Goals lead, the map under each* (2026-11-19) over *a map with a tally* and *a whole-screen map with a sheet*.
  The interview before it: the coverage view is for seeing the church's progress; the Outreach page shows one goal and
  folds the rest; a goal can be tapped to see it on the map.
- **Goals on the Outreach page:** one goal leads (a sand card under the start section), the rest folded behind *N more
  goals*, which opens *See what's been done*. The one that leads (*Claude's default*): goals not yet reached, then those
  for a campaign you carry (or any campaign), then one whose area you're in, then the nearest, then the soonest target.
  A goal shows from its start date until 14 days after it's reached. Read from `outreach.goals` by its own reader
  (`OutreachGoals`), not through `OutreachStore`'s list. *Carry it* on the offer reloads the card at once.
- **See what's been done** (`/outreach/done`): every goal with its progress (a goal for a campaign switched off is
  hidden), an area goal with a small map of its area showing what its campaign did there since it started (only when
  that area's map is already on the phone; a thumbnail never downloads a map), then *Around you* (or the
  region's name without a location): the map with the street sides done in the rest period, fading over it, for the
  campaigns shown, and how many of the letterboxes in view were done ("46% of the 1,514 letterboxes in view done in the
  last 13 weeks"), which follows the map as it moves. Chips switch the campaigns shown (what you carry to begin with;
  at least one stays on). Offline, a notice says it's what the phone had when it last had signal. Never who walked.
- **One goal** (`/outreach/done?goal=…`): the goal's area framed on the map, its streets done lately and the letterboxes
  it still needs dotted, the share at display size, on pace, the counts, "659 letterboxes to go, dotted on the map", and
  *Plan a walk here* (from where you are if you're inside the area, otherwise from its middle; *Claude's* words over
  the sketch's *Walk from here*, since outside the area it doesn't start from here). Opening a goal keeps its
  region's map on the phone.
- **What a goal still needs** is worked out on the phone from the coverage it has (`PhoneCoverage.ForGoal`): the open
  letterboxes in the area not done by the goal's campaign (or any) since it started. The phone only holds coverage for
  the rest period, so a goal that started before that may dot a few letterboxes the server already counts as done; the
  figures always come from the server's `GoalStanding`.
- **The campaign offer:** on the Outreach page above the start section, when you're inside the area of an ongoing
  campaign you don't carry: "You're in the Carols area · Carry Carols invitations too?" with *Carry it* and *Not today*
  (hidden for that campaign until tomorrow). Carrying keeps the campaign's regions on the phone, as do the carried
  campaigns each time the Outreach page loads (`CampaignMaps`).
- **Walk now plans inside a campaign's area:** the planner reads the campaign's area into the engine's coverage
  (`EngineInputs.Coverage(graph, campaign, …)`), so a letterbox outside it counts as done for that campaign.
- **Not built (for later if wanted):** your own walks drawn lightly on the coverage map, and *Walk from here* by tapping
  the map (the goal page's *Plan a walk here* does that job; a tap on a map that pans would plan walks by accident).

### Engine v2 (built 2026-11-18, slice B)

What `Outreach.Routing` now gives the phone and the server; wave 2 builds the screens on it.

- **Walking with no plan (*Just walk*):** the follower never needed a plan. `WalkFollower.Seen(marks)` lists the
  streets it marked in the order they were walked, each with its sides and letterboxes (homes, less No junk mail,
  hostile and excluded), for the end screen's "streets the app saw, to untick".
- **Letterboxing off:** `SetLetterboxing(on, at)` switches it from that moment (on to start). While off, fixes are
  still followed and count in `WalkedMetres`, and mark nothing; `LetterboxingMetres` is the distance walked with it on.
- **Driving and buses left out:** a stretch between fixes faster than 9 km/h (`FastestMetresPerSecond`), measured
  over a 30-second window so GPS jitter never trips it, isn't walked, counted or marked. Fast stretches less than 30
  seconds apart join into one (a car turning in a cul-de-sac), and anything under 100 m in all is taken as jitter.
  `Driven` lists each with its start, end and metres ("Driven or on transport, not counted").
- **Distance walked is measured on a smoothed track** (Claude's, 2026-11-18): until now it summed the straight lines
  between every fix, so GPS jitter counted as walking. On the fixture's hour-long walk with a fix every second and 4 m
  of noise, a 3.0 km walk measured 19 km (6.5 km with a fix every five seconds), enough to make a walk look driven to
  the server's 9 km/h check. Fixes are now averaged over 10 seconds and counted in steps of 8 m: the same walks
  measure within 6% of the route in every test style.
- **Leaving a region:** `RegionHandOver.Next(current, regions, point)` says when to switch: once the walker is 1 km
  past the current region's core (halfway into the 2 km overlap) and inside another's, so walking along the seam never
  flicks between them; `For(regions, point)` picks the region to start in. `WalkFollower.HandOver(nextGraph, at)` starts
  the next region's follower with the last minute of fixes (so the street being walked carries on), the letterboxing
  switches and the skipped bits, counting distance only from the hand-over. The old follower keeps what it had; a
  street in both regions is one coverage record (shared OpenStreetMap keys).
- **A campaign's area:** `CampaignCoverage.Area` (a polygon, from `Campaign.Area`). A letterbox outside it counts as
  done for that campaign, so carrying only Carols plans inside the Carols area, and Carols with General walks where
  either is open.
- **Goal progress:** `GoalProgress.Of(graph, area, since, covered, marks)` returns `(Letterboxes, Done)` (and
  `Share`): the area's deliverable letterboxes in this region, and how many a stretch walked on or after `since`
  covered. Only letterboxes in the region's core count, so the keeping job adds up each region's result (`+`) with
  nothing counted twice in the overlaps. The caller passes the coverage it means: one campaign's, or every campaign's
  for *any campaign*, as `CoveredStretch` turned into this region's streets (`StretchKey.In`).
- **Start where there's more, in a goal:** `new ReachFinder(planner, goals)` takes the active area goals
  (`GoalArea(name, area)`); when nearby is done, the start it offers is inside a goal's area if one can hold the whole
  walk within the usual 4 km, and `StartChoice.Goal` names it. Otherwise the nearest start, as before.

### Foundations v2 (built 2026-11-18)

Slice A of *Building v2*: every record, contract, migration, service and feed for v2, with no new screens. What it settled
beyond the design above (*Claude's default* unless marked):

- **Follow-ups are conversations.** One `conversations` table holds every conversation; a follow-up is a conversation
  with *They'd like someone to get in touch*, kept only with their consent and a contact. The migration moved every
  existing follow-up across (at a door, their note as the prayer point, *followed up* kept). The old door outcome still
  works for phones on older builds. The admin calls (`FollowUps`, `FollowUpDone`, `DeleteFollowUp`) read the new table.
- **An edit from the phone never wipes a contact:** the phone is never sent a contact back, so an edit without one keeps
  the stored one; unticking *get in touch* drops it.
- **Counting conversations:** on a walk, *Spoke to someone* is still the walk's count; a conversation recorded on a walk
  (it carries the walk's id) is the detail of one of those taps, not another. Conversations with no walk (*Log outreach*,
  or recorded later) add to it. Tracts handed out = letterboxes + tracts handed out on walks + tracts logged.
- **Deleting a log deletes the conversations recorded with it.** A conversation's time is never in the future and never
  more than eight days back; a log's day is in the last week, though an older log can still be edited.
- **The prayer list feed** (`outreach.prayer`, one row per running ministry, audience `outreach.prayer.view`) carries no
  contact or address. The keeping job adds and takes away points as the *Prayer list shows the last …* setting (6 months)
  and retiring change. Admin calls: `PrayerList` (`outreach.prayer.view`), `RetiredPrayer` and `ChangePrayerPoint`
  (`outreach.review`). `outreach.prayer.view` goes to the ministry's Team, Leader and Admin roles.
- **Retired feeds:** `outreach.leaderboards` and `outreach.follow-ups` stay registered only so phones on older builds
  get their rows taken away; the keeping job removes any row still live. The phone no longer syncs either.
- **`Counting` stays as a call that does nothing** until no TestFlight build that sends it is installed
  ([environments.md](../architecture/environments.md): backend changes stay additive); `Campaign.Leaderboard`,
  `YourCounting` and the walkers table are gone.
- **Keeping:** nothing is deleted by the job any more. A lapsed No junk mail mark leaves the skips feed and is kept
  (`lapsed_at`); a claim leaves the claims feed when its day ends and is kept (`ended`). A resolved report keeps its photo.
  The admin coverage map still shows the last year.
- **A deleted campaign** is marked deleted (a filter keeps it out of every list, feed and choice) and keeps its coverage,
  days and walks; Numbers and Reporting name it "Carols 2025, deleted". A deleted campaign can't be saved again.
- **A campaign's and a goal's regions** are the built squares (by their core) that the area touches, worked out on save
  through `IRegionSquares` (Outreach.Maps); the regions a campaign sends are ignored.
- **Goals:** a goal with an area and a number is as far along as its slower half. Area progress is Engine v2's
  `GoalProgress`, summed over the goal's regions from each region's streets file (read from the media bucket through
  `IRegionSquares`) and the coverage since the goal's start, leaving out letterboxes nobody may deliver. *On pace for* is the
  day the rate so far reaches it; a reached goal stays on the feed 14 days.
- **Old records** are coverage at midday on their date (`CoverageSource.OldRecords`) with a batch id; a batch needs a name,
  a past date (from 2000) and up to 20,000 street sides, sent by the admin map (the server has no streets to find them).
- **Names for Reporting:** `outreach.names` keeps the display names of the people in Outreach's records, refreshed by the
  keeping job and forgotten with the account, so the views never reach another feature's tables.

#### Reporting views

The `reporting` schema (made by the `OutreachV2` migration) has `outreach_campaigns`, `outreach_walks`,
`outreach_coverage`, `outreach_conversations` (no contact, no address), `outreach_logged`, `outreach_days`, `outreach_goals`
and `outreach_old_records`. Suburbs and street names aren't in the database (they're in the region's streets file), so
coverage gives the region, the street's id and the stretch's middle point. `ReportingTests` migrates from before v2 and
reads every view as `reporting_reader`. **A later migration that changes a column a view reads** has to drop and make
that view again in the same migration (Postgres won't alter a column a view uses); the test catches a view that breaks.

**The read-only login.** The migration makes `reporting_reader` with no login and no password (the repo is public), with
`SELECT` on the `reporting` views only: it can't read `outreach.*` or any other schema. To let Metabase in, the owner
gives it a login and a password once per environment:

```sh
kubectl -n church-app-uat port-forward svc/postgres 15432:5432 &
psql "postgresql://postgres:<the Postgres password>@localhost:15432/churchapp" \
  -c "ALTER ROLE reporting_reader WITH LOGIN PASSWORD '<a new password>';"
```

Production is the same against its namespace once it exists. Keep the password in Metabase (and a cluster secret if
Metabase runs there), connect it to database `churchapp` as `reporting_reader`, and choose the `reporting` schema.
`ALTER ROLE reporting_reader NOLOGIN;` turns it off again.

### Admin map v2 (built 2026-11-18, slice G)

The admin side of #39, #47 and #48 on the Map tab. *Claude's default* unless marked.

- **Interview (owner, 2026-11-18):** the old paper maps are entered **in one sitting from a pile, each dated to a
  month** ("March 2025"); goals run **a few at a time**, and the Goals job is opened mostly **to see how each is going**;
  campaign areas are **mostly drawn fresh** (so drawing leads, a saved area or a goal's area is the fallback).
- **Cut along a line everywhere an area is drawn:** a saved area, an area outreach skips, an area round a walker's
  report, a goal's area, a campaign's area (each from its card's ⋯ or beside its drawing), and a day's area in the
  planner (its chip's ⋯). The kept side replaces the area; nothing that reads areas changes.
- **Saving a line:** after cutting along a line you drew (not a saved one), the card offers *Save the line you cut
  along* with a name (`Boundary`); *Not now* drops it. Saved lines are listed under **Saved areas → Lines that cut
  areas**; choosing one shows it on the map, and its ⋯ has *Delete this line…* (areas cut along it stay as they are).
  No rename: delete and save again.
- **A campaign's area:** its record (Campaigns) says *Where it's for* ("Anywhere: no area is drawn…" or "Its own area,
  over 2 map regions…") with *Draw its area on the map*, which opens the Map tab's hidden *A campaign's area* job
  (`?job=campaign-area&campaign=…`): draw it, cut it, or use a saved area or a goal's area; *Clear the area* makes it a
  campaign for anywhere. Save writes the campaign (its regions are worked out by the server); Cancel goes back to the
  campaign. General outreach has no area.
- **Goals:** a *Goals* job in the dock (`outreach.plan`), listing goals in sections by pace: *Behind*, *On pace*, *Too
  early to tell* (a date but no estimate yet), *No date*, then *Reached* folded (owner's pick, 2026-11-19); each row
  says its campaign, and its bar has a tick where it should be by now (`ProgressTrack Mark`). The panel and the app share
  one `GoalProgress` (Outreach.Client); the panel's bars are aqua (`Accent`), the phone's stay orange, and a goal
  behind says so in orange. A goal's card is
  its record: name, campaign (or any), *An area · A number · Both*, what a number counts and how many, *Counts from*
  (today by default) and *Reach it by* (optional); its area drawn, cut or taken from a saved area; Delete in its ⋯. The
  campaign's record lists its goals with their progress, each opening on the map, and *Add a goal on the map*. The goal
  check is one rule shared by the panel and the server (`GoalChecks`).
- **Old maps dated to a month:** the map's month is stored as the 15th (or today, for this month), so the rest period
  and a later timelapse both read a real date; the batch keeps it, and coverage rows are never merged. Each street
  chosen is sent as both its whole sides with homes, once however many regions it's in (`OldMapStreets`). The default
  name is the region most of its streets are in and the month ("Albany Creek, March 2025").
- **Old maps live in Coverage (owner's pick, 2026-11-19):** Coverage's drawer has two tabs, *What's done* and *Old maps*
  (the second only with `outreach.coverage.expire`). In *Old maps* the campaign and the month on the paper map stay
  set from one map to the next; streets are clicked, brushed (a stroke at a time, *Done* to stop) or drawn round, and
  the panel counts street sides and letterboxes, with *Undo* (the last tap, stroke or loop) and a pencil to *Name it*
  something other than the suburb and month; *Save, next map* sends the batch, clears the streets and says "Saved
  …" where the save bar's status goes.
  *Old maps entered* lists every batch, newest month first, each with *Delete these old records…*. Leaving with
  streets chosen asks first.
- **Decided on the decision page** (`.impeccable/mocks/outreach-v2-admin-map/`, questions 6 admin half and 9). The
  first round (separate jobs; rings on the map; a Coverage mode) was re-rolled with the owner's steer "goals as a list
  -> entering old maps should probably live under the coverage tab"; from the second round the owner picked *Old maps
  as a Coverage tab; goals in sections by pace* (`sitting-tab.html`). No progress timelapse (orchestrator, 2026-11-18).

### People we meet (built 2026-11-19, slice F)

Who we're praying for on the phone, the prayer list beside Follow-ups in the admin panel, and the new Numbers.

- **The owner's answers** (interview, 2026-11-18): the phone list is for *reading the list through*; the admin panel
  has *two lists, switched* on the Follow-ups tab; *answered* is marked quietly (a pill), not moved to a list of its
  own. **The owner's pick** on design question 7 (2026-11-19, `.impeccable/mocks/outreach-prayer/`, C): *one plain
  list, a page for each*. Each person is a row (first name, the point clipped to two lines, the day), newest first,
  narrowed by campaign chips when there is more than one campaign; a row opens the point on its own page.
- **On the phone** (`/outreach/praying-for`, `PrayerListPage`, and `/outreach/praying-for/{id}`, `PrayerPointPage`):
  read from Sync only, through `OutreachPrayerList` (the `outreach.prayer`, `outreach.mine` and `outreach.campaigns`
  feeds; it never touches `OutreachStore`'s lists). *Who we're praying for* is the first row of the Outreach page's
  links (`PrayingForLink`), shown only to those holding `outreach.prayer.view` and only when the list has someone on it
  (*Claude's default*). A point's page shows the point at reading size, the answer if there is one, what happened and
  the campaign. **Your own point** (one of your `outreach.mine` conversations) has *Mark it answered* (a sheet with an
  optional line about what happened) and, in its ⋯, *Take it off the list*; once answered, *Mark as not answered*.
  Each is a `MarkPrayerPoint` through the outbox. Until the feed shows the change, the phone keeps it (local preferences,
  `outreach.prayer.marks`, up to 8 days) so the point leaves the list at once or shows answered, with "waiting to send".
  A retire sends the point's current answer too, since a mark sets both.
- **Privacy:** the list carries a first name and the point only. Contact details never reach the phone and aren't on
  the prayer list in the admin panel either; they stay on Follow-ups, which only `outreach.review` sees.
- **In the admin panel** (Outreach → Follow-ups, `PrayerListDesk`): a `Segmented` switch, *Follow-ups* | *Prayer list*
  (`?list=prayer`), shown to those who may see both; someone who can see the prayer list but not follow-ups gets the
  prayer list alone. *On the list* and *Retired* chips (`outreach.review` only). The chosen point sits on the right with
  *Mark answered* (the same sheet as the phone's) or *Mark as not answered*, *Retire it* or *Bring it back*, and *Delete
  this conversation…* in its ⋯ (create means delete; it takes the follow-up with it). A retired point offers only *Bring it back*: marking it answered waits until it is on the list again (*Claude's default*, 2026-11-19). Under the list: "The list reaches
  back 6 months. Change it in Settings" (the link only for `outreach.settings.change`).
- **The setting** is Settings' last group, *The prayer list*: *How far back the list reaches* in months (1 to 60, usually 6).
- **Numbers** has a fifth tile, *handed out*: letterboxes plus tracts handed to people, with how many were logged
  without a walk. **Contract:** `TotalsRow.TractsLogged` (field 10). Old records aren't walks, so they aren't in the
  tiles; when the period has some, a quiet line under the tiles says how many letterboxes they add.
- **Shared parts:** `ListRow` gains `SubtitleLines` (the subtitle clamped to that many lines); `PrayerMarks` (the *Yours*
  and *Answered* pills) and `PrayerAnswerSheet` live in Outreach.Client for both the phone and the admin panel.

## What it is

A church member asked for a way to make outreach seamless: put in an address and how far you want to
walk, get a route that covers both sides of every street, see how many tracts to take, and keep it
central so the same houses aren't done twice in a week.

Outreach here means **letterbox drops** of tracts, in bundles of 50. Doorknocking may come later; the
design leaves room for it (a slower pace, fewer letterboxes per hour) but doesn't build it.

## What people can do

Three ways in, each a different thing (decided 2026-10-27):

1. **Walk now (casual, the default).** "How long have you got?" 30 min, 1 hr, 2 hr or a distance. The
   app makes a loop there and then, from where you are (or a point you tap if location is off). It
   shows the distance, letterboxes, bundles to take and roughly how long, then Start.
2. **Outreach days (ready-made).** The church holds them at a set day and time (for example, Saturday
   8:30–11:30). Staff prepare the routes beforehand in the admin panel. Walkers **claim** a route:
   several people can claim the same one, together or separately, and others see it's taken
   ("Sam + 2"). An outreach day is a **time window, not a place**: someone who walks from home
   during it counts toward the day.
3. **Areas (more effort).** The church's historical outreach areas, about a bundle each, freshest
   first, with when each was last done. You can take one (a claim with an end date).

All three end on the same **walking screen**: the map with your position, one side of one street at
a time ("Kingfisher St, this side · 14 letterboxes") with Done, and a **No junk mail** button. Finishing
records the streets as covered.

The entry point is a Hub tile (the Hub is the favoured home, 2026-10-27): "Got an hour? Walk from your
door" normally; "Outreach is on till 11:30 · 5 of 9 routes claimed" during an outreach day.

## How a route is made

The POC runs this on real Albany Creek data. Validated 2026-10-27.

- **Streets** come from OpenStreetMap. **Letterboxes** come from address points: in Queensland, the
  state's open Addresses layer (every address with its street, unit number and location, CC BY 4.0);
  nationally, G-NAF. Each address is placed on the nearest segment of its own street and on a side
  of it, so every street side has a count. Units count as letterboxes too (faster to fill: about 3 s
  each against 8 s for a house). In the POC area, 95% of 10,784 addresses place cleanly.
- **Which streets:** grow outward from the start along residential streets until the time or distance
  is used up, skipping streets walked in the last 7 days. **Arterials** (Old Northern Rd, Albany
  Creek Rd; in OpenStreetMap terms trunk, primary and secondary roads and their slip lanes) are never
  delivery streets: they can be walked along or crossed to get somewhere, but nobody is sent to
  letterbox a main road. They must still be in the street network: until 2026-10-28 the POC left out
  trunk roads (South Pine Rd, Old Northern Rd, Gympie Rd), which split the network into 30 pieces and
  made the streets across them unreachable; with them in, one piece holds 99% of letterboxes.
- **Both sides of the road is what makes the maths easy.** Walking every chosen street once per side
  always forms a closed loop (each street becomes two one-way kerbs, so every corner has as many ways
  in as out). The walk prefers the sharpest left turn at each corner, which traces each block's kerb
  without crossing; cul-de-sacs become up one side and back the other. Loops are spliced where they
  meet, which is where you cross.
- **No empty walking** (2026-10-27): a street with no letterboxes (all businesses, a park edge, a main
  road) is never a delivery street. It's walked only as a short connector between parts of a route,
  drawn dashed, counted in time but not letterboxes. Long empty walks are avoided with hard limits
  (POC values, to tune): Walk now never adds a street that needs more than 150 m of empty walking in
  one stretch; the splitter joins streets only through connectors up to 125 m, so a cut-off group
  becomes its own small route rather than a long empty walk; a route with more than 250 m of
  connectors in total, or one leg over 150 m, is flagged for review. The walk from the meeting
  point to a route's start is exempt.
- **Time:** walking at 4 km/h plus the per-letterbox time above. Around Albany Creek that is about 38
  letterboxes per km walked, so an hour is roughly 3 km and 100 letterboxes.
- **Bundles:** letterboxes ÷ 50, rounded up, plus a spare when the remainder is close.

### When Walk now can't be as long as asked (2026-10-28)

Because of the no-empty-walking limit, homes fall into pockets: streets you can reach from each other
without more than 150 m of empty walking. Main roads, shops, parks, creeks and streets done this week
bound them. Around Albany Creek about a quarter of homes are in pockets of under 500 letterboxes, so a
1 to 2 hour walk often fills a whole pocket. Raising the length then changes nothing, and people
can't see why. So the plan reports its **reach**:

- If the walk falls more than 10% short of what was asked, or comes out more than 25% longer, the
  screen says so right under the figures, in plain words: "Streets near you run out at 4.8 km. You
  asked for 10 km." It isn't an error and doesn't pop up. Changing the length, when the walk doesn't
  change, briefly highlights the note and updates "You asked for", so a tap never looks ignored. The
  distance control shows "Up to 4.8 km nearby" once the limit is known, and a Walk now tile whose
  walk is capped says "about 290 letterboxes, the most nearby".
- **Why**, from the data, at most two lines: streets done this week nearby (named and drawn faded),
  the main roads that bound the pocket and the non-homes skipped around it, or the edge of the area
  the app covers. When a longer walk *would* reach further, it says the next streets don't fit, not
  that streets run out. When the walk is longer than asked, it says why: the nearest streets not done
  this week are some way off, or one street both ways already makes it that long.
- **Two ways to get more**, worked out only when the walk is capped:
  - **Walk further between streets:** the shortest stretch over 150 m, and up to 600 m, that reaches
    another pocket ("Add a 290 m walk to reach Flamingo Dr: about 150 more letterboxes, 10.0 km in
    all"). It's opt-in for that one walk and never automatic, because long empty walks are what the
    limit is there to stop. A walk that uses one draws it dotted on the map, labelled "290 m, no
    letterboxes", and can be undone ("Leave it out").
  - **Start where there's more:** the nearest start whose pocket can fill the request ("Start from the
    Bevlin Ct area, 310 m away: room for the full 10 km"). Choosing it switches to Pick on map at that
    point.
- **The real app** covers the whole church area, not the POC's Albany Creek box (so "edge of the
  area" rarely shows), and its "done this week" comes from everyone's walks on the server, not this
  phone. It should also add footpaths and cut-throughs to the street network (OpenStreetMap footway,
  path and cycleway, without the footpaths that run beside a road): in the POC area 68 of them would
  each save more than 150 m of walking, 17 within 1.5 km of church, and many would join pockets.

### Homes only: skipping businesses

Businesses, schools, parks and vacant land are skipped; only homes count as letterboxes. The church
is near the Moreton Bay–Brisbane boundary and works both (2026-10-27).

- **Moreton Bay:** the council's open planning-scheme layer gives every lot its **actual use** (the
  rates land-use category: Single Unit Dwelling, Residential CTS, Shops, Professional Offices…), keyed
  by lot and plan, which the address points carry. Around the church 86% of addresses join exactly
  by lot; the rest (mostly units in a scheme) join by the lot polygon they sit in.
- **Brisbane:** City Plan 2014 zoning only (no actual use, no lot key), joined by the zone polygon the
  address sits in: 99% of 2,930 Bridgeman Downs and Aspley addresses land in a zone. Residential zones
  are delivered; centres, industry, community facilities, open space and sport are skipped. A shop in
  a residential zone isn't caught, and homes in a centre or mixed-use zone are skipped; mixed use is
  shown as "check" rather than skipped outright.
- **Delivered:** single dwellings, unit and townhouse schemes, flats, rural residential, and
  **retirement villages** (most are fine with it, 2026-10-27).
- **Skipped:** shops, offices, centres, service stations, hotels and clubs, industry, schools and
  childcare, churches, hospitals, parks, vacant land, utilities. The walking screen says so ("Skip:
  shop") and routes show "skips 6 businesses".
- **Elsewhere:** other councils publish differently, so each is its own import; the national fallback
  is ABS mesh block categories (residential, commercial, industrial…), coarse but enough to skip a
  shopping centre.

### Data sources and licences

Checked against each publisher's own metadata, 2026-10-27:

| Data | Publisher | Licence |
|---|---|---|
| Address points | Queensland Department of Resources | CC BY 4.0 |
| Lot land use and zones | Moreton Bay City Council ("MBRC 2020") | CC BY 4.0 |
| City Plan 2014 zoning | Brisbane City Council | CC BY 4.0, no access or use limitations |
| Streets | OpenStreetMap contributors | ODbL (attribution; the derived street graph is shared under ODbL) |
| Map tiles | Protomaps basemap daily planet build (OSM data; Protomaps keeps a week of builds) | An ODbL Produced Work: OpenStreetMap attribution required. Protomaps asks for a copy in your own storage rather than linking to its builds, which is what each region's map file is (checked 2026-11-15) |
| Map lettering | Montserrat (the brand face), turned into map glyphs by `tools/outreach/map/glyphs.mjs` | SIL Open Font License 1.1 |

Each region's record carries one attribution line for the map: "Map © OpenStreetMap contributors (ODbL) · Protomaps.
Addresses © State of Queensland (CC BY 4.0). Land use © City of Moreton Bay (CC BY 4.0). Zoning © Brisbane City Council
(CC BY 4.0)." The app shows it under every map (MapLibre's attribution control, compact) and in More → About; printed
outreach-day maps carry it in their foot. (Updated 2026-11-15: the map tiles are now self-hosted, *Regions and maps*.)

## The route engine (built 2026-11-14)

`GSBC.ChurchApp.Features.Outreach.Routing`: one AOT-safe C# library with no feature or host dependencies, used by the
phone (from the synced street graph), the admin panel (the splitter and its tools) and the API. Its tests run over the
POC's real Albany Creek data, converted by `tools/outreach/poc-fixture.cs`. This section records what the engine does,
and where it differs from the draft above; the draft's rules still hold unless a line here says otherwise.

### The street graph and its file

- **A region's streets** are nodes (with their OpenStreetMap ids), streets between them (name, road kind, shape,
  length) and letterboxes along each side. Each letterbox has its own kind (house, unit, check, skip), its position
  along the street (a fraction, stored to 1/10,000), a label for skips and checks ("shop", "check: mixed use") and an
  optional address key. Sides are left and right of the street's drawing direction, which is the OpenStreetMap way's.
- **Stable keys** (agreed with the data and foundations stations): a street is `way/from node/to node` in OpenStreetMap
  ids, so a rebuild with unchanged streets keeps every coverage record; a stretch is that key, a side, and from and to
  in thousandths; a letterbox's address key is a 32-bit hash of the Queensland address's own id, which No junk mail,
  hostile and excluded addresses key on (with street, side and position as the fallback). In-memory indices are never
  stored.
- **The file** (`.streets`, deflated, delta-coded): Albany Creek's 4,338 streets and 17,839 letterboxes are 152 KB,
  against the draft's 450 KB estimate. **Regions** are cut by the data job: a 10 km core and 2 km of overlap on each
  side. The phone uses the region whose core holds the start; it doesn't stitch regions together, and the overlap is
  enough for a two-hour walk. Shared OpenStreetMap keys make a street in two regions one coverage record.

### Walk now

- **Unchanged:** both sides of every street, the sharpest left at each corner, main roads walked but never delivered
  (and kept in the network: with trunk roads 99% of homes are in one piece, without them under 90%), no street added
  that needs more than 150 m of empty walking, 4 km/h, 8 s a house and 3 s a unit, bundles of 50 with a spare.
  Measured on the fixture: an hour from church is 3.0 km and 109 letterboxes.
- **Changed:** the loop grows street by street from a frontier ordered by distance from its first street, instead of
  the POC's repeated sweeps; same rules, a single pass. The walk to the first open street is limited to **500 m**
  (`MaxApproachMetres`, a setting). Past that, nearby is done: the walk is empty, the reach note says so ("all done
  nearby", naming the streets done recently) and offers the nearest start with room for the whole walk and how far
  away it is. The POC would walk any distance to the first street.
- **Coverage is per letterbox, per campaign.** Each carried campaign's coverage within the rest period (from
  settings, default 91 days) marks the letterboxes it covers; a letterbox is open while any carried campaign hasn't
  covered it, so carrying carols flyers and general tracts walks a street either still needs. A street half covered
  is still walked for its open half. A doorknock's "no answer" reopens that door for the campaign.
- **Marks:** No junk mail is skipped when letterboxing but still knocked on; hostile is skipped for both; excluded
  addresses are skipped, and shown as "Don't letterbox" only when staff chose to; a street whose middle is inside an
  exclusion zone is walked through, never delivered.
- **Doorknocking** uses the same planner with its own pace: 90 s a house and 60 s a unit (to tune in settings).
- **Reach** works as the draft says (short by 10%, long by 25%, the two ways to get more, at most two reasons), with
  the pockets worked out around the walk only, not over the whole region. "The edge of the area" is the region's edge.

### Outreach days: the splitter and its tools

The splitter is the POC's, with its rules unchanged (even sections grown from seeds, joined only through connectors up
to 125 m, scraps under a third merged into a neighbour, then balanced). A cut-off group stays its own route. **The
draft is a value:** every tool (merge, scissors, brush with ends snapping to a corner within 15 m, lasso, eraser,
lock, rename, start pin, rebalance, regenerate) returns a new draft and leaves the old one as it was, and undo and redo
step through the last 50. Sections are saved as stretches, so a draft survives a rebuild of the streets.

**Route summaries** give the walking screen and the printed map the same things: each step (one side of one street),
its letterboxes, time and line, its markers (Skip: shop, Check, No junk mail, Don't letterbox; never why), the street
list with sides, distance, bundles and time.

### Following a walk

The follower turns GPS fixes into the street sides actually walked, whatever the plan was. Fixes worse than 40 m are
ignored; fixes up to 50 m apart are joined straight, and gaps up to 600 m (a phone in a pocket) are bridged along the
streets when the detour and the speed are plausible. Each point is matched to a street by distance, heading and
staying on the street it was on. A side is decided by the fixes' average offset when it's clearly one kerb (4 m or
more), otherwise by the walking direction (the routes keep the houses on your left). Crossing a street doesn't mark it
(less than 14 m along it), turning back starts a new side, a stretch walked to within 15 m of a corner counts to the
corner, and "Skipped this bit" stays open. Measured on synthetic tracks over the fixture, an hour's route walked on
the kerb: 100% of its letterboxes marked with fixes every second or every five seconds, 97% with a fix every 45
seconds (10 m noise and drift), and no letterboxes marked that weren't walked. Someone on the other kerb is marked on
the side they were on in at least 8 of 10 test streets. **Open:** these are synthetic tracks; a few real recorded
walks (in hand and in a pocket) should become test fixtures once stage 2's walking screen can record them.

### Speed (measured 2026-11-15)

On an Apple M3 Pro, with the region-sized graph made by `tools/outreach/benchmark.cs` (Albany Creek six times over:
26,028 streets, 107,034 letterboxes, 789 KB), under WebAssembly AOT (the app's runtime, run in Node): loading the
region takes 16 ms (30 ms with its street index), working out what's open 3 ms, an hour's walk 0.5 ms, and an hour's
walk with its reach note from 50 places 0.6 ms on average and 4.7 ms at worst. On the JIT the numbers are about the
same. Even an older phone tens of times slower plans a walk well under a second. The whole 40 km church area (48 copies,
856,272 letterboxes, 6 MB) loads in 66 ms on the JIT, so a phone could hold it whole if regions ever needed to go.

## Regions and maps (built 2026-11-15)

`GSBC.ChurchApp.Features.Outreach.Maps.Api` and `.Maps.Contracts` (schema `outreach_maps`). The streets and the map
outreach works on come in **regions**, which the API builds itself, and which phones download as two files.

- **Areas and regions.** Staff add an **area** (a name, a centre and how far it reaches, 1 to 30 km); the first one is
  seeded: *Around the church*, 20 km each way from the church (Moreton Bay and Brisbane's northside). An area far away
  (Gympie, the south side) is just another area. Each area is cut on a grid into **regions**: cores of at most 10 km a side, an
  odd number of them each way so the area's centre (the church) sits in the middle of one, and 2 km of overlap on
  every side (*Around the church* is 5 × 5 regions with 8 km cores), so a two-hour walk started in a region's core stays inside it and the
  phone never stitches regions (agreed with the engine station). A region whose core holds no homes (bushland, the
  bay) isn't made. Region ids are stable slugs (`church-b2`); names come from the commonest suburbs among the homes in
  the core ("Albany Creek and Bridgeman Downs"), numbered when two would share one.
- **Why that size.** Measured 2026-11-15 by the job itself over *Around the church*: the whole 40 km square is 89 MB
  of maps and 11.4 MB of streets files (25 regions); a typical region downloads 2 to 5 MB in all (Albany Creek and
  Bridgeman Downs, the church's own: 4.5 MB of map and 0.65 MB of streets), the busiest, the inner city, 11.5 MB, and
  bush regions about 1.2 MB. One file for the whole area would be about 100 MB. A phone downloads the region it walks in automatically and the outreach day's region before the day,
  so a region is kept to what is reasonable on mobile data; *Offline maps* lists them with sizes.
- **The build is a job in the API** (`AreaBuildRunner`, one area at a time under a Postgres advisory lock), queued by
  adding an area or by *Rebuild* (the admin `Maps` service: list, add, rename, rebuild, delete;
  `outreach.maps.manage`, global: setting up maps is whole-church work). It resumes an interrupted build. Steps:
  1. **Streets** from OpenStreetMap: Geofabrik's Queensland extract (`queensland-latest.osm.pbf`, about 200 MB,
     refreshed daily), downloaded to a temporary file and read in one pass in .NET (`OsmPbf`): the coordinates of
     nodes inside the area, then the walkable ways, each cut to its longest run inside the area. Kept: roads (residential, living street, unclassified,
     tertiary, the main roads and their links) and footways, paths, cycleways, steps and pedestrian streets. Left out:
     private or no-foot ways, areas, and a footway tagged as a road's sidewalk or crossing. A path whose length runs
     mostly (60%) within 20 m of a road and alongside it (within 30°) is beside the road and left out; paths through
     parks and cut-throughs stay. Streets split where they meet and keep the OSM way's direction and node ids (the
     engine's stable keys). The first version asked a public Overpass server instead: around the POC box it took 20
     minutes on a busy night against 4 seconds from the extract, with the same streets (2026-11-15).
  2. **Addresses**: the Queensland address layer's primary addresses (`address_status = 'P'`; the POC also counted
     aliases, double-counting some homes). Each is placed on the nearest segment **of its own street** within 200 m,
     on the side it's on.
  3. **Homes only**: Moreton Bay lots by lot and plan, then by the lot it sits in; Brisbane City Plan zones by the
     zone it sits in, with the rules above (mixed use and unknowns are delivered as "check"). Any other council is
     delivered as "check: no land use data for this council" until its import is written.
  4. **Each region's `.streets` file**, written through the route engine: every segment that touches the region's
     bounds and every letterbox placed on them (skips with their label, units as units, the address id as its key).
  5. **Each region's map**: a vector map file (PMTiles, zoom 0 to 15) cut from the latest Protomaps planet build by
     range requests, in .NET (`PmtilesExtract`): only the region's tiles are read, about 10 to 20 s a region.
  6. **Stored and published**: both files go into the **public media bucket** under content-addressed keys
     (`<sha256>.streets`, `<sha256>.pmtiles`) with `Cache-Control: public, max-age=31536000, immutable`, and the region's
     record in the `outreach.regions` feed (public) carries both URLs and sizes, its core and bounds, the map's
     zoom range and the attribution. A rebuild whose streets and map are unchanged keeps its version, so phones don't
     download again; a changed one gets the next version. The previous version's files are kept (a phone may still be
     reading the old map), older ones are deleted. Deleting an area deletes its regions, their records and files.
- **The map file is a static file read by HTTP range requests** from the media host, the path the owner approved
  (AGENTS.md, 2026-11-14): no host gets an endpoint, nothing varies per person. Checked through Cloudflare on
  `dev-media.baptist.com.au` 2026-11-15: a range request answers 206 with the `immutable` header, the second is a
  Cloudflare `HIT`, and CORS allows the app (`capacitor://localhost`) and the admin panel with a `Range` header.
- **What UAT needs** (for the orchestrator to put to the owner; nothing here touches the cluster): the API pod reaches
  download.geofabrik.de, spatial-gis.information.qld.gov.au, services-ap1.arcgis.com,
  services2.arcgis.com, build-metadata.protomaps.dev and build.protomaps.com over HTTPS; a build of the church area
  peaks at about 1.7 GB of memory for a few minutes (measured in dev; most of it is the 640,000 addresses and
  the land-use polygons, freed once letterboxes are placed) and writes temporary files (the 200 MB Queensland extract and a
  region's map) to the pod's temp folder; the R2
  bucket `gsbc-uat-media`'s CORS keeps allowing `GET` with a `Range` header from the app and admin origins and exposes
  `ETag`; Cloudflare caches files of this size (well under the 512 MB limit). The first UAT start builds *Around the
  church* by itself (14 minutes in dev: addresses 5½, land use 4, streets from the extract under a minute, the 25 regions' files 3). Settings live under `Outreach:Maps` (sources, `MaxZoom`, the seeded centre and
  reach, `SeedChurchArea`).

- **Measured 2026-11-15 over *Around the church*:** 639,807 addresses, 96.6% placed on their own street (the POC's
  Albany Creek box: 94.0%; the POC counted alias addresses too and reported 95%); 533,227 homes, 29,405 delivered as
  "check", 85,051 skipped as not homes; 127,676 street segments; 10,486 footpaths beside roads left out.
- **The 20 km area, answered (owner, 2026-11-15):** asked whether *Around the church* should also take in the inner city
  and the south side, the owner answered "is there way(s) to quickly and easily add additional areas and regions via
  the admin panel? if not, build that" and "let admins add or remove it". So the seeded area stays 20 km each way, and
  staff switch parts of it off themselves (*Map areas you can shape*).

### Map areas you can shape (built 2026-11-15)

- **An area is any set of squares on one grid.** Adding an area still cuts a square round its centre into regions as
  above, but the area then keeps its grid (centre, a square's size, which square is the middle) and a row per square
  (`outreach_maps.cells`): on or off, waiting to build, or empty (no homes). Staff switch squares off (the inner city out
  of *Around the church*) and on again, and add squares that touch one that stays on, up to 64 an area. An area keeps at
  least one region (delete the area instead). Existing areas were given their grid from their bounds, keeping every
  region id.
- **A region's id is its square, and never names another place.** Ids stay `church-c3` inside the first grid and become
  `church-rm1c3` (a row above it) outside it; an area's id is never reused (a deleted area stays as a tombstone), so a
  new "Gympie" after a deleted one is `gympie-2`. Switching a square back on brings the same place back under the same
  id, and its version carries on from the last one published (phones holding the old files download again).
- **Switching a region off** deletes its region record (the `outreach.regions` feed marks it deleted, so phones drop it
  and *Offline maps* stops listing it) and its files from the media bucket, at once. Coverage, marks, follow-ups and
  history are keyed by streets and stay; switch it on and they show again. Allowed while the area builds (see *Shaping
  an area while it builds*).
- **Adding builds only what was added.** The job builds the squares waiting to build, a touching group at a time (so
  squares added on opposite edges don't read the whole area between them), reading the sources for the box round each
  group only (the addresses and land use, the slow part, are queried for those squares; the Queensland extract is
  still downloaded whole and read for that box). *Rebuild* marks every square of the area to build again; *Try again*
  after a failure builds what was waiting. A square added while the area builds waits for the next run, which starts
  straight after. New regions' names avoid the area's existing names. The build reports its steps (four fetches, then a
  region at a time) so the admin panel shows a progress bar.
- **A slow source no longer fails the build (2026-11-15).** Dev's first build of *Around the church* stopped at region
  22 of 25: a map read of up to 16 MB from the Protomaps build stalled past the HTTP client's 5-minute limit, which .NET
  reports as a cancellation, so it was never retried. Now no request has a blanket limit: each range read gets 30 s
  plus a second per 100 KB and is retried five times (timeouts and dropped connections included), an address or
  land-use page gets 2 minutes and four tries, and the Queensland extract 30 minutes and three tries. A build that
  still fails keeps every region it finished; *Try again* builds only the squares still waiting.
- **What uses a region** (*Claude's default*): before a region goes, the admin panel lists the outreach days not yet
  over that plan routes there (from the day's draft or its routes) and the campaigns not yet ended that name it, as the
  "what goes" previews elsewhere do, and asks once. Nothing is changed or refused: the day keeps its routes and printed
  maps, but its walkers would have no map or streets there until the region is switched on again. Outreach answers
  through `IRegionUses` (Maps.Contracts), so Maps never reads Outreach's tables.
- **Finding a place by name** (`Maps.FindPlaces`, gRPC, `outreach.maps.manage`). *Claude's default, and why*: the names
  come from OpenStreetMap's place nodes in the Geofabrik Queensland extract the build already downloads (city, town,
  suburb, village, locality, hamlet, neighbourhood: about 4,400 in Queensland; Gympie, Carindale, Coorparoo and West End
  are all there), kept in `outreach_maps.places` and refreshed every 30 days by the build job (a failed refresh tries
  again in 6 hours). The address layer's localities were the other choice: they name every suburb but give no point to
  centre on without reading every address, and nothing for towns as a whole. A search matches names starting with the
  text first, then towns before suburbs before localities, and says how far and which way each is from the church.
- **Seeing an area before it builds** (`Maps.Preview`): the squares for a centre and reach, with each square's primary
  addresses counted by the address layer (counts only, kept 6 hours) and an estimated download (1.73 MB plus 44.5
  bytes for each address in the region with its overlap, fitted to *Around the church*'s 25 regions: half within 15%),
  and up to 12 places inside it, towns before suburbs before localities. A square with no
  addresses isn't made. `Maps.CheckChange` gives the same for squares being added, plus what uses the regions going and
  how much they free; `Maps.ChangeRegions` applies it.
- **The Australia overview (owner, 2026-11-15; replaces "no overview map file").** The owner: "how big would the whole
  of aus at max zoom be? just curious if we could have that in to preview? could be for admin only too … i meant at max
  zoomed out", so that "the "add an area" and such things are easier to look at and plan". It is **not** the fix for
  the map breaking when zoomed out and where regions meet (#109, fixed on its own). One static PMTiles file of all of
  Australia (112.5°E to 154°E, 9°S to 44.5°S), cut by the build job from the same Protomaps build as the regions with
  the same tile schema, so it is the same map. **Zoom 0 to 10**, measured on the 2026-11-15 build: zoom 0–8 is 10.7 MB,
  0–9 is 26.7 MB, 0–10 is 57.2 MB (about two minutes to cut). Zoom 8 shows towns and highways only; zoom 10 shows
  suburb names and the main road grid, which is what the owner asked to see when placing an area ("towns and suburb
  names, roads and built-up land"), and the browser only fetches the tiles in view, so the size is the server's.
  Stored in the public bucket under its content address (`<sha256>.pmtiles`, `immutable`), its one row in
  `outreach_maps.overviews`; the job refreshes it every 30 days (a failure tries again in 6 hours), and a refresh that
  changed it deletes the file it replaced. `Maps.Overview` (gRPC, signed in) gives its URL to the admin panel only (the
  [AdminOnly] `OutreachMapsClient`); it is in no feed, so phones never see or download it. Approved as its own row in
  AGENTS.md's non-gRPC paths (2026-11-15). Setting: `Outreach:Maps:OverviewMaxZoom`. **Production and UAT** need the
  R2 bucket's CORS to keep allowing range reads from the admin panel (as for regions), and Cloudflare caches a 57 MB
  file well under its limit; nothing else.
- **Answered in the interview (owner, 2026-11-15):** everyone on the Map tab can look past the edge of the built areas,
  not only in Map areas; all of Australia shows, but areas can't be added outside Queensland (the address data is
  Queensland's) and the place search stays Queensland's.
- **How the admin map uses it (owner's pick on the decision page, 2026-11-16: "the ground says where walkers have
  maps").** The overview draws under the region maps on every job of the Map tab, so the map pans over all of Australia
  (zoomed out to about zoom 3). Land with walker maps is drawn clear; everywhere else sits under a grey veil; over the
  Queensland border the veil deepens and hatches; waiting and switched-off regions keep their dashed outlines. A key,
  *Where walkers have maps*, sits bottom left whenever the view reaches past the built regions. Outside the built
  regions the zoom stops two levels past the overview's own (zoom 12, about suburbs): stopping a pan out there eases the
  map back out, and framing anything inside lifts the stop again. Coverage, Places, Reports, Saved areas and Plan a day
  say at the top that they work where walkers have maps (Map areas doesn't: it's the place to add one). Map areas →
  Add a map area marks squares outside Queensland ("Outside Queensland") and won't add an area that is all outside it.
  Before the overview is first built, the map behaves as before: held to the built regions and hatched beyond them.
  Planning a day keeps its own map of the day's region.

### Where map areas overlap (fixed 2026-11-15, feedback #109)

Areas keep their own grids, so two areas can overlap (*South Brisbane* over the south of *Around the church*). The owner
saw the admin map hatch over built maps (Bulimba, Coorparoo, Annerley and Moorooka), cut diagonally along the west of
*Around the church* when zoomed out, and stack "No homes" boxes. The region files were whole (each covers zoom 0 to 15
over its own square); the drawing was at fault:

- **The hatching was one invalid shape.** Everywhere outside the maps is one polygon with the built squares cut out of
  it. Its outline was traced as if every square sat on one grid, so two overlapping areas gave two holes that overlap,
  and MapLibre's triangulation of that polygon drew stray hatched triangles: the diagonal cut, worst zoomed out where one
  tile holds the whole polygon, and the block over Annerley and Moorooka. Now the outline is the true union of every
  built square, whatever its grid (`MapCover`, Platform.Ui).
- **A square that's off, waiting or empty is drawn only where no area has a built map**, with its label in the part
  that's left or not at all. One area's switched-off inner city no longer hatches another area's built suburbs.
- **Each street counts once on the coverage map:** where regions overlap (two areas, or neighbours' 2 km margins), a
  street belongs to the region whose square holds its middle, for the count, the lines and *Draw round streets*; every
  region's view now sees the campaign's coverage whichever region it was recorded in.
- **On the phone nothing changes:** a walk or a day's route uses one region, so one map and one set of streets, and
  coverage is keyed by OpenStreetMap street, so a street walked from either area is done in both.
- **Areas share one grid (owner, 2026-11-15:** "One shared grid", asked whether a new area that overlaps another
  should snap to it). A new area takes the oldest area's grid (same square size and lines) and is the squares of that
  grid that its square reaches by at least a quarter of a square.

### A square can be in more than one area (2026-11-16)

The owner, shown *Add a map area* refusing with "A region you add is already in another area. Switch it off there
first.": "what? no. we have square blocks, and cities aren't perfect squares. regions will have to be able to overlap".
Areas describe places staff care about (a city, a suburb cluster), and those overlap. The refusals and the leaving out
of squares another area has on (2026-11-15) are gone; the shared grid stays.

- **A square is built once and shared.** Its build state lives in `outreach_maps.squares` (waiting to build, no homes,
  its last version and name) and its region (the map file, the streets file, its letterboxes, its feed record) belongs to
  the square, not to an area. `outreach_maps.cells` is now only "this area includes this square, on or off". A square's
  id is the grid's id and its place on the grid (`church-c3`, `church-rm1c3`): every area on the shared grid gives the
  same square the same id, so its region id never changes when areas come and go. The grid's id is the oldest area's
  id when the grid was made (`areas.grid_id`; *Around the church*'s ids are unchanged).
- **A square is on while any area has it on.** Adding an area or switching a square on where another area already has
  it builds nothing and downloads nothing new; the estimate gives that square's real size and says which areas already
  have it (`CellEstimate.AlsoIn`). Switching it off in one area, or deleting that area, leaves it for the others; only a
  square no area has on is deleted (files, feed record, addresses), and *What uses a region* lists only those. Each
  area's drawer says where else a square is ("also in Around the church"), and a square switched off here but on
  elsewhere reads "Off here · Around the church keeps it on phones" (shortened 2026-11-18, #46: the longer sentence
  wrapped to a word or three a line in the drawer in Safari)
- **Building:** an area's build builds the squares it has on that are waiting, whichever area asked for them; an area
  waiting only on squares another area built finishes at once. *Rebuild* marks all of the area's squares, shared ones
  included. An area left built while a square it has on still waits (another area asked for it, then switched it off)
  goes back to waiting so the square still builds.
- **Phones download each square once**, as the regions feed has one record per square; coverage and planning already
  count each street once where regions overlap.
- **Areas made on a grid of their own move onto the shared grid by themselves** at start-up (dev's *South Brisbane*):
  the squares of the shared grid that its switched-on squares reach by a quarter, those already built shared at once
  and the rest built by the next run; its old regions are deleted (their ids change once). The owner has nothing to do.
- **The admin map opens on the church**: the regions list now carries the church's location, as a region no longer
  belongs to one area.

### Shaping an area while it builds (2026-11-18, feedback #46)

The owner, shaping *North Brisbane* in UAT: "Can't switch off zones while they're being built... which means I can't
keep making the rest of the areas without the zones being saved properly". Switching off (and deleting an area) was
refused while its build ran, because the build reads its list of waiting squares once at the start: a square switched
off mid-build had its region, files and addresses deleted by the save, and the build then published it again, so it
came back in the feed and the media bucket while off.

- **Every change is saved at once, whatever the build is doing.** Switching off, on, adding and deleting an area never
  wait for a build, and several saves in a row work.
- **The build checks before each region.** A square switched off while waiting is dropped from the run; one whose map
  is being cut when it's switched off is thrown away before anything is uploaded; one switched off while the area
  rebuilds stays deleted. A square added joins the queue: the area goes back to waiting and builds it next.
- **One lock guards region files** (`RegionFilesLock`, a Postgres advisory lock): publishing a region (the still-on
  check, the uploads and its records), replacing a build's addresses, clearing empty squares and forgetting old files
  take it, and so does switching off. A save waits at most for one region's upload.
- **No area is left built while it has squares waiting.** A save that lands as a build finishes can leave its new
  squares waiting in a built area; the build job puts such an area back to waiting before it sleeps.

### The map's look (2026-11-15)

`src/Platform/GSBC.ChurchApp.Platform.Ui/wwwroot/map/`: `map-style.js` builds the MapLibre style for a region's map
file, light or dark, and `glyphs/` holds Montserrat 400 and 600 as map glyphs (made by `tools/outreach/map/glyphs.mjs`;
Latin and punctuation only, as the brand fonts are subset). It ships with the app and the admin panel, so it works
offline. There are no icons or sprites: the map names streets and suburbs and draws nothing that competes with a
walk. The look was put on the decision page (`.impeccable/mocks/outreach-map/`) while the owner was asleep; the station
built *What bounds a walk* (parks in sage, schools, shops and industry in beige, main roads with a firm edge, so a
short walk's reason shows) and kept *One calm sand page* and *The houses themselves* there to switch to: each is a
`look` in `map-style.js`. What's drawn on top is the screens' job: the walk in deep aqua (bright aqua at night) with a
white edge, streets walked recently in ink-3 at 45%, you in orange.

## Foundations: records, feeds and services (built 2026-11-14)

Built overnight by the foundations station while the owner slept. Everything marked *Claude's default* is the owner's to
change. The module is `Features/Outreach` (Contracts, Api, Client, App, Admin) beside the route engine (`Routing`) and
the maps station's regions (`Maps`); schema `outreach`.

### Outreach is a ministry

- **A ministry runs outreach by turning on the Outreach part** (Settings → *What it uses*; `MinistryParts.Outreach`, off
  for every ministry until a leader turns it on: a migration added it to every existing ministry's parts that are off).
  *Claude's default*: more than one ministry may run it (a missions ministry and an outreach team, say); they share
  the same campaigns and records.
- **Permissions** (Access, at the ministry; `OutreachPermissions`):

  | Node | Allows | Who holds it |
  |---|---|---|
  | (none) | Walk, mark, report, claim a route, doorknock | Anyone with the app, signed in or not (`[AppInstall]`) |
  | `outreach.reports.view` | See campaigns, coverage, totals and the day board; opens the admin page | Leader, Admin and Team of the Outreach ministry |
  | `outreach.plan` | Campaigns, outreach days, routes, saved areas | Leader, Admin |
  | `outreach.review` (sensitive) | Walkers' reports, follow-ups with contact details, clearing No junk mail and hostile marks | Leader, Admin |
  | `outreach.settings.change` | Settings, exclusion zones and addresses | Leader, Admin |
  | `outreach.coverage.expire` | Mark streets not done before the rest period ends | Leader, Admin |

  The ministry roles get these through `AddToSystemRole` (as Rosters does); every ministry's leaders hold them at their
  own ministry, but the server only accepts a ministry that has Outreach on. A global **Outreach Manager** role
  (`outreach.*`, *Outreach* in Access) is for staff who run outreach without leading the ministry; it also covers the
  maps station's `outreach.maps.manage`. The Owner has everything.
- Every admin request carries the ministry it acts at (`IScopedRequest`); an empty one is allowed only for global holders.
  The settings feed lists the ministries running outreach (`MinistryIds`), refreshed every 15 minutes and on any save.

### Campaigns

- A campaign: name, what's handed out, its bundle size, bundles made, optional start and end dates, how many days
  before its end it wraps up, an optional area (a polygon) or regions, a leaderboard switch. **General outreach** is
  always there (seeded with a fixed id), can be renamed, has no dates or stages, and can't be deleted. A walk carries one
  or more campaigns (none chosen means General) and records coverage for each.
- **Deleting a campaign** (*Claude's default*): refused while it has an outreach day still to come ("Delete or move them
  first"); otherwise its coverage, no-answer doors and past days (with their routes and claims) go with it, and its walks
  stay in the totals without it.

### Campaign stages (owner, 2026-11-15, #108)

The owner: "switch the campaigns to be more similar flow to the life groups page. "Preparing" -> "Ongoing" -> "Wrapping
Up" -> "Finished". Preparing can be used to mark out areas or whatever, getting ready for it. ongoing when they're
actually on. Switching to "wrapping up" (either automatically say a week before, or otherwise) sends out a notification
to the church that that outreach campaign will be ending soon so that they can make sure to get any tracts left done."

| Stage | Staff | Walkers |
|---|---|---|
| **Preparing** | Mark its area, plan its days and routes | Don't see it (owner: hidden until it's on) |
| **Ongoing** | Everything | Carry it |
| **Wrapping up** | Everything; the church has been told it ends soon | Carry it |
| **Finished** | Read only, except its name, what's handed out, bundles made and the leaderboard; no new outreach days; moving it back to Ongoing opens it again | Don't carry it; its coverage is kept for looking back |

- **Moves by its dates** (`CampaignStages`, tested): Ongoing on its start date, Wrapping up its *wrap-up days* (1 to 60,
  7 to start, per campaign) before its end date, Finished the day after its end date. The keeping job (every 15 minutes)
  moves it; phones work the stage out from the same rule, so a campaign starts and stops on time offline.
- **Moves by hand** (a card's ⋯, dragging it on the board, or the stage line in its record; `MoveCampaign`). A move by
  hand holds until the next of its dates comes: a campaign moved back to Preparing after its start stays there until its
  wrap-up date. Changing its dates or wrap-up days puts it where its dates say (*Claude's default*).
- **No start date** keeps a new campaign in Preparing until it's moved; **no end date** means it never wraps up or
  finishes by itself. Campaigns from before stages took their stage from their dates (a migration).
- **Telling the church:** entering Wrapping up, by hand or by its dates, sends one notification, once per campaign (moving
  back and forward again doesn't repeat it): "Carols ends on Mon 14 Dec / Help get the last invitations to carols out
  before it ends.", opening Outreach in the app. **Who:** everyone the app's announcements reach
  (`NotificationAudience.Everyone`: every phone with the app, signed in or not), through the Notifications feature's
  sending, quiet hours and pacing. It is its own kind, **Outreach announcements** (`outreach.ending-soon`), on by
  default, which anyone can turn off in their notification settings (owner: "make it "Outreach Announcements" category,
  default on"). A backend run beside main with `Dev__PortOffset` sends no push.

### Bundles (owner, 2026-11-15, #100)

The owner: "this should be per campaign. different paper thicknesses can mean different bundle sizes", and "might be
good for our staff to put in the total number of bundles made, so they can track how many actually went out vs how many
were printed".

- **Bundle size per campaign** (1 to 1,000 letterboxes). A new campaign starts with the church-wide setting (Settings →
  *Bundle size for new campaigns*); a campaign from before this change, with none of its own, uses the church-wide one.
  The day planner (sizing routes by bundles, a route's bundles), the printed route maps and the phone (bundles to take
  for a walk or a route, the walk screen) use the campaign's own; a walk carrying several campaigns uses the first.
- **Bundles made** (optional): how many were printed or packed. The board and the record say "About 38 of 60 bundles
  out", from the campaign's letterboxes divided by its bundle size, rounded up.

### The campaigns board (2026-11-15)

Decision page `.impeccable/mocks/outreach-campaign-stages/` (A cards with time lines, the record on its own page; B cards
open in place; C a list by stage with the record beside it). The owner picked **B**. Surface brief:
`.impeccable/surfaces/each-admin-components-campaignsdesk-razor-e291a688.md`.

### Settings

One record (`OutreachSettings`, feed `outreach.settings`) with the engine's `RouteSettings` names 1:1 (rest days, pace,
house, unit, door and unit door seconds, bundle size, spare share, connector limits, the walk to the first open street,
reach thresholds) plus the screens' own: doorknocking in pairs, how long No junk mail marks (730 days)
and done follow-ups (90 days) are kept, and what counts as a walk (fastest 9 km/h, longest 30 km). Defaults are in
`OutreachDefaults`; the server refuses values outside sensible ranges (`SettingsRules`). The rest period is days: 91 for
"three months".

### Coverage

- One row per street side (or stretch, in thousandths) per campaign: date, source (casual, day route, area), the walk
  and the day, the stretch's middle point and length, and the region it came from. Streets are the engine's stable
  `StreetKey` ("way/from/to"), so coverage survives a rebuild of the map data.
- **The feed** `outreach.coverage` has one record per campaign and street: the newest walk of each piece of each side
  within the rest period (`CoverageRules.Merge`). A street leaves the feed when its last piece passes the rest period.
- **Expiring by hand**: staff choose a campaign and an area (by the stretch's middle point) or a list of stretches; those
  rows are marked expired and the streets reopen at once in that campaign only.
- Coverage older than a year is deleted; the walks' totals keep it in the reports.

### Walks are recorded as they go

*Claude's decision*: a walk is a phone-made id plus numbered pieces (`RecordWalk(WalkPiece)`), each sent through the
outbox as the walk goes: the stretches covered since the last piece, those skipped or taken back, metres walked, doors
and conversations, and `Ended` on the last one. The first piece creates the walk (with its campaigns, mode, day and
route). **Why:** a walk cut short (a flat battery, no signal for an hour) still counts everything up to its last piece,
retried pieces are recognised by (walk, number), and no message grows with the walk.

- **Plausible before it counts** (`WalkRules`): a piece whose times are in the future or more than a week old, that makes
  the walk faster than the fastest setting or longer than the longest, or that brings the street the walk marks done to
  more than the whole walk went (a quarter over plus 150 m, judged over the whole walk since 2026-12-13, not per piece),
  is kept but marks nothing done; the walk is marked doubtful with why and leaves the totals. Its distance, tracts,
  doors and conversations still count on the walk. The phone's figures are trusted otherwise (the server has no street
  graph; checking lengths against it is open). See *The first real walk* below.
- A casual walk started during an outreach day of one of its campaigns counts toward that day.

### What walkers mark

- **No junk mail** (`NoJunkMail`): the letterbox's address key (and street, side and position) goes into `outreach.skips`
  as "skip this letterbox" in every campaign, kept two years from the last time anyone marked it. The walker who marked it
  can take it back within a day; staff clear it (`outreach.review`). Never shown with who made it.
- **Spoke to someone** is a count on the walk; nothing about the people.
- **Skipped this bit** and corrections take the walk's own coverage back off those stretches.
- **Reports** (`Report`): a reason (not a home, unsafe, a complaint, wrong on the map, other), the place, a **mandatory
  note** and an optional photo (uploaded through the outbox into Media's *Outreach reports* area, readable only by
  `outreach.review`; deleted once the report is dealt with). Staff mark it *never deliver there* (it becomes an excluded
  address), *fixed* or *dismissed*, or delete it. *Not a home* from the walking screen is a report too, so it carries a
  note. Resolved reports are deleted after 90 days.

### Doorknocking

- *Knocked, no answer* keeps only the address and campaign, for the campaign's rest period, so a later doorknock tries
  again (not yet in a feed; the engine's `Reopened` reads it in stage 2).
- *Spoke* is a count. *Spoke, follow-up wanted* keeps a first name, contact and note **only when the walker ticks that
  they agreed** and gives a contact; otherwise nothing is kept (`DoorRules`). A kept follow-up notifies the outreach
  leaders (`outreach.follow-up`, waits until marked followed up) and syncs to their phones (`outreach.follow-ups`,
  open ones only); done ones are deleted after the settings' days, open ones after a year.
- *Hostile* adds the address to `outreach.skips` as "skip the letterbox and the door" in **every** campaign, until staff
  clear it.

### Outreach days, routes, claims and areas

- A day: campaign, start and end (a time window), meeting point and place, note, letterbox or doorknock, published. A
  route: a list of stretches with its start, letterboxes, metres and minutes, a number, and a **six-letter code** for its
  QR (`ABCDEFGHJKMNPQRSTUVWXYZ23456789`, unique). Published days within four weeks, and until a day after they end, are
  on phones (`outreach.days`, `outreach.routes`).
- **Claims**: a first name (required), several per route, the claimer can take theirs back; all deleted when the day
  ends (`outreach.claims`).
- **Saved areas**: a name, a polygon and a note, for planners (admin only).
- The day board (`OutreachAdmin.Board`): each route's claims and how much of it was walked since the day began
  (a stretch counts once 90% of it is covered).

### Walkers and history

- Walks are kept per install, and per person when signed in. **Counted by name** is one switch (`Counting`, default
  on): off, the person's walks count only in the anonymous total, on every leaderboard and report, past walks included.
  The person's own history (`outreach.mine`) shows every walk either way. Signed-out phones keep their own (stage 2).
- **Leaderboards** (`outreach.leaderboards`) for campaigns with the switch on: the top 20 named walkers as "Sam S." and
  everyone's total, refreshed every 15 minutes and published only when changed. **Going in v2** (owner, 2026-11-18),
  with *Counted by name*: signed-in walkers are always counted by name (*Outreach v2*).
- **Deleting an account** (`OutreachPersonData`): their walks stay, without them; their history, counting choice and
  route claims go; their reports, follow-ups and marks stay without who made them.

### Limits (*Claude's defaults*)

Per phone per day: 20 walks, 150 No junk mail marks, 400 doors, 20 reports, 20 claims; past that the outbox waits until
tomorrow. Each walk: 2,000 pieces, 300 stretches a piece, 500 doors or conversations a piece.

### Feeds

| Feed | Audience | Records |
|---|---|---|
| `outreach.settings` | everyone | the settings and the ministries running outreach |
| `outreach.campaigns` | everyone | every campaign |
| `outreach.coverage` | everyone | per campaign and street, the newest walk of each piece within the rest period |
| `outreach.days`, `outreach.routes` | everyone | published days from four weeks ahead to a day after, their routes |
| `outreach.claims` | everyone | first names on routes until the day ends |
| `outreach.skips` | everyone | No junk mail (letterbox) and hostile (letterbox and door) addresses, never who or why |
| `outreach.exclusions` | everyone | exclusion zones and addresses, with "Don't letterbox" only where staff chose to show it; never the reason or caller |
| `outreach.leaderboards` | everyone | per campaign with a leaderboard |
| `outreach.mine` | own records | your walks and your counting choice |
| `outreach.follow-ups` | `outreach.review` at the ministry | open follow-ups |
| `outreach.desk` | `outreach.reports.view` at the ministry | markers for the admin panel |
| `outreach.regions` | everyone | the maps station's regions (`Maps`) |

### The admin page (2026-11-14)

Outreach in the admin panel (Ministries & groups → Outreach, `/outreach`): **Campaigns** (the workbench: the list with
what's handed out, dates and this month's letterboxes; the chosen campaign with its letterboxes, km and outreach days,
its fields, Cancel and Save, Delete in its ⋯), **Follow-ups**, **Reports** (lists with the chosen one beside them) and
**Settings** (grouped cards, one Save). Decision page: `.impeccable/mocks/outreach-desk/` (three structures; the station
built C, *Campaigns as the workbench*: campaigns are records, settings are settings; A and B stay on the page for the
owner). The planner, coverage map, day board and exclusions screens are stage 2. Notifications open its Follow-ups and
Reports tabs; the phone's follow-up page is stage 2.

### Coverage, numbers and places in the admin panel (built 2026-11-15)

Built overnight by the reports station while the owner slept; *Claude's default* marks what's the owner's to change.
Decision page: `.impeccable/mocks/outreach-coverage/` (A the map is the desk, B numbers lead, C a coverage map with a
working rail). The station built **C** (*Claude's default*): coverage is a job of its own with the map and a rail ruled
off where every workbench keeps its record, numbers get their own tab rather than hiding the map, and the places
outreach skips are a list and record like every other admin list. A and B stay on the page.

The Outreach page's tabs were then Campaigns, Coverage, Numbers, Places, Follow-ups, Reports and Settings (since 2026-11-15, Coverage, Places, Areas and Reports are jobs on the Map tab: *The Map tab*).

- **Coverage:** a campaign's streets done within its rest period, on the region's map, each side drawn in one deep-aqua
  ramp that fades to the map's ground as the rest period ends (the legend is the same ramp: this week, half the rest
  period, "open again"). Two figures: streets done of the region's streets with homes, and the share of its
  letterboxes. No junk mail and hostile marks and the places outreach skips can be shown or hidden. **Mark as not
  done**: click a street (both sides) or draw round streets (a lasso, by each stretch's middle, as the server matches);
  the rail says how many sides and letterboxes and when they were done, and marking them applies at once with an
  **Undo** (`UndoExpiryAsync`: the expiry's time is returned and puts back exactly the rows it expired). *Claude's
  default*: undo rather than a confirm, since it is cheap to reverse and a confirm would be clicked through.
- **Numbers:** letterboxes, km, walks and conversations (doors when any) for the last 13 weeks, this year or the last
  12 months, all campaigns or one, each against the period before; letterboxes by week or month as a trend line with
  the period before dashed; a table per outreach day (`TotalsBy.OutreachDay`: walks during the day, the day's date and
  campaign); walkers counted by name ranked by letterboxes, then the walks of people counted without a name in one
  line. The leaderboard switch stays on the campaign; the walkers list says which campaigns show one in the app.
- **Places:** one workbench of areas and addresses outreach skips, No junk mail and hostile marks, filtered in the rail.
  An area is drawn on the map (name, why, note); an address is clicked on the map (the nearest letterbox on that side)
  with why, who asked (admin only) and whether walkers see a Don't letterbox marker. No junk mail and hostile marks are
  cleared from the ⋯. Who marked anything is never shown. Areas need `outreach.settings.change`; marks
  `outreach.review`.
- **Reports:** the place on a map and the walker's photo (opens in the picture viewer); *Never deliver there* skips the
  letterbox, *Skip an area round it* draws an area instead (`ReportResolve.Area`; the zone is named after the place and
  keeps the walker's note), and the reason maps to the exclusion's.
- **Settings:** every field says its usual value; *Spare tracts* (the engine's spare share, as a per cent) joins How
  long a walk takes. **Map areas** (for `outreach.maps.manage`): each area's state (with a progress bar while it
  builds), regions, letterboxes and download size, with Rebuild, Rename and Delete in its ⋯. An area opens on its own
  map page (`/outreach/map-areas/{id}`, built 2026-11-15, replacing the typed latitude and longitude): its squares on
  the map, clicked to switch off or on or (a + on the edge) to add, the regions listed on, off and changing with
  switches, and the change saved from the pane's foot, asking once before anything goes. *Add a map area*
  (`/outreach/map-areas/new`) finds a town or suburb by name or takes a click on the map, with the reach (1 to 30 km,
  10 to start) and a name, and shows the squares and the estimate before *Add and build it* (*Map areas you can shape*).
- **Seams:** `IOutreachMapsService.RegionsAsync` (signed in; the same as the public regions feed) gives staff without
  `outreach.maps.manage` the regions; `StreetGraphLoader` (Outreach.Client) fetches and caches a region's streets for
  the admin panel, shared with the planner. The shared map gained a `Covered` line style with an age, and colours given
  as theme tokens.

### The Map tab: one workspace (built 2026-11-15)

The owner, after #107 ("places should probably be more of a map admin screen, instead of a tab off the side with a tiny
map") and seeing the same small side-pane map on Places, Areas and Reports: "I'd rather - a single large map "admin
panel", that a lot of these things could be condenced into. a map, with a good overlay with tools/etc, collapsable
panes, etc. can also be used to expand and change "Map Areas" and view coverage. all in one place".

- **Settled in the interview (owner, 2026-11-15):** a **Map** tab in Outreach (the tabs are now Campaigns, Map, Days,
  Numbers, Follow-ups, Settings); planning a day's routes is **a mode of the map**, not its own page; the map opens on
  **whatever you had last** on that computer (first time: coverage); laptops (1280 to 1440) first.
- **Chosen on the decision page** (`.impeccable/mocks/outreach-workspace/`): a dock of jobs down the map's left edge
  (Coverage, Places, Saved areas, Reports, Map areas, Plan a day), each pulling out its own drawer, with what's chosen
  on the map in a card at the top right. The other two (a search box that finds anything; layers on the left and the
  record on the right) stay on the page.
- **What went:** the Coverage, Places, Areas and Reports tabs; the Map areas group under Settings and its pages
  (`/outreach/map-areas/…` now open the Map tab's Map areas); the planner's page (`/outreach/days/{id}/plan` forwards to
  `/outreach/map?day={id}`). Every tool, layer and drawer is still behind the same permission as before. The phone is
  unchanged.
- **Typing an address (#105):** the map build keeps each built region's primary addresses (`outreach_maps.addresses`:
  number, unit, street, suburb, a search key, the point), replaced when a region is rebuilt, removed when it's switched
  off or its area deleted, and filled in by the build job for regions built before. `OutreachAdmin.FindAddresses`
  (gRPC, `outreach.settings.change`, the same as saving a skipped address) matches "3/12 Smith St", "12 smith street
  albany" and short or long street types, the house before its units; the admin panel turns a match into the
  letterbox it belongs to. *Claude's default:* taken from a stopped station's unfinished branch after review, rather
  than written again.
- **Drawing (#106):** every polygon (a skip area, a saved area, an area round a report, a day's area) shows a navy bar
  at the top of the map with the instruction, *Undo last point*, *Cancel* and *Finish*, never in the attribution's grey.
- **App health errors fixed (dev, 2026-11-15):** `ObjectDisposedException` and `JSException` in `MapSketch.AttachAsync`
  while the owner used Places: the drawing tools attached to a map that had just been replaced, or after the page that
  owned them had gone. Each attach now checks it's still the latest for the map that's there and drops tools made too
  late, and the map's handle says when it's gone.
- **No hitch when the coverage figures update (2026-11-16):** the owner: "map view hitches every time this is
  recalculated. make it offthread or otherwise not something we're hitching on", then "can we not just chuck the calc
  onto the server instead? … or at least, just make it non-blocking". Measured in the admin panel (dev build, a pan
  across the church area onto South Brisbane, with coverage on about a third of the streets): every settle counted
  in 60–1,000 ms (Chromium) or 9–290 ms (Safari's engine); a new region's streets took 20–550 ms to read; building its
  coverage took 1–3 s; and every redraw sent all the coverage lines as JSON again (2–5 s). WebKit stalled 0.6–1.4 s
  after most pans, Chromium up to 7 s. Now:
  - the count stays in the browser and is a sum over a grid of street cells (about 500 m), built once per region with
    each cell's totals: 0–2 ms for any view, the same figures as before. *Claude's default*, over the server: the server
    holds no street index (it would read whole `.streets` files, up to 1.5 MB a region, per call or need a new one),
    each call adds a round trip, and the browser already has those streets to draw coverage and find the street you
    click.
  - reading a region's streets (unzipping it too), building its coverage and making its lines run in slices of about 8 ms that give the
    browser a turn between (`FrameBudget`, Platform.Ui), never on a WASM thread. "Counting…" shows until every region in
    view is built.
  - each region's coverage lines go to the map once, as numbers rather than JSON, and only the regions that changed
    are added or taken away (`MapView.LineSets`, maplibre's `updateData`).
  - which region owns a street (each street counted once where areas overlap) checks only the regions near it.
  After (with the Australia overview underneath): in Safari's engine most pans show no frame gap over 60 ms; a pan
  that loads several new regions at once can still show one of 110–210 ms, varying run to run. In Chromium the long
  frames left are maplibre's own drawing in headless software GL. The other map jobs don't recompute anything when the
  map moves.

### The Map tab, round two (2026-11-17)

The owner's feedback from dev (#117–#123, admin panel in Safari on a Mac):

- **Typing kept losing its place (#117, #120):** every box in a Map tab drawer or card (Places' search, a saved area's
  name, a skip area's name) lost focus after each letter. Blazor's `SectionOutlet` keys what it shows on the
  `RenderFragment` it was given, and each job handed it a new one on every render, so the whole drawer or card was
  rebuilt per keystroke. `StableSection` (Platform.Ui) hands the outlet one fragment for its life; every section on the
  Outreach desk goes through it and `SectionRules` holds it. The Days tab never used sections and wasn't affected.
- **The full map (#123, owner: "more realestate … not a full browser maximise"):** chosen on the decision page
  (`.impeccable/mocks/outreach-map-max/`, the owner's steer "floating panel, but allow the user to also move it to the
  right side", then *Drag it by its head*). Full map, top right of any `MapWorkspace`, hides the admin sidebar, the
  title band and tabs and the dock; the job's panel floats on the map with the job as a menu in its head, a grip, and
  its fold. Drag the head to the other side (or *Move the panel right/left* in that menu); the side is kept on that
  computer, the full map until the tab closes. Esc leaves it unless a menu, sheet or drawing is open. Tools, cards and
  pins on the map keep clear of the panel, and framing (a day's area, matches) leaves room for it and the tool rail.
- **Asked by the orchestrator after Route areas merged:** the route list keeps its Time column at 1360px and under
  (it was hidden there), and area chips hold room on the map so street names give way to them.
- **Adding an address to skip (#118, "why would I put info for one form in another form"):** the card has its own
  *Find the address* search (`OutreachAdmin.FindAddresses`); up to three matches within 15 km of the map's view are
  numbered in the card and on the map, and the map frames them (with none that near, the three nearest instead); the
  rest are named by suburb as off the map. Clicking a letterbox still works; *Choose a different address* goes back.
  Places' drawer search now finds places already skipped (owner: "search is search. form is form. keep them separate").
  Chosen on the decision page (`.impeccable/mocks/outreach-skip-address/`, *numbered on the map*).
- **Don't letterbox marker on by default (#119):** a new address to skip, in Places or from a walker's report, shows
  walkers the marker unless it's turned off. Existing skips keep what they have (the dev database had none).
- **Opening a day "reloaded the page" (#122):** it never reloaded; the Map tab swapped its whole workspace for the
  planner, which loads the day and its streets and builds its own map, so the dock, drawer and map vanished for a moment
  and the heading grew when the planner's actions arrived. The planner now keeps the dock and a drawer frame while it
  loads, and the title band keeps the actions' height. The map itself still redraws, because the planner has its own
  map (*Open* below). The panel's links and the Days tab's *Plan the routes* were already in-app links.
- **Map details:** the credits sit on one line with ⓘ for the full text (every map, the phone's too); start, pin and
  meeting places and every map pin keep their room so suburb and street names give way (every map); a chosen address lands beside the card, not at the
  map's edge.

### Open (for stage 2 and the owner)

- Checking walked lengths against the street graph on the server (today the phone's figures are trusted within the
  speed and length limits).
- A new exclusion zone doesn't yet flag the day routes it touches.
- ~~The coverage map shows one region at a time; streets in two regions' overlap show in both.~~ The map workspace shows
  every region in view, each street once (2026-11-15, *Where map areas overlap*).
- Taking an area as a claim (the 2026-10-27 draft's *Areas*) isn't built: areas are the planners' for now.

## Planning outreach days (built 2026-11-15)

Built overnight by the planner station while the owner slept. *Claude's default* marks a choice the owner hasn't made.

### Where it is

- **Admin panel → Outreach → Days:** the `Workbench` list of days (when, routes, a state: To plan, Ready, On now, Done)
  and the chosen day's details: campaign, date, start and end, where people meet, letterboxing or doorknocking, a note
  for walkers; its routes, letterboxes and claims; and the way into its routes. New outreach day suggests the next
  Saturday at the last day's times and meeting place.
- **The day's routes** (`/outreach/days/{id}/plan`): the map and the routes table side by side (`MapDesk`), the same page
  before and on the day (*Plan* and *On the day*). Decision page `.impeccable/mocks/outreach-planner/`: three
  structures; the station built C, *the map and the routes table*, because planning and the day itself both happen on
  the map. A (the day as a board of routes) and B (the day as its printed maps) stay on the page for the owner.
- **Outreach → Areas:** saved, named areas drawn on the map, with a note; renamed and deleted there, also saved from the
  planner ("Save this area for next time").
- **The phone:** *How the day is going* (`outreach/days/{id}/board`), linked from the day's page for anyone with
  `outreach.reports.view`. Read from the store (Sync), so it works at the meeting point with poor signal.

### Planning

- **Draw the area** (click the corners) or **start from a saved area**; it's split by the engine's splitter into routes of
  about a target size, in letterboxes (default 100, about an hour), minutes or bundles. The campaign's coverage within
  the rest period is left out (grey on the map) unless *Include streets done recently* is on. Coverage is judged on the
  day's own date, so streets done long enough before the day are open again.
- **Tools** (the rail on the map, as the POC had them): select, draw the area, scissors, brush (drag; a click takes the
  whole street), lasso (into the chosen route, or a new one), eraser (leave streets out of the day), start pin, meeting
  point, undo and redo. The chosen route floats a bar: lock or unlock, split in two, rename, merge with another route,
  leave its streets out. Rebalance and Regenerate leave locked routes alone. Hovering a route shows its letterboxes, km,
  time, bundles and why it needs review.
- **Needs review** (from the engine): in pieces; more than 150 m between streets in one go; more than 250 m in all.
- **The draft saves as you go** (to the day, `SaveDraft`), so a day can be left half planned. Sections are kept as
  stretches by the streets' stable keys, so a rebuild of the region doesn't lose it (`RouteDraft.Restore`).
- **Publish** sends the whole set of routes (`PublishRoutes`). Nothing reaches walkers before that, and publishing with
  routes still flagged asks first, listing them. A route kept from before keeps its six-letter code, so maps already
  printed still open it; routes taken away lose their claims. A published day with no draft opens its routes for
  editing as they are.
- **The meeting point** is set with its pin on the map (*Claude's default*: the day's form only names the place; the
  centre of the region until a pin is set).

### Several areas a day (2026-11-17, feedback #124)

The owner: "allow multiple area selections, such that the person can choose the actual routes individually if they
decide to, instead of the app splitting one big area into each route." Settled in the interview (owner, 2026-11-17):
a route drawn by hand is outlined by clicking its corners; where they overlap, a route drawn by hand keeps its streets
from an area the app splits; most days will be mixed. Chosen on the decision page (`.impeccable/mocks/route-areas/`):
*areas live on the map, each with its own chip*; *routes grouped under their areas* and *choose what drawing does*
stay on the page.

- **A day has areas** (up to 30), in the order drawn. Each is either **one route as drawn** or **split into routes by
  the app** (as before). *Draw a route* (the pencil) makes one route of every street side inside the outline, and stays
  on so the next route is the next outline; *Draw an area to split* (the pentagon) and a saved area are split. Places
  to skip, streets left out of outreach and streets done recently (unless included) are left out of both kinds.
- **Overlaps:** every letterbox is in one route. A route drawn by hand takes the streets inside it from the app's
  routes; between two routes drawn by hand, or two split areas, the one drawn first keeps them; locked routes keep
  theirs. On the map the overlap is hatched with "Route 8 keeps these" in it, split areas are dashed and routes drawn
  by hand are outlined in their colour.
- **The chip** of each area (in the strip along the top of the map since 2026-11-17, below) names it ("Faheys Rd ·
  split into 6", "Route 7") and its menu
  switches it between one route and split, redraws its outline, saves it for next time, or takes it off the day
  (a route drawn by hand: *Delete this route*). Redrawing a route drawn by hand keeps its number, name, colour and, once
  published, its printed code. Undo covers all of it.
- **Rebalance and Regenerate rework only the app's routes** (*Claude's default*, from the brief): routes drawn by hand,
  routes made with the lasso and locked routes stay as they are. Rebalance evens each split area's routes among
  themselves. Taking an area off the day takes its routes; any of its streets inside another split area are left out
  until Regenerate.
- **The routes list** stays one list, with a pencil on routes drawn by hand and filter chips (All, each split area,
  Drawn by hand) once there's more than one kind.
- **Downstream nothing changes:** publishing, printing, On the day and the phones get routes as before.
- **Stored** in the day's draft: each area's outline, saved area, and kind, and each route's area. A draft saved before
  this change (one outline) reads as one area split by the app, with every route in it (`DayDraft.Upgraded`, on the
  server when a plan is read and in the planner); no table changed, so there's no schema migration.
- **Shared:** `MapChipStrip` (Platform.Ui) holds the chips; map areas can be hatched (`MapArea.Hatched`).

### The map's feel (2026-11-17, feedback #125, #126, #127)

The owner, on the full map in Safari with a trackpad: "there's gaps in some of these routes … there needs to be some
indication there that it's still part of the route and not a glitch … want to avoid gaps where we can"; pinching over a
chip or popover zoomed the whole page; dragging the map sometimes selected a chip's text. Interview (owner,
2026-11-17): zoomed out, a route shows only its number and colour; a chip is mostly a control. Chosen on the decision
page (`.impeccable/mocks/route-map-feel/`): *numbers on the map, chips in a strip*; *one label per route* and *labels
step aside to the edge* stay on the page.

- **Why there were gaps:** the map drew only the stretches a route delivers to. The walk the app plans for a route
  (`WalkPlanner.Circuit`) also walks stretches with no letterboxes (a street with no homes, a path, a street left out)
  to get between the route's parts, and those weren't drawn. The side-of-street offset and the outline weren't the
  cause.
- **Walked through, no letterboxes:** each route now draws the stretches its walk passes through as round dots in its
  colour, under the solid stretches it delivers to (`PlannedSection.Delivered` and `WalkedThrough`), so a route that
  isn't in pieces reads as one whole. The same dots are on the printed maps (black) and the walkers' phones (the walk's
  colour); the planner's key and the printed key say "Walked through, no letterboxes" (the phone has no key).
- **A route really in pieces** still says "In pieces: its streets don't join up": the check counts a route's parts
  joined through the area's streets and the short links between them, for routes drawn by hand as for the app's, and it
  comes before every other review reason.
- **One mark per route:** a disc in the route's colour with its number. From zoom 14 its figures sit beside it
  ("546 · 2 h 48 min · needs review"); zoomed out, the disc alone. A chosen route keeps its figures at every zoom and
  the others show the disc. Discs keep clear of each other, the chips, the rail and the map's own place labels
  ("Meet here").
- **Chips in one strip** along the top of the map, from the tool rail to the top-right button, wrapping onto a second
  line when there are many (`MapChipStrip`). A route drawn by hand's chip says "Route 4", ringed in its colour; a split
  area's says "Faheys Rd · split into 6". Pointing at a chip lights its routes (the rest fade); its facts stay in the
  table and its menu, so no card opens beside the menu.
- **Pinch and scroll over anything on the map move the map** (chips, discs, pins, cards, menus, the key, the full map
  button), as over the map itself: Safari's pinch (`gesturestart`/`gesturechange`) and ctrl+wheel are passed to the
  map, so the page never zooms; a menu or card that can scroll still scrolls. Shared in `MapView`, so every map has it.
- **Nothing on a map selects as text when dragging.** A card's text and fields stay selectable.
- **Hover facts** sit below *Leave full map* (they ran under it), as a chosen thing's card does.
- **"More than twice the size you chose for routes"** works as designed: routes drawn by hand are checked against the
  size chosen for routes (about 100 letterboxes here), and these are 209–546. *Claude's note for the owner, unchanged:*
  when a planner draws big routes on purpose, every route says *Needs review* and the day says "5 need a look", which
  reads as a problem with the plan. Asking the owner whether a route drawn by hand should be held to its own size (or
  say "Bigger than the size you chose" without *Needs review*).

### Printed route maps

*Claude's decision*: made in the admin panel as a real PDF (`PdfDocument` in Platform.Common, `RouteSheets` in
Outreach.Client), downloaded as a file; no new server path. One A4 page a route, in black for any printer:

- Route number and name, the day, its times and where to meet, letterboxes, bundles to take of what's handed out, time
  and km; the route's **QR code** (`OutreachLinks.RouteLink`, the app's shared link, `/open/outreach/r/<code>`) with the
  code printed under it for typing in.
- **The map is drawn from the street graph** in vector, not from the tiles: every street in view in grey (main roads
  heavier), the route's streets thick black, walk-through stretches dashed, arrows along the way, the start, the meeting
  point when it's in view, street names (the route's in bold, others for finding your way, never overlapping or cut by
  the frame), a scale and north. *Why:* tiles printed in grey wash out on black-and-white printers, and vector stays
  sharp at any size. The brand base map stays on screen.
- **The streets in order**, with "both sides" or "one side", "(part)" streets, and letterboxes each; skips and
  "Don't letterbox" counts; "Keep the houses on your left and you'll cover both sides. Please walk in pairs."; the day's
  note; the map data attribution.
- Printing waits for the routes to be published, and for changes to be published, so a map never shows a route walkers
  can't open. Fonts are the PDF's own Helvetica (*Claude's default*; embedding Montserrat is open).
- **Open:** a web page with the route's map for someone without the app is a new non-gRPC path and needs the owner's
  yes (the walking station asked); today the QR without the app lands on the /open page that says how to get it.

### On the day

- The board shows each route's claims (first names), how much is walked (a stretch counts once 90% of it is covered
  since the day began; `DayProgress`, one rule for the server and the phone), and a state: Open, Claimed (not started),
  Walking, Done (95%). **Open routes come first**, with "Someone just arrived? Routes 3, 6 and 8 have no one yet."
- Admin: the same map, with what's walked drawn over the routes, and how many people are walking now. Phone: the list,
  with no map (*Claude's default*: a leader at the meeting point needs the gaps, one-handed).

### Deleting

- **A day** (*Claude's default*): its routes and claims go, and printed QR codes stop opening them; its walks and the
  streets they covered stay, as ordinary walks (the streets were walked). The Sheet says so, and warns when it's on now.
- **A saved area:** days planned from it keep their routes.
- **A route:** by leaving its streets out, or merging it, then publishing.

### Colours

Nine route colours (`RouteColours`), each 4.5:1 with white label text, on the map and in the tables; the chosen route
stays full colour and the rest fade.
## The phone (built 2026-11-15)

Built overnight by the walking station while the owner slept; *Claude's default* marks what is the owner's to change.
Design: `.impeccable/mocks/outreach-walking/` (three structures; the station built A, *Words first*, borrowing B's line of
stops for the end of a walk; B and C stay on the page for the owner). Detail: [design/outreach.md](../design/outreach.md).

- **Where it lives.** Outreach (`/outreach`) is a page any tab or Home tile can open: the Home tile `hub.outreach` (it
  replaces the coming-soon tile with the same key, so placed tiles keep working, and goes live while an outreach day is on)
  and a nav entry staff can put in the tab bar. It leads with your walk if one is on, then the outreach day if one is on,
  then *Got an hour? Walk from your door* (30 min, 1 hr, 2 hr, or a distance), the next outreach days, My outreach and
  Offline maps.
- **No *Around you* map** (owner, 2026-11-17, #110: "I'm not sure how it's useful anyway"). It drew the first region in
  the feed whenever location hadn't been asked yet, so it showed somewhere else. The page still keeps the map of the
  region you're in, in the background, once the phone already knows where you are.
- **Carrying campaigns** are chosen on Your walk, not the Outreach page (owner, 2026-11-17, #113: "Why do I need to
  change what I'm doing on the outreach page?"), and the plan redraws at once. The active campaigns you choose are
  remembered on the phone; none chosen means General outreach. A doorknock counts for one campaign (*Claude's
  default*), chosen in its own sheet and remembered separately, so it doesn't change what you carry for letterboxes.
  Before, the Outreach page never reloaded after the choice was saved: closing and reopening its sheet showed the old
  choice while the walk used the new one (#111).
- **Which way you face** (owner, 2026-11-17, #115): a fan from your dot on the walk and Your walk; detail in
  [design/maps.md](../design/maps.md), *You*.
- **The map while a region downloads** (#112): the map read only the kept copy, which reads nothing until the download
  finishes, so the first walk in a new region showed just the route on a blank ground. It now reads the region's
  PMTiles file by range from the media host until the kept copy is whole (the approved path; nothing new on the server).
- **Planning** runs the engine on the phone from the region's street file kept on the phone: from here (location asked
  only when you plan), a street you find by name (searched in the region's own street names, offline, no geocoder), or a
  pin dropped on the map. The plan shows distance and time, letterboxes and bundles, when you'll be back, the reach note
  with its reasons and the two ways to get more, and the streets. Doorknocking can't
  start without *I'm walking with someone* when settings ask for pairs. A walk may start at any time of day (owner,
  2026-11-15, #103: "there's no requirement to only walk during the day").
- **The walk.** Location runs in the background for the walk's length only (When In Use permission and iOS's blue
  indicator; started and stopped by the walk). Every fix goes into a journal on the phone, so a locked phone, a suspended
  page or the app being closed loses nothing; the follower reads it whenever the app runs. The screen leads with the
  street and side at display size, what's left on it and the next turn; the map follows you (drag to look around,
  *Follow me* to come back); progress, then two big marks (No junk mail and Spoke to someone; At a door when
  doorknocking), then Pause, ⋯ (Not a home or wrong on the map, Skipped this bit) and Finish. A light haptic when you
  start a new street, while the app is open. No junk mail marks the nearest home on the side you're on, with Undo.
- **Recorded as it goes:** a piece goes through the outbox every 90 seconds or when you reach a new street, with the
  street sides newly covered (never one already sent), skips, conversations and doors. The walk's state is kept on the
  phone, so it carries on after the app is closed, numbering included.
- **The end** shows what you walked and the planned streets as a line of stops, each ticked where the app saw you walk;
  untick what it got wrong (taken back), tick what it missed (added), save. *Keep walking* goes back to the walk.
- **After saving** (owner, 2026-11-17, #116: "should be just Save the walk, then straight to Outreach. Not My Outreach
  or the No walk on page"): Save the walk goes back to the Outreach page you planned from, which says *Your walk is
  saved* with its distance and letterboxes and a link to My outreach until you leave it (owner's pick A on the decision
  page). Before, Save opened My outreach; its Back went through history to the walking page, by then *No walk on*, and
  *Go to Outreach* added a fourth page. Now Save, the walking page's Back and *Go to Outreach* all return to the earlier
  Outreach in the history (`Shell.ReturnToAsync`), or replace the walking page with Outreach when there is none (the app
  was opened on the walk from the Live Activity), so Back from Outreach goes where you were before the walk. A Finish
  from the Live Activity opens the end screen and saving it does the same. There is no way to discard a walk; a walk you
  don't want is saved with everything unticked.
- **Two stretches of one side** of a street on the end list (#116: "Whimbrel St, east side" twice): the route leaves
  a street for a side street and comes back to the same side further along, so they are two stretches. They now say
  which end ("…, east side, north end" and "…, south end"; "middle" for a third). House numbers aren't in the phone's
  street file, so ends rather than numbers (*Claude's default*).
- **Ticked stretches count** in the saved walk's letterboxes (#116): a stretch ticked at the end because the app missed
  it was sent as covered but counted 0 letterboxes in My outreach.
- **The four short walks in #116** (10 m, 10 m, 50 m, 0 m) were four separate walks, each started and saved on its own
  (different walks, started 2:57am, 2:36pm, 5:04pm and 5:04pm, 8 seconds to 2 minutes each); one Finish saves one walk.
- **Doorknocking:** at a door, *Knocked, no answer*, *Spoke with them*, *Spoke, and they'd like a follow-up* (first name,
  phone or email and a note kept only when *They agreed to be contacted* is on; otherwise just a conversation), or *They
  want nothing to do with it* (explained, then confirmed). Check-in at start and finish is the walk's first and last piece
  (*Claude's default*: no separate check-in step).
- **Reports** (Not a home, Wrong on the map, Unsafe, A complaint, Other) need a note, can carry a photo of the place
  (queued with the report through the outbox into *Outreach reports*), and are for the nearest home to you.
- **Outreach days** list their routes with who's taking them (first names, "Sam, Ruth + 1"), Open and Yours. A route's page
  shows it on the map with the meeting point, its figures and streets, how much is done today, *I'll take this route*
  (a first name, asked once and remembered on the phone; taken back with *I'm not taking it after all*), and *Start this
  route*. Leaders who can see reports get *How the day is going* (the planner station's live board).
- **The QR on a printed map** is `https://<app host>/open/outreach/r/<code>` (`OutreachLinks.RouteLink`), the app's
  existing universal link, so it opens the route ready to start. **Without the app** it lands on the existing `/open` page,
  which says how to get the app. **No web page with the route's map for now** (owner, 2026-11-15: keep the get-the-app
  page), so no new path.
- **My outreach:** every walk saved on this phone, and your walks from wherever you're signed in, with totals; *Count me
  by name* for signed-in walkers (off: counted anonymously). Signed-out walks are kept on the phone (the last 200).
- **Offline maps:** each region with its size; the one you walk in is kept by itself, others by choice; Remove takes the
  files off the phone. The map reads the kept file by byte ranges through the native layer, so it works with no signal.

### Walking in the background and the Live Activity (2026-11-17, feedback #114)

The owner: "Let's use iOS live activities to let the user interact with this from home screen/etc. Also don't forget we
need background GPS while they're walking."

**Background GPS, checked on the Simulator** (iOS 26.3, a GPX-style track along the planned streets, 1.6 to 3 m/s):

- With the app on the Home Screen for 90 seconds and the phone locked for 150 seconds, the native layer kept recording
  (139 fixes while locked), the page's code kept running (its timers slowed to about one tick in two seconds), the walk
  marked streets (37 of 63 letterboxes, 880 m) and pieces went into the outbox while away. When In Use permission is
  enough; the location arrow shows in the status bar while the app isn't in front.
- Pause and Finish stop the GPS (no fixes after Pause; the arrow goes). Closing the app completely stops recording (a
  31-second gap while it was closed) and opening it again picks recording up by itself.
- **Fixed:** the walk was only worked through while the walking screen was open, so moving to another page stopped the
  streets being marked (the phone kept the fixes; they were only counted on coming back). A long-lived `WalkCompanion`
  now drains the fixes wherever the app is, so the Live Activity and the pieces keep up.
- **Fixed:** a walk left on and the app opened again hours later started recording again. Now a walk whose last fix (or
  start) is more than an hour old opens paused, in the native layer at launch and in `WalkSession` (*Claude's default*:
  one hour, `WalkSession.LeftFor`).
- **Open:** the Simulator runs the web view more freely than a phone may. The first real-phone walk in a pocket is the
  check that the page's code keeps running while locked; if it doesn't, the native layer still records every fix and
  queues every tap, and both are counted the moment the app runs.

**The Live Activity** (owner's pick on the decision page: *Turn sign*, `.impeccable/mocks/outreach-live-activity/`):

- On the Lock Screen: a top line (Walking · 38 min; letterboxes and distance so far), a white sign with the next turn's
  arrow over the houses left before it, the street at title size, "Houses on your left · 13 to go" and the next turn in
  beige, then No junk mail (At a door when doorknocking), Spoke, Pause or Carry on, and Finish. In the Dynamic Island:
  compact is the arrow, the count and the street; minimal is the arrow; held open is the sign in bright aqua, street and
  side, the count, the line below and the four buttons. Detail: [design/outreach.md](../design/outreach.md).
- **The owner's answers (2026-11-17):** Finish opens the app on the walk's end screen (nothing is saved without
  looking); the phone lights up and buzzes only when the step you reach is a turn into another street, not on a straight
  run or the other side of the same street; a mark shows a line with Undo for about 12 seconds ("Marked No junk mail
  (14 Smith St)." on the Lock Screen, the full sentence in the app).
- **Same code paths:** the buttons are App Intents that run in the app (`LiveActivityIntent`): each tap is queued on the
  phone (`WalkTaps`) and the walk works through the queue in order, through `WalkActions`, the same actions the walking
  screen's buttons use. A No junk mail tap is counted where you were when you tapped (the fixes up to that moment first).
  So a Spoke to someone from the Lock Screen is the same record, kept on the phone and sent through the outbox. Finish and
  At a door open the app (the end screen; the door sheet); a tap on the card opens the walking screen.
- It starts with the walk, updates on the phone as the walk moves (no push), refreshes at least once a minute, says
  "Open the app to keep marking streets" if three minutes pass without an update (the app was closed), and ends when the
  walk finishes. iOS asks once whether to allow Live Activities.
- **Signing:** a widget extension, `WalkActivity` (iOS 17 and later), with its own App ID per environment:
  `au.com.baptist.app.dev.walk`, `.uat.walk` and `au.com.baptist.app.walk`. No capabilities, App Group or push key. The
  owner (2026-11-17): let the builds register them (deploy.sh and the TestFlight workflow sign with
  `-allowProvisioningUpdates`), under the Good Shepherd Baptist Church team, never a personal team; the extension takes
  the app's `DEVELOPMENT_TEAM`, so it can't land elsewhere.
- **Android:** no equivalent yet. Its data layer is still a stub; an ongoing notification with actions would be the
  Android counterpart when it gets one.

Open for the owner:

- **Android:** the background location and kept files are iOS only; Android's data layer is still a stub.
- **Design, left open after two review rounds** (impeccable's finish reviewer, 2026-11-15): day routes are rows, not the
  line of stops the end of a walk uses; the walking screen keeps the tab bar (the shell has no per-page way to hide it)
  and leaves a band above it; the "Your walk is on" card has no chevron; the plan map's skip markers are unlabelled dots;
  My outreach shows what's waiting in one line with Try again (Discard per change stays in More → Storage).
- **Tested on the Simulator only:** App Attest can't run there, so every outreach write was refused by the dev backend
  (as designed); the pieces, marks and claims queue correctly. The first real-phone walk is the end-to-end check.

## Outreach days

- **Made in the admin panel** (decided 2026-10-27): a day (date, time window, meeting point, note) and
  its routes. Staff plan these carefully; the app only offers them. Routes can be drawn street by
  street, or drafted by splitting an area (below), and are always reviewed by hand before they're
  published.

### Splitting an area into routes (admin)

Asked for 2026-10-27: draw a polygon and get it split into sections for staff to review.

1. **Draw the area** on the map; set the meeting point (church by default) and a target per route in
   letterboxes, bundles or minutes.
2. **Streets in it:** every street side whose midpoint is inside the polygon, minus main roads. Sides
   walked recently are shown greyed and can be left out.
3. **Split:** the number of routes is the total over the target, rounded. Seeds are spread across the
   area (weighted by letterboxes), then all sections grow at once: the lightest section always takes
   its next adjacent street, so each stays one connected piece and sizes come out even. A last pass
   moves boundary streets between neighbours to even them further and keep shapes compact.
4. **Loops:** each section gets its both-sides loop (above), starting from its point nearest the
   meeting point; the walk there and back is added to its time.
5. **Review, on the map:** each section is coloured, with a map label giving its number, letterboxes
   and time; hovering shows its stats and any "Needs review" beside it, and a selected section is
   drawn thicker with a halo while the rest fade. Staff edit directly on the map with a tool rail:
   select (with Merge, Rename, Lock and Unassign floating beside the selection, and renaming inline on
   the label), scissors (draw across the streets where a section should split; only the streets the line
   crosses are severed, at the crossing, so each piece is what stays joined on either side; the pieces
   and their letterboxes are previewed while drawing, and a cut that leaves the section joined elsewhere
   says to keep cutting), brush (drag along a street to paint just that stretch into a section, drawn
   live as a brush stroke with its letterbox count; carrying on past a corner continues into the next
   street, ends snap to a corner within 15 m, and a click takes the whole street), lasso (loop streets
   into a section or a new one), eraser (the same gesture, leaving a stretch or a street out that day)
   and a draggable start pin. A section can own part of a street: painting over part of another
   section's street takes only that stretch, and the street is split into sub-streets at the stretch
   ends, which the splitter, the walk planner and every tool treat like streets. Neighbouring
   stretches with the same owner join back up. A part street is walked to the end of its stretch and
   back, and walkers see it as "Smith St (part)" with the stretch drawn; without house numbers it can't
   say "to no. 40". Undo and redo cover every edit; Rebalance evens out the
   unlocked sections; locked sections are left as they are by Regenerate, Rebalance and the tools.
   Streets with no letterboxes stay connectors; an edit that breaks a section apart keeps it as one
   and flags it "Needs review: in pieces". A side list summarises the sections and offers the same
   actions as a fallback. Then publish them as the day's routes. Nothing is published without review.

The split runs in the admin panel (Blazor, not AOT) using the same shared route engine; a polygon and
its draft sections are admin data, never sent to phones until published.
- **Claims:** a first name, asked once on the phone and kept there; the claim is an App write (§6).
  Others see first names on a route ("Sam, Ruth + 1"). Claims are deleted when the day ends.
- **During the window** the Hub tile and the Outreach page lead with the day. A casual walk started in
  the window is tagged to the day and counts toward its total.

## Areas

- Meant to be the church's **historical outreach areas** (2026-10-27): how the church already divides
  the suburb. How they're made is to be reviewed with the people who run outreach.
- The POC cuts sample areas automatically (connected streets, about 55 letterboxes each, main roads
  excluded) and gives them sample "last done" dates. That is placeholder data, not a proposal.
- Taking an area is a claim with an end date (default the coming Sunday).

## What the church records

Decided 2026-10-27: streets walked and "No junk mail" letterboxes; nothing about the people who live
there.

- **Coverage:** per street side, the date it was walked and whether it was a day route, an area or a
  casual walk. No names. Coverage older than a year is aggregated away.
- **No junk mail:** a walker taps the button at a letterbox with the sign. The phone sends the
  address point it's nearest to on that side; the app then skips it and lowers that side's count.
  It's address-linked data, so: staff can see and clear flags in admin, a flag expires after
  **two years** unless re-confirmed (to decide), and flags are never shown with who made them.
- **Admin exclusion zones** (2026-10-27): staff draw an area no route may deliver to, with a reason
  (non-residential, a complaint, wrong data, unsafe, private estate, other). Streets inside are walked through, never
  delivered; existing day routes that touch it are flagged for review.
- **Admin exclusion addresses** (2026-10-27): for a phone call asking not to be letterboxed. Staff
  pick the address; it's skipped and its side's count drops. Optionally shown to walkers as an
  explicit "Don't letterbox" marker on the walking screen and map; the marker never shows why. The
  reason and the caller's details stay in admin only, and are kept as long as the request stands.
- **Reports from walkers** (2026-10-27): most walkers aren't staff, so anyone can report an area, a
  street or a letterbox: not homes, unsafe, a complaint, wrong on the map, or other, with a
  **mandatory note** and an optional photo. A report changes nothing until staff review it; then it
  becomes an exclusion (zone or address), a data fix, or is dismissed. The reporter sees "Sent for
  review". Photos are for staff only, should show the place not people (the app says so), and are
  deleted once the report is resolved.
- **No junk mail letterboxes** (decided 2026-10-27, above) stay in as the walker's quick, unreviewed
  flag; reports are the considered, reviewed route.
- **Respect the signs.** The letterbox distribution industry's code of practice asks distributors to
  honour "No junk mail" and "No advertising material" signs. Tracts arguably aren't advertising, but
  the church should honour the signs anyway, and the app assumes it does.

## Data and feeds

The 2026-10-27 draft; *Foundations* above is what was built and wins where they differ.

A feature module `Features/Outreach` (§8). Feeds (§5, §10):

| Feed | Records | Window | Notes |
|---|---|---|---|
| `outreach.regions` | Each region: name, core and bounds, version, and the URLs and sizes of its `.streets` file and map file | All | Public. The street graph is a file per region in the media store, not a feed record (*Regions and maps*); replaces the draft's `outreach.streets` |
| `outreach.days` | Outreach days and their routes | Next 4 weeks and the current day | Routes are lists of street sides, or stretches of them (street, from, to) |
| `outreach.claims` | Claims on day routes and areas | Live | First names only; deleted after the day or the claim's end date |
| `outreach.coverage` | Last walked date per street side | Rolling 8 weeks | Drives "avoid streets done this week" and areas' freshness |
| `outreach.areas` | Areas | All | Name, street sides, last done |
| `outreach.flags` | No junk mail points | All active | Points only; no reporter |
| `outreach.exclusions` | Exclusion zones and addresses | All active | Polygons and points, and whether to show "Don't letterbox"; never the reason |

Services, all gRPC (the AGENTS.md hard rule; nothing here needs an exception):

- `IOutreachService` (App write): `Claim`, `Unclaim`, `RecordWalk` (street sides, date, optional day),
  `FlagLetterbox` and `SubmitReport` (place, reason, note, and an optional photo sent as a
  client-streamed gRPC upload, so no non-gRPC path is needed). Rate-limited per install.
- `IOutreachAdminService` (Admin): days, routes, areas, flags (review and clear), exclusion zones and
  addresses, the report queue (review, turn into an exclusion or a fix, dismiss), drafting routes
  from a polygon (`DraftRoutes(polygon, target, meeting point)` returns sections to review).
- **Building the street graph and the map** is a server job, not a request path, in its own `Maps` service
  (*Regions and maps*); the POC's `build_data.py` was that job in miniature.

## Where routes are made: on the phone

Recommended: the route engine is shared C# (AOT-safe) and runs **on the phone** from the synced street
graph. Routes appear instantly, work without signal, and need no server call. The server runs the same
engine in admin for day routes. The phone sends only what was walked.

## Maps

- **MapLibre in the web view** (the POC uses it), with vector tiles. It is the same in the app and the
  admin panel, and styles can match the brand. Native map SDKs (MapKit, Google Maps through a
  Capacitor plugin) would draw under the web view and split the UI; not worth it here.
- **Tiles: self-hosted** (owner, 2026-11-14; built 2026-11-15): one PMTiles file per region in the media store,
  read by range requests (*Regions and maps*). The POC used OpenFreeMap.
- **Offline:** before a walk, cache the tiles around the route (a few hundred KB) so the map works with
  no signal.

## Native, and what the PWA can't do

| Need | Real app | PWA preview |
|---|---|---|
| Your position while walking | Location in the background for the walk's length (When In Use), with a Live Activity on iOS | Foreground only, while the screen is on |
| Screen stays on | Native keep-awake | Wake Lock API, where the iOS version supports it in Home Screen apps |
| Shared claims and coverage | The feeds above | Not possible without a server: kept on the phone, with sample claims and coverage |
| Offline map | Cached tiles | Online only |
| A nudge at each street end | Haptics | None on iOS |

## Safety

- Suggest going in pairs; outreach days should pair people.
- Main roads are excluded from deliveries.
- The walking screen keeps the phone usable one-handed and glanceable; no typing while walking.

## Decided

- **Three ways in:** casual walk from your door (default), ready-made outreach-day routes, historical
  areas (2026-10-27).
- **Claims:** several people may claim the same route; others see it's taken (2026-10-27).
- **An outreach day is a time window:** walking from home during it counts (2026-10-27).
- **No sign-in for walkers;** staff make days, routes and areas in the admin web view (2026-10-27).
- **Recorded:** streets walked and No junk mail letterboxes, nothing about residents (2026-10-27).
- **Letterbox drop first;** doorknocking later (2026-10-27).

## Open questions

1. ~~**Areas:** how the church's historical areas are defined today, and whether to import them or redraw
   them in admin.~~ Answered 2026-11-18: paper maps marked by hand; staff mark the streets done on a date on the Map
   tab and save the areas (*Outreach v2*, *Old records*).
2. **Licences:** settled for Queensland (table above). G-NAF isn't needed while both councils are in
   Queensland; if it's ever used, its licence restricts compiling addresses "for the sending of mail",
   which needs a look first.
3. **No junk mail flags:** retention (two years?) and whether walkers can see a flag before they reach
   the letterbox.
4. **Rest period:** 7 days between walks of the same street, or longer?
5. **Doorknocking:** if it comes, it needs its own pace, safety guidance and possibly a record of
   "not home" that must not become a record about people.
6. **Area beyond Albany Creek:** the street graph's boundary (suburbs around the church), and its size
   in the app.
7. **v2, after it's built:** whether a goal should steer Walk now itself (today only *Start where there's more* and the
   coverage view point at it); whether a prayer point should ever reach the church's Prayer (a leader's *Ask the church
   to pray*); whether people met at the door who give contact details should be told how to ask to be forgotten (contacts
   are kept for good, owner 2026-11-18).
