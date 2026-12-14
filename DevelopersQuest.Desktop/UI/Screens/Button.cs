using DevelopersQuest.Desktop.UI.Screens;
using Raylib_cs;

namespace DevelopersQuest.Desktop.UI
{
    /// <summary>
    /// A clickable line of ink on the parchment, in UI (1920x1080) coordinates.
    /// A click fires on RELEASE, and only if the press also started on this button -
    /// press, drag off, release = nothing happens (like every real UI).
    /// </summary>
    public sealed class Button
    {
        private const float FontSize = 46f;

        private readonly UiTheme _theme;
        private bool _isHovered;
        private bool _pressStartedOnMe;

        public Rectangle Bounds { get; set; }
        public string Label { get; set; }

        /// <summary>Show the » « marks on hover. Off for icon-like buttons such as the × close button.</summary>
        public bool ShowHoverMarks { get; init; } = true;

        /// <summary>Raised when the button is clicked.</summary>
        public event Action? Clicked;

        public Button(Rectangle bounds, string label, UiTheme theme)
        {
            Bounds = bounds;
            Label = label;
            _theme = theme;
        }

        public void Update(MouseInputSnapshot mouse)
        {
            _isHovered = Raylib.CheckCollisionPointRec(mouse.Position, Bounds);

            // Press started on this button?
            if (mouse.ButtonPressed && _isHovered)
                _pressStartedOnMe = true;

            // Released: click only if still over the button AND the press began here.
            if (mouse.ButtonReleased)
            {
                if (_isHovered && _pressStartedOnMe)
                    Clicked?.Invoke();

                _pressStartedOnMe = false;
            }
        }

        public void Render()
        {
            bool isPressed = _pressStartedOnMe && _isHovered;

            // Manuscript style: no box, just ink. Hover = scribe's red with ornaments; pressed = darker red.
            Color color = isPressed ? new Color(110, 20, 15, 255)
                        : _isHovered ? _theme.Rubric
                        : _theme.Ink;

            string text = _isHovered && ShowHoverMarks ? $"» {Label} «" : Label;

            float centreX = Bounds.X + Bounds.Width / 2f;
            float textHeight = _theme.MeasureText(text, FontSize).Y;
            float y = Bounds.Y + (Bounds.Height - textHeight) / 2f;

            _theme.DrawTextCentred(text, centreX, y, FontSize, color);
        }
    }
}
