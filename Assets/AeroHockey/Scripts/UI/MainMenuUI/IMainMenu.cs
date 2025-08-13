using System;

namespace AeroHockey.UI
{
    public interface IMainMenu
    {
        public event Action OnOnePlayerButtonPressed;
        public event Action OnTwoPlayersButtonPressed;
        public event Action OnSettingsButtonPressed;
        public event Action OnQuitButtonPressed;
    }
}
