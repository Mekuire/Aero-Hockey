using System;

namespace AeroHockey.UI
{
    public interface IEndMatchUI
    {
        public event Action OnContinueButtonPressed;
        public void SetText(Winner winner);
    }
}
