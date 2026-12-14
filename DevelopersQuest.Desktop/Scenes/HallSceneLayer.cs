using R3D_cs;
using Raylib_cs;
using System.Numerics;
using Light = R3D_cs.Light;
using Material = R3D_cs.Material;
using Mesh = R3D_cs.Mesh;

namespace DevelopersQuest.Desktop.Scenes
{
    public sealed class HallSceneLayer : IGame3DLayer
    {
        // Everything created in Load() and used again in Render3D()/Dispose() lives in a field.
        private readonly SceneSettings _settings = new();

        private Mesh _floorMesh;
        private Mesh _columnMesh;
        private Mesh _wallMesh;

        private Material _stone;
        private Material _columnStone;

        private Light _moon;
        private Light _torch;

        public Camera3D Camera { get; private set; } = new Camera3D
        {
            Position = new Vector3(0f, 6f, 8f),   // 6 up, 8 back
            Target = new Vector3(0f, 1f, 0f),     // looking at the centre, about chest height
            Up = Vector3.UnitY,                   // which way is "up" for the camera
            FovY = 50f,                           // field of view in degrees
            Projection = CameraProjection.Perspective
        };

        public void Update(GameTime gameTime)
        {
            
        }
        public void Render2D(GameTime gameTime)
        {
            // Proves the 2D pass reaches this layer.
            Raylib.DrawText("Hall scene", 10, 90, 20, Color.Gray);
        }
        public void Render3D(GameTime gameTime)
        {
            // Only draw calls - the GameLoop does R3D.Begin/End around this.
            R3D.DrawMesh(_floorMesh, _stone, Vector3.Zero, 1f);
            R3D.DrawMesh(_wallMesh, _stone, new Vector3(0, 4.5f, -10f), 1f);

            for (int i = 0; i < 5; i++)
            {
                float z = -8f + i * 4f;
                R3D.DrawMesh(_columnMesh, _columnStone, new Vector3(-4.5f, 0, z), 1f);
                R3D.DrawMesh(_columnMesh, _columnStone, new Vector3(4.5f, 0, z), 1f);
            }
        }
        public void Load()
        {
            // 1. Atmosphere (R3D's environment is global - each scene sets its own when it loads)
            ApplyEnvironment(_settings);

            // 2. Meshes
            _floorMesh = R3D.GenMeshPlane(40, 40, 1, 1);
            _columnMesh = R3D.GenMeshCylinder(0.45f, 7.0f, 24);
            _wallMesh = R3D.GenMeshCube(24f, 9f, 1f);

            // 3. Materials (copies of the default material with our own colour/roughness)
            _stone = R3D.GetDefaultMaterial();
            _stone.Albedo.Color = new Color(88, 86, 94, 255);
            _stone.Orm.Roughness = 0.9f;

            _columnStone = R3D.GetDefaultMaterial();
            _columnStone.Albedo.Color = new Color(112, 106, 100, 255);
            _columnStone.Orm.Roughness = 0.85f;

            // 4. Lights
            // Cold moonlight: high spot light shining through the left row of columns.
            _moon = R3D.CreateLight(LightType.Spot);
            R3D.SetLightTarget(_moon, new Vector3(-14, 13, 2), Vector3.Zero);
            R3D.SetLightRange(_moon, 45f);
            R3D.SetLightAngle(_moon, 18f, 32f);                              // inner/outer half-angles, degrees

            R3D.SetLightColor(_moon, _settings.MoonColor);
            R3D.SetLightEnergy(_moon, _settings.MoonEnergy);
            R3D.SetShadowSoftness(_moon, 2.0f);
            R3D.SetShadowUpdateMode(_moon, ShadowUpdateMode.Continuous);     // things will move later
            R3D.EnableShadow(_moon);
            R3D.EnableLight(_moon);

            // Warm torch: point light, no shadow (cheaper).
            _torch = R3D.CreateLight(LightType.Omni);
            R3D.SetLightPosition(_torch, new Vector3(2.2f, 2.2f, 1.5f));
            R3D.SetLightRange(_torch, 9f);
            R3D.SetLightColor(_torch, _settings.TorchColor);
            R3D.SetLightEnergy(_torch, _settings.TorchEnergy);
            R3D.EnableLight(_torch);
        }
        public void Dispose()
        {
            // Reverse order of Load(): lights, then meshes.
            // (Materials are default-material copies with changed colours - nothing to unload.)
            R3D.DestroyLight(_torch);
            R3D.DestroyLight(_moon);

            R3D.UnloadMesh(_wallMesh);
            R3D.UnloadMesh(_columnMesh);
            R3D.UnloadMesh(_floorMesh);
        }

        private void ApplyEnvironment(SceneSettings s)
        {
            R3D.SetEnvironmentEx((ref env) =>
            {
                env.Background.Color = new Color(4, 5, 10, 255);
                env.Ambient.Color = s.AmbientColor;

                env.VolumetricFog.Enabled = s.FogEnabled;
                env.VolumetricFog.ScatteringDensity = s.FogDensity;
                env.VolumetricFog.AbsortionDensity = 0.02f;
                env.VolumetricFog.Anisotropy = s.FogAnisotropy;

                env.Ssao.Enabled = s.SsaoEnabled;

                env.Bloom.Mode = s.BloomEnabled ? R3D_cs.Bloom.Mix : R3D_cs.Bloom.Disabled;
                env.Bloom.Intensity = s.BloomIntensity;

                env.Tonemap.Mode = Tonemap.Aces;
                env.Tonemap.Exposure = s.Exposure;
            });
        }
    }
}
