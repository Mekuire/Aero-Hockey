using System;

namespace AeroHockey.UI
{
    public interface IPauseUI
    {
        public event Action OnResumeButtonPressed;
        public event Action OnRestartButtonPressed;
        public event Action OnSettingsButtonPressed;
        public event Action OnQuitButtonPressed;

        public void RemoveCallbacks();
    }
}
