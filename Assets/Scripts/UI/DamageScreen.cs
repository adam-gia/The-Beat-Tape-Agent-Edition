using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DamageScreen : MonoBehaviour
{
    public Image damageImage;
    public GameObject damageScreen;
    float crossfade;

    void Start()
    {
        damageScreen.SetActive(true);
        damageImage.CrossFadeAlpha(0, 0.01f, false);
    }

    // Update is called once per frame
    void Update()
    {
        crossfade = ((100f - (float)GameData.playerHP) / 200f );

        damageImage.CrossFadeAlpha(crossfade, 0.01f, false);
        
    }
}
