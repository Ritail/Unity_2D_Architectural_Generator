using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Unity2DArchitecturalGenerator
{
    /// <summary>
    /// FR : Triangulation de Delaunay (Bowyer-Watson) sur les centres des salles.
    /// Renvoie le graphe d'adjacence des salles.
    /// <para>EN : Delaunay triangulation (Bowyer-Watson) over the room centers.
    /// Returns the room adjacency graph.</para>
    /// </summary>
    public class DelaunayTriangulation
    {
        private const float SuperTriangleMargin = 20f;

        private readonly List<Triangle> _triangles = new List<Triangle>();

        /// <summary>
        /// FR : Triangles issus de la dernière triangulation (sans le super-triangle).
        /// <para>EN : Triangles from the last triangulation (without the super triangle).</para>
        /// </summary>
        public IReadOnlyList<Triangle> Triangles => _triangles;

        /// <summary>
        /// FR : Triangule les centres des salles et renvoie, pour chaque salle, la liste de ses voisines.
        /// Le graphe renvoyé relie toujours toutes les salles entre elles.
        /// <para>EN : Triangulates the room centers and returns, for each room, the list of its neighbors.
        /// The returned graph always connects every room.</para>
        /// </summary>
        public Dictionary<Room, List<Room>> Triangulate(IReadOnlyList<Room> rooms)
        {
            _triangles.Clear();

            var roomGraph = new Dictionary<Room, List<Room>>();
            var roomByCenter = new Dictionary<Vector2, Room>();

            foreach (Room room in rooms)
            {
                roomGraph[room] = new List<Room>();
                roomByCenter[room.Center] = room;
            }

            if (rooms.Count < 2)
            {
                return roomGraph;
            }

            if (rooms.Count >= 3)
            {
                RunBowyerWatson(roomByCenter.Keys);

                foreach (Triangle triangle in _triangles)
                {
                    AddConnection(roomGraph, roomByCenter[triangle.A], roomByCenter[triangle.B]);
                    AddConnection(roomGraph, roomByCenter[triangle.B], roomByCenter[triangle.C]);
                    AddConnection(roomGraph, roomByCenter[triangle.C], roomByCenter[triangle.A]);
                }
            }

            // 2 salles, salles alignées (aucun triangle) ou cas dégénéré laissant une salle isolée :
            // on relie toutes les paires, Kruskal ne gardera que les liens les plus courts.
            // 2 rooms, aligned rooms (no triangle) or a degenerate case leaving a room isolated:
            // connect every pair, Kruskal will only keep the shortest links.
            if (!IsConnected(roomGraph))
            {
                ConnectAllPairs(roomGraph, rooms);
            }

            return roomGraph;
        }

        /// <summary>
        /// FR : Indique si toutes les salles du graphe sont atteignables depuis la première (parcours en largeur).
        /// <para>EN : Returns whether every room of the graph can be reached from the first one (breadth-first search).</para>
        /// </summary>
        private static bool IsConnected(Dictionary<Room, List<Room>> graph)
        {
            if (graph.Count == 0)
            {
                return true;
            }

            Room firstRoom = graph.Keys.First();
            var visited = new HashSet<Room> { firstRoom };
            var toVisit = new Queue<Room>();
            toVisit.Enqueue(firstRoom);

            while (toVisit.Count > 0)
            {
                foreach (Room neighbor in graph[toVisit.Dequeue()])
                {
                    if (visited.Add(neighbor))
                    {
                        toVisit.Enqueue(neighbor);
                    }
                }
            }

            return visited.Count == graph.Count;
        }

        /// <summary>
        /// FR : Algorithme de Bowyer-Watson : insère les points un par un dans un super-triangle,
        /// puis retire les triangles qui touchent ce super-triangle.
        /// <para>EN : Bowyer-Watson algorithm: inserts points one by one into a super triangle,
        /// then removes the triangles touching that super triangle.</para>
        /// </summary>
        private void RunBowyerWatson(IEnumerable<Vector2> points)
        {
            Triangle superTriangle = CreateSuperTriangle(points);
            _triangles.Add(superTriangle);

            foreach (Vector2 point in points)
            {
                InsertPoint(point);
            }

            _triangles.RemoveAll(triangle =>
                triangle.ContainsVertex(superTriangle.A) ||
                triangle.ContainsVertex(superTriangle.B) ||
                triangle.ContainsVertex(superTriangle.C));
        }

        /// <summary>
        /// FR : Retire les triangles dont le cercle circonscrit contient <paramref name="point"/>,
        /// puis referme le trou avec des triangles reliés à ce point.
        /// <para>EN : Removes the triangles whose circumcircle contains <paramref name="point"/>,
        /// then fills the hole with triangles connected to that point.</para>
        /// </summary>
        private void InsertPoint(Vector2 point)
        {
            var badTriangles = new List<Triangle>();
            foreach (Triangle triangle in _triangles)
            {
                if (triangle.IsPointInsideCircumcircle(point))
                {
                    badTriangles.Add(triangle);
                }
            }

            var polygon = new List<Edge>();
            foreach (Triangle triangle in badTriangles)
            {
                AddBoundaryEdge(polygon, badTriangles, triangle, triangle.EdgeAB);
                AddBoundaryEdge(polygon, badTriangles, triangle, triangle.EdgeBC);
                AddBoundaryEdge(polygon, badTriangles, triangle, triangle.EdgeCA);
            }

            foreach (Triangle triangle in badTriangles)
            {
                _triangles.Remove(triangle);
            }

            foreach (Edge edge in polygon)
            {
                _triangles.Add(CreateCounterClockwise(edge.A, edge.B, point));
            }
        }

        /// <summary>
        /// FR : Ajoute <paramref name="edge"/> au bord du trou s'il n'est partagé par aucun autre mauvais triangle.
        /// <para>EN : Adds <paramref name="edge"/> to the hole boundary if no other bad triangle shares it.</para>
        /// </summary>
        private static void AddBoundaryEdge(List<Edge> polygon, List<Triangle> badTriangles, Triangle owner, Edge edge)
        {
            foreach (Triangle other in badTriangles)
            {
                if (other != owner && other.HasEdge(edge))
                {
                    return;
                }
            }

            polygon.Add(edge);
        }

        /// <summary>
        /// FR : Crée un triangle assez grand pour contenir tous les points.
        /// <para>EN : Creates a triangle large enough to contain every point.</para>
        /// </summary>
        private static Triangle CreateSuperTriangle(IEnumerable<Vector2> points)
        {
            float minX = float.MaxValue, maxX = float.MinValue;
            float minY = float.MaxValue, maxY = float.MinValue;

            foreach (Vector2 point in points)
            {
                minX = Mathf.Min(minX, point.x);
                maxX = Mathf.Max(maxX, point.x);
                minY = Mathf.Min(minY, point.y);
                maxY = Mathf.Max(maxY, point.y);
            }

            float delta = Mathf.Max(maxX - minX, maxY - minY, 1f);
            float midX = (minX + maxX) * 0.5f;
            float midY = (minY + maxY) * 0.5f;

            var bottomLeft = new Vector2(midX - SuperTriangleMargin * delta, midY - delta);
            var bottomRight = new Vector2(midX + SuperTriangleMargin * delta, midY - delta);
            var top = new Vector2(midX, midY + SuperTriangleMargin * delta);

            return new Triangle(bottomLeft, bottomRight, top);
        }

        /// <summary>
        /// FR : Crée un triangle en remettant ses sommets dans le sens antihoraire si besoin.
        /// <para>EN : Creates a triangle, reordering its vertices counter-clockwise if needed.</para>
        /// </summary>
        private static Triangle CreateCounterClockwise(Vector2 a, Vector2 b, Vector2 c)
        {
            float cross = (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
            return cross >= 0f ? new Triangle(a, b, c) : new Triangle(a, c, b);
        }

        /// <summary>
        /// FR : Relie chaque salle à toutes les autres (utilisé quand la triangulation ne relie pas toutes les salles).
        /// <para>EN : Connects every room to every other one (used when the triangulation does not connect every room).</para>
        /// </summary>
        private static void ConnectAllPairs(Dictionary<Room, List<Room>> graph, IReadOnlyList<Room> rooms)
        {
            for (int i = 0; i < rooms.Count; i++)
            {
                for (int j = i + 1; j < rooms.Count; j++)
                {
                    AddConnection(graph, rooms[i], rooms[j]);
                }
            }
        }

        /// <summary>
        /// FR : Ajoute un lien dans les deux sens entre deux salles, sans doublon.
        /// <para>EN : Adds a two-way link between two rooms, without duplicates.</para>
        /// </summary>
        private static void AddConnection(Dictionary<Room, List<Room>> graph, Room roomA, Room roomB)
        {
            if (!graph[roomA].Contains(roomB))
            {
                graph[roomA].Add(roomB);
            }

            if (!graph[roomB].Contains(roomA))
            {
                graph[roomB].Add(roomA);
            }
        }
    }
}
