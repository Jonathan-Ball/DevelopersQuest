using DevelopersQuest.Systems;
using Stride.Core;
using Stride.Core.Mathematics;
using Stride.Engine;
using System;

namespace DevelopersQuest.Cameras
{
    public class PlayerCamera : SyncScript
    {
        [DataMemberIgnore]
        public Entity? Target { get; set; }
        private InputModeService _inputModeService;

        public float Yaw { get; set; } = 180;
        public float Pitch { get; set; } = -20;
        public float Distance { get; set; } =4;
        public float HeightOffset { get; set; } = 1.6f;
        public float Sensitivity { get; set; } = 180;
        public float MinPitch { get; set; } = -60;
        public float MaxPitch { get; set; } = 10;
        public float MinDistance { get; set; } = 2;
        public float MaxDistance { get; set; } = 10;
        public float ZoomSpeed { get; set; } = 0.5f;

        public override void Start()
        {
            base.Start();

            _inputModeService = Services.GetService<InputModeService>();
            if (_inputModeService is null) throw new InvalidOperationException($"{GetType().Name} on '{Entity.Name}': {nameof(_inputModeService)} is not assigned. InputModeService may not be registered correctly in the root scene");

            Log.Info($"{nameof(PlayerCamera)}: initialized successfully.");
        }

        public override void Update()
        {
            if (Target is null) return;

            var acceptMouseInput = _inputModeService.Mode == InputMode.Gameplay;

            if (acceptMouseInput)
            {
                var delta = Input.MouseDelta;
                Yaw -= delta.X * Sensitivity;
                Pitch -= delta.Y * Sensitivity;
                Pitch = MathUtil.Clamp(Pitch, MinPitch, MaxPitch);

                Distance -= Input.MouseWheelDelta * ZoomSpeed;
                Distance = MathUtil.Clamp(Distance, MinDistance, MaxDistance);
            }

            var yaw = MathUtil.DegreesToRadians(Yaw);
            var pitch = MathUtil.DegreesToRadians(Pitch);
            var rotation = Quaternion.RotationYawPitchRoll(yaw, pitch, 0);

            var forward = Vector3.Transform(-Vector3.UnitZ, rotation);

            var focus = Target.Transform.Position + new Vector3(0, HeightOffset, 0);

            var position = focus - forward * Distance;

            Entity.Transform.Position = position;
            Entity.Transform.Rotation = rotation;
        }
    }
}
