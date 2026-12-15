using System;
using UnityEngine;

namespace Unity2DArchitecturalGenerator
{
    /// <summary>
    /// FR : Salle rectangulaire sur la grille. Immuable une fois créée, elle sert de clé
    /// dans les graphes de salles (Delaunay, Kruskal).
    /// <para>EN : Rectangular room on the grid. Immutable once created, it is used as a key
    /// in the room graphs (Delaunay, Kruskal).</para>
    /// </summary>
    [Serializable]
    public struct Room : IEquatable<Room>
    {
        [SerializeField] private Vector2Int _position;
        [SerializeField] private Vector2Int _size;
        [SerializeField] private Color _color;

        /// <summary>
        /// FR : Coin inférieur gauche de la salle, en cases.
        /// <para>EN : Bottom-left corner of the room, in cells.</para>
        /// </summary>
        public Vector2Int Position => _position;

        /// <summary>
        /// FR : Largeur et hauteur de la salle, en cases.
        /// <para>EN : Width and height of the room, in cells.</para>
        /// </summary>
        public Vector2Int Size => _size;

        /// <summary>
        /// FR : Couleur d'affichage de la salle.
        /// <para>EN : Display color of the room.</para>
        /// </summary>
        public Color Color => _color;

        /// <summary>
        /// FR : Case centrale de la salle, arrondie vers le bas et la gauche.
        /// <para>EN : Center cell of the room, rounded down and to the left.</para>
        /// </summary>
        public Vector2Int Center => _position + _size / 2;

        /// <summary>
        /// FR : Nombre de cases occupées par la salle.
        /// <para>EN : Number of cells occupied by the room.</para>
        /// </summary>
        public int Area => _size.x * _size.y;

        /// <summary>
        /// FR : Plus petite coordonnée X occupée par la salle.
        /// <para>EN : Smallest X coordinate occupied by the room.</para>
        /// </summary>
        public int MinX => _position.x;

        /// <summary>
        /// FR : Plus grande coordonnée X occupée par la salle (incluse).
        /// <para>EN : Largest X coordinate occupied by the room (inclusive).</para>
        /// </summary>
        public int MaxX => _position.x + _size.x - 1;

        /// <summary>
        /// FR : Plus petite coordonnée Y occupée par la salle.
        /// <para>EN : Smallest Y coordinate occupied by the room.</para>
        /// </summary>
        public int MinY => _position.y;

        /// <summary>
        /// FR : Plus grande coordonnée Y occupée par la salle (incluse).
        /// <para>EN : Largest Y coordinate occupied by the room (inclusive).</para>
        /// </summary>
        public int MaxY => _position.y + _size.y - 1;

        /// <summary>
        /// FR : Crée une salle à partir de sa position, de sa taille et de sa couleur.
        /// <para>EN : Creates a room from its position, size and color.</para>
        /// </summary>
        public Room(Vector2Int position, Vector2Int size, Color color)
        {
            _position = position;
            _size = size;
            _color = color;
        }

        /// <summary>
        /// FR : Coupe la salle en deux selon <paramref name="ratio"/> (entre 0 et 1) :
        /// horizontalement (le long de Y) ou verticalement (le long de X).
        /// Renvoie false si l'une des deux moitiés mesure moins de <paramref name="minSize"/> cases
        /// sur l'axe de coupe ; les moitiés sont tout de même renseignées.
        /// <para>EN : Splits the room in two according to <paramref name="ratio"/> (between 0 and 1):
        /// horizontally (along Y) or vertically (along X).
        /// Returns false if either half is shorter than <paramref name="minSize"/> cells
        /// along the split axis; both halves are still filled in.</para>
        /// </summary>
        public bool TrySplit(bool horizontal, float ratio, int minSize, out Room first, out Room second)
        {
            Vector2Int axis = horizontal ? Vector2Int.up : Vector2Int.right;
            int length = horizontal ? _size.y : _size.x;
            int firstLength = (int)(length * ratio);
            int secondLength = length - firstLength;

            first = new Room(_position, _size - axis * secondLength, _color);
            second = new Room(_position + axis * firstLength, _size - axis * firstLength, _color);

            return firstLength >= minSize && secondLength >= minSize;
        }

        /// <summary>
        /// FR : Renvoie une copie de la salle avec une autre couleur.
        /// <para>EN : Returns a copy of the room with a different color.</para>
        /// </summary>
        public Room WithColor(Color color) => new Room(_position, _size, color);

        /// <summary>
        /// FR : Deux salles sont égales si elles ont la même position et la même taille ; la couleur est ignorée.
        /// <para>EN : Two rooms are equal if they have the same position and size; the color is ignored.</para>
        /// </summary>
        public bool Equals(Room other) => _position.Equals(other._position) && _size.Equals(other._size);

        public override bool Equals(object obj) => obj is Room other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(_position, _size);

        public override string ToString() => $"Room(Position: {_position}, Size: {_size})";
    }
}
