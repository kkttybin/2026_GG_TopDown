
using UnityEngine;

public enum ItemType
{
    Normal,
    Heal,
    Key
}

public enum KeyType
{
    None,
    Normal,
    Red,
    Blue,
    Gold,
    Black
}

[CreateAssetMenu(fileName = "NewItem", menuName = "Inventory/Item")]
public class ItemData : ScriptableObject
{
    [Header("아이템 이름")]
    public string itemName;

    [Header("아이템 설명")]
    [TextArea(3, 6)]
    public string description;

    [Header("아이템 이미지")]
    public Sprite icon;

    [Header("아이템 상세 이미지")]
    public Sprite detailImage;

    [Header("아이템 종류")]
    public ItemType itemType = ItemType.Normal;

    [Header("회복량")]
    public int healAmount = 30;

    [Header("열쇠 종류")]
    public KeyType keyType = KeyType.None;

    [Header("일기장 설정")]
    public bool isDiary = false;

    [TextArea(5, 15)]
    public string diaryText;
}
