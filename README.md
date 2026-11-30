# Monsterpatch - Scaled Battles

Scaled Battles makes trainer battles more challenging by scaling enemy MoNs to your party. Enemies can evolve, receive held items and gain extra strength when they have fewer MoNs than you. The goal is to make Archwizards and other trainers harder to steamroll without turning the game into a hardcore difficulty mod.

Wild encounters are unchanged, and the tutorial battle is protected by default.

## How it works

The mod uses a BepInEx preloader patcher and a runtime helper. The patcher uses Mono.Cecil to add a call to the end of GameScript.SetEnemyTeam() in Assembly-CSharp.dll, after the game has prepared the trainer's original team. The runtime then adjusts that battle's enemy MoNs.

- Enemy levels scale upward toward the highest-level MoN in your active party, preserving the original level differences between enemies where possible. Enemies never scale below their original levels, and levels are capped at 100.
- When an enemy has fewer MoNs than you, its scaling target gains one level per missing MoN. Its HP, physical attack, magic attack, defense and resistance gain 10% per missing MoN. Speed is unchanged.
- Automatic evolution uses the game's own MonAtLevel method and evolution rules.
- Held items are randomly selected from the game's valid held-item pool. Existing held items are preserved.
- Archwizards, bosses, rivals, story trainers and regular trainers are supported. Archwizards that also count as bosses are not scaled twice.

### Default rates

| Missing enemy MoNs | Extra levels added to scaling target | Stat bonus |
| --- | --- | --- |
| 0 | 0 | 0% |
| 1 | 1 | 10% |
| 2 | 2 | 20% |
| 3 | 3 | 30% |

| Trainer type | Held-item chance per MoN |
| --- | --- |
| Regular trainers, grunts and story trainers | 25% |
| Rivals | 50% |
| Archwizards and bosses | 100% |

Held-item chances gain another 10 percentage points per missing enemy MoN, capped at 100%. Level bonuses raise the scaling target rather than adding levels unconditionally.

### Files and code

| File | Purpose |
| --- | --- |
| patcher/Patcher.cs | Injects the runtime call into GameScript.SetEnemyTeam(). |
| EnemyScaling.cs | Handles level scaling, party-size bonuses, evolution, held items and configuration. |
| BepInEx/patchers/Monsterpatch_EnemyScaling_Patcher.dll | Compiled preloader patcher. |
| BepInEx/plugins/MonsterpatchEnemyScaling/Monsterpatch_EnemyScaling_Runtime.dll | Compiled battle-scaling helper. |
| BepInEx/config/MonsterpatchEnemyScaling.cfg | Generated configuration file for adjusting rates and enabling or disabling features. |

The patch is applied to the game assembly during BepInEx startup. It does not overwrite the original Assembly-CSharp.dll, Unity asset files or save files. The runtime replaces enemy battle instances rather than editing the original trainer roster assets.

## Installation

With BepInEx installed, extract the release ZIP into the Monsterpatch game folder, merging the BepInEx folders. The configuration file is generated when the runtime first initializes during a trainer battle.

## Building

Run build.bat to compile the patcher and runtime.

## Status

Both components compile successfully. Gameplay compatibility and difficulty balance still require testing.
