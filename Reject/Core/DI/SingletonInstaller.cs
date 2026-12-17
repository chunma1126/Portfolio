using VContainer.Unity;
using VContainer;

public class SingletonInstaller : IInstaller
{
    public void Install(IContainerBuilder builder)
    {
        builder.Register<Day>(Lifetime.Singleton);
        builder.Register<FineData>(Lifetime.Singleton);
        builder.Register<MoneyData>(Lifetime.Singleton);
        builder.Register<ToDayScoreCounter>(Lifetime.Singleton);
        builder.Register<ToDayNPCCounter>(Lifetime.Singleton);
        builder.Register<StoryManager>(Lifetime.Singleton);
        builder.Register<StoryScenePlayer>(Lifetime.Singleton);
        builder.Register<PhoneCallWaiter>(Lifetime.Singleton);
        builder.Register<EventScheduler>(Lifetime.Singleton);
        builder.RegisterBuildCallback(container => container.Resolve<EventScheduler>());
        builder.Register<DocumentLevelController>(Lifetime.Singleton);
        
        //Search info
        builder.Register<NPCInfoList>(Lifetime.Singleton);
        builder.Register<DepartureList>(Lifetime.Singleton);
        builder.Register<SearchItemList>(Lifetime.Singleton);
        
        builder.Register<ItemInspectionList>(Lifetime.Singleton);
        builder.Register<EndingCheckerContainer>(Lifetime.Singleton);
        
        builder.Register<PlayerInventory>(Lifetime.Singleton);
        builder.Register<PlayerHunger>(Lifetime.Singleton);
        builder.Register<TodayShoppingList>(Lifetime.Singleton);
        builder.Register<MouseModeController>(Lifetime.Singleton);
        builder.Register<TutorialRecord>(Lifetime.Singleton);
        builder.Register<JudgmentController>(Lifetime.Singleton);
        
        builder.Register<BriefingPhase>(Lifetime.Singleton).As<GamePhase>().AsSelf();
        builder.Register<InspectionPhase>(Lifetime.Singleton).As<GamePhase>().AsSelf();
        builder.Register<PostInspectionPhase>(Lifetime.Singleton).As<GamePhase>().AsSelf();
        builder.Register<TitlePhase>(Lifetime.Singleton).As<GamePhase>().AsSelf();
        
        builder.Register(container => container.Resolve<MonitorController>().Scanner, Lifetime.Singleton);
        builder.Register(container => container.Resolve<UIManager>().ScreenWindowManager, Lifetime.Singleton);
        builder.Register(container => container.Resolve<MonitorController>().MonitorWindowManager, Lifetime.Singleton);
                
        builder.RegisterEntryPoint<NPCFlow>(Lifetime.Singleton).AsSelf();
    }
}