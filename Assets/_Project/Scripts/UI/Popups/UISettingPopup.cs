using System;
using UnityEngine;
using UnityEngine.UI;

public class UISettingPopup : UIPopup
{
    [SerializeField] private Button btnBackHome;
    public override void Initialize(UIManager manager)
    {
        base.Initialize(manager);
        btnBackHome.onClick.AddListener(HandleBackHome);
    }

    public override void Open(Action onOpenStart = null, Action onOpenComplete = null, Action onClose = null)
    {
        base.Open(onOpenStart, onOpenComplete, onClose);
    }

    public override void Close(Action onCloseComplete = null)
    {
        base.Close(onCloseComplete);
    }

    private void HandleBackHome()
    {
        Debug.Log("[UISettingPopup] HandleBackHome");
        uIManager.ActivateScreen<UIMainMenuScreen>();
        uIManager.ClosePopup(this);
    }
}