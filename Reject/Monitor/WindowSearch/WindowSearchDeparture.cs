using VContainer;

public class WindowSearchDeparture : WindowSearch
{
    public override string SearchWindowType => "DEPARTURE";
    
    [Inject] private DepartureList departureList;
    
    protected override NPCData FindNPC(string id) => departureList.GetSearch(id);
}
