using System.Collections.Generic;
using UnityEngine;

namespace Unity2DArchitecturalGenerator
{
    /// <summary>
    /// FR : Arbre couvrant minimal (Kruskal) sur le graphe des salles,
    /// avec la distance entre centres comme poids.
    /// <para>EN : Minimum spanning tree (Kruskal) over the room graph,
    /// weighted by the distance between room centers.</para>
    /// </summary>
    public class Kruskal
    {
        /// <summary>
        /// FR : Lien pondéré entre deux salles.
        /// <para>EN : Weighted link between two rooms.</para>
        /// </summary>
        private readonly struct RoomLink
        {
            public readonly Room First;
            public readonly Room Second;
            public readonly float Length;

            public RoomLink(Room first, Room second)
            {
                First = first;
                Second = second;
                Length = Vector2.Distance(first.Center, second.Center);
            }
        }

        // Union-Find : chaque salle pointe vers son parent, la racine représente le groupe.
        // Union-Find: each room points to its parent, the root represents the group.
        private readonly Dictionary<Room, Room> _parents = new Dictionary<Room, Room>();

        /// <summary>
        /// FR : Renvoie l'arbre couvrant minimal du graphe : chaque salle reste reliée aux autres
        /// avec la plus petite distance totale possible, sans boucle.
        /// <para>EN : Returns the graph's minimum spanning tree: every room stays connected to the others
        /// with the smallest possible total distance, without loops.</para>
        /// </summary>
        public Dictionary<Room, List<Room>> ComputeMinimumSpanningTree(Dictionary<Room, List<Room>> roomGraph)
        {
            _parents.Clear();

            var spanningTree = new Dictionary<Room, List<Room>>();
            var links = new List<RoomLink>();
            var visitedEdges = new HashSet<Edge>();

            foreach (KeyValuePair<Room, List<Room>> pair in roomGraph)
            {
                _parents[pair.Key] = pair.Key;
                spanningTree[pair.Key] = new List<Room>();

                foreach (Room neighbor in pair.Value)
                {
                    if (visitedEdges.Add(new Edge(pair.Key.Center, neighbor.Center)))
                    {
                        links.Add(new RoomLink(pair.Key, neighbor));
                    }
                }
            }

            links.Sort((first, second) => first.Length.CompareTo(second.Length));

            foreach (RoomLink link in links)
            {
                if (Union(link.First, link.Second))
                {
                    spanningTree[link.First].Add(link.Second);
                    spanningTree[link.Second].Add(link.First);
                }
            }

            return spanningTree;
        }

        /// <summary>
        /// FR : Renvoie la racine du groupe de <paramref name="room"/> (avec compression de chemin).
        /// <para>EN : Returns the root of <paramref name="room"/>'s group (with path compression).</para>
        /// </summary>
        private Room Find(Room room)
        {
            Room root = room;
            while (!_parents[root].Equals(root))
            {
                root = _parents[root];
            }

            while (!room.Equals(root))
            {
                Room next = _parents[room];
                _parents[room] = root;
                room = next;
            }

            return root;
        }

        /// <summary>
        /// FR : Fusionne les deux groupes. Renvoie false s'ils étaient déjà reliés.
        /// <para>EN : Merges both groups. Returns false if they were already connected.</para>
        /// </summary>
        private bool Union(Room first, Room second)
        {
            Room firstRoot = Find(first);
            Room secondRoot = Find(second);

            if (firstRoot.Equals(secondRoot))
            {
                return false;
            }

            _parents[firstRoot] = secondRoot;
            return true;
        }
    }
}
