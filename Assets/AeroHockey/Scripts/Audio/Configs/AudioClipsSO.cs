using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace AeroHockey.Audio
{
    [CreateAssetMenu(fileName = "AudioClipsSO", menuName = "Audio/AudioClipsSO")]
    public class AudioClipsSO : ScriptableObject
    {
        [field: SerializeField] public AudioMixerGroup MixerGroup { get; private set; }
        [field: SerializeField] public AudioClip[] Clips { get; private set; }
    }
}
