using AeroHockey.Bounds;
using AeroHockey.Puck;
using UnityEngine;

namespace AeroHockey.Bat
{
    public class AiBatFactory
    {
        private AIBatSO _aiBatConfig;
        private AIBat _aiBatPrefab;

        public AiBatFactory(AIBat aIBatPrefab, AIBatSO aiBatConfig)
        {
            _aiBatPrefab = aIBatPrefab;
            _aiBatConfig = aiBatConfig;
        }

        public AIBat Create(Sprite sprite, IPuckInfoProvider puckInfoProvider, SquareBounds bounds, SquareBounds agroBounds, Vector2 spawnPoint)
        {
            AIBat aiBat = Object.Instantiate(_aiBatPrefab);

            aiBat.Initialize(sprite, puckInfoProvider, bounds, agroBounds,spawnPoint, _aiBatConfig);

            return aiBat;
        }
    }
}
