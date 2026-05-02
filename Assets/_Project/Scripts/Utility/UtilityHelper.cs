using System.Collections.Generic;
using DG.Tweening;

public static class UtilityHelper
{
    // ──────────────────────────────────────────────
    //  DOTween Registry
    // ──────────────────────────────────────────────
    private static readonly List<Tween> _registeredTweens = new List<Tween>();

    /// <summary>
    /// Đăng ký một Tween để hệ thống tự động pause/resume khi game pause.
    /// Có thể dùng như extension method: myTween.RegisterTween();
    /// </summary>
    public static void RegisterTween(this Tween tween)
    {
        if (tween == null || !tween.IsActive()) return;
        _registeredTweens.Add(tween);
    }

    /// <summary>
    /// Hủy đăng ký một Tween (gọi khi tween không còn cần quản lý).
    /// </summary>
    public static void UnregisterTween(this Tween tween)
    {
        _registeredTweens.Remove(tween);
    }

    public static void PauseRegisteredTweens()
    {
        // Dọn dẹp tween đã chết trước khi xử lý
        _registeredTweens.RemoveAll(t => t == null || !t.IsActive());
        foreach (var tween in _registeredTweens)
            tween.Pause();
    }

    public static void ResumeRegisteredTweens()
    {
        _registeredTweens.RemoveAll(t => t == null || !t.IsActive());
        foreach (var tween in _registeredTweens)
            tween.Play();
    }
}
