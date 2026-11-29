
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class PlayerStats : MonoBehaviour
{
    public TMP_Text statText;
    public GameObject gameOverPanel;

    [Header("체력바 이미지")]
    public Image healthBar;

    public Sprite normalImage;
    public Sprite damagedImage;
    public Sprite damagedImage2;
    public Sprite damagedImage3;
    public Sprite noHealthImage;

    void Start()
    {
        Time.timeScale = 1f;
        Refresh();
    }

    public void Refresh()
    {
        string a = "체력 " + GameData.hp + " / " + GameData.maxHp;
        string b = "\n공격력 " + GameData.attack;

        statText.text = a + b + "\n물약 " + GameData.potions;

        UpdateHealthBar();
    }

    void UpdateHealthBar()
    {
        if (healthBar == null) return;

        float hpPercent = (float)GameData.hp / GameData.maxHp;

        healthBar.fillAmount = hpPercent;

        if (GameData.hp <= 0)
        {
            healthBar.sprite = noHealthImage;
        }
        else if (hpPercent > 0.75f)
        {
            healthBar.sprite = normalImage;
        }
        else if (hpPercent > 0.5f)
        {
            healthBar.sprite = damagedImage;
        }
        else if (hpPercent > 0.25f)
        {
            healthBar.sprite = damagedImage2;
        }
        else
        {
            healthBar.sprite = damagedImage3;
        }
    }

    public void AddHp(int amount)
    {
        GameData.hp += amount;

        if (GameData.hp > GameData.maxHp)
        {
            GameData.hp = GameData.maxHp;
        }

        Refresh();
    }

    public void AddAttack(int amount)
    {
        GameData.attack += amount;
        Refresh();
    }

    public void AddPotion(int amount)
    {
        GameData.potions += amount;
        Refresh();
    }

    public void Damage(int amount)
    {
        GameData.hp -= amount;

        if (GameData.hp < 0)
        {
            GameData.hp = 0;
        }

        Refresh();

        if (GameData.hp <= 0)
        {
            Time.timeScale = 0f;
            gameOverPanel.SetActive(true);
        }
    }

    public void Restart()
    {
        GameData.Reset();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
