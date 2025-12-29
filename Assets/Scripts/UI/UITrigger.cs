using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UITrigger : MonoBehaviour
{
    [SerializeField] private GameObject UI;
    private bool firstTrigger = true;

    private void OnTriggerEnter(Collider other)
    {
        if (firstTrigger)
        {
            UI.SetActive(true);
            firstTrigger = false;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        UI.SetActive(false);
    }
}
