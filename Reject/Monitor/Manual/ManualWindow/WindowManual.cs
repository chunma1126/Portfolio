using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;

public class WindowManual : WindowMonitorBase
{
    private ISetManualLineList setManualLineList;
    private List<ManualFolder> manualFolders;

    [Inject] private Day day;
    
    [SerializeField] private GameObject manualFolderPrefab;
    [SerializeField] private RectTransform manualFolderParent;
    [SerializeField] private SFXPlayer selectSound;
        
    protected override void OnDestroy()
    {
        foreach (var folder in manualFolders)
        {
            folder.OnShowEvent -= HandleOtherFolderHide;
        }
        base.OnDestroy();
    }
    
    private void HandleOtherFolderHide()
    {
        foreach (var folder in manualFolders)
            folder.Hide();
    }
    
    public async UniTaskVoid Init()
    {
        setManualLineList = GetComponentInChildren<ISetManualLineList>();
        var data = await DataManager.GetManualData();
        
        foreach (var folder in data)
        {
            foreach (var subFolder in folder.Value)
            {
                for (var i = subFolder.Value.Count - 1; i >= 0; i--)
                {
                    ManualLine currentLine = subFolder.Value[i];
                    bool isOverwrite = subFolder.Value.Exists(otherLine =>
                        currentLine.lineId == otherLine.lineId &&
                        currentLine.openDay < otherLine.openDay &&
                        otherLine.openDay <= day.CurrentDay);

                    if (isOverwrite)
                    {
                        subFolder.Value.RemoveAt(i);
                    }
                }
            }
        }
        
        manualFolders = new List<ManualFolder>(5);
        foreach (var item in data)
        {
            var newFolder = Instantiate(manualFolderPrefab,manualFolderParent).GetComponentInChildren<ManualFolder>();
            newFolder.OnShowEvent += HandleOtherFolderHide;
            newFolder.Init(item.Key,day.CurrentDay,item.Value,setManualLineList,selectSound);
            manualFolders.Add(newFolder);
        }
    }
}