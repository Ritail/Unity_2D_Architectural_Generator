using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

namespace Unity2DArchitecturalGenerator
{
    /// <summary>
    /// FR : Découpe binaire (BSP) de la salle initiale puis suppression aléatoire d'une partie des salles.
    /// <para>EN : Binary space partitioning (BSP) of the initial room, then random removal of part of the rooms.</para>
    /// </summary>
    public class RoomGenerator
    {
        private const int MinRoomSize = 2;

        /// <summary>
        /// FR : Génère la liste des salles : découpe <paramref name="splitDepth"/> fois la plus grande salle,
        /// supprime une partie des salles puis leur donne une couleur.
        /// Les pourcentages sont des plages [min, max[ entre 0 et 100.
        /// <para>EN : Generates the list of rooms: splits the biggest room <paramref name="splitDepth"/> times,
        /// removes part of the rooms, then gives them a color.
        /// Percentages are [min, max) ranges between 0 and 100.</para>
        /// </summary>
        public List<Room> Generate(Room initialRoom, int splitDepth, Vector2Int splitPercentage,
            Vector2Int removeRoomPercentage, Random random)
        {
            var rooms = new List<Room> { initialRoom };
            bool isHorizontal = true;

            for (int i = 0; i < splitDepth; i++)
            {
                SplitBiggestRoom(rooms, isHorizontal, splitPercentage, random);
                isHorizontal = !isHorizontal;
            }

            RemoveRandomRooms(rooms, removeRoomPercentage, random);
            AssignRandomColors(rooms, random);

            return rooms;
        }

        /// <summary>
        /// FR : Coupe la plus grande salle en deux. Si la découpe donne une moitié trop petite,
        /// la salle est conservée telle quelle.
        /// <para>EN : Splits the biggest room in two. If the split produces a half that is too small,
        /// the room is kept as is.</para>
        /// </summary>
        private static void SplitBiggestRoom(List<Room> rooms, bool isHorizontal, Vector2Int splitPercentage, Random random)
        {
            int biggestIndex = 0;
            for (int i = 1; i < rooms.Count; i++)
            {
                if (rooms[i].Area > rooms[biggestIndex].Area)
                {
                    biggestIndex = i;
                }
            }

            float ratio = NextPercentage(splitPercentage, random);

            if (rooms[biggestIndex].TrySplit(isHorizontal, ratio, MinRoomSize, out Room first, out Room second))
            {
                rooms.RemoveAt(biggestIndex);
                rooms.Add(first);
                rooms.Add(second);
            }
        }

        /// <summary>
        /// FR : Supprime au hasard un pourcentage des salles, puis affiche le nombre de salles restantes dans la console.
        /// <para>EN : Randomly removes a percentage of the rooms, then logs the remaining room count to the console.</para>
        /// </summary>
        private static void RemoveRandomRooms(List<Room> rooms, Vector2Int removeRoomPercentage, Random random)
        {
            int roomCountBefore = rooms.Count;
            float percentage = NextPercentage(removeRoomPercentage, random);
            int removeCount = Mathf.Clamp((int)(rooms.Count * percentage), 0, rooms.Count);

            for (int i = 0; i < removeCount; i++)
            {
                rooms.RemoveAt(random.Next(0, rooms.Count));
            }

            Debug.Log($"[RoomGenerator] Rooms: {roomCountBefore} -> {rooms.Count} after removal.");
        }

        /// <summary>
        /// FR : Donne une couleur aléatoire (issue du seed) à chaque salle.
        /// <para>EN : Gives each room a random color (driven by the seed).</para>
        /// </summary>
        private static void AssignRandomColors(List<Room> rooms, Random random)
        {
            for (int i = 0; i < rooms.Count; i++)
            {
                var color = new Color(random.Next(0, 10) / 10f, random.Next(0, 10) / 10f, random.Next(0, 10) / 10f);
                rooms[i] = rooms[i].WithColor(color);
            }
        }

        /// <summary>
        /// FR : Tire un pourcentage dans la plage donnée et le renvoie entre 0 et 1.
        /// La plage est remise dans l'ordre et bornée à [0, 100] pour ne jamais lever d'exception.
        /// <para>EN : Picks a percentage in the given range and returns it between 0 and 1.
        /// The range is reordered and clamped to [0, 100] so it never throws.</para>
        /// </summary>
        private static float NextPercentage(Vector2Int range, Random random)
        {
            int min = Mathf.Clamp(Mathf.Min(range.x, range.y), 0, 100);
            int max = Mathf.Clamp(Mathf.Max(range.x, range.y), 0, 100);
            return random.Next(min, max) / 100f;
        }
    }
}
