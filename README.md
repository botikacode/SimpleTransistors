# Simple Transistors

A [7 Days to Die](https://7daystodie.com/) mod that adds three **Transistor** blocks to the vanilla power grid: switches whose on/off state is driven by a secondary *conditional* power source, in addition to (not instead of) their normal primary power source.

## What it does

Wire a Transistor like a normal switch first — that's its primary power source. Then connect a second wire from any other powered block, including another Transistor, as the conditional input. Up to 2 conditional sources per Transistor.

Three variants, differing only in how the two conditional sources combine:

| Variant | Behavior |
| Transistor (OR) | Active if either conditional source is energized |
| Transistor (NOR) | Active by default; deactivates if either conditional source is energized |
| Transistor (XOR) | Active if the two conditional sources disagree — classic "switch on each side of a door" wiring |

Conditional wires are drawn in-world in red, distinct from the vanilla power-wire color. Each Transistor shows a radial menu option to disconnect its conditional input(s) when the area is land-claimed.

Visually, Transistors reuse the vanilla switch model with a colored icon per variant — no new 3D assets.

## Compatibility

Built for 7 Days to Die V3.0.x ("Dead Hot Summer" and later). Works in single-player, as host, and on a dedicated server with remote clients. Conditional connections persist through save/reload and server restarts.

## Installation

1. Download the release ZIP.
2. Extract the `SimpleTransistors` folder into your `Mods` folder.
3. Both the client and any dedicated server need this mod installed — block classes are resolved locally on each machine, not just the server.
4. Requires EAC to be disabled, like any DLL-based mod.

## Building from source

1. Open the solution in Visual Studio (.NET Framework 4.8).
2. Copy `Source/LocalPaths.props.example` to `Source/LocalPaths.props` and edit the paths to point at your own 7 Days to Die install.
3. References needed (all `Private=false`):
   - `Assembly-CSharp.dll` and `LogLibrary.dll` from `7DaysToDie_Data/Managed/`
   - `0Harmony.dll` from `Mods/0_TFP_Harmony/` — the game's own built-in Harmony copy. Don't install the NuGet package `Lib.Harmony` instead; that pulls in a second, unnecessary copy. If `0_TFP_Harmony` is missing, verify game file integrity in Steam to restore it.
4. Set the build output path to `$(GameModsDir)\SimpleTransistors\` so building deploys directly.

## Known issues

- If a Transistor has had a conditional source connected and later disconnected, then gets destroyed itself, its primary power wire can remain visually stuck on the client's screen until that client reconnects, or until another wire connect/disconnect happens nearby that forces a redraw. The underlying electrical connection is correctly removed server-side — this is a cosmetic-only issue.
- Not yet tested with more than one remote client connected simultaneously.
- The mod's own `Localization.csv` entries aren't resolving correctly; UI text currently reuses a vanilla localization key as a workaround.

## License

MIT — see [LICENSE](LICENSE).
