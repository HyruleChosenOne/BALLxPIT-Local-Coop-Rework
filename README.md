<p align="center">
  <img src="assets/logo-header.png" alt="BALL x PIT: Local Co-op Rework" />
</p>

<h1 align="center">BALL x PIT: Local Co-op Rework</h1>

<p align="center">
  2-player couch co-op for <strong>BALL x PIT</strong>, played on your normal save.<br/>
  Version <strong>1.0.1</strong> · BepInEx 6 (Unity IL2CPP, x64) · English and French
</p>

<p align="center">
  <strong><a href="../../releases/latest">Download</a></strong> ·
  <strong><a href="https://www.nexusmods.com/ballxpit/mods/35">Nexus Mods</a></strong> ·
  <strong><a href="../../issues">Report a bug</a></strong>
</p>

<p align="center">
  <img src="assets/gameplay-framed.png" alt="The Repentant and The Cohabitants fighting together in the pit" width="720" />
</p>

<h2><img src="assets/section-features.png" alt="Features" width="100%" /></h2>

- **Two characters, two builds.** Each player picks a character and gets their own balls, passives, health, aim and HUD.
- **Your save, your town.** Co-op runs use your building bonuses and bring back gold, blueprints, resources and clears. Both characters earn XP and get credit.
- **Level up together.** You both choose at the same time, side by side. Evolutions, fusions, fission, rerolls and banishes all work.
- **Characters keep their rules.** The Shade aims down, The Radical plays itself, The Ball Bearer gets its extra balls, and with The Tactician the turn ends once you have both fired.
- **Rescue your partner.** Stand in the ring to pick them up. If you both go down, you can spend a revive.
- **Keep going after a win.** Carry on into Endless or jump straight into a rematch.
- **Looks like the game.** Menus and HUD use BALL x PIT's own panels, buttons, fonts and sounds.
- **Solo is untouched.** It sits right next to the co-op button in town.

<h2><img src="assets/section-install.png" alt="Installation" width="100%" /></h2>

1. Install [BepInEx 6 for Unity IL2CPP, x64](https://builds.bepinex.dev/projects/bepinex_be), and start the game with it once.
2. Remove any older co-op plugin from `BepInEx/plugins`, such as `CoopBalance.dll` or `TwoGamepads.dll`.
3. Download the zip from **[Releases](../../releases/latest)** and extract it into the folder that contains `Balls.exe`.
4. Check that `BepInEx/plugins/BALLxPITLocalCoop.dll` exists.
5. Start the game, go to your town and click **CO-OP** next to **SOLO**. You can also press `Tab`, or click the left stick.

> To uninstall, delete `BALLxPITLocalCoop.dll`.

<h2><img src="assets/section-controls.png" alt="Controls" width="100%" /></h2>

Player 1 uses the game's normal controls.

| Player 2 | Gamepad | Keyboard |
| :--- | :--- | :--- |
| Move | Left stick | Arrow keys |
| Aim | Right stick | Mouse, or `J` `I` `L` `K` |
| Shoot | `RT` or `A` | `Right Shift` |
| Auto-shoot on / off | `X` | `Right Ctrl` |
| Mouse aim on / off | | `Numpad 9` |

**Input modes:** keyboard and mouse with a gamepad, two gamepads, or both players on one keyboard.

<h2><img src="assets/section-settings.png" alt="Settings" width="100%" /></h2>

Difficulty, game speed, input mode, player colours and shared mouse aim can be changed in town or from the pause menu.

- **Co-op difficulty:** makes enemies and bosses tougher for two players. It is off by default.
- **Player 2's keys** and the stick deadzone are in `BepInEx/config/BALLxPITLocalCoop.cfg`.
- **Aim speed and vibration** follow the game's own controller settings.

<h2><img src="assets/section-issues.png" alt="Known issues" width="100%" /></h2>

- **Fuser Reactor Consumable:** that mod does not work alongside this one.
- **The Rogue** can move abruptly and stop.
- **Black window on first start:** BepInEx can take up to half a minute the first time.

Found something else? [Open an issue](../../issues), say which characters you were playing, and attach `BepInEx/LogOutput.log`.

<h2><img src="assets/section-building.png" alt="Building" width="100%" /></h2>

You need the .NET 6 SDK and a copy of the game that has been started once with BepInEx.

```powershell
dotnet build BALLxPITLocalCoop.csproj -c Release -p:GameDir="C:\Path\To\BALLxPIT"
```

This also copies the DLL into the game's plugin folder. Forks are welcome.

<h2><img src="assets/section-credits.png" alt="Credits" width="100%" /></h2>

- **[HyruleChosenOne](https://github.com/HyruleChosenOne)**: creator and maintainer of this rework
- **sparrowsj**: the original [BALLxPIT Local Coop](https://www.nexusmods.com/ballxpit/mods/24), which first got a second player into the game
- **Extermineg (Adeck Games)**: BALL x PIT Local Co-op Companion, whose HUD and revive ideas helped shape this one
- **Kenny Sun & Friends** and **Devolver Digital**: BALL x PIT
- **BepInEx, HarmonyX, Il2CppInterop and MonoMod teams**: the modding tools
