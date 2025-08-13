using AeroHockey.Bounds;
using AeroHockey.Input;
using UnityEngine;

namespace AeroHockey.Bat
{
    public class PlayerBat : Bat
    {
        private IInputHandler _inputHandler;

        public void Initialize(Sprite sprite, IInputHandler inputHandler, Vector3 startPoint, float speed, float collideForceMultiplier, SquareBounds batBounds)
        {
            Initialize(sprite, batBounds, startPoint, speed, collideForceMultiplier);

            _inputHandler = inputHandler;
        }

        private void FixedUpdate()
        {
            Vector2? newTargetPosition = _inputHandler.GetTargetPosition(_batBounds) ?? Position;

            _batMover.SetTargetPosition(newTargetPosition.Value);

            _batMover.Move();
        }

        public void Dispose()
        {
        }
    }
}
