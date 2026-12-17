using System.Collections.Generic;
using System;

public class DocumentLevelController
{
    private Day day;
        
    private readonly IReadOnlyDictionary<DocumentType, (int day, DocumentLevel level)[]> DOCUMENT_OPEN_INFOS = new Dictionary <DocumentType, (int day, DocumentLevel level)[]>()
    {
        [DocumentType.IDCard] = new[] { (8, DocumentLevel.Level2), (17, DocumentLevel.Level3) },
        [DocumentType.WeaponPermit] = new[] { (9, DocumentLevel.Level2), (18, DocumentLevel.Level3) },
        [DocumentType.EntryPermit] = new[] { (10, DocumentLevel.Level2), (19, DocumentLevel.Level3) },
        [DocumentType.BoatTicket] = new[] { (11, DocumentLevel.Level2), (20, DocumentLevel.Level3) },
        [DocumentType.DispatchOrder] = new[] { (12, DocumentLevel.Level2), (21, DocumentLevel.Level3) },
    };
        
    public DocumentLevelController(Day day)
    {
        this.day = day;
    }
    
    public DocumentLevel GetDocumentLevel(DocumentType documentType)
    {
        DocumentLevel result = DocumentLevel.Level1;

        if (DOCUMENT_OPEN_INFOS.TryGetValue(documentType, out var steps) == false)
            return result;

        foreach (var step in steps)
        {
            if (day.DisplayDay >= step.day)
                result = step.level;
        }
                
        return result;
    }
}