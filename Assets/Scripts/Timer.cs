using UnityEngine;
using TMPro;

public class PersistentEscapeTimer : MonoBehaviour
{
    public TMP_Text timerText;

    private static double startTime = -1;

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetTimer()
    {
        startTime = -1;
    }

    private void Awake()
    {
        if (startTime < 0)
        {
            startTime = Time.realtimeSinceStartupAsDouble;
        }
    }

    private void Update()
    {
        double elapsedTime =
            Time.realtimeSinceStartupAsDouble - startTime;

        int minutes = (int)(elapsedTime / 60);
        int seconds = (int)(elapsedTime % 60);

        timerText.text =
            $"Elapsed Time\n{minutes:00}:{seconds:00}";
    }
}