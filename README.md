<p align="center"><img src="assets/header.png" alt="BALL x PIT: Local Co-op Rework" /></p>

# BALL x PIT: Local Co-op Rework

Two-player couch co-op for BALL x PIT, played on your normal save.

Each player picks a character and gets their own balls, passives, health and aim. Gold, blueprints, resources and clears all go back to your town. Solo is still there, one button over.

**[Download the latest version](../../releases/latest)** · [Nexus Mods](https://www.nexusmods.com/ballxpit/mods/35)

## What you get

**In the pit**
- Two characters with separate stats, balls, passives and HUD.
- Characters keep their own rules, whichever player picks them: The Shade aims down, The Radical plays itself, and with The Tactician the turn ends once you have both fired.
- You level up at the same time and choose side by side. Evolutions, fusions, fission, rerolls and banishes all work.
- If your partner goes down, stand in the ring to pick them up. If you both go down, you can spend a revive.
- After a win you can carry on into Endless or go straight into a rematch.

**In town**
- Co-op runs use your building bonuses and pay out like any other run.
- Both characters earn XP and get credit for the clear.
- A character has to be unlocked, and not away on a mission, before either player can pick them.

**Settings**
- Optional enemy and boss resistance for two players. It is off by default.
- Player colours, input mode, game speed and shared mouse aim. You can change them in town or from the pause menu.
- English and French.

## Installing

You need [BepInEx 6 for Unity IL2CPP, x64](https://builds.bepinex.dev/projects/bepinex_be), and you need to have started the game with it once.

1. Remove any older co-op plugin from `BepInEx/plugins`, such as `CoopBalance.dll` or `TwoGamepads.dll`.
2. Extract the zip into the folder that contains `Balls.exe`. The mod ends up at `BepInEx/plugins/BALLxPITLocalCoop.dll`.
3. Start the game, go to your town and click **CO-OP** next to **SOLO**. You can also press Tab, or click the left stick.

To uninstall, delete that one file.

## Controls

There are three input modes: keyboard and mouse with a gamepad, two gamepads, or both players on one keyboard. Player 1 uses the game's normal controls.

| Player 2 | Gamepad | Keyboard |
| --- | --- | --- |
| Move | Left stick | Arrow keys |
| Aim | Right stick | Mouse, or J / I / L / K |
| Shoot | RT or A | Right Shift |
| Toggle auto-shoot | X | Right Ctrl |
| Switch mouse aim on or off | | Numpad 9 |

Player 2's keys can be changed in `BepInEx/config/BALLxPITLocalCoop.cfg`.

## Known issues

- Player 2's gamepad aim can feel too fast. Lowering `AimTurnSpeed` in the config file slows it down.
- The Ball Bearer has been reported stuck at 4 balls in co-op.
- The Fuser Reactor Consumable mod does not work alongside this one.
- The first start after installing BepInEx can sit on a black window for up to half a minute.

Found something else? Open an issue here or post on the Nexus page. Say which characters you were playing and attach `BepInEx/LogOutput.log`.

## Building

You need the .NET 6 SDK and a copy of the game that has been started once with BepInEx.

```powershell
dotnet build BALLxPITLocalCoop.csproj -c Release -p:GameDir="C:\Path\To\BALLxPIT"
```

This also copies the DLL into the game's plugin folder. Forks are welcome.

## Credits

- **Hyrule (HyruleChosenOne)**: this rework.
- **sparrowsj**: the original [BALLxPIT Local Coop](https://www.nexusmods.com/ballxpit/mods/24), which got a second player into the game in the first place.
- **Extermineg (Adeck Games)**: BALL x PIT Local Co-op Companion, whose HUD and revive ideas helped shape this one.
- **Kenny Sun & Friends** and **Devolver Digital**: BALL x PIT itself.
- The BepInEx, HarmonyX, Il2CppInterop and MonoMod teams.
