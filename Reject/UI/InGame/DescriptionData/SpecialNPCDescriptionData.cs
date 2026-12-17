using UnityEngine;

public class SpecialNPCSelectData
{
    public DescriptionData playerContent;
    public SpecialNPCDescriptionData next;
    public string eventId;
}

public class SpecialNPCDescriptionData
{
    public DescriptionData npcContent;
    public SpecialNPCSelectData[] playerSelectDataList;
    public Sprite npcImage;

    public bool HasChoices => playerSelectDataList != null && playerSelectDataList.Length > 0;
}
