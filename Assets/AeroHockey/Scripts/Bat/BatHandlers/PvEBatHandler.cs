using AeroHockey.Input;
using AeroHockey.Puck;
using UnityEngine;

namespace AeroHockey.Bat
{
    public class PvEBatHandler : IBatsHandler
    {
        private PlayerBat _playerBat;
        private AIBat _aiBat;

        private PlayerBatFactory _playerBatFactory;
        private AiBatFactory _aiBatFactory;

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
            _aiBatFactory = new(aIBatPrefab, _aiBatConfig);
            _deffencePoint = deffencePoint;
            _deffenceRadius = deffenceRadius;
        }

        public void Setup()
        {
            // Создание биты игрока
            _playerBat = _playerBatFactory.Create(_firstBatSprite, _inputHandler, _batBoundsContainer.BoundsDown, _spawnPointsContainer.BatDownSpawnPoint.position);

            // Создание биты AI
            _aiBat = _aiBatFactory.Create(_secondBatSprite, _puckInfoProvider, _batBoundsContainer.BoundsUp, _agroBoundsContainer.BoundsUp, _spawnPointsContainer.BatUpSpawnPoint.position);
            _aiBat.InitAIController(_deffencePoint, _deffenceRadius);
        }

        public void Dispose()
        {
            // Отписка от Input
            _playerBat.Dispose();

            // Пока ничего
            _aiBat.Dispose();
        }
    }
}
