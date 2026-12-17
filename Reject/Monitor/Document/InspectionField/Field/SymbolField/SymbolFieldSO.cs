public abstract class SymbolFieldSO : SpriteFieldSO
{
    public override bool IsSameCategory(InspectionFieldSO other)
        => base.IsSameCategory(other) && other.GetType() == GetType();
}