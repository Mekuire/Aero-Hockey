using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

namespace AeroHockey.Cam
{
    public class CameraShakeHandler : ICameraShake
    {
        private readonly CameraShakeSO _cameraShakeConfig;
        private readonly Transform _cameraTransform;

        private Vector3 _originalPosition; 
        private CancellationToken _cancellationToken;

        public CameraShakeHandler(Camera camera, CameraShakeSO cameraShakeConfig)
        {
            _cameraShakeConfig = cameraShakeConfig;
            _cameraTransform = camera.transform;
            _cancellationToken = _cameraTransform.GetCancellationTokenOnDestroy();

            _originalPosition = _cameraTransform.transform.position;
        }

        public void Shake()
        {
            if (_cameraShakeConfig == null)
            {
                return;
            }

            ShakeCamera(_cancellationToken).Forget();
        }

        private async UniTaskVoid ShakeCamera(CancellationToken token)
        {
            for (int i = 0; i < _cameraShakeConfig.RandomPositionsCount; i++)
            {
                token.ThrowIfCancellationRequested();

                Vector3 randomOffset = Random.insideUnitSphere * _cameraShakeConfig.ShakeGap;
                Vector3 targetPosition = _originalPosition + randomOffset;

                while (!IsDistanceReached(_cameraTransform.position, targetPosition, 0.01f))
                {
                    token.ThrowIfCancellationRequested();

                    Move(targetPosition, _cameraShakeConfig.Speed);

                    await UniTask.Yield(token);
                }
            }

            token.ThrowIfCancellationRequested();

            while (!IsDistanceReached(_cameraTransform.position, _originalPosition, 0.01f))
            {
                token.ThrowIfCancellationRequested();

                Move(_originalPosition, _cameraShakeConfig.Speed);

                await UniTask.Yield(token);
            }

            token.ThrowIfCancellationRequested();

            _cameraTransform.position = _originalPosition;
        }

        private void Move(Vector3 newPosition, float speed)
        {
            _cameraTransform.position = Vector3.MoveTowards(_cameraTransform.position, newPosition, speed * Time.deltaTime);
        }

        private bool IsDistanceReached(Vector3 one, Vector3 two, float distance)
        {
            return Vector3.Distance(one, two) < distance;
        }
    }
}
