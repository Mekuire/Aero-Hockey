using AeroHockey.Bounds;
using System;
using UnityEngine;

namespace AeroHockey.Input
{
    public interface IInputHandler
    {
        void Initialize();
        void Dispose();
        public Vector2? GetTargetPosition(SquareBounds batBounds);
        public bool Enabled { get; set; }

        //public event Action<Vector2> OnTouchOnePerformed;
        //public event Action<Vector2> OnTouchTwoPerformed;
    }
}
