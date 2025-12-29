using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayMusic : MonoBehaviour
{
    private void Start()
    {
         FindObjectOfType<AudioManager>().PlayLevelMusic();
    }
}
