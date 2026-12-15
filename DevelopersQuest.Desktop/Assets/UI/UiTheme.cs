
using System.Numerics;
using DevelopersQuest.Core.Items;
using Raylib_cs;

namespace DevelopersQuest.Desktop.UI
{
    /// <summary>Which of the two theme fonts to draw with.</summary>
    public enum TextStyle { Title, Body }

    /// <summary>
    /// The manuscript look in one place: fonts, parchment texture and ink colours,
    /// plus helpers to draw/measure text and draw panels.
    /// Widgets draw through this instead of calling Raylib's text/rectangle functions,
    /// so changing the look means changing this one class.
    /// </summary>
    public sealed class UiTheme : IDisposable
    {
        // --- Asset paths: change these to match your files ---------------------
        private const string TitleFontPath = "Assets/Fonts/Cinzel-VariableFont_wght.ttf";
        private const string BodyFontPath = "Assets/Fonts/IMFellEnglish-Regular.ttf";
        private const string ParchmentPath = "Assets/UI/parchment.png";


        // Fonts are loaded big and smoothed, because the UI camera scales them up/down.
        private const int FontLoadSize = 96;

        // Width (in texture pixels) of the parchment's border/corner area for nine-slice drawing.
        // Tune this to your image: corners inside this border never stretch.
        private const int ParchmentBorder = 64;

        // --- Ink colours ---------------------------------------------------------
        public Color Ink { get; } = new(45, 32, 22, 255);           // iron-gall brown: normal text
        public Color InkFaded { get; } = new(72, 56, 40, 255);
        public Color Rubric { get; } = new(150, 30, 25, 255);       // scribe's red: titles, hover
        public Color GoldLeaf { get; } = new(190, 150, 60, 255);    // ornaments, legendary later
        public Color HoverBand { get; } = new(45, 32, 22, 28);      // faint ink wash under a hovered row
        public Color SelectionBand { get; } = new(150, 30, 25, 45); // faint red wash under the selected row

        // Rarity inks - colour is reserved for rarity, so every screen uses these via ForRarity().
        private readonly Color _uncommonInk = new(40, 110, 70, 255);    // verdigris green
        private readonly Color _rareInk = new(35, 70, 150, 255);        // lapis blue
        private readonly Color _epicInk = new(170, 125, 30, 255);       // gold leaf (darker, to read on parchment)
        private readonly Color _legendaryInk = new(110, 35, 95, 255);   // Tyrian purple 

        private readonly Color _parchmentFallback = new(226, 208, 170, 255);
        private readonly Color _parchmentEdgeFallback = new(120, 90, 55, 255);

        // --- Loaded resources -------------------------------------------------------
        private readonly Font _titleFont;
        private readonly Font _bodyFont;
        private readonly bool _titleFontLoaded;
        private readonly bool _bodyFontLoaded;
        private readonly Texture2D _parchment;
        private readonly bool _parchmentLoaded;
        private bool _disposed;

        // Private: use UiTheme.Load(), which makes it obvious this needs the window to exist.
        private UiTheme(Font titleFont, bool titleLoaded, Font bodyFont, bool bodyLoaded, Texture2D parchment, bool parchmentLoaded)
        {
            _titleFont = titleFont;
            _titleFontLoaded = titleLoaded;
            _bodyFont = bodyFont;
            _bodyFontLoaded = bodyLoaded;
            _parchment = parchment;
            _parchmentLoaded = parchmentLoaded;
        }

        /// <summary>Loads fonts and textures. Call only after the window exists (e.g. in a layer's Load()).</summary>
        public static UiTheme Load()
        {
            var (titleFont, titleLoaded) = LoadFontOrDefault(TitleFontPath);
            var (bodyFont, bodyLoaded) = LoadFontOrDefault(BodyFontPath);

            Texture2D parchment = default;
            bool parchmentLoaded = File.Exists(ParchmentPath);
            if (parchmentLoaded)
            {
                parchment = Raylib.LoadTexture(ParchmentPath);
                Raylib.SetTextureFilter(parchment, TextureFilter.Bilinear);
            }
            else
            {
                Console.WriteLine($"No parchment at '{ParchmentPath}' - drawing plain panels.");
            }

            return new UiTheme(titleFont, titleLoaded, bodyFont, bodyLoaded, parchment, parchmentLoaded);
        }

        // --- Text helpers ------------------------------------------------------------

