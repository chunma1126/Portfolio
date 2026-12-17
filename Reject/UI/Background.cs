using UnityEngine;
using UnityEngine.UI;
using VContainer;

[RequireComponent(typeof(Image))]
public class Background : MonoBehaviour
{
    private Image image;

    [Inject] private Day day;

    [SerializeField] private Sprite[] daySprites = new Sprite[Day.LAST_DAY];

    private void Awake()
    {
        image = GetComponent<Image>();
    }

    [Inject]
    private void Configure()
    {
        day.OnEnterDay += Refresh;
    }

    private void Start()
    {
        Refresh();
    }

    private void OnDestroy()
    {
        day.OnEnterDay -= Refresh;
    }

    private void Refresh()
    {
        if (day.CurrentDay < 0 || day.CurrentDay >= daySprites.Length)
            return;

        image.sprite = daySprites[day.CurrentDay];
    }
}
