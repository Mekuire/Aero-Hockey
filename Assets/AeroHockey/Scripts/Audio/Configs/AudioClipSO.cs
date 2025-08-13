using UnityEngine;
using UnityEngine.Audio;

namespace AeroHockey.Audio
{
    [CreateAssetMenu(fileName = "AudioClipSO", menuName = "Audio/AudioClipSO")]

    public class AudioClipSO : ScriptableObject
    {
        [field: SerializeField] public AudioMixerGroup MixerGroup { get; private set; }
        [field: SerializeField] public AudioClip Clip { get; private set; }
    }
}
