using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using Random = System.Random;

namespace Unity2DArchitecturalGenerator
{
    /// <summary>
    /// FR : Pilote la génération du donjon : BSP -> suppression de salles -> Delaunay -> Kruskal -> couloirs -> murs.
    /// La génération est lancée au Start ou depuis le menu contextuel, et ne dépend que du seed.
    /// Les catégories "Display" et "Debug" ne modifient que l'affichage, pas le donjon généré.
    /// <para>EN : Drives the dungeon generation: BSP -> room removal -> Delaunay -> Kruskal -> corridors -> walls.
    /// Generation runs on Start or from the context menu, and only depends on the seed.
    /// The "Display" and "Debug" categories only change what is drawn, not the generated dungeon.</para>
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Architectural Generator/Dungeon Generator (GameManager)")]
    public class GameManager : MonoBehaviour
    {
        // FR : Ne jamais renommer les champs sérialisés : leurs valeurs sont enregistrées dans les scènes.
        //      L'ordre, les titres et les tooltips peuvent être modifiés librement.
        // EN : Never rename serialized fields: their values are saved in scenes.
        //      Order, headers and tooltips can be freely edited.

        #region 1. Generation (red)

        [Space(8)]
        [Header("<size=16><color=#E0533C>===== 1. GENERATION =====</color></size>")]

        [Header("<size=12><color=#F08A78>----- Seed -----</color></size>")]
        [Tooltip("Random seed: the same seed always produces the same dungeon.")]
        [SerializeField] private int _seed;

        [Header("<size=12><color=#F08A78>----- Starting Area -----</color></size>")]
        [Tooltip("Starting rectangle that gets split into rooms (position and size in cells).")]
        [SerializeField] private Room _initialRoom;

        [Header("<size=12><color=#F08A78>----- Room Splitting (BSP) -----</color></size>")]
        [Tooltip("Number of splits: the higher the value, the more (and smaller) rooms.")]
        [SerializeField, Min(0)] private int _splitDepth;
        [Tooltip("Where each cut happens, in % of the room (min, max). 50 = cut in the middle.")]
        [SerializeField] private Vector2Int _splitPercentage = new Vector2Int(30, 70);

        [Header("<size=12><color=#F08A78>----- Room Removal -----</color></size>")]
        [Tooltip("Percentage of rooms removed after splitting (min, max), between 0 and 100.")]
        [SerializeField] private Vector2Int _removeRoomPercentage = new Vector2Int(20, 60);

        #endregion

        #region 2. Rendering (green)

        [Space(12)]
        [Header("<size=16><color=#2EB872>===== 2. RENDERING (TILEMAPS) =====</color></size>")]

        [Header("<size=12><color=#7FD9A8>----- Rooms & Corridors -----</color></size>")]
        [Tooltip("Tilemap where rooms, corridors and doors are drawn.")]
        [SerializeField] private Tilemap _roomAndCorridorTilemap;
        [Tooltip("Tile used for rooms, corridors and doors (tinted by the script).")]
        [SerializeField] private TileBase _roomAndCorridorTile;

        [Header("<size=12><color=#7FD9A8>----- Walls -----</color></size>")]
        [Tooltip("Wall Tilemap. It must be on a different Grid than the room Tilemap.")]
        [SerializeField] private Tilemap _wallTilemap;
        [Tooltip("Tile used for walls.")]
        [SerializeField] private TileBase _wallTile;
        [Tooltip("Wall thinness: one room cell = N x N wall cells. Higher = thinner walls.")]
        [SerializeField, Min(2)] private int _wallScale = 3;

        #endregion

        #region 3. Display (blue)

        [Space(12)]
        [Header("<size=16><color=#3A9AD9>===== 3. DISPLAY =====</color></size>")]

        [Header("<size=12><color=#8CC4EA>----- Visibility -----</color></size>")]
        [Tooltip("Shows corridors and doors.")]
        [SerializeField] private bool _showCorridors = true;
        [Tooltip("Shows walls.")]
        [SerializeField] private bool _showWalls = true;

        [Header("<size=12><color=#8CC4EA>----- Colors -----</color></size>")]
        [Tooltip("Corridor color.")]
        [SerializeField] private Color _corridorColor = Color.black;
        [Tooltip("Color of the doors between two adjacent rooms.")]
        [SerializeField] private Color _doorColor = Color.white;
        [Tooltip("Wall color.")]
        [SerializeField] private Color _wallColor = new Color(0.37f, 0f, 0f, 1f);

        #endregion

        #region 4. Debug (purple)

        [Space(12)]
        [Header("<size=16><color=#A35BD9>===== 4. DEBUG (GIZMOS) =====</color></size>")]

