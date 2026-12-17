
using UnityEngine;

public class SearchReward : MonoBehaviour
{
    [Header("획득 아이템")]
    public ItemData rewardItem;

    [Header("인벤토리")]
    public InventoryManager inventory;

    [Header("획득 효과음")]
    public AudioSource audioSource;
    public AudioClip getSound;

    [Header("획득 상태")]
    public bool alreadyReceived = false;

    public void GiveReward()
    {
        // 이미 획득했다면 종료
        if (alreadyReceived)
            return;

        // 아이템 확인
        if (rewardItem == null)
        {
            Debug.LogError("Reward Item이 연결되지 않았습니다.");
            return;
        }

        // 인벤토리 확인
        if (inventory == null)
        {
            Debug.LogError("InventoryManager가 연결되지 않았습니다.");
            return;
        }

        // 인벤토리에 아이템 추가
        inventory.AddItem(rewardItem);

        // 획득 효과음
        if (audioSource != null && getSound != null)
        {
            audioSource.PlayOneShot(getSound);
        }

        // 중복 획득 방지
        alreadyReceived = true;

        Debug.Log(rewardItem.itemName + " 획득 완료!");
    }
}
