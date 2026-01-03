# UnofficialPatch

An unofficial mod for MycoPunk that provides a collection of bug fixes.

## Description

This mod applies various fixes to address bugs in MycoPunk. All fixes are individually toggleable via the BepInEx configuration file.

### Included Fixes

- **Globbler Friend Fire Fix**: Prevents Globbler bullets from damaging friendly units by adjusting collision detection.
- **Livewire Fix**: Resolves issues with the Livewire Voltaic Grenade upgrade, including charging mechanics, activation, and UI display.
- **Pressure Cooker Fix**: Corrects Globbler reloading and firing behavior when using the Pressure Cooker upgrade.
- **Prism Details Fix**: Adds missing efficiency range information to Prism upgrade stat display.
- **Cranius Dialogue Fix**: Prevents crashes when attempting to play Cranius intro dialogue under invalid conditions.
- **DMLR Battery Fix**: Addresses battery-related issues for the DMLR weapon.
- **Elemental Cocktail Fix**: Fixes issues with the Elemental Cocktail item.
- **Roachard Sleep Fix**: Corrects sleep state behavior for Roachard.
- **Set Destination Fix**: Fixes NavMeshAgent.SetDestination issues in certain scenarios.
- **Startup Suppression**: Suppresses excessive debug logging at game startup.
- **Thrill of the Fight Fix**: Corrects ability selection and charging for characters, particularly Roachard.
- **Self Destruct Fix**: Prevents enemy cores from rushing the player when critically damaged.
- **Hover Directive Fix**: Fixes crashes related to hover directives and seeded skins by providing safe fallback values for title, icon, and description.
- **Hover Lobby Modifier Fix**: Addresses issues with hover modifiers in the lobby interface.
- **Improve Replication Fix**: Enhances replication reliability in multiplayer scenarios.
- **Lobby Status Fix**: Corrects lobby visibility status display and updates in the start menu.
- **Look Rotation Fix**: Fixes issues with object look rotation calculations.
- **Tailwind Fix**: Corrects lightspeed stack consumption and movement speed boosting for the WideGun (Tailwind upgrade).
- **Unicode Fix**: Adds Unicode fallback fonts to prevent display issues with special characters in text.
- **Satellite Salvage Fix**: Allows the alignment terminal to spawn the point anywhere in the grid.

## Installation

### Dependencies

* MycoPunk (base game)
* [BepInEx](https://github.com/BepInEx/BepInEx) - Version 5.4.2403 or compatible
* .NET Framework 4.8

### Via Thunderstore (Recommended)

1. Install the mod through the Thunderstore Mod Manager.
2. Launch the game; the mod will load automatically.

### Manual Installation

1. Download the mod package.
2. Extract the .dll file to `<MycoPunk Directory>/BepInEx/plugins/`.
3. Launch the game; the mod will load automatically.

## Configuration

The mod creates a configuration file at `<MycoPunk Directory>/BepInEx/config/sparroh.unofficialpatch.cfg`.

Each fix can be enabled or disabled individually:

```ini
[Modules]

## Enable/disable the Globbler friend fire fix module.
# Setting type: Boolean
# Default value: true
Enable Globbler Friend Fire Fix = true

## Enable/disable the Livewire fix module.
# Setting type: Boolean
# Default value: true
Enable Livewire Fix = true

# ... (and so on for each fix)
```

## Help

* Check BepInEx logs for loading confirmation or errors.
* Ensure BepInEx is properly installed and configured for MycoPunk.
* If issues persist, verify that the mod version matches your game version.

## Authors

- Sparroh
- funlennysub (BepInEx template)
- [@DomPizzie](https://twitter.com/dompizzie) (README template)

## License

This project is licensed under the MIT License - see the LICENSE.md file for details.
