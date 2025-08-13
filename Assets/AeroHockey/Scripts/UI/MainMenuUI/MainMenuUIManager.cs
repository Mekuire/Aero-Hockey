using AeroHockey.Audio;
using AeroHockey.Bat;
using AeroHockey.Data;
using AeroHockey.Field;
using AeroHockey.SceneTransition;
using System;
using UnityEngine;

namespace AeroHockey.UI
{
    public class MainMenuUIManager : IDisposable
    {
        private readonly FieldSetupsSO _fieldSetupsSO;
        private readonly MainMenuCanvas _menuCanvas;
        private readonly IMainMenu _mainMenu;
        private readonly MainMenuSettingsWindow _settings;
        private readonly ISoundFXPlayer _soundPlayer;
        private readonly IAmbientMusicManager _musicPlayer;
        private readonly IVolumeHandler _volumeHandler;
        private readonly IPlayerDataManager _playerDataManager;
        private readonly AudioClipSO _buttonClick;
        private readonly MusicFadeSO _musicFadeSO;
        private readonly VisualSettingsHandler _visualSettingsHandler;
        private readonly UIShowManager _uiShowManager;

        public MainMenuUIManager(
            FieldSetupsSO fieldSetupsSO,
            MainMenuCanvas canvas,
            IMainMenu mainMenu,
            MainMenuSettingsWindow settings,
            ISoundFXPlayer soundFXPlayer,
            IAmbientMusicManager musicPlayer,
            IVolumeHandler volumeHandler,
            IPlayerDataManager playerDataManager,
            AudioClipSO buttonClick,
            MusicFadeSO musicFadeSO)
        {
            _fieldSetupsSO = fieldSetupsSO;
            _menuCanvas = canvas;
            _mainMenu = mainMenu;
            _settings = settings;
            _soundPlayer = soundFXPlayer;
            _musicPlayer = musicPlayer;
            _volumeHandler = volumeHandler;
            _playerDataManager = playerDataManager;
            _buttonClick = buttonClick;
            _musicFadeSO = musicFadeSO;

            _visualSettingsHandler = new VisualSettingsHandler
            (
                _fieldSetupsSO,
                _settings.FieldChangePanel,
                _settings.FirstPlayerColorPanel,
                _settings.SecondPlayerColorPanel,
                _settings.PuckColorPanel
            );

            _uiShowManager = new UIShowManager();
        }

        public void Initialize()
        {
            SubscribeToMainMenuEvents();
            SubscribeToSettingsEvents();
            SubscribeToPanelEvents();

            UpdateVisuals();
            _settings.SetValues(_playerDataManager.PlayerData);

            // Отключаем все UI и затем показываем главное меню
            _uiShowManager.DisableAllUIImmediatly(_menuCanvas);
            _uiShowManager.ShowUIWindow(_menuCanvas.MainMenuUIWindow);
        }

        #region Event Subscription

        private void SubscribeToMainMenuEvents()
        {
            _mainMenu.OnOnePlayerButtonPressed += MainMenu_OnOnePlayerButtonPressed;
            _mainMenu.OnTwoPlayersButtonPressed += MainMenu_OnTwoPlayersButtonPressed;
            _mainMenu.OnSettingsButtonPressed += MainMenu_OnSettingsButtonPressed;
            _mainMenu.OnQuitButtonPressed += MainMenu_OnQuitButtonPressed;
        }

        private void SubscribeToSettingsEvents()
        {
            _settings.OnMusicVolumeChanged += SettingsUI_OnMusicVolumeChanged;
            _settings.OnSFXVolumeChanged += SettingsUI_OnSFXVolumeChanged;
            _settings.OnParticlesToggled += SettingsUI_OnParticlesTogglePressed;
            _settings.OnVibroToggled += SettingsUI_OnVibroTogglePressed;
            _settings.OnBackButtonPressed += SettingsUI_OnBackButtonPressed;
        }

