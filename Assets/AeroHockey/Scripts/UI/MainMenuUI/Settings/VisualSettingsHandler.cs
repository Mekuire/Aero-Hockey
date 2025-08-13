using AeroHockey.Data;
using AeroHockey.Field;

namespace AeroHockey.UI
{
    public class VisualSettingsHandler
    {
        private readonly FieldSetupsSO _fieldSetupsSO;
        private readonly IFieldChangePanel _fieldChangePanel;
        private readonly IColorChangePanel _firstBatChangePanel;
        private readonly IColorChangePanel _secondBatChangePanel;
        private readonly IColorChangePanel _puckChangePanel;

        public VisualSettingsHandler(
            FieldSetupsSO fieldSetupsSO,
            IFieldChangePanel fieldChangePanel,
            IColorChangePanel firstBatChangePanel,
            IColorChangePanel secondBatChangePanel,
            IColorChangePanel puckChangePanel)
        {
            _fieldSetupsSO = fieldSetupsSO;
            _fieldChangePanel = fieldChangePanel;
            _firstBatChangePanel = firstBatChangePanel;
            _secondBatChangePanel = secondBatChangePanel;
            _puckChangePanel = puckChangePanel;
        }

        public void ChangeColorVariations(in PlayerData playerData)
        {
            _firstBatChangePanel.SetSprites(_fieldSetupsSO.FieldSetups[playerData.fieldSetupIndex].BatColorVariations);
            _secondBatChangePanel.SetSprites(_fieldSetupsSO.FieldSetups[playerData.fieldSetupIndex].BatColorVariations);
            _puckChangePanel.SetSprites(_fieldSetupsSO.FieldSetups[playerData.fieldSetupIndex].PuckColorVariations);
        }

        public void UpdateFieldImage(in PlayerData playerData)
        {
            _fieldChangePanel.SetFieldImage(_fieldSetupsSO.FieldSetups[playerData.fieldSetupIndex].FieldImage);

            _fieldChangePanel.SetBatsImages(
            _fieldSetupsSO.FieldSetups[playerData.fieldSetupIndex].BatColorVariations[playerData.firstBatVariationIndex],
            _fieldSetupsSO.FieldSetups[playerData.fieldSetupIndex].BatColorVariations[playerData.secondBatVariationIndex]);

            int puckIndex = playerData.puckVariationIndex;
            if (puckIndex >= _fieldSetupsSO.FieldSetups[playerData.fieldSetupIndex].PuckColorVariations.Length)
            {
                puckIndex = _fieldSetupsSO.FieldSetups[playerData.fieldSetupIndex].PuckColorVariations.Length - 1;
            }

            _fieldChangePanel.SetPuckImage(_fieldSetupsSO.FieldSetups[playerData.fieldSetupIndex].PuckColorVariations[puckIndex]);
        }
    }
}
