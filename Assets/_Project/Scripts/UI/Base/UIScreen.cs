using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class UIScreen : MonoBehaviour
{
    protected UIManager uIManager;
    public virtual void Initialize(UIManager manager)
    {
        this.uIManager = manager;
    }
    public abstract void Activate(Action onStart = null, Action onComplete = null);

    public abstract void Deactivate(Action onComplete = null);

    protected abstract void OnScreenDestroy();
    private void OnDestroy()
    {
        OnScreenDestroy();
    }
}
