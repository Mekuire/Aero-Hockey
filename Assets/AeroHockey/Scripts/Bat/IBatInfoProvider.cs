using UnityEngine;

namespace AeroHockey.Bat
{
    public interface IBatInfoProvider
    {
        Vector2 Position { get; }
        Vector2 Velocity { get; }
    }
}
