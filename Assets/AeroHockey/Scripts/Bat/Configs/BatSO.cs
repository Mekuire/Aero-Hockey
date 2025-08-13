using UnityEngine;

namespace AeroHockey.Bat
{
    public abstract class BatSO : ScriptableObject
    {
        [field: SerializeField] public float Speed { get; private set; }
        [field: SerializeField] public float CollideForceMultiplier { get; private set; }
    }
}
