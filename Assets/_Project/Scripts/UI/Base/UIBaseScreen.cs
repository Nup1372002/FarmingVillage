using System;
using UnityEngine;

public class UIBaseScreen : UIScreen
{
    public override void Initialize(UIManager manager)
    {
        base.Initialize(manager);
    }
    public override void Activate(Action onStart = null, Action onComplete = null)
    {
    }
    public override void Deactivate(Action onComplete = null)
    {
    }
    protected override void OnScreenDestroy()
    {
    }
}