namespace Unity2DArchitecturalGenerator
{
    /// <summary>
    /// FR : Contenu d'une case de la grille de génération.
    /// <para>EN : Content of a cell in the generation grid.</para>
    /// </summary>
    public enum CellType
    {
        /// <summary>
        /// FR : Case vide (hors salle et hors couloir).
        /// <para>EN : Empty cell (neither room nor corridor).</para>
        /// </summary>
        Empty = 0,

        /// <summary>
        /// FR : Case de couloir.
        /// <para>EN : Corridor cell.</para>
        /// </summary>
        Corridor = 1,

        /// <summary>
        /// FR : Case de salle.
        /// <para>EN : Room cell.</para>
        /// </summary>
        Room = 2,

        /// <summary>
        /// FR : Porte entre deux salles collées.
        /// <para>EN : Door between two adjacent rooms.</para>
        /// </summary>
        Door = 3,

        /// <summary>
        /// FR : Mur (uniquement dans la grille agrandie des murs).
        /// <para>EN : Wall (only in the scaled wall grid).</para>
        /// </summary>
        Wall = 4
    }
}
