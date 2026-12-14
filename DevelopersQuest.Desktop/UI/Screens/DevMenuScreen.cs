using DevelopersQuest.Desktop.Dev;

namespace DevelopersQuest.Desktop.UI.Screens
{
    /// <summary>Developer-only menu (debug builds) for jumping straight to screens under development.</summary>
    public sealed class DevMenuScreen : MenuScreen
    {
        private readonly ScreenStack _stack;
        private readonly IGameHost _host;

        public DevMenuScreen(ScreenStack stack, IGameHost host, UiTheme theme)
            : base("Development", theme)
        {
            _stack = stack;
            _host = host;

            AddButton("Inventory (test character)", () => _stack.Push(new CharacterInventoryScreen(_stack, Theme, DevTestData.CreateTestPlayer())));
            AddButton("Back", () => _stack.Pop());
        }
    }
}
