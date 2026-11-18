---
version: 1
slug: "hurchapp-platform-ui-maps-mapcutbar-razor-8f6685a6"
primary_target: "src/Platform/GSBC.ChurchApp.Platform.Ui/Maps/MapCutBar.razor"
related_targets: ["src/Platform/GSBC.ChurchApp.Platform.Ui/Maps/MapSketch.razor","src/Platform/GSBC.ChurchApp.Platform.Ui/wwwroot/map/map-tools.js"]
---

# Cut along a line (shared admin map drawing tool)

Scope: a tool inside an established surface (the admin map workspace, `MapWorkspace` + `MapSketch` + `MapDrawBar`). Mode: Operate. Admin panel, desktop first; the map shrinks to the top of the page at 760px and under.

Audience and job: staff who plan outreach (`outreach.plan`) shaping an area (a goal's, a campaign's, a saved area, a skip area, a day's) where a river, highway or railway is the real boundary. They draw a line along it by clicking points (each click snaps onto a nearby street or water within about 12px; straight between clicks), or click a saved line drawn on the map, then keep one side. Used a few times a month; must be obvious without instructions.

Owner's answers (2026-11-18): straight between clicks; one piece kept; a line that stops short is carried on straight to the edge, dashed; picked sketch `.impeccable/mocks/map-cut-line/chips.html`.

States: drawing (no points, some points, a point that will snap, a point that won't); saved lines shown (none, a few, many crossing); line finished that doesn't cross the area (bar says so, Back to the line); two or more pieces with a Keep this side button each, one lit under the pointer; cut done (the caller receives the kept polygon, the line, and which saved line if any).

## Direction contract

THESIS: the cut is decided on the map, not in a panel. Each side of the line carries its own Keep this side button where it lies, and saved lines are drawn where they run, so you pick by place, not by name. It refuses the step-card and the menu-of-names.

OWN-WORLD: the admin map's palette as is: navy `--primary` drawing bar top centre, ink line with a white casing and white points ringed in ink, the area in navy; the side under the pointer filled navy at about 18%; saved lines dotted in a purple map token with their names as quiet white pills; the snap target lit in `--accent` aqua with an aqua ring.

STORY: I see the area and the saved lines that cross it; I click the river line or click along the river (the river lights as I near it, so I know the point lands on it); I finish; two buttons say Keep this side; pointing lights a side; one click and the area is cut.

FIRST VIEWPORT: the map full, bar top centre ("Cut along a line: click along it, or click a saved line" with Undo last point, Cancel, Finish line), saved lines dotted purple with name pills; after finishing, the bar reads "Choose the side to keep" with Back to the line and Cancel, and a Keep this side button sits inside each piece.

FORM: surface structure 3 of six on the ordered list (choices on the pieces, saved lines on the map); seed:fef1fde94b91f7bc.

FINISH: unreviewed and undocumented is unfinished; this build ends with the finish review, the verdict, DESIGN.md, and every shipping raster carrying its provenance
