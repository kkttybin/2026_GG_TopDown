
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("적 이동 설정")]
    public float moveSpeed = 2f;
    public float chaseRange = 5f;
    public Transform player;
    public DialogueBox dialogueBox;

    private Rigidbody2D rb;

    [Header("방향별 애니메이션")]
    public Sprite[] downSprites;
    public Sprite[] upSprites;
    public Sprite[] leftSprites;
    public Sprite[] rightSprites;

    private Sprite[] currentSprites;
    private float frameTimer = 0f;
    private int frameIndex = 0;

    public float frameTime = 0.15f;

    private SpriteRenderer sr;

    // =================================
    // 본체 글리치 효과
    // =================================

    [Header("본체 글리치")]
    public bool useGlitch = true;

    public SpriteRenderer redGhostRenderer;
    public SpriteRenderer cyanGhostRenderer;

    public float glitchIntensity = 0.12f;
    public float glitchInterval = 0.04f;

    [Header("본체 노이즈")]
    public bool useNoise = true;

    public SpriteRenderer noiseRenderer;
    public Sprite noiseSprite;

    [Range(0f, 1f)]
    public float noiseOpacity = 0.8f;

    public float noiseFlickerSpeed = 0.08f;

    [Header("색상 왜곡")]
    public Color redColor =
        new Color(1f, 0.1f, 0.15f, 0.65f);

    public Color cyanColor =
        new Color(0f, 0.9f, 1f, 0.65f);

    // =================================
    // 주변 노이즈 오라
    // =================================

    [Header("주변 노이즈 오라")]
    public SpriteRenderer auraRenderer;

    [Range(0f, 2f)]
    public float auraIntensity = 1f;

    public float auraChaseMultiplier = 1.5f;

    private MaterialPropertyBlock auraBlock;

    // =================================
    // 추적 시 효과 강화
    // =================================

    [Header("추적 시 효과 강화")]
    [Range(1f, 3f)]
    public float chaseEffectMultiplier = 1.5f;

    private float glitchTimer;
    private float noiseTimer;

    private Vector3 redOriginalPosition;
    private Vector3 cyanOriginalPosition;
    private Vector3 noiseOriginalPosition;

    private bool isChasing = false;

    // =================================
    // 시작
    // =================================

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        currentSprites = downSprites;

        if (redGhostRenderer != null)
            redOriginalPosition =
                redGhostRenderer.transform.localPosition;

        if (cyanGhostRenderer != null)
            cyanOriginalPosition =
                cyanGhostRenderer.transform.localPosition;

        if (noiseRenderer != null)
        {
            noiseOriginalPosition =
                noiseRenderer.transform.localPosition;

            if (noiseSprite != null)
                noiseRenderer.sprite = noiseSprite;
        }

        // 주변 오라 초기화
        if (auraRenderer != null)
        {
            auraBlock = new MaterialPropertyBlock();

            auraRenderer.sprite = sr.sprite;
            auraRenderer.enabled = true;
        }

        UpdateHorrorEffects(1f);
    }

    // =================================
    // 업데이트
    // =================================

    private void Update()
    {
        if (player == null || rb == null || sr == null)
            return;

        Vector2 toPlayer =
            player.position - transform.position;

        isChasing = !(
            (dialogueBox != null && dialogueBox.isOpen)
            || toPlayer.magnitude > chaseRange
        );

        // 적 이동
        if (!isChasing)
        {
            rb.linearVelocity = Vector2.zero;
        }
        else
        {
            rb.linearVelocity =
                toPlayer.normalized * moveSpeed;

            // 방향별 애니메이션 선택
            if (Mathf.Abs(rb.linearVelocity.y) >
                Mathf.Abs(rb.linearVelocity.x))
            {
                if (rb.linearVelocity.y > 0)
                    currentSprites = upSprites;
                else
                    currentSprites = downSprites;
            }
            else
            {
                if (rb.linearVelocity.x < 0)
                    currentSprites = leftSprites;
                else
                    currentSprites = rightSprites;
            }
        }

        // 걷기 애니메이션
        if (rb.linearVelocity.sqrMagnitude > 0.01f)
        {
            frameTimer -= Time.deltaTime;

            if (frameTimer <= 0f)
            {
                frameTimer = frameTime;

                if (currentSprites != null &&
                    currentSprites.Length > 0)
                {
                    frameIndex++;

                    if (frameIndex >= currentSprites.Length)
                        frameIndex = 0;
                }
            }
        }
        else
        {
            frameIndex = 0;
            frameTimer = 0f;
        }

        if (currentSprites != null &&
            currentSprites.Length > 0)
        {
            sr.sprite = currentSprites[frameIndex];
        }

        // 본체 및 주변 공포 효과
        float effectPower = isChasing
            ? chaseEffectMultiplier
            : 1f;

        UpdateHorrorEffects(effectPower);

        UpdateAura();
    }

    // =================================
    // 본체 공포 효과
    // =================================

    private void UpdateHorrorEffects(float power)
    {
        if (useGlitch)
            UpdateGlitch(power);
        else
            ResetGlitch();

        if (useNoise)
            UpdateNoise(power);
        else if (noiseRenderer != null)
            noiseRenderer.enabled = false;
    }

    // =================================
    // 본체 글리치
    // =================================

    private void UpdateGlitch(float power)
    {
        if (redGhostRenderer == null ||
            cyanGhostRenderer == null)
            return;

        if (sr.sprite == null)
            return;

        redGhostRenderer.enabled = true;
        cyanGhostRenderer.enabled = true;

        redGhostRenderer.sprite = sr.sprite;
        cyanGhostRenderer.sprite = sr.sprite;

        redGhostRenderer.flipX = sr.flipX;
        cyanGhostRenderer.flipX = sr.flipX;

        redGhostRenderer.flipY = sr.flipY;
        cyanGhostRenderer.flipY = sr.flipY;

        redGhostRenderer.color = redColor;
        cyanGhostRenderer.color = cyanColor;

        glitchTimer -= Time.deltaTime;

        if (glitchTimer <= 0f)
        {
            glitchTimer = glitchInterval *
                Random.Range(0.5f, 1.5f);

            float offset = glitchIntensity * power;

            redGhostRenderer.transform.localPosition =
                redOriginalPosition +
                new Vector3(
                    Random.Range(-offset, offset),
                    Random.Range(-offset * 0.3f, offset * 0.3f),
                    0f
                );

            cyanGhostRenderer.transform.localPosition =
                cyanOriginalPosition +
                new Vector3(
                    Random.Range(-offset, offset),
                    Random.Range(-offset * 0.3f, offset * 0.3f),
                    0f
                );
        }
    }

    private void ResetGlitch()
    {
        if (redGhostRenderer != null)
        {
            redGhostRenderer.enabled = false;

            redGhostRenderer.transform.localPosition =
                redOriginalPosition;
        }

        if (cyanGhostRenderer != null)
        {
            cyanGhostRenderer.enabled = false;

            cyanGhostRenderer.transform.localPosition =
                cyanOriginalPosition;
        }
    }

    // =================================
    // 본체 노이즈
    // =================================

    private void UpdateNoise(float power)
    {
        if (noiseRenderer == null ||
            noiseSprite == null)
            return;

        noiseRenderer.enabled = true;

        noiseTimer -= Time.deltaTime;

        if (noiseTimer <= 0f)
        {
            noiseTimer = noiseFlickerSpeed *
                Random.Range(0.5f, 1.5f);

            float alpha = Random.Range(
                noiseOpacity * 0.45f,
                noiseOpacity
            );

            alpha = Mathf.Clamp01(alpha * power);

            noiseRenderer.color =
                new Color(1f, 1f, 1f, alpha);

            noiseRenderer.transform.localPosition =
                noiseOriginalPosition +
                new Vector3(
                    Random.Range(-0.08f, 0.08f),
                    Random.Range(-0.08f, 0.08f),
                    0f
                );

            noiseRenderer.transform.localScale =
                Vector3.one *
                Random.Range(0.95f, 1.05f);
        }
    }

    // =================================
    // 주변 노이즈 + 픽셀 글리치 오라
    // =================================

    private void UpdateAura()
    {
        if (auraRenderer == null ||
            auraBlock == null)
            return;

        // 본체 애니메이션과 이미지 동기화
        auraRenderer.sprite = sr.sprite;

        auraRenderer.flipX = sr.flipX;
        auraRenderer.flipY = sr.flipY;

        // 추적 시 오라 강화
        float power = isChasing
            ? auraIntensity * auraChaseMultiplier
            : auraIntensity;

        // 셰이더에 강도 전달
        auraRenderer.GetPropertyBlock(auraBlock);

        auraBlock.SetFloat(
            "_AuraIntensity",
            power
        );

        auraRenderer.SetPropertyBlock(auraBlock);
    }
}
