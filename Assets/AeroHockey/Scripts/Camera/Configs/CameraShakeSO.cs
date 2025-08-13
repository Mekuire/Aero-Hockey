using UnityEngine;

namespace AeroHockey.Cam
{
    [CreateAssetMenu(fileName = "CameraShakeConfig", menuName = "Camera/CameraShakeConfig")]
    public class CameraShakeSO : ScriptableObject
    {
        [field: SerializeField, Min(0)] public int RandomPositionsCount { get; private set; }
        [field: SerializeField, Min(0f)] public float ShakeGap { get; private set; }
        [field: SerializeField, Min(0f)] public float Speed { get; private set; }
    }
}
