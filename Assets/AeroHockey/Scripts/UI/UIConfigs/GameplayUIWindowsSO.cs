using UnityEngine;

namespace AeroHockey.UI
{
    [CreateAssetMenu(fileName = "GameplayUISO", menuName = "UI/GameplayUISO")]

    public class GameplayUIWindowsSO : ScriptableObject
    {
        [field: SerializeField] public HudUIWindow HudUIHandler { get; private set; }
        [field: SerializeField] public PauseUIWindow PauseUIHandler { get; private set; }
        [field: SerializeField] public SettingsUIWindow SettingsUIHandler { get; private set; }
        [field: SerializeField] public EndMatchUIWindow EndMatchUIHandler { get; private set; }
    }
}
