using System;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

public abstract class UIPopup : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector fields
    // ──────────────────────────────────────────────
    protected UIManager uIManager;

    [Header("Animation")]
    [SerializeField] protected UIAnimType animType = UIAnimType.Scale;
    [SerializeField] protected float animDuration = 0.3f;
    [SerializeField] protected Ease openEase = Ease.OutBack;
    [SerializeField] protected Ease closeEase = Ease.InBack;

    [Header("Slide")]
    [ShowIf("animType", UIAnimType.Slide)]
    [SerializeField] protected UISlideDirection slideDirection = UISlideDirection.Bottom;

    [Header("References")]
    [SerializeField] protected Button closeButton;
    [SerializeField] protected RectTransform popupRect;

    // ──────────────────────────────────────────────
    //  Runtime state
    // ──────────────────────────────────────────────
    protected Action onCloseAction;
    protected CanvasGroup canvasGroup;

    private Tween _activeTween;
    private Vector2 _onScreenPos;
    private RectTransform _canvasRect;

    // ──────────────────────────────────────────────
    //  Unity callbacks
    // ──────────────────────────────────────────────
    protected virtual void Awake()
    {
        // Chỉ add CanvasGroup khi dùng anim Fade
        if (animType == UIAnimType.Fade)
        {
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        // Lưu vị trí on-screen từ prefab (đã được designer set sẵn)
        if (popupRect != null)
            _onScreenPos = popupRect.anchoredPosition;
    }

    protected virtual void Start()
    {
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(() =>
            {
                uIManager.ClosePopup(this, onCloseAction);
            });
        }
    }

    // ──────────────────────────────────────────────
    //  Public API
    // ──────────────────────────────────────────────
    public virtual void Initialize(UIManager manager)
    {
        this.uIManager = manager;
        _canvasRect = manager.CanvasRect;
    }

    /// <summary>
    /// Mở popup với anim tương ứng.
    /// Override để thêm logic riêng, gọi base.Open() để giữ anim mặc định.
    /// </summary>
    public virtual void Open(Action onOpenStart = null, Action onOpenComplete = null, Action onClose = null)
    {
        onCloseAction = onClose;
        onOpenStart?.Invoke();
        gameObject.SetActive(true);
        PlayOpenAnim(onOpenComplete);
    }

    /// <summary>
    /// Đóng popup với anim tương ứng, sau đó deactivate.
    /// Override để thêm logic riêng, gọi base.Close() để giữ anim mặc định.
    /// </summary>
    public virtual void Close(Action onCloseComplete = null)
    {
        PlayCloseAnim(() =>
        {
            gameObject.SetActive(false);
            onCloseComplete?.Invoke();
        });
    }

    protected virtual void OnPopupDestroy() { }

    // ──────────────────────────────────────────────
    //  Animation (private — baked vào Open/Close)
    // ──────────────────────────────────────────────
    private void PlayOpenAnim(Action onComplete)
    {
        KillActiveTween();

        if (animType == UIAnimType.Slide || animType == UIAnimType.Scale)
        {
            if (!ValidatePopupRect()) { onComplete?.Invoke(); return; }
        }

        _activeTween = UIAnimationHelper.PlayOpenAnim(
            animType,
            animDuration,
            openEase,
            popupRect,
            canvasGroup,
            _onScreenPos,
            slideDirection,
            _canvasRect,
            onComplete
        );
    }

    private void PlayCloseAnim(Action onComplete)
    {
        KillActiveTween();

        if (animType == UIAnimType.Slide || animType == UIAnimType.Scale)
        {
            if (!ValidatePopupRect()) { onComplete?.Invoke(); return; }
        }

        _activeTween = UIAnimationHelper.PlayCloseAnim(
            animType,
            animDuration,
            closeEase,
            popupRect,
            canvasGroup,
            _onScreenPos,
            slideDirection,
            _canvasRect,
            onComplete
        );
    }

    private void KillActiveTween()
    {
        if (_activeTween != null && _activeTween.IsActive())
            _activeTween.Kill();
    }

    private bool ValidatePopupRect()
    {
        if (popupRect != null) return true;
        Debug.LogWarning($"[UIPopup] {name}: popupRect is null — assign it in the Inspector for Slide/Scale animation.");
        return false;
    }

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void OnDestroy()
    {
        KillActiveTween();
        OnPopupDestroy();
    }
}
