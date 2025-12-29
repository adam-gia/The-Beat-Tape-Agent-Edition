using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndGame : MonoBehaviour, IInteractable
{
    public static bool gameEnd = false;
    [SerializeField] private GameObject endGameUI;

    [SerializeField] private string _prompt;
    private bool showUI = true;
    bool IInteractable.showUI => showUI;

    public string InteractionPrompt => _prompt;

    public bool Interact(Interactor interactor)
    {
        gameEnd = true;
        Cursor.visible = true;
        Time.timeScale = 0;
        endGameUI.SetActive(true);
        return true;
    }

    public void Interact()
    {
        throw new System.NotImplementedException();
    }

    public void MainMenu()
    {
        gameEnd = false;
        Time.timeScale = 1f;
        endGameUI.SetActive(false);
        Loader.LoadMainMenu();
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
