using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public static bool isPaused = false;
    private bool inSettings = false;
    public GameObject pauseUI;
    public GameObject settingsUI;
    public GameObject buttonsUI;

    // Update is called once per frame
    void Update()
    {
        //Debug.Log(GameData.isDead);
        if (!EndGame.gameEnd && !GameData.isDead && (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P)))
        {
            if (isPaused)
            {
                if (inSettings)
                    ExitSettings();
                else
                    Resume();
            }
            else if(!EndLevel.LevelComplete)
                Pause();
        }
    }

    public void Resume()
    {
        exitMenuSound();
        Cursor.visible = false;
        pauseUI.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }

    void Pause()
    {
        enterMenuSound();
        settingsUI.SetActive(false);
        Cursor.visible = true;
        Time.timeScale = 0;
        pauseUI.SetActive(true);
        buttonsUI.SetActive(true);
        isPaused = true;
    }

    public void EnterSettings()
    {
        
        inSettings = true;
        settingsUI.SetActive(true);
        buttonsUI.SetActive(false);

    }

    public void ExitSettings()
    {
       
        inSettings = false;
        settingsUI.SetActive(false);
        buttonsUI.SetActive(true);

    }

    public void LoadMenu()
    {
        FindObjectOfType<AudioManager>().StopLevelMusic();
        isPaused = false;
        Time.timeScale = 1f;
        buttonsUI.SetActive(false);
        Loader.LoadMainMenu();
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    public void exitMenuSound()
    {
        FindObjectOfType<AudioManager>().Play("MenuExit");
    }

    public void enterMenuSound()
    {
        FindObjectOfType<AudioManager>().Play("MenuEnter");
    }

    public void buttonHoverSound()
    {
        FindObjectOfType<AudioManager>().Play("MenuHover");
    }
}
