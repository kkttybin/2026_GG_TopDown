
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class DialogueBox : MonoBehaviour
{
    [Header("대화창")]
    public GameObject panel;
    public TMP_Text nameText;
    public TMP_Text bodyText;

    [Header("선택지")]
    public GameObject choicePanel;
    public TMP_Text choiceText1;
    public TMP_Text choiceText2;

    [Header("선택 표시")]
    public Color selectedColor = Color.yellow;
    public Color normalColor = Color.white;

    private const string SelectionMark = "▶ ";
    private const string EmptyMark = "　";

    [Header("초상화")]
    public Image portraitImage;

    [Header("사운드")]
    public AudioSource nextSound;
    public AudioSource typingSound;

    [Header("타이핑 설정")]
    public float typingSpeed = 0.05f;

    [Header("글리치 효과")]
    public GlitchEffect glitchEffect;

    [Header("상태")]
    public bool isOpen = false;
    public Talk nearTalk;
    public Door nearDoor;

    private Talk current;
    private int index = 0;
    private bool choosing = false;
    private int selectedChoice = 1;
    private bool isTyping = false;

    private Coroutine typingCoroutine;

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (isOpen)
        {
            if (choosing)
            {
                if (Keyboard.current.upArrowKey.wasPressedThisFrame ||
                    Keyboard.current.downArrowKey.wasPressedThisFrame)
                {
                    ChangeSelection();
                }

                if (Keyboard.current.eKey.wasPressedThisFrame)
                {
                    Choose(selectedChoice);
                }

                return;
            }

            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                if (isTyping)
                {
                    FinishTyping();
                }
                else
                {
                    NextLine();
                }
            }

            return;
        }

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (nearTalk != null)
            {
                nearTalk.Say();
            }
            else if (nearDoor != null)
            {
                nearDoor.Use();
            }
        }
    }

    public void Open(Talk talk)
    {
        if (talk == null || isOpen)
            return;

        current = talk;
        index = 0;

        isOpen = true;
        choosing = false;

        panel.SetActive(true);
        choicePanel.SetActive(false);

        NextLine();
    }

    void NextLine()
    {
        if (current == null)
            return;

        if (index >= current.lines.Length)
        {
            if (!string.IsNullOrEmpty(current.choice1))
            {
                ShowChoices();
            }
            else
            {
                Close();
            }

            return;
        }

        DialogueLine line = current.lines[index];

        if (nameText != null)
            nameText.text = line.speaker;

        if (portraitImage != null)
        {
            portraitImage.sprite = line.portrait;
            portraitImage.enabled = line.portrait != null;
        }

        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        if (glitchEffect != null)
        {
            float duration = Mathf.Max(
                0.8f,
                line.text.Length * typingSpeed
            );

            glitchEffect.PlayEffect(duration);
        }

        typingCoroutine = StartCoroutine(TypeText(line.text));

        index++;

        if (nextSound != null)
            nextSound.Play();
    }

    IEnumerator TypeText(string message)
    {
        isTyping = true;
        bodyText.text = "";

        foreach (char letter in message)
        {
            bodyText.text += letter;

            if (typingSound != null &&
                typingSound.clip != null &&
                !char.IsWhiteSpace(letter))
            {
                typingSound.PlayOneShot(typingSound.clip);
            }

            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
        typingCoroutine = null;
    }

    void FinishTyping()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        if (current == null || index <= 0)
            return;

        DialogueLine line = current.lines[index - 1];

        bodyText.text = line.text;
        isTyping = false;
    }

    void ShowChoices()
    {
        choosing = true;
        selectedChoice = 1;

        choicePanel.SetActive(true);

        UpdateSelection();
    }

    void ChangeSelection()
    {
        selectedChoice = selectedChoice == 1 ? 2 : 1;

        UpdateSelection();
    }

    void UpdateSelection()
    {
        if (selectedChoice == 1)
        {
            choiceText1.text = SelectionMark + current.choice1;
            choiceText1.color = selectedColor;

            choiceText2.text = EmptyMark + current.choice2;
            choiceText2.color = normalColor;
        }
        else
        {
            choiceText1.text = EmptyMark + current.choice1;
            choiceText1.color = normalColor;

            choiceText2.text = SelectionMark + current.choice2;
            choiceText2.color = selectedColor;
        }
    }

    void Choose(int choice)
    {
        choosing = false;
        choicePanel.SetActive(false);

        if (choice == 1)
        {
            current.onChoice1.Invoke();
        }
        else
        {
            current.onChoice2.Invoke();
        }

        Close();
    }

    public void Close()
    {
        if (current == null)
            return;

        Talk finishedTalk = current;

        isOpen = false;
        choosing = false;
        isTyping = false;

        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        if (glitchEffect != null)
            glitchEffect.StopEffect();

        panel.SetActive(false);
        choicePanel.SetActive(false);

        current = null;

        // 대화 종료 및 아이템 보상 실행
        finishedTalk.FinishDialogue();
    }
}
