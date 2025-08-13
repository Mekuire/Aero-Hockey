using UnityEngine;

namespace AeroHockey.Collisions
{
    /// <summary>
    /// Represents the data for a collision, including direction and force.
    /// </summary>
    public readonly struct CollideInfo
    {
        /// <summary>
        /// The direction of the collision.
        /// </summary>
        public readonly Vector2 Direction;

        /// <summary>
        /// The force of the collision.
        /// </summary>
        public readonly float Force;

        /// <summary>
        /// Initializes a new instance of the <see cref="CollideInfo"/> struct.
        /// </summary>
        /// <param name="direction">The direction of the collision.</param>
        /// <param name="force">The force of the collision.</param>
        public CollideInfo(Vector2 direction, float force)
        {
            Direction = direction;
            Force = force;
        }

        //public Vector2 this[string key] => Direction;

        /// <summary>
        /// Returns a string representation of the collision data.
        /// </summary>
        public override string ToString()
        {
            return $"Direction: {Direction}, Force: {Force}";
        }
    }
}
