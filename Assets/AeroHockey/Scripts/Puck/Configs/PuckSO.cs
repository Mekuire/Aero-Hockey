using UnityEngine;

namespace AeroHockey.Puck
{
    [CreateAssetMenu(fileName = "PuckConfig", menuName = "Puck/PuckConfig")]

    public class PuckSO : ScriptableObject
    {
        [field: SerializeField] public float Speed { get; private set; }
        [field: SerializeField] public float CollideForceMultiplier { get; private set; }
    }
}
