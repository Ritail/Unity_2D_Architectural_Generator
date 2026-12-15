# Procedural Dungeon Generator

*[English version](README.en.md)*

Génération procédurale de donjons 2D sur Tilemap.
Pipeline : **BSP → suppression de salles → Delaunay → Kruskal → couloirs/portes → murs**.

Le résultat ne dépend que du **seed** : même seed = même donjon.

---

## Installation

Trois façons d'importer le composant dans un autre projet Unity (6000.0 ou plus) :

1. **Copier le dossier** `ProceduralDungeonGenerator` dans le dossier `Assets` du projet cible.
2. **Unity Package** : clic droit sur le dossier → *Export Package...* → importer le `.unitypackage` dans l'autre projet.
3. **Package Manager (Git)** : *Window → Package Manager → + → Add package from git URL* :
   ```
   https://github.com/Ritail/Unity_2D_Architectural_Generator.git?path=Assets/ProceduralDungeonGenerator
   ```

Le package dépend uniquement du module intégré **Tilemap** (`com.unity.modules.tilemap`).

---

## Mise en place dans une scène

1. Créer **deux Grids**, chacune avec une **Tilemap** :
   - une pour les **salles et couloirs** (Cell Size = 1, 1) ;
   - une pour les **murs** (sa Cell Size est réglée automatiquement à `1 / Wall Scale`).
   Pour bloquer le joueur, ajouter un `TilemapCollider2D` sur la Tilemap des murs.
2. Créer un GameObject vide et lui ajouter le composant
   **Architectural Generator → Dungeon Generator (GameManager)**.
3. Assigner les 2 Tilemaps et les 2 tuiles dans la catégorie **2. RENDERING (TILEMAPS)**.
4. Régler la **Starting Area** (par exemple Position 0,0 / Size 60,60) et le **Split Depth**.
5. Lancer le Play Mode, ou clic droit sur le composant → **Generate** (et **Clear** pour effacer).

---

## Réglages (inspecteur)

| Catégorie | Réglage | Effet |
|---|---|---|
| **1. Generation** | Seed | Graine aléatoire. |
| | Initial Room | Rectangle découpé en salles (en cases). |
| | Split Depth | Nombre de découpes : plus = plus de salles, plus petites. |
| | Split Percentage | Position de la coupe en % (min, max). |
| | Remove Room Percentage | % de salles supprimées (min, max). |
| **2. Rendering** | Tilemaps / Tiles | Où et avec quoi dessiner. |
| | Wall Scale | Finesse des murs (1 case de salle = N×N cases de mur). |
| **3. Display** | Show Corridors / Walls, couleurs | Affichage seulement, ne relance pas la génération. |
| **4. Debug** | Gizmos | Triangulation, arbre couvrant, centres des salles (vue Scene). |

---

## Contenu

| Script | Rôle |
|---|---|
| `GameManager` | Composant à poser dans la scène : pilote la génération et l'affichage. |
| `RoomGenerator` | Découpage BSP et suppression aléatoire de salles. |
| `DelaunayTriangulation` | Graphe des salles voisines (Bowyer-Watson). |
| `Kruskal` | Arbre couvrant minimal : garde les liens les plus courts. |
| `CorridorGenerator` | Porte si deux salles se touchent, sinon couloir en L. |
| `WallGenerator` | Grille agrandie avec les murs. |
| `Room`, `Edge`, `Triangle`, `CellType` | Types de données. |

Tous les scripts sont dans le namespace `Unity2DArchitecturalGenerator` et l'assembly
`Unity2DArchitecturalGenerator.DungeonGenerator`.
