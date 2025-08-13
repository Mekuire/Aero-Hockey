using AeroHockey.Audio;
using AeroHockey.Bat;
using AeroHockey.Cam;
using AeroHockey.Data;
using AeroHockey.Goal;
using AeroHockey.Input;
using AeroHockey.Pause;
using AeroHockey.Field;
using AeroHockey.Puck;
using AeroHockey.UI;
using UnityEngine;
using AeroHockey.Vibro;

namespace AeroHockey.Bootstrap
{
    public class Bootstrap_GameScene : MonoBehaviour
    {
        [Header("Field")]
        [SerializeField] private FieldSetupsSO _fieldSetups;
        [Header("Score")]
        [SerializeField] private GoalDataSO _endMatchSO;
        [Header("Puck")]
        [SerializeField] private HockeyPuck _puckPrefab;
        [SerializeField] private PuckSO _puckConfig;
        [SerializeField] private PuckRespawnSO _puckRespawnConfig;
        [Header("Bats")]
        [SerializeField] private PlayerBat _playerBatPrefab;
        [SerializeField] private AIBat _aiBatPrefab;
        [SerializeField] private PlayerBatSO _playerBatConfig;
        [SerializeField] private AIBatSO _aiBatConfig;
        [Header("UI")]
        [SerializeField] private GameplayCanvas _canvasUIHandler;
        [SerializeField] private GameplayUIWindowsSO _gameplayUIWindowsSO;
        [Header("Camera")]
        [SerializeField] private Camera _camera;
        [SerializeField] private CameraShakeSO _cameraShakeConfig;
        [Header("Audio")]
        [SerializeField] private AudioPoolConfigSO _audioPoolConfig;
        [SerializeField] private VolumeHandlerSO _volumeHandlerConfig;
        [SerializeField] private AudioClipsSO _puckHitClipsSO;
        [SerializeField] private AudioClipSO _puckRespawnClipSO;
        [SerializeField] private AudioClipSO _buttonClickClipSO;
        [SerializeField] private AudioClipsSO _musicClipsSO;
        [SerializeField] private MusicFadeSO _musicFadeSO;

        private Field.Field _field;
        private PlayerControls _playerControls;
        private IInputHandler _inputHandler;

        private GoalsHandler _goalsHandler;
        private GoalEventHandler _goalEventHandler;
        private GoalVFXHandler _goalVfxHandler;
        private WinVFXHandler _winVfxHandler;

        private SFXManager _sfxManager;
        private AmbientMusicManager _ambientMusicManager;
        private PuckHandler _puckManager;
        private CameraShakeHandler _cameraShakeHandler;
        private BatsHandlerFactory _batsHandlerFactory;
        private GameplayUIManager _gameUIFuncManager;
        private IBatsHandler _batsHandler;
        private PauseManager _pauseManager;
        private VolumeHandler _volumeHandler;
        private PlayerDataManager _playerDataManager;
        private JsonDataService _jsonDataService;
        private FieldSizeHandler _fieldSizeHandler;

