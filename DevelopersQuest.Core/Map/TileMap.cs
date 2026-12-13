namespace DevelopersQuest.Core.Map
{
    public class TileMap
    {
        private readonly Tile[,] _tiles;

        public int Width { get; }
        public int Height { get; }

        public TileMap(int width, int height)
        {
            Width = width;
            Height = height;
            _tiles = new Tile[width, height];
        }

        public bool InBounds(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;

        public Tile this[int x, int y]
        {
            get => _tiles[x, y];
            set => _tiles[x, y] = value;
        }

        /// <summary>Fixed test map: grass, a dirt road, a pond, and scattered trees and rocks.</summary>
        public static TileMap CreateTest()
        {
            var map = new TileMap(40, 40);
            var rng = new Random(42);

            for (int y = 0; y < map.Height; y++)
            {
                for (int x = 0; x < map.Width; x++)
                {
                    var terrain = TerrainType.Grass;

                    if (y == 20 || x == 20) terrain = TerrainType.Dirt;

                    int dx = x - 28, dy = y - 12;
                    if (dx * dx + dy * dy < 16) terrain = TerrainType.Water;

                    var prop = PropType.None;

                    if (terrain == TerrainType.Grass && rng.NextDouble() < 0.12)
                        prop = rng.NextDouble() < 0.7 ? PropType.Tree : PropType.Rock;

                    map[x, y] = new Tile(terrain, prop);
                }
            }

            return map;
        }
    }
}
