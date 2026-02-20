using UnityEngine.Audio;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public Sound[] sounds;
    public Sound[] music;
    private bool isWalking;

    public enum Music
    {
        Menu,
        Level1,
        Level2,
        Level3,
    }

    public static AudioManager instance;
    void Awake()
    {
        if (instance == null)
            instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        foreach (Sound s in sounds)
        {
            s.source = gameObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;

            s.source.volume = s.volume;
            s.source.loop = s.loop;
            s.source.spatialBlend = s.space;
            s.source.outputAudioMixerGroup = s.mixerGroup;
        }

        foreach (Sound s in music)
        {
            s.source = gameObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;

            s.source.volume = s.volume;
            s.source.loop = s.loop;
            s.source.spatialBlend = s.space;
            s.source.outputAudioMixerGroup = s.mixerGroup;
        }
        //DontDestroyOnLoad(gameObject);

        
    }
    private void Start()
    {
        Play("City Noise");
    }
    public void startWalking()
    {
        if (!isWalking)
        {
            isWalking = true;
            Sound s = Array.Find(sounds, sound => sound.name == "Running");
            if (s == null)
                return;
            s.source.Play();
        }
    }

    public void stopWalking()
    {
        if (isWalking)
        {
            isWalking = false;
            Sound s = Array.Find(sounds, sound => sound.name == "Running");
            if (s == null)
                return;
            s.source.Stop();
        }
    }

    public void PlayLevelMusic()
    {
        Sound s = Array.Find(music, sound => sound.name == SceneManager.GetActiveScene().name);
        //Debug.Log(SceneManager.GetActiveScene().name);
        if (s == null)
        {
            Debug.Log("Music not available");
            return;
        }
        s.source.Play();
    }

    public void StopLevelMusic()
    {
        Sound s = Array.Find(music, sound => sound.name == SceneManager.GetActiveScene().name);
        //Debug.Log(song.ToString());
        if (s == null)
            return;
        s.source.Stop();
    }

    public void Play(string name)
    {
        Sound s = Array.Find(sounds, sound => sound.name == name);
        if (s == null)
            return;
        s.source.Play();
    }

    public void Stop(string name)
    {
        Sound s = Array.Find(sounds, sound => sound.name == name);
        if (s == null)
            return;
        s.source.Stop();

    }
}
