using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lever : MonoBehaviour, IInteractable
{
    [SerializeField] private Animator lever; 

    [SerializeField] private string _prompt;
    [SerializeField] private DoorController door;
    [SerializeField] private GameObject[] platform;

    [SerializeField] private bool doorOpener = false, platformCTRL = false;

    private bool isOn = false;

    public string InteractionPrompt => _prompt;

    private bool showUI = true;
    bool IInteractable.showUI => showUI; 

    public bool Interact(Interactor interactor)
    {
        if (doorOpener && !isOn)
        {
            FindObjectOfType<AudioManager>().Play("Lever");
            door.OpenDoor();
            isOn = true;
            lever.Play("LeverOn", 0, 0.0f);      
        }

        if (platformCTRL && !isOn)
        {
            FindObjectOfType<AudioManager>().Play("Lever");
            foreach (GameObject i in platform)
            {
                i.GetComponent<MovePlatform>().movePlatform();
            }
            isOn = true;
            lever.Play("LeverOn", 0, 0.0f);
        }
        else if (platformCTRL && isOn)
        {
            FindObjectOfType<AudioManager>().Play("Lever");
            foreach(GameObject i in platform)
            {
                i.GetComponent<MovePlatform>().movePlatform();
            }
            isOn = false;
            lever.Play("LeverOff", 0, 0.0f);
        }
        return true;
    }

    public void Interact()
    {
        if (doorOpener && !isOn)
        {
            FindObjectOfType<AudioManager>().Play("Lever");
            door.OpenDoor();
            isOn = true;
            lever.Play("LeverOn", 0, 0.0f);
        }
        if (platformCTRL && !isOn)
        {
            FindObjectOfType<AudioManager>().Play("Lever");
            Debug.Log("On");
            foreach (GameObject i in platform)
            {
                i.GetComponent<MovePlatform>().movePlatform();
            }
            isOn = true;
            lever.Play("LeverOn", 0, 0.0f);          
            return;
        }
        if (platformCTRL && isOn)
        {
            FindObjectOfType<AudioManager>().Play("Lever");
            Debug.Log("Off");
            foreach (GameObject i in platform)
            {
                i.GetComponent<MovePlatform>().movePlatform(); 
            }
            isOn = false;
            lever.Play("LeverOff", 0, 0.0f);
            return;
        }
    }

}
