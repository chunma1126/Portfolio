public interface ICheckTarget
{
    public CheckResult CompareTo(ICheckTarget other, NPCData npcData, out CheckReport report);
}