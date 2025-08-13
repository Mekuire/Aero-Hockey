using AeroHockey.Data;
using System;

namespace AeroHockey.UI
{
    public interface IGameplaySettingsUI
    {
        public event Action<float> OnMusicVolumeChanged;
        public event Action<float> OnSFXVolumeChanged;

        public event Action<bool> OnParticlesToggled;
        public event Action<bool> OnVibroToggled;

        public event Action OnBackButtonPressed;

        public void SetValues(PlayerData playerData);
    }
}
