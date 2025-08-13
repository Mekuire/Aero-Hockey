using System;
using UnityEngine;
using UnityEngine.UI;

namespace AeroHockey.UI
{
    public class ColorChangePanel : MonoBehaviour, IColorChangePanel
    {
        [SerializeField] private RectTransform _selectedColorPanel;  // ѕанель, котора€ указывает на выбранный спрайт
        [SerializeField] private Image[] _variantImageContainers;      // ячейки с вариантами спрайтов

        // —обытие, которое уведомл€ет об нажатии на €чейку (передаЄтс€ индекс €чейки)
        public event Action<int> OnImagePressed;

        /// <summary>
        /// ”станавливает спрайты дл€ вариантов. ≈сли спрайтов меньше, чем €чеек, оставшиес€ €чейки отключаютс€.
        /// </summary>
        public void SetSprites(Sprite[] sprites)
        {
            if (sprites == null)
            {
                Debug.LogError("Sprites array is null!");
                return;
            }

            int cellCount = _variantImageContainers?.Length ?? 0;

            for (int i = 0; i < cellCount; i++)
            {
                if (i < sprites.Length)
                {
                    _variantImageContainers[i].gameObject.SetActive(true);
                    _variantImageContainers[i].sprite = sprites[i];
                }
                else
                {
                    _variantImageContainers[i].gameObject.SetActive(false);
                }
            }
        }

        /// <summary>
        /// ”станавливает позицию панели выбора дл€ указанного индекса. ≈сли выбранна€ €чейка неактивна,
        /// ищетс€ ближайша€ активна€ €чейка с меньшим индексом.
        /// </summary>
        public void SetSelectionPanel(int selectedIndex)
        {
            if (_variantImageContainers == null || _variantImageContainers.Length == 0)
            {
                Debug.LogError("Variant image containers are not assigned.");
                return;
            }

            if (selectedIndex < 0 || selectedIndex >= _variantImageContainers.Length)
            {
                Debug.LogWarning("Selected index is out of range.");
                return;
            }

            // ≈сли выбранна€ €чейка активна Ц используем еЄ позицию
            if (_variantImageContainers[selectedIndex].gameObject.activeSelf)
            {
                PlaceSelectionPanel(_variantImageContainers[selectedIndex].rectTransform.position);
                return;
            }
            else
            {
                // »щем ближайшую активную €чейку (с меньшим индексом)
                for (int i = selectedIndex - 1; i >= 0; i--)
                {
                    if (_variantImageContainers[i].gameObject.activeSelf)
                    {
                        PlaceSelectionPanel(_variantImageContainers[i].rectTransform.position);
                        return;
                    }
                }
                Debug.LogWarning($"[{GetType().Name}] Selection panel is not set because no active cell was found.");
            }
        }

        /// <summary>
        /// ¬ызываетс€ при нажатии на €чейку Ц передаЄт индекс через событие.
        /// ¬ызываетс€ через Event Trigger при нажатии на €чейку.
        /// </summary>
        public void OnImagePress(int index)
        {
            OnImagePressed?.Invoke(index);
        }

        /// <summary>
        /// ”станавливает позицию панели выбора.
        /// </summary>
        private void PlaceSelectionPanel(Vector3 position)
        {
            if (_selectedColorPanel != null)
            {
                _selectedColorPanel.position = position;
            }
        }
    }
}
