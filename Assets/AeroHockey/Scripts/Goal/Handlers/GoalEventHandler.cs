using AeroHockey.Audio;
using AeroHockey.Bat;
using AeroHockey.Cam;
using AeroHockey.Data;
using AeroHockey.Input;
using AeroHockey.Puck;
using AeroHockey.Score;
using AeroHockey.UI;
using AeroHockey.Vibro;
using UnityEngine;

namespace AeroHockey.Goal
{
    public class GoalEventHandler
    {
        private readonly IGoalHandler _goalsHandler;
        private readonly IUIScoreChanger _uiScoreChanger;
        private readonly IGoalVFX _goalVfxHandler;
        private readonly IWinVFX _winVfxHandler;
        private readonly IPuckHandler _puckHandler;
        private readonly ICameraShake _cameraShake;
        private readonly IBatSpawnPointsContainer _batSpawnPointsContainer;
        private readonly IPuckSpawnPointsContainer _puckSpawnPointsContainer;
        private readonly IPlayerDataManager _playerDataManager;
        private readonly IVibroHandler _vibroHandler;
        private readonly IEndMatchHandler _endMatchHandler;
        private readonly IInputHandler _inputHandler;
        private readonly ISoundFXPlayer _soundPlayer;
        private readonly GoalDataSO _goalDataSO;

        public GoalEventHandler(
            IGoalHandler goalsHandler,
            IUIScoreChanger scoreChanger,
            IGoalVFX goalVfxHandler,
            IWinVFX winVfxHandler,
            IPuckHandler puckRespawner,
            ICameraShake cameraShake,
            IBatSpawnPointsContainer batSpawnPointsContainer,
            IPuckSpawnPointsContainer puckSpawnPointsContainer,
            IPlayerDataManager playerDataManager,
            IVibroHandler vibroHandler,
            IEndMatchHandler endMatchHandler,
            IInputHandler inputHandler,
            ISoundFXPlayer soundPlayer,
            GoalDataSO endMatchSO
            )
        {
            _goalsHandler = goalsHandler;
            _uiScoreChanger = scoreChanger;
            _goalVfxHandler = goalVfxHandler;
            _winVfxHandler = winVfxHandler;
            _puckHandler = puckRespawner;
            _cameraShake = cameraShake;
            _batSpawnPointsContainer = batSpawnPointsContainer;
            _puckSpawnPointsContainer = puckSpawnPointsContainer;
            _playerDataManager = playerDataManager;
            _vibroHandler = vibroHandler;
            _endMatchHandler = endMatchHandler;
            _inputHandler = inputHandler;
            _soundPlayer = soundPlayer;
            _goalDataSO = endMatchSO;
        }

        public void Initialize()
        {
            _goalsHandler.OnFirstScoreChanged += GoalsHandler_OnFirstScoreChanged;
            _goalsHandler.OnSecondScoreChanged += GoalsHandler_OnSecondScoreChanged;

            _goalsHandler.OnMatchStarted += GoalsHandler_OnMatchStarted;
        }

        private void GoalsHandler_OnMatchStarted()
        {
            _inputHandler.Enabled = true;

            _uiScoreChanger.ChangeFirstBatScore(0);
            _uiScoreChanger.ChangeSecondBatScore(0);

            _puckHandler.EnablePuck();
            _puckHandler.RespawnPuck(_puckSpawnPointsContainer.PuckSpawnPoint.position);

            // Disable win vfx
            _winVfxHandler.StopPlayerDownVFX();
            _winVfxHandler.StopPlayerUpVFX();
        }

        private void GoalsHandler_OnFirstScoreChanged(int newScore)
        {
            PerformGeneralOperations();

            if (newScore >= _goalDataSO.ScoreToWin)
            {
                _endMatchHandler.EndMatch(Winner.DownPlayer);
                _puckHandler.DisablePuck();
                _winVfxHandler.PlayPlayerDownVFX();
                _soundPlayer.PlaySound(_goalDataSO.WinClip);
                _inputHandler.Enabled = false;
            }
            else
            {
                _puckHandler.RespawnPuck(_puckSpawnPointsContainer.PuckSpawnPointUp.position);
            }

            _goalVfxHandler.PlayPlayerUpVFX();
            _uiScoreChanger.ChangeFirstBatScore(newScore);
        }

        private void GoalsHandler_OnSecondScoreChanged(int newScore)
        {
            PerformGeneralOperations();

            if (newScore >= _goalDataSO.ScoreToWin)
            {
                _endMatchHandler.EndMatch(Winner.UpPlayer);
                _puckHandler.DisablePuck();
                _winVfxHandler.PlayPlayerUpVFX();
                _soundPlayer.PlaySound(_goalDataSO.WinClip);
                _inputHandler.Enabled = false;
            }
            else
            {
                _puckHandler.RespawnPuck(_puckSpawnPointsContainer.PuckSpawnPointDown.position);
            }

            _goalVfxHandler.PlayPlayerDownVFX();
            _uiScoreChanger.ChangeSecondBatScore(newScore);
        }

        private void PerformGeneralOperations()
        {
            if (_playerDataManager.PlayerData.vibroEnabled)
            {
                _vibroHandler.PerformVibroFeedback();
            }

            _soundPlayer.PlaySound(_goalDataSO.GoalClip);
            _cameraShake.Shake();
        }

        public void Dispose()
        {
            _goalsHandler.OnFirstScoreChanged -= GoalsHandler_OnFirstScoreChanged;
            _goalsHandler.OnSecondScoreChanged -= GoalsHandler_OnSecondScoreChanged;

            _goalsHandler.OnMatchStarted -= GoalsHandler_OnMatchStarted;
        }
    }
}
