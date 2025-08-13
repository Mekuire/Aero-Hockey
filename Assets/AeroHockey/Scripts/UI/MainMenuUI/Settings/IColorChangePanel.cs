using System;
using UnityEngine;

namespace AeroHockey.UI
{
    public interface IColorChangePanel
    {
        public void SetSprites(Sprite[] sprites);
        public void SetSelectionPanel(int selectedIndex);

        public event Action<int> OnImagePressed;
    }
}
