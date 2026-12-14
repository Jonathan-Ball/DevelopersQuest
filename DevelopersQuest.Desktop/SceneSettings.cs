using Raylib_cs;

namespace DevelopersQuest.Desktop
{
    /// <summary>
    /// The look of a scene: lighting, atmosphere and post-processing.
    /// Mutable on purpose - the debug panel tweaks these while the game runs.
    /// </summary>
    public sealed class SceneSettings
    {
        // --- Lighting ---
        public Color MoonColor { get; set; } = new(140, 170, 255, 255);
        public float MoonEnergy { get; set; } = 6f;
        public Color TorchColor { get; set; } = new(255, 150, 70, 255);
        public float TorchEnergy { get; set; } = 2.5f;
        public bool TorchFlicker { get; set; } = true;
        public Color AmbientColor { get; set; } = new(6, 7, 12, 255);

        // --- Atmosphere ---
        public bool FogEnabled { get; set; } = true;
        public float FogDensity { get; set; } = 0.03f;
        public float FogAnisotropy { get; set; } = 0.7f;

        // --- Post-processing ---
        public float Exposure { get; set; } = 1.0f;
        public bool BloomEnabled { get; set; } = true;
        public float BloomIntensity { get; set; } = 0.15f;
        public bool SsaoEnabled { get; set; } = true;
    }
}