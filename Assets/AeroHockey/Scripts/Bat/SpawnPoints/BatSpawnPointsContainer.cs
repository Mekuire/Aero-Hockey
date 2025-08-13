using UnityEngine;

namespace AeroHockey.Bat
{
    public class BatSpawnPointsContainer : MonoBehaviour, IBatSpawnPointsContainer
    {
        [field: SerializeField] public Transform BatDownSpawnPoint { get; private set; }
        [field: SerializeField] public Transform BatUpSpawnPoint { get; private set; }
    }
}
