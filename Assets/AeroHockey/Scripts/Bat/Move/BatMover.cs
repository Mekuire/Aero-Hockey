using AeroHockey.Bounds;
using UnityEngine;

namespace AeroHockey.Bat
{
    public class BatMover
    {
        private Rigidbody2D _rigidbody;
        private SquareBounds _batBounds;
        private float _speed;

        private Vector2 _targetPosition;

        public BatMover(Rigidbody2D rigidbody, float speed, SquareBounds batBounds, Vector2 startPoint)
        {
            _rigidbody = rigidbody;
            _batBounds = batBounds;
            _speed = speed;

            SetTargetPosition(startPoint);
        }

        public void SetTargetPosition(Vector2 targetPosition)
        {
            _targetPosition = targetPosition;
        }

        public void Move()
        {
            if (_rigidbody.position == _targetPosition)
            {
                _rigidbody.linearVelocity = Vector2.zero;

                return;
            }

            Vector2 direction = (_targetPosition - _rigidbody.position);

            direction = Vector2.ClampMagnitude(direction, 1f);

            Vector2 newPosition = _rigidbody.position + (_speed * Time.fixedDeltaTime * direction);

            // Clamp bounds
            newPosition.x = Mathf.Clamp(newPosition.x, _batBounds.Left.position.x, _batBounds.Right.position.x);
            newPosition.y = Mathf.Clamp(newPosition.y, _batBounds.Down.position.y, _batBounds.Up.position.y);

            _rigidbody.MovePosition(newPosition);
        }
    }
}
