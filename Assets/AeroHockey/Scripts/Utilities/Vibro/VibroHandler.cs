using UnityEngine;

namespace AeroHockey.Vibro
{
    public class VibroHandler : IVibroHandler
    {
        public void PerformVibroFeedback()
        {
            Vibration.Vibrate(200);
        }
    }
}
