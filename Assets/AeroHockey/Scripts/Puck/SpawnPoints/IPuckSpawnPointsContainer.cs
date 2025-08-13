using UnityEngine;

namespace AeroHockey.Puck
{
    public interface IPuckSpawnPointsContainer
    {
        public Transform PuckSpawnPoint { get; }
        public Transform PuckSpawnPointUp { get; }
        public Transform PuckSpawnPointDown { get; }
    }
}
