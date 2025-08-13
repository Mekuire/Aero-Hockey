using System.Collections.Generic;
using UnityEngine;

namespace AeroHockey.UI
{
    [RequireComponent(typeof(Canvas))]
    public class GameplayCanvas : MonoBehaviour, ICanvas
    {
        public HudUIWindow HudUIWindow { get; private set; }
        public PauseUIWindow PauseUIWindow { get; private set; }
        public SettingsUIWindow SettingsUIWindow { get; private set; }
        public EndMatchUIWindow EndMatchUIWindow { get; private set; }

        private List<UIWindow> _uiWindows = new();
        public IReadOnlyList<UIWindow> UIWindows => _uiWindows;

        public void Initialize(GameplayUIWindowsSO gameplayUIWindowsSO)
        {
            HudUIWindow = Instantiate(gameplayUIWindowsSO.HudUIHandler, transform);
            PauseUIWindow = Instantiate(gameplayUIWindowsSO.PauseUIHandler, transform);
            SettingsUIWindow = Instantiate(gameplayUIWindowsSO.SettingsUIHandler, transform);
            EndMatchUIWindow = Instantiate(gameplayUIWindowsSO.EndMatchUIHandler, transform);

            _uiWindows.Add(HudUIWindow);
            _uiWindows.Add(PauseUIWindow);
            _uiWindows.Add(SettingsUIWindow);
            _uiWindows.Add(EndMatchUIWindow);

            _uiWindows.ForEach((handler) => handler.Initialize());
        }

        private void OnDestroy()
        {
            _uiWindows.Clear();
        }
    }
}
