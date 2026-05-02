using System;
using UnityEngine;

public class UIPausePopup : UIPopup
{
    public override void Initialize(UIManager manager)
    {
        base.Initialize(manager);
    }

    public override void Open(Action onOpenStart = null, Action onOpenComplete = null, Action onClose = null)
    {
        base.Open(onOpenStart, onOpenComplete, onClose);
    }

    public override void Close(Action onCloseComplete = null)
    {
        base.Close(onCloseComplete);
    }
}