        [Header("<size=12><color=#C9A2EA>----- Triangulation (all possible links) -----</color></size>")]
        [Tooltip("Shows the Delaunay triangulation between room centers.")]
        [SerializeField] private bool _showTriangulation;
        [Tooltip("Triangulation line color.")]
        [SerializeField] private Color _triangulationColor = Color.green;

        [Header("<size=12><color=#C9A2EA>----- Spanning Tree (kept links) -----</color></size>")]
        [Tooltip("Shows the links actually used for corridors and doors (Kruskal).")]
        [SerializeField] private bool _showSpanningTree;
        [Tooltip("Spanning tree line color.")]
        [SerializeField] private Color _spanningTreeColor = Color.magenta;

        [Header("<size=12><color=#C9A2EA>----- Room Centers -----</color></size>")]
        [Tooltip("Shows a sphere at the center of each room.")]
        [SerializeField] private bool _showRoomCenters;
        [Tooltip("Radius of the room center spheres, in world units.")]
        [SerializeField, Min(0f)] private float _roomCenterSize = 0.5f;
        [Tooltip("Room center sphere color.")]
        [SerializeField] private Color _roomCenterColor = Color.black;

        [Header("<size=12><color=#C9A2EA>----- Result (read only) -----</color></size>")]
        [Tooltip("Generated rooms. Do not edit: the list is rewritten on every generation.")]
        [SerializeField] private List<Room> _rooms = new List<Room>();

        #endregion

        private readonly RoomGenerator _roomGenerator = new RoomGenerator();
        private readonly DelaunayTriangulation _delaunayTriangulation = new DelaunayTriangulation();
        private readonly Kruskal _kruskal = new Kruskal();
        private readonly CorridorGenerator _corridorGenerator = new CorridorGenerator();
        private readonly WallGenerator _wallGenerator = new WallGenerator();

        private Dictionary<Room, List<Room>> _roomGraph = new Dictionary<Room, List<Room>>();
        private Dictionary<Room, List<Room>> _spanningTree = new Dictionary<Room, List<Room>>();
        private CellType[,] _roomGrid;
        private CellType[,] _wallGrid;
        private bool _isDisplayDirty;

        #region Unity Messages

        private void Start()
        {
            Generate();
        }

        private void Update()
        {
            if (_isDisplayDirty)
            {
                RefreshDisplay();
            }
        }

        private void OnValidate()
        {
            SanitizeSettings();

            // Les Tilemaps ne doivent pas être modifiées dans OnValidate : on redessine plus tard.
            // Tilemaps must not be modified in OnValidate: redraw later.
            _isDisplayDirty = true;

#if UNITY_EDITOR
            // Hors Play Mode, Update() n'est pas appelé : on redessine juste après la validation.
            // Outside Play Mode, Update() is not called: redraw right after validation.
            if (!Application.isPlaying)
            {
                UnityEditor.EditorApplication.delayCall += RefreshDisplayIfDirty;
            }
#endif
        }

        #endregion

        #region Generation

        /// <summary>
        /// FR : Lance toute la génération à partir du seed, puis l'affiche.
        /// <para>EN : Runs the whole generation from the seed, then displays it.</para>
        /// </summary>
        [ContextMenu("Generate")]
        public void Generate()
        {
            if (!HasValidReferences())
            {
                return;
            }

            var random = new Random(_seed);

            _rooms = _roomGenerator.Generate(_initialRoom, _splitDepth, _splitPercentage, _removeRoomPercentage, random);
            _roomGraph = _delaunayTriangulation.Triangulate(_rooms);
            _spanningTree = _kruskal.ComputeMinimumSpanningTree(_roomGraph);

            _roomGrid = CreateRoomGrid();
            _corridorGenerator.Generate(_roomGrid, _spanningTree, random);
            _wallGrid = _wallGenerator.Generate(_roomGrid, _rooms, _wallScale);

            SyncWallGridCellSize();
            RefreshDisplay();
        }

        /// <summary>
        /// FR : Vide les Tilemaps et efface le résultat de la dernière génération.
        /// <para>EN : Clears the Tilemaps and discards the result of the last generation.</para>
        /// </summary>
        [ContextMenu("Clear")]
        public void Clear()
        {
            ClearTilemaps();

            _rooms.Clear();
            _roomGraph = new Dictionary<Room, List<Room>>();
            _spanningTree = new Dictionary<Room, List<Room>>();
            _roomGrid = null;
            _wallGrid = null;
            _isDisplayDirty = false;
        }

