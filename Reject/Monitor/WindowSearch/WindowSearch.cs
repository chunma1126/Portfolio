using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Linq;
using MessagePipe;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;
using Utils;

//각 조회창의 각 탭의 이름들..
public static class SearchTab
{
    public const string NPC_INFO_PROFILE = "NPC_INFO_01";
    public const string NPC_INFO_FAMILY = "NPC_INFO_02";
    public const string NPC_INFO_ARRIVAL = "NPC_INFO_03";
    public const string NPC_INFO_REGISTRATION = "NPC_INFO_04";
    public const string NPC_INFO_FINE = "NPC_INFO_05";
    public const string DEPARTURE_TICKET = "DEPARTURE_01";
    public const string DEPARTURE_DISPATCH = "DEPARTURE_02";
    public const string DEPARTURE_PERMIT = "DEPARTURE_03";
    public const string DEPARTURE_GUARANTEE = "DEPARTURE_04";
    public const string ITEM_WEAPON = "ITEM_01";
    public const string ITEM_EXPORT = "ITEM_02";
}

public abstract class WindowSearch : WindowMonitorBase
{
    private const int SEARCH_ID_LENGTH = 4;
    private const string INVALID_NUMBER_TEXT = "Invalid Number";

    private WindowSearchContentPanel contentPanel;
    private TMP_InputField inputField;
    private List<SearchTabButton> tabButtonList;
    
    public abstract string SearchWindowType { get; }
        
    [Inject] private Day day;
    [Inject] private IObjectResolver resolver;
    [Inject] private IPublisher<StringEventType, string> searchEventPublisher;

    [SerializeField] private Vector2 startPosition;
    [SerializeField] private SearchTabButton tabButtonPrefab;
    [SerializeField] private RectTransform tabParent;

    protected override void Awake()
    {
        base.Awake();
        contentPanel = GetComponentInChildren<WindowSearchContentPanel>();
        inputField = GetComponentInChildren<TMP_InputField>();
        inputField.onValueChanged.AddListener(HandleInputChanged);
        inputField.onEndEdit.AddListener(HandleInputEndEdit);
        inputField.onSelect.AddListener(HandleInputSelect);
        GetComponentInChildren<Button>().onClick.AddListener(HandleSearchButtonClick);
    }
    
    protected override void OnDestroy()
    {
        foreach (var item in  tabButtonList)
        {
            item.OnOtherButtonHideEvent -= HandleHideOtherTabs;
            item.OnHoverEvent -= HandleTabHover;
        }
                
        base.OnDestroy();
    }

    protected abstract NPCData FindNPC(string id);
    
    private async UniTaskVoid CreateTabs()
    {
        var data = await DataManager.GetSearchData();
        
        var creator = GetComponent<WindowSearchTabButtonCreator>();
        foreach (var tab in data[SearchWindowType])
        {
            if (tab.Value.Min(line => line.openDay) > day.CurrentDay)
                continue;
            
            var newButton = creator.CreateTabButton(tab.Key, tab.Value, contentPanel);
            newButton.OnOtherButtonHideEvent += HandleHideOtherTabs;
            newButton.OnHoverEvent += HandleTabHover;

            tabButtonList.Add(newButton);
        }
        
        if (tabButtonList.Count > 0)
            tabButtonList[0].Show();
    }
    
    private void HandleHideOtherTabs()
    {
        foreach (var item in tabButtonList)
            item.Hide();
    }

    private void HandleTabHover(string tabKey)
    {
        searchEventPublisher.Publish(StringEventType.SearchTabHover, tabKey);
    }

    private void HandleInputChanged(string id)
    {
        contentPanel.ClearInventory();
    }

    private void HandleInputEndEdit(string id)
    {
        if (id.Length == 0 || FindNPC(id) != null)
            return;

        inputField.characterValidation = TMP_InputField.CharacterValidation.None;
        inputField.SetTextWithoutNotify(INVALID_NUMBER_TEXT);
    }

    private void HandleInputSelect(string text)
    {
        if (inputField.characterValidation == TMP_InputField.CharacterValidation.Digit)
            return;

        inputField.characterValidation = TMP_InputField.CharacterValidation.Digit;
        inputField.SetTextWithoutNotify(string.Empty);
    }

    private void HandleSearchButtonClick()
    {
        GetSearchInfo(inputField.text);
    }

    public void Init(Vector2 newPosition)
    {
        if (newPosition != default)
            startPosition = newPosition;
        SetPosition(startPosition);
        
        tabButtonList = new List<SearchTabButton>(5);
        CreateTabs().Forget();
    }
    
    public Vector2 GetPosition()
    {
        return RectTransform.anchoredPosition;
    }
    
    public void GetSearchInfo(string id)
    {
        if (id.Length == 0)
            return;

        if (id.Length < SEARCH_ID_LENGTH)
        {
            //TODO : 팝업이나 뭐 다른 방식으로 플레이어한테 알려줘야 함.
            ColorLog.Log("검색창에 숫자 4자리를 입력해야 합니다!",Color.indianRed);
            return;
        }

        NPCData npc = FindNPC(id);
        if (npc == null)
        {
            contentPanel.ClearInventory();
            return;
        }

        contentPanel.SetNPC(npc);
        SearchTabButton shownTab = tabButtonList.Find(button => button.IsShow);
        if (shownTab == null)
            contentPanel.ShowEmpty();
        else
            shownTab.Show();
    }
}