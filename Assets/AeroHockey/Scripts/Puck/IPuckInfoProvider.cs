using System;
using UnityEngine;

namespace AeroHockey.Puck
{
    public interface IPuckInfoProvider
    {
        Vector2 Position { get; }
        Vector2 Velocity { get; }
        bool IsOnField { get; }

        public event Action<Vector2> OnHit;
    }
}
