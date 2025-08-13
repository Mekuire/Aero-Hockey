using System;

namespace AeroHockey.UI
{
    public interface IHudUI
    {
        public event Action OnPauseButtonPressed;
        public void HidePauseButton();
        public void ShowPauseButton();
    }
}
