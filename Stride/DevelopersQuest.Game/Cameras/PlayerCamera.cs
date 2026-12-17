using DevelopersQuest.Core;
using Stride.Core;
using Stride.Core.Mathematics;
using Stride.Engine;
using Stride.Input;
using System;

namespace DevelopersQuest.Cameras
{
    public class PlayerCamera : SyncScript
    {
        [DataMemberIgnore]
        public Entity? Target { get; set; }
        private InputModeService _inputMode;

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

            _inputMode = Services.GetService<InputModeService>();
            if (_inputMode is null) throw new InvalidOperationException($"{GetType().Name} on '{Entity.Name}': {nameof(_inputMode)} is not assigned. InputModeService may not be registered correctly in the root scene");

            // EXERCISE 6: Look up the InputModeService from Services.
            //   Hint: Services.GetService<T>() returns null if it isn't registered.
            //   Question: when could it be null? (Try running the gameplay scene on its own
            //   from Game Studio, without the Root scene.)
            //   Options for handling null:
            //     A) Log an error and let the camera do nothing
            //     B) Treat "no service" as Gameplay mode, so the scene still works standalone
            //   Which one would you rather have while testing? A but i thought we should throw cos this is kinda critical to the game working properly
        }

        public override void Update()
        {
            if (Target is null) return;

            var acceptMouseInput = _inputMode.Mode == InputMode.Gameplay;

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
