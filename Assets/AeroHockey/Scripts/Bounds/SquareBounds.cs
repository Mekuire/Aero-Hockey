using System;
using UnityEngine;

namespace AeroHockey.Bounds
{
    [Serializable]
    public struct SquareBounds
    {
        [field: SerializeField] public Transform Up { get; private set; }
        [field: SerializeField] public Transform Down { get; private set; }
        [field: SerializeField] public Transform Left { get; private set; }
        [field: SerializeField] public Transform Right { get; private set; }

        public readonly bool IsInBounds(Vector2 point)
        {
            return IsInHorizontalBounds(point) && IsInVericalBounds(point);
        }

        public readonly bool IsInVericalBounds(Vector2 point, float additiveDistance = 0f)
        {
            return point.y >= Down.position.y + -additiveDistance &&
                   point.y <= Up.position.y + additiveDistance;
        }

        public readonly bool IsInHorizontalBounds(Vector2 point, float additiveDistance = 0f)
        {
            return point.x <= Right.position.x + additiveDistance &&
                   point.x >= Left.position.x + -additiveDistance;
        }
    }
}
