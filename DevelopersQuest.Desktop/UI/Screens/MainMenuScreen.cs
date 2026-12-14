namespace DevelopersQuest.Desktop.UI.Screens
{
    /// <summary>The main menu, drawn over the hall scene.</summary>
    public sealed class MainMenuScreen : MenuScreen
    {
        private readonly ScreenStack _stack;
        private readonly IGameHost _host;

        public MainMenuScreen(ScreenStack stack, IGameHost host, UiTheme theme)
            : base("Developers Quest", theme)
        {
            _stack = stack;
            _host = host;

            AddButton("Start Game", () => Console.WriteLine("Start Game clicked"));
            AddButton("Load Game", () => Console.WriteLine("Load Game clicked"));
            AddButton("Characters", () => Console.WriteLine("Characters clicked"));
            AddButton("Settings", () => Console.WriteLine("Settings clicked"));
            #if DEBUG
            AddButton("Development", () => _stack.Push(new DevMenuScreen(_stack, _host, Theme)));
            #endif
            AddButton("Quit", () => _host.RequestQuit());
        }
    }
}
