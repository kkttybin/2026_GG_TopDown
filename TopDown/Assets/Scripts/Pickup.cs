
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

public class Pickup : MonoBehaviour
{
    [Header("이벤트")]
    public UnityEvent onPick;

    [Header("아이템 정보")]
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

        Inventory keyInventory =
            other.GetComponentInParent<Inventory>();

        // 열쇠 아이템 검사
        if (itemData.itemType == ItemType.Key)
        {
            if (keyInventory == null)
            {
                Debug.LogError(
                    "Player에 Inventory 컴포넌트가 없습니다."
                );
                return;
            }

            if (itemData.keyType == KeyType.None)
            {
                Debug.LogError(
                    "열쇠 종류가 지정되지 않았습니다."
                );
                return;
            }
        }

        isPickedUp = true;

        // 인벤토리에 아이템 추가
        inventory.AddItem(itemData);

        // 열쇠 종류별 개수 증가
        if (itemData.itemType == ItemType.Key)
        {
            switch (itemData.keyType)
            {
                case KeyType.Normal:
                    keyInventory.AddKey();
                    break;

                case KeyType.Red:
                    keyInventory.AddRedKey();
                    break;

                case KeyType.Blue:
                    keyInventory.AddBlueKey();
                    break;

                case KeyType.Gold:
                    keyInventory.AddGoldKey();
                    break;

                case KeyType.Black:
                    keyInventory.AddBlackKey();
                    break;
            }
        }

        // 아이템 정보 설정
        if (itemIcon != null)
        {
            itemIcon.sprite = itemData.icon;
            itemIcon.enabled = itemData.icon != null;
        }

        if (itemNameText != null)
        {
            itemNameText.text = itemData.itemName;
        }

        // 이벤트 실행
        onPick?.Invoke();

        // 필드 아이템 제거
        Destroy(gameObject);
    }
}
