using UnityEngine;

namespace AeroHockey.Goal
{
    public class WinVFXHandler : IWinVFX
    {
        private readonly GoalVFXContainer _winVFXContainer;

        public WinVFXHandler(GoalVFXContainer goalVFXContainer)
        {
            _winVFXContainer = goalVFXContainer;
        }

        public void PlayPlayerUpVFX()
        {
            _winVFXContainer.UpVFX.Play();
        }

        public void PlayPlayerDownVFX()
        {
            _winVFXContainer.DownVFX.Play();
        }

        public void StopPlayerUpVFX()
        {
            _winVFXContainer.UpVFX.Stop();
        }

        public void StopPlayerDownVFX()
        {
            _winVFXContainer.DownVFX.Stop();
        }
    }
}
