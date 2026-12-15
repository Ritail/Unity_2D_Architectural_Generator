using System.Collections.Generic;

namespace Unity2DArchitecturalGenerator
{
    /// <summary>
    /// FR : Agrandit la grille d'un facteur <c>scale</c>, puis transforme en murs les cases de bord
    /// de chaque salle, sauf là où elles donnent sur un couloir ou une porte.
    /// <para>EN : Scales the grid up by a <c>scale</c> factor, then turns each room's border cells into walls,
    /// except where they open onto a corridor or a door.</para>
    /// </summary>
    public class WallGenerator
    {
        /// <summary>
        /// FR : Renvoie une nouvelle grille agrandie contenant les murs. La grille source n'est pas modifiée.
        /// <para>EN : Returns a new scaled grid containing the walls. The source grid is left untouched.</para>
        /// </summary>
        public CellType[,] Generate(CellType[,] grid, IEnumerable<Room> rooms, int scale)
        {
            CellType[,] scaledGrid = ScaleGrid(grid, scale);

            foreach (Room room in rooms)
            {
                MarkRoomWalls(scaledGrid, room, scale);
            }

            MarkMapBorderWalls(scaledGrid);

            return scaledGrid;
        }

        /// <summary>
        /// FR : Transforme en murs les cases de bord d'une salle dans la grille agrandie.
        /// <para>EN : Turns a room's border cells into walls in the scaled grid.</para>
        /// </summary>
        private static void MarkRoomWalls(CellType[,] grid, Room room, int scale)
        {
            int minX = room.MinX * scale;
            int maxX = (room.MaxX + 1) * scale - 1;
            int minY = room.MinY * scale;
            int maxY = (room.MaxY + 1) * scale - 1;

            var walls = new List<(int X, int Y)>();

            for (int y = minY; y <= maxY; y++)
            {
                if (IsWallCandidate(grid, minX, y, minX - 1, y)) walls.Add((minX, y));
                if (IsWallCandidate(grid, maxX, y, maxX + 1, y)) walls.Add((maxX, y));
            }

            for (int x = minX; x <= maxX; x++)
            {
                if (IsWallCandidate(grid, x, minY, x, minY - 1)) walls.Add((x, minY));
                if (IsWallCandidate(grid, x, maxY, x, maxY + 1)) walls.Add((x, maxY));
            }

            // Les murs sont posés en fin de passe pour ne pas fausser le test des cases voisines.
            // Walls are placed at the end of the pass so they do not affect the neighbor checks.
            foreach ((int x, int y) in walls)
            {
                grid[x, y] = CellType.Wall;
            }
        }

        /// <summary>
        /// FR : Transforme en mur toute case praticable (salle, couloir ou porte) située au bord de la carte,
        /// pour que le joueur ne puisse jamais en sortir.
        /// <para>EN : Turns every walkable cell (room, corridor or door) on the edge of the map into a wall,
        /// so the player can never leave it.</para>
        /// </summary>
        private static void MarkMapBorderWalls(CellType[,] grid)
        {
            int width = grid.GetLength(0);
            int height = grid.GetLength(1);

            for (int x = 0; x < width; x++)
            {
                MarkBorderCell(grid, x, 0);
                MarkBorderCell(grid, x, height - 1);
            }

            for (int y = 0; y < height; y++)
            {
                MarkBorderCell(grid, 0, y);
                MarkBorderCell(grid, width - 1, y);
            }
        }

        /// <summary>
        /// FR : Transforme une case de bord en mur si elle n'est pas vide (le vide est déjà affiché comme un mur).
        /// <para>EN : Turns a border cell into a wall if it is not empty (empty cells are already drawn as walls).</para>
        /// </summary>
        private static void MarkBorderCell(CellType[,] grid, int x, int y)
        {
            if (grid[x, y] != CellType.Empty)
            {
                grid[x, y] = CellType.Wall;
            }
        }

        /// <summary>
        /// FR : Une case devient un mur si c'est une case de salle dont la voisine, dans la grille,
        /// n'est ni un couloir ni une porte.
        /// <para>EN : A cell becomes a wall if it is a room cell whose neighbor, inside the grid,
        /// is neither a corridor nor a door.</para>
        /// </summary>
        private static bool IsWallCandidate(CellType[,] grid, int x, int y, int neighborX, int neighborY)
        {
            if (!IsInside(grid, x, y) || !IsInside(grid, neighborX, neighborY))
            {
                return false;
            }

            CellType neighbor = grid[neighborX, neighborY];
            return grid[x, y] == CellType.Room && neighbor != CellType.Corridor && neighbor != CellType.Door;
        }

        /// <summary>
        /// FR : Indique si la case (<paramref name="x"/>, <paramref name="y"/>) se trouve dans la grille.
        /// <para>EN : Returns whether the cell (<paramref name="x"/>, <paramref name="y"/>) lies inside the grid.</para>
        /// </summary>
        private static bool IsInside(CellType[,] grid, int x, int y)
        {
            return x >= 0 && x < grid.GetLength(0) && y >= 0 && y < grid.GetLength(1);
        }

        /// <summary>
        /// FR : Agrandit la grille : chaque case devient un bloc de <paramref name="scale"/> x <paramref name="scale"/> cases.
        /// <para>EN : Scales the grid up: each cell becomes a block of <paramref name="scale"/> x <paramref name="scale"/> cells.</para>
        /// </summary>
        private static CellType[,] ScaleGrid(CellType[,] grid, int scale)
        {
            var scaledGrid = new CellType[grid.GetLength(0) * scale, grid.GetLength(1) * scale];

            for (int x = 0; x < scaledGrid.GetLength(0); x++)
            {
                for (int y = 0; y < scaledGrid.GetLength(1); y++)
                {
                    scaledGrid[x, y] = grid[x / scale, y / scale];
                }
            }

            return scaledGrid;
        }
    }
}
