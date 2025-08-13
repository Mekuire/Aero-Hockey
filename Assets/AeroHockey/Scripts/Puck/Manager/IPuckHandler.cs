using UnityEngine;

namespace AeroHockey.Puck
{
    public interface IPuckHandler
    {
        public void RespawnPuck(Vector2 position);
        public void DisablePuck();
        public void EnablePuck();
    }
}
