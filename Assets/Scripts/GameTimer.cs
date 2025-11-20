using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timerText;

    float timeElapsed = 0f;

    bool isRunning = false;

    void Start()
    {
        StartTimer();
    }

    void Update()
    {
        if (isRunning)
        {
            timeElapsed += Time.deltaTime;
            UpdateTimerDisplay();
        }
    }

    private void UpdateTimerDisplay()
    {
        
        int minutes = Mathf.FloorToInt(timeElapsed / 60f);
        int seconds = Mathf.FloorToInt(timeElapsed % 60f);
        //int milliseconds = Mathf.FloorToInt((timeElapsed * 100f) % 100f);

        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    // Starts the timer
    public void StartTimer()
    {
        isRunning = true;
    }

    // Stops and resets the timer
    public void StopAndResetTimer()
    {
        // Stop the counting
        isRunning = false;

        // Reset the time variable
        timeElapsed = 0f;

        // Update the display to show 00:00
        UpdateTimerDisplay();
    }

    // Stops the timer but keeps the final time on display
    public void StopTimer()
    {
        isRunning = false;
        // The final time remains visible on the UI
    }

    // Gets the current time
    public float GetTime()
    {
        return timeElapsed;
    }
}
