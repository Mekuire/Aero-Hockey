namespace AeroHockey.Audio
{
    public interface ISoundFXPlayer
    {
        public void PlaySound(AudioClipSO audioClipSO, float volume = 1f, float delay = 0f);
        public void PlayRandomSound(AudioClipsSO audioClipsSO, float volume = 1f, float delay = 0f);
    }
}
