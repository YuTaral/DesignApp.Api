# Oslo-inspired suggested layouts

Design reference: [Dale Alcock Homes' Oslo gallery](https://www.dalealcock.com.au/display-home/oslo/) and [dimensioned floor plan](https://www.dalealcock.com.au/wp-content/uploads/2023/07/Oslo-Display-Brochure.pdf).

The builder creates independent rectangular rooms. These presets adapt the display house to that model and the available catalog. Only the master suite and Bed 2 use the published bedroom dimensions directly. The shared 8 × 5.4 m living and dining area is split into two rooms. The study uses the activity room footprint. Other dimensions and all ceiling heights are design choices, including the separate closet, which the plan shows as built-in storage. The kitchen keeps the sink on the wall run because the seating island does not include plumbing.

| Room | Width × length (m) | Composition |
| --- | --- | --- |
| Living room | 4.4 × 5.4 | Two perpendicular linen sofas, low dark media storage, pale rug, travertine coffee table and sheer curtains. |
| Bedroom | 5.3 × 4.2 | Charcoal upholstered headboard, oak bedside drawers, white wardrobe and a bench across the foot of the bed. |
| Kitchen | 4.8 × 4.3 | Charcoal lacquer, quartz tops, a 2.6 m island with three oak stools and paired pendants. |
| Bathroom | 3.4 × 2.8 | Light oak floating vanity with arched mirror, white bath and dark tiled floor. |
| Dining room | 3.6 × 5.4 | Oak dining table with dark upholstered chairs and a low charcoal sideboard. |
| Home office | 3 × 2.9 | Wall shelves above the desk, task chair and separate book storage. |
| Kids' room | 4 × 3 | Blue-grey accent wall, low drawer bed, study corner, book rack and toy storage. |
| Hallway | 1.6 × 5.2 | Single-sided bench, shoe storage, hooks, mirror and runner. |
| Laundry | 3.2 × 2.2 | Single wall of laundry appliances, utility sink and folding counter. |
| Walk-in closet | 2.4 × 3 | Hanging rail and shoe shelves opposite mirrored storage, with no central island. |

## Implementation

- DesignApp.Web `src/features/builder/room/starter-room.ts` defines the sizes and flooring. Explicit measurement edits follow room type changes. Existing saved plans are unaffected.
- `src/DesignApp.Application/Helpers/StarterLayout.cs` places the core furniture before optional pieces. Measurements inside the placement helpers are in centimetres.
- `src/DesignApp.Application/Data/starter-finishes.json` maps each room and catalog key to an editable product style, color and optional material. Missing material inherits the catalog default.
- `LayoutRoom` checks room boundaries, existing footprints, door swing and window openings. Rugs can overlap furniture. Very small rooms may omit pieces.
- Use `dotnet test tests/DesignApp.UnitTests --filter FullyQualifiedName~Builder` to check layout, lighting and fit. Run `node e2e/starter-layout-pass.mjs` from DesignApp.Web against the running app to render all ten default plans. The pass uses the local 3D renderer and creates temporary guest plans.
