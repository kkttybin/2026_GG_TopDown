
Shader "Custom/EnemyAura"
{
    Properties
    {
        [PerRendererData] _MainTex ("Enemy Sprite", 2D) = "white" {}
        _NoiseTex ("Noise Texture", 2D) = "white" {}

        _AuraIntensity ("Aura Intensity", Range(0,2)) = 1
        _AuraAlpha ("Aura Opacity", Range(0,1)) = 0.8
        _NoiseScale ("Noise Scale", Range(1,150)) = 65
        _NoiseSpeed ("Noise Speed", Range(0,20)) = 8

        _GlitchStrength ("Glitch Strength", Range(0,0.1)) = 0.025
        _PixelSize ("Pixel Size", Range(20,300)) = 100
        _FragmentStrength ("Fragment Strength", Range(0,1)) = 0.65

        _RedColor ("Red Glitch Color", Color) = (1,0.02,0.05,1)
        _BlueColor ("Blue Glitch Color", Color) = (0.02,0.15,1,1)
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "RenderType"="Transparent"
            "IgnoreProjector"="True"
            "PreviewType"="Plane"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM

            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            sampler2D _MainTex;
            sampler2D _NoiseTex;

            float4 _RedColor;
            float4 _BlueColor;

            float _AuraIntensity;
            float _AuraAlpha;
            float _NoiseScale;
            float _NoiseSpeed;
            float _GlitchStrength;
            float _PixelSize;
            float _FragmentStrength;

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }

            float Hash(float2 p)
            {
                return frac(
                    sin(dot(p, float2(127.1, 311.7)))
                    * 43758.5453
                );
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv;
                float time = _Time.y * _NoiseSpeed;

                // 가로 방향 글리치
                float row = floor(uv.y * 40 + time * 2);

                float randomValue = Hash(
                    float2(row, floor(time * 3))
                );

                float glitch = step(0.72, randomValue);

                uv.x +=
                    (randomValue - 0.5)
                    * _GlitchStrength
                    * glitch
                    * _AuraIntensity;

                // 픽셀 좌표
                float2 pixelUV =
                    floor(uv * _PixelSize) / _PixelSize;

                // 원본 적 실루엣
                float centerAlpha =
                    tex2D(_MainTex, uv).a;

                // 주변 알파 샘플
                float2 texel = float2(0.012, 0.012);

                float surroundingAlpha = 0;

                surroundingAlpha = max(
                    surroundingAlpha,
                    tex2D(_MainTex, uv + float2(texel.x, 0)).a
                );

                surroundingAlpha = max(
                    surroundingAlpha,
                    tex2D(_MainTex, uv - float2(texel.x, 0)).a
                );

                surroundingAlpha = max(
                    surroundingAlpha,
                    tex2D(_MainTex, uv + float2(0, texel.y)).a
                );

                surroundingAlpha = max(
                    surroundingAlpha,
                    tex2D(_MainTex, uv - float2(0, texel.y)).a
                );

                // 노이즈
                float noiseValue = tex2D(
                    _NoiseTex,
                    pixelUV * _NoiseScale
                    + float2(time, time * 0.4)
                ).r;

                // 픽셀 조각
                float fragmentRandom = Hash(
                    floor(pixelUV * _PixelSize)
                    + floor(time * 5)
                );

                float fragment = step(
                    1 - _FragmentStrength,
                    fragmentRandom
                );

                // 외곽 영역 추출
                float edge = saturate(
                    surroundingAlpha - centerAlpha
                );

                float noiseMask = step(
                    0.25,
                    noiseValue
                );

                float aura = max(
                    edge * noiseMask,
                    edge * fragment
                );

                // 빨강 / 파랑 색상 분리
                float colorNoise = Hash(
                    floor(pixelUV * 80)
                    + floor(time * 2)
                );

                float colorStripe = floor(
                    uv.y * 35 + time * 3
                );

                float colorSwitch = frac(
                    colorNoise + colorStripe * 0.5
                );

                // 빨강과 파랑을 불규칙하게 배치
                fixed3 color = lerp(
                    _RedColor.rgb,
                    _BlueColor.rgb,
                    step(0.5, colorSwitch)
                );

                // 노이즈 밝기 변화
                color *= lerp(
                    0.65,
                    1.4,
                    noiseValue
                );

                float alpha = saturate(
                    aura
                    * _AuraAlpha
                    * _AuraIntensity
                    * i.color.a
                );

                return fixed4(
                    color * i.color.rgb,
                    alpha
                );
            }

            ENDCG
        }
    }

    FallBack "Sprites/Default"
}
