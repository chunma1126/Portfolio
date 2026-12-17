using System.Collections.Generic;
using UnityEngine;

public class UseableHandler
{
    private readonly Stack<IUseable> STACK = new Stack<IUseable>(3);
    private bool Empty => STACK.Count <= 0;
        
    public IUseable Top => STACK.Count > 0 ? STACK.Peek() : null;
    
    public void Push(IUseable useable)
    {
        if (useable is IBeforePush beforePush)
            beforePush.BeforePush();

        if (useable is Component component && component.TryGetComponent(out TutorialObject tutorialObject))
            tutorialObject.Play();

        if (!STACK.Contains(useable) && !(useable is IUnStackUsable))
        {
            STACK.Push(useable);
        }
    }
    
    public void Cancel()
    {
        if (!Empty)
            STACK.Pop().Cancel();
    }
    
    public void CancelIfNested()
    {
        if (STACK.Count > 1)
            Cancel();
    }
    
    public void Clear()
    {
        while (!Empty)
        {
            STACK.Pop().Cancel();
        }
        STACK.Clear();
    }
    
    public void Print()
    {
        if (Empty)
        {
            Debug.Log($"[UseableHandler] : No Item");
        }
        else
        {
            foreach (var item in STACK)
            {
                Debug.Log($"[UseableHandler] : {item}");
            }
        }
    }
}