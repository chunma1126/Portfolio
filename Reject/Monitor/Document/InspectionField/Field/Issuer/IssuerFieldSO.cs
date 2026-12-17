using UnityEngine;

public abstract class IssuerFieldSO : InspectionFieldSO<bool>
{
    private const string TYPO_SUFFIX = "_TYPO";
    protected abstract string Key { get; }
    
    [SerializeField] private string key;
    [SerializeField] protected SymbolFieldSO symbolField;
        
    public override string ValueString => Value ? Key + TYPO_SUFFIX : Key;
    public SymbolFieldSO Symbol => symbolField;
    
    private void OnValidate()
    {
        key = Key;
    }
    
    public override bool IsSameCategory(InspectionFieldSO other)
    {
        if (!base.IsSameCategory(other) || other.GetType() != GetType())
            return false;
                
        return symbolField.IsSameCategory((other as IssuerFieldSO).Symbol);
    }
}