using Cysharp.Threading.Tasks;
using MessagePipe;
using System;
using UnityEngine;
using VContainer;

public class MealPlayer : MonoBehaviour
{
    private IDisposable phoneEndSubscription;

    [Inject] private PlayerHunger playerHunger;
    [Inject] private StoryScenePlayer storyScenePlayer;
    [Inject] private EndingCheckerContainer endingCheckerContainer;

    [SerializeField] private FoodUseEffect foodUseEffect;
    [SerializeField] private SFXPlayer hungerSound;

    [Inject]
    private void Configure(ISubscriber<GameEventType> subscriber)
    {
        phoneEndSubscription = subscriber.Subscribe(GameEventType.PhoneDialogueEnd, HandlePhoneDialogueEnd);
    }

    private void OnDestroy()
    {
        phoneEndSubscription?.Dispose();
    }

    private void HandlePhoneDialogueEnd()
    {
        PlayMealAsync().Forget();
    }

    private async UniTaskVoid PlayMealAsync()
    {
        PlayerHunger.MealResult mealResult = playerHunger.TakeMealResult();
        if (mealResult == PlayerHunger.MealResult.None)
            return;

        bool hasEaten = mealResult == PlayerHunger.MealResult.Ate;
        if (!hasEaten)
            hungerSound.Play();

        if (endingCheckerContainer.TryCheckEnding(out EndingChecker endingChecker))
        {
            await endingCheckerContainer.OpenEndingWindowAsync(endingChecker);
            return;
        }

        if (hasEaten)
            foodUseEffect.Play();

        string monologueKey = hasEaten ? PlayerHunger.MEAL_ATE_MONOLOGUE : PlayerHunger.MEAL_HUNGRY_MONOLOGUE;
        await storyScenePlayer.PlayAsync(new StoryScene(null, monologueKey), destroyCancellationToken);
    }
}
