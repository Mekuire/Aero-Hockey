using System;

namespace AeroHockey.Goal
{
    public interface IGoalTrigger
    {
        public event Action OnGoalScored;
    }
}
