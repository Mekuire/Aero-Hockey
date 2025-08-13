using AeroHockey.Extensions;
using AeroHockey.Pool;
using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;
using UnityEngine.Audio;

namespace AeroHockey.Audio
{
    public class SFXManager : ISoundFXPlayer
    {
        private readonly AudioSource _audioSourcePrefab;
        private readonly int _initialPoolSize;

        private ObjectPool<AudioSource> _audioSourcePool;

        public SFXManager(AudioSource audioSourcePrefab, int initialPoolSize)
        {
            _audioSourcePrefab = audioSourcePrefab;
            _initialPoolSize = initialPoolSize;
        }

        public void Initialize()
        {
            _audioSourcePool = new ObjectPool<AudioSource>(_audioSourcePrefab, _initialPoolSize);
        }

        public void PlaySound(AudioClipSO audioClipSO, float volume = 1f, float delay = 0f)
        {
            Play(audioClipSO.Clip, audioClipSO.MixerGroup, volume, delay).Forget();
        }

        public void PlayRandomSound(AudioClipsSO audioClipsSO, float volume = 1f, float delay = 0f)
        {
            AudioClip audioClip = audioClipsSO.Clips.GetRandomElement();

            Play(audioClip, audioClipsSO.MixerGroup, volume, delay).Forget();
        }

        private async UniTaskVoid Play(AudioClip audioClip, AudioMixerGroup mixerGroup, float volume = 1f, float delay = 0f)
        {
            AudioSource source = _audioSourcePool.Get();

            source.clip = audioClip;
            source.volume = volume;

            // Устанавливаем AudioMixerGroup, если передан
            if (mixerGroup != null)
            {
                source.outputAudioMixerGroup = mixerGroup;
            }

            if (delay > 0f)
            {
                CancellationToken token = source.GetCancellationTokenOnDestroy();

                await UniTask.WaitForSeconds(delay, cancellationToken: token, ignoreTimeScale: true);

                token.ThrowIfCancellationRequested();
            }

            source.Play();

            ReturnToPoolAfterPlaying(source).Forget();
        }

        private async UniTaskVoid ReturnToPoolAfterPlaying(AudioSource source)
        {
            CancellationToken cancelationToken = source.GetCancellationTokenOnDestroy();

            await UniTask.WaitForSeconds(source.clip.length, ignoreTimeScale: true);

            cancelationToken.ThrowIfCancellationRequested();

            _audioSourcePool.Return(source);
        }

        public void Dispose()
        {

        }
    }
}
