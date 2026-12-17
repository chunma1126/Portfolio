public class BGMPlayer : SoundPlayer
{
    public override void Play()
    {
        audioManager.PlayBGM(clip.GetAudio());        
    }
}