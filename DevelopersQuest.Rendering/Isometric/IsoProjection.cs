using System;
using System.Collections.Generic;
using System.Text;

namespace DevelopersQuest.Rendering.Isometric
{
    /// <summary>Grid to screen-cell maths for a 2:1 diamond tile. Knows nothing about the world or the view angle.</summary>
    public static class IsoProjection
    {
        public const int TileWidth = 16;   // cells
        public const int TileHeight = 4;   // cells (8 pixels with half-blocks, so the diamond is 2:1)

        /// <summary>Screen offset of a tile's top-centre cell, relative to grid (0,0).</summary>
        public static (int X, int Y) GridToScreen(int gridX, int gridY) =>
            ((gridX - gridY) * TileWidth / 2, (gridX + gridY) * TileHeight / 2);
    }
}
