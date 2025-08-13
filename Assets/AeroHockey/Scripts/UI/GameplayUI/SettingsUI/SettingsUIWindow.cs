using AeroHockey.Data;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace AeroHockey.UI
{
    public class SettingsUIWindow : UIWindow, IGameplaySettingsUI
    {
        public event Action<float> OnMusicVolumeChanged;
        public event Action<float> OnSFXVolumeChanged;
        public event Action<bool> OnParticlesToggled;
        public event Action<bool> OnVibroToggled;
        public event Action OnBackButtonPressed;

        [SerializeField] protected Slider _musicSlider;
        [SerializeField] protected Slider _sfxSlider;
        [SerializeField] protected Toggle _particlesToggle;
        [SerializeField] protected Toggle _vibroToggle;
        [SerializeField] protected Button _backButton;

        public override void Initialize()
        {
            _musicSlider.onValueChanged.AddListener(value => OnMusicVolumeChanged?.Invoke(value / _musicSlider.maxValue));
            _sfxSlider.onValueChanged.AddListener(value => OnSFXVolumeChanged?.Invoke(value / _sfxSlider.maxValue));
            _particlesToggle.onValueChanged.AddListener(value => OnParticlesToggled?.Invoke(value));
            _vibroToggle.onValueChanged.AddListener(value => OnVibroToggled?.Invoke(value));

            _backButton.onClick.AddListener(OnBackPressed);
        }

        protected void OnBackPressed()
        {
            OnBackButtonPressed?.Invoke();
        }

        protected override void OnDestroy()
        {
            _musicSlider.onValueChanged.RemoveAllListeners();
            _sfxSlider.onValueChanged.RemoveAllListeners();
            _particlesToggle.onValueChanged.RemoveAllListeners();
            _vibroToggle.onValueChanged.RemoveAllListeners();

            _backButton.onClick.RemoveAllListeners();
        }

        public virtual void SetValues(PlayerData playerData)
        {
            _musicSlider.SetValueWithoutNotify(playerData.musicVolume * _musicSlider.maxValue);
            _sfxSlider.SetValueWithoutNotify(playerData.sfxVolume * _sfxSlider.maxValue);            
            _vibroToggle.SetIsOnWithoutNotify(playerData.vibroEnabled);
            _particlesToggle.SetIsOnWithoutNotify(playerData.particlesEnabled);
        }
    }
}
