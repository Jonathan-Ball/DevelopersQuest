// DevelopersQuest.Rendering/Terminal/SpectreConsoleRenderer.cs
using System.Text;
using DevelopersQuest.Rendering.Colors;
using Spectre.Console;

namespace DevelopersQuest.Rendering.Terminal;

public class SpectreConsoleRenderer
{
    private readonly record struct Cell(char Char, Color Foreground, Color Background);
    private const int Width = ConsoleLayout.Width;
    private const int Height = ConsoleLayout.Height;
    private static readonly Cell Blank = new(' ', GameColorPalette.Normal, GameColorPalette.Background);
    private readonly Cell[] _back = new Cell[Width * Height];
    private readonly Cell[] _front = new Cell[Width * Height];
    private readonly StringBuilder _frame = new(Width * Height * 4);

    // True when the real console no longer matches _front (first frame, after a resize, etc.)
    private bool _forceFullRedraw = true;
    // Window size when the current frame started, to spot resizes.
    private int _frameWindowWidth;
    private int _frameWindowHeight;

    public bool BeginFrame()
    {
        if (!CanDraw())
        {
            _forceFullRedraw = true;   // console contents are unknown after a resize
            return false;
        }

        // A resize reflows whatever is on screen, so the last frame we drew can no longer be trusted.
        if (Console.WindowWidth != _frameWindowWidth || Console.WindowHeight != _frameWindowHeight)
        {
            _forceFullRedraw = true;
            _frameWindowWidth = Console.WindowWidth;
            _frameWindowHeight = Console.WindowHeight;
        }

        Array.Fill(_back, Blank);
        return true;
    }

    public bool CanDraw()
    {
        if (Console.IsOutputRedirected)
            return false;

        return Console.BufferWidth >= Width
            && Console.BufferHeight >= Height
            && Console.WindowWidth >= Width
            && Console.WindowHeight >= Height;
    }

