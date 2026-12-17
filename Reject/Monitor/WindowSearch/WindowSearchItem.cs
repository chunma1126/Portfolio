using VContainer;

public class WindowSearchItem : WindowSearch
{
    public override string SearchWindowType => "ITEM";
    
    [Inject] private SearchItemList searchItemList;
    
    protected override NPCData FindNPC(string id) => searchItemList.GetSearch(id);
}
