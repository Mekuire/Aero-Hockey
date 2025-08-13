using AeroHockey.Input;
using AeroHockey.Puck;
using UnityEngine;

namespace AeroHockey.Bat
{
    public class PvPBatHandler : IBatsHandler
    {
        private PlayerBat _playerOneBat;
        private PlayerBat _playerTwoBat;

        private PlayerBatFactory _playerBatFactory;
        
        private IInputHandler _inputHandler;
        private IPuckInfoProvider _puckInfoProvider;
        private PlayerBatSO _playerBatConfig;
        private AIBatSO _aiBatConfig;
        private BatSpawnPointsContainer _spawnPointsContainer;
        private BatBoundsContainer _batBoundsContainer;
        private BatBoundsContainer _agroBoundsContainer;

        private Sprite _firstBatSprite;
        private Sprite _secondBatSprite;

        private Transform _deffencePoint;
        private float _deffenceRadius;

        public void Initialize(
            IInputHandler inputHandler, 
            IPuckInfoProvider puckInfoProvider,
            Sprite firstBatSprite,
            Sprite secondBatSprite,
            PlayerBat playerBatPrefab, 
            PlayerBatSO playerBatConfig, 
            AIBat aIBatPrefab, 
            AIBatSO aIBatConfig, 
            BatSpawnPointsContainer spawnPointsContainer, 
            BatBoundsContainer boundsContainer,
            BatBoundsContainer agroBoundsContainer,
            Transform deffencePoint,
            float deffenceRadius
            )
        {
            _inputHandler = inputHandler;
            _puckInfoProvider = puckInfoProvider;
            _playerBatConfig = playerBatConfig;
            _aiBatConfig = aIBatConfig;
            _spawnPointsContainer = spawnPointsContainer;
            _batBoundsContainer = boundsContainer;
            _agroBoundsContainer = agroBoundsContainer;
            _firstBatSprite = firstBatSprite;
            _secondBatSprite = secondBatSprite;

            _playerBatFactory = new(playerBatPrefab, _playerBatConfig);
        }

        public void Setup()
        {
            // Создание биты первого игрока
            _playerOneBat = _playerBatFactory.Create(_firstBatSprite, _inputHandler, _batBoundsContainer.BoundsDown, _spawnPointsContainer.BatDownSpawnPoint.position);

            // Создание биты второго игрока
            _playerTwoBat = _playerBatFactory.Create(_secondBatSprite, _inputHandler, _batBoundsContainer.BoundsUp, _spawnPointsContainer.BatUpSpawnPoint.position);
        }

        public void Dispose()
        {
            _playerOneBat.Dispose();
            _playerTwoBat.Dispose();
        }
    }
}

