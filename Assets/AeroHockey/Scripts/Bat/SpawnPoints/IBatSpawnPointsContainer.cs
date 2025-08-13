using UnityEngine;

namespace AeroHockey.Bat
{
    public interface IBatSpawnPointsContainer
    {
        public Transform BatDownSpawnPoint { get; }
        public Transform BatUpSpawnPoint { get; }
    }
}
