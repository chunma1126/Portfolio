public class SFXPlayer : SoundPlayer
{
    public override void Play()
    {
        audioManager.PlaySound(clip.GetAudio());
    }

    public void Stop()
    {
        audioManager.StopSound(clip.GetAudio());
    }
}