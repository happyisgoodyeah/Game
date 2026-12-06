using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PuzzleGame
{
    /// <summary>
    /// 通关结算与向右翻页的表现层。关卡、存档和实体生命周期由 HotfixView 管理。
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class LevelCompletionView : MonoBehaviour
    {
        public enum ViewState { Hidden, Blocking, Result, Covering, Covered, Revealing }

        [SerializeField] private RectTransform safeArea;
        [SerializeField] private RectTransform card;
        [SerializeField] private CanvasGroup resultGroup;
        [SerializeField] private Text title;
        [SerializeField] private Text levelLabel;
        [SerializeField] private Text description;
        [SerializeField] private Text saveLabel;
        [SerializeField] private Text nextLabel;
        [SerializeField] private Button nextButton;
        [SerializeField] private Button returnButton;
        [SerializeField] private Button retryButton;
        [SerializeField] private RectTransform curtain;
        [SerializeField] private Text curtainLabel;
        [SerializeField] private Image dimmer;
        [SerializeField] private float coverDuration = 0.32f;
        [SerializeField] private float revealDuration = 0.38f;

        private float elapsed;
        private float entrance;
        private bool saved;
        private bool hasNext;
        private GameObject previousSelection;
        private Rect previousSafeArea;
        private Vector2Int previousScreen;
        private bool initialized;

        public event Action NextRequested;
        public event Action ReturnRequested;
        public event Action RetrySaveRequested;
        public ViewState State { get; private set; }
        public bool IsCovered => State == ViewState.Covered;
        public bool IsHidden => State == ViewState.Hidden;

        public void Bind(RectTransform safe, RectTransform panel, CanvasGroup group, Text heading,
            Text level, Text body, Text save, Text nextText, Button next, Button back, Button retry,
            RectTransform wipe, Text loading, Image shade)
        {
            safeArea = safe;
            card = panel;
            resultGroup = group;
            title = heading;
            levelLabel = level;
            description = body;
            saveLabel = save;
            nextLabel = nextText;
            nextButton = next;
            returnButton = back;
            retryButton = retry;
            curtain = wipe;
            curtainLabel = loading;
            dimmer = shade;
        }

        private void Awake()
        {
            Initialize();
        }

        public void Initialize()
        {
            if (initialized) return;
            initialized = true;
            nextButton.onClick.AddListener(OnNext);
            returnButton.onClick.AddListener(OnReturn);
            retryButton.onClick.AddListener(OnRetry);
            State = ViewState.Hidden;
        }

        private void OnNext()
        {
            if (State != ViewState.Result || !saved || !hasNext) return;
            SetButtons(false);
            NextRequested?.Invoke();
        }

        private void OnReturn()
        {
            if (State != ViewState.Result) return;
            SetButtons(false);
            ReturnRequested?.Invoke();
        }

        private void OnRetry()
        {
            if (State != ViewState.Result || saved || !retryButton.interactable) return;
            SetButtons(false);
            saveLabel.text = "正在重新保存进度…";
            RetrySaveRequested?.Invoke();
        }

        public void BlockGameplay()
        {
            Initialize();
            previousSelection = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            gameObject.SetActive(true);
            State = ViewState.Blocking;
            resultGroup.gameObject.SetActive(false);
            curtain.gameObject.SetActive(false);
            dimmer.color = Color.clear;
            EventSystem.current?.SetSelectedGameObject(null);
            ApplySafeArea();
        }

        public void Show(int levelNumber, bool nextAvailable, bool progressSaved)
        {
            Initialize();
            gameObject.SetActive(true);
            State = ViewState.Result;
            elapsed = 0;
            entrance = 0;
            hasNext = nextAvailable;
            title.text = nextAvailable ? "拼图完成！" : "全部完成！";
            levelLabel.text = $"第 {levelNumber:00} 关 · 完成";
            description.text = nextAvailable ? "每一块，都找到了自己的位置。" : "所有拼图都已点亮，感谢你的陪伴。";
            nextLabel.text = "下一关  ›";
            nextButton.gameObject.SetActive(nextAvailable);
            returnButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, nextAvailable ? -187 : -116);
            resultGroup.gameObject.SetActive(true);
            resultGroup.alpha = 0;
            curtain.gameObject.SetActive(false);
            SetSaveStatus(progressSaved);
            ApplySafeArea();
        }

        public void SetSaveStatus(bool success)
        {
            saved = success;
            saveLabel.text = success ? "进度已保存" : "进度保存失败，请重试后继续";
            saveLabel.color = success ? new Color32(103, 131, 113, 255) : new Color32(173, 83, 65, 255);
            retryButton.gameObject.SetActive(!success);
            nextButton.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = returnButton, selectOnDown = returnButton };
            returnButton.navigation = new Navigation { mode = Navigation.Mode.Explicit,
                selectOnUp = !success ? retryButton : hasNext ? nextButton : returnButton,
                selectOnDown = !success ? retryButton : hasNext ? nextButton : returnButton };
            retryButton.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = returnButton, selectOnDown = returnButton };
            SetButtons(true);
            Focus(success && hasNext ? nextButton : !success ? retryButton : returnButton);
        }

        public void BeginCover(int nextLevelNumber)
        {
            gameObject.SetActive(true);
            State = ViewState.Covering;
            elapsed = 0;
            SetButtons(false);
            curtainLabel.text = $"第 {nextLevelNumber:00} 关\n新的拼图，正在等你";
            curtain.gameObject.SetActive(true);
            SetCurtainPosition(-1);
            EventSystem.current?.SetSelectedGameObject(null);
        }

        public void Reveal()
        {
            State = ViewState.Revealing;
            elapsed = 0;
            resultGroup.gameObject.SetActive(false);
            dimmer.color = Color.clear;
            SetCurtainPosition(0);
        }

        public void ShowLoadFailure()
        {
            State = ViewState.Result;
            hasNext = false;
            entrance = 1;
            curtain.gameObject.SetActive(false);
            resultGroup.gameObject.SetActive(true);
            resultGroup.alpha = 1;
            card.anchoredPosition = Vector2.zero;
            card.localScale = Vector3.one;
            dimmer.color = new Color(0.19f, 0.22f, 0.19f, 0.65f);
            title.text = "下一关暂时无法打开";
            description.text = "进度已保留，请返回选关后重试。";
            nextButton.gameObject.SetActive(false);
            retryButton.gameObject.SetActive(false);
            returnButton.interactable = true;
            returnButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -116);
            returnButton.navigation = new Navigation { mode = Navigation.Mode.None };
            Focus(returnButton);
        }

        private void Update()
        {
            Advance(Time.unscaledDeltaTime);
            if (previousSafeArea != Screen.safeArea || previousScreen != new Vector2Int(Screen.width, Screen.height))
                ApplySafeArea();
        }

        /// <summary>使用非缩放时间，暂停时仍可完成转场；也供编辑器确定性验证使用。</summary>
        public void Advance(float deltaTime)
        {
            float delta = Mathf.Max(0, deltaTime);
            if (State == ViewState.Result && entrance < 1)
            {
                entrance = Mathf.Min(1, entrance + delta / 0.28f);
                float eased = 1 - Mathf.Pow(1 - entrance, 3);
                resultGroup.alpha = eased;
                card.anchoredPosition = new Vector2(0, Mathf.Lerp(-28, 0, eased));
                card.localScale = Vector3.one * Mathf.Lerp(0.94f, 1, eased);
                dimmer.color = new Color(0.19f, 0.22f, 0.19f, 0.48f * eased);
            }
            if (State != ViewState.Covering && State != ViewState.Revealing) return;
            elapsed += delta;
            float duration = State == ViewState.Covering ? coverDuration : revealDuration;
            float progress = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, duration));
            float smooth = progress * progress * (3 - 2 * progress);
            if (State == ViewState.Covering)
            {
                SetCurtainPosition(smooth - 1);
                if (progress >= 1) State = ViewState.Covered;
            }
            else
            {
                SetCurtainPosition(smooth);
                if (progress >= 1) Hide();
            }
        }

        private void SetCurtainPosition(float screens)
        {
            // 使用归一化锚点移动整页，屏幕宽度变化时无需重新计算像素距离。
            curtain.anchorMin = new Vector2(screens, 0);
            curtain.anchorMax = new Vector2(screens + 1, 1);
            curtain.offsetMin = new Vector2(-2, -2);
            curtain.offsetMax = new Vector2(2, 2);
        }

        private void ApplySafeArea()
        {
            previousSafeArea = Screen.safeArea;
            previousScreen = new Vector2Int(Screen.width, Screen.height);
            Vector2 size = new Vector2(Mathf.Max(1, Screen.width), Mathf.Max(1, Screen.height));
            safeArea.anchorMin = previousSafeArea.min / size;
            safeArea.anchorMax = previousSafeArea.max / size;
            safeArea.offsetMin = safeArea.offsetMax = Vector2.zero;
            Canvas.ForceUpdateCanvases();
            // 结算卡保留完整的按钮和文字，在竖屏及超宽屏内按安全区等比缩小。
            float scale = Mathf.Min(1, (safeArea.rect.width - 32) / 620, (safeArea.rect.height - 32) / 560);
            safeArea.localScale = Vector3.one;
            card.sizeDelta = new Vector2(620, 560);
            card.parent.GetComponent<CanvasGroup>().transform.localScale = Vector3.one * Mathf.Max(0.1f, scale);
        }

        private void SetButtons(bool enabled)
        {
            nextButton.interactable = enabled && saved && hasNext;
            returnButton.interactable = enabled;
            retryButton.interactable = enabled && !saved;
        }

        private static void Focus(Button button)
        {
            if (button.gameObject.activeInHierarchy && EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(button.gameObject);
        }

        public void Hide()
        {
            State = ViewState.Hidden;
            if (previousSelection != null && previousSelection.activeInHierarchy)
                EventSystem.current?.SetSelectedGameObject(previousSelection);
            previousSelection = null;
            gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            State = ViewState.Hidden;
        }

        private void OnDestroy()
        {
            NextRequested = null;
            ReturnRequested = null;
            RetrySaveRequested = null;
        }
    }
}
