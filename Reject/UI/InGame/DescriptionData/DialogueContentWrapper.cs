public class DialogueContentWrapper : IDialogueContent
{
    private readonly string[] sentences;

    public DialogueContentWrapper(string[] sentences)
    {
        this.sentences = sentences;
    }

    public string this[int index] => sentences[index];
    public int Length => sentences.Length;
}
