using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorController : MonoBehaviour
{
    [SerializeField] private Animator door;

    [SerializeField] private bool openOnTrigger = false, closeOnTrigger = false;

    private bool isOpen = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (openOnTrigger)
            {            
                OpenDoor();
            }
            else if (closeOnTrigger)
            {
                CloseDoor();
            }
        }
    }

    public void OpenDoor()
    {
        if (!isOpen)
        {
            door.Play("DoorOpen", 0, 0.0f);
            FindObjectOfType<AudioManager>().Play("DoorOpen");
            //gameObject.SetActive(false);
            isOpen = true;
        }
    }

    public void CloseDoor()
    {
        if (isOpen)
        {
            door.Play("DoorClose", 0, 0.0f);
            //gameObject.SetActive(false);
            isOpen = false;
        }
    }
}
