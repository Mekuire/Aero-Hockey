using AeroHockey.Audio;
using AeroHockey.Data;
using AeroHockey.Pause;
using AeroHockey.SceneTransition;
using AeroHockey.Score;

namespace AeroHockey.UI
{
    public class GameplayUIManager : IEndMatchHandler
    {
        private readonly GameplayCanvas _gameplayCanvas;

        private readonly ISoundFXPlayer _soundPlayer;
        private readonly IAmbientMusicManager _musicPlayer;
        private readonly IScoreResetter _scoreResetter;
        private readonly IPauseManager _pauseManager;
        private readonly IVolumeHandler _volumeHandler;
        private readonly IPlayerDataManager _dataManager;
        private readonly AudioClipSO _buttonClick;
        private readonly MusicFadeSO _musicFadeSO;

        private readonly IHudUI _hudUI;
        private readonly IPauseUI _pauseUI;
        private readonly IGameplaySettingsUI _gameplaySettingsUI;
        private readonly IEndMatchUI _endMatchUI;

        private readonly UIShowManager _uiShowManager;

        public GameplayUIManager(
            GameplayCanvas canvasUIHandler,
            ISoundFXPlayer soundPlayer,
            IAmbientMusicManager musicPlayer,
            IScoreResetter scoreResetter,
            IPauseManager pauseManager,
            IVolumeHandler volumeHandler,
            IPlayerDataManager dataManager,
            AudioClipSO buttonClick,
            MusicFadeSO musicFadeSO)
        {
            _gameplayCanvas = canvasUIHandler;
            _soundPlayer = soundPlayer;
            _musicPlayer = musicPlayer;
            _scoreResetter = scoreResetter;
            _pauseManager = pauseManager;
            _volumeHandler = volumeHandler;
            _dataManager = dataManager;
            _buttonClick = buttonClick;
            _musicFadeSO = musicFadeSO;

            _hudUI = _gameplayCanvas.HudUIWindow;
            _pauseUI = _gameplayCanvas.PauseUIWindow;
            _gameplaySettingsUI = _gameplayCanvas.SettingsUIWindow;
            _endMatchUI = _gameplayCanvas.EndMatchUIWindow;

            _uiShowManager = new();
        }

        public void Initialize()
        {
            _hudUI.OnPauseButtonPressed += HudUI_OnPauseButtonPressed;

            _pauseUI.OnResumeButtonPressed += PauseUI_OnResumeButtonPressed;
            _pauseUI.OnRestartButtonPressed += PauseUI_OnRestartButtonPressed;
            _pauseUI.OnQuitButtonPressed += PauseUI_OnQuitButtonPressed;
            _pauseUI.OnSettingsButtonPressed += PauseUI_OnSettingsButtonPressed;

            _gameplaySettingsUI.OnBackButtonPressed += GameplaySettingsUI_OnBackButtonPressed;
            _gameplaySettingsUI.OnMusicVolumeChanged += GameplaySettingsUI_OnMusicVolumeChanged;
            _gameplaySettingsUI.OnSFXVolumeChanged += GameplaySettingsUI_OnSFXVolumeChanged;
            _gameplaySettingsUI.OnParticlesToggled += GameplaySettingsUI_OnParticlesTogglePressed;
            _gameplaySettingsUI.OnVibroToggled += GameplaySettingsUI_OnVibroTogglePressed;

            _endMatchUI.OnContinueButtonPressed += EndMatchUI_OnContinueButtonPressed;

            _uiShowManager.DisableAllUIImmediatly(_gameplayCanvas);
            _uiShowManager.ShowUIWindow(_gameplayCanvas.HudUIWindow);

            _gameplaySettingsUI.SetValues(_dataManager.PlayerData);
        }

        private void GameplaySettingsUI_OnParticlesTogglePressed(bool value)
        {
            PlayClip(_buttonClick);

            _dataManager.PlayerData.particlesEnabled = value;
        }

        private void GameplaySettingsUI_OnVibroTogglePressed(bool value)
        {
            PlayClip(_buttonClick);

            _dataManager.PlayerData.vibroEnabled = value;
        }

        private void GameplaySettingsUI_OnMusicVolumeChanged(float value)
        {
            PlayClip(_buttonClick);

            _dataManager.PlayerData.musicVolume = value;

            _volumeHandler.ChangeMusicVolume(value);
        }

