using UnityEngine;

public class InputBlocker : MonoBehaviour
{
    [SerializeField] private InputReader inputReader;

    public void On()
    {
        inputReader.SetInput(true);
    }
    
    public void Off()
    {
        inputReader.SetInput(false);
    }
}