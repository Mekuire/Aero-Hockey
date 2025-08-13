namespace AeroHockey.Audio
{
    public interface IAmbientMusicManager
    {
        public void Pause(float duration = 0f);
        public void UnPause(float duration = 0f);

        public void PlayNextClip();

        public void ChangeClipPlayingMode(ClipsPlayingMode clipsPlayingMode);
    }
}
