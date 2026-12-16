using DevelopersQuest.Cameras;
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
        [DataMemberIgnore]
        public PlayerCamera? Camera { get; set; }

        /// <summary>Extra rotation for models that are authored facing a different direction.</summary>
        public float ModelYawOffset { get; set; } = 180f;
        private CharacterComponent? _character;
        private Entity? _model;

        public override void Start()
        {
            base.Start();

            _character = Entity.Get<CharacterComponent>() ?? throw new InvalidOperationException($"{GetType().Name} on '{Entity.Name}': no {nameof(CharacterComponent)} found on this entity.");

            _model = Entity.GetChildren().FirstOrDefault(child => child.Name == "Model") ?? throw new InvalidOperationException($"{GetType().Name} on '{Entity.Name}': no child entity named 'Model' found.");

            if (Camera is null)
            {
                throw new InvalidOperationException($"{GetType().Name} on '{Entity.Name}': {nameof(Camera)} is not assigned. It must be set in code.");
            }

        }
        public override void Update()
        {
            if (_character is null || _model is null || Camera is null) return;

            // 1. Read WASD into a 2D input (X = right/left, Y = forward/back).
            var input = Vector2.Zero;
            if (Input.IsKeyDown(Keys.W)) input.Y += 1;
            if (Input.IsKeyDown(Keys.S)) input.Y -= 1;
            if (Input.IsKeyDown(Keys.D)) input.X += 1;
            if (Input.IsKeyDown(Keys.A)) input.X -= 1;

            // 2. Camera forward/right, flattened onto the ground (yaw only).
            var yaw = MathUtil.DegreesToRadians(Camera.Yaw);
            var sin = MathF.Sin(yaw);
            var cos = MathF.Cos(yaw);
            var forward = new Vector3(-sin, 0, -cos);
            var right = new Vector3(cos, 0, -sin);

            // 3. Combine, normalize (no faster diagonals), hand to Bepu. Bepu applies Speed itself.
            var direction = forward * input.Y + right * input.X;
            if (direction.LengthSquared() > 0)
            {
                direction.Normalize();
            }
            _character.MoveVector = new Vector2(direction.X, direction.Z);

            // 4. Face where the camera looks, even when standing still.
            var modelYaw = yaw + MathUtil.DegreesToRadians(ModelYawOffset);
            _model.Transform.Rotation = Quaternion.RotationY(modelYaw);
        }
    }
}
