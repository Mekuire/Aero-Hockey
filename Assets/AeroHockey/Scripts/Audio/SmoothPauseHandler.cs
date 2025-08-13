using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

namespace AeroHockey.Audio
{
    public class SmoothPauseHandler
    {
        private readonly AudioSource _audioSource;

        public SmoothPauseHandler(AudioSource audioSource)
        {
            _audioSource = audioSource;
        }

        public async UniTask ChangeVolumeSmoothly(float startVolume, float targetVolume, float duration, CancellationToken cancellationToken)
        {
            using CancellationTokenSource linkedCts =
            CancellationTokenSource.CreateLinkedTokenSource
            (cancellationToken, _audioSource.GetCancellationTokenOnDestroy());

            CancellationToken linkedToken = linkedCts.Token;

            float passedTime = 0f;

            while (passedTime <= duration)
            {
                linkedToken.ThrowIfCancellationRequested();

                passedTime += Time.unscaledDeltaTime;

                _audioSource.volume = Mathf.MoveTowards(startVolume, targetVolume, passedTime / duration);

                await UniTask.Yield();
            }

            linkedToken.ThrowIfCancellationRequested();

            _audioSource.volume = targetVolume;
            Debug.Log($"Volume setted to {targetVolume}");
        }
    }
}
