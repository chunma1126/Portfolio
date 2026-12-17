using UnityEngine;

public partial class PlayerHunger
{
    public const string MEAL_ATE_MONOLOGUE = "MONOLOGUE_MEAL_ATE";
    public const string MEAL_HUNGRY_MONOLOGUE = "MONOLOGUE_MEAL_HUNGRY";
    public const string MEAL_STARVED_MONOLOGUE = "MONOLOGUE_MEAL_STARVED";
}

public partial class PlayerHunger
{
    public enum MealResult
    {
        None,
        Ate,
        Hungry
    }

    private const int MAX_DEFICIENCY = 2;

    private PlayerInventory playerInventory;
    private int deficiency;
    private MealResult mealResult;

    public int Count => deficiency;
    public bool IsStarved => deficiency >= MAX_DEFICIENCY;

    public PlayerHunger(PlayerInventory playerInventory)
    {
        this.playerInventory = playerInventory;
    }

    public void UseFood()
    {
        if (playerInventory.TryUseFood())
        {
            deficiency = Mathf.Max(0, deficiency - 1);
            mealResult = MealResult.Ate;
            return;
        }

        deficiency = Mathf.Min(MAX_DEFICIENCY, deficiency + 1);
        mealResult = MealResult.Hungry;
    }

    public MealResult TakeMealResult()
    {
        MealResult result = mealResult;
        mealResult = MealResult.None;
        return result;
    }
}
