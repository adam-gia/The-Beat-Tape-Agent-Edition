using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private void Awake()
    {
        GameData.initGameSettings();    
    }

    private void Start()
    {
        musicSlider.value = GameData.musicVolume;
        sfxSlider.value = GameData.sfxVolume;
        //setMusicVolume();
        //setSFXVolume();
    }

    public void setMusicVolume()
    {
        float volume = musicSlider.value;
        GameData.musicVolume = volume;
        mixer.SetFloat("music", Mathf.Log10(volume)*20);
    }

    public void setSFXVolume()
    {
        float volume = sfxSlider.value;
        GameData.sfxVolume = volume;
        mixer.SetFloat("sfx", Mathf.Log10(volume) * 20);
    }

}
