using System;
using UnityEngine;
using UnityEngine.UI;

namespace AeroHockey.UI
{
    public class MainMenuUIWindow : UIWindow, IMainMenu
    {
        [SerializeField] private Button _onePlayerButton;
        [SerializeField] private Button _twoPlayersButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _quitButton;

        public event Action OnOnePlayerButtonPressed;
        public event Action OnTwoPlayersButtonPressed;
        public event Action OnSettingsButtonPressed;
        public event Action OnQuitButtonPressed;

        public override void Initialize()
        {
            _onePlayerButton.onClick.AddListener(() => OnOnePlayerButtonPressed?.Invoke());
            _twoPlayersButton.onClick.AddListener(() => OnTwoPlayersButtonPressed?.Invoke());
            _settingsButton.onClick.AddListener(() => OnSettingsButtonPressed?.Invoke());
            _quitButton.onClick.AddListener(() => OnQuitButtonPressed?.Invoke());
        }

        protected override void OnDestroy()
        {
            _onePlayerButton.onClick.RemoveAllListeners();
            _twoPlayersButton.onClick.RemoveAllListeners();
            _settingsButton.onClick.RemoveAllListeners();
            _quitButton.onClick.RemoveAllListeners();
        }
    }
}
