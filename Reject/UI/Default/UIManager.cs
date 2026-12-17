using System;
using UnityEngine;
using Utils;
using VContainer;

public class UIManager : MonoBehaviour
{
    private CanvasGroup bottomLayerGroup;

    [SerializeField] private SerializableDictionary<WindowLayer,Transform> windowParent;
    [SerializeField] private InputReader inputReader;
    [SerializeField] private WindowBase[] windows;
    
    public ScreenWindowManager ScreenWindowManager { get; private set; }

    [Inject]
    private void Configure(IObjectResolver resolver)
    {
        ScreenWindowManager ??= new ScreenWindowManager(windows, windowParent, resolver);
    }

    private void Awake()
    {
        Transform bottomLayer = windowParent[WindowLayer.Bottom];
        if (!bottomLayer.TryGetComponent(out bottomLayerGroup))
            bottomLayerGroup = bottomLayer.gameObject.AddComponent<CanvasGroup>();

        inputReader.OnEscapeEvent += OpenSettingWindow;
        inputReader.OnInteractLockEvent += HandleInteractLock;
    }

    private void OnDestroy()
    {
        inputReader.OnEscapeEvent -= OpenSettingWindow;
        inputReader.OnInteractLockEvent -= HandleInteractLock;
        ScreenWindowManager.Dispose();
    }

    private void HandleInteractLock(bool isLocked)
    {
        bottomLayerGroup.blocksRaycasts = !isLocked;
    }

    private void OpenSettingWindow()
    {
        if (ScreenWindowManager.IsAlreadyOpenWindow(WindowType.Setting))
            ScreenWindowManager.Close(WindowType.Setting);
        else
            ScreenWindowManager.Open(WindowType.Setting);
    }
}