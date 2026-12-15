using UnityEngine;

namespace Unity2DArchitecturalGenerator
{
    /// <summary>
    /// FR : Triangle utilisé par la triangulation de Delaunay (Bowyer-Watson).
    /// Les sommets sont supposés dans le sens antihoraire.
    /// <para>EN : Triangle used by the Delaunay triangulation (Bowyer-Watson).
    /// Vertices are expected in counter-clockwise order.</para>
    /// </summary>
    public class Triangle
    {
        public readonly Vector2 A;
        public readonly Vector2 B;
        public readonly Vector2 C;

        /// <summary>
        /// FR : Côté reliant les sommets A et B.
        /// <para>EN : Side joining vertices A and B.</para>
        /// </summary>
        public Edge EdgeAB => new Edge(A, B);

        /// <summary>
        /// FR : Côté reliant les sommets B et C.
        /// <para>EN : Side joining vertices B and C.</para>
        /// </summary>
        public Edge EdgeBC => new Edge(B, C);

        /// <summary>
        /// FR : Côté reliant les sommets C et A.
        /// <para>EN : Side joining vertices C and A.</para>
        /// </summary>
        public Edge EdgeCA => new Edge(C, A);

        /// <summary>
        /// FR : Crée un triangle à partir de trois sommets (sens antihoraire).
        /// <para>EN : Creates a triangle from three vertices (counter-clockwise).</para>
        /// </summary>
        public Triangle(Vector2 a, Vector2 b, Vector2 c)
        {
            A = a;
            B = b;
            C = c;
        }

        /// <summary>
        /// FR : Indique si <paramref name="point"/> est strictement dans le cercle circonscrit.
        /// Calcul en double pour éviter les erreurs d'arrondi avec le super-triangle.
        /// <para>EN : Returns whether <paramref name="point"/> is strictly inside the circumcircle.
        /// Computed in double precision to avoid rounding errors with the super triangle.</para>
        /// </summary>
        public bool IsPointInsideCircumcircle(Vector2 point)
        {
            double ax = A.x - point.x, ay = A.y - point.y;
            double bx = B.x - point.x, by = B.y - point.y;
            double cx = C.x - point.x, cy = C.y - point.y;

            double determinant = (ax * ax + ay * ay) * (bx * cy - cx * by)
                                 - (bx * bx + by * by) * (ax * cy - cx * ay)
                                 + (cx * cx + cy * cy) * (ax * by - bx * ay);

            return determinant > 0d;
        }

        /// <summary>
        /// FR : Indique si <paramref name="vertex"/> est l'un des sommets du triangle.
        /// <para>EN : Returns whether <paramref name="vertex"/> is one of the triangle's vertices.</para>
        /// </summary>
        public bool ContainsVertex(Vector2 vertex) => A == vertex || B == vertex || C == vertex;

        /// <summary>
        /// FR : Indique si <paramref name="edge"/> est l'un des côtés du triangle.
        /// <para>EN : Returns whether <paramref name="edge"/> is one of the triangle's sides.</para>
        /// </summary>
        public bool HasEdge(Edge edge) => EdgeAB.Equals(edge) || EdgeBC.Equals(edge) || EdgeCA.Equals(edge);
    }
}
