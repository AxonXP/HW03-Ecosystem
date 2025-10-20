using UnityEngine;

public class PauseMenuManager : MonoBehaviour
{
    public bool gamePaused = false;

    public GameObject pauseMenuUI = null; // IF NOT ON OBJECT ASSIGN HERE

    public void PauseInput()
    {
        if (gamePaused)
        {
            Resume();
        }
        else
        {
            Pause();
        }
    }

    void Resume()
    {
        Time.timeScale = 1;
        gamePaused = false;

        if (pauseMenuUI != null)
        {
            pauseMenuUI.SetActive(false);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    void Pause()
    {
        Time.timeScale = 0;
        gamePaused = true;

        if (pauseMenuUI != null)
        {
            pauseMenuUI.SetActive(true);
        }
        else
        {
            gameObject.SetActive(true);
        }
    }
}
