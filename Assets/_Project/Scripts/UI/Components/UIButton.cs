using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(UIImage))]
public class UIButton : Button, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform buttonTransform;
    [SerializeField] private float scale = 0.9f;
    private Vector3 scaleVector => Vector3.one * scale;
    private Vector3 originalScale;

    protected override void Awake()
    {
        base.Awake();
        if (buttonTransform == null) buttonTransform = GetComponent<RectTransform>();
        originalScale = buttonTransform.localScale;
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        if (!enabled || !interactable) return;
        base.OnPointerDown(eventData);
        buttonTransform.DOScale(scaleVector, 0.1f).SetEase(Ease.Linear);
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        if (!enabled || !interactable) return;
        base.OnPointerUp(eventData);
        buttonTransform.DOScale(originalScale, 0.1f).SetEase(Ease.OutBack);
    }
}