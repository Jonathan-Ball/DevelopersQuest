using Raylib_cs;
using System.Data;
using System.Numerics;

namespace DevelopersQuest.Desktop.UI.Screens
{
    public readonly record struct MouseInputSnapshot(bool ButtonPressed, bool ButtonReleased, bool ButtonHeld, Vector2 Position)
    {
        public static MouseInputSnapshot Capture(float scale)
        {
            Vector2 screenPosition = Raylib.GetMousePosition();

            return new MouseInputSnapshot(
                Position: screenPosition / scale,
                ButtonPressed: Raylib.IsMouseButtonPressed(MouseButton.Left),
                ButtonReleased: Raylib.IsMouseButtonReleased(MouseButton.Left),
                ButtonHeld: Raylib.IsMouseButtonDown(MouseButton.Left));
        }
    }
}
