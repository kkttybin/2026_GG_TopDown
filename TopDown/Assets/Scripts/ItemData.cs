using UnityEngine;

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
}