        private void Awake()
        {
            // Player settings data
            _jsonDataService = new();
            _playerDataManager = new(_jsonDataService);
            _playerDataManager.LoadSettings();

            // Field
            _field = Instantiate(_fieldSetups.FieldSetups[_playerDataManager.PlayerData.fieldSetupIndex].FieldPrefab, Vector3.zero, Quaternion.identity);
            _fieldSizeHandler = new(_field.FieldScaleChanger, 1080f, 1920f);
            _fieldSizeHandler.InitializeScale();

            // Pause
            _pauseManager = new();
            _pauseManager.UnPause();

            // Audio
            _sfxManager = new(_audioPoolConfig.AudioSourcePrefab, _audioPoolConfig.PoolSize);
            _sfxManager.Initialize();

            // Ambient
            AudioSource audioSource = Instantiate(_audioPoolConfig.AudioSourcePrefab);
            _ambientMusicManager = new(audioSource, _musicClipsSO, ClipsPlayingMode.Repeat, _playerDataManager.PlayerData.fieldSetupIndex);

            // Volume
            _volumeHandler = new(_volumeHandlerConfig);

            // Controls
            _playerControls = new PlayerControls();
            _playerControls.Initialize();

#if UNITY_EDITOR
            _inputHandler = new InputHandlerEditor(_playerControls, _camera);
#else
            _inputHandler = new InputHandlerMobile(_playerControls, _camera);
#endif
            _inputHandler.Initialize();

            // Vibro
            VibroHandler vibroHandler = new();

            // Camera
            _cameraShakeHandler = new(_camera, _cameraShakeConfig);

            // Puck
            Sprite sprite = _fieldSetups.FieldSetups[_playerDataManager.PlayerData.fieldSetupIndex].PuckColorVariations[_playerDataManager.PlayerData.puckVariationIndex];
            _puckManager = new(_puckPrefab, _fieldSetups.FieldSetups[_playerDataManager.PlayerData.fieldSetupIndex].HitVFXPrefab, sprite, _puckConfig, _puckRespawnConfig, 
                _sfxManager, _puckHitClipsSO, _puckRespawnClipSO, _playerDataManager);
            _puckManager.Initialize();

            // Bats
            Sprite firstBatSprite = _fieldSetups.FieldSetups[_playerDataManager.PlayerData.fieldSetupIndex].BatColorVariations[_playerDataManager.PlayerData.firstBatVariationIndex];
            Sprite secondBatSprite = _fieldSetups.FieldSetups[_playerDataManager.PlayerData.fieldSetupIndex].BatColorVariations[_playerDataManager.PlayerData.secondBatVariationIndex];

            _batsHandlerFactory = new();

            _batsHandler = _batsHandlerFactory.SetBatsHandler(_playerDataManager.PlayerData.currentGameType);
            _batsHandler.Initialize(_inputHandler, _puckManager.PuckInfoProvider, firstBatSprite, secondBatSprite, 
            _playerBatPrefab, _playerBatConfig, _aiBatPrefab, _aiBatConfig, _field.BatSpawnPointsContainer, 
            _field.BatBoundsContainer, _field.AIAgroBoundsContainer, _field.AIDeffencePoint, _field.AIDeffenceRadius);

            // Goal Handlers
            _goalVfxHandler = new(_field.GoalVFXContainer);
            _winVfxHandler = new(_field.GoalWinVFXContainer);

            _goalsHandler = new(_field.GoalTriggers.PlayerOneGoalTrigger, _field.GoalTriggers.PlayerTwoGoalTrigger);
            _goalsHandler.Initialize();

            // UI
            _canvasUIHandler.Initialize(_gameplayUIWindowsSO);

            _gameUIFuncManager = new(_canvasUIHandler, _sfxManager, _ambientMusicManager, _goalsHandler, _pauseManager, 
                _volumeHandler, _playerDataManager, _buttonClickClipSO, _musicFadeSO);
            _gameUIFuncManager.Initialize();

            // Goal Callback Handler
            _goalEventHandler = new GoalEventHandler(_goalsHandler, _canvasUIHandler.HudUIWindow, _goalVfxHandler, 
                _winVfxHandler, _puckManager, _cameraShakeHandler, _field.BatSpawnPointsContainer, _field.PuckSpawnPointsContainer, 
                _playerDataManager, vibroHandler, _gameUIFuncManager, _inputHandler, _sfxManager, _endMatchSO);
            _goalEventHandler.Initialize();

            // Setup
            _goalsHandler.ResetScores();
            _batsHandler.Setup();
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
            _playerControls.Dispose();
            _inputHandler.Dispose();
            _goalsHandler.Dispose();
            _gameUIFuncManager.Dispose();
            _goalEventHandler.Dispose();
            _puckManager.Dispose();
            _batsHandler.Dispose();
            _sfxManager.Dispose();
        }
    }
}
