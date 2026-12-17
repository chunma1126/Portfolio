public struct ScreenDialogueMessage
{
    private readonly IDialogueContent[] content;
        
    public readonly NPCDialogueData scanBoxData;

    public IDialogueContent FirstContent => content[0];
    public IDialogueContent[] Contents => content;
    public bool HasContent => content != null;
        
    public ScreenDialogueMessage(IDialogueContent content, NPCDialogueData scanBoxData = null)
    {
        this.content = new IDialogueContent[1];
        this.content[0] = content;

        this.scanBoxData = scanBoxData;
    }

    public ScreenDialogueMessage(IDialogueContent[] content, NPCDialogueData scanBoxData = null)
    {
        this.content = content;
        this.scanBoxData = scanBoxData;
    }
}