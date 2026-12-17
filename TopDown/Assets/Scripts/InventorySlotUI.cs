
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventorySlotUI : MonoBehaviour
{
    [Header("아이템 이미지")]
    public Image itemIcon;

    [Header("아이템 이름")]
    public TMP_Text itemNameText;

    [Header("선택 테두리")]
    public Image selectionFrame;

    public void Setup(
        InventoryManager.InventoryEntry entry,
        bool selected)
    {
        if (entry == null || entry.item == null)
            return;

        // 아이템 이미지
        if (itemIcon != null)
        {
            itemIcon.sprite = entry.item.icon;
            itemIcon.enabled = entry.item.icon != null;
        }

        // 아이템 이름
        if (itemNameText != null)
        {
            itemNameText.text = entry.item.itemName;
        }

        // 선택 테두리
        if (selectionFrame != null)
        {
            selectionFrame.gameObject.SetActive(selected);
        }
    }
}