        private void GameplaySettingsUI_OnSFXVolumeChanged(float value)
        {
            PlayClip(_buttonClick);

            _dataManager.PlayerData.sfxVolume = value;

            _volumeHandler.ChangeSFXVolume(value);
        }

        private void PlayClip(AudioClipSO audioClipSO)
        {
            _soundPlayer.PlaySound(audioClipSO);
        }

        private void EndMatchUI_OnContinueButtonPressed()
        {
            PlayClip(_buttonClick);

            _uiShowManager.DisableAllUIImmediatly(_gameplayCanvas);

            _scoreResetter.ResetScores();

            _uiShowManager.ShowUIWindow(_gameplayCanvas.HudUIWindow);
            _hudUI.ShowPauseButton();
        }

        private void GameplaySettingsUI_OnBackButtonPressed()
        {
            PlayClip(_buttonClick);

            _dataManager.SaveSettings();

            _uiShowManager.ShowUIWindow(_gameplayCanvas.PauseUIWindow);
        }

        private void PauseUI_OnSettingsButtonPressed()
        {
            PlayClip(_buttonClick);

            _uiShowManager.ShowUIWindow(_gameplayCanvas.SettingsUIWindow);
        }

        private void PauseUI_OnQuitButtonPressed()
        {
            PlayClip(_buttonClick);

            _pauseUI.RemoveCallbacks();

            // HACK: Загрузка сцены не красивя
            SceneLoader.LoadScene(SceneIndexes.MainMenu);
        }

        private void PauseUI_OnRestartButtonPressed()
        {
            PlayClip(_buttonClick);

            _musicPlayer.UnPause(_musicFadeSO.MusicFadeDuration);
            _scoreResetter.ResetScores();
            _pauseManager.UnPause();
            _uiShowManager.ShowUIWindow(_gameplayCanvas.HudUIWindow);
        }

        private void PauseUI_OnResumeButtonPressed()
        {
            PlayClip(_buttonClick);

            _pauseManager.UnPause();
            _musicPlayer.UnPause(_musicFadeSO.MusicFadeDuration);

            _uiShowManager.ShowUIWindow(_gameplayCanvas.HudUIWindow);
        }

        private void HudUI_OnPauseButtonPressed()
        {
            PlayClip(_buttonClick);

            _pauseManager.Pause();
            _musicPlayer.Pause(_musicFadeSO.MusicFadeDuration);

            _uiShowManager.ShowUIWindow(_gameplayCanvas.PauseUIWindow);
        }

        public void Dispose()
        {
            _hudUI.OnPauseButtonPressed -= HudUI_OnPauseButtonPressed;

            _pauseUI.OnResumeButtonPressed -= PauseUI_OnResumeButtonPressed;
            _pauseUI.OnRestartButtonPressed -= PauseUI_OnRestartButtonPressed;
            _pauseUI.OnQuitButtonPressed -= PauseUI_OnQuitButtonPressed;
            _pauseUI.OnSettingsButtonPressed -= PauseUI_OnSettingsButtonPressed;

            _gameplaySettingsUI.OnMusicVolumeChanged -= GameplaySettingsUI_OnSFXVolumeChanged;
            _gameplaySettingsUI.OnSFXVolumeChanged -= GameplaySettingsUI_OnSFXVolumeChanged;
            _gameplaySettingsUI.OnBackButtonPressed -= GameplaySettingsUI_OnBackButtonPressed;
            _gameplaySettingsUI.OnParticlesToggled -= GameplaySettingsUI_OnParticlesTogglePressed;
            _gameplaySettingsUI.OnVibroToggled -= GameplaySettingsUI_OnVibroTogglePressed;

            _gameplaySettingsUI.SetValues(_dataManager.PlayerData);

            _endMatchUI.OnContinueButtonPressed -= EndMatchUI_OnContinueButtonPressed;
        }

        public void EndMatch(Winner winner)
        {
            _hudUI.HidePauseButton();
            _endMatchUI.SetText(winner);
            _uiShowManager.ShowUIWindowWithNoHide(_gameplayCanvas.EndMatchUIWindow);
        }
    }
}
