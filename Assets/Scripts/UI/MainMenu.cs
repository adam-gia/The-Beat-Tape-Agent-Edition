using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject settingsUI;
    [SerializeField] private GameObject menuButtonsUI;
    [SerializeField] private GameObject creditsScreen;
    private bool inSettings = false;
    private bool inCredits = false;
    private void Start()
    {
        creditsScreen.SetActive(false);
        settingsUI.SetActive(false);
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            if (inSettings)
            {
                ExitSettings();
            }

            if (inCredits)
            {
                ExitCredits();
            }
        }
    }
    public void PressPlay()
    {
        FindObjectOfType<AudioManager>().StopLevelMusic();
        //FindObjectOfType<AudioManager>().Play("MenuExit");
        Loader.Play();
    }

    public void ShowCredits()
    {
        inCredits = true;
        creditsScreen.SetActive(true);
    }

    public void ExitCredits()
    {
        inCredits = false;
        creditsScreen.SetActive(false);
    }

    public void EnterSettings()
    {
        settingsUI.SetActive(true);
        menuButtonsUI.SetActive(false);
        inSettings = true;
    }


    public void ExitSettings()
    {
        inSettings = false;
        settingsUI.SetActive(false);
        menuButtonsUI.SetActive(true);
    }

    public void buttonHoverSound()
    {
        FindObjectOfType<AudioManager>().Play("MenuHover");
    }

    public void ExitGame()
    {
        Application.Quit();
    }

}
