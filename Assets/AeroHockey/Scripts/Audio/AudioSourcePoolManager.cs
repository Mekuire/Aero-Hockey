using AeroHockey.Pool;
using UnityEngine;

namespace AeroHockey.Audio
{
    public class AudioSourcePoolManager
    {
        private ObjectPool<AudioSource> _audioSourcePool;

        public AudioSourcePoolManager(AudioSource audioSourcePrefab, int initialSize)
        {
            _audioSourcePool = new ObjectPool<AudioSource>(audioSourcePrefab, initialSize);
        }

        public AudioSource GetAudioSource()
        {
            return _audioSourcePool.Get();
        }

        public void ReturnAudioSource(AudioSource audioSource)
        {
            _audioSourcePool.Return(audioSource);
        }
    }
}
