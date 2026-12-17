public struct TrustEvent
{
    public bool isPositive;
    public int amount;
    public TrustLogType type;

    public TrustEvent(bool isPositive, int amount, TrustLogType type)
    {
        this.isPositive = isPositive;
        this.amount = amount;
        this.type = type;
    }
}