using Random = UnityEngine.Random;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using MessagePipe;
using UnityEngine;
using VContainer;
using System;
using Utils;

public class Board : MonoBehaviour
{
    private const float BOARD_DELAY = 1.5F;
    private const int MAX_DISPLAY_COUNT = 99;
    
    private IDisposable disposable;
    private Sequence boardSequence;
    private ProbFocus probFocus;
    private Dictionary<int, Sprite> numberSprite;
    private Dictionary<JudgmentType, int> totalCounts = new Dictionary<JudgmentType, int>();

    [Inject] private PostInspectionPhase postInspectionPhase;
    [Inject] private ToDayNPCCounter toDayNpcCounter;
    
    [SerializeField] private Texture2D numberAtlas;
    [SerializeField] private Vector2Int numberSize;
    
    [SerializeField] private SerializableDictionary<JudgmentType,BoardCounter> boardCounters;
    [SerializeField] private SFXPlayer tallyUpdateSound;

    [Inject] 
    private void Configure(ISubscriber<GameEventType> sub)
    {
        disposable = sub.Subscribe(GameEventType.FocusBoard, HandleBoardFocus);
    }
            
    private void Awake()
    {
        postInspectionPhase.SetBoard(this);
        probFocus = GetComponent<ProbFocus>();
        CreateSprite();
           
        void CreateSprite()
        {
            numberSprite = new Dictionary<int, Sprite>();

            int index = 0;
            for (int y = numberAtlas.height - numberSize.y; y >= 0; y -= numberSize.y)
            {
                for (int x = 0; x < numberAtlas.width; x += numberSize.x)
                {
                    Rect newRect = new Rect(x , y, numberSize.x, numberSize.y);
                    Sprite newSprite = Sprite.Create(numberAtlas, newRect,new Vector2(0.5f,0.5f));
                    numberSprite.Add(index,newSprite);
                    index++;
                }               
            }
        }
    }
    
    private void Start()
    {
        foreach (var item in boardCounters.Values)
        {
            item.SetCount(null,GetSprite(0));
        }
    }

    private void OnDestroy()
    {
        disposable?.Dispose();
    }
    
    private Sprite GetSprite(int index) => numberSprite[index];

    private Sequence WriteCount(BoardCounter counter, int count)
    {
        int displayCount = Mathf.Min(count, MAX_DISPLAY_COUNT);
        return counter.SetCount(displayCount < 10 ? null : GetSprite(displayCount / 10), GetSprite(displayCount % 10));
    }

    private void HandleBoardFocus()
    {
        probFocus.Enter();
        boardSequence.Play();
    }

    private void AddWringSequence(JudgmentType judgmentType,string dataName)
    {
        int count = toDayNpcCounter.GetCounter(judgmentType).Count;
                
        if (count > 0)
        {
            totalCounts.TryGetValue(judgmentType, out int total);
            total += count;
            totalCounts[judgmentType] = total;

            boardSequence.AppendCallback(tallyUpdateSound.Play);
            boardSequence.Append(WriteCount(boardCounters[judgmentType], total));
            DataManager.AddInGameData(dataName,count).Forget();
        }
    }
    
    private void Exit()
    {
        probFocus.Exit();
    }
    
    public void Setup()
    {
        boardSequence?.Kill();
        boardSequence = DOTween.Sequence();
        boardSequence.SetLink(gameObject);
        boardSequence.AppendInterval(BOARD_DELAY);
        boardSequence.Pause();
        
        AddWringSequence(JudgmentType.Approve, Column.INGAME_TOTAL_APPROVE_NPC_COUNT);
        AddWringSequence(JudgmentType.Deny, Column.INGAME_TOTAL_DENY_NPC_COUNT);
        AddWringSequence(JudgmentType.Kill, Column.INGAME_TOTAL_KILL_NPC_COUNT);
        
        boardSequence.AppendInterval(BOARD_DELAY);
        boardSequence.AppendCallback(Exit);
    }
            
    [ContextMenu(nameof(Test))]
    public void Test()
    {
        var seq = DOTween.Sequence();
        seq.SetLink(gameObject);
        foreach (var item in boardCounters.Values)
        {
            seq.Append(WriteCount(item, Random.Range(0, MAX_DISPLAY_COUNT + 1)));
        }
    }
}