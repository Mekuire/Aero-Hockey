using System;

namespace AeroHockey.Goal
{
    public interface IGoalHandler
    {
        public event Action<int> OnFirstScoreChanged;
        public event Action<int> OnSecondScoreChanged;

        public event Action OnMatchStarted;
    }
}
