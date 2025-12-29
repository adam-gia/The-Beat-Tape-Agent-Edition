using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExtentedMugPowerUP : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            FindObjectOfType<AudioManager>().Play("Health");
            other.GetComponent<GunLogic>().setMagazineSize(12);
            Destroy(gameObject);
        }
    }
}
