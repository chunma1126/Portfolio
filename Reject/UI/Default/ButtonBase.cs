using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine;

[RequireComponent(typeof(Button))]
public abstract class ButtonBase : MonoBehaviour,IPointerClickHandler
{
    protected Button button;

    [SerializeField] private SFXPlayer clickSound;

    protected virtual void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnClick);
    }

    protected virtual void OnDestroy()
    {
        button.onClick.RemoveAllListeners();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (clickSound != null && button.IsInteractable())
            clickSound.Play();
    }

    public abstract void OnClick();
}