using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndLevel : MonoBehaviour
{
    [SerializeField] private Loader.Scene nextLevel;

    public GameObject endLevelUI;

    public static bool LevelComplete = false;

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")    
            endScreen();
    }

    private void endScreen()
    {
        Cursor.visible = true;
        Time.timeScale = 0;
        LevelComplete = true;
        endLevelUI.SetActive(true);
    }

    public void loadNextLevel()
    {
        FindObjectOfType<AudioManager>().StopLevelMusic();
        endLevelUI.SetActive(false);
        Time.timeScale = 1f;
        LevelComplete = false;
        Loader.Load(nextLevel);
    }

    public void RestartLevel()
    {
        
        endLevelUI.SetActive(false);
        Time.timeScale = 1f;
        LevelComplete = false;
        Loader.Restart();
    }

    public void LoadMenu()
    {
        FindObjectOfType<AudioManager>().StopLevelMusic();
        LevelComplete = false;
        Time.timeScale = 1f;
        endLevelUI.SetActive(false);
        Loader.LoadMainMenu();
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
