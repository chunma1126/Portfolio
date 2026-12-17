using UnityEngine.Localization;
using MessagePipe;
using UnityEngine;
using VContainer;

public class FigureItem : MonoBehaviour,IUseable,IBeforePush
{
    private Outline outline;
    
    private IPublisher<LookTargetEvent> lookTargetPublisher;
    private IPublisher<GameEventType> gameEventPublisher;

    [Inject] private ScreenWindowManager screenWindowManager;

    [SerializeField] private LocalizedString itemNameKey;
    [SerializeField] private LocalizedString itemDescriptionKey;

    public bool CanUse => true;
    
    [Inject]
    private void Configure(IPublisher<LookTargetEvent> publisher, IPublisher<GameEventType> eventPublisher)
    {
        lookTargetPublisher = publisher;
        gameEventPublisher = eventPublisher;
    }
    
    private void Awake()
    {
        outline = GetComponent<Outline>();
        outline.displayName = itemNameKey;
    }

    public void Use()
    {
        var window = screenWindowManager.Open<WindowDisplaystand>(WindowType.Displaystand);
        string itemName = itemNameKey.GetLocalizedString();
        string itemDescription = itemDescriptionKey.GetLocalizedString();

        window.SetText(itemName, itemDescription);

        lookTargetPublisher.Publish(new LookTargetEvent { target = transform });
    }
    
    public void Cancel()
    {
        lookTargetPublisher.Publish(default);
        screenWindowManager.Close(WindowType.Displaystand);
    }

    public void BeforePush()
    {
        gameEventPublisher.Publish(GameEventType.ItemBeforePush);
    }
}