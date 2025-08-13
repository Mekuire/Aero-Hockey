using UnityEngine;

namespace AeroHockey.Collisions
{
    /// <summary>
    /// ������� ���������� � ��������
    /// </summary>
    public class CollideDataCalculator
    {
        private readonly Rigidbody2D _rigidbody;
        private readonly float _collideForceMultiplier;

        public CollideDataCalculator(Rigidbody2D rigidbody, float collideForceMultiplier)
        {
            _rigidbody = rigidbody;
            _collideForceMultiplier = collideForceMultiplier;
        }

        /// <summary>
        /// ������� ���� � ������������ (�����������, ����)
        /// </summary>
        /// <param name="collision"></param>
        /// <returns></returns>
        public CollideInfo CalculateCollideData(Collision2D collision)
        {
            Vector2 direction = ((Vector2)collision.transform.position - _rigidbody.position).normalized;
            float force = _rigidbody.linearVelocity.magnitude * _collideForceMultiplier;

            return new CollideInfo(direction, force);
        }
    }
}
