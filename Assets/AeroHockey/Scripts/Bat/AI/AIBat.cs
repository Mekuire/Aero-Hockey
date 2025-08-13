using AeroHockey.Bounds;
using AeroHockey.Puck;
using UnityEngine;

namespace AeroHockey.Bat
{
    public class AIBat : Bat
    {
        private AIPositionController _positionController;

        private SquareBounds _puckAgroBounds;

        private IPuckInfoProvider _puckPositionProvider;
        private AIBatSO _aiBatConfig;

        public void Initialize(
            Sprite sprite,
            IPuckInfoProvider puckPositionProvider,
            SquareBounds batBounds,
            SquareBounds agroBounds,
            Vector3 startPoint,
            AIBatSO aIBatConfig
            )
        {
            base.Initialize(sprite, batBounds, startPoint, aIBatConfig.Speed, aIBatConfig.CollideForceMultiplier);

            _puckPositionProvider = puckPositionProvider;
            _aiBatConfig = aIBatConfig;
            _puckAgroBounds = agroBounds;
        }

        private void FixedUpdate()
        {
            SetNewTargetPosition(_positionController.GetTargetPosition());

            _batMover.Move();
        }

        public void InitAIController(Transform deffencePoint, in float deffenceRadius)
        {
            _positionController = new AIPositionController(_puckPositionProvider, this, _puckAgroBounds, _aiBatConfig, deffencePoint, deffenceRadius);
        }

        private void SetNewTargetPosition(Vector2 targetPosition)
        {
            _batMover.SetTargetPosition(targetPosition);
        }

        public void Dispose()
        {

        }
    }
}
