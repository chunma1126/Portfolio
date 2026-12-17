using UnityEngine;

[CreateAssetMenu(fileName = "NewAudioClipContainer", menuName = MenuNameHelper.AUDIO + "/AudioClipContainer")]
public class AudioClipContainer : BaseAudioClipSO
{
    public AudioClipSO[] audioClips;

    public override AudioClipSO GetAudio()
    {
        int rand = Random.Range(0, audioClips.Length);
        return audioClips[rand];
    }
}