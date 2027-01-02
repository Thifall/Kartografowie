# Local visual themes

The catalog lists stable IDs and resolves two independent Resources paths per theme. The thumbnail has no dependency on the definition. Only the definition references the full sprites and DeskStyle. The PNG files outside Resources are dependencies of their respective definition. Do not assign both definitions to a scene or preload list.

## Reviewing sprites

Each theme under `Assets/ThemeArt` has the same layout. The definition and thumbnail stay under `Assets/Resources/Themes`.

| Directory | Contents |
|---|---|
| Table | Wood, compass and quill |
| Board and Board/Special | Paper, frame, grid, flag, ruins and rift |
| Terrain | Six terrain icons |
| Cards/Frames, Cards/Edicts, Cards/Illustrations | Card faces and back, seals, full and wide illustrations |
| UI/Buttons | Primary, Secondary, Danger and Utility, each with five states |
| UI/Season | Four season symbols and three time tracks |
| UI/Scoring | Coin and score sheet |
| Menu | Selected background |

Use the [Royal](RoyalCartographer.md) and [Pixel](PixelChronicle.md) inventories to trace each file to its export. Match by role and export key regardless of catalog ordering. Keep the role's Unity GUID when moving or correcting a file. The editor tests compare each definition with [reviewed PNG digests](ApprovedSprites.tsv). Update only the affected rows after verifying an intentional replacement against the approved art. Do not refresh the baseline automatically during import.

## Decision for the two local samples

| Approach | Startup and ownership | Trade-off |
|---|---|---|
| Direct references from a shared catalog | Both sprite graphs become reachable on catalog load | Simple, but neither set can be independently released while the catalog lives |
| Local Addressables | Separate local groups, handles and dependency reference counts | Suitable for growing catalogs. Requires explicit packaging, shared-dependency checks and a content build. Localization already uses Addressables. |
| Resources paths (selected) | Load thumbnails separately, then acquire a single definition and all its sprite dependencies | No additional content build for this fixed inventory. Requires an unused-assets sweep and profiling at theme switches. |

This is a dependency and packaging comparison, not a player benchmark. Summing width × height × 4 bytes for the 58 textures in each manifest gives approximately 27.49 MiB for Royal and 26.22 MiB for Pixel at RGBA32 without mipmaps. Both together require about 53.71 MiB at that format. Each thumbnail adds 225 KiB. These estimates exclude shared fonts, CPU copies, temporary allocations and platform overrides. Measure actual memory and sweep latency before finalizing production settings.

## Ownership

Call the loader on the Unity main thread. Hold the returned lease while any view uses the theme. Sprite and card lookups use its in-memory index. An absent optional farmstead pair uses the matching fallback. A half-pair is invalid.

During a switch keep the previous lease until every consumer has accepted the candidate. On error restore existing bindings before disposing the candidate. On success remove old references, persist the ID, then dispose the old lease. Never dispose during a turn for a card lookup. Cancellation drains the Unity request before releasing the discarded acquisition. The source retains live definitions across unused-assets sweeps. Releasing the last lease schedules an asynchronous sweep, so immediate memory reclamation is not guaranteed.

For integration compare profiler snapshots after warm-up, during a switch and after ten alternating switches with completed sweeps. Check for inactive texture references in views, materials and caches. Revisit local Addressables if shared dependencies or sweep latency become problematic.
