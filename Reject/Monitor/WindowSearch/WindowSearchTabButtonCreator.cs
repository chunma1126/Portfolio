using System.Collections.Generic;
using UnityEngine;

public class WindowSearchTabButtonCreator : MonoBehaviour
{
    [SerializeField] private SearchTabButton searchTabButton;
    [SerializeField] private RectTransform tabButtonList;
        
    public SearchTabButton CreateTabButton(string tabName, List<SearchLineInfo> lines, WindowSearchContentPanel panel)
    {
        var newButton = Instantiate(searchTabButton,tabButtonList);
        newButton.Init(tabName, lines, panel);
        return newButton;
    }
}