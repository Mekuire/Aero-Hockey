using System.Collections.Generic;
using UnityEngine;

namespace AeroHockey.UI
{
    [RequireComponent(typeof(Canvas))]
    public class MainMenuCanvas : MonoBehaviour, ICanvas
    {
        public MainMenuUIWindow MainMenuUIWindow { get; private set; }
        public MainMenuSettingsWindow SettingsUIWindow { get; private set; }

        private readonly List<UIWindow> _uiWindows = new();
        public IReadOnlyList<UIWindow> UIWindows => _uiWindows;

        public void Initialize(MainMenuUIWindowsSO mainMenuUIWindowsSO)
        {
            MainMenuUIWindow = Instantiate(mainMenuUIWindowsSO.MainMenuUIHandler, transform);
            SettingsUIWindow = Instantiate(mainMenuUIWindowsSO.SettingsUIHandler, transform);

            _uiWindows.Add(MainMenuUIWindow);
            _uiWindows.Add(SettingsUIWindow);

            _uiWindows.ForEach((handler) => handler.Initialize());
        }

        private void OnDestroy()
        {
            _uiWindows.Clear();
        }
    }
}
