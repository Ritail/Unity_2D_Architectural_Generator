using System;
using UnityEngine;

namespace Unity2DArchitecturalGenerator
{
    /// <summary>
    /// FR : Segment non orienté entre deux points : (A, B) est égal à (B, A).
    /// <para>EN : Undirected segment between two points: (A, B) equals (B, A).</para>
    /// </summary>
    public readonly struct Edge : IEquatable<Edge>
    {
        public readonly Vector2 A;
        public readonly Vector2 B;

        /// <summary>
        /// FR : Longueur du segment.
        /// <para>EN : Length of the segment.</para>
        /// </summary>
        public readonly float Length;

        /// <summary>
        /// FR : Crée un segment entre <paramref name="a"/> et <paramref name="b"/>.
        /// <para>EN : Creates a segment between <paramref name="a"/> and <paramref name="b"/>.</para>
        /// </summary>
        public Edge(Vector2 a, Vector2 b)
        {
            A = a;
            B = b;
            Length = Vector2.Distance(a, b);
        }

        /// <summary>
        /// FR : Deux segments sont égaux s'ils relient les mêmes points, quel que soit le sens.
        /// <para>EN : Two segments are equal if they join the same points, whatever the direction.</para>
        /// </summary>
        public bool Equals(Edge other) => (A == other.A && B == other.B) || (A == other.B && B == other.A);

        public override bool Equals(object obj) => obj is Edge other && Equals(other);

        /// <summary>
        /// FR : XOR est symétrique : (A, B) et (B, A) donnent le même hash.
        /// <para>EN : XOR is symmetric: (A, B) and (B, A) produce the same hash.</para>
        /// </summary>
        public override int GetHashCode() => A.GetHashCode() ^ B.GetHashCode();
    }
}
