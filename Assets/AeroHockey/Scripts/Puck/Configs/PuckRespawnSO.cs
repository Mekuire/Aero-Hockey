using UnityEngine;

namespace AeroHockey.Puck
{
    [CreateAssetMenu(fileName = "PuckRespawnConfig", menuName = "Puck/PuckRespawnConfig")]
    public class PuckRespawnSO : ScriptableObject
    {
        [field: SerializeField] public float InitialScale { get; private set; } = 1f;
        [field: SerializeField] public float SpawnScale { get; private set; } = 3f;
        [field: SerializeField] public float Speed { get; private set; } = 1f;
        [field: SerializeField] public float StartDelay { get; private set; } = 0.5f;
    }
}
