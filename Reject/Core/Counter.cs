public class Counter
{
    private int count;
    public int Count => count;
        
    public void Increase()
    {
        count++;
    }

    public void Decrease()
    {
        count--;
    }
    
    public virtual void Clear()
    {
        count = 0;
    }
}