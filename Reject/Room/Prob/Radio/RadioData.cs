using UnityEngine;

public class RadioData 
{
    [Range(0,360)] public float targetAngle;
    public RadioAnimation radioAnimation;
    public string messageKey;

    [System.NonSerialized] public bool isSolved;
}