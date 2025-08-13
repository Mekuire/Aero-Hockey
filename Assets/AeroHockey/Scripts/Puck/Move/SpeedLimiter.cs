using UnityEngine;

namespace AeroHockey.Puck
{
    /// <summary>
    /// ������������ �������� ����������� �������
    /// </summary>
    public class SpeedLimiter
    {
        private readonly Rigidbody2D _rigidbody;
        private readonly float _maxSpeed;

        public SpeedLimiter(Rigidbody2D rigidbody, float maxSpeed)
        {
            _rigidbody = rigidbody;
            _maxSpeed = maxSpeed;
        }

        /// <summary>
        /// ������������ ��������
        /// </summary>
        public void LimitSpeed()
        {
            if (_rigidbody.linearVelocity.magnitude > _maxSpeed)
            {
                Vector2 clampedVelocity = Vector2.ClampMagnitude(_rigidbody.linearVelocity, _maxSpeed);

                _rigidbody.linearVelocity = clampedVelocity;
            }
        }
    }
}
