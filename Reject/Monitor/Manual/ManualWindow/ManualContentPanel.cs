using UnityEngine.Localization.Components;
using System.Collections.Generic;
using UnityEngine.Localization;
using Cysharp.Text;
using UnityEngine;
using TMPro;

public class ManualContentPanel : MonoBehaviour,ISetManualLineList
{
    private const int PAGE_PER_LINE_COUNT = 8;
    private const string PATH_KEY = "FOLDER_PATH";
    
    private int currentIndex = 0;
    private List<ManualLine> manualLineList;
    private ManualLineController[] manualLineControllers;

    [SerializeField] private TextMeshProUGUI pageText;
    [SerializeField] private LocalizeStringEvent pathLocal;
    
    private void Awake()
    {
        manualLineControllers = GetComponentsInChildren<ManualLineController>(true);
        foreach (var item in manualLineControllers)
        {
            item.gameObject.SetActive(false);
        }
    }
    
    public void SetManualLineList(string pathName, List<ManualLine> list)
    {
        var keys = pathName.Split('/');
        var path = pathLocal.StringReference;
        path["parent"] = new LocalizedString(Local.MANUAL_TABLE, keys[0]);
        path["child"] = new LocalizedString(Local.MANUAL_TABLE, keys[1]);
        path.SetReference(Local.MANUAL_TABLE, PATH_KEY);
        path.RefreshString();
                
        manualLineList = list;
        currentIndex = 0;
        ShowPage();
    }
        
    private void ShowPage(int page = 0)
    {
        int totalPage = Mathf.Max(1, Mathf.CeilToInt((float)manualLineList.Count / PAGE_PER_LINE_COUNT));
        page = Mathf.Clamp(page, 0, totalPage - 1);
        currentIndex = page;

        int startLine = page * PAGE_PER_LINE_COUNT;
        for (int i = 0; i < manualLineControllers.Length; i++)
        {
            int lineIndex = startLine + i;
            if (i < PAGE_PER_LINE_COUNT && lineIndex < manualLineList.Count)
            {
                manualLineControllers[i].gameObject.SetActive(true);
                manualLineControllers[i].SetText(lineIndex + 1, manualLineList[lineIndex]);
            }
            else
            {
                manualLineControllers[i].gameObject.SetActive(false);
            }
        }
        
        pageText.SetText(ZString.Concat(page + 1, '/' ,totalPage));
    }
    
    public void Next()
    {
        ShowPage(++currentIndex);
    }
    
    public void Previous()
    {
        ShowPage(--currentIndex);
    }
}