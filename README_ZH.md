# Escape From Casualties Plugin（逃离伤亡）

[English](README.md) | [简体中文](README_ZH.md)

一个面向 **Casualties: Unknown Demo（未知伤亡 Demo）** 的 BepInEx 插件，将 **逃离塔科夫（Escape From Tarkov）** 中标志性的注射器和兴奋剂搬进游戏。像真正的 PMC 一样给自己打针、强化属性，并为过量用药付出代价。

## 简介

Escape From Casualties 添加了 **22 种一次性注射器**，全部移植自逃离塔科夫。每种注射器都还原了其在塔科夫中的特性：止痛针、战斗兴奋剂、解毒剂、止血针，以及臭名昭著的自制鸡尾酒。每种药物都有各自的正面效果和副作用，请谨慎选择使用时机。

所有物品均已完整本地化，并接入游戏原生的医疗物品系统，可直接在物品栏使用，也可在医疗界面使用。

注意：实验体不是人类，这些注射器原有的效果可能在实验体上大幅增强或减弱。

## 特性

- 22 种忠实还原自逃离塔科夫的全新注射器。
- 每种注射器拥有量身定制的效果：止痛、属性增益、治疗、止血、解毒、体温变化等。
- 还原原作的真实副作用（脱水、虚脱、恶心、延迟反噬）。
- 可直接在物品栏使用，也可在医疗界面使用。
- 完整本地化支持（英文、简体中文等）。
- 将移除脑震荡和管视效应效果替换为意识提升/下降。
- 除血量恢复和属性变化外，数据均按照逃离塔科夫的原始数值设定。

## 注射器列表

| 注射器 | 作用 |
| --- | --- |
| 吗啡（Morphine） | 止痛（5 分钟），移除脑震荡；降低饥饿与口渴 |
| L1（去甲肾上腺素） | 止痛（2 分钟），力量+2/耐力+1（2 分钟）；增加饥饿与口渴 |
| 曲马多（Tramadol） | 止痛 + 力量+1/耐力+2 + 体力回复（3 分钟），移除脑震荡；饥饿与口渴反噬 |
| 肾上腺素（Adrenaline） | 止痛 + 力量+1/耐力+1（1 分钟），轻微治疗；延迟饥饿与口渴反噬 |
| Propital | 止痛（4 分钟），耐力+2（5 分钟），缓慢治疗，降低恶心；延迟管视效应 |
| eTG-change | 移除脑震荡，快速治疗，免疫，代谢提升；药效后严重饥饿反噬与恶心 |
| xTG-12 | 解毒 + 中毒免疫（延迟生效）；引发恶心 |
| Perfotoran（蓝血） | 解毒、血量回复、止血、抗辐射；药效后严重饥饿反噬与恶心 |
| AHF1-M | 止血（1 分钟）；引发口渴 |
| Zagustin | 止血（3 分钟）；药效后严重脱水与恶心 |
| PNB（16 号化合物） | 力量+2、治疗、移除脑震荡（40 秒）；药效后严重恶心 |
| P22（22 号化合物） | 耐力+3（1 分钟）；药效后体力流失 |
| Meldonin（米屈肼） | 力量+1/耐力+2 + 体力回复（15 分钟）；缓慢饥饿与口渴流失 |
| SJ1 | 力量+2/耐力+2（3 分钟）；药效后饥饿与口渴流失 |
| SJ6 | 耐力+3 + 体力回复（4 分钟）；药效后管视效应 |
| 3-(b-TG) | 力量+1/智力+3 + 体力回复（4 分钟）；药效后饥饿流失 |
| 2A2-(b-TG) | 力量+2/耐力+2/智力+1（15 分钟）；持续口渴流失 |
| Obdolbos | 随机增益与减益；可能导致瞬间倒地 |
| Obdolbos 2 | 力量+4/耐力+4/智力+2（30 分钟）；持续血量与体力流失 |
| M.U.L.E. | 力量+4/耐力+4（15 分钟）；缓慢血量流失 |
| SJ9 | 降低体温（5 分钟）；药效后血量流失与疼痛 |
| SJ12 | 智力+3（10 分钟），降低体温；药效后危险的体温飙升 |

## 前置需求

- **Casualties: Unknown Demo（未知伤亡 Demo）**
- [BepInEx](https://github.com/BepInEx/BepInEx)
- [RshLib](https://www.nexusmods.com/scavprototype)（硬依赖）
- [MossLib](https://www.nexusmods.com/scavprototype/mods/8)（硬依赖）

## 安装

1. 为 Casualties: Unknown Demo 安装 **BepInEx**。
2. 将 **RshLib** 和 **MossLib** 安装到 `BepInEx/plugins` 文件夹。
3. 下载或自行编译 `EscapeFromCasualtiesInjectors.dll`。
4. 将 DLL 复制到游戏的插件文件夹：
   `BepInEx/plugins/EscapeFromCasualtiesInjectors.dll`
5. 启动游戏。首次运行时会在 `Lang/` 文件夹自动生成语言文件。

## 从源码构建

1. 修改 `EscapeFromCasualtiesPlugin.csproj` 中的引用 `HintPath`，使其指向你本地的游戏安装目录和 BepInEx SDK 路径。
2. 使用 .NET Framework v4.7.2 工具链进行编译。
3. 输出文件 `EscapeFromCasualtiesInjectors.dll` 会生成在 `bin/Debug/` 目录下。

## 本地化

语言文件会在首次启动时生成，且已存在的条目不会被覆盖，因此你可以自由编辑翻译。开箱即用支持：

- 英文（EN）
- 简体中文（ZH-CN）
- 维基中文（WC1.6.6）

## 致谢

- 物品名称、描述与效果灵感来自 Battlestate Games 的 **逃离塔科夫（Escape From Tarkov）**。
- 基于 [RshLib](https://www.nexusmods.com/scavprototype) 与 [MossLib](https://www.nexusmods.com/scavprototype/mods/8) 构建。

## 免责声明

本模组为粉丝自制作品，与 Battlestate Games 或 Casualties: Unknown 的开发者无任何关联，也未获其背书。
