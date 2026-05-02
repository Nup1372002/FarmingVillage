using System;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UITransfer : MonoBehaviour
{
    [SerializeField] private Image transferImage;
    [SerializeField] private float fadeDuration = 1f;
    public void Initialize()
    {
        if (transferImage == null) return;
        transferImage.gameObject.SetActive(false);
    }
    public void Transfer(Action onStart = null, Action onMid = null, Action onEnd = null)
    {
        if (transferImage == null) return;

        // Reset trạng thái
        transferImage.gameObject.SetActive(true);
        Color c = transferImage.color;
        c.a = 0;
        transferImage.color = c;

        // Sequence: Start -> FadeIn -> Mid -> FadeOut -> End
        Sequence sequence = DOTween.Sequence();

        sequence.AppendCallback(() => onStart?.Invoke())        // Bắt đầu
                .Append(transferImage.DOFade(1f, fadeDuration)) // Mờ dần vào
                .AppendCallback(() => onMid?.Invoke())          // Được một nửa
                .Append(transferImage.DOFade(0f, fadeDuration)) // Mờ dần ra
                .AppendCallback(() => onEnd?.Invoke())          // Kết thúc
                .OnComplete(() =>
                {
                    transferImage.gameObject.SetActive(false);
                });
    }
}