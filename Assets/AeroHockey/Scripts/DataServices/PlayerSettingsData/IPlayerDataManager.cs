namespace AeroHockey.Data
{
    public interface IPlayerDataManager
    {
        public PlayerData PlayerData { get; }

        public void SaveSettings();

        public void LoadSettings();
    }
}
