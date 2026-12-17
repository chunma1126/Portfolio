using UnityEngine;

public class FaxMachineAnimator : MonoBehaviour
{
    private readonly int PRICE_PRINT_HASH = Animator.StringToHash("PricePrint");
    private readonly int EXPENSE_PRINT_HASH = Animator.StringToHash("ExpensePrint");
    private readonly int HAS_CONFISCATE_HASH = Animator.StringToHash("HasConfiscate");
        
    private bool isWaitNext;
    private int nextButtonIndex;

    private Animator animator;
    private ExpenseNextButton[] expenseNextButtons;

    [SerializeField] private TutorialObject[] pageTutorialObjects;

    private void Awake()
    {
        animator = GetComponent<Animator>();
            
        expenseNextButtons = GetComponentsInChildren<ExpenseNextButton>();
        foreach (var item in expenseNextButtons)
            item.OnClick.AddListener(ResumeAnimation);
    }
    
    private void OnDestroy()
    {
        foreach (var item in GetComponentsInChildren<ExpenseNextButton>())
            item.OnClick.RemoveListener(ResumeAnimation);
    }
    
    private void ResumeAnimation()
    {
        animator.speed = 1;
        isWaitNext = false;
        nextButtonIndex++;
    }
    
    public void Init()
    {
        animator.enabled = false;
        animator.Rebind();
        
        foreach (var item in expenseNextButtons)
            item.Init();
    }
    
    public void PauseAnimation()
    {
        animator.speed = 0;
        isWaitNext = true;
        pageTutorialObjects[nextButtonIndex].Play();
    }

    public void ClickNext()
    {
        if (isWaitNext)
            expenseNextButtons[nextButtonIndex].Click();
    }
    
    public void PlayPricePrint()
    {
        animator.enabled = true;
        animator.SetTrigger(PRICE_PRINT_HASH);
    }
    
    public void PlayExpensePrint(bool hasConfiscate)
    {
        nextButtonIndex = hasConfiscate ? 0 : expenseNextButtons.Length - 1;
        animator.enabled = true;
        animator.SetBool(HAS_CONFISCATE_HASH, hasConfiscate);
        animator.SetTrigger(EXPENSE_PRINT_HASH);
    }
    
    public void DisableAnimator()
    {
        animator.enabled = false;
    }
}