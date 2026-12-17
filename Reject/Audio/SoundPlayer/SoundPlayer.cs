using UnityEngine;
using VContainer;

public abstract class SoundPlayer : MonoBehaviour
{
    [Inject] protected AudioManager audioManager;
    
    [SerializeField] protected BaseAudioClipSO clip;
    
    public abstract void Play();

    public void ChangeClip(BaseAudioClipSO newClip)
    {
        clip = newClip;
    }
}