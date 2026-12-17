
using UnityEngine;
using UnityEngine.Events;

public class Talk : MonoBehaviour
{
    [Header("대화 내용")]
    public DialogueLine[] lines;

    [Header("선택지")]
    public string choice1;
    public string choice2;

    [Header("선택 이벤트")]
    public UnityEvent onChoice1;
    public UnityEvent onChoice2;
    public UnityEvent onEnd;

    [Header("상호작용")]
    public GameObject prompt;
    public DialogueBox dialogueBox;

    [Header("수색 아이템 보상")]
    public SearchReward searchReward;

    // 대화 시작
    public void Say()
    {
        if (dialogueBox == null)
        {
            Debug.LogError("DialogueBox가 연결되지 않았습니다.");
            return;
        }

        dialogueBox.Open(this);
    }

    // 다른 대화로 변경
    public void ChangeTo(Talk next)
    {
        if (next == null)
            return;

        lines = next.lines;
        choice1 = next.choice1;
        choice2 = next.choice2;

        onChoice1 = next.onChoice1;
        onChoice2 = next.onChoice2;
        onEnd = next.onEnd;

        searchReward = next.searchReward;
    }

    // 대화가 완전히 끝났을 때 실행
    public void FinishDialogue()
    {
        // 수색 아이템 지급
        if (searchReward != null)
        {
            searchReward.GiveReward();
        }

        // 기존 대화 종료 이벤트 실행
        onEnd?.Invoke();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (prompt != null)
                prompt.SetActive(true);

            if (dialogueBox != null)
                dialogueBox.nearTalk = this;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (prompt != null)
                prompt.SetActive(false);

            if (dialogueBox != null &&
                dialogueBox.nearTalk == this)
            {
                dialogueBox.nearTalk = null;
            }
        }
    }
}
