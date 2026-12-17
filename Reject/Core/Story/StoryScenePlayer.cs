using UnityEngine.Localization.Settings;
using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

public struct StoryScene
{
    public string imagePath;
    public string monologueKey;

    public StoryScene(string imagePath, string monologueKey)
    {
        this.imagePath = imagePath;
        this.monologueKey = monologueKey;
    }
}

public class StoryScenePlayer
{
    private const char SENTENCE_SEPARATOR = '|';

    private ScreenWindowManager screenWindowManager;
    private InGamePlayerDialogueController playerDialogueController;

    public StoryScenePlayer(ScreenWindowManager screenWindowManager, InGamePlayerDialogueController playerDialogueController)
    {
        this.screenWindowManager = screenWindowManager;
        this.playerDialogueController = playerDialogueController;
    }

    private async UniTask ShowImageAsync(string imagePath)
    {
        WindowStoryImage window = screenWindowManager.Open<WindowStoryImage>(WindowType.StoryImage);
        window.SetData(Resources.Load<Sprite>(imagePath));
        await window.WaitForClose;
        screenWindowManager.Close(WindowType.StoryImage);
    }

    private async UniTask PlayMonologueAsync(string monologueKey, CancellationToken token)
    {
        string text = await LocalizationSettings.StringDatabase.GetLocalizedStringAsync(Local.PHONE_TABLE, monologueKey).Task;
        await playerDialogueController.PlayMonologueAsync(new DialogueContentWrapper(text.Split(SENTENCE_SEPARATOR)), token);
    }

    public async UniTask PlayAsync(StoryScene scene, CancellationToken token)
    {
        if (!string.IsNullOrEmpty(scene.imagePath))
            await ShowImageAsync(scene.imagePath);

        if (!string.IsNullOrEmpty(scene.monologueKey))
            await PlayMonologueAsync(scene.monologueKey, token);
    }
}
