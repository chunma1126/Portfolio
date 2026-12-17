public interface IUseable
{
    public bool CanUse { get; }

    public void Use();
    public void Cancel();
}
