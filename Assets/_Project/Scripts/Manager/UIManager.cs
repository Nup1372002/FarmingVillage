using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Unity.Collections;

#if UNITY_EDITOR
using UnityEditor;
[CustomEditor(typeof(UIManager))]
public class UIManagerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        UIManager script = (UIManager)target;

        GUILayout.Space(10);
        if (GUILayout.Button("Get All Canvas Scalers", GUILayout.Height(25)))
        {
            script.GetCanvasScalers();
        }
    }
}
#endif
public class UIManager : Singleton<UIManager>
{
    [SerializeField] private Canvas canvas;
    public RectTransform CanvasRect => canvas != null ? canvas.GetComponent<RectTransform>() : null;
    [SerializeField] private CanvasScaler[] canvasScalers;
    [SerializeField] private RectTransform screenContainer;
    [SerializeField] private RectTransform popupContainer;
    [SerializeField] private UITransfer transfer;
    [SerializeField, ReadOnly] private UIScreen currentScreen;
    [SerializeField, ReadOnly] private List<UIPopup> popupStack = new();

    protected override void Awake()
    {
        base.Awake();
        popupStack = new List<UIPopup>();
        UpdateCanvasScaler();
    }
    public void Initialize()
    {
        transfer.Initialize();
    }

    private Vector2 _lastResolution;

    private void Update()
    {
        // Kiểm tra nếu độ phân giải thay đổi (ví dụ: xoay màn hình hoặc gập/mở điện thoại như Z Fold)
        if (Screen.width != _lastResolution.x || Screen.height != _lastResolution.y)
        {
            _lastResolution = new Vector2(Screen.width, Screen.height);
            UpdateCanvasScaler();
        }
    }

#if UNITY_EDITOR
    public void GetCanvasScalers()
    {
        canvasScalers = GetComponentsInChildren<CanvasScaler>(true);
        // Đánh dấu object đã thay đổi để Unity lưu lại
        EditorUtility.SetDirty(this);
        Debug.Log($"[UIManager] Found {canvasScalers.Length} CanvasScalers.");
    }

    private void OnValidate()
    {
        UpdateCanvasScaler();
    }
#endif

    private void UpdateCanvasScaler()
    {
        if (canvasScalers == null || canvasScalers.Length == 0) return;

        float match = IsIpad() ? 1f : 0f;
        foreach (var scaler in canvasScalers)
        {
            if (scaler != null)
            {
                scaler.matchWidthOrHeight = match;
            }
        }
    }

    public bool IsIpad()
    {
        float aspectRatio = (float)Screen.height / Screen.width;
        // iPad is 4:3 (~1.33), while most phones are 16:9 (~1.77) or taller.
        return aspectRatio < 1.5f;
    }
    public bool Transfer(Action onStart = null, Action onMid = null, Action onEnd = null)
    {
        if (transfer != null)
        {
            transfer.Transfer(onStart, onMid, onEnd);
            return true;
        }
        else
        {
            onStart?.Invoke();
            onMid?.Invoke();
            onEnd?.Invoke();
            return false;
        }
    }

    public T SwitchScene<T>(EScreen screen, Action onActiveStart = null, Action onActiveComplete = null, Action onDeactiveComplete = null) where T : UIScreen
    {
        return ActivateScreen<T>(screen, onActiveStart, onActiveComplete, onDeactiveComplete);
    }
    public T ActivateScreen<T>(Action onActiveStart = null, Action onActiveComplete = null, Action onDeactiveComplete = null, bool useTransfer = true) where T : UIScreen
    {
        if (useTransfer)
        {
            Transfer(onMid: () => InternalActivateScreen<T>(onActiveStart, onActiveComplete, onDeactiveComplete));
            return currentScreen as T;
        }

        return InternalActivateScreen<T>(onActiveStart, onActiveComplete, onDeactiveComplete);
    }

    public T ActivateScreen<T>(EScreen screen, Action onActiveStart = null, Action onActiveComplete = null, Action onDeactiveComplete = null, bool useTransfer = true) where T : UIScreen
    {
        string path = EScreenHelper.GetPath(screen);
        if (string.IsNullOrEmpty(path))
        {
            Debug.LogError($"[UIManager] No path defined for screen: {screen}");
            return null;
        }

        if (useTransfer)
        {
            Transfer(onMid: () => InternalActivateScreen(path, onActiveStart, onActiveComplete, onDeactiveComplete));
            return currentScreen as T;
        }

        InternalActivateScreen(path, onActiveStart, onActiveComplete, onDeactiveComplete);
        return currentScreen as T;
    }

