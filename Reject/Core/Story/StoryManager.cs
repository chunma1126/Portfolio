using System.Collections.Generic;

public static class StoryBranch
{
    public const string DEFAULT = "";
    public const string VERA = "Vera";
    public const string VERA_EVIDENCE = "VeraEvidence";
}

public class StoryManager
{
    public const int VERA_NPC_ID = 10000;

    private static readonly string[] BRANCH_PRIORITY = { StoryBranch.VERA_EVIDENCE, StoryBranch.VERA };

    private readonly HashSet<string> ENTERED_BRANCHES = new HashSet<string> { StoryBranch.VERA };

    public void Enter(string branch)
    {
        ENTERED_BRANCHES.Add(branch);
    }

    public bool Has(string branch)
    {
        return ENTERED_BRANCHES.Contains(branch);
    }

    public List<string> GetActiveBranches()
    {
        List<string> activeBranches = new List<string>();
        foreach (string branch in BRANCH_PRIORITY)
        {
            if (Has(branch))
                activeBranches.Add(branch);
        }
        return activeBranches;
    }
}