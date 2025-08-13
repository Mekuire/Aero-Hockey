using AeroHockey.Extensions;
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace AeroHockey.Audio
{
    public class AmbientMusicManager : IAmbientMusicManager
    {
        private readonly AudioSource _audioSource;
        private readonly AudioClipsSO _audioClipsSO;
        private ClipsPlayingMode _clipsPlayingMode;

        private CancellationTokenSource _nextClipCancellationTokenSource;
        private CancellationTokenSource _pauseCancellationTokenSource;

        private readonly List<int> _clipsIndexesList;

        private int _currentClipIndex;
        private bool _isPaused;

        public AmbientMusicManager(AudioSource audioSource, AudioClipsSO audioClipsSO, ClipsPlayingMode clipsPlayingMode, int startClipIndex = 0)
        {
            _audioClipsSO = audioClipsSO;
            _clipsPlayingMode = clipsPlayingMode;
            _audioSource = audioSource;

            _audioSource.outputAudioMixerGroup = _audioClipsSO.MixerGroup;
            _currentClipIndex = Math.Clamp(startClipIndex, 0, _audioClipsSO.Clips.Length);

            _nextClipCancellationTokenSource = new CancellationTokenSource();
            _pauseCancellationTokenSource = new();

            _clipsIndexesList = new();
        }

        public void Pause(float duration = 0f)
        {
            PauseAudioSource(duration).Forget();
        }

        public void UnPause(float duration = 0f)
        {
            UnPauseAudioSource(duration);
        }

        public void ChangeClipPlayingMode(ClipsPlayingMode clipsPlayingMode)
        {
            _clipsPlayingMode = clipsPlayingMode;
        }

        public void PlayNextClip()
        {
            switch (_clipsPlayingMode)
            {
                case ClipsPlayingMode.Repeat:
                    SetupAndPlayClip(0);
                    break;

                case ClipsPlayingMode.Next:
                    SetupAndPlayClip(+1);
                    break;

                case ClipsPlayingMode.Random:
                    HandleRandomClip();
                    break;
            }
        }

        private void SetupAndPlayClip(int delta)
        {
            _nextClipCancellationTokenSource.Cancel();
            _nextClipCancellationTokenSource.Dispose();
            _nextClipCancellationTokenSource = new CancellationTokenSource();

            _audioSource.Stop();
            _isPaused = true;

            int clipCount = _audioClipsSO.Clips.Length;
            _currentClipIndex = (_currentClipIndex + delta + clipCount) % clipCount;
            _audioSource.clip = _audioClipsSO.Clips[_currentClipIndex];

            _audioSource.Play();
            _isPaused = false;

            PlayNextClipAfterCurrentEnds(_nextClipCancellationTokenSource.Token).Forget();
        }

        private void HandleRandomClip()
        {
            if (_clipsIndexesList.Count == 0)
            {
                for (int i = 0; i < _audioClipsSO.Clips.Length; i++)
                {
                    _clipsIndexesList.Add(i);
                }
            }

            int nextIndex = _clipsIndexesList.GetRandomElement();

            int delta = nextIndex - _currentClipIndex;

            SetupAndPlayClip(delta);
            Debug.Log(delta);
            
            _clipsIndexesList.Remove(nextIndex);
        }

        private async UniTaskVoid PauseAudioSource(float duration)
        {
            _pauseCancellationTokenSource.Cancel();
            _pauseCancellationTokenSource.Dispose();
            _pauseCancellationTokenSource = new CancellationTokenSource();

            await ChangeVolumeSmoothly(1f, 0f, duration, _pauseCancellationTokenSource.Token);

            _audioSource.Pause();
            _isPaused = true;
        }

        private void UnPauseAudioSource(float duration)
        {
            _pauseCancellationTokenSource.Cancel();
            _pauseCancellationTokenSource.Dispose();
            _pauseCancellationTokenSource = new CancellationTokenSource();

            _audioSource.UnPause();
            _isPaused = false;

            ChangeVolumeSmoothly(0f, 1f, duration, _pauseCancellationTokenSource.Token).Forget();
        }

        private async UniTaskVoid PlayNextClipAfterCurrentEnds(CancellationToken cancellationToken)
        {
            using CancellationTokenSource linkedCts =
            CancellationTokenSource.CreateLinkedTokenSource(
            cancellationToken, _audioSource.GetCancellationTokenOnDestroy());

            CancellationToken linkedToken = linkedCts.Token;

            float passedTime = 0f;
            float clipTime = _audioSource.clip.length;

            while (passedTime <= clipTime)
            {
                linkedToken.ThrowIfCancellationRequested();

                if (!_isPaused) passedTime += Time.unscaledDeltaTime;

                await UniTask.Yield();
            }

            linkedToken.ThrowIfCancellationRequested();

            Debug.Log("Clip is ended, start playing new clip");
            PlayNextClip();
        }

        private async UniTask ChangeVolumeSmoothly(float nominalStartVolume, float targetVolume, float duration, CancellationToken cancellationToken)
        {
            using CancellationTokenSource linkedCts =
            CancellationTokenSource.CreateLinkedTokenSource(
            cancellationToken, _audioSource.GetCancellationTokenOnDestroy());

            CancellationToken linkedToken = linkedCts.Token;

            float startVolume = _audioSource.volume;

            float difference = Mathf.Abs(targetVolume - nominalStartVolume);
            float nominalDifference = Mathf.Abs(startVolume - nominalStartVolume);

            float passedTime = (nominalDifference / difference) * duration;
            
            while (passedTime <= duration)
            {
                linkedToken.ThrowIfCancellationRequested();

                passedTime += Time.unscaledDeltaTime;
                float newVolume = Mathf.MoveTowards(nominalStartVolume, targetVolume, passedTime / duration);
                
                _audioSource.volume = newVolume;
                await UniTask.Yield();
            }

            linkedToken.ThrowIfCancellationRequested();

            _audioSource.volume = targetVolume;
        }
    }

    public enum ClipsPlayingMode
    {
        Repeat,
        Next,
        Random
    }
}