    private void InternalActivateScreen(string path, Action onActiveStart = null, Action onActiveComplete = null, Action onDeactiveComplete = null)
    {
        if (screenContainer == null)
        {
            Debug.LogError("[UIManager] Cannot find screen container.");
            return;
        }

        if (currentScreen != null)
        {
            currentScreen.Deactivate(onDeactiveComplete);
            Destroy(currentScreen.gameObject);
        }

        UIScreen prefab = Resources.Load<UIScreen>(path);
        if (prefab == null)
        {
            Debug.LogError($"[UIManager] Cannot find screen prefab at path: {path}");
            return;
        }

        currentScreen = Instantiate(prefab, screenContainer != null ? screenContainer : transform);
        currentScreen.name = prefab.name;
        currentScreen.Initialize(this);
        currentScreen.Activate(onActiveStart, onActiveComplete);
    }

    private T InternalActivateScreen<T>(Action onActiveStart = null, Action onActiveComplete = null, Action onDeactiveComplete = null) where T : UIScreen
    {
        if (screenContainer == null)
        {
            Debug.LogError("[UIManager] Cannot find screen container.");
            return null;
        }

        if (currentScreen != null)
        {
            currentScreen.Deactivate(onDeactiveComplete);
            Destroy(currentScreen.gameObject);
        }
        string path = $"UI/Screens/{typeof(T).Name}";
        T prefab = Resources.Load<T>(path);
        if (prefab == null)
        {
            Debug.LogError($"[UIManager] Cannot find screen prefab with name {typeof(T).Name} in Resources.");
            return null;
        }

        currentScreen = Instantiate(prefab, screenContainer != null ? screenContainer : transform);
        currentScreen.name = typeof(T).Name;
        currentScreen.Initialize(this);
        currentScreen.Activate(onActiveStart, onActiveComplete);

        return currentScreen as T;
    }

    public T GetCurrentScreen<T>() where T : UIScreen
    {
        return currentScreen as T;
    }

    public void RemovePopup(UIPopup popup)
    {
        if (popupStack.Contains(popup))
        {
            popupStack.Remove(popup);
        }
    }

    public T OpenPopup<T>(Action onOpenStart = null, Action onOpenComplete = null, Action onClose = null) where T : UIPopup
    {
        if (popupContainer == null)
        {
            Debug.LogError("[UIManager] Cannot find popup container.");
            return null;
        }
        T existingPopup = GetPopup<T>();
        if (existingPopup != null)
        {
            ClosePopup(existingPopup);
        }
        string path = $"UI/Popups/{typeof(T).Name}";
        T prefab = Resources.Load<T>(path);
        if (prefab == null)
        {
            Debug.LogError($"[UIManager] Cannot find popup prefab with name {typeof(T).Name} in Resources.");
            return null;
        }

        T popup = Instantiate(prefab, popupContainer);
        popup.name = typeof(T).Name;
        popup.Initialize(this);
        popup.Open(onOpenStart, onOpenComplete, onClose);
        popupStack.Add(popup);

        return popup;
    }

    public T GetPopup<T>() where T : UIPopup
    {
        return popupStack.Find(p => p is T) as T;
    }

    public void ClosePopup(UIPopup popup, Action onCloseComplete = null)
    {
        if (popup == null) return;

        popup.Close(() =>
        {
            onCloseComplete?.Invoke();
            RemovePopup(popup);
            if (popup != null && popup.gameObject != null)
            {
                Destroy(popup.gameObject);
            }
        });
    }

    public void ClosePopup<T>(Action onHideComplete = null) where T : UIPopup
    {
        T popup = GetPopup<T>();
        if (popup != null)
        {
            ClosePopup(popup, onHideComplete);
        }
    }

    public void CloseAllPopup()
    {
        for (int i = popupStack.Count - 1; i >= 0; i--)
        {
            if (popupStack[i] != null)
            {
                ClosePopup(popupStack[i]);
            }
        }
        popupStack.Clear();
    }

}
