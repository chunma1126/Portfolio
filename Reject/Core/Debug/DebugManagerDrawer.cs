using UnityEngine;
using VContainer;
using System;
using System.Globalization;
using System.Text;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using Utils;
using Random = UnityEngine.Random;

public class DebugManagerDrawer : MonoBehaviour
{
    private const float BUTTON_WIDTH = 150f;
    private const float BUTTON_HEIGHT = 40f;
    
    private const float AREA_WIDTH = 350f;
    private const float LABEL_WIDTH = 100f;
    private const float FIELD_WIDTH = 80f;
    private const float SMALL_BUTTON_WIDTH = 50f;
    private const int DAY_MIN = 1;
    private const int DAY_MAX = 25;
    private const int MONEY_STEP = 50;
    private const float MENU_BUTTON_HEIGHT = 40f;
    private const float FPS_SMOOTHING = 0.1f;

    private bool isOpen;
    private float smoothedDeltaTime;
    private string dayFieldText = "";
    private string moneyFieldText = "";
    private string gameSpeedFieldText = "";
    
    [Inject] private Day day;
    [Inject] private MoneyData moneyData;
    [Inject] private PhaseManager phaseManager;
    [Inject] private CRTMonitorMaterialController monitorMaterialController;
    [Inject] private ItemInspectionList itemInspectionList;
    [Inject] private MonitorWindowManager monitorWindowManager;
    [Inject] private InGameDialogueController inGameDialogueController;
    [Inject] private PlayerHandController playerHandController;
    [Inject] private PlayerInventory playerInventory;
    [Inject] private ToDayScoreCounter toDayScoreCounter;
    [Inject] private PlayerHunger playerHunger;
    [Inject] private ScreenWindowManager screenWindowManager;
        
    [SerializeField] private GUISkin skin;
        
    private void Start()
    {
        if (day == null)
            Debug.Log("[DebugManagerDrawer] Day 없음 — 일차 0으로 표시");
        if (moneyData == null)
            Debug.Log("[DebugManagerDrawer] MoneyData 없음 — 소지금 0으로 표시");
    }

    private void Update()
    {
        smoothedDeltaTime = Mathf.Lerp(smoothedDeltaTime, Time.unscaledDeltaTime, FPS_SMOOTHING);
    }

