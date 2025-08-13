using UnityEngine;

namespace AeroHockey.Goal
{
    public class GoalVFXContainer : MonoBehaviour
    {
        [field: SerializeField] public ParticleSystem UpVFX { get; private set; }
        [field: SerializeField] public ParticleSystem DownVFX { get; private set; }
    }
}
