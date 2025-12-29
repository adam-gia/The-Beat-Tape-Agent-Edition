
public static class GameData
{
    //Player
    public static int playerHP { get; set; }
    public static int magazineSize { get; set; }
    public static int bulletsLeft { get; set; }
    public static bool isDead { get; set; }

    public static bool initPlayer;

    //Settings
    public static float musicVolume { get; set; }
    public static float sfxVolume { get; set; }

    public static bool initSettings;

    public static void initPlayerData()
    {
        if (!initPlayer)
        {
            playerHP = 100;
            magazineSize = 8;
            bulletsLeft = magazineSize;
            isDead = false;
            initPlayer = true;
        }
    }

    public static void initGameSettings()
    {
        if (!initSettings)
        {
            musicVolume = 1;
            sfxVolume = 1;
            initSettings = true;
        }
    }
}
