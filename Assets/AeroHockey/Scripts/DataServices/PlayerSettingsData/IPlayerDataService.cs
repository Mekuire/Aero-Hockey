namespace AeroHockey.Data
{
    public interface IPlayerDataService
    {
        public void SavePlayerSettings(PlayerData playerData, string path);

        public PlayerData LoadPlayerSettings(string path);
    }
}
