
using UnityEngine;

public static class GameData
{
    public static int maxHp = 10;
    public static int hp = 10;
    public static int attack = 2;
    public static int potions = 0;

    [Header("열쇠 데이터")]
    public static int keys = 0;
    public static int redKeys = 0;
    public static int blueKeys = 0;
    public static int goldKeys = 0;
    public static int blackKeys = 0;

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Init()
    {
        Reset();
    }

    public static void Reset()
    {
        maxHp = 10;
        hp = 10;
        attack = 2;
        potions = 0;

        keys = 0;
        redKeys = 0;
        blueKeys = 0;
        goldKeys = 0;
        blackKeys = 0;
    }
}
