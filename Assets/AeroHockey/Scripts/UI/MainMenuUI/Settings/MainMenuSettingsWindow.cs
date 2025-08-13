using AeroHockey.Data;
using UnityEngine;

namespace AeroHockey.UI
{
    public class MainMenuSettingsWindow : SettingsUIWindow
    {
        [SerializeField] private FieldChangePanel _fieldChangePanel;
        [SerializeField] private ColorChangePanel _firstPlayerColorPanel;
        [SerializeField] private ColorChangePanel _secondPlayerColorPanel;
        [SerializeField] private ColorChangePanel _puckColorPanel;

        public IFieldChangePanel FieldChangePanel => _fieldChangePanel;
        public IColorChangePanel FirstPlayerColorPanel => _firstPlayerColorPanel;
        public IColorChangePanel SecondPlayerColorPanel => _secondPlayerColorPanel;
        public IColorChangePanel PuckColorPanel => _puckColorPanel;

        public override void Initialize()
        {
            base.Initialize();

            _fieldChangePanel.Initialize();
        }

        public override void SetValues(PlayerData playerData)
        {
            base.SetValues(playerData);

            _firstPlayerColorPanel.SetSelectionPanel(playerData.firstBatVariationIndex);
            _secondPlayerColorPanel.SetSelectionPanel(playerData.secondBatVariationIndex);
            _puckColorPanel.SetSelectionPanel(playerData.puckVariationIndex);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
        }
    }
}
