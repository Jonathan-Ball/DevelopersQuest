using DevelopersQuest.Rendering.Colors;
using DevelopersQuest.Rendering.Terminal;

namespace DevelopersQuest.Console.UI.Core
{
    public static class ScreenFrame
    {
        /// <summary>Row for the text inside the controls panel.</summary>
        public const int ControlsTextY = ConsoleLayout.ControlsY + 2;

        public static void Header(SpectreConsoleRenderer r, string heading)
        {
            r.DrawPanel(ConsoleLayout.Margin, ConsoleLayout.HeaderY, ConsoleLayout.ContentWidth, ConsoleLayout.HeaderHeight, "Developers Quest");
            r.WriteAt(5, 3, heading, GameColorPalette.Heading);
        }

        public static void Controls(SpectreConsoleRenderer r)
        {
            r.DrawPanel(ConsoleLayout.Margin, ConsoleLayout.ControlsY, ConsoleLayout.ContentWidth, ConsoleLayout.ControlsHeight, "Controls");
        }
    }
}