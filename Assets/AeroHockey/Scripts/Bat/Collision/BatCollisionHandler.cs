using AeroHockey.Collisions;
using UnityEngine;

namespace AeroHockey.Bat
{
    /// <summary>
    /// Обработчик колизии с Битой
    /// </summary>
    public class BatCollisionHandler
    {
        private readonly float _collideForceMultiplier;
        private readonly CollideDataCalculator _collideDataCalculator;

        public BatCollisionHandler(Rigidbody2D rigidbody, float collideForceMultiplier)
        {
            _collideForceMultiplier = collideForceMultiplier;
            _collideDataCalculator = new CollideDataCalculator(rigidbody, collideForceMultiplier);
        }

        /// <summary>
        /// Попытка взаимодействовать со столкнувшимся объектом
        /// </summary>
        /// <param name="collision"></param>
        public void HandleCollision(Collision2D collision)
        {
            if (collision.gameObject.TryGetComponent(out ICollidable collidable))
            {
                CollideInfo collideData = _collideDataCalculator.CalculateCollideData(collision);

                collidable.Collide(collideData);
            }
        }
    }
}