        private void SubscribeToPanelEvents()
        {
            _settings.FieldChangePanel.OnChangeFieldLeftButtonPressed += ChangeFieldPanel_OnChangeFieldLeftButtonPressed;
            _settings.FieldChangePanel.OnChangeFieldRightButtonPressed += ChangeFieldPanel_OnChangeFieldRightButtonPressed;
            _settings.FirstPlayerColorPanel.OnImagePressed += FirstPlayerColorPanel_OnImagePressed;
            _settings.SecondPlayerColorPanel.OnImagePressed += SecondPlayerColorPanel_OnImagePressed;
            _settings.PuckColorPanel.OnImagePressed += PuckColorPanel_OnImagePressed;
        }

        #endregion

        #region Event Handlers

        private void MainMenu_OnOnePlayerButtonPressed()
        {
            PlayButtonClick();
            _playerDataManager.PlayerData.currentGameType = GameType.PvE;
            _playerDataManager.SaveSettings();
            _musicPlayer.Pause(_musicFadeSO.MusicFadeDuration);
            SceneLoader.LoadScene(SceneIndexes.GameField);
        }

        private void MainMenu_OnTwoPlayersButtonPressed()
        {
            PlayButtonClick();
            _playerDataManager.PlayerData.currentGameType = GameType.PvP;
            _playerDataManager.SaveSettings();
            _musicPlayer.Pause(_musicFadeSO.MusicFadeDuration);
            SceneLoader.LoadScene(SceneIndexes.GameField);
        }

        private void MainMenu_OnSettingsButtonPressed()
        {
            PlayButtonClick();
            _uiShowManager.ShowUIWindow(_menuCanvas.SettingsUIWindow);
        }

        private void MainMenu_OnQuitButtonPressed()
        {
            PlayButtonClick();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
            Application.Quit();
        }

        private void SettingsUI_OnMusicVolumeChanged(float value)
        {
            PlayButtonClick();
            _volumeHandler.ChangeMusicVolume(value);
            _playerDataManager.PlayerData.musicVolume = value;
        }

        private void SettingsUI_OnSFXVolumeChanged(float value)
        {
            PlayButtonClick();
            _volumeHandler.ChangeSFXVolume(value);
            _playerDataManager.PlayerData.sfxVolume = value;
        }

        private void SettingsUI_OnParticlesTogglePressed(bool value)
        {
            PlayButtonClick();
            _playerDataManager.PlayerData.particlesEnabled = value;
        }

        private void SettingsUI_OnVibroTogglePressed(bool value)
        {
            PlayButtonClick();
            _playerDataManager.PlayerData.vibroEnabled = value;
        }

        private void SettingsUI_OnBackButtonPressed()
        {
            PlayButtonClick();
            _playerDataManager.SaveSettings();
            _uiShowManager.ShowUIWindow(_menuCanvas.MainMenuUIWindow);
        }

        private void FirstPlayerColorPanel_OnImagePressed(int index)
        {
            PlayButtonClick();
            _settings.FirstPlayerColorPanel.SetSelectionPanel(index);
            _playerDataManager.PlayerData.firstBatVariationIndex = index;
            _visualSettingsHandler.UpdateFieldImage(_playerDataManager.PlayerData);
        }

        private void SecondPlayerColorPanel_OnImagePressed(int index)
        {
            PlayButtonClick();
            _settings.SecondPlayerColorPanel.SetSelectionPanel(index);
            _playerDataManager.PlayerData.secondBatVariationIndex = index;
            _visualSettingsHandler.UpdateFieldImage(_playerDataManager.PlayerData);
        }

        private void PuckColorPanel_OnImagePressed(int index)
        {
            PlayButtonClick();
            _settings.PuckColorPanel.SetSelectionPanel(index);
            _playerDataManager.PlayerData.puckVariationIndex = index;
            _visualSettingsHandler.UpdateFieldImage(_playerDataManager.PlayerData);
        }

        private void ChangeFieldPanel_OnChangeFieldRightButtonPressed()
        {
            PlayButtonClick();
            ChangeFieldPanel(1);
        }

        private void ChangeFieldPanel_OnChangeFieldLeftButtonPressed()
        {
            PlayButtonClick();
            ChangeFieldPanel(-1);
        }