        public void DrawText(string text, Vector2 position, float size, Color color, TextStyle style = TextStyle.Body)
        {
            Raylib.DrawTextEx(FontFor(style), text, position, size, Spacing(size), color);
        }

        public Vector2 MeasureText(string text, float size, TextStyle style = TextStyle.Body)
        {
            return Raylib.MeasureTextEx(FontFor(style), text, size, Spacing(size));
        }

        /// <summary>Draws text horizontally centred on centreX, with its top at y.</summary>
        public void DrawTextCentred(string text, float centreX, float y, float size, Color color, TextStyle style = TextStyle.Body)
        {
            float width = MeasureText(text, size, style).X;
            DrawText(text, new Vector2(centreX - width / 2f, y), size, color, style);
        }

        /// <summary>
        /// Draws text inside an area, wrapping onto new lines at word boundaries.
        /// Lines that would fall below the area are not drawn.
        /// </summary>
        public void DrawTextWrapped(string text, Rectangle area, float size, Color color, TextStyle style = TextStyle.Body)
        {
            float lineHeight = size * 1.2f;
            float y = area.Y;
            string line = "";

            foreach (var word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                string candidate = line.Length == 0 ? word : $"{line} {word}";

                if (line.Length > 0 && MeasureText(candidate, size, style).X > area.Width)
                {
                    if (y + lineHeight > area.Y + area.Height) return;
                    DrawText(line, new Vector2(area.X, y), size, color, style);
                    y += lineHeight;
                    line = word;
                }
                else
                {
                    line = candidate;
                }
            }

            if (line.Length > 0 && y + lineHeight <= area.Y + area.Height)
                DrawText(line, new Vector2(area.X, y), size, color, style);
        }

        /// <summary>The ink colour for an item rarity.</summary>
        public Color ForRarity(Rarity rarity) => rarity switch
        {
            Rarity.Common => Ink,
            Rarity.Uncommon => _uncommonInk,
            Rarity.Rare => _rareInk,
            Rarity.Epic => _epicInk,
            Rarity.Legendary => _legendaryInk,
            _ => Ink
        };

        // --- Panel helper -------------------------------------------------------------

        /// <summary>Draws a parchment panel filling the rectangle (nine-slice, so corners never stretch).</summary>
        public void DrawPanel(Rectangle bounds)
        {
            if (_parchmentLoaded)
            {
                var nineSlice = new NPatchInfo
                {
                    Source = new Rectangle(0, 0, _parchment.Width, _parchment.Height),
                    Left = ParchmentBorder,
                    Top = ParchmentBorder,
                    Right = ParchmentBorder,
                    Bottom = ParchmentBorder,
                    Layout = NPatchLayout.NinePatch
                };
                Raylib.DrawTextureNPatch(_parchment, nineSlice, bounds, Vector2.Zero, 0f, Color.White);
            }
            else
            {
                // Fallback until there's a parchment image: plain sheet with an ink border.
                Raylib.DrawRectangleRec(bounds, _parchmentFallback);
                Raylib.DrawRectangleLinesEx(bounds, 3f, _parchmentEdgeFallback);
            }
        }

        // --- Cleanup ------------------------------------------------------------------

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            // Only unload what we loaded ourselves - never Raylib's built-in default font.
            if (_titleFontLoaded) Raylib.UnloadFont(_titleFont);
            if (_bodyFontLoaded) Raylib.UnloadFont(_bodyFont);
            if (_parchmentLoaded) Raylib.UnloadTexture(_parchment);
        }

        // --- Private helpers ------------------------------------------------------------

        private Font FontFor(TextStyle style) => style == TextStyle.Title ? _titleFont : _bodyFont;

        // A little letter spacing scaled with size reads better than none.
        private static float Spacing(float size) => size * 0.02f;

        private static (Font Font, bool Loaded) LoadFontOrDefault(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine($"Font not found at '{path}' - using Raylib's default font.");
                return (Raylib.GetFontDefault(), false);
            }

            // Characters 32-255: normal English text plus accents and symbols like » and «.
            int[] codepoints = Enumerable.Range(32, 224).ToArray();

            Font font = Raylib.LoadFontEx(path, FontLoadSize, codepoints, codepoints.Length);
            Raylib.GenTextureMipmaps(ref font.Texture);                          // smaller copies for small text
            Raylib.SetTextureFilter(font.Texture, TextureFilter.Trilinear);      // blends between them = crisp at any scale
            return (font, true);
        }
    }
}
