using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace AeroHockey.SceneTransition
{
    public class SceneLoader : MonoBehaviour
    {
        [SerializeField] private Image _fadeImage;
        [SerializeField] private LoadingScreenSO _config;
        [SerializeField] private Material _transitionMaterial;

        private static SceneIndexes _nextScene;

        private CancellationTokenSource _cancellationTokenSource;
        private int PropertyId => Shader.PropertyToID("_CutOff");

        public static void LoadScene(SceneIndexes newScene)
        {
            // Индекс новой сцены
            _nextScene = newScene;

            SceneManager.LoadScene((int)SceneIndexes.LoadingScreen, LoadSceneMode.Additive);
        }

        private async void Start()
        {
            DontDestroyOnLoad(gameObject);

            _cancellationTokenSource = new CancellationTokenSource();

            try
            {
                // Загрузка сцены асинхронно
                await LoadNextSceneAsync(_cancellationTokenSource.Token);
            }
            catch (OperationCanceledException)
            {
                Debug.Log("Загрузка сцены отменена");
            }
            finally
            {
                if (this != null)
                {
                    Destroy(gameObject);
                }
            }
        }

        private async UniTask LoadNextSceneAsync(CancellationToken token)
        {
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync((int)_nextScene);

            asyncLoad.allowSceneActivation = false;

            if (_config != null && _transitionMaterial.HasFloat(PropertyId))
            {
                await Fade(_config.FadeOutCurve, _config.Duration, token);
            }

            await UniTask.WaitWhile(() => asyncLoad.isDone, cancellationToken: token);

            token.ThrowIfCancellationRequested();

            asyncLoad.allowSceneActivation = true;

            if (_config != null && _transitionMaterial.HasFloat(PropertyId))
            {
                await Fade(_config.FadeInCurve, _config.Duration, token);
            }
        }

        private async UniTask Fade(AnimationCurve curve, float duration, CancellationToken token)
        {
            float time = 0f;

            // Пока время не истекло
            while (time < duration)
            {
                token.ThrowIfCancellationRequested();

                // Прибавление времени между кадрами
                time += Time.unscaledDeltaTime;

                // Новая прозрачность из кривой
                float alpha = curve.Evaluate(time / duration);

                // Присвоение новой прозрачности
                SetAlpha(alpha);

                // Конец кадра
                await UniTask.Yield(PlayerLoopTiming.Update, token);
            }

            token.ThrowIfCancellationRequested();

            // Присвоение окончательного значения
            SetAlpha(curve.Evaluate(1f));
        }

        private void SetAlpha(float alpha)
        {
            if (_transitionMaterial != null)
            {
                _transitionMaterial.SetFloat(PropertyId, alpha);
            }
        }

        private void OnDestroy()
        {
            // Отмена всех операций при уничтожении объекта
            _cancellationTokenSource?.Cancel();
            _cancellationTokenSource?.Dispose();
        }
    }
}

