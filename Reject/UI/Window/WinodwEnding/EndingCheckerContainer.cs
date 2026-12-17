using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using VContainer;

public class EndingCheckerContainer
{
    private List<EndingChecker> endingCheckers;
    private ScreenWindowManager screenWindowManager;
    private StoryScenePlayer storyScenePlayer;

    private EndingCheckerContainer(IObjectResolver resolver, ScreenWindowManager screenWindowManager, StoryScenePlayer storyScenePlayer)
    {
        this.screenWindowManager = screenWindowManager;
        this.storyScenePlayer = storyScenePlayer;
        endingCheckers = new List<EndingChecker>(10);

        //TODO : Ending List 여기에 다 넣어줘야 함.
        //endingCheckers.Add(new NoMoneyEndingChecker());
        endingCheckers.Add(new HangerEndingChecker());
        endingCheckers.Add(new DefaultEndingChecker());
        //endingCheckers.Add(new NoTrustEndingChecker());

        foreach (var endingChecker in endingCheckers)
            resolver.Inject(endingChecker);
    }

    public bool TryCheckEnding(out EndingChecker endingChecker)
    {
        endingChecker = null;
        foreach (var item in endingCheckers)
        {
            //TODO : 여러개의 엔딩 조건을 만족하는 경우는 어떻게 처리? 이건 아직 보류..
            if (item.IsTriggered())
            {
                endingChecker = item;
                return true;
            }
        }

        return false;
    }

    public async UniTask OpenEndingWindowAsync(EndingChecker endingChecker)
    {
        if (endingChecker.IsGameOver)
        {
            await storyScenePlayer.PlayAsync(new StoryScene(null, endingChecker.PlayerMonologueKey), default);
            screenWindowManager.Open(WindowType.GameOver);
            return;
        }

        screenWindowManager.Open<WindowEnding>(WindowType.Ending).Play(endingChecker.EndingData);
    }
}