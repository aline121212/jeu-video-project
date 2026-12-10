
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using TMPro;

public class CountdownTimer : MonoBehaviour
{
    [Header("Value")]
    public float duration = 60f;
    public bool startOnLoad = true;
    public float warningThreshold = 10f;

    [Header("Scene Transition")]
    public string finishScene = "defaite";

    [Header("Display")]
    public TMP_Text text;
    public string format = "{0:00}:{1:00}";

    [Header("Events")]
    public UnityEvent onStarted;
    public UnityEvent onWarning;
    public UnityEvent onFinished;

    float remaining;
    bool running;
    bool warningGiven;

    public float Remaining => remaining;
    public bool IsRunning => running;

    void Start()
    {
        remaining = duration;
        Display();

        if (startOnLoad)
            StartTimer();
    }

    void Update()
    {
        if (!running) return;

        remaining -= Time.deltaTime;

        if (!warningGiven && warningThreshold > 0 &&
            remaining <= warningThreshold)
        {
            warningGiven = true;
            onWarning.Invoke();
        }

        if (remaining <= 0)
        {
            remaining = 0;
            running = false;
            Display();

            onFinished.Invoke();

            LoadFinishScene();
            return;
        }

        Display();
    }

    public void StartTimer()
    {
        remaining = duration;
        warningGiven = false;
        running = true;

        Display();
        onStarted.Invoke();
    }

    public void StopTimer()
    {
        running = false;
    }

    public void ResumeTimer()
    {
        if (remaining > 0)
            running = true;
    }

    public void AddTime(float seconds)
    {
        remaining = Mathf.Max(0, remaining + seconds);

        if (remaining > warningThreshold)
            warningGiven = false;

        Display();
    }

    void LoadFinishScene()
    {
        if (string.IsNullOrEmpty(finishScene))
        {
            Debug.LogError("Finish scene name is empty!");
            return;
        }

        Debug.Log("Timer finished! Loading scene: " + finishScene);

        SceneManager.LoadSceneAsync(finishScene, LoadSceneMode.Single);
    }

    void Display()
    {
        if (text == null) return;

        if (format.Contains("{2"))
        {
            int hundredths = Mathf.FloorToInt(remaining * 100f);
            int totalSeconds = hundredths / 100;

            text.text = string.Format(
                format,
                totalSeconds / 60,
                totalSeconds % 60,
                hundredths % 100
            );
        }
        else
        {
            int totalSeconds = Mathf.CeilToInt(remaining);

            text.text = string.Format(
                format,
                totalSeconds / 60,
                totalSeconds % 60
            );
        }
    }
}
