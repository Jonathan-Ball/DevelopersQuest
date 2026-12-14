using R3D_cs;

namespace DevelopersQuest.Desktop
{
    public record GameLoopSettings(
        string WindowTitle,
        WindowSize WindowSize,
        int TargetFps,
        bool IsBorderless,
        AntiAliasingMode AntiAliasingMode);
}
