using System;
using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(fileName = "NewAudioClip", menuName = MenuNameHelper.AUDIO + "/AudioClip")]
public class AudioClipSO : BaseAudioClipSO
{
    public AudioMixerGroup audioMixerGroup;
    public AudioClip audioClip;
    public float volume;
    public bool loop;
    
    public override AudioClipSO GetAudio()
    {
        return this;
    }
    
}