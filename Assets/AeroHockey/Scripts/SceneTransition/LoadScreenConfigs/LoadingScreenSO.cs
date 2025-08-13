using UnityEngine;

namespace AeroHockey.SceneTransition
{
    [CreateAssetMenu(fileName = "LoadingScreenConfig", menuName = "LoadingScreenConfigSO")]
    public class LoadingScreenSO : ScriptableObject
    {
        [field: SerializeField] public AnimationCurve FadeInCurve { get; private set; }
        [field: SerializeField] public AnimationCurve FadeOutCurve { get; private set; }
        [field: SerializeField, Min(0.05f)] public float Duration { get; private set; } = 0.65f;
    }
}
