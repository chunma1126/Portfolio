using VContainer.Unity;
using Unity.Cinemachine;
using UnityEngine;
using VContainer;

public class GameLifetimeScope : LifetimeScope
{
    [SerializeField] private NPCGroupTable npcTable;
    [SerializeField] private DateFieldSO todayDateField;
    [SerializeField] private NPCRandomConfig npcRandomConfig;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterComponentInHierarchy<InGameNPCDialogueBox>().AsImplementedInterfaces().AsSelf();
        builder.RegisterComponentInHierarchy<InGamePlayerDialogueController>();
        //builder.RegisterComponentInHierarchy<InGamePlayerDialogueBox>().AsImplementedInterfaces().AsSelf();
        
        builder.RegisterComponentInHierarchy<NPC>();
        builder.RegisterComponentInHierarchy<UIManager>();
        builder.RegisterComponentInHierarchy<CCTVMonitor>();
        builder.RegisterComponentInHierarchy<PhaseManager>();
        builder.RegisterComponentInHierarchy<ButtonPanel>();
        builder.RegisterComponentInHierarchy<AudioManager>();
        builder.RegisterComponentInHierarchy<MonitorController>();
        builder.RegisterComponentInHierarchy<ChannelController>();
        builder.RegisterComponentInHierarchy<ItemPropChannel>();
        
        builder.RegisterComponentInHierarchy<PlayerAutoAnimator>();
        builder.RegisterComponentInHierarchy<PlayerHandController>();
        builder.RegisterComponentInHierarchy<PlayerCameraController>();
        builder.RegisterComponentInHierarchy<CinemachineBrain>();
        
        builder.RegisterComponentInHierarchy<InGameDialogueController>();
        builder.RegisterComponentInHierarchy<CRTMonitorMaterialController>();
        
        builder.RegisterInstance(Instantiate(npcTable));
        builder.RegisterInstance(todayDateField);
        builder.RegisterInstance(npcRandomConfig);
        
        new EventInstaller().Install(builder);
        new SingletonInstaller().Install(builder);
                
        builder.RegisterBuildCallback(container =>
        {
            foreach (var outline in FindObjectsByType<Outline>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                container.Inject(outline);
        });
    }
}