        /// <summary>
        /// Универсальный метод для изменения индекса поля с проверкой границ.
        /// </summary>
        private void ChangeFieldPanel(int delta)
        {
            // (0 + 1 + 2) % 2 = 1
            // (1 + 1 + 2) % 2 = 0
            // (0 + -1 + 2) % 2 = 1 % 2 = 1 (последний элемент в массиве из 2 елементов)

            _playerDataManager.PlayerData.fieldSetupIndex =
                (_playerDataManager.PlayerData.fieldSetupIndex + delta + _fieldSetupsSO.FieldSetups.Length)
                % _fieldSetupsSO.FieldSetups.Length;

            // Обновляем визуальные настройки поля и цветовых вариаций
            _visualSettingsHandler.UpdateFieldImage(_playerDataManager.PlayerData);
            _visualSettingsHandler.ChangeColorVariations(_playerDataManager.PlayerData);

            // Корректировка индексов вариаций с использованием универсального метода
            SetColorVariation(ref _playerDataManager.PlayerData.puckVariationIndex,
            _fieldSetupsSO.FieldSetups[_playerDataManager.PlayerData.fieldSetupIndex].PuckColorVariations.Length,
            _settings.PuckColorPanel);

            SetColorVariation(ref _playerDataManager.PlayerData.firstBatVariationIndex,
            _fieldSetupsSO.FieldSetups[_playerDataManager.PlayerData.fieldSetupIndex].BatColorVariations.Length,
            _settings.FirstPlayerColorPanel);

            SetColorVariation(ref _playerDataManager.PlayerData.secondBatVariationIndex,
            _fieldSetupsSO.FieldSetups[_playerDataManager.PlayerData.fieldSetupIndex].BatColorVariations.Length,
            _settings.SecondPlayerColorPanel);
        }

        private void SetColorVariation(ref int variationIndex, int maxLength, IColorChangePanel colorPanel)
        {
            // Если выходит за рамки 0 и макс длинны
            variationIndex = variationIndex >= maxLength ? maxLength - 1 : variationIndex < 0 ? 0 : variationIndex;

            colorPanel.SetSelectionPanel(variationIndex);
        }

        #endregion

        private void PlayButtonClick()
        {
            _soundPlayer.PlaySound(_buttonClick);
        }

        private void UpdateVisuals()
        {
            _visualSettingsHandler.UpdateFieldImage(_playerDataManager.PlayerData);
            _visualSettingsHandler.ChangeColorVariations(_playerDataManager.PlayerData);

            _settings.FirstPlayerColorPanel.SetSelectionPanel(_playerDataManager.PlayerData.firstBatVariationIndex);
            _settings.SecondPlayerColorPanel.SetSelectionPanel(_playerDataManager.PlayerData.secondBatVariationIndex);
            _settings.PuckColorPanel.SetSelectionPanel(_playerDataManager.PlayerData.puckVariationIndex);
        }

        private void UnsubscribeAll()
        {
            _mainMenu.OnOnePlayerButtonPressed -= MainMenu_OnOnePlayerButtonPressed;
            _mainMenu.OnTwoPlayersButtonPressed -= MainMenu_OnTwoPlayersButtonPressed;
            _mainMenu.OnSettingsButtonPressed -= MainMenu_OnSettingsButtonPressed;
            _mainMenu.OnQuitButtonPressed -= MainMenu_OnQuitButtonPressed;

            _settings.OnMusicVolumeChanged -= SettingsUI_OnMusicVolumeChanged;
            _settings.OnSFXVolumeChanged -= SettingsUI_OnSFXVolumeChanged;
            _settings.OnParticlesToggled -= SettingsUI_OnParticlesTogglePressed;
            _settings.OnVibroToggled -= SettingsUI_OnVibroTogglePressed;

            _settings.FieldChangePanel.OnChangeFieldLeftButtonPressed -= ChangeFieldPanel_OnChangeFieldLeftButtonPressed;
            _settings.FieldChangePanel.OnChangeFieldRightButtonPressed -= ChangeFieldPanel_OnChangeFieldRightButtonPressed;
            _settings.FirstPlayerColorPanel.OnImagePressed -= FirstPlayerColorPanel_OnImagePressed;
            _settings.SecondPlayerColorPanel.OnImagePressed -= SecondPlayerColorPanel_OnImagePressed;
            _settings.PuckColorPanel.OnImagePressed -= PuckColorPanel_OnImagePressed;

            _settings.OnBackButtonPressed -= SettingsUI_OnBackButtonPressed;
        }

        public void Dispose()
        {
            UnsubscribeAll();
        }
    }
}