    private void OnGUI()
    {
        if (!screenWindowManager.IsAlreadyOpenWindow(WindowType.Setting))
        {
            return;
        }
        
        if (skin != null)
        {
            GUI.skin = skin;
        }
        
        if (isOpen)
        {
            GUILayout.BeginArea(new Rect(0, 0, AREA_WIDTH, UnityEngine.Screen.height), GUI.skin.box);

            GUILayout.Label(ZString.Format("FPS : {0:F1}", smoothedDeltaTime > 0f ? 1f / smoothedDeltaTime : 0f));

            DrawDayRow();

            DrawMoneyRow();
            
            Time.timeScale = Mathf.Max(0f, DrawValueRow("게임 속도", "GameSpeedField", 0.2f, ref gameSpeedFieldText, Time.timeScale));
            
            string currentPhase = phaseManager != null ? phaseManager.CurrentPhase.ToString() : "null";
            GUILayout.Label("현재 페이즈 : " + currentPhase);
            
            if (GUILayout.Button("다음 페이즈", GUILayout.Height(MENU_BUTTON_HEIGHT)))
            {
                DebugManager.Instance.ChangeNextPhase();
            }
            
            if (GUILayout.Button("엔딩 보기", GUILayout.Height(MENU_BUTTON_HEIGHT)))
            {
                DebugManager.Instance.GoToEnding();
            }
                        
            if (GUILayout.Button("현재 패널티 점수 보기", GUILayout.Height(MENU_BUTTON_HEIGHT)))
            {
                DebugManager.Instance.PrintCurrentPenaltyScore();
            }
            
            if (GUILayout.Button("짐수색에 아이템 추가", GUILayout.Height(MENU_BUTTON_HEIGHT)))
            {
                DataManager.GetRandomItemField(ItemInspectionType.All).ContinueWith(item => itemInspectionList.Enqueue(item)).Forget();
            }
                        
            if (GUILayout.Button("짐수색에 아이템 확인", GUILayout.Height(MENU_BUTTON_HEIGHT)))
            {
                itemInspectionList.Print();
            }
            
            if (GUILayout.Button("플레이어가 잡고 있는 아이템 확인 하기", GUILayout.Height(MENU_BUTTON_HEIGHT)))
            {
                playerHandController.Print();
            }
            
            if (GUILayout.Button("플레이어 인벤토리 확인 하기", GUILayout.Height(MENU_BUTTON_HEIGHT)))
            {
                playerInventory.Print();
            }
            
            if (GUILayout.Button("패널티 점수 확인하기", GUILayout.Height(MENU_BUTTON_HEIGHT)))
            {
                Utf8ValueStringBuilder stringBuilder = ZString.CreateUtf8StringBuilder();
                
                #region MakeStringBuilder
                stringBuilder.Append("잘한거");
                stringBuilder.AppendLine();
                stringBuilder.Append("{");
                stringBuilder.AppendLine();
                stringBuilder.Append("  몇멍 : ");
                stringBuilder.Append(toDayScoreCounter.CorrectCount.Count);
                stringBuilder.AppendLine();
                stringBuilder.Append("  보너스 : ");
                stringBuilder.Append(toDayScoreCounter.CorrectCount.BonusMoney);
                stringBuilder.AppendLine();
                stringBuilder.Append("  신뢰도 점수 : ");
                stringBuilder.Append(toDayScoreCounter.CorrectCount.TrustScore);
                stringBuilder.AppendLine();
                stringBuilder.Append("}");
                
                stringBuilder.AppendLine();
                
                stringBuilder.Append("못한거");
                stringBuilder.AppendLine();
                stringBuilder.Append("{");
                stringBuilder.AppendLine();
                stringBuilder.Append("  몇멍 : ");
                stringBuilder.Append(toDayScoreCounter.MissCount.Count);
                stringBuilder.AppendLine();
                stringBuilder.Append("  보너스 : ");
                stringBuilder.Append(toDayScoreCounter.MissCount.BonusMoney);
                stringBuilder.AppendLine();
                stringBuilder.Append("  신뢰도 점수 : ");
                stringBuilder.Append(toDayScoreCounter.MissCount.TrustScore);
                stringBuilder.AppendLine();
                stringBuilder.Append("}");
                
                stringBuilder.AppendLine();
                stringBuilder.Append("신뢰도 총점수 : ");
                stringBuilder.Append(toDayScoreCounter.TrustScore);
                #endregion
                
                ColorLog.Log(stringBuilder.ToString(),Color.darkOrange);
            }
            
            if (GUILayout.Button("배고픔 수치 확인하기", GUILayout.Height(MENU_BUTTON_HEIGHT)))
            {
                ColorLog.Log($"플레이어 배고픔 수치 : {playerHunger.Count}",Color.darkOliveGreen);
            }
            
            if (GUILayout.Button("메세지 박스 확인하기", GUILayout.Height(MENU_BUTTON_HEIGHT)))
            {
                var window = screenWindowManager.Open<WindowPopup>(WindowType.Popup);
                window.Play(ZString.Concat(Random.value,'.',DateTime.Today.ToString(CultureInfo.CurrentCulture)));
            }
            
            GUILayout.EndArea();
        }

        float buttonX = isOpen ? AREA_WIDTH : 0f;
        if (GUI.Button(new Rect(buttonX, 0, BUTTON_WIDTH, BUTTON_HEIGHT), isOpen ? "◀ 닫기" : "▶ 열기"))
            isOpen = !isOpen;
    }

    private void DrawDayRow()
    {
        int displayDay = day == null ? 0 : day.DisplayDay;
        GUILayout.Label("현재 일차 : " + displayDay);

        GUILayout.BeginHorizontal();
        GUILayout.Label("이동할 일차", GUILayout.Width(LABEL_WIDTH));
        dayFieldText = GUILayout.TextField(dayFieldText, GUILayout.Width(FIELD_WIDTH));
        if (GUILayout.Button("이동", GUILayout.Width(SMALL_BUTTON_WIDTH)) && day != null && int.TryParse(dayFieldText, out int targetDay))
            DebugManager.Instance.GoToDay(Mathf.Clamp(targetDay, DAY_MIN, DAY_MAX));
        GUILayout.EndHorizontal();
    }

    private void DrawMoneyRow()
    {
        int money = moneyData == null ? 0 : moneyData.Money;
        int newMoney = (int)DrawValueRow("현재 소지금", "MoneyField", MONEY_STEP, ref moneyFieldText, money);

        if (moneyData != null && newMoney != money)
            moneyData.Money = newMoney;
    }
    
    private float DrawValueRow(string label, string controlName, float step, ref string fieldText, float currentValue)
    {
        if (GUI.GetNameOfFocusedControl() != controlName)
            fieldText = currentValue.ToString();

        GUILayout.BeginHorizontal();
        GUILayout.Label(label, GUILayout.Width(LABEL_WIDTH));

        GUI.SetNextControlName(controlName);
        string newText = GUILayout.TextField(fieldText, GUILayout.Width(FIELD_WIDTH));
        if (newText != fieldText && float.TryParse(newText, out float typedValue))
            currentValue = typedValue;
        fieldText = newText;

        if (GUILayout.Button($"+{step}", GUILayout.Width(SMALL_BUTTON_WIDTH)))
            currentValue += step;
        if (GUILayout.Button($"-{step}", GUILayout.Width(SMALL_BUTTON_WIDTH)))
            currentValue -= step;

        GUILayout.EndHorizontal();
        return currentValue;
    }
}