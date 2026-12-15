using System;
using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

namespace Unity2DArchitecturalGenerator
{
    /// <summary>
    /// FR : Relie les salles du graphe : une porte si elles se touchent,
    /// sinon un couloir en L entre leurs centres.
    /// <para>EN : Connects the rooms of the graph: a door if they touch,
    /// otherwise an L-shaped corridor between their centers.</para>
    /// </summary>
    public class CorridorGenerator
    {
        /// <summary>
        /// FR : Ajoute les portes et les couloirs du graphe dans <paramref name="grid"/> (modifiée sur place).
        /// <para>EN : Adds the graph's doors and corridors into <paramref name="grid"/> (modified in place).</para>
        /// </summary>
        public void Generate(CellType[,] grid, Dictionary<Room, List<Room>> roomGraph, Random random)
        {
            var processedEdges = new HashSet<Edge>();

            foreach (KeyValuePair<Room, List<Room>> pair in roomGraph)
            {
                Room startRoom = pair.Key;

                foreach (Room endRoom in pair.Value)
                {
                    // Edge est non orienté : (A, B) et (B, A) ne sont traités qu'une fois.
                    // Edge is undirected: (A, B) and (B, A) are processed only once.
                    if (!processedEdges.Add(new Edge(startRoom.Center, endRoom.Center)))
                    {
                        continue;
                    }

                    if (TryGetSharedBorder(startRoom, endRoom, out List<Vector2Int> sharedBorder))
                    {
                        Vector2Int doorPosition = sharedBorder[sharedBorder.Count / 2];
                        grid[doorPosition.x, doorPosition.y] = CellType.Door;
                    }
                    else
                    {
                        bool horizontalFirst = random.NextDouble() > 0.5;
                        CarveLShapedCorridor(grid, startRoom.Center, endRoom.Center, horizontalFirst);
                    }
                }
            }
        }

        /// <summary>
        /// FR : Trace un couloir en L de <paramref name="start"/> à <paramref name="end"/>.
        /// Le coin dépend du premier segment tracé.
        /// <para>EN : Carves an L-shaped corridor from <paramref name="start"/> to <paramref name="end"/>.
        /// The corner depends on which segment is carved first.</para>
        /// </summary>
        private static void CarveLShapedCorridor(CellType[,] grid, Vector2Int start, Vector2Int end, bool horizontalFirst)
        {
            Vector2Int corner = horizontalFirst
                ? new Vector2Int(end.x, start.y)
                : new Vector2Int(start.x, end.y);

            CarveStraightLine(grid, start, corner);
            CarveStraightLine(grid, corner, end);
        }

        /// <summary>
        /// FR : Transforme en couloir les cases vides d'une ligne droite (horizontale ou verticale).
        /// <para>EN : Turns the empty cells of a straight (horizontal or vertical) line into corridor.</para>
        /// </summary>
        private static void CarveStraightLine(CellType[,] grid, Vector2Int from, Vector2Int to)
        {
            int minX = Math.Min(from.x, to.x);
            int maxX = Math.Max(from.x, to.x);
            int minY = Math.Min(from.y, to.y);
            int maxY = Math.Max(from.y, to.y);

            for (int x = minX; x <= maxX; x++)
            {
                for (int y = minY; y <= maxY; y++)
                {
                    if (grid[x, y] == CellType.Empty)
                    {
                        grid[x, y] = CellType.Corridor;
                    }
                }
            }
        }

        /// <summary>
        /// FR : Indique si les deux salles se touchent par un côté. Si c'est le cas, renvoie les cases
        /// de la salle de gauche (ou du bas) qui longent la zone de contact.
        /// <para>EN : Returns whether both rooms share a side. If they do, also returns the cells
        /// of the left (or bottom) room that run along the contact area.</para>
        /// </summary>
        private static bool TryGetSharedBorder(Room first, Room second, out List<Vector2Int> sharedBorder)
        {
            sharedBorder = new List<Vector2Int>();

            bool overlapOnY = first.MinY <= second.MaxY && first.MaxY >= second.MinY;
            bool overlapOnX = first.MinX <= second.MaxX && first.MaxX >= second.MinX;

            if (overlapOnY && (first.MaxX + 1 == second.MinX || second.MaxX + 1 == first.MinX))
            {
                int borderX = first.MaxX + 1 == second.MinX ? first.MaxX : second.MaxX;
                for (int y = Math.Max(first.MinY, second.MinY); y <= Math.Min(first.MaxY, second.MaxY); y++)
                {
                    sharedBorder.Add(new Vector2Int(borderX, y));
                }
            }
            else if (overlapOnX && (first.MaxY + 1 == second.MinY || second.MaxY + 1 == first.MinY))
            {
                int borderY = first.MaxY + 1 == second.MinY ? first.MaxY : second.MaxY;
                for (int x = Math.Max(first.MinX, second.MinX); x <= Math.Min(first.MaxX, second.MaxX); x++)
                {
                    sharedBorder.Add(new Vector2Int(x, borderY));
                }
            }

            return sharedBorder.Count > 0;
        }
    }
}
