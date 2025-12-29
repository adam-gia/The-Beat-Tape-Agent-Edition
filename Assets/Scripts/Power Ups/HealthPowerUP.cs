using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthPowerUP : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            FindObjectOfType<AudioManager>().Play("Health");
            other.GetComponent<PlayerLogic>().setHP(100);
            Destroy(gameObject);
        }
    }
   
}