    public void EndFrame()
    {
        _frame.Clear();

        if (_forceFullRedraw)
            _frame.Append("\e[?25l\e[0m\e[2J\e[3J");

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

                // Start of a changed run: gather consecutive changed cells of the same colours.
                int startX = x;
                Color fg = _back[index].Foreground;
                Color bg = _back[index].Background;

                _frame.Append("\e[").Append(y + 1).Append(';').Append(startX + 1).Append('H');
                _frame.Append("\e[38;2;").Append(fg.R).Append(';').Append(fg.G).Append(';').Append(fg.B).Append('m');
                _frame.Append("\e[48;2;").Append(bg.R).Append(';').Append(bg.G).Append(';').Append(bg.B).Append('m');

                while (x < rowEnd)
                {
                    index = y * Width + x;

                    bool changed = _forceFullRedraw || _back[index] != _front[index];
                    if (!changed || _back[index].Foreground != fg || _back[index].Background != bg)
                        break;

                    _frame.Append(_back[index].Char);
                    _front[index] = _back[index];
                    x++;
                }
            }
        }

        _frame.Append("\e[0m");

        // One write per frame instead of one per run.
        Console.Out.Write(_frame.ToString());
        Console.Out.Flush();

        // If the window changed while we were writing, the frame landed on a reflowed screen, so draw it again in full.
        _forceFullRedraw = Console.WindowWidth != _frameWindowWidth || Console.WindowHeight != _frameWindowHeight;
    }

    public void WriteAt(int x, int y, string text, Color? color = null, Color? background = null)
    {
        if (string.IsNullOrEmpty(text))
            return;

        if (x < 0 || y < 0 || x >= Width || y >= Height)
            return;

        Color fg = color ?? GameColorPalette.Normal;
        int length = Math.Min(text.Length, Width - x);

        for (int i = 0; i < length; i++)
        {
            char ch = text[i];
            if (char.IsControl(ch)) ch = ' ';

            int index = y * Width + x + i;
            Color bg = background ?? _back[index].Background;

            _back[index] = new Cell(ch, fg, bg);
        }
    }

    public void FillRect(int x, int y, int width, int height, char fill = ' ', Color? color = null, Color? background = null)
    {
        string line = new string(fill, width);
        Color bg = background ?? GameColorPalette.Background;

        for (int row = y; row < y + height; row++)
            WriteAt(x, row, line, color, bg);
    }

    public void DrawPanel(
        int x,
        int y,
        int width,
        int height,
        string title,
        bool isSelected = false,
        Color? borderColor = null)
    {
        if (width < 3 || height < 3)
            throw new ArgumentOutOfRangeException(nameof(width));

        if (x < 0 || y < 0 || x + width > Width || y + height > Height)
            throw new ArgumentOutOfRangeException(nameof(width));

        Color color = borderColor ?? (isSelected
            ? GameColorPalette.SelectedBorder
            : GameColorPalette.Border);

        WriteAt(x, y, "┌" + new string('─', width - 2) + "┐", color);
        WriteAt(x, y + height - 1, "└" + new string('─', width - 2) + "┘", color);

        for (int row = y + 1; row < y + height - 1; row++)
        {
            WriteAt(x, row, "│", color);
            WriteAt(x + width - 1, row, "│", color);
        }

        if (!string.IsNullOrWhiteSpace(title))
            WriteAt(x + 2, y, $" {title.ToUpperInvariant()} ", GameColorPalette.Heading);
    }

    public void DrawLine(int x0, int y0, int x1, int y1, Color? color = null)
    {
        int dx = Math.Abs(x1 - x0);
        int dy = Math.Abs(y1 - y0);
        int sx = x0 < x1 ? 1 : -1;
        int sy = y0 < y1 ? 1 : -1;
        int error = dx - dy;

        while (true)
        {
            WriteAt(x0, y0, "█", color);

            if (x0 == x1 && y0 == y1)
                break;

            int error2 = error * 2;

            if (error2 > -dy) { error -= dy; x0 += sx; }
            if (error2 < dx) { error += dx; y0 += sy; }
        }
    }

    /// <summary>The colour actually visible in a cell: the glyph colour, or the background for blank cells.</summary>
    public Color GetVisibleColor(int x, int y)
    {
        if (x < 0 || y < 0 || x >= Width || y >= Height)
            return GameColorPalette.Background;

        Cell cell = _back[y * Width + x];
        return cell.Char == ' ' ? cell.Background : cell.Foreground;
    }

    /// <summary>Shown by the ScreenManager when the window is smaller than the layout.</summary>
    public void ShowResizeMessage()
    {
        if (Console.IsOutputRedirected)
            return;

        try
        {
            Console.Write("\e[0m\e[2J\e[3J\e[H");
            Console.Write("\e[0m\e[2J\e[H");
            Console.Write(
                $"Please enlarge the window to at least {Width}x{Height} " +
                $"(currently {Console.WindowWidth}x{Console.WindowHeight}).");
        }
        catch (IOException) { }
    }

    /// <summary>A label on the left and a value right-aligned to the edge, joined by dots.</summary>
    public void DrawRow(int x, int y, int width, string label, string value,
        Color? labelColor = null, Color? valueColor = null)
    {
        WriteAt(x, y, label, labelColor ?? GameColorPalette.Normal);
        WriteAt(x + width - value.Length, y, value, valueColor ?? GameColorPalette.Highlight);

        int dots = width - label.Length - value.Length - 2;
        if (dots > 0)
            WriteAt(x + label.Length + 1, y, new string('.', dots), GameColorPalette.Secondary);
    }

    /// <summary>A horizontal line, optionally with a title: "── GENERAL ─────────".</summary>
    public void DrawDivider(int x, int y, int width, string? title = null, Color? color = null)
    {
        Color c = color ?? GameColorPalette.Heading;

        if (string.IsNullOrWhiteSpace(title))
        {
            WriteAt(x, y, new string('─', width), c);
            return;
        }

        string head = $"── {title.ToUpperInvariant()} ";
        WriteAt(x, y, head + new string('─', Math.Max(0, width - head.Length)), c);
    }

    /// <summary>Word-wraps text to a width. Returns the number of lines used.</summary>
    public int WriteWrapped(int x, int y, int width, string text, Color? color = null, int maxLines = int.MaxValue)
    {
        if (string.IsNullOrWhiteSpace(text) || width < 1)
            return 0;

        int lines = 0;
        string line = string.Empty;

        foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (line.Length > 0 && line.Length + 1 + word.Length > width)
            {
                WriteAt(x, y + lines, line, color);
                lines++;
                line = string.Empty;

                if (lines >= maxLines)
                    return lines;
            }

            line = line.Length == 0 ? word : line + " " + word;
        }

        if (line.Length > 0 && lines < maxLines)
        {
            WriteAt(x, y + lines, line, color);
            lines++;
        }

        return lines;
    }
}