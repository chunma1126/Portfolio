public enum CheckResult
{
    Correct,//불일치 발견
    SameCategory,//데이터 일치
    NoCorrect//관련 없음.
}

public class CheckComparer
{
    public CheckResult Compare(ICheckTarget[] dataA, ICheckTarget[] dataB, NPCData npcData, out CheckReport report)
    {
        bool foundSameCategory = false;
        report = default;

        foreach (var targetA in dataA)
        {
            foreach (var targetB in dataB)
            {
                CheckResult result = targetA.CompareTo(targetB, npcData, out report);

                if (result == CheckResult.Correct)
                    return CheckResult.Correct;

                if (result == CheckResult.SameCategory)
                    foundSameCategory = true;
            }
        }

        return foundSameCategory ? CheckResult.SameCategory : CheckResult.NoCorrect;
    }
}
