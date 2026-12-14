
namespace PixeLadder.EasyTransition
{
    using System;
    using System.Collections;
    using UnityEngine;
    using UnityEngine.SceneManagement;
    using UnityEngine.UI;
    using UnityEngine.Events;

    [DisallowMultipleComponent]
    public class SceneTransitioner : MonoBehaviour
    {
        public static SceneTransitioner Instance { get; private set; }

        [Header("Canvas Configuration")]
        [SerializeField] private Image transitionImagePrefab;

        [SerializeField]
        private RenderMode canvasRenderMode = RenderMode.ScreenSpaceOverlay;

        [SerializeField] private Camera targetCamera;
        [SerializeField] private int canvasSortingOrder = 999;
        [SerializeField] private bool blockUIInteraction = true;

        [Header("Default Settings")]
        [SerializeField] private TransitionEffect defaultTransition;

        [Header("Events")]
        public UnityEvent OnTransitionStart = new UnityEvent();
        public UnityEvent OnFadeOutComplete = new UnityEvent();
        public UnityEvent OnSceneLoaded = new UnityEvent();
        public UnityEvent OnFadeInStart = new UnityEvent();
        public UnityEvent OnTransitionFinished = new UnityEvent();

        private Canvas transitionCanvas;

        // Imagem das transições normais
        private Image transitionImageInstance;

        // Imagem independente do Fade de abertura
        private Image introImageInstance;

        private CanvasGroup canvasGroup;

        public bool IsTransitioning { get; private set; }

        private bool introIsPlaying;

        private static readonly int RectSizeID =
            Shader.PropertyToID("_RectSize");

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);

                InitializeCanvas();
                InitializeEvents();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void InitializeEvents()
        {
            OnTransitionStart ??= new UnityEvent();
            OnFadeOutComplete ??= new UnityEvent();
            OnSceneLoaded ??= new UnityEvent();
            OnFadeInStart ??= new UnityEvent();
            OnTransitionFinished ??= new UnityEvent();
        }

        private void InitializeCanvas()
        {
            GameObject canvasGO = new GameObject("TransitionCanvas");

            canvasGO.transform.SetParent(transform);

            transitionCanvas = canvasGO.AddComponent<Canvas>();
            transitionCanvas.renderMode = canvasRenderMode;
            transitionCanvas.sortingOrder = canvasSortingOrder;

            canvasGO.AddComponent<CanvasScaler>();
            canvasGO.AddComponent<GraphicRaycaster>();

            canvasGroup = canvasGO.AddComponent<CanvasGroup>();
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;

            // Imagem da transição normal
            transitionImageInstance = CriarImagem(canvasGO.transform);

            // Imagem exclusiva do Fade de abertura
            introImageInstance = CriarImagem(canvasGO.transform);
        }

        private Image CriarImagem(Transform pai)
        {
            Image imagem = Instantiate(transitionImagePrefab, pai);

            RectTransform rect = imagem.rectTransform;

            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = new Vector2(6000f, 6000f);
            rect.anchoredPosition = Vector2.zero;

            imagem.gameObject.SetActive(false);

            return imagem;
        }

        private void LateUpdate()
        {
            UpdateVRCamera();
        }

        // =========================================
        // TRANSIÇÃO DE ABERTURA
        // =========================================

        public void PlayIntro(TransitionEffect effect)
        {
            if (introIsPlaying || effect == null)
                return;

            if (effect.transitionMaterial == null)
            {
                Debug.LogError(
                    "O Transition Material do efeito não foi atribuído."
                );
                return;
            }

            introIsPlaying = true;

            introImageInstance.gameObject.SetActive(true);

            if (canvasGroup != null && blockUIInteraction)
                canvasGroup.blocksRaycasts = true;

            introImageInstance.rectTransform.sizeDelta =
                new Vector2(600f, 600f);

            Material materialInstance =
                new Material(effect.transitionMaterial);

            Canvas.ForceUpdateCanvases();

            Rect rect = introImageInstance.rectTransform.rect;

            materialInstance.SetVector(
                RectSizeID,
                new Vector4(rect.width, rect.height, 0, 0)
            );

            effect.SetEffectProperties(materialInstance);

            materialInstance.SetFloat("_Cutoff", 1f);

            introImageInstance.material = materialInstance;

            StartCoroutine(
                IntroRoutine(effect, materialInstance)
            );
        }

        private IEnumerator IntroRoutine(
            TransitionEffect effect,
            Material materialInstance)
        {
            OnTransitionStart?.Invoke();
            OnFadeInStart?.Invoke();

            yield return effect.AnimateIn(introImageInstance);

            introImageInstance.gameObject.SetActive(false);

            Destroy(materialInstance);

            introIsPlaying = false;

            if (!IsTransitioning && canvasGroup != null)
                canvasGroup.blocksRaycasts = false;

            OnTransitionFinished?.Invoke();
        }

