using System;
using DG.Tweening;
using UnityEngine;

public enum UIAnimType
{
    None,
    Fade,
    Slide,
    Scale
}

public enum UISlideDirection
{
    Bottom,
    Top,
    Left,
    Right
}

public static class UIAnimationHelper
{
    public static Tween PlayOpenAnim(
        UIAnimType animType,
        float duration,
        Ease ease,
        RectTransform targetRect,
        CanvasGroup canvasGroup,
        Vector2 onScreenPos,
        UISlideDirection slideDirection,
        RectTransform canvasRect,
        Action onComplete = null)
    {
        switch (animType)
        {
            case UIAnimType.Fade:
                if (canvasGroup != null)
                {
                    canvasGroup.alpha = 0f;
                    return canvasGroup.DOFade(1f, duration).SetEase(ease).OnComplete(() => onComplete?.Invoke());
                }
                break;

            case UIAnimType.Slide:
                if (targetRect != null)
                {
                    targetRect.anchoredPosition = GetOffScreenPosition(onScreenPos, targetRect, canvasRect, slideDirection);
                    return targetRect.DOAnchorPos(onScreenPos, duration).SetEase(ease).OnComplete(() => onComplete?.Invoke());
                }
                break;

            case UIAnimType.Scale:
                if (targetRect != null)
                {
                    targetRect.localScale = Vector3.zero;
                    return targetRect.DOScale(Vector3.one, duration).SetEase(ease).OnComplete(() => onComplete?.Invoke());
                }
                break;
        }

        onComplete?.Invoke();
        return null;
    }

    public static Tween PlayCloseAnim(
        UIAnimType animType,
        float duration,
        Ease ease,
        RectTransform targetRect,
        CanvasGroup canvasGroup,
        Vector2 onScreenPos,
        UISlideDirection slideDirection,
        RectTransform canvasRect,
        Action onComplete = null)
    {
        switch (animType)
        {
            case UIAnimType.Fade:
                if (canvasGroup != null)
                {
                    return canvasGroup.DOFade(0f, duration).SetEase(ease).OnComplete(() => onComplete?.Invoke());
                }
                break;

            case UIAnimType.Slide:
                if (targetRect != null)
                {
                    Vector2 offScreenPos = GetOffScreenPosition(onScreenPos, targetRect, canvasRect, slideDirection);
                    return targetRect.DOAnchorPos(offScreenPos, duration).SetEase(ease).OnComplete(() => onComplete?.Invoke());
                }
                break;

            case UIAnimType.Scale:
                if (targetRect != null)
                {
                    return targetRect.DOScale(Vector3.zero, duration).SetEase(ease).OnComplete(() => onComplete?.Invoke());
                }
                break;
        }

        onComplete?.Invoke();
        return null;
    }

    public static Vector2 GetOffScreenPosition(
        Vector2 onScreenPos,
        RectTransform targetRect,
        RectTransform canvasRect,
        UISlideDirection slideDirection)
    {
        if (canvasRect == null || targetRect == null)
            return onScreenPos;

        float canvasW = canvasRect.rect.width;
        float canvasH = canvasRect.rect.height;
        float targetW = targetRect.rect.width;
        float targetH = targetRect.rect.height;

        return slideDirection switch
        {
            UISlideDirection.Bottom => new Vector2(onScreenPos.x, -canvasH / 2f - targetH),
            UISlideDirection.Top    => new Vector2(onScreenPos.x, canvasH / 2f + targetH),
            UISlideDirection.Left   => new Vector2(-canvasW / 2f - targetW, onScreenPos.y),
            UISlideDirection.Right  => new Vector2(canvasW / 2f + targetW, onScreenPos.y),
            _                       => new Vector2(onScreenPos.x, -canvasH / 2f - targetH),
        };
    }
}
