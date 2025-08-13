using AeroHockey.Bounds;
using AeroHockey.Puck;
using UnityEngine;

namespace AeroHockey.Bat
{
    public class AIPositionController
    {
        private readonly IPuckInfoProvider _puckInfoProvider;
        private readonly IBatInfoProvider _aiBatInfoProvider;
        private readonly SquareBounds _puckAgroBounds;
        private readonly AIBatSO _aiBatConfig;
        private readonly Transform _deffencePoint;
        private readonly float _deffenceRadius;
        private readonly float _defensivePositionY;

        private float _nextDecisionTime;
        private float _attackEndTime;
        private float _restEndTime;
        private bool _isAttacking;
        private bool _wasPuckOutside; // Флаг, была ли шайба вне зоны агрессии

        private Vector2 _currentTargetPosition;

        public AIPositionController
        (
            IPuckInfoProvider puckInfoProvider,
            IBatInfoProvider batInfoProvider,
            SquareBounds puckAgroBounds,
            AIBatSO aiBatConfig,
            Transform deffencePoint,
            float deffenceRadius
        )
        {
            _puckInfoProvider = puckInfoProvider;
            _aiBatInfoProvider = batInfoProvider;
            _puckAgroBounds = puckAgroBounds;
            _aiBatConfig = aiBatConfig;
            _deffencePoint = deffencePoint;
            _deffenceRadius = deffenceRadius;
            _defensivePositionY = (_puckAgroBounds.Down.position.y + _puckAgroBounds.Up.position.y) / 2;

            _nextDecisionTime = Time.time;
            _attackEndTime = 0f;
            _restEndTime = 0f;
            _isAttacking = false;
            _wasPuckOutside = true; // Изначально шайба считается "снаружи"

            _currentTargetPosition = _aiBatInfoProvider.Position;
        }

        public Vector2 GetTargetPosition()
        {
            bool puckInAgroField = IsPuckInAgroField() && _puckInfoProvider.IsOnField;

            if (puckInAgroField)
            {
                if (_wasPuckOutside)
                {
                    _wasPuckOutside = false;
                    StartAttack(); 
                }

                if (_isAttacking)
                {
                    if (Time.time < _attackEndTime)
                    {
                        _currentTargetPosition = GetOffensivePosition(); 
                    }
                    else
                    {
                        StartRest(); 
                    }
                }
                else
                {
                    if (Time.time >= _nextDecisionTime)
                    {
                        _nextDecisionTime = Time.time + _aiBatConfig.ReactionTime;
                        _currentTargetPosition = GetDefensivePosition();
                    }
                }
            }
            else
            {
                _wasPuckOutside = true; 

                if (Time.time >= _nextDecisionTime)
                {
                    _nextDecisionTime = Time.time + _aiBatConfig.ReactionTime;
                    _currentTargetPosition = GetDefensivePosition();
                }
            }

            return Vector2.MoveTowards
            (
                _aiBatInfoProvider.Position,
                _currentTargetPosition,
                _aiBatConfig.MaxDistance * Time.fixedDeltaTime
            );
        }

        private void StartAttack()
        {
            _isAttacking = true;
            _attackEndTime = Time.time + _aiBatConfig.AttackDuration;
        }

        private void StartRest()
        {
            _isAttacking = false;
            _restEndTime = Time.time + _aiBatConfig.RestDuration;
        }

        private bool IsPuckInAgroField()
        {
            return _puckInfoProvider.Position.y >= _puckAgroBounds.Down.position.y &&
                   _puckInfoProvider.Position.y <= _puckAgroBounds.Up.position.y;
        }

        private Vector2 GetDefensivePosition()
        {
            float puckX = _puckInfoProvider.Position.x;
            float defensiveX = puckX + Random.Range(-_aiBatConfig.DeffencivePositionXGap, _aiBatConfig.DeffencivePositionXGap);
            float defensiveY = _defensivePositionY + Random.Range(-_aiBatConfig.DeffencivePositionYGap, _aiBatConfig.DeffencivePositionYGap);

            return new Vector2(defensiveX, defensiveY);
        }

        private Vector2 GetOffensivePosition()
        {
            Vector2 targetPosition = _puckInfoProvider.Position;

            if (Random.value < _aiBatConfig.ErrorChance)
            {
                targetPosition += new Vector2(
                    Random.Range(-_aiBatConfig.ErrorXGap, _aiBatConfig.ErrorXGap),
                    Random.Range(-_aiBatConfig.ErrorYGap, _aiBatConfig.ErrorYGap)
                );
            }

            if (IsPointInSphere(targetPosition, _deffencePoint.position, _deffenceRadius))
            {
                targetPosition = GetClosestPointOnSphere(targetPosition, _deffencePoint.position, _deffenceRadius);
            }

            return targetPosition;
        }

        private bool IsPointInSphere(in Vector2 point, in Vector2 center, in float radius)
        {
            float dx = point.x - center.x;
            float dy = point.y - center.y;
            float distanceSquared = dx * dx + dy * dy;
            float radiusSquared = radius * radius;

            return distanceSquared <= radiusSquared;
        }

        private Vector2 GetClosestPointOnSphere(in Vector2 point, in Vector2 center, in float radius)
        {
            Vector2 direction = point - center;
            direction.Normalize();
            return center + direction * radius;
        }
    }
}

