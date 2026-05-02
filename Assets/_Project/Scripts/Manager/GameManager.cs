using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    public EGameState State { get; private set; }

    [SerializeField] private UIManager uIManager;
    [SerializeField] private DataManager dataManager;
    [SerializeField] private SaveManager saveManager;

    protected override void Awake()
    {
        base.Awake();
    }
    private void Start()
    {
        Initialize();
        LoadGame();
    }
    public void Initialize()
    {
        uIManager.Initialize();
        dataManager.Initialize();
        saveManager.Initialize();
    }
    public void LoadGame()
    {
        SwitchGameState(EGameState.Loading);
        uIManager.ActivateScreen<UISplashScreen>(onActiveComplete: () => ActivateMainMenu());
    }
    public void ActivateMainMenu()
    {
        SwitchGameState(EGameState.MainMenu);
        uIManager.ActivateScreen<UIMainMenuScreen>();
    }
    public void SwitchGameState(EGameState gameState)
    {
        if (State == gameState) return;
        State = gameState;
    }
    public void PauseGame()
    {
        SwitchGameState(EGameState.Pause);
        UtilityHelper.PauseRegisteredTweens();
        uIManager.OpenPopup<UIPausePopup>();
    }
    public void ResumeGame()
    {
        SwitchGameState(EGameState.InGame);
        UtilityHelper.ResumeRegisteredTweens();
        uIManager.ClosePopup<UIPausePopup>();
    }
    public void QuitGame()
    {
        SwitchGameState(EGameState.Exit);
        Application.Quit();
    }
}