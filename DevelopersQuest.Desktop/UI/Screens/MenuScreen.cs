using Raylib_cs;

namespace DevelopersQuest.Desktop.UI.Screens
{
    /// <summary>
    /// Shared base for simple menus: a parchment sheet, a title, a gold rule and a column of buttons.
    /// Subclasses only pass a title and add their buttons - layout, update and drawing live here.
    /// The panel grows with the number of buttons, so adding one never overflows the sheet.
    /// </summary>
    public abstract class MenuScreen : Screen
    {
        private const float CentreX = UiLayer.DesignWidth / 2f;   // 960

        private const float PanelWidth = 680f;
        private const float PanelTop = 190f;
        private const float PanelPaddingBottom = 70f;

        private const float TitleOffsetY = 70f;      // title top, below the panel top
        private const float TitleSize = 72f;
        private const float RuleOffsetY = 170f;      // gold rule, below the panel top
        private const float RuleHalfWidth = 200f;

        private const float FirstButtonOffsetY = 230f;   // first button, below the panel top
        private const float ButtonWidth = 460f;
        private const float ButtonHeight = 70f;
        private const float ButtonSpacing = 14f;

        private readonly string _title;
        private readonly List<Button> _buttons = new();

        /// <summary>The theme, available to subclasses (e.g. to pass on to screens they push).</summary>
        protected UiTheme Theme { get; }

        protected MenuScreen(string title, UiTheme theme)
        {
            _title = title;
            Theme = theme;
        }

        /// <summary>Adds the next button below the previous one and hooks up its click.</summary>
        protected void AddButton(string label, Action onClick)
        {
            float y = PanelTop + FirstButtonOffsetY + _buttons.Count * (ButtonHeight + ButtonSpacing);
            var bounds = new Rectangle(CentreX - ButtonWidth / 2f, y, ButtonWidth, ButtonHeight);

            var button = new Button(bounds, label, Theme);
            button.Clicked += onClick;
            _buttons.Add(button);
        }

        public override void Update(GameTime gameTime, MouseInputSnapshot mouseInput)
        {
            foreach (var button in _buttons)
                button.Update(mouseInput);
        }

        public override void Render()
        {
            // Panel height follows the number of buttons.
            float buttonsHeight = _buttons.Count * (ButtonHeight + ButtonSpacing) - ButtonSpacing;
            float panelHeight = FirstButtonOffsetY + buttonsHeight + PanelPaddingBottom;
            Theme.DrawPanel(new Rectangle(CentreX - PanelWidth / 2f, PanelTop, PanelWidth, panelHeight));

            // Title in the title font, scribe's red.
            Theme.DrawTextCentred(_title, CentreX, PanelTop + TitleOffsetY, TitleSize, Theme.Rubric, TextStyle.Title);

            // A thin gold rule under the title, like a manuscript heading.
            float ruleY = PanelTop + RuleOffsetY;
            Raylib.DrawLineEx(new(CentreX - RuleHalfWidth, ruleY), new(CentreX + RuleHalfWidth, ruleY), 2f, Theme.GoldLeaf);

            foreach (var button in _buttons)
                button.Render();
        }
    }
}
