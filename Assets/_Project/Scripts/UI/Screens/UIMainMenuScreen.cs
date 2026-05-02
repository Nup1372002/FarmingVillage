using System;
using UnityEngine;
using UnityEngine.UI;

public class UIMainMenuScreen : UIScreen
{
    [SerializeField] private Button btnStart;
    public override void Initialize(UIManager uIManager)
    {
        base.Initialize(uIManager);
        btnStart.onClick.AddListener(HandleStartGame);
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

    private void HandleStartGame()
    {
        Debug.Log("[UIMainMenuScreen] HandleStartGame");
        uIManager.ActivateScreen<UIInGameScreen>();
    }
}