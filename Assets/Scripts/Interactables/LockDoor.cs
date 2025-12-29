using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LockDoor : MonoBehaviour, IInteractable
{
    //[SerializeField] private Animator door;
    [SerializeField] private DoorController doorCtrl;
    [SerializeField] private string _prompt;
    [SerializeField] GameObject player;
    [SerializeField] GameObject noKeyMessage;

    private bool showUI = true;
    private bool isLocked = true;

    bool IInteractable.showUI => showUI;

    public string InteractionPrompt => _prompt;

    [SerializeField] private InteractionPromptUI _interactionUI;
    private void Update()
    {
        if (!_interactionUI.isDisplayed)
        {
            noKeyMessage.SetActive(false);
        }
    }

    public bool Interact(Interactor interactor)
    {
        if (player.GetComponent<PlayerLogic>().getKey() && isLocked)
        {
            isLocked = false;
            doorCtrl.OpenDoor();
            player.GetComponent<PlayerLogic>().setKey(false);
            showUI = false;
        }
        else if(isLocked)
        {
            noKeyMessage.SetActive(true);           
        }

        return false;
    }

    public void Interact()
    {
        throw new System.NotImplementedException();
    }

}
