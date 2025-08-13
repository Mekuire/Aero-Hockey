using System;
using UnityEngine;
using UnityEngine.UI;

namespace AeroHockey.UI
{
    public class PauseUIWindow : UIWindow, IPauseUI
    {
        public event Action OnResumeButtonPressed;
        public event Action OnRestartButtonPressed;
        public event Action OnSettingsButtonPressed;
        public event Action OnQuitButtonPressed;

        [SerializeField] private Button _resumeButton;
        [SerializeField] private Button _restartButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _quitButton;

        public override void Initialize()
        {
            _resumeButton.onClick.AddListener(OnResumePressed);
            _restartButton.onClick.AddListener(OnRestartPressed);
            _settingsButton.onClick.AddListener(OnSettingsPressed);
            _quitButton.onClick.AddListener(OnQuitPressed);
        }

        private void OnResumePressed()
        {
            OnResumeButtonPressed?.Invoke();
        }

        private void OnRestartPressed()
        {
            OnRestartButtonPressed?.Invoke();
        }

        private void OnSettingsPressed()
        {
            OnSettingsButtonPressed?.Invoke();
        }

        private void OnQuitPressed()
        {
            OnQuitButtonPressed?.Invoke();
        }

        protected override void OnDestroy()
        {
            RemoveCallbacks();
        }

        public void RemoveCallbacks()
        {
            _resumeButton.onClick.RemoveAllListeners();
            _restartButton.onClick.RemoveAllListeners();
            _settingsButton.onClick.RemoveAllListeners();
            _quitButton.onClick.RemoveAllListeners();
        }
    }
}
