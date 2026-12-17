using System.Collections.Generic;

public class TutorialRecord
{
    private readonly HashSet<TutorialType> SHOWN_SET = new HashSet<TutorialType>();

    public bool Has(TutorialType type)
    {
        return SHOWN_SET.Contains(type);
    }

    public bool TryRecord(TutorialType type)
    {
        return SHOWN_SET.Add(type);
    }
}
