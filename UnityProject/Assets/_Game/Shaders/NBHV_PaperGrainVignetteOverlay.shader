Shader "NgaBaHoaVang/2D/PaperGrainVignetteOverlay"
{
    Properties
    {
        [PerRendererData] _MainTex ("Fallback Texture", 2D) = "white" {}
        _Color ("Master Overlay Tint", Color) = (1, 1, 1, 1)

        [Header(Van Giay Do Paper Grain)]
        _GrainTex ("Paper Grain Tile (Tùy chọn - FX_PaperGrain_Tile)", 2D) = "gray" {}
        _UseGrainTex ("Dùng Grain Texture (0 = Procedural, 1 = Tex)", Range(0, 1)) = 0.0
        _GrainTiling ("Độ Lặp Vân Giấy (XY, 16:9 khuyến nghị 2.5 x 1.4)", Vector) = (2.5, 1.4, 0, 0)
        _GrainIntensity ("Cường Độ Vân Giấy (GDD: 0.06 - 0.10)", Range(0, 0.25)) = 0.070
        _GrainContrast ("Độ Sắc Nét Thớ Giấy", Range(0.2, 2.0)) = 0.85
        _GrainBrightColor ("Sắc Thớ Sáng - Giấy Dó (#E6D5A9)", Color) = (0.902, 0.835, 0.663, 1)
        _GrainDarkColor ("Sắc Thớ Tối - Mực Tàu (#181A1B)", Color) = (0.094, 0.102, 0.106, 1)
        _GrainDriftSpeed ("Tốc Độ Chuyển Động Nhẹ (0 = Tĩnh)", Range(0, 1)) = 0.0

        [Header(Vignette Mem Toan Man Hinh)]
        _VignetteColor ("Màu Viền Tối (#121514)", Color) = (0.071, 0.082, 0.078, 1)
        _VignetteIntensity ("Cường Độ Vignette (ArtStyle: ~0.32)", Range(0, 0.85)) = 0.32
        _VignetteRadius ("Bán Kính Vùng Sáng Trung Tâm", Range(0.25, 0.95)) = 0.56
        _VignetteSmoothness ("Độ Chuyển Mềm Vignette", Range(0.10, 0.95)) = 0.52
        _VignetteRoundness ("Cân Bằng Khung 16:9 (0.72 = Elip Mềm)", Range(0.4, 1.2)) = 0.72

        [Header(Dong Nhat Bon Tong GDD Cho Art AI)]
        _WarmFilterColor ("Ám Ấm Giấy Dó / Đèn Dầu (#F7EFE0)", Color) = (0.969, 0.937, 0.878, 1)
        _WarmWashStrength ("Mức Độ Ám Ấm Tổng Thể", Range(0, 0.15)) = 0.012
        _MistTintColor ("Ám Sương Sông Xanh Rêu (#25332F)", Color) = (0.145, 0.200, 0.184, 1)
        _MistCornerStrength ("Mức Sương Xanh Rêu Góc Trên", Range(0, 0.25)) = 0.065

        // Thuộc tính chuẩn cho Unity UI Canvas Mask / Stencil
        [HideInInspector] _StencilComp ("Stencil Comparison", Float) = 8
        [HideInInspector] _Stencil ("Stencil ID", Float) = 0
        [HideInInspector] _StencilOp ("Stencil Operation", Float) = 0
        [HideInInspector] _StencilWriteMask ("Stencil Write Mask", Float) = 255
        [HideInInspector] _StencilReadMask ("Stencil Read Mask", Float) = 255
        [HideInInspector] _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent+100"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "PreviewType" = "Plane"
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
            Name "PaperGrainVignetteOverlay"
            Tags { "LightMode" = "SRPDefaultUnlit" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT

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

            TEXTURE2D(_GrainTex);
            SAMPLER(sampler_GrainTex);

            float4 _ClipRect;

            CBUFFER_START(UnityPerMaterial)
                float4 _GrainTex_ST;
                half4  _Color;
                float  _UseGrainTex;
                float4 _GrainTiling;
                float  _GrainIntensity;
                float  _GrainContrast;
                half4  _GrainBrightColor;
                half4  _GrainDarkColor;
                float  _GrainDriftSpeed;
                half4  _VignetteColor;
                float  _VignetteIntensity;
                float  _VignetteRadius;
                float  _VignetteSmoothness;
                float  _VignetteRoundness;
                half4  _WarmFilterColor;
                float  _WarmWashStrength;
                half4  _MistTintColor;
                float  _MistCornerStrength;
            CBUFFER_END

            float NBHVHash21(float2 p)
            {
                p = frac(p * float2(127.1, 311.7));
                p += dot(p, p + 34.53);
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

            // Giả lập vân giấy dó thủ công mịn (mảng ố mềm + thớ sợi dài ngang/dọc, tránh hạt nhiễu gắt)
            float NBHVProceduralDoPaper(float2 uv)
            {
                float blotch     = NBHVValueNoise(uv * 7.0);
                float midPulp    = NBHVValueNoise(uv * 22.0);
                float fiberHoriz = NBHVValueNoise(uv * float2(10.0, 56.0));
                float fiberVert  = NBHVValueNoise(uv * float2(52.0, 11.0));
                float fineTooth  = NBHVValueNoise(uv * 48.0);
                return blotch * 0.28 + midPulp * 0.24 + fiberHoriz * 0.19 + fiberVert * 0.16 + fineTooth * 0.13;
            }

            // Phối 2 lớp RGBA chuẩn Porter-Duff Over trong 1 pass duy nhất
            void CompositeOver(inout half3 dstRgb, inout half dstA, half3 srcRgb, half srcA)
            {
                srcA = saturate(srcA);
                half outA = srcA + dstA * (1.0h - srcA);
                half3 outRgb = (outA > 0.0001h)
                    ? (srcRgb * srcA + dstRgb * dstA * (1.0h - srcA)) / outA
                    : half3(0.0h, 0.0h, 0.0h);
                dstRgb = outRgb;
                dstA = outA;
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
                o.uv = v.uv;
                o.color = (half4)v.color * _Color;
                o.localPos = v.positionOS.xy;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half3 outRgb = half3(0.0h, 0.0h, 0.0h);
                half  outA   = 0.0h;

                // ------------------------------------------------------------
                // LỚP 1: Đồng nhất 4 tông màu GDD (ấm giấy dó góc đèn dầu dưới-trái, sương rêu góc trên-phải)
                // ------------------------------------------------------------
                float lampBias = saturate(1.0 - length((i.uv - float2(0.18, 0.22)) * float2(1.1, 1.35)));
                float warmAlpha = _WarmWashStrength * (0.55 + 0.45 * lampBias);
                CompositeOver(outRgb, outA, _WarmFilterColor.rgb, (half)warmAlpha);

                float topRightMist = saturate((i.uv.y - 0.25) * 0.85 + (i.uv.x - 0.15) * 0.35);
                float mistAlpha = _MistCornerStrength * topRightMist * topRightMist;
                CompositeOver(outRgb, outA, _MistTintColor.rgb, (half)mistAlpha);

                // ------------------------------------------------------------
                // LỚP 2: Vân giấy dó thủ công (Paper Grain 6–10%)
                // ------------------------------------------------------------
                float2 grainUV = i.uv * _GrainTiling.xy + float2(_Time.y * _GrainDriftSpeed * 0.03, 0.0);
                float procGrain = NBHVProceduralDoPaper(grainUV);
                float texGrain = SAMPLE_TEXTURE2D(_GrainTex, sampler_GrainTex, grainUV * _GrainTex_ST.xy + _GrainTex_ST.zw).r;
                float grainSample = lerp(procGrain, texGrain, saturate(_UseGrainTex));

                // Tách thớ sáng (giấy dó #E6D5A9) và thớ tối (mực tàu #181A1B) quanh mốc trung tính 0.5
                // Trong Linear Color Space, thớ sáng nổi mạnh hơn ~4 lần trên nền tối nên nén biên độ thớ sáng (0.20) để không bị nhiễu hạt TV
                float signedGrain = clamp((grainSample - 0.5) * 2.0 * _GrainContrast, -1.0, 1.0);
                bool isBrightFiber = signedGrain >= 0.0;
                half3 grainRgb = isBrightFiber ? _GrainBrightColor.rgb : _GrainDarkColor.rgb;
                half linearWeight = isBrightFiber ? 0.20h : 1.0h;
                half grainAlpha = (half)(abs(signedGrain) * _GrainIntensity) * linearWeight;
                CompositeOver(outRgb, outA, grainRgb, grainAlpha);

                // ------------------------------------------------------------
                // LỚP 3: Vignette nhẹ màu đen mực pha xanh rêu (#121514)
                // ------------------------------------------------------------
                float2 centered = (i.uv - 0.5) * 2.0;
                centered.x *= _VignetteRoundness;
                float radialDist = length(centered);
                float vigEdge = smoothstep(_VignetteRadius, _VignetteRadius + _VignetteSmoothness, radialDist);

                // Pha rất nhẹ sắc xanh rêu vào mép ngoài Vignette để hòa cùng bầu không khí bến sông
                half3 vigRgb = lerp(_VignetteColor.rgb, _MistTintColor.rgb * 0.45h, 0.18h);
                half vigAlpha = (half)(vigEdge * _VignetteIntensity);
                CompositeOver(outRgb, outA, vigRgb, vigAlpha);

                // Nhân tint/alpha tổng từ Image.color để dễ bật/tắt hoặc fade bằng CanvasGroup
                outRgb *= i.color.rgb;
                outA *= i.color.a;

                #ifdef UNITY_UI_CLIP_RECT
                outA *= NBHVGet2DClipping(i.localPos, _ClipRect);
                #endif

                return half4(outRgb, outA);
            }
            ENDHLSL
        }
    }

    Fallback "UI/Default"
}
