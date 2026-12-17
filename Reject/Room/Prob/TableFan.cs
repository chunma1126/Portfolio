using UnityEngine;

public class TableFan : MonoBehaviour
{
    [SerializeField] private Transform fanHead;
    [SerializeField] private bool isRunning;
    [SerializeField] private float rotateSpeed = 1000f;

    private void Update()
    {
        if (!isRunning) return;

        fanHead.Rotate(Vector3.forward * (rotateSpeed * Time.deltaTime), Space.Self);
    }

    public void SetRunning(bool value)
    {
        isRunning = value;
    }
}
