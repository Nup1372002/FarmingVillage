using System;
using UnityEngine;
using UnityEngine.UI;

public class UIInGameScreen : UIScreen
{
    [SerializeField] private Button btnSetting;
    public override void Initialize(UIManager uIManager)
    {
        base.Initialize(uIManager);
        btnSetting.onClick.AddListener(HandleSettingButton);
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
    private void HandleSettingButton()
    {
        Debug.Log("[UIInGameScreen] HandleSettingButton");
        uIManager.OpenPopup<UISettingPopup>();
    }
}