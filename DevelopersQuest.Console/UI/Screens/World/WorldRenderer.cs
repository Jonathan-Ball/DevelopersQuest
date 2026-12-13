using DevelopersQuest.Core.Map;
using DevelopersQuest.Rendering.Colors;
using DevelopersQuest.Rendering.Isometric;
using DevelopersQuest.Rendering.Terminal;
using Spectre.Console;

namespace DevelopersQuest.Console.UI.Screens.World
{
    public class WorldRenderer
    {
        // Interior of the "World" panel (2,1,156,38): everything is clipped to this.
        private const int ViewX = 3, ViewY = 2, ViewW = 154, ViewH = 36;

        private static readonly Color GrassA = new(34, 110, 48), GrassB = new(30, 100, 42);
        private static readonly Color DirtA = new(120, 90, 55), DirtB = new(110, 82, 50);
        private static readonly Color WaterA = new(30, 70, 150), WaterB = new(35, 80, 165);

        public void Render(SpectreConsoleRenderer r, TileMap map, int cameraX, int cameraY, int playerX, int playerY)
        {
            // The camera tile's centre sits in the middle of the viewport.
            int originX = ViewX + ViewW / 2;
            int originY = ViewY + ViewH / 2 - IsoProjection.TileHeight / 2;

            // Pass 1: terrain. Tiles never overlap, so order doesn't matter.
            for (int gy = 0; gy < map.Height; gy++)
            {
                for (int gx = 0; gx < map.Width; gx++)
                {
                    var (ox, oy) = IsoProjection.GridToScreen(gx - cameraX, gy - cameraY);
                    DrawDiamond(r, originX + ox, originY + oy, map[gx, gy].Terrain, (gx + gy) % 2 == 0);
                }
            }

            // Pass 2: props and the player, back to front (ascending gx + gy).
            for (int sum = 0; sum <= map.Width + map.Height - 2; sum++)
            {
                int first = Math.Max(0, sum - (map.Height - 1));
                int last = Math.Min(map.Width - 1, sum);

                for (int gx = first; gx <= last; gx++)
                {
                    int gy = sum - gx;
                    var (ox, oy) = IsoProjection.GridToScreen(gx - cameraX, gy - cameraY);
                    int sx = originX + ox, sy = originY + oy;

                    switch (map[gx, gy].Prop)
                    {
                        case PropType.Tree: DrawTree(r, sx, sy); break;
                        case PropType.Rock: DrawRock(r, sx, sy); break;
                    }

                    if (gx == playerX && gy == playerY)
                        Put(r, sx, sy + 1, "@", GameColorPalette.Highlight);   // placeholder until the baked player mesh
                }
            }
        }

        private static void DrawDiamond(SpectreConsoleRenderer r, int topCenterX, int topY, TerrainType terrain, bool alt)
        {
            Color color = terrain switch
            {
                TerrainType.Dirt => alt ? DirtA : DirtB,
                TerrainType.Water => alt ? WaterA : WaterB,
                _ => alt ? GrassA : GrassB
            };

            double halfRows = IsoProjection.TileHeight / 2.0;

            for (int row = 0; row < IsoProjection.TileHeight; row++)
            {
                double distance = Math.Abs(row + 0.5 - halfRows) / halfRows;
                int half = (int)Math.Round(IsoProjection.TileWidth / 2.0 * (1 - distance));

                Put(r, topCenterX - half, topY + row, new string(' ', half * 2), null, color);
            }
        }

        private static void DrawTree(SpectreConsoleRenderer r, int sx, int sy)
        {
            var trunk = new Color(110, 70, 35);
            var leaves = new Color(20, 150, 50);

            Put(r, sx, sy + 2, "█", trunk);
            Put(r, sx - 2, sy + 1, "▄███▄", leaves);
            Put(r, sx - 1, sy, "▄█▄", leaves);
            Put(r, sx, sy - 1, "▲", new Color(60, 200, 80));
        }

        private static void DrawRock(SpectreConsoleRenderer r, int sx, int sy)
        {
            var rock = new Color(140, 140, 145);

            Put(r, sx - 1, sy + 1, "▄▄▄", rock);
            Put(r, sx - 2, sy + 2, "█████", rock);
        }

        /// <summary>WriteAt, clipped to the viewport so nothing leaks over the panel borders.</summary>
        private static void Put(SpectreConsoleRenderer r, int x, int y, string text, Color? fg, Color? bg = null)
        {
            if (y < ViewY || y >= ViewY + ViewH) return;

            int left = Math.Max(x, ViewX);
            int right = Math.Min(x + text.Length, ViewX + ViewW);

            if (left >= right) return;

            r.WriteAt(left, y, text.Substring(left - x, right - left), fg, bg);
        }
    }
}