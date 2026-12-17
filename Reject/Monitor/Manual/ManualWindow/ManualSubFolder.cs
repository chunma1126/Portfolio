using UnityEngine.Localization.Components;
using System.Collections.Generic;
using UnityEngine.UI;
using Cysharp.Text;
using UnityEngine;
using System;

public class ManualSubFolder : MonitorButton,IVisible
{
    private List<ManualLine> manualLineList;
    private ISetManualLineList setManualLineList;
    private string pathName;
    private SFXPlayer selectSound;

    [SerializeField] private Image backgroundImage;
    [SerializeField] private LocalizeStringEvent folderNameLocal;

    public bool IsShow { get; private set; }
    
    public event Action OnShowEvent;
    
    public void Init(string parentFolderName, string folderName,int day,List<ManualLine> lineList,ISetManualLineList setManual,Action noContentCallBack,SFXPlayer selectSound)
    {
        this.selectSound = selectSound;
        folderNameLocal.StringReference.SetReference(Local.MANUAL_TABLE, folderName);
        
        manualLineList = new List<ManualLine>();
        for (int i = 0; i < lineList.Count; i++)
        {
            if (lineList[i].openDay <= day)
            {
                var newManualLine = lineList[i];
                newManualLine.isToDayOpen = lineList[i].openDay == day;
                lineList[i] = newManualLine;
                
                manualLineList.Add(lineList[i]);
            }
        }
                
        setManualLineList = setManual;
        pathName = ZString.Concat(parentFolderName, "/", folderName);

        if (manualLineList.Count <= 0)
        {
            noContentCallBack.Invoke();
            gameObject.SetActive(false);
        }
    }
    
    protected override void OnClick()
    {
        selectSound.Play();
        OnShowEvent?.Invoke();
        Show();
    }
        
    public void Show()
    {
        IsShow = true;
        backgroundImage.gameObject.SetActive(true);
        setManualLineList.SetManualLineList(pathName,manualLineList);
    }
        
    public void Hide()
    {
        backgroundImage.gameObject.SetActive(false);
    }
}