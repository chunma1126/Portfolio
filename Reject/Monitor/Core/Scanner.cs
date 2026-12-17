using Cysharp.Threading.Tasks;
using System.Linq;
using UnityEngine;
using Utils;

public class Scanner
{
    private Checker checker;
    private GameObject monitorController;
    private PlayerHandController playerHandController;
    private InputReader inputReader;

    public Scanner(Checker checker, GameObject monitorController, PlayerHandController playerHandController, InputReader inputReader)
    {
        this.inputReader = inputReader;
        this.checker = checker;
        this.monitorController = monitorController;
        this.playerHandController = playerHandController;
    }
    
    public void Scan()
    {
        Scan(0).Forget();
    }
    
    public async UniTaskVoid Scan(float scanInterval)
    {
        if (inputReader.IsCancelLocked)
            return;

        if (checker.IsShow)
        {
            ColorLog.Log("스캔이 이미 실행중 입니다.");
            return;
        }
        
        const int batchSize = 4;
            
        var scanBoxes = monitorController.GetComponentsInChildren<ScanBox>();
        
        var sortedBoxes = scanBoxes
            .OrderByDescending(b => b.transform.position.x)
            .ToArray();
        
        
        int roundCount = Mathf.CeilToInt(sortedBoxes.Length / (float)batchSize);
        for (int r = 0; r < roundCount; r++)
        {
            int start = r * batchSize;
            int end = Mathf.Min(start + batchSize, sortedBoxes.Length);
            if (r > 0)
                await UniTask.WaitForSeconds(scanInterval);
            for (int j = start; j < end; j++)
                sortedBoxes[j].Scan();
        }
        playerHandController.Use(checker);
    }
}