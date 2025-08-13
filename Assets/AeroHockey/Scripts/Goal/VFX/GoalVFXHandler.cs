namespace AeroHockey.Goal
{
    public class GoalVFXHandler : IGoalVFX
    {
        private readonly GoalVFXContainer _goalVFXContainer;

        public GoalVFXHandler(GoalVFXContainer goalVFXContainer)
        {
            _goalVFXContainer = goalVFXContainer;
        }

        public void PlayPlayerUpVFX()
        {
            _goalVFXContainer.UpVFX.Play();
        }

        public void PlayPlayerDownVFX()
        {
            _goalVFXContainer.DownVFX.Play();
        }
    }
}
