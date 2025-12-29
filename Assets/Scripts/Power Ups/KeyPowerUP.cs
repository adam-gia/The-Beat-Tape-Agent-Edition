using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyPowerUP : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            FindObjectOfType<AudioManager>().Play("Health");
            other.GetComponent<PlayerLogic>().setKey(true);
            Destroy(gameObject);
        }
    }
}
