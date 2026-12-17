public class DepartureList : SearchList
{
    public DepartureList(NPCGroupTable table) : base(table)
    {
        foreach (var group in table.npcTable)
        {
            foreach (var npcData in group.npcGroup)
            {
                if(npcData.npcDocumentInventory.HasDocument(DocumentType.BoatTicket))
                    list.Add(npcData.npcDocumentInventory.boatTicket.boatNumber.Value,npcData);
            }
        }
    }
}
