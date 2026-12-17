
// =========================
// 3. 강한 캐릭터 표면 노이즈
// =========================

float2 noiseUV =
    uv * _NoiseScale
    + float2(time, time * 0.43);

float noiseValue = tex2D(
    _NoiseTex,
    noiseUV
).r;

// 흑백 노이즈 패턴 강화
float noisePattern = step(
    0.5,
    noiseValue
);

// 원본과 강한 흑백 노이즈 합성
fixed3 noisyColor = lerp(
    rgbColor * 0.15,
    fixed3(1, 1, 1),
    noisePattern
);

fixed3 finalColor = lerp(
    rgbColor,
    noisyColor,
    _NoiseStrength
);

// =========================
// 4. 가로 스캔라인
// =========================

float scanline = sin(
    uv.y * _ScanlineScale
    + time * 8
);

finalColor -=
    scanline * _ScanlineStrength * 0.2;

// =========================
// 5. 불규칙한 깜빡임
// =========================

float flashRandom = HashNoise(
    float2(floor(time * 3), 17.0)
);

float flash = step(
    0.94,
    flashRandom
) * _FlashStrength;

finalColor += flash;

// =========================
// 6. 최종 색상
// =========================

finalColor = saturate(finalColor);

// 원본 PNG 알파 유지
fixed alpha = original.a * i.color.a;

return fixed4(
    finalColor * i.color.rgb,
    alpha
);
