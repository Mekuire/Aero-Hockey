using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AeroHockey.UI
{
    public class EndMatchUIWindow : UIWindow, IEndMatchUI
    {
        public event Action OnContinueButtonPressed;

        [SerializeField] private TextMeshProUGUI _textUp;
        [SerializeField] private TextMeshProUGUI _textDown;
        [SerializeField] private Material _winStyle;
        [SerializeField] private Material _loseStyle;
        [SerializeField] private Button _continueButton;
        [SerializeField] private TextMeshProUGUI _continueText;

        public override void Initialize()
        {
            _continueButton.onClick.AddListener(OnContinuePressed);
        }

        private void OnContinuePressed()
        {
            OnContinueButtonPressed?.Invoke();
        }

        protected override void OnDestroy()
        {
            _continueButton.onClick.RemoveAllListeners();
        }

        public void SetText(Winner winner)
        {
            if (winner == Winner.UpPlayer)
            {
                _textUp.text = "You Win!";
                _textUp.fontMaterial = _winStyle;

                _textDown.text = "You Lose!";
                _textDown.fontMaterial = _loseStyle;
            }
            else
            {
                _textDown.text = "You Win!";
                _textDown.fontMaterial = _winStyle;

                _textUp.text = "You Lose!";
                _textUp.fontMaterial = _loseStyle;
            }
        }
    }
}
