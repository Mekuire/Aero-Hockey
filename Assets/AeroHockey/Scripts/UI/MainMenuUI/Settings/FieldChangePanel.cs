using System;
using UnityEngine;
using UnityEngine.UI;

namespace AeroHockey.UI
{
    public class FieldChangePanel : MonoBehaviour, IFieldChangePanel
    {
        [SerializeField] private Image _fieldImage;
        [SerializeField] private Image _firstBatImage;
        [SerializeField] private Image _secondBatImage;
        [SerializeField] private Image _puckImage;
        [SerializeField] private Button _changeFieldLeftButton;
        [SerializeField] private Button _changeFieldRightButton;

        public event Action OnChangeFieldLeftButtonPressed;
        public event Action OnChangeFieldRightButtonPressed;

        public void Initialize()
        {
            _changeFieldLeftButton.onClick.AddListener(() => OnChangeFieldLeftButtonPressed?.Invoke());
            _changeFieldRightButton.onClick.AddListener(() => OnChangeFieldRightButtonPressed?.Invoke());
        }

        public void SetFieldImage(Sprite sprite)
        {
            if (_fieldImage.sprite != sprite && sprite != null)
            {
                _fieldImage.sprite = sprite;
            }
        }

        public void SetPuckImage(Sprite sprite)
        {
            if (_puckImage.sprite != sprite && sprite != null)
            {
                _puckImage.sprite = sprite;
            }
        }

        public void SetBatsImages(Sprite firstBat, Sprite secondBat)
        {
            if (_firstBatImage.sprite != firstBat && firstBat != null)
            {
                _firstBatImage.sprite = firstBat;
            }

            if (_secondBatImage.sprite != secondBat && secondBat != null)
            {
                _secondBatImage.sprite = secondBat;
            }
        }

        private void OnDestroy()
        {
            _changeFieldLeftButton.onClick.RemoveAllListeners();
            _changeFieldRightButton.onClick.RemoveAllListeners();
        }
    }
}
