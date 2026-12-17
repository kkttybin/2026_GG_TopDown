
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class GlitchEffect : MonoBehaviour
{
    [Header("글리치 활성화")]
    public bool enableGlitch = true;

    [Header("메인 텍스트")]
    public TMP_Text targetText;

    [Header("RGB 분리 텍스트")]
    public TMP_Text redText;
    public TMP_Text blueText;

    [Header("원본 노이즈 이미지")]
    public RawImage noiseOverlay;

    [Header("노이즈 투명도 설정")]
    [Range(0f, 1f)]
    public float minNoiseAlpha = 0.65f;

    [Range(0f, 1f)]
    public float maxNoiseAlpha = 0.9f;

    [Header("노이즈 투명도 깜빡임")]
    public bool noiseAlphaFlicker = true;

    [Header("글자 흔들림")]
    public float textJitter = 5f;

    [Header("RGB 분리 강도")]
    public float rgbOffset = 3f;

    [Header("노이즈 움직임")]
    public float noiseJitter = 12f;
    public float noiseScrollSpeed = 0.15f;

    [Header("효과 속도")]
    public float flickerSpeed = 0.035f;

    private Vector3 originalTextPosition;
    private Vector3 originalNoisePosition;
    private Vector3 originalRedPosition;
    private Vector3 originalBluePosition;

    private Color originalTextColor;
    private Color originalNoiseColor;
    private Color originalRedColor;
    private Color originalBlueColor;

    private Rect originalNoiseUV;

    private Coroutine effectCoroutine;

    private bool isPlaying = false;

    void Awake()
    {
        // 메인 텍스트 원래 위치와 색상 저장
        if (targetText != null)
        {
            originalTextPosition =
                targetText.rectTransform.localPosition;

            originalTextColor = targetText.color;
        }

        // 노이즈 이미지 원래 상태 저장
        if (noiseOverlay != null)
        {
            originalNoisePosition =
                noiseOverlay.rectTransform.localPosition;

            originalNoiseColor = noiseOverlay.color;
            originalNoiseUV = noiseOverlay.uvRect;

            noiseOverlay.raycastTarget = false;
            noiseOverlay.gameObject.SetActive(false);
        }

        // 빨간색 텍스트
        if (redText != null)
        {
            originalRedPosition =
                redText.rectTransform.localPosition;

            originalRedColor = redText.color;
            redText.raycastTarget = false;
        }

        // 파란색 텍스트
        if (blueText != null)
        {
            originalBluePosition =
                blueText.rectTransform.localPosition;

            originalBlueColor = blueText.color;
            blueText.raycastTarget = false;
        }
    }

    // 글리치 시작
    public void PlayEffect(float duration = 0f)
    {
        if (!enableGlitch)
            return;

        StopEffect();

        isPlaying = true;

        if (noiseOverlay != null)
            noiseOverlay.gameObject.SetActive(true);

        if (redText != null)
            redText.gameObject.SetActive(true);

        if (blueText != null)
            blueText.gameObject.SetActive(true);

        effectCoroutine = StartCoroutine(GlitchRoutine());
    }

    // 글리치 계속 실행
    IEnumerator GlitchRoutine()
    {
        while (isPlaying && enableGlitch)
        {
            ApplyGlitch();

            yield return new WaitForSeconds(
                Mathf.Max(0.01f, flickerSpeed)
            );
        }

        ResetEffect();
        effectCoroutine = null;
    }

    // 글리치 효과 적용
    void ApplyGlitch()
    {
        // 메인 텍스트 흔들림
        if (targetText != null)
        {
            Vector3 offset = new Vector3(
                Random.Range(-textJitter, textJitter),
                Random.Range(-textJitter, textJitter),
                0f
            );

            targetText.rectTransform.localPosition =
                originalTextPosition + offset;
        }

        // 빨간색 RGB 분리
        if (redText != null)
        {
            redText.text = targetText != null
                ? targetText.text : "";

            Vector3 offset = new Vector3(
                Random.Range(-rgbOffset, rgbOffset),
                0f,
                0f
            );

            redText.rectTransform.localPosition =
                originalRedPosition + offset;
        }

        // 파란색 RGB 분리
        if (blueText != null)
        {
            blueText.text = targetText != null
                ? targetText.text : "";

            Vector3 offset = new Vector3(
                Random.Range(-rgbOffset, rgbOffset),
                0f,
                0f
            );

            blueText.rectTransform.localPosition =
                originalBluePosition + offset;
        }

        // 노이즈 이미지 움직임
        if (noiseOverlay != null)
        {
            Vector3 offset = new Vector3(
                Random.Range(-noiseJitter, noiseJitter),
                Random.Range(-noiseJitter, noiseJitter),
                0f
            );

            noiseOverlay.rectTransform.localPosition =
                originalNoisePosition + offset;

            // 노이즈 이미지 UV 이동
            Rect uv = originalNoiseUV;

            uv.x += Random.Range(
                -noiseScrollSpeed,
                noiseScrollSpeed
            );

            uv.y += Random.Range(
                -noiseScrollSpeed,
                noiseScrollSpeed
            );

            noiseOverlay.uvRect = uv;

            // 노이즈 투명도 조절
            Color c = originalNoiseColor;

            if (noiseAlphaFlicker)
            {
                c.a = Random.Range(
                    Mathf.Min(minNoiseAlpha, maxNoiseAlpha),
                    Mathf.Max(minNoiseAlpha, maxNoiseAlpha)
                );
            }
            else
            {
                c.a = minNoiseAlpha;
            }

            noiseOverlay.color = c;
        }
    }

    // 원래 상태로 복구
    public void ResetEffect()
    {
        if (targetText != null)
        {
            targetText.rectTransform.localPosition =
                originalTextPosition;

            targetText.color = originalTextColor;
        }

        if (noiseOverlay != null)
        {
            noiseOverlay.rectTransform.localPosition =
                originalNoisePosition;

            noiseOverlay.color = originalNoiseColor;
            noiseOverlay.uvRect = originalNoiseUV;

            noiseOverlay.gameObject.SetActive(false);
        }

        if (redText != null)
        {
            redText.rectTransform.localPosition =
                originalRedPosition;

            redText.color = originalRedColor;
            redText.gameObject.SetActive(false);
        }

        if (blueText != null)
        {
            blueText.rectTransform.localPosition =
                originalBluePosition;

            blueText.color = originalBlueColor;
            blueText.gameObject.SetActive(false);
        }
    }

    // 글리치 종료
    public void StopEffect()
    {
        isPlaying = false;

        if (effectCoroutine != null)
        {
            StopCoroutine(effectCoroutine);
            effectCoroutine = null;
        }

        ResetEffect();
    }

    // 글리치 켜기
    public void EnableEffect()
    {
        enableGlitch = true;
    }

    // 글리치 끄기
    public void DisableEffect()
    {
        enableGlitch = false;
        StopEffect();
    }

    void OnDestroy()
    {
        StopEffect();
    }
}
