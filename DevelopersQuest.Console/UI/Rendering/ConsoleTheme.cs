namespace DevelopersQuest.Console.UI.Rendering
{
    public static class ConsoleTheme
    {
        // Primary colours
        public const ConsoleColor Primary = ConsoleColor.DarkYellow;
        public const ConsoleColor Heading = ConsoleColor.Yellow;
        public const ConsoleColor Accent = ConsoleColor.DarkYellow;

        // Text
        public const ConsoleColor Normal = ConsoleColor.Gray;
        public const ConsoleColor Highlight = ConsoleColor.White;
        public const ConsoleColor Secondary = ConsoleColor.DarkGray;

        // Status
        public const ConsoleColor Success = ConsoleColor.Green;
        public const ConsoleColor Danger = ConsoleColor.Red;
        public const ConsoleColor Warning = ConsoleColor.DarkYellow;

        // RPG-specific colours
        public const ConsoleColor Health = ConsoleColor.Red;
        public const ConsoleColor Mana = ConsoleColor.Cyan;
        public const ConsoleColor Experience = ConsoleColor.Yellow;
        public const ConsoleColor Equipment = ConsoleColor.DarkCyan;
        public const ConsoleColor Bonus = ConsoleColor.Green;
        public const ConsoleColor Negative = ConsoleColor.DarkRed;
        public const ConsoleColor Legendary = ConsoleColor.DarkMagenta;

        // Layout
        public const ConsoleColor Border = ConsoleColor.White;
        public const ConsoleColor SelectedBorder = ConsoleColor.Yellow;
        public const ConsoleColor Background = ConsoleColor.Black;
    }
}
