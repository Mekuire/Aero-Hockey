using AeroHockey.Bounds;
using UnityEngine;

namespace AeroHockey.Bat
{
    [RequireComponent(typeof(Rigidbody2D))]
    public abstract class Bat : MonoBehaviour, IBatInfoProvider
    {
        [SerializeField] protected SpriteRenderer _spriteRenderer;

        protected BatCollisionHandler _batCollisionHandler;
        protected BatMover _batMover;

        protected Rigidbody2D _rigidbody;

        protected SquareBounds _batBounds;
        protected Vector3 _startPoint;

        protected float _collideForceMultiplier;
        protected float _speed;

        public Vector2 Position => _rigidbody.position;
        public Vector2 Velocity => _rigidbody.linearVelocity;

        public virtual void Initialize(Sprite sprite, SquareBounds batBounds, Vector3 startPoint, float speed, float collideForceMultiplier)
        {
            _batBounds = batBounds;
            _startPoint = startPoint;
            _speed = speed;
            _collideForceMultiplier = collideForceMultiplier;

            _rigidbody = GetComponent<Rigidbody2D>();

            _batCollisionHandler = new BatCollisionHandler(_rigidbody, _collideForceMultiplier);
            _batMover = new BatMover(_rigidbody, _speed, _batBounds, _startPoint);

            if (_spriteRenderer != null)
            {
                _spriteRenderer.sprite = sprite;
            }

            SetPosition(startPoint);
        }

        public void SetPosition(Vector2 position)
        {
            _rigidbody.position = position;

            _rigidbody.linearVelocity = Vector2.zero;
        }

        protected void OnCollisionEnter2D(Collision2D collision)
        {
            _batCollisionHandler.HandleCollision(collision);
        }
    }
}
