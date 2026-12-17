using UnityEngine;


public interface IDialogueContent
{
    string this[int index] { get; }
    int Length { get; }
}
