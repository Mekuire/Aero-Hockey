using AeroHockey.Audio;
using AeroHockey.Data;
using AeroHockey.Pause;
using AeroHockey.Field;
using AeroHockey.UI;
using UnityEngine;

namespace AeroHockey.Bootstrap
{
    public class Bootstrap_MainMenu : MonoBehaviour
    {
        [Header("Field")]
        [SerializeField] private FieldSetupsSO _fieldSetupsSO;
        [Header("UI")]
        [SerializeField] private MainMenuCanvas _mainMenuCanvas;
        [SerializeField] private MainMenuUIWindowsSO _mainMenuUIConfig;
        [Header("Audio")]
        [SerializeField] private AudioPoolConfigSO _audioPoolConfig;
        [SerializeField] private VolumeHandlerSO _volumeHandlerConfig;
        [SerializeField] private AudioClipSO _buttonClickClipSO;
        [SerializeField] private MusicFadeSO _musicFadeSO;
        [SerializeField] private AudioClipsSO _ambientClipsSO;

        private MainMenuUIManager _menuFuncManager;
        private VolumeHandler _volumeHandler;
        private SFXManager _sfxManager;
        private AmbientMusicManager _ambientMusicManager;
        private PauseManager _pauseManager;
        private PlayerDataManager _playerDataManager;
        private JsonDataService _jsonDataService;

        private void Awake()
        {
            QualitySettings.vSyncCount = 0; // Off VSync
            Application.targetFrameRate = 120; // Set FPS to 120

            // Player settings data
            _jsonDataService = new();
            _playerDataManager = new(_jsonDataService);
            _playerDataManager.LoadSettings();

            // Unpause
            _pauseManager = new();
            _pauseManager.UnPause();

            // Ambient
            AudioSource audioSource = Instantiate(_audioPoolConfig.AudioSourcePrefab);
            _ambientMusicManager = new(audioSource, _ambientClipsSO, ClipsPlayingMode.Repeat, Random.Range(0, _ambientClipsSO.Clips.Length));

            // Sfx
            _sfxManager = new(_audioPoolConfig.AudioSourcePrefab, _audioPoolConfig.PoolSize);
            _sfxManager.Initialize();

            // Volume
            _volumeHandler = new(_volumeHandlerConfig);

            // Setup Canvas
            _mainMenuCanvas.Initialize(_mainMenuUIConfig);

            // UI Functionality
            _menuFuncManager = new(_fieldSetupsSO, _mainMenuCanvas, _mainMenuCanvas.MainMenuUIWindow, 
                _mainMenuCanvas.SettingsUIWindow, _sfxManager, _ambientMusicManager, _volumeHandler, 
                _playerDataManager, _buttonClickClipSO, _musicFadeSO);
            _menuFuncManager.Initialize();
        }

        private void Start()
        {
            // Volume here, mixer is not work in Awake
            _volumeHandler.ChangeMusicVolume(_playerDataManager.PlayerData.musicVolume);
            _volumeHandler.ChangeSFXVolume(_playerDataManager.PlayerData.sfxVolume);

            _ambientMusicManager.PlayNextClip();
        }

        private void OnDestroy()
        {
            _sfxManager.Dispose();
            _menuFuncManager.Dispose();
        }
    }
}
