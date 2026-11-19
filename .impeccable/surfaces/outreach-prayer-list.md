---
version: 1
slug: "outreach-prayer-list"
primary_target: "src/Features/Outreach/GSBC.ChurchApp.Features.Outreach.App/Pages/PrayerListPage.razor"
related_targets: ["src/Features/Outreach/GSBC.ChurchApp.Features.Outreach.App/Pages/PrayerPointPage.razor", "src/Features/Outreach/GSBC.ChurchApp.Features.Outreach.App/Components/PrayingForLink.razor", "src/Features/Outreach/GSBC.ChurchApp.Features.Outreach.Admin/Components/FollowUpsDesk.razor", "src/Features/Outreach/GSBC.ChurchApp.Features.Outreach.Admin/Components/PrayerListDesk.razor"]
---

# Who we're praying for

Scope: the outreach prayer list (Operate). On the phone, *Who we're praying for* (`/outreach/praying-for`) and a page for
each point, reached from the Outreach page's links; in the admin panel, the Follow-ups tab's *Prayer list*. Audience:
people holding `outreach.prayer.view` (the outreach team, prayer people), reading the list through at home or before a
walk; walkers looking after their own points; leaders tidying the list at a desk. Privacy: a first name and the point
only; contact details never on this surface. Decisions: docs/features/outreach.md, *People we meet*.

## Direction contract

THESIS: A list you can pray down. Each person is a plain row (first name, the point in two lines, the day), newest first;
the whole point and what to do about it sit one tap away on its own page. Refuses the feed of cards and the grouped
report.

OWN-WORLD: The bulletin, as My outreach: navy masthead, white page, hairline `ListRow`s with the hand-heart icon in
aqua, sand chips to narrow by campaign; *Yours* and *Answered* as quiet pills beside the name. Admin: the same rows in
the workbench, the point ruled off on the right.

STORY: Open the list, read it down, open one to read it whole; your own point can be marked answered (with what
happened, if you like) or taken off the list. A leader switches Follow-ups to Prayer list, retires or brings back a
point, and changes how far back the list reaches.

FIRST VIEWPORT: Phone: masthead (title, one-line note), campaign chips when there's more than one campaign, then the rows.
Point page: masthead with the first name, the point at reading size, the facts, then *Mark it answered* as the one
wide button with *Take it off the list* in its ⋯. Admin: Follow-ups | Prayer list switch and On the list | Retired
chips above the rows, the point on the right with Mark answered and Retire it at its foot; "The list reaches back
N months. Change it in Settings" under the list.

FORM: One plain list, a page for each; third of three dealt (structure 1 on the ordered list). seed:dcbfc2a408bde326

FINISH: unreviewed and undocumented is unfinished; this build ends with the finish review, the verdict, DESIGN.md, and every shipping raster carrying its provenance
