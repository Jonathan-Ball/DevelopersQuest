using System.Numerics;
using Raylib_cs;

namespace DevelopersQuest.Desktop.UI.Screens
{
    /// <summary>
    /// Base class for pop-up windows: dims the screen behind it, draws a centred parchment panel
    /// with a title, gold rule and a × close button, and closes when you click outside the panel.
    /// Subclasses only fill in RenderContent() (and optionally UpdateContent()) inside ContentArea.
    /// </summary>
    public abstract class OverlayScreen : Screen
    {
        // --- Layout inside the panel ----------------------------------------------------
        private const float TitleOffsetY = 45f;
        private const float TitleSize = 56f;
        private const float RuleOffsetY = 125f;
        private const float ContentOffsetY = 155f;     // content starts this far below the panel top
        private const float ContentPaddingX = 60f;
        private const float ContentPaddingBottom = 50f;
        private const float CloseButtonSize = 64f;          // the × in the top-right corner
        private const float CloseButtonInset = 20f;         // distance from the panel's top/right edges

        private static readonly Color DimColor = new(0, 0, 0, 150);

        private readonly string _title;
        private readonly ScreenStack _stack;
        private readonly Button _closeButton;
        private bool _pressStartedOutside;

        protected UiTheme Theme { get; }

        /// <summary>The whole parchment panel, centred on screen.</summary>
        protected Rectangle PanelBounds { get; }

        /// <summary>Where subclasses draw: inside the panel, between the title and the Close button.</summary>
        protected Rectangle ContentArea { get; }

        protected OverlayScreen(string title, Vector2 panelSize, ScreenStack stack, UiTheme theme)
        {
            _title = title;
            _stack = stack;
            Theme = theme;

            // Centre the panel in the 1920x1080 design space.
            PanelBounds = new Rectangle(
                (UiLayer.DesignWidth - panelSize.X) / 2f,
                (UiLayer.DesignHeight - panelSize.Y) / 2f,
                panelSize.X,
                panelSize.Y);

            float contentTop = PanelBounds.Y + ContentOffsetY;
            float contentBottom = PanelBounds.Y + PanelBounds.Height - ContentPaddingBottom;
            ContentArea = new Rectangle(
                PanelBounds.X + ContentPaddingX,
                contentTop,
                PanelBounds.Width - ContentPaddingX * 2f,
                contentBottom - contentTop);

            // × close button in the top-right corner of the panel.
            var closeBounds = new Rectangle(
                PanelBounds.X + PanelBounds.Width - CloseButtonSize - CloseButtonInset,
                PanelBounds.Y + CloseButtonInset,
                CloseButtonSize,
                CloseButtonSize);

            _closeButton = new Button(closeBounds, "×", theme) { ShowHoverMarks = false };
            _closeButton.Clicked += Close;
        }

        /// <summary>Closes this overlay (pops it off the stack). Subclasses can call this too.</summary>
        protected void Close() => _stack.Pop();

        // --- Template methods: the fixed steps, sealed so subclasses can't skip them -----------

        public sealed override void Update(GameTime gameTime, MouseInputSnapshot mouseInput)
        {
            _closeButton.Update(mouseInput);
            UpdateContent(gameTime, mouseInput);

            // Click outside the panel closes it - press AND release outside, like a button,
            // so a drag that starts inside and ends outside doesn't close it by accident.
            bool isOutside = !Raylib.CheckCollisionPointRec(mouseInput.Position, PanelBounds);

            if (mouseInput.ButtonPressed)
                _pressStartedOutside = isOutside;

            if (mouseInput.ButtonReleased)
            {
                if (_pressStartedOutside && isOutside)
                    Close();

                _pressStartedOutside = false;
            }
        }

        public sealed override void Render()
        {
            // 1. Dim everything behind the overlay.
            Raylib.DrawRectangle(0, 0, (int)UiLayer.DesignWidth, (int)UiLayer.DesignHeight, DimColor);

            // 2. Parchment panel, title and gold rule.
            Theme.DrawPanel(PanelBounds);

            float centreX = PanelBounds.X + PanelBounds.Width / 2f;
            Theme.DrawTextCentred(_title, centreX, PanelBounds.Y + TitleOffsetY, TitleSize, Theme.Rubric, TextStyle.Title);

            float ruleY = PanelBounds.Y + RuleOffsetY;
            Raylib.DrawLineEx(new(centreX - 200f, ruleY), new(centreX + 200f, ruleY), 2f, Theme.GoldLeaf);

            // 3. The subclass's content.
            RenderContent();

            // 4. Close button on top.
            _closeButton.Render();
        }

        // --- What subclasses provide -------------------------------------------------------

        /// <summary>Draw the overlay's content inside ContentArea.</summary>
        protected abstract void RenderContent();

        /// <summary>Optional: update the overlay's own widgets.</summary>
        protected virtual void UpdateContent(GameTime gameTime, MouseInputSnapshot mouseInput) { }
    }
}