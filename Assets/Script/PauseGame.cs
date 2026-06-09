using UnityEngine;

public class PauseGame : MonoBehaviour
{
    private bool isPaused = false;

    [Header("Optional UI Panel")]
    public GameObject pausePanel;

    void Start()
    {
        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    public void TogglePause()
    {
        if (isPaused)
            ResumeGame();
        else
            PauseGameNow();
    }

    public void PauseGameNow()
    {
        isPaused = true;

        Time.timeScale = 0f;

        if (pausePanel != null)
            pausePanel.SetActive(true);
    }

    public void ResumeGame()
    {
        isPaused = false;

        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    public bool IsPaused()
    {
        return isPaused;
    }
}