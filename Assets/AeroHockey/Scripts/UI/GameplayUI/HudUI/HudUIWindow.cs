using AeroHockey.Score;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AeroHockey.UI
{
    public class HudUIWindow : UIWindow, IHudUI, IUIScoreChanger
    {
        public event Action OnPauseButtonPressed;

        [SerializeField] private TextMeshProUGUI _scoreOne;
        [SerializeField] private TextMeshProUGUI _scoreTwo;
        [SerializeField] private Button _pauseButton;

        public override void Initialize()
        {
            _pauseButton.onClick.AddListener(OnPausePressed);
        }

        private void OnPausePressed()
        {
            OnPauseButtonPressed?.Invoke();
        }

        public void ChangeSecondBatScore(int newScore)
        {
            ChangeScore(_scoreOne, newScore);
        }

        public void ChangeFirstBatScore(int newScore)
        {
            ChangeScore(_scoreTwo, newScore);
        }

        private void ChangeScore(TextMeshProUGUI scorePanel, int newScore)
        {
            if (scorePanel != null)
            {
                scorePanel.text = $"{newScore}";
            }
        }

        protected override void OnDestroy()
        {
            _pauseButton.onClick.RemoveAllListeners();
        }

        public void HidePauseButton()
        {
            _pauseButton.gameObject.SetActive(false);
        }

        public void ShowPauseButton()
        {
            _pauseButton.gameObject.SetActive(true);
        }
    }
}