        /// <summary>
        /// FR : Ramène les réglages de l'inspecteur à des valeurs valides.
        /// <para>EN : Brings the inspector settings back to valid values.</para>
        /// </summary>
        private void SanitizeSettings()
        {
            Vector2Int position = Vector2Int.Max(_initialRoom.Position, Vector2Int.zero);
            Vector2Int size = Vector2Int.Max(_initialRoom.Size, Vector2Int.one);
            if (position != _initialRoom.Position || size != _initialRoom.Size)
            {
                _initialRoom = new Room(position, size, _initialRoom.Color);
            }

            _splitPercentage = SanitizePercentageRange(_splitPercentage);
            _removeRoomPercentage = SanitizePercentageRange(_removeRoomPercentage);
        }

        /// <summary>
        /// FR : Borne une plage de pourcentage à [0, 100] et remet le minimum avant le maximum.
        /// <para>EN : Clamps a percentage range to [0, 100] and puts the minimum before the maximum.</para>
        /// </summary>
        private static Vector2Int SanitizePercentageRange(Vector2Int range)
        {
            int min = Mathf.Clamp(range.x, 0, 100);
            int max = Mathf.Clamp(range.y, 0, 100);
            return new Vector2Int(Mathf.Min(min, max), Mathf.Max(min, max));
        }

        /// <summary>
        /// FR : Vérifie que les Tilemaps et les tuiles sont assignées dans l'inspecteur, sinon affiche une erreur.
        /// <para>EN : Checks that the Tilemaps and tiles are assigned in the inspector, otherwise logs an error.</para>
        /// </summary>
        private bool HasValidReferences()
        {
            if (_roomAndCorridorTilemap == null || _wallTilemap == null)
            {
                Debug.LogError("[GameManager] Assign both Tilemaps in the inspector before generating.", this);
                return false;
            }

            if (_roomAndCorridorTile == null || _wallTile == null)
            {
                Debug.LogError("[GameManager] Assign both Tiles in the inspector before generating.", this);
                return false;
            }

            return true;
        }

        /// <summary>
        /// FR : Crée la grille des salles. Elle part de l'origine (0, 0) et couvre toute la salle initiale.
        /// <para>EN : Creates the room grid. It starts at the origin (0, 0) and covers the whole initial room.</para>
        /// </summary>
        private CellType[,] CreateRoomGrid()
        {
            var grid = new CellType[_initialRoom.MaxX + 1, _initialRoom.MaxY + 1];

            foreach (Room room in _rooms)
            {
                for (int x = room.MinX; x <= room.MaxX; x++)
                {
                    for (int y = room.MinY; y <= room.MaxY; y++)
                    {
                        grid[x, y] = CellType.Room;
                    }
                }
            }

            return grid;
        }

        /// <summary>
        /// FR : Règle la taille des cases de la Grid des murs pour qu'elle soit <c>_wallScale</c> fois plus fine
        /// que celle des salles. Affiche un avertissement si les deux Tilemaps partagent la même Grid.
        /// <para>EN : Sets the wall Grid cell size so it is <c>_wallScale</c> times finer than the room Grid.
        /// Logs a warning if both Tilemaps share the same Grid.</para>
        /// </summary>
        private void SyncWallGridCellSize()
        {
            Grid roomGrid = _roomAndCorridorTilemap.GetComponentInParent<Grid>();
            Grid wallGrid = _wallTilemap.GetComponentInParent<Grid>();

            if (roomGrid == null || wallGrid == null)
            {
                return;
            }

            if (roomGrid == wallGrid)
            {
                Debug.LogWarning("[GameManager] Both Tilemaps share the same Grid: walls will not line up with rooms. " +
                                 "Put the wall Tilemap under its own Grid.", this);
                return;
            }

            wallGrid.cellSize = roomGrid.cellSize / _wallScale;
        }

        #endregion

        #region Display

        /// <summary>
        /// FR : Redessine seulement si un réglage a changé et si l'objet existe encore.
        /// <para>EN : Redraws only if a setting changed and the object still exists.</para>
        /// </summary>
        private void RefreshDisplayIfDirty()
        {
            if (this != null && _isDisplayDirty)
            {
                RefreshDisplay();
            }
        }

        /// <summary>
        /// FR : Redessine les Tilemaps à partir du dernier résultat de génération.
        /// <para>EN : Redraws the Tilemaps from the last generation result.</para>
        /// </summary>
        private void RefreshDisplay()
        {
            _isDisplayDirty = false;

            if (_roomGrid == null || _roomAndCorridorTilemap == null || _wallTilemap == null)
            {
                return;
            }

            ClearTilemaps();
            DisplayRooms();

            if (_showCorridors)
            {
                DisplayCorridorsAndDoors();
            }

            if (_showWalls)
            {
                DisplayWalls();
            }
        }

