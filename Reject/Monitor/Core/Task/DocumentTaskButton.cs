using UnityEngine.UI;
using UnityEngine;

public class DocumentTaskButton : MonitorButton
{
    private TaskButton taskButton;

    [SerializeField] private Image buttonImage;
    [SerializeField] private Sprite defaultSprite;
    [SerializeField] private Sprite pressedSprite;
    [SerializeField] private DocumentType documentType;
    [SerializeField] private SFXPlayer selectSound;

    public DocumentType DocumentType => documentType;

    private void HandleShowChanged(bool isShow)
    {
        buttonImage.sprite = isShow ? pressedSprite : defaultSprite;
    }

    private void HandleTaskDestroyed()
    {
        Unbind();
        gameObject.SetActive(false);
    }

    private void Unbind()
    {
        if (taskButton == null)
            return;

        taskButton.OnShowChanged -= HandleShowChanged;
        taskButton.OnDestroyed -= HandleTaskDestroyed;
        taskButton = null;
    }

    protected override void OnClick()
    {
        selectSound.Play();
        taskButton.Click();
    }

    protected override void OnDestroy()
    {
        Unbind();
        base.OnDestroy();
    }

    public void Bind(TaskButton button)
    {
        Unbind();

        taskButton = button;
        taskButton.OnShowChanged += HandleShowChanged;
        taskButton.OnDestroyed += HandleTaskDestroyed;

        HandleShowChanged(taskButton.IsShow);
        gameObject.SetActive(true);
    }
}
