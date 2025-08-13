using UnityEngine;

namespace AeroHockey.Bat
{
    [CreateAssetMenu(fileName = "AIBatConfig", menuName = "BatConfig/AIBatConfig")]
    public class AIBatSO : BatSO
    {
        [field: SerializeField] public float ReactionTime { get; private set; }
        [field: SerializeField] public float MaxDistance { get; private set; }
        [field: SerializeField] public float ErrorChance { get; private set; }
        [field: SerializeField, Min(0f)] public float DeffencivePositionXGap { get; private set; } = 0.3f;
        [field: SerializeField, Min(0f)] public float DeffencivePositionYGap { get; private set; } = 0.1f;
        [field: SerializeField, Min(0f)] public float ErrorXGap { get; private set; } = 1f;
        [field: SerializeField, Min(0f)] public float ErrorYGap { get; private set; } = 0.5f;
        [field: SerializeField, Min(1f)] public float AttackDuration { get; private set; } = 2f;
        [field: SerializeField, Min(0f)] public float RestDuration { get; private set; } = 0.5f; 
    }
}
