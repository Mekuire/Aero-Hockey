using UnityEngine;

namespace AeroHockey.Audio
{
    [CreateAssetMenu(fileName = "AudioPoolConfig", menuName = "Audio/AudioPoolConfig")]
    public class AudioPoolConfigSO : ScriptableObject
    {
        [field: SerializeField] public AudioSource AudioSourcePrefab { get; private set; }
        [field: SerializeField] public int PoolSize { get; private set; }
    }
}
