
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class Cutscene : MonoBehaviour
{
    [Header("대사")]
    public DialogueLine[] lines;

    [Header("초상화")]
    public Image picture;

    [Header("이름")]
    public TMP_Text nameText;

    [Header("글리치 패널")]
    public GameObject glitchPanel;
    public TMP_Text glitchBodyText;
    public GlitchEffect glitchEffect;

    [Header("일반 패널")]
    public GameObject normalPanel;
    public TMP_Text normalBodyText;

    [Header("타이핑 설정")]
    public float typingSpeed = 0.05f;

    [Header("다음 씬")]
    public string nextScene;

    private int index = 0;
    private bool isTyping = false;

    private Coroutine typingCoroutine;

    void Start()
    {
        Time.timeScale = 1f;

        if (lines == null || lines.Length == 0)
        {
            Debug.LogWarning("컷신 대사가 없습니다.");
            return;
        }

        Show();
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (!Keyboard.current.eKey.wasPressedThisFrame)
            return;

        if (isTyping)
        {
            FinishTyping();
        }
        else
        {
            NextLine();
        }
    }

    // 현재 대사 표시
    void Show()
    {
        if (index < 0 || index >= lines.Length)
            return;

        DialogueLine line = lines[index];

        if (nameText != null)
            nameText.text = line.speaker;

        if (picture != null)
        {
            picture.sprite = line.portrait;
            picture.enabled = line.portrait != null;
        }

        // 글리치 대사
        if (line.useGlitch)
        {
            normalPanel.SetActive(false);
            glitchPanel.SetActive(true);

            if (glitchEffect != null)
            {
                glitchEffect.StopEffect();
                glitchEffect.PlayEffect();
            }

            StartTyping(glitchBodyText, line.text);
        }
        // 일반 대사
        else
        {
            if (glitchEffect != null)
                glitchEffect.StopEffect();

            glitchPanel.SetActive(false);
            normalPanel.SetActive(true);

            StartTyping(normalBodyText, line.text);
        }
    }

    // 타이핑 시작
    void StartTyping(TMP_Text target, string message)
    {
        if (target == null)
        {
            Debug.LogError("대사 Text가 연결되지 않았습니다.");
            return;
        }

        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        typingCoroutine = StartCoroutine(
            TypeText(target, message)
        );
    }

    // 글자 출력
    IEnumerator TypeText(TMP_Text target, string message)
    {
        isTyping = true;
        target.text = "";

        foreach (char letter in message)
        {
            target.text += letter;

            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
        typingCoroutine = null;
    }

    // 타이핑 중 E키를 누르면 전체 문장 표시
    void FinishTyping()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        DialogueLine line = lines[index];

        TMP_Text target = line.useGlitch
            ? glitchBodyText
            : normalBodyText;

        if (target != null)
            target.text = line.text;

        isTyping = false;
    }

    // 다음 대사
    void NextLine()
    {
        index++;

        if (index < lines.Length)
        {
            Show();
        }
        else
        {
            EndCutscene();
        }
    }

    // 컷신 종료
    void EndCutscene()
    {
        if (glitchEffect != null)
            glitchEffect.StopEffect();

        if (!string.IsNullOrEmpty(nextScene))
        {
            SceneManager.LoadScene(nextScene);
        }
        else
        {
            Debug.LogError("Next Scene이 설정되지 않았습니다.");
        }
    }
}
