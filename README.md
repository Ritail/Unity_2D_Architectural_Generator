# Unity 2D Architectural Generator

[![Unity](https://img.shields.io/badge/Unity-6000.0.30f1-black?logo=unity)](https://unity.com/releases/editor/whats-new/6000.0.30)
[![Render Pipeline](https://img.shields.io/badge/URP-17.0.3-blue)](Packages/manifest.json)
[![License](https://img.shields.io/github/license/Ritail/Unity_2D_Architectural_Generator)](LICENSE)
[![Latest Release](https://img.shields.io/github/v/release/Ritail/Unity_2D_Architectural_Generator?include_prereleases&label=release)](https://github.com/Ritail/Unity_2D_Architectural_Generator/releases)
[![Repo Size](https://img.shields.io/github/repo-size/Ritail/Unity_2D_Architectural_Generator)](https://github.com/Ritail/Unity_2D_Architectural_Generator)
[![Top Language](https://img.shields.io/github/languages/top/Ritail/Unity_2D_Architectural_Generator)](https://github.com/Ritail/Unity_2D_Architectural_Generator)

A procedural 2D architectural generation tool developed with Unity 6.
Outil de génération architecturale procédurale 2D développé avec Unity 6.

**🇬🇧 [English](#-english)** · **🇫🇷 [Français](#-français)**

---

## 🇬🇧 English

### Table of Contents

1. [Overview](#overview)
2. [Project Information](#project-information)
3. [Features](#features)
4. [Requirements](#requirements)
5. [Repository Structure](#repository-structure)
6. [Installation](#installation)
7. [Usage](#usage)
8. [Releases](#releases)
9. [Dependencies](#dependencies)
10. [Credits and License](#credits-and-license)

### Overview

**What this repository is for.** This repository contains a Unity 6 project that generates 2D dungeon-like layouts (rooms, corridors, doors and walls) on Tilemaps, procedurally and from a seed.

**Goal.** Provide a reusable, self-contained generation component — the **Procedural Dungeon Generator** package — together with a ready-to-play test scene that shows it in action.

**What the project contains.**

- `Assets/ProceduralDungeonGenerator/` — the generator itself, structured as a Unity package (`com.ritail.procedural-dungeon-generator`, version `1.0.0`) that can be imported into other projects.
- `Assets/Ritail/` — a test scene, the tiles used to draw rooms and walls, and a simple player controller to walk through the generated layout.

The generation pipeline is:

```
BSP splitting → room removal → Delaunay triangulation → Kruskal spanning tree → corridors / doors → walls
```

The result depends only on the **seed**: the same seed always produces the same layout.

### Project Information

| Item | Value |
|---|---|
| Project name | Unity_2D_Architectural_Generator |
| Unity version | **6000.0.30f1** (from `ProjectSettings/ProjectVersion.txt`) |
| Render pipeline | Universal Render Pipeline (2D Renderer) 17.0.3 |
| Package | `com.ritail.procedural-dungeon-generator` 1.0.0 (minimum Unity `6000.0`) |
| Namespace / Assembly | `Unity2DArchitecturalGenerator` / `Unity2DArchitecturalGenerator.DungeonGenerator` |
| License | MIT (see [LICENSE](LICENSE)) |
| Latest Release | No Release published yet (checked on 2026-12-15) — size: not applicable |
| Repository size | Not available: the GitHub API reported `0 KB` on 2026-12-15 (value not yet computed by GitHub). The *Repo Size* badge above shows the live value. |

### Features

| Step | Script | Description |
|---|---|---|
| Room splitting | `RoomGenerator` | Recursive BSP split of a starting rectangle, then random removal of a percentage of rooms. |
| Neighbour graph | `DelaunayTriangulation` | Delaunay triangulation of room centres (Bowyer-Watson). |
| Connections | `Kruskal` | Minimum spanning tree: keeps the shortest links so every room is reachable. |
| Corridors & doors | `CorridorGenerator` | A door if two rooms touch, otherwise an L-shaped corridor. |
| Walls | `WallGenerator` | Builds a higher-resolution grid containing the walls (`Wall Scale`). |
| Orchestration | `GameManager` | Scene component that drives generation, display and debug gizmos. |
| Data types | `Room`, `Edge`, `Triangle`, `CellType` | Shared data structures. |

Other features:

- Deterministic generation from a seed.
- Generation in Play Mode (on `Start`) or in Edit Mode through the component context menu (**Generate** / **Clear**).
- Display options (show/hide corridors and walls, colours) applied without regenerating.
- Scene-view gizmos for the triangulation, the spanning tree and room centres.

### Requirements

| Requirement | Detail |
|---|---|
| Unity Editor | 6000.0.30f1 to open this project as-is. The package itself declares a minimum of Unity `6000.0`. |
| Unity module | Tilemap (`com.unity.modules.tilemap`, built-in) |
| Operating system | Any platform supported by the Unity 6 Editor |

### Repository Structure

```
Unity_2D_Architectural_Generator/
├── Assets/
│   ├── ProceduralDungeonGenerator/          # Reusable generator package
│   │   ├── Runtime/                         # C# scripts + assembly definition
│   │   ├── package.json                     # Package manifest (v1.0.0)
│   │   ├── README.md                        # Package documentation (FR)
│   │   └── README.en.md                     # Package documentation (EN)
│   ├── Ritail/
│   │   ├── Prefabs/                         # Tiles and sprites (rooms, walls)
│   │   ├── Scenes/Scene_Test.unity          # Demo scene
│   │   └── Script/PlayerController.cs       # WASD player movement for the demo
│   ├── Settings/                            # URP 2D renderer and scene templates
│   └── InputSystem_Actions.inputactions
├── Packages/                                # Package manifest and lock file
├── ProjectSettings/                         # Unity project settings
├── LICENSE
└── README.md
```

### Installation

#### Option A — Open the full project

1. Clone the repository:
   ```bash
   git clone https://github.com/Ritail/Unity_2D_Architectural_Generator.git
   ```
   or download it from GitHub: **Code → Download ZIP**.
2. Open **Unity Hub → Add → Add project from disk** and select the cloned folder.
3. Open it with Unity **6000.0.30f1** (Unity Hub offers to install this version if it is missing). Unity restores the packages listed in `Packages/manifest.json` automatically on first open.

#### Option B — Import only the generator into another project (Unity 6000.0+)

The package can be imported in three ways:

1. **Copy the folder** `Assets/ProceduralDungeonGenerator` into the target project's `Assets` folder.
2. **Unity Package**: in this project, right-click the `ProceduralDungeonGenerator` folder → *Export Package...*, then import the `.unitypackage` in the other project (*Assets → Import Package → Custom Package...*).
3. **Package Manager (Git)**: *Window → Package Manager → + → Add package from git URL*:
   ```
   https://github.com/Ritail/Unity_2D_Architectural_Generator.git?path=Assets/ProceduralDungeonGenerator
   ```

### Usage

#### Demo scene

1. Open `Assets/Ritail/Scenes/Scene_Test.unity`.
2. Press **Play**: the `GameManager` object generates a layout on start.
3. Move the player square with **W / A / S / D**.
4. Select `GameManager` and change the **Seed**, **Split Depth** or other settings, then right-click the component → **Generate** to see a new result.

#### Setting up a new scene

1. Create **two Grids**, each with a **Tilemap**:
   - one for **rooms and corridors** (Cell Size = 1, 1);
   - one for **walls** (its Cell Size is set automatically to `1 / Wall Scale`).
   Add a `TilemapCollider2D` to the wall Tilemap to block the player.
2. Create an empty GameObject and add **Add Component → Architectural Generator → Dungeon Generator (GameManager)**.
3. Assign both Tilemaps and both tiles in the **2. RENDERING (TILEMAPS)** category.
4. Set the **Starting Area** (for example Position 0,0 / Size 60,60) and the **Split Depth**.
5. Enter Play Mode, or right-click the component → **Generate** (**Clear** erases the result).

#### Inspector settings

| Category | Setting | Effect |
|---|---|---|
| **1. Generation** | Seed | Random seed. |
| | Starting Area (Initial Room) | Rectangle split into rooms (in cells). |
| | Split Depth | Number of splits: higher = more, smaller rooms. |
| | Split Percentage | Cut position in % (min, max). Default: 30–70. |
| | Remove Room Percentage | % of rooms removed (min, max). Default: 20–60. |
| **2. Rendering** | Tilemaps / Tiles | Where and with which tiles to draw. |
| | Wall Scale | Wall resolution: 1 room cell = N×N wall cells (min 2, default 3). |
| **3. Display** | Show Corridors / Walls, colours | Display only, does not regenerate. |
| **4. Debug** | Gizmos | Triangulation, spanning tree, room centres (Scene view). |

### Releases

The [Releases page](https://github.com/Ritail/Unity_2D_Architectural_Generator/releases) is where versioned snapshots of the project are published. Each GitHub Release automatically provides the source code of that version as `.zip` and `.tar.gz` archives, and can include additional attached files (for example an exported `.unitypackage` of the generator).

**Current status:** no Release has been published yet (checked on 2026-12-15). Until one is available, use [Installation](#installation) (clone, ZIP download or Git URL).

To use a Release once published:

1. Open the Releases page and pick a version.
2. Download the source archive and open it as described in *Option A*, **or** download the attached `.unitypackage` (if provided) and import it with *Assets → Import Package → Custom Package...*.

### Dependencies

| Scope | Dependency |
|---|---|
| Generator package | `com.unity.modules.tilemap` 1.0.0 (built-in module) — only dependency |
| Full project (main packages) | `com.unity.feature.2d` 2.0.1, `com.unity.render-pipelines.universal` 17.0.3, `com.unity.inputsystem` 1.11.2, `com.unity.ugui` 2.0.0, `com.unity.test-framework` 1.4.5, `com.unity.timeline` 1.8.7, `com.unity.visualscripting` 1.9.5 |

The full list is in [`Packages/manifest.json`](Packages/manifest.json).

### Credits and License

- **Author:** [Ritail](https://github.com/Ritail)
- **Algorithms used:** Binary Space Partitioning (BSP), Delaunay triangulation (Bowyer-Watson), Kruskal's minimum spanning tree.
- **License:** distributed under the [MIT License](LICENSE) — Copyright (c) 2026 Ritail.

---

## 🇫🇷 Français

### Table des matières

1. [Présentation](#présentation)
2. [Informations du projet](#informations-du-projet)
3. [Fonctionnalités](#fonctionnalités)
4. [Configuration requise](#configuration-requise)
5. [Structure du repository](#structure-du-repository)
6. [Installation](#installation-1)
7. [Utilisation](#utilisation)
8. [Releases](#releases-1)
9. [Dépendances](#dépendances)
10. [Crédits et licence](#crédits-et-licence)

### Présentation

**À quoi sert ce repository.** Ce repository contient un projet Unity 6 qui génère des plans 2D de type donjon (salles, couloirs, portes et murs) sur des Tilemaps, de manière procédurale et à partir d'un seed.

**Objectif.** Fournir un composant de génération réutilisable et autonome — le package **Procedural Dungeon Generator** — accompagné d'une scène de test jouable qui le met en œuvre.

**Contenu du projet.**

- `Assets/ProceduralDungeonGenerator/` — le générateur, organisé comme un package Unity (`com.ritail.procedural-dungeon-generator`, version `1.0.0`) importable dans d'autres projets.
- `Assets/Ritail/` — une scène de test, les tuiles utilisées pour dessiner salles et murs, et un contrôleur de joueur simple pour parcourir le plan généré.

Le pipeline de génération est :

```
Découpage BSP → suppression de salles → triangulation de Delaunay → arbre couvrant de Kruskal → couloirs / portes → murs
```

Le résultat ne dépend que du **seed** : un même seed produit toujours le même plan.

### Informations du projet

| Élément | Valeur |
|---|---|
| Nom du projet | Unity_2D_Architectural_Generator |
| Version de Unity | **6000.0.30f1** (d'après `ProjectSettings/ProjectVersion.txt`) |
| Pipeline de rendu | Universal Render Pipeline (2D Renderer) 17.0.3 |
| Package | `com.ritail.procedural-dungeon-generator` 1.0.0 (Unity `6000.0` minimum) |
| Namespace / Assembly | `Unity2DArchitecturalGenerator` / `Unity2DArchitecturalGenerator.DungeonGenerator` |
| Licence | MIT (voir [LICENSE](LICENSE)) |
| Dernière Release | Aucune Release publiée pour l'instant (vérifié le 15/12/2026) — poids : non applicable |
| Poids du repository | Non disponible : l'API GitHub indiquait `0 KB` le 15/12/2026 (valeur pas encore calculée par GitHub). Le badge *Repo Size* en haut affiche la valeur à jour. |

### Fonctionnalités

| Étape | Script | Description |
|---|---|---|
| Découpage des salles | `RoomGenerator` | Découpage BSP récursif d'un rectangle de départ, puis suppression aléatoire d'un pourcentage de salles. |
| Graphe de voisinage | `DelaunayTriangulation` | Triangulation de Delaunay des centres des salles (Bowyer-Watson). |
| Connexions | `Kruskal` | Arbre couvrant minimal : garde les liens les plus courts pour que toutes les salles soient accessibles. |
| Couloirs et portes | `CorridorGenerator` | Une porte si deux salles se touchent, sinon un couloir en L. |
| Murs | `WallGenerator` | Construit une grille plus fine contenant les murs (`Wall Scale`). |
| Orchestration | `GameManager` | Composant de scène qui pilote la génération, l'affichage et les gizmos de debug. |
| Types de données | `Room`, `Edge`, `Triangle`, `CellType` | Structures de données partagées. |

Autres fonctionnalités :

- Génération déterministe à partir d'un seed.
- Génération en Play Mode (au `Start`) ou en Edit Mode via le menu contextuel du composant (**Generate** / **Clear**).
- Options d'affichage (afficher/masquer couloirs et murs, couleurs) appliquées sans relancer la génération.
- Gizmos dans la vue Scene : triangulation, arbre couvrant, centres des salles.

### Configuration requise

| Prérequis | Détail |
|---|---|
| Éditeur Unity | 6000.0.30f1 pour ouvrir ce projet tel quel. Le package déclare un minimum de Unity `6000.0`. |
| Module Unity | Tilemap (`com.unity.modules.tilemap`, intégré) |
| Système d'exploitation | Toute plateforme supportée par l'éditeur Unity 6 |

### Structure du repository

```
Unity_2D_Architectural_Generator/
├── Assets/
│   ├── ProceduralDungeonGenerator/          # Package réutilisable du générateur
│   │   ├── Runtime/                         # Scripts C# + assembly definition
│   │   ├── package.json                     # Manifeste du package (v1.0.0)
│   │   ├── README.md                        # Documentation du package (FR)
│   │   └── README.en.md                     # Documentation du package (EN)
│   ├── Ritail/
│   │   ├── Prefabs/                         # Tuiles et sprites (salles, murs)
│   │   ├── Scenes/Scene_Test.unity          # Scène de démonstration
│   │   └── Script/PlayerController.cs       # Déplacement ZQSD/WASD du joueur de démo
│   ├── Settings/                            # Renderer 2D URP et templates de scène
│   └── InputSystem_Actions.inputactions
├── Packages/                                # Manifeste et lock des packages
├── ProjectSettings/                         # Paramètres du projet Unity
├── LICENSE
└── README.md
```

### Installation

#### Option A — Ouvrir le projet complet

1. Cloner le repository :
   ```bash
   git clone https://github.com/Ritail/Unity_2D_Architectural_Generator.git
   ```
   ou le télécharger depuis GitHub : **Code → Download ZIP**.
2. Ouvrir **Unity Hub → Add → Add project from disk** et sélectionner le dossier cloné.
3. L'ouvrir avec Unity **6000.0.30f1** (Unity Hub propose d'installer cette version si elle est absente). Unity restaure automatiquement les packages listés dans `Packages/manifest.json` à la première ouverture.

#### Option B — Importer uniquement le générateur dans un autre projet (Unity 6000.0+)

Le package peut être importé de trois façons :

1. **Copier le dossier** `Assets/ProceduralDungeonGenerator` dans le dossier `Assets` du projet cible.
2. **Unity Package** : dans ce projet, clic droit sur le dossier `ProceduralDungeonGenerator` → *Export Package...*, puis importer le `.unitypackage` dans l'autre projet (*Assets → Import Package → Custom Package...*).
3. **Package Manager (Git)** : *Window → Package Manager → + → Add package from git URL* :
   ```
   https://github.com/Ritail/Unity_2D_Architectural_Generator.git?path=Assets/ProceduralDungeonGenerator
   ```

### Utilisation

#### Scène de démonstration

1. Ouvrir `Assets/Ritail/Scenes/Scene_Test.unity`.
2. Appuyer sur **Play** : l'objet `GameManager` génère un plan au démarrage.
3. Déplacer le carré du joueur avec les touches physiques **W / A / S / D** (soit **Z / Q / S / D** sur un clavier AZERTY).
4. Sélectionner `GameManager`, modifier le **Seed**, le **Split Depth** ou d'autres réglages, puis clic droit sur le composant → **Generate** pour obtenir un nouveau résultat.

#### Mise en place dans une nouvelle scène

1. Créer **deux Grids**, chacune avec une **Tilemap** :
   - une pour les **salles et couloirs** (Cell Size = 1, 1) ;
   - une pour les **murs** (sa Cell Size est réglée automatiquement à `1 / Wall Scale`).
   Ajouter un `TilemapCollider2D` sur la Tilemap des murs pour bloquer le joueur.
2. Créer un GameObject vide et ajouter **Add Component → Architectural Generator → Dungeon Generator (GameManager)**.
3. Assigner les 2 Tilemaps et les 2 tuiles dans la catégorie **2. RENDERING (TILEMAPS)**.
4. Régler la **Starting Area** (par exemple Position 0,0 / Size 60,60) et le **Split Depth**.
5. Lancer le Play Mode, ou clic droit sur le composant → **Generate** (**Clear** efface le résultat).

#### Réglages de l'inspecteur

| Catégorie | Réglage | Effet |
|---|---|---|
| **1. Generation** | Seed | Graine aléatoire. |
| | Starting Area (Initial Room) | Rectangle découpé en salles (en cases). |
| | Split Depth | Nombre de découpes : plus = plus de salles, plus petites. |
| | Split Percentage | Position de la coupe en % (min, max). Par défaut : 30–70. |
| | Remove Room Percentage | % de salles supprimées (min, max). Par défaut : 20–60. |
| **2. Rendering** | Tilemaps / Tiles | Où et avec quelles tuiles dessiner. |
| | Wall Scale | Finesse des murs : 1 case de salle = N×N cases de mur (min 2, défaut 3). |
| **3. Display** | Show Corridors / Walls, couleurs | Affichage seulement, ne relance pas la génération. |
| **4. Debug** | Gizmos | Triangulation, arbre couvrant, centres des salles (vue Scene). |

### Releases

La [page Releases](https://github.com/Ritail/Unity_2D_Architectural_Generator/releases) est l'endroit où sont publiées les versions figées du projet. Chaque Release GitHub fournit automatiquement le code source de la version en archives `.zip` et `.tar.gz`, et peut contenir des fichiers joints supplémentaires (par exemple un `.unitypackage` exporté du générateur).

**État actuel :** aucune Release n'a encore été publiée (vérifié le 15/12/2026). En attendant, utiliser l'[Installation](#installation-1) (clone, téléchargement ZIP ou URL Git).

Pour utiliser une Release une fois publiée :

1. Ouvrir la page Releases et choisir une version.
2. Télécharger l'archive du code source et l'ouvrir comme décrit dans l'*Option A*, **ou** télécharger le `.unitypackage` joint (s'il est fourni) et l'importer via *Assets → Import Package → Custom Package...*.

### Dépendances

| Portée | Dépendance |
|---|---|
| Package du générateur | `com.unity.modules.tilemap` 1.0.0 (module intégré) — seule dépendance |
| Projet complet (packages principaux) | `com.unity.feature.2d` 2.0.1, `com.unity.render-pipelines.universal` 17.0.3, `com.unity.inputsystem` 1.11.2, `com.unity.ugui` 2.0.0, `com.unity.test-framework` 1.4.5, `com.unity.timeline` 1.8.7, `com.unity.visualscripting` 1.9.5 |

La liste complète se trouve dans [`Packages/manifest.json`](Packages/manifest.json).

### Crédits et licence

- **Auteur :** [Ritail](https://github.com/Ritail)
- **Algorithmes utilisés :** partitionnement binaire de l'espace (BSP), triangulation de Delaunay (Bowyer-Watson), arbre couvrant minimal de Kruskal.
- **Licence :** distribué sous [licence MIT](LICENSE) — Copyright (c) 2026 Ritail.
