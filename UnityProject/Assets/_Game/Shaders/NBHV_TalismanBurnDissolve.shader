Shader "NgaBaHoaVang/2D/TalismanBurnDissolve"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite / Lá Bùa Texture", 2D) = "white" {}
        _Color ("Tint Color", Color) = (1, 1, 1, 1)

        [Header(Burn Dissolve Control)]
        _DissolveAmount ("Tiến Độ Cháy (0 = Nguyên, 1 = Cháy Hết)", Range(0, 1)) = 0.0
        _NoiseTex ("Noise Texture (Tùy chọn - FX_BurnDissolve_Noise)", 2D) = "gray" {}
        _UseNoiseTex ("Dùng Noise Texture (0 = Procedural, 1 = Tex)", Range(0, 1)) = 0.0
        _NoiseScale ("Tỷ Lệ Vân Cháy (Noise Scale)", Range(1, 20)) = 5.0

        [Header(Burn Direction)]
        _DirectionWeight ("Mức Độ Cháy Theo Hướng", Range(0, 1)) = 0.45
        _BurnDirection ("Hướng Cháy Lan (XY, mặc định từ đáy lên)", Vector) = (0.15, 1.0, 0, 0)
        _FlameScrollSpeed ("Tốc Độ Rung Than Lửa", Range(0, 6)) = 2.0

        [Header(GDD Palette Do Son Den Muc Tau)]
        _CharColor ("Mép Giấy Cháy Xém - Đen Mực Tàu (#181A1B)", Color) = (0.094, 0.102, 0.106, 1)
        _CharWidth ("Độ Dày Viền Cháy Xém", Range(0, 0.25)) = 0.095
        [HDR] _BurnColorOuter ("Viền Lửa Sẫm - Huyết Khô (#731A24)", Color) = (0.75, 0.12, 0.14, 1)
        [HDR] _BurnColorMid ("Lõi Lửa Đỏ Son (#B83227)", Color) = (1.75, 0.36, 0.22, 1)
        [HDR] _BurnColorHot ("Đầu Than Vàng Ấm (#E8C56E)", Color) = (2.15, 1.48, 0.62, 1)
        _BurnEdgeWidth ("Độ Dày Dải Lửa Cháy", Range(0.01, 0.22)) = 0.075
        _AshSoftness ("Độ Mềm Mép Tro Tàn", Range(0.001, 0.05)) = 0.012
        _EmberPulse ("Độ Nhấp Nháy Than Hồng", Range(0, 0.6)) = 0.25

        // Thuộc tính chuẩn cho Unity UI Canvas Mask / Stencil (không hiện trên Inspector)
        [HideInInspector] _StencilComp ("Stencil Comparison", Float) = 8
        [HideInInspector] _Stencil ("Stencil ID", Float) = 0
        [HideInInspector] _StencilOp ("Stencil Operation", Float) = 0
        [HideInInspector] _StencilWriteMask ("Stencil Write Mask", Float) = 255
        [HideInInspector] _StencilReadMask ("Stencil Read Mask", Float) = 255
        [HideInInspector] _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use UI Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "TalismanBurnDissolve"
            Tags { "LightMode" = "SRPDefaultUnlit" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float3 positionOS : POSITION;
                float4 color      : COLOR;
                float2 uv         : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4  color      : COLOR;
                float2 uv         : TEXCOORD0;
                float2 localPos   : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            TEXTURE2D(_NoiseTex);
            SAMPLER(sampler_NoiseTex);

            // Unity UI RectMask2D thiết lập qua CanvasRenderer
            float4 _ClipRect;

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _NoiseTex_ST;
                half4  _Color;
                float  _DissolveAmount;
                float  _UseNoiseTex;
                float  _NoiseScale;
                float  _DirectionWeight;
                float4 _BurnDirection;
                float  _FlameScrollSpeed;
                half4  _CharColor;
                float  _CharWidth;
                half4  _BurnColorOuter;
                half4  _BurnColorMid;
                half4  _BurnColorHot;
                float  _BurnEdgeWidth;
                float  _AshSoftness;
                float  _EmberPulse;
            CBUFFER_END

            // Hash & Value Noise 2D thủ tục để shader chạy đẹp ngay cả khi chưa gán Noise Texture
            float NBHVHash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float NBHVValueNoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                float2 u = f * f * (3.0 - 2.0 * f);

                float a = NBHVHash21(i);
                float b = NBHVHash21(i + float2(1.0, 0.0));
                float c = NBHVHash21(i + float2(0.0, 1.0));
                float d = NBHVHash21(i + float2(1.0, 1.0));

                return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
            }

            float NBHVFbm(float2 p)
            {
                float value = 0.0;
                float amp = 0.5;
                float freq = 1.0;

                [unroll]
                for (int k = 0; k < 4; k++)
                {
                    value += amp * NBHVValueNoise(p * freq);
                    freq *= 2.07;
                    amp *= 0.5;
                }
                return value;
            }

            half NBHVGet2DClipping(float2 pos, float4 clipRect)
            {
                float2 inside = step(clipRect.xy, pos) * step(pos, clipRect.zw);
                return (half)(inside.x * inside.y);
            }

            Varyings Vert(Attributes v)
            {
                Varyings o = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);

                o.positionCS = TransformObjectToHClip(v.positionOS);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = (half4)v.color * _Color;
                o.localPos = v.positionOS.xy;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half4 baseCol = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv) * i.color;

                #ifdef UNITY_UI_CLIP_RECT
                baseCol.a *= NBHVGet2DClipping(i.localPos, _ClipRect);
                #endif

                if (baseCol.a <= 0.001h)
                {
                    discard;
                }

                // 1. Tính trường noise cháy giấy (kết hợp Procedural fBm và Texture nếu bật)
                float procNoise = NBHVFbm(i.uv * _NoiseScale);
                float2 noiseUV = TRANSFORM_TEX(i.uv, _NoiseTex);
                float texNoise = SAMPLE_TEXTURE2D(_NoiseTex, sampler_NoiseTex, noiseUV).r;
                float noiseVal = lerp(procNoise, texNoise, saturate(_UseNoiseTex));

                // 2. Kết hợp hướng cháy lan (mặc định từ đáy/góc lá bùa lên trên)
                float2 dir = _BurnDirection.xy;
                float dirLen = length(dir);
                dir = (dirLen > 0.0001) ? (dir / dirLen) : float2(0.0, 1.0);
                float dirGrad = saturate(dot(i.uv - 0.5, dir) + 0.5);
                float burnField = saturate(lerp(noiseVal, dirGrad, _DirectionWeight));

                // 3. Ánh xạ ngưỡng cắt đảm bảo 0 = nguyên vẹn 100%, 1 = biến mất 100%
                float totalBand = _BurnEdgeWidth + _CharWidth + _AshSoftness;
                float cutThreshold = lerp(-totalBand, 1.0 + _AshSoftness, _DissolveAmount);
                float dist = burnField - cutThreshold;

                // Mặt nạ alpha hòa tan tro tàn
                float alphaMask = smoothstep(-_AshSoftness, _AshSoftness, dist);
                float activeBurn = smoothstep(0.0, 0.04, _DissolveAmount);

                // 4. Tính 2 dải viền cháy: Xém Đen Mực Tàu -> Lửa Đỏ Son / Vàng Ấm
                float charStart = _BurnEdgeWidth;
                float charEnd = _BurnEdgeWidth + _CharWidth;
                float charFactor = (1.0 - smoothstep(charStart, charEnd, dist)) * activeBurn;

                // Rung nhẹ than hồng theo thời gian thực
                float shimmer = NBHVValueNoise(i.uv * (_NoiseScale * 2.4) - float2(0.0, _Time.y * _FlameScrollSpeed));
                float emberNorm = saturate(1.0 - (dist / max(_BurnEdgeWidth, 0.001)));
                float emberMask = smoothstep(0.0, 0.25, emberNorm) * activeBurn;

                // Chuyển sắc dải lửa: Huyết khô (#731A24) -> Đỏ son (#B83227) -> Đầu than vàng (#E8C56E)
                half3 fireColor = lerp(_BurnColorOuter.rgb, _BurnColorMid.rgb, (half)smoothstep(0.15, 0.62, emberNorm));
                fireColor = lerp(fireColor, _BurnColorHot.rgb, (half)smoothstep(0.68, 0.98, emberNorm));
                fireColor *= (half)(1.0 + (shimmer - 0.5) * 2.0 * _EmberPulse);

                // Phối lớp: Giấy bùa gốc -> Xém đen mực tàu -> Dải lửa đỏ son
                half3 finalRgb = lerp(baseCol.rgb, _CharColor.rgb, (half)charFactor);
                finalRgb = lerp(finalRgb, fireColor, (half)emberMask);

                half finalAlpha = baseCol.a * (half)alphaMask;

                #ifdef UNITY_UI_ALPHACLIP
                clip(finalAlpha - 0.001h);
                #endif

                if (finalAlpha <= 0.001h)
                {
                    discard;
                }

                return half4(finalRgb, finalAlpha);
            }
            ENDHLSL
        }
    }

    Fallback "Sprites/Default"
}
