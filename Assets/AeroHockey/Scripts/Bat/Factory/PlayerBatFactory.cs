using AeroHockey.Bounds;
using AeroHockey.Input;
using System;
using UnityEngine;

namespace AeroHockey.Bat
{
    public class PlayerBatFactory
    {
        private PlayerBatSO _playerBatConfig;
        private PlayerBat _playerBatPrefab;

        public PlayerBatFactory(PlayerBat playerBatPrefab, PlayerBatSO playerBatConfig)
        {
            _playerBatPrefab = playerBatPrefab;
            _playerBatConfig = playerBatConfig;
        }

        public PlayerBat Create(Sprite sprite, IInputHandler inputHandler, SquareBounds bounds, Vector2 spawnPoint)
        {
            PlayerBat playerBat = UnityEngine.Object.Instantiate(_playerBatPrefab);

            playerBat.Initialize(sprite, inputHandler, spawnPoint, _playerBatConfig.Speed, _playerBatConfig.CollideForceMultiplier, bounds);

            return playerBat;
        }
    }
}