        /// <summary>
        /// FR : Vide les Tilemaps assignées.
        /// <para>EN : Clears the assigned Tilemaps.</para>
        /// </summary>
        private void ClearTilemaps()
        {
            if (_roomAndCorridorTilemap != null)
            {
                _roomAndCorridorTilemap.ClearAllTiles();
            }

            if (_wallTilemap != null)
            {
                _wallTilemap.ClearAllTiles();
            }
        }

        /// <summary>
        /// FR : Dessine les cases de chaque salle avec la couleur de la salle (les portes sont dessinées à part).
        /// <para>EN : Draws each room's cells with the room color (doors are drawn separately).</para>
        /// </summary>
        private void DisplayRooms()
        {
            foreach (Room room in _rooms)
            {
                for (int x = room.MinX; x <= room.MaxX; x++)
                {
                    for (int y = room.MinY; y <= room.MaxY; y++)
                    {
                        if (_roomGrid[x, y] == CellType.Room)
                        {
                            SetTile(_roomAndCorridorTilemap, _roomAndCorridorTile, x, y, room.Color);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// FR : Dessine les couloirs et les portes.
        /// <para>EN : Draws the corridors and the doors.</para>
        /// </summary>
        private void DisplayCorridorsAndDoors()
        {
            for (int x = 0; x < _roomGrid.GetLength(0); x++)
            {
                for (int y = 0; y < _roomGrid.GetLength(1); y++)
                {
                    switch (_roomGrid[x, y])
                    {
                        case CellType.Corridor:
                            SetTile(_roomAndCorridorTilemap, _roomAndCorridorTile, x, y, _corridorColor);
                            break;
                        case CellType.Door:
                            SetTile(_roomAndCorridorTilemap, _roomAndCorridorTile, x, y, _doorColor);
                            break;
                    }
                }
            }
        }

        /// <summary>
        /// FR : Dessine les murs. Les cases vides sont elles aussi remplies de murs.
        /// <para>EN : Draws the walls. Empty cells are filled with walls too.</para>
        /// </summary>
        private void DisplayWalls()
        {
            for (int x = 0; x < _wallGrid.GetLength(0); x++)
            {
                for (int y = 0; y < _wallGrid.GetLength(1); y++)
                {
                    if (_wallGrid[x, y] == CellType.Wall || _wallGrid[x, y] == CellType.Empty)
                    {
                        SetTile(_wallTilemap, _wallTile, x, y, _wallColor);
                    }
                }
            }
        }

        /// <summary>
        /// FR : Pose une tuile teintée sur la Tilemap.
        /// <para>EN : Places a tinted tile on the Tilemap.</para>
        /// </summary>
        private static void SetTile(Tilemap tilemap, TileBase tile, int x, int y, Color color)
        {
            var position = new Vector3Int(x, y, 0);
            tilemap.SetTile(position, tile);

            // Une tuile avec le flag LockColor ignore SetColor : on retire ce flag.
            // A tile with the LockColor flag ignores SetColor: remove that flag.
            tilemap.SetTileFlags(position, TileFlags.None);
            tilemap.SetColor(position, color);
        }

        #endregion

        #region Gizmos

        private void OnDrawGizmos()
        {
            if (_showTriangulation)
            {
                DrawGraph(_roomGraph, _triangulationColor);
            }

            if (_showSpanningTree)
            {
                DrawGraph(_spanningTree, _spanningTreeColor);
            }

            if (_showRoomCenters && _rooms != null)
            {
                Gizmos.color = _roomCenterColor;
                foreach (Room room in _rooms)
                {
                    Gizmos.DrawSphere(GetCellWorldPosition(room.Center), _roomCenterSize);
                }
            }
        }

        /// <summary>
        /// FR : Dessine les liens d'un graphe de salles, d'un centre de salle à l'autre.
        /// <para>EN : Draws the links of a room graph, from one room center to another.</para>
        /// </summary>
        private void DrawGraph(Dictionary<Room, List<Room>> graph, Color color)
        {
            if (graph == null)
            {
                return;
            }

            Gizmos.color = color;
            foreach (KeyValuePair<Room, List<Room>> pair in graph)
            {
                Vector3 start = GetCellWorldPosition(pair.Key.Center);
                foreach (Room connectedRoom in pair.Value)
                {
                    Gizmos.DrawLine(start, GetCellWorldPosition(connectedRoom.Center));
                }
            }
        }

        /// <summary>
        /// FR : Renvoie la position monde du centre d'une case de la grille des salles.
        /// <para>EN : Returns the world position of the center of a room-grid cell.</para>
        /// </summary>
        private Vector3 GetCellWorldPosition(Vector2Int cell)
        {
            return _roomAndCorridorTilemap != null
                ? _roomAndCorridorTilemap.GetCellCenterWorld((Vector3Int)cell)
                : (Vector3)(Vector2)cell;
        }

        #endregion
    }
}
