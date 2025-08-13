using UnityEngine;

namespace AeroHockey
{
    [CreateAssetMenu(fileName = "MusicFadeSO", menuName = "Audio/MusicFadeSO")]
    public class MusicFadeSO : ScriptableObject
    {
        [field: SerializeField, Range(0f, 5f)] public float MusicFadeDuration { get; private set; } = 0.4f;
    }
}
