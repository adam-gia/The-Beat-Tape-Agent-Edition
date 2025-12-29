using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeadScreen : MonoBehaviour
{
    [SerializeField] private GameObject deadScreen;
    private bool inDeadScreen = false;

    private void Start()
    {
        deadScreen.SetActive(false);   
    }

    public void Die()
    {
        Time.timeScale = 0;
        deadScreen.SetActive(true);
        inDeadScreen = true;
    }

    public void Respawn()
    {
        deadScreen.SetActive(false);
        Time.timeScale = 1f;

        inDeadScreen = false;
        
        Loader.Restart();
    }

    // Update is called once per frame
    void Update()
    {
        if (!inDeadScreen && GameData.isDead)
        {
            Die();
        }

        if (inDeadScreen && Input.GetKeyDown(KeyCode.E))
        {
            Respawn();
        }
    }
}
