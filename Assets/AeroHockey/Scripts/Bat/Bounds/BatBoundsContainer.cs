using AeroHockey.Bounds;
using UnityEngine;

namespace AeroHockey.Bat
{
    public class BatBoundsContainer : MonoBehaviour
    {
        [field: SerializeField] public SquareBounds BoundsUp { get; private set; }
        [field: SerializeField] public SquareBounds BoundsDown { get; private set; }
    }
}
