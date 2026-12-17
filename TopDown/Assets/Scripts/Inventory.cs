
using UnityEngine;
using TMPro;

public class Inventory : MonoBehaviour
{
    [Header("일반 열쇠")]
    public int keys = 0;
    public TMP_Text keyText;

    [Header("붉은 열쇠")]
    public int redKeys = 0;
    public TMP_Text redKeyText;

    [Header("푸른 열쇠")]
    public int blueKeys = 0;
    public TMP_Text blueKeyText;

    [Header("황금 열쇠")]
    public int goldKeys = 0;
    public TMP_Text goldKeyText;

    [Header("검은 열쇠")]
    public int blackKeys = 0;
    public TMP_Text blackKeyText;

    public void AddKey()
    {
        keys++;
        SaveKeys();
        UpdateKeyUI();
    }

    public void AddRedKey()
    {
        redKeys++;
        SaveKeys();
        UpdateKeyUI();
    }

    public void AddBlueKey()
    {
        blueKeys++;
        SaveKeys();
        UpdateKeyUI();
    }

    public void AddGoldKey()
    {
        goldKeys++;
        SaveKeys();
        UpdateKeyUI();
    }

    public void AddBlackKey()
    {
        blackKeys++;
        SaveKeys();
        UpdateKeyUI();
    }

    void SaveKeys()
    {
        GameData.keys = keys;
        GameData.redKeys = redKeys;
        GameData.blueKeys = blueKeys;
        GameData.goldKeys = goldKeys;
        GameData.blackKeys = blackKeys;
    }

    void UpdateKeyUI()
    {
        if (keyText != null)
            keyText.text = "일반 열쇠 " + keys;

        if (redKeyText != null)
            redKeyText.text = "붉은 열쇠 " + redKeys;

        if (blueKeyText != null)
            blueKeyText.text = "푸른 열쇠 " + blueKeys;

        if (goldKeyText != null)
            goldKeyText.text = "황금 열쇠 " + goldKeys;

        if (blackKeyText != null)
            blackKeyText.text = "검은 열쇠 " + blackKeys;
    }

    void Start()
    {
        keys = GameData.keys;
        redKeys = GameData.redKeys;
        blueKeys = GameData.blueKeys;
        goldKeys = GameData.goldKeys;
        blackKeys = GameData.blackKeys;

        UpdateKeyUI();
    }
}
