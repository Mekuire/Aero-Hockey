using UnityEngine;

namespace AeroHockey.Score
{
    public class ScoreCounter
    {
        private int _goals;

        public int Goals => _goals;

        /// <summary>
        /// ”величивает количество голов на 1.
        /// </summary>
        public void AddGoal()
        {
            _goals++;
        }

        /// <summary>
        /// —брасывает счет.
        /// </summary>
        public void ResetGoals()
        {
            _goals = 0;
        }
    }
}
