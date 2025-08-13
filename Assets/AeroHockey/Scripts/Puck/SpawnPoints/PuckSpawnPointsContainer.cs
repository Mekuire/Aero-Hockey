using UnityEngine;

namespace AeroHockey.Puck
{
    public class PuckSpawnPointsContainer : MonoBehaviour, IPuckSpawnPointsContainer
    {
        [field: SerializeField] public Transform PuckSpawnPoint { get; private set; }
        [field: SerializeField] public Transform PuckSpawnPointUp { get; private set; }
        [field: SerializeField] public Transform PuckSpawnPointDown { get; private set; }
    }
}
