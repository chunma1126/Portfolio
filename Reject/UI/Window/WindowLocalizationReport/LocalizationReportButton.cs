using System;
using MessagePipe;
using VContainer;

public class LocalizationReportButton : ButtonBase
{
    private DescriptionData descriptionData;
    private IDisposable dialogueSubscription;

    [Inject] private ScreenWindowManager screenWindowManager;
    
    [Inject]
    private void Configure(ISubscriber<DialogueChannel, IDialogueContent> subscriber)
    {
        dialogueSubscription = subscriber.Subscribe(DialogueChannel.Npc, HandleSetDescription);
    }

    protected override void OnDestroy()
    {
        dialogueSubscription?.Dispose();
        base.OnDestroy();
    }

    private void HandleSetDescription(IDialogueContent descriptionData)
    {
        this.descriptionData = descriptionData as DescriptionData;
    }
    
    public override void OnClick()
    {
        string key = descriptionData.GetKeyName();
        var window = screenWindowManager.Open<WindowLocalizationReport>(WindowType.LocalizationReport);
        
        window.AddKey(key);
    }
}