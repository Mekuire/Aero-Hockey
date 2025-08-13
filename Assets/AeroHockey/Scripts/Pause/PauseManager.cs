using UnityEngine;

namespace AeroHockey.Pause
{
    public class PauseManager : IPauseManager
    {
        public void Pause()
        {
            Time.timeScale = 0f;
        }

        public void UnPause()
        {
            Time.timeScale = 1f;
        }
    }
}
