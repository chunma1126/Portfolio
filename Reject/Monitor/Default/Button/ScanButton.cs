using UnityEngine;
using VContainer;

public class ScanButton : MonitorButton
{
    [Inject] private Scanner scanner;
    
    [SerializeField] [Range(0, 0.1f)] private float scanInterval = 0.1f;
    [SerializeField] private SFXPlayer enterSound;

    protected override void OnClick()
    {
        enterSound.Play();
        scanner.Scan(scanInterval).Forget();
    }
}