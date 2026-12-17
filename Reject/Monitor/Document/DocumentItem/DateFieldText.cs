using UnityEngine;
using VContainer;


[RequireComponent(typeof(DocumentText))]
public class DateFieldText : MonoBehaviour
{
    private DocumentText documentText;

    [Inject] private Day day;

    private void Awake()
    {
        documentText = GetComponent<DocumentText>();
    }

    [Inject]
    private void Configure()
    {
        day.OnEnterDay += Refresh;
    }

    private void Start()
    {
        Refresh();
    }

    private void OnDestroy()
    {
        day.OnEnterDay -= Refresh;
    }

    private void Refresh()
    {
        documentText.SetData(day.DateField);
    }
}