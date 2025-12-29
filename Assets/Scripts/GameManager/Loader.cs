using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Loader 
{
    public enum Scene
    {
       MainMenu,
       Intro,
       Level1,
       Level2,
       Level3,
       Loading,
    }

    private static Action onLoaderCallback;

    public static void LoadMainMenu()
    {
        GameData.initPlayer = false;
        Load(Scene.MainMenu);
    }

    public static void Play()
    {
        GameData.initPlayer = false;
        Load(Scene.Intro);
    }

    public static void Restart()
    {
        //GameData.initPlayer = false;
        String currentScene = SceneManager.GetActiveScene().name;
        GameData.initPlayer = false;
        Load(currentScene);
    }

    public static void Load(String scene)
    {
        onLoaderCallback = () =>
        {
            GameData.initGameSettings();
            GameData.initPlayerData();
            SceneManager.LoadScene(scene);
        };

        SceneManager.LoadScene(Scene.Loading.ToString());

    }
    public static void Load(Scene scene)
    {
        onLoaderCallback = () =>
        {
            GameData.initPlayerData();
            SceneManager.LoadScene(scene.ToString());
        };

        SceneManager.LoadScene(Scene.Loading.ToString());

    }

    public static void LoaderCallback()
    {
        if (onLoaderCallback != null) {
            onLoaderCallback();
            onLoaderCallback = null;
        }
    }
}
