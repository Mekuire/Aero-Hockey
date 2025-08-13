using System;

namespace AeroHockey.Data
{
    public class PlayerDataService : IPlayerDataService
    {
        private readonly IDataService _dataService;

        public PlayerDataService(IDataService dataService)
        {
            _dataService = dataService;
        }

        public void SavePlayerSettings(PlayerData playerData, string path)
        {
            _dataService.Save(playerData, path);
        }

        public PlayerData LoadPlayerSettings(string path)
        {
            try
            {
                return _dataService.Load<PlayerData>(path);
            }
            catch (Exception)
            {
                return new PlayerData();
            }
        }
    }
}
