---
version: 1
slug: "treach-admin-components-coveragejob-razor-1c639ca3"
primary_target: "src/Features/Outreach/GSBC.ChurchApp.Features.Outreach.Admin/Components/CoverageJob.razor"
related_targets: ["src/Features/Outreach/GSBC.ChurchApp.Features.Outreach.Admin/Components/GoalsJob.razor","src/Features/Outreach/GSBC.ChurchApp.Features.Outreach.Admin/Components/OldMapsTab.razor","src/Features/Outreach/GSBC.ChurchApp.Features.Outreach.Admin/Components/GoalProgress.razor"]
---

# Outreach → Map: goals, and entering the old paper maps (admin)

**Mode:** Operate. **Audience:** staff who plan outreach, at a laptop or monitor, entering a pile of old paper maps in one
sitting and checking a few goals now and then. Part of the Map workspace (`MapWorkspace`).

**Settled with the owner (2026-11-18/19):** old maps are a big catch-up, each dated to a month (stored on the 15th, so the
dates stay real); a few goals, opened mostly to see how each is going; campaign areas mostly drawn fresh. Steer after the
first round: "goals as a list -> entering old maps should probably live under the coverage tab". No progress timelapse;
old maps never overwrite or merge with walks.

**States:** no old maps yet; streets chosen but not saved (the guard asks); saving; a save refused (the server's words);
no permission to change coverage (no Old maps tab); goals: none, behind, on pace, no date, not started, reached.

**Chosen:** card *Old maps as a Coverage tab; goals in sections by pace*
(`.impeccable/mocks/outreach-v2-admin-map/sitting-tab.html`, the re-roll's assigned lead, picked 2026-11-19, no steer).

## Direction contract

THESIS: Old paper maps are entered where coverage lives: Coverage's drawer has two tabs, What's done and Old maps, and a
pile goes through as a sitting where campaign and month stay put. Refuses a separate job, or a wizard per map.

OWN-WORLD: The admin panel's own: white drawer, `TabStrip` underline in orange, white panel ruled in a hairline for the map in hand (sand fields and quiet buttons vanish on sand), navy
primary in the white foot; chosen streets drawn as Chosen lines; goal bars in accent with an ink pace tick, a goal behind in marker ink.

STORY: Staff open Coverage → Old maps, choose campaign and month, click, brush or draw round the streets on a paper map,
watch the count climb, press Save, start the next map, and repeat; any map entered by mistake is deleted from the list.

FIRST VIEWPORT: drawer: Coverage head, tabs, campaign and month fields, the white panel (map name, street sides ·
letterboxes, the three tools), the list of old maps entered; foot: Clear and Save, start the next map. Goals: sections
Behind, On pace, No date, Reached folded.

FORM: structure 7 of my ordered list, the re-roll's assigned lead. seed:73a83f5798ee44b5
Signature move: the sitting, where campaign and month carry from one paper map to the next.

FINISH: unreviewed and undocumented is unfinished; this build ends with the finish review, the verdict, DESIGN.md, and every shipping raster carrying its provenance
