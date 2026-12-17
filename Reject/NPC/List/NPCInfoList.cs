
public class NPCInfoList : SearchList
{
    public NPCInfoList(NPCGroupTable table) : base(table)
    {
        foreach (var group in table.npcTable)
        {
            foreach (var npcData in group.npcGroup)
            {
                if(npcData.npcDocumentInventory.HasDocument(DocumentType.IDCard))
                    list.Add(npcData.npcDocumentInventory.idCard.idNumber.Value,npcData);
            }
        }
    }
}
