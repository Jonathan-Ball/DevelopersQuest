namespace DevelopersQuest.Rendering.Terminal
{
    public static class ConsoleLayout
    {
        public const int Width = 209;
        public const int Height = 51;
        public const int OverlayWidth = 150;
        public const int OverlayHeight = 44;

        public const int Margin = 2;
        public const int ContentWidth = Width - Margin * 2;          // 206

        public const int HeaderY = 1;
        public const int HeaderHeight = 6;

        public const int BodyY = 8;
        public const int ControlsHeight = 5;
        public const int ControlsY = Height - ControlsHeight - 1;    // 46
        public const int BodyHeight = ControlsY - 1 - BodyY;         // 37

        // Menu screens: main panel on the left, information panel on the right
        public const int SideWidth = 70;
        public const int MainWidth = ContentWidth - SideWidth - 2;   // 134
        public const int SideX = Margin + MainWidth + 2;             // 138
    }
}