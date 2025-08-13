using System;
using AeroHockey.Score;

namespace AeroHockey.Goal
{
    public class GoalsHandler : IGoalHandler, IScoreResetter
    {
        public ScoreCounter PlayerOneScoreCounter { get; private set; }
        public ScoreCounter PlayerTwoScoreCounter { get; private set; }

        private readonly IGoalTrigger _playerOneGoalTrigger;
        private readonly IGoalTrigger _playerTwoGoalTrigger;

        public event Action<int> OnFirstScoreChanged;
        public event Action<int> OnSecondScoreChanged;

        public event Action OnMatchStarted;

        public GoalsHandler(IGoalTrigger playerOneGoalTrigger, IGoalTrigger playerTwoGoalTrigger)
        {
            PlayerOneScoreCounter = new();
            PlayerTwoScoreCounter = new();

            _playerOneGoalTrigger = playerOneGoalTrigger;
            _playerTwoGoalTrigger = playerTwoGoalTrigger;
        }

        public void Initialize()
        {
            // Подписываемся на события из триггеров
            _playerOneGoalTrigger.OnGoalScored += HandlePlayerOneGoal;
            _playerTwoGoalTrigger.OnGoalScored += HandlePlayerTwoGoal;
        }

        public void Dispose()
        {
            // Отписываемся от событий при уничтожении объекта
            _playerOneGoalTrigger.OnGoalScored -= HandlePlayerOneGoal;
            _playerTwoGoalTrigger.OnGoalScored -= HandlePlayerTwoGoal;
        }

        /// <summary>
        /// Обрабатывает гол в ворота игрока 1.
        /// </summary>
        private void HandlePlayerOneGoal()
        {
            PlayerOneScoreCounter.AddGoal();

            OnFirstScoreChanged?.Invoke(PlayerOneScoreCounter.Goals);
        }

        /// <summary>
        /// Обрабатывает гол в ворота игрока 2.
        /// </summary>
        private void HandlePlayerTwoGoal()
        {
            PlayerTwoScoreCounter.AddGoal();

            OnSecondScoreChanged?.Invoke(PlayerTwoScoreCounter.Goals);
        }

        /// <summary>
        /// Сбрасывает счет обоих игроков.
        /// </summary>
        public void ResetScores()
        {
            PlayerOneScoreCounter.ResetGoals();
            PlayerTwoScoreCounter.ResetGoals();

            OnMatchStarted?.Invoke();
        }
    }
}
