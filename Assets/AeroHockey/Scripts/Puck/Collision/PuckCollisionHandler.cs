using AeroHockey.Collisions;
using UnityEngine;

namespace AeroHockey.Puck
{
    public class PuckCollisionHandler
    {
        private Rigidbody2D _rigidbody;
        private float _collisionStayForce;

        public PuckCollisionHandler(Rigidbody2D rigidbody, float collisionStayForce)
        {
            _rigidbody = rigidbody;
            _collisionStayForce = collisionStayForce;
        }

        public void HandleCollision(CollideInfo collideData)
        {
            // Применяем импульс при столкновении
            _rigidbody.AddForce(collideData.Direction * collideData.Force, ForceMode2D.Impulse);
        }

        public void HandleCollisionStay(Collision2D collision)
        {
            if (collision.contacts.Length > 0)
            {
                Vector2 normal = collision.contacts[0].normal;
                _rigidbody.AddForce(normal * _collisionStayForce, ForceMode2D.Impulse);
            }
        }
    }
}
