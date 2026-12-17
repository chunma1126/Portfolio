using UnityEngine;
using TMPro;

public abstract class BaseText<T> : MonoBehaviour
{
    [SerializeField] protected TMP_Text text;

    protected virtual void Awake()
    {
        if (text == null)
            text = GetComponent<TMP_Text>();
    }
    
    protected virtual void Display(string value)
    {
        Debug.Assert(text != null,$"[BaseText] : text is null");
        text.SetText(value);
    }

    protected abstract string Format(T data);

    public virtual void SetText(T data)
    {
        Display(Format(data));
    }
}
