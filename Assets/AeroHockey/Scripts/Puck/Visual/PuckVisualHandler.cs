using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

namespace AeroHockey.Puck
{
    public class PuckVisualHandler
    {
        private PuckRespawnSO _puckRespawnConfig;
        private Transform _visualContainer;
        private SpriteRenderer _spriteRenderer;

        private float _currentScale;
        private float _currentSpriteAlpha;

        public PuckVisualHandler(PuckRespawnSO puckRespawnConfig, Transform visualContainer, SpriteRenderer spriteRenderer, Sprite sprite)
        {
            _puckRespawnConfig = puckRespawnConfig;
            _visualContainer = visualContainer;
            _spriteRenderer = spriteRenderer;
            _spriteRenderer.sprite = sprite;
        }

        public async UniTask SpawnEffect(CancellationToken cancellationToken)
        {
            _currentScale = _puckRespawnConfig.SpawnScale;
            _currentSpriteAlpha = 0f;

            ChangeScale(_currentScale);
            ChangeSpriteAlpha(0f);

            // Задержка перед началом эффекта
            await UniTask.WaitForSeconds(_puckRespawnConfig.StartDelay);

            float progress = 0f;

            // Запуск синхронного изменения масштаба и альфа-канала
            while (progress < 1f)
            {
                // Проверка на отмену операции
                cancellationToken.ThrowIfCancellationRequested();

                progress += Time.deltaTime * _puckRespawnConfig.Speed;
                progress = Mathf.Clamp01(progress);

                // Линейная интерполяция для масштаба и альфа-канала
                _currentScale = Mathf.Lerp(_puckRespawnConfig.SpawnScale, _puckRespawnConfig.InitialScale, progress);
                _currentSpriteAlpha = Mathf.Lerp(0f, 1f, progress);

                ChangeScale(_currentScale);
                ChangeSpriteAlpha(_currentSpriteAlpha);

                await UniTask.Yield();
            }

            // Проверка на отмену операции
            cancellationToken.ThrowIfCancellationRequested();

            // Гарантия финальных значений
            ChangeScale(_puckRespawnConfig.InitialScale);
            ChangeSpriteAlpha(1f);
        }

        public void ChangeSpriteAlpha(float alpha)
        {
            Color color = _spriteRenderer.color;
            color.a = alpha;
            _spriteRenderer.color = color;
        }

        private void ChangeScale(float scale)
        {
            _visualContainer.localScale = Vector3.one * scale;
        }

        public void Dispose()
        {
            
        }
    }
}

