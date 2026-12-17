using VContainer;

public class WindowSearchNPCInfo : WindowSearch
{
    public override string SearchWindowType => "NPC_INFO";
    
    [Inject] private NPCInfoList npcInfoList;
    
    protected override NPCData FindNPC(string id) => npcInfoList.GetSearch(id);
}