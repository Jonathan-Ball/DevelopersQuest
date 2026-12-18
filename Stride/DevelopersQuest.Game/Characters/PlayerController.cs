using DevelopersQuest.Cameras;
using DevelopersQuest.Systems;
using Stride.BepuPhysics;
using Stride.Core;
using Stride.Core.Mathematics;
using Stride.Engine;
using Stride.Input;
using System;
using System.Linq;

namespace DevelopersQuest.Characters
{
    public class PlayerController : SyncScript
    {
        private Entity? _model;
        private InputModeService _inputModeService = null!;
        private CharacterComponent _character = null!;

        [DataMemberIgnore]
        public PlayerCamera? Camera { get; set; }
        /// <summary>Extra rotation for models that are authored facing a different direction.</summary>
        public float ModelYawOffset { get; set; } = 180f;

        public override void Start()
        {
            base.Start();

            _inputModeService = Services.GetService<InputModeService>() ?? throw new InvalidOperationException($"{GetType().Name} on '{Entity.Name}': {nameof(_inputModeService)} is not assigned. InputModeService may not be registered correctly in the root scene");

            _character = Entity.Get<CharacterComponent>() ?? throw new InvalidOperationException($"{GetType().Name} on '{Entity.Name}': no {nameof(CharacterComponent)} found on this entity.");

            _model = Entity.GetChildren().FirstOrDefault(child => child.Name == "Model") ?? throw new InvalidOperationException($"{GetType().Name} on '{Entity.Name}': no child entity named 'Model' found.");

            if (Camera is null)
            {
                throw new InvalidOperationException($"{GetType().Name} on '{Entity.Name}': {nameof(Camera)} is not assigned. It must be set in code.");
            }

            Log.Info($"{nameof(PlayerController)}: initialized successfully.");
        }
        public override void Update()
        {
            if (_character is null || _model is null || Camera is null) return;

            if (_inputModeService.Mode != InputMode.Gameplay)
            {
                _character.MoveVector = Vector2.Zero;
                return;
            }

            var input = Vector2.Zero;
            if (Input.IsKeyDown(Keys.W)) input.Y += 1;
            if (Input.IsKeyDown(Keys.S)) input.Y -= 1;
            if (Input.IsKeyDown(Keys.D)) input.X += 1;
            if (Input.IsKeyDown(Keys.A)) input.X -= 1;

            var yaw = MathUtil.DegreesToRadians(Camera.Yaw);
            var sin = MathF.Sin(yaw);
            var cos = MathF.Cos(yaw);
            var forward = new Vector3(-sin, 0, -cos);
            var right = new Vector3(cos, 0, -sin);

            var direction = forward * input.Y + right * input.X;
            if (direction.LengthSquared() > 0)
            {
                direction.Normalize();
            }
            _character.MoveVector = new Vector2(direction.X, direction.Z);

            if (Input.IsKeyPressed(Keys.Space))
            {
                _character.TryJump();
            }

            var modelYaw = yaw + MathUtil.DegreesToRadians(ModelYawOffset);
            _model.Transform.Rotation = Quaternion.RotationY(modelYaw);
        }
    }
}
