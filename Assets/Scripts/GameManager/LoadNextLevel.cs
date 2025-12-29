using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadNextLevel : MonoBehaviour
{
    public Loader.Scene nextLevel;
    private void OnEnable()
    {
        Loader.Load(nextLevel);
    }
}
