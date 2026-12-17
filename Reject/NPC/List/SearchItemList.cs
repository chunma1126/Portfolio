public class SearchItemList : SearchList
{
    public SearchItemList(NPCGroupTable table) : base(table)
    {
        foreach (var group in table.npcTable)
        {
            foreach (var npcData in group.npcGroup)
            {
                if(npcData.npcDocumentInventory.HasDocument(DocumentType.WeaponPermit))
                    list.Add(npcData.npcDocumentInventory.weaponPermit.weaponPermitNumber.Value,npcData);

                if(npcData.npcSearchInfo.exportPermitNumber != null)
                    list.Add(npcData.npcSearchInfo.exportPermitNumber.Value,npcData);
            }
        }
    }
}