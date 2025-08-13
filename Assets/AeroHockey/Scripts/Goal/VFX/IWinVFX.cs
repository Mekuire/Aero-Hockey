using UnityEngine;

namespace AeroHockey.Goal
{
    public interface IWinVFX
    {
        public void PlayPlayerUpVFX();
        public void PlayPlayerDownVFX();
        public void StopPlayerUpVFX();
        public void StopPlayerDownVFX();
    }
}
