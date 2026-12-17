using UnityEngine;

public class Clock : MonoBehaviour
{
    [SerializeField] private Transform hourHand;
    [SerializeField] private Transform minuteHand;
    [SerializeField] private float startHour = 10f;
    [SerializeField] private float timeScale = 1f;

    private float elapsedSeconds;

    private void Update()
    {
        elapsedSeconds += Time.deltaTime * timeScale;

        float totalSeconds = startHour * 3600f + elapsedSeconds;

        float minuteAngle = (totalSeconds % 3600f) / 3600f * 360f;
        float hourAngle = (totalSeconds % 43200f) / 43200f * 360f;

        minuteHand.localRotation = Quaternion.Euler(0f, 0f, -minuteAngle);
        hourHand.localRotation = Quaternion.Euler(0f, 0f, -hourAngle);
    }
}