        // =========================================
        // TRANSIÇÕES NORMAIS
        // =========================================

        public void LoadScene(
            string sceneName,
            TransitionEffect effect = null)
        {
            StartTransitionRoutine(sceneName, -1, null, effect);
        }

        public void LoadScene(
            int buildIndex,
            TransitionEffect effect = null)
        {
            StartTransitionRoutine(null, buildIndex, null, effect);
        }

        public void PlayTransition(
            Action onMidPoint = null,
            TransitionEffect effect = null)
        {
            StartTransitionRoutine(null, -1, onMidPoint, effect);
        }

        private void StartTransitionRoutine(
            string sceneName,
            int sceneIndex,
            Action midPointAction,
            TransitionEffect effect)
        {
            if (IsTransitioning)
                return;

            TransitionEffect usedEffect =
                effect != null ? effect : defaultTransition;

            if (usedEffect == null)
            {
                Debug.LogError(
                    "[SceneTransitioner] No transition effect assigned.",
                    this
                );
                return;
            }

            if (usedEffect.transitionMaterial == null)
            {
                Debug.LogError(
                    "O Transition Material do efeito não foi atribuído."
                );
                return;
            }

            StartCoroutine(
                TransitionRoutine(
                    sceneName,
                    sceneIndex,
                    midPointAction,
                    usedEffect
                )
            );
        }

        private IEnumerator TransitionRoutine(
            string sceneName,
            int sceneIndex,
            Action midPointAction,
            TransitionEffect effect)
        {
            IsTransitioning = true;

            transitionImageInstance.gameObject.SetActive(true);

            if (canvasGroup != null && blockUIInteraction)
                canvasGroup.blocksRaycasts = true;

            transitionImageInstance.rectTransform.sizeDelta =
                new Vector2(600f, 600f);

            OnTransitionStart?.Invoke();

            Material materialInstance =
                new Material(effect.transitionMaterial);

            Canvas.ForceUpdateCanvases();

            Rect rect = transitionImageInstance.rectTransform.rect;

            materialInstance.SetVector(
                RectSizeID,
                new Vector4(rect.width, rect.height, 0, 0)
            );

            effect.SetEffectProperties(materialInstance);

            transitionImageInstance.material = materialInstance;

            // FADE OUT
            yield return effect.AnimateOut(transitionImageInstance);

            OnFadeOutComplete?.Invoke();

            transitionImageInstance.rectTransform.sizeDelta =
                new Vector2(6000f, 6000f);

            // CARREGAMENTO DA CENA
            if (!string.IsNullOrEmpty(sceneName) || sceneIndex >= 0)
            {
                AsyncOperation op =
                    !string.IsNullOrEmpty(sceneName)
                    ? SceneManager.LoadSceneAsync(sceneName)
                    : SceneManager.LoadSceneAsync(sceneIndex);

                yield return op;

                OnSceneLoaded?.Invoke();

                UpdateVRCamera();
            }

            // PONTO INTERMEDIÁRIO
            midPointAction?.Invoke();

            if (effect.MiddleDelay > 0)
                yield return new WaitForSecondsRealtime(effect.MiddleDelay);
            else
                yield return null;

            transitionImageInstance.rectTransform.sizeDelta =
                new Vector2(600f, 600f);

            OnFadeInStart?.Invoke();

            // FADE IN
            yield return effect.AnimateIn(transitionImageInstance);

            // FINALIZAÇÃO
            transitionImageInstance.gameObject.SetActive(false);

            Destroy(materialInstance);

            IsTransitioning = false;

            if (!introIsPlaying && canvasGroup != null)
                canvasGroup.blocksRaycasts = false;

            OnTransitionFinished?.Invoke();
        }

        // =========================================
        // CÂMERA
        // =========================================

        private void UpdateVRCamera()
        {
            if (transitionCanvas != null &&
                (canvasRenderMode == RenderMode.ScreenSpaceCamera ||
                 canvasRenderMode == RenderMode.WorldSpace))
            {
                Camera cam =
                    targetCamera != null
                    ? targetCamera
                    : Camera.main;

                if (cam != null &&
                    transitionCanvas.worldCamera != cam)
                {
                    transitionCanvas.worldCamera = cam;

                    transitionCanvas.planeDistance =
                        cam.nearClipPlane + 0.01f;

                    Canvas.ForceUpdateCanvases();
                }
            }
        }

        // =========================================
        // SOM GLOBAL
        // =========================================

        public void PlayGlobalSound(AudioClip clip)
        {
            if (clip != null &&
                TryGetComponent(out AudioSource source))
            {
                source.PlayOneShot(clip);
            }
        }

        [RuntimeInitializeOnLoadMethod(
            RuntimeInitializeLoadType.SubsystemRegistration
        )]
        private static void ResetStatics()
        {
            Instance = null;
        }
    }
}
