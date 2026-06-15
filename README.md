# Escape From Casualties Plugin

[English](README.md) | [简体中文](README_ZH.md)

A BepInEx plugin for **Casualties: Unknown Demo** that brings the iconic stims and injectors from **Escape From Tarkov** into the game. Patch yourself up, buff your stats, and pay the price for over-medicating, just like a true PMC.

## Description

Escape From Casualties adds **22 single-use injectors** ported from Escape From Tarkov. Each injector reproduces the spirit of its EFT counterpart: painkillers, combat stimulants, antidotes, hemostatics, and the infamous homemade cocktails. Every drug comes with its own positive effects and side effects, so choose your moment to use them carefully.

All items are fully localized and use the game's native medical item system, so they can be used directly from the inventory or through the medical interface.

> Note: Subjects are not human. The effects of these injectors may be significantly stronger or weaker than in the source game.

## Features

- 22 new injectors faithfully recreated from Escape From Tarkov.
- Each injector has tailored effects: pain relief, stat buffs, healing, bleeding control, antidotes, temperature changes, and more.
- Realistic side effects (dehydration, exhaustion, sickness, delayed crashes) that mirror the source material.
- Usable directly from the inventory or through the medical interface.
- Full localization support (English, Simplified Chinese, and more).
- Custom syringe use sound.
- Concussion removal and tunnel vision effects are remapped to consciousness increase/decrease.
- Stats (excluding health restoration and skill changes) are based on the original values from Escape From Tarkov.

## Injector List

| Injector | Role |
| --- | --- |
| Morphine | Painkiller (5min), removes concussion; reduces hunger & thirst |
| L1 (Norepinephrine) | Painkiller (2min), STR+2/RES+1 (2min); increases hunger & thirst |
| Tramadol | Painkiller + STR+1/RES+2 + stamina regen (3min), removes concussion; hunger & thirst crash |
| Adrenaline | Painkiller + STR+1/RES+1 (1min), light heal; delayed hunger & thirst crash |
| Propital | Painkiller (4min), RES+2 (5min), slow heal, reduces sickness; delayed tunnel vision |
| eTG-change | Removes concussion, rapid heal, immunity, metabolism boost; severe hunger crash & sickness after |
| xTG-12 | Antidote + poison immunity (delayed onset); causes sickness |
| Perfotoran (Blue Blood) | Antidote, blood regen, stops bleeding, anti-radiation; severe hunger crash & sickness after |
| AHF1-M | Stops bleeding (1min); causes thirst |
| Zagustin | Stops bleeding (3min); severe dehydration & sickness after |
| PNB (Product 16) | STR+2, heal, removes concussion (40s); severe sickness after |
| P22 (Product 22) | RES+3 (1min); stamina drain after |
| Meldonin | STR+1/RES+2 + stamina regen (15min); slow hunger & thirst drain |
| SJ1 | STR+2/RES+2 (3min); hunger & thirst drain after |
| SJ6 | RES+3 + stamina regen (4min); tunnel vision after |
| 3-(b-TG) | STR+1/INT+3 + stamina regen (4min); hunger drain after |
| 2A2-(b-TG) | STR+2/RES+2/INT+1 (15min); continuous thirst drain |
| Obdolbos | Random buffs and debuffs; may cause instant ragdoll |
| Obdolbos 2 | STR+4/RES+4/INT+2 (30min); continuous health and stamina drain |
| M.U.L.E. | STR+4/RES+4 (15min); slow health drain |
| SJ9 | Lowers body temperature (5min); blood drain and pain after |
| SJ12 | INT+3 (10min), lowers temperature; dangerous temperature spike after |

## Requirements

- **Casualties: Unknown Demo**
- [BepInEx](https://github.com/BepInEx/BepInEx)
- [RshLib](https://www.nexusmods.com/scavprototype) (hard dependency)
- [MossLib](https://www.nexusmods.com/scavprototype/mods/8) (hard dependency)

## Installation

1. Install **BepInEx** for Casualties: Unknown Demo.
2. Install **RshLib** and **MossLib** into the `BepInEx/plugins` folder.
3. Download or build `EscapeFromCasualtiesInjectors.dll`.
4. Copy the DLL into the game's plugins folder:
   `BepInEx/plugins/EscapeFromCasualtiesInjectors.dll`
5. Launch the game. Language files are generated automatically in the `Lang/` folder on first run.

## Building from Source

1. Adjust the reference `HintPath` entries in `EscapeFromCasualtiesPlugin.csproj` to match your local game install and BepInEx SDK paths.
2. Build with the .NET Framework v4.7.2 toolchain.
3. The output `EscapeFromCasualtiesInjectors.dll` will be placed in `bin/Debug/`.

## Localization

Language files are generated on first launch and existing entries are never overwritten, so you can freely edit translations. Supported out of the box:

- English (EN)
- Simplified Chinese (ZH-CN)
- Wiki Chinese (WC1.6.6)

## Credits

- Item names, descriptions, and effects are inspired by **Escape From Tarkov** by Battlestate Games.
- Built on top of [RshLib](https://www.nexusmods.com/scavprototype) and [MossLib](https://www.nexusmods.com/scavprototype/mods/8).

## Disclaimer

This is a fan-made mod and is not affiliated with or endorsed by Battlestate Games or the developers of Casualties: Unknown.
