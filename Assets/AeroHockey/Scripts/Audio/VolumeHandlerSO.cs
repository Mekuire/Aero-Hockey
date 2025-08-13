using UnityEngine;
using UnityEngine.Audio;

namespace AeroHockey.Audio
{
    [CreateAssetMenu(fileName = "VolumeHandlerSO", menuName = "Audio/VolumeHandlerSO")]
    public class VolumeHandlerSO : ScriptableObject
    {
        [field: SerializeField] public AudioMixer AudioMixer { get; private set; }
    }
}
