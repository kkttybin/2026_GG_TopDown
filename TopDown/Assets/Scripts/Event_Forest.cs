
using UnityEngine;

public class EventForestTrigger : MonoBehaviour
{
    [Header("대화 시스템")]
    public DialogueBox dialogueBox;

    [Header("대화 내용")]
    public Talk forestTalk;

    private bool hasTriggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (hasTriggered)
            return;

        if (dialogueBox == null || forestTalk == null)
        {
            Debug.LogError("Event_Forest의 DialogueBox 또는 Talk가 연결되지 않았습니다.");
            return;
        }

        hasTriggered = true;

        dialogueBox.Open(forestTalk);
    }
}
