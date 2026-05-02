using System;
using DG.Tweening;
using UnityEngine;

public class UISplashScreen : UIScreen
{
    public override void Initialize(UIManager manager)
    {
        base.Initialize(manager);
    }
    public override void Activate(Action onStart = null, Action onComplete = null)
    {
        DOVirtual.DelayedCall(3f, () =>
        {
            onComplete?.Invoke();
        });
    }
    public override void Deactivate(Action onComplete = null)
    {
        onComplete?.Invoke();
    }
    protected override void OnScreenDestroy()
    {
    }
}