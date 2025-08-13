
namespace AeroHockey.UI
{
    public class UIShowManager
    {
        private IUIWindow _currentUI;

        // ѕоказывает указанное окно и скрывает текущее
        public void ShowUIWindow(IUIWindow newUI)
        {
            if (_currentUI == newUI) return;

            _currentUI?.Hide();

            if (newUI != null)
            {
                newUI.Show();

                _currentUI = newUI;
            }
        }

        public void ShowUIWindowWithNoHide(IUIWindow newUI)
        {
            if (_currentUI == newUI) return;

            if (newUI != null)
            {
                newUI.Show();

                _currentUI = newUI;
            }
        }

        // Ќемедленно скрывает все UI окна
        public void DisableAllUIImmediatly(ICanvas uiContainer)
        {
            foreach (IUIObject uiWindow in uiContainer.UIWindows)
            {
                uiWindow.GameObject.SetActive(false);
            }

            _currentUI = null;
        }
    }
}
