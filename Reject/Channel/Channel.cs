using UnityEngine;

public class Channel : MonoBehaviour
{
    [SerializeField] private Texture outputTexture;
    public Texture OutputTexture => outputTexture;
    
    public virtual void OnComplete()
    {
           
    }
}