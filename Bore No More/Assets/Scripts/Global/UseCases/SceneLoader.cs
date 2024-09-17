using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Global.UseCases
{

    public class SceneLoader : MonoBehaviour
    {
        #region Singleton

        public static SceneLoader Instance { get; private set; }

        #endregion

        #region Fields

        [SerializeField] private float _transitionDuration = 1f;
        private bool _isLoadingScene;
        private CanvasGroup _fadeCanvasGroup;

        #endregion


        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeFadeCanvas();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void LoadScene(string sceneName)
        {
            if (_isLoadingScene)
                return;

            StartCoroutine(LoadSceneCoroutine(sceneName));
        }

        public void ReloadCurrentScene()
        {
            LoadScene(SceneManager.GetActiveScene().name);
        }


        private void InitializeFadeCanvas()
        {
            GameObject fadeCanvasObj = new GameObject("FadeCanvas");
            fadeCanvasObj.transform.SetParent(transform);

            Canvas canvas = fadeCanvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1000;

            RectTransform canvasRectTransform = fadeCanvasObj.GetComponent<RectTransform>();
            if (canvasRectTransform == null)
            {
                canvasRectTransform = fadeCanvasObj.AddComponent<RectTransform>();
            }
            canvasRectTransform.anchorMin = Vector2.zero;
            canvasRectTransform.anchorMax = Vector2.one;
            canvasRectTransform.anchoredPosition = Vector2.zero;
            canvasRectTransform.sizeDelta = Vector2.zero;

            _fadeCanvasGroup = fadeCanvasObj.AddComponent<CanvasGroup>();
            _fadeCanvasGroup.alpha = 0f;

            GameObject fadeImageObj = new GameObject("FadeImage");
            fadeImageObj.transform.SetParent(fadeCanvasObj.transform, false);

            RectTransform imageRectTransform = fadeImageObj.AddComponent<RectTransform>();
            imageRectTransform.anchorMin = Vector2.zero;
            imageRectTransform.anchorMax = Vector2.one;
            imageRectTransform.anchoredPosition = Vector2.zero;
            imageRectTransform.sizeDelta = Vector2.zero;

            UnityEngine.UI.Image image = fadeImageObj.AddComponent<UnityEngine.UI.Image>();
            image.color = Color.black;
        }

        private IEnumerator LoadSceneCoroutine(string sceneName)
        {
            _isLoadingScene = true;

            yield return StartCoroutine(Fade(1f));

            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
            while (!asyncLoad.isDone)
            {
                yield return null;
            }

            yield return StartCoroutine(Fade(0f));

            _isLoadingScene = false;
        }

        private IEnumerator LoadSceneCoroutine(string sceneName, bool isFadingOut)
        {
            _isLoadingScene = true;

            if (isFadingOut)
            {
                yield return StartCoroutine(Fade(1f));
            }

            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
            while (!asyncLoad.isDone)
            {
                yield return null;
            }

            if (!isFadingOut)
            {
                yield return StartCoroutine(Fade(0f));
            }

            _isLoadingScene = false;
        }



        private IEnumerator Fade(float targetAlpha)
        {
            float startAlpha = _fadeCanvasGroup.alpha;
            float elapsedTime = 0f;

            while (elapsedTime < _transitionDuration)
            {
                elapsedTime += Time.deltaTime;
                _fadeCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsedTime / _transitionDuration);
                yield return null;
            }

            _fadeCanvasGroup.alpha = targetAlpha;
        }

    }
}


