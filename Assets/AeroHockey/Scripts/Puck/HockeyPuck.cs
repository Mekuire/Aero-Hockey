using AeroHockey.Collisions;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

namespace AeroHockey.Puck
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class HockeyPuck : MonoBehaviour, ICollidable, IPuckInfoProvider
    {
        [SerializeField] private Transform _visualContainer;
        [SerializeField] private SpriteRenderer _spriteRenderer;

        private PuckSO _puckConfig;
        private PuckRespawnSO _puckRespawnConfig;
        private SpeedLimiter _speedLimiter;
        private PuckCollisionHandler _collisionHandler;
        private PuckVisualHandler _visualHandler;
        private Rigidbody2D _rigidbody;
        private Collider2D _collider;

        private bool _isOnField;
        private CancellationToken _cancellationToken;

        public Vector2 Position => _rigidbody.position;
        public Vector2 Velocity => _rigidbody.linearVelocity;
        public bool IsOnField => _isOnField;

        public event Action<Vector2> OnHit;

        public void Initialize(Sprite sprite, PuckSO puckConfig, PuckRespawnSO puckRespawnConfig)
        {
            _puckConfig = puckConfig;
            _puckRespawnConfig = puckRespawnConfig;

            _rigidbody = GetComponent<Rigidbody2D>();
            _collider = GetComponent<Collider2D>();

            _visualHandler = new(_puckRespawnConfig, _visualContainer, _spriteRenderer, sprite);

            _speedLimiter = new SpeedLimiter(_rigidbody, _puckConfig.Speed);
            _collisionHandler = new PuckCollisionHandler(_rigidbody, _puckConfig.CollideForceMultiplier);

            _cancellationToken = destroyCancellationToken;
        }

        private void Update()
        {
            _speedLimiter.LimitSpeed();
        }

        public async UniTaskVoid PerformRespawnEffect(Vector2 position)
        {
            _isOnField = false;
            _rigidbody.bodyType = RigidbodyType2D.Static;
            _collider.enabled = false;

            SetPosition(position);

            await _visualHandler.SpawnEffect(_cancellationToken);

            _isOnField = true;
            _rigidbody.bodyType = RigidbodyType2D.Dynamic;
            _collider.enabled = true;
        }

        public void Enable()
        {
            _isOnField = true;

            _collider.enabled = true;

            _visualHandler.ChangeSpriteAlpha(1f);
        }

        public void Disable()
        {
            _collider.enabled = false;

            _rigidbody.linearVelocity = Vector2.zero;

            _isOnField = false;

            _visualHandler.ChangeSpriteAlpha(0f);
        }

        public void SetPosition(Vector2 position)
        {
            _rigidbody.position = position;
        }

        void ICollidable.Collide(CollideInfo collideData)
        {
            _collisionHandler.HandleCollision(collideData);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (!_isOnField)
            {
                return;
            }

            if (collision.contacts.Length > 0)
            {
                Vector2 collisionPoint = collision.contacts[0].point;

                OnHit?.Invoke(collisionPoint);
            }
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            if (_isOnField)
            {
                _collisionHandler.HandleCollisionStay(collision);
            }
        }

        public void Dispose()
        {
            _visualHandler.Dispose();
        }
    }
}
