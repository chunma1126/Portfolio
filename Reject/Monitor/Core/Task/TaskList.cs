using UnityEngine;

public class TaskList : MonoBehaviour
{
    [SerializeField] private TaskButton taskButtonPrefab;
    [SerializeField] private DocumentTaskButton[] documentTaskButtons;

    private void BindDocumentTaskButton(IMonitorWindow monitor, TaskButton taskButton)
    {
        if (monitor is not WindowDocument documentWindow)
            return;

        foreach (var documentTaskButton in documentTaskButtons)
        {
            if (documentTaskButton.DocumentType == documentWindow.DocumentType)
                documentTaskButton.Bind(taskButton);
        }
    }

    private void AllHide()
    {
        var taskButtons = GetComponentsInChildren<TaskButton>();
        foreach (var taskButton in taskButtons)
        {
            taskButton.Hide();
        }
    }
    
    public TaskButton CreateTaskButton(IMonitorWindow monitor)
    {
        var newButton = Instantiate(taskButtonPrefab, transform);
        newButton.Init(monitor, AllHide);
        BindDocumentTaskButton(monitor, newButton);
        return newButton;
    }
}