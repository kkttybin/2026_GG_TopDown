
using UnityEngine;

public class Door : MonoBehaviour
{
    [Header("문 이동 설정")]
    public Transform target;
    public GameObject prompt;

    [Header("대화 설정")]
    public DialogueBox dialogueBox;
    public Talk lockedTalk;

    [Header("열쇠 설정")]
    public KeyType requiredKey = KeyType.None;
    public int needKeys = 1;

    private Transform player;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        player = other.transform;

        if (prompt != null)
            prompt.SetActive(true);

        if (dialogueBox != null)
            dialogueBox.nearDoor = this;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (prompt != null)
            prompt.SetActive(false);

        if (dialogueBox != null)
            dialogueBox.nearDoor = null;

        player = null;
    }

    public void Use()
    {
        if (player == null)
            return;

        Inventory inventory =
            player.GetComponentInParent<Inventory>();

        if (inventory == null)
        {
            Debug.LogError("Player의 Inventory를 찾을 수 없습니다.");
            return;
        }

        // 열쇠가 필요 없는 문
        if (requiredKey == KeyType.None)
        {
            OpenDoor();
            return;
        }

        int keyCount = 0;

        // 필요한 열쇠 종류만 확인
        switch (requiredKey)
        {
            case KeyType.Normal:
                keyCount = inventory.keys;
                break;

            case KeyType.Red:
                keyCount = inventory.redKeys;
                break;

            case KeyType.Blue:
                keyCount = inventory.blueKeys;
                break;

            case KeyType.Gold:
                keyCount = inventory.goldKeys;
                break;

            case KeyType.Black:
                keyCount = inventory.blackKeys;
                break;

            default:
                Debug.LogError("잘못된 열쇠 종류입니다.");
                return;
        }

        // 필요한 열쇠 개수 확인
        if (keyCount >= Mathf.Max(1, needKeys))
        {
            OpenDoor();
        }
        else
        {
            // 열쇠가 부족하면 대화 출력
            if (lockedTalk != null)
            {
                lockedTalk.Say();
            }
        }
    }

    void OpenDoor()
    {
        if (target == null)
        {
            Debug.LogError("Door의 Target이 연결되지 않았습니다.");
            return;
        }

        player.position = target.position;

        if (prompt != null)
            prompt.SetActive(false);

        if (dialogueBox != null)
            dialogueBox.nearDoor = null;

        player = null;
    }
}
