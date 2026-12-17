using UnityEngine;

public class Map : MonoBehaviour,IUseable
{
    private UseableProbFocus useableProbFocus;

    public bool CanUse { get; } = true;
    
    private void Awake()
    {
        useableProbFocus = GetComponent<UseableProbFocus>();    
    }
    
    public void Use()
    {
        useableProbFocus.Enter();
    }
    
    public void Cancel()
    {
        useableProbFocus.Exit();
    }
}
