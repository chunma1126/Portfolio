using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct NPCDialogueInfo
{
    public NPCDescriptionType descriptionType;
    public NPCDialogueData dialogueData;
    public List<string> rebuttableInquiries;
    public List<DocumentType> shouldRejectList;
    
    [Space]
    public string specialNPCDialogueID;
    public string specialNPCSpecialDialogueID;
    public string submitItemDialogueID;
  
    public bool CheckShouldRejectDocument(DocumentType documentType)
    {
        return shouldRejectList.Contains(documentType);
    }
}