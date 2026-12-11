namespace DevelopersQuest.Console.UI.Rendering;

public class ConsoleRenderer
{
    public bool BeginFrame()
    {
        if (System.Console.IsOutputRedirected)
            return false;

        if (System.Console.BufferWidth < ConsoleLayout.Width || System.Console.BufferHeight < ConsoleLayout.Height)
        {
            return false;
        }

        if (System.Console.WindowWidth < ConsoleLayout.Width || System.Console.WindowHeight < ConsoleLayout.Height)
        {
            return false;
        }

        System.Console.Clear();
        System.Console.CursorVisible = false;

        return true;
    }

    public void EndFrame()
    {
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

        if (x < 0 || y < 0 || x >= System.Console.BufferWidth || y >= System.Console.BufferHeight)
            return;

        int availableWidth = System.Console.BufferWidth - x;

        if (text.Length > availableWidth)
            text = text[..availableWidth];

        System.Console.SetCursorPosition(x, y);
        System.Console.ForegroundColor = color;
        System.Console.Write(text);
        System.Console.ResetColor();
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

        if (x < 0 || y < 0 || x + width > ConsoleLayout.Width || y + height > ConsoleLayout.Height)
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
}
