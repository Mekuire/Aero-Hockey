using AeroHockey.Input;
using AeroHockey.Puck;
using UnityEngine;

namespace AeroHockey.Bat
{
    public interface IBatsHandler
    {
        void Initialize
        (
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
        );

        void Setup();

        void Dispose();
    }
}
