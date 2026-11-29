using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

public class Pickup : MonoBehaviour
{
    [Header("이벤트")]
    public UnityEvent onPick;

    [Header("획득 알림 판넬")]
    public GameObject itemGetPanel;
    public Image itemIcon;
    public TMP_Text itemNameText;

    [Header("인벤토리 연결")]
    public InventoryManager inventory;
    public ItemData itemData;

    private bool isPickedUp = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (isPickedUp)
            return;

        if (inventory == null || itemData == null)
        {
            Debug.LogError(
                "InventoryManager 또는 ItemData가 연결되지 않았습니다."
            );
            return;
        }

        isPickedUp = true;

        // 인벤토리에 아이템 추가
        inventory.AddItem(itemData);

        // 획득 판넬 표시
        ShowItemNotification();

        // 이벤트 실행
        onPick?.Invoke();

        // 필드 아이템 제거
        Destroy(gameObject);
    }

    void ShowItemNotification()
    {
        if (itemGetPanel == null)
        {
            Debug.LogError("ItemGetPanel이 연결되지 않았습니다.");
            return;
        }

        if (itemIcon != null)
        {
            itemIcon.sprite = itemData.icon;
            itemIcon.enabled = itemData.icon != null;
        }

        if (itemNameText != null)
        {
            itemNameText.text = itemData.itemName;
        }

        // 기존 판넬을 재사용
        itemGetPanel.SetActive(false);
        itemGetPanel.SetActive(true);
    }
}