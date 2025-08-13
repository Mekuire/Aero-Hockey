using UnityEngine;

namespace AeroHockey.Goal
{
    public class GoalTriggersContainer : MonoBehaviour
    {
        [field: SerializeField] public GoalTrigger PlayerOneGoalTrigger { get; private set; }
        [field: SerializeField] public GoalTrigger PlayerTwoGoalTrigger { get; private set; }
    }
}
