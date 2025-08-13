using AeroHockey.Bat;
using AeroHockey.Goal;
using AeroHockey.Puck;
using UnityEngine;

namespace AeroHockey.Field
{
    public class Field : MonoBehaviour
    {
        [field: SerializeField] public BatSpawnPointsContainer BatSpawnPointsContainer { get; private set; }
        [field: SerializeField] public PuckSpawnPointsContainer PuckSpawnPointsContainer { get; private set; }
        [field: SerializeField] public BatBoundsContainer BatBoundsContainer { get; private set; }
        [field: SerializeField] public BatBoundsContainer AIAgroBoundsContainer { get; private set; }
        [field: SerializeField] public GoalTriggersContainer GoalTriggers { get; private set; }
        [field: SerializeField] public GoalVFXContainer GoalVFXContainer { get; private set; }
        [field: SerializeField] public GoalVFXContainer GoalWinVFXContainer { get; private set; }
        [field: SerializeField] public FieldScaleChanger FieldScaleChanger { get; private set; }
        [field: SerializeField] public Transform AIDeffencePoint { get; private set; }
        [field: SerializeField] public float AIDeffenceRadius { get; private set; } = 2f;
    }
}
