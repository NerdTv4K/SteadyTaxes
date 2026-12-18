# Steady Taxes (Cities: Skylines)

Source code of **[Steady Taxes](https://steamcommunity.com/sharedfiles/filedetails/?id=3856581467)**, a Cities: Skylines mod by NerdTV4K.

> The code is published so you can see exactly what the mod does. See [LICENSE](LICENSE) – reading, building for yourself and reporting bugs is welcome; re-uploading the mod or reusing the code requires permission.

## What it does

Every tax in the game is multiplied by a hidden value, `EconomyManager.m_taxMultiplier` (10000 = 100%). Once a week the game moves it by 1% towards a target that gets smaller with the city's money (`1 / (1 + cash / 10 million)`), population (`1 / (1 + population / 1 million)`) and profit. In a rich city it ends up at 1%.

The mod keeps this value constant: 100% by default, which is what a new city starts with, or any level from 10% to 200% set with the slider in the options.

- **Tax level** (`Pilnowanie` in `Mod.cs`) – every 64 simulation frames, on the simulation thread, the value is set back if the game changed it. Does nothing in the editors.
- **Tax window** (`Okienko.cs`) – rebuilds the six cards in the game's Economy → Taxes window and adds one slider per building level. The game already stores a rate per level (`EconomyManager.m_taxRates`), its own slider just writes all of them at once. Tourism, leisure and organic commercial, which the game window never touches, follow the level 1 slider of low density commercial.
- **District taxes** (`Dzielnice.cs`) – a rate table per district, stored in the save under `NerdTV.StalePodatki.Dzielnice`. A Harmony postfix on `EconomyManager.GetTaxRate` returns the district rate. The game does not say which district it asks about, so the district number is kept in the unused bits 24–30 of `District.m_taxationPolicies` (removed before every save); industry passes no policies, so there the district comes from the building position. The ±2% tax policies are greyed out (`Blokada`).
- **Complaints by building level** (`PoziomTranspiler` in `Dzielnice.cs`) – buildings that level up but keep a lower-level model (ABLC, Ploppable RICO) got their tax for complaints from the model's level and their patience from the building's level. A transpiler on `SimulationStepActive` of homes, offices and industry makes them use the tax of the building's level, the one they really pay.
- **Leftover "major problem" with abandonment off** (`Zawieszone.cs`) – the game removes `MajorProblem` only when a building has no other problem at all; with No Abandonment it can stay forever, so families keep moving out and nobody moves in. About once a minute the mod removes it from private buildings without a current cause. If the game puts it back right away (a real cause), the building is left alone for 10 passes (`ZawieszoneLogika.cs`). Runs only when abandonment is disabled.
- **Income per zone** (`Wplywy.cs`) – `EconomyExtensionBase.OnAddResource` multiplies the income of homes, shops, industry and offices by 10–200% from the options.
- **Options** (`Ustawienia` in `Mod.cs`) – stored in the game's own settings file `NerdTVStalePodatki.cgs`.
- **Languages** (`Tlumaczenia.cs`) – all 9 game languages, picked from the game's language setting.

Tax rates change only when the player moves a slider; the game saves them with the city. Fees and expenses are not touched. On an error the mod stops and logs it as `[Podatki]` in `output_log.txt`.

## Repository layout

| Folder | Contents |
|---|---|
| `mod/` | The mod itself |
| `shared/` | Code shared by all NerdTV mods (welcome window, options style) |

Comments and identifiers are mostly in Polish.

## Building

Requirements: .NET SDK (6 or newer) and Cities: Skylines.

```
dotnet build mod -c Release -p:SteamLibrary="D:\SteamLibrary\steamapps"
```

`SteamLibrary` defaults to `C:\Program Files (x86)\Steam\steamapps` (see `Directory.Build.props`). The built `StalePodatki.dll` goes to `wydanie/`: copy it into a folder in `%LOCALAPPDATA%\Colossal Order\Cities_Skylines\Addons\Mods\` to test locally (disable the Workshop version first).

## Reporting bugs

Open an issue here, comment on the Workshop page or write on [Discord](https://discord.gg/WgwxpsVKrb). Please include what happened, your list of enabled mods and `output_log.txt` from `Cities_Data`.

## Support

The mod is and will stay completely free. If you like it and want to support further development:

[![Buy Me a Coffee](assets/bmc_srodek.png)](https://buymeacoffee.com/NerdTV) (card, Apple/Google Pay)

[![Donate via Tipply](assets/tipply_en_c.png)](https://tipply.pl/@NerdowniaTV) (BLIK, Polish bank transfer)
