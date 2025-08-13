using AeroHockey.Audio;
using AeroHockey.Data;
using AeroHockey.Pool;
using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

namespace AeroHockey.Puck
{
    public class PuckHandler : IPuckHandler
    {
        private readonly HockeyPuck _currentPuck;
        private readonly ParticleSystem _hitPrefab;
        private readonly Sprite _sprite;
        private readonly PuckSO _puckConfig;
        private readonly PuckRespawnSO _puckRespawnConfig;

        private readonly ISoundFXPlayer _soundPlayer;
        private readonly AudioClipsSO _hitClipsSO;
        private readonly AudioClipSO _respawnClipSO;
        private readonly IPlayerDataManager _playerDataManager;
        private ObjectPool<ParticleSystem> _hitParticlesPool;

        public IPuckInfoProvider PuckInfoProvider => _currentPuck;

        public PuckHandler(HockeyPuck puckPrefab, ParticleSystem hitPrefab, Sprite sprite, PuckSO puckConfig, PuckRespawnSO puckRespawnConfig, ISoundFXPlayer soundPlayer, AudioClipsSO hitClips, AudioClipSO respawnClip, IPlayerDataManager playerDataManager)
        {
            _currentPuck = Object.Instantiate(puckPrefab);
            _sprite = sprite;
            _puckConfig = puckConfig;
            _puckRespawnConfig = puckRespawnConfig;
            _soundPlayer = soundPlayer;
            _hitClipsSO = hitClips;
            _respawnClipSO = respawnClip;
            _playerDataManager = playerDataManager;
            _hitPrefab = hitPrefab;
        }

        public void Initialize()
        {
            _currentPuck.Initialize(_sprite, _puckConfig, _puckRespawnConfig);
            _hitParticlesPool = new(_hitPrefab, 5);
            _currentPuck.OnHit += Puck_OnHit;
        }

        private void Puck_OnHit(Vector2 point)
        {
            _soundPlayer.PlayRandomSound(_hitClipsSO);

            if (_playerDataManager.PlayerData.particlesEnabled)
            {
                ParticleSystem hitParticle = _hitParticlesPool.Get();
                hitParticle.transform.position = point;
                hitParticle.Play();
                ReturnToPool(hitParticle, hitParticle.main.duration + 0.1f).Forget();
            }
        }

        private async UniTaskVoid ReturnToPool(ParticleSystem particle, float duration)
        {
            CancellationToken token = particle.GetCancellationTokenOnDestroy();

            await UniTask.WaitForSeconds(duration);

            token.ThrowIfCancellationRequested();

            _hitParticlesPool.Return(particle);
        }

        public void RespawnPuck(Vector2 position)
        {
            _soundPlayer.PlaySound(_respawnClipSO, delay: 1.2f);
            _currentPuck.PerformRespawnEffect(position).Forget();
        }

        public void DisablePuck()
        {
            _currentPuck.Disable();
        }

        public void EnablePuck()
        {
            _currentPuck.Enable();
        }

        public void Dispose()
        {
            if (_currentPuck != null)
            {
                _currentPuck.OnHit -= Puck_OnHit;

                _currentPuck.Dispose();
            }
        }
    }
}
