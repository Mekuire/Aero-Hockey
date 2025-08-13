using System.IO;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace AeroHockey.Data
{
    public class PlayerDataManager : IPlayerDataManager
    {
        public PlayerData PlayerData { get; set; } = new();

        private PlayerData _loadedPlayerData;

        private readonly PlayerDataService _playerDataService;

        private const string SAVE_FILE_NAME = "/playerSettings.json";

        public PlayerDataManager(IDataService dataService)
        {
            _playerDataService = new(dataService);
        }

        public void SaveSettings()
        {
            if (PlayerData.Equals(_loadedPlayerData) == true) return;
            
            _playerDataService.SavePlayerSettings(PlayerData, SAVE_FILE_NAME);

            // ���������� ����� ��������
            _loadedPlayerData.Copy(PlayerData);
        }

        public void LoadSettings()
        {
            _loadedPlayerData = _playerDataService.LoadPlayerSettings(SAVE_FILE_NAME);

            // ���������� ����������� ������ � ����� ���������� 
            PlayerData.Copy(_loadedPlayerData);
        }

#if UNITY_EDITOR
        [MenuItem("Custom/Delete Settings Save")]
        public static void DeleteSettings()
        {
            var path = Application.persistentDataPath + SAVE_FILE_NAME;

            if (File.Exists(path))
            {
                File.Delete(path);

                Debug.Log("Settings save deleted");
            }
            else
            {
                Debug.Log("Save file does not exist");
            }
        }
#endif
    }
}
