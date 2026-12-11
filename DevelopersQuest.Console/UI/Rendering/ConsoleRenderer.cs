using System.Text;

namespace DevelopersQuest.Console.UI.Rendering;

public class ConsoleRenderer
{
    private readonly record struct Cell(char Char, ConsoleColor Color);

    private const int Width = ConsoleLayout.Width;
    private const int Height = ConsoleLayout.Height;

    private static readonly Cell Blank = new(' ', ConsoleTheme.Normal);

    private readonly Cell[] _back = new Cell[Width * Height];
    private readonly Cell[] _front = new Cell[Width * Height];
    private readonly StringBuilder _run = new();

    // True when the real console no longer matches _front (first frame, after a resize, etc.)
    private bool _forceFullRedraw = true;

    public bool BeginFrame()
    {
        if (!CanDraw())
        {
            _forceFullRedraw = true;   // console contents are unknown after a resize
            return false;
        }

        if (_forceFullRedraw)
        {
            System.Console.CursorVisible = false;
            System.Console.ResetColor();
            System.Console.Clear();
        }

        Array.Fill(_back, Blank);
        return true;
    }
    public bool CanDraw()
    {
        if (System.Console.IsOutputRedirected)
            return false;

        return System.Console.BufferWidth >= Width
            && System.Console.BufferHeight >= Height
            && System.Console.WindowWidth >= Width
            && System.Console.WindowHeight >= Height;
    }

    public void EndFrame()
    {
        for (int y = 0; y < Height; y++)
        {
            // Writing the very last cell of the buffer makes some terminals scroll, so skip it.
            int rowEnd = (y == Height - 1) ? Width - 1 : Width;
            int x = 0;

            while (x < rowEnd)
            {
                int index = y * Width + x;

                if (!_forceFullRedraw && _back[index] == _front[index])
                {
                    x++;
                    continue;
                }

                // Start of a changed run: gather consecutive changed cells of the same colour.
                int startX = x;
                var color = _back[index].Color;
                _run.Clear();

                while (x < rowEnd)
                {
                    index = y * Width + x;

                    bool changed = _forceFullRedraw || _back[index] != _front[index];
                    if (!changed || _back[index].Color != color)
                        break;

                    _run.Append(_back[index].Char);
                    _front[index] = _back[index];
                    x++;
                }

                System.Console.SetCursorPosition(startX, y);
                System.Console.ForegroundColor = color;
                System.Console.Write(_run.ToString());
            }
        }

        _forceFullRedraw = false;
        System.Console.ResetColor();
    }

    public void WriteAt(
        int x,
        int y,
        string text,
        ConsoleColor color = ConsoleTheme.Normal)
    {
        if (string.IsNullOrEmpty(text))
            return;

        if (x < 0 || y < 0 || x >= Width || y >= Height)
            return;

        int length = Math.Min(text.Length, Width - x);

        for (int i = 0; i < length; i++)
        {
            char c = text[i];
            if (char.IsControl(c)) c = ' ';   // a stray \n or \t would otherwise corrupt the grid

            _back[y * Width + x + i] = new Cell(c, color);
        }
    }
    /// <summary>
    /// Blanks a rectangle. Use this at the start of an overlay/popup so the screen
    /// underneath doesn't show through.
    /// </summary>
    public void FillRect(int x, int y, int width, int height, char fill = ' ', ConsoleColor color = ConsoleTheme.Normal)
    {
        string line = new string(fill, width);

        for (int row = y; row < y + height; row++)
            WriteAt(x, row, line, color);
    }
    public void DrawPanel(
        int x,
        int y,
        int width,
        int height,
        string title,
        bool isSelected = false)
    {
        if (width < 3 || height < 3)
            throw new ArgumentOutOfRangeException(nameof(width));

        if (x < 0 || y < 0 || x + width > Width || y + height > Height)
            throw new ArgumentOutOfRangeException(nameof(width));

        var borderColor = isSelected ? ConsoleTheme.SelectedBorder : ConsoleTheme.Border;

        WriteAt(x, y, "┌" + new string('─', width - 2) + "┐", borderColor);
        WriteAt(x, y + height - 1, "└" + new string('─', width - 2) + "┘", borderColor);

        for (int row = y + 1; row < y + height - 1; row++)
        {
            WriteAt(x, row, "│", borderColor);
            WriteAt(x + width - 1, row, "│", borderColor);
        }

        if (!string.IsNullOrWhiteSpace(title))
            WriteAt(x + 2, y, $" {title.ToUpperInvariant()} ", ConsoleTheme.Heading);
    }

    /// <summary>Shown by the ScreenManager when the window is smaller than the layout.</summary>
    public void ShowResizeMessage()
    {
        if (System.Console.IsOutputRedirected)
            return;

        try
        {
            System.Console.Clear();
            System.Console.ResetColor();
            System.Console.Write(
                $"Please enlarge the window to at least {Width}x{Height} " +
                $"(currently {System.Console.WindowWidth}x{System.Console.WindowHeight}).");
        }
        catch (IOException) { }
    }
}
