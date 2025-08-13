using UnityEngine;
using UnityEngine.Audio;

namespace AeroHockey.Audio
{
    public class VolumeHandler : IVolumeHandler
    {
        private const string MUSIC_VOLUME_KEY = "MusicVolume";
        private const string SFX_VOLUME_KEY = "SoundFXVolume";

        private readonly AudioMixer _audioMixer;

        public VolumeHandler(VolumeHandlerSO config)
        {
            _audioMixer = config.AudioMixer;
        }

        public void ChangeMusicVolume(float value)
        {
            ChangeVolume(MUSIC_VOLUME_KEY, value);
        }

        public void ChangeSFXVolume(float value)
        {
            ChangeVolume(SFX_VOLUME_KEY, value);
        }

        private void ChangeVolume(string key, float value)
        {
            value = value == 0 ? 0.0001f : value;

            _audioMixer.SetFloat(key, Mathf.Log10(value) * 20f - 20f);
        }
    }
}
