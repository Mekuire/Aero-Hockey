using UnityEngine;

namespace AeroHockey.UI
{
    [CreateAssetMenu(fileName = "MainMenuUISO", menuName = "UI/MainMenuUISO")]
    public class MainMenuUIWindowsSO : ScriptableObject
    {
        [field: SerializeField] public MainMenuUIWindow MainMenuUIHandler { get; private set; }
        [field: SerializeField] public MainMenuSettingsWindow SettingsUIHandler { get; private set; }
    }
}
