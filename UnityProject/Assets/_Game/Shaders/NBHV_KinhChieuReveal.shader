Shader "NgaBaHoaVang/2D/KinhChieuReveal"
{
    Properties
    {
        [PerRendererData] _MainTex ("Base Sprite (hoặc Revealed nếu bật Overlay Mode)", 2D) = "white" {}
        _Color ("Tint Color", Color) = (1, 1, 1, 1)

        [Header(Che Do Hien Thi)]
        _RevealTex ("Revealed Texture (Dùng ở chế độ 1 lớp ảnh)", 2D) = "black" {}
        [Toggle] _RevealOnlyMode ("Chế Độ 2 Ảnh Chồng Nhau (Chỉ hiện trong kính)", Float) = 0

        [Header(Vong Tron Kinh Chieu)]
        _LensCenter ("Tâm Kính Soi (UV 0..1)", Vector) = (0.5, 0.58, 0, 0)
        _LensRadius ("Bán Kính Vòng Soi", Range(0, 1.2)) = 0.24
        _LensSoftness ("Độ Mềm Viền Soi", Range(0.005, 0.25)) = 0.045
        _AspectRatio ("Tỉ Lệ Rộng/Cao (0.75 cho chân dung 3:4)", Range(0.25, 4.0)) = 0.75
        _LensActive ("Cường Độ Bật Kính (0 = Tắt, 1 = Bật)", Range(0, 1)) = 1.0

        [Header(Net Co Vien Anh Kinh GDD Palette)]
        _MaskTex ("Brush Circle Mask (Tùy chọn - FX_KinhChieu_Mask)", 2D) = "white" {}
        _UseMaskTex ("Dùng Mask Texture (0 = Procedural, 1 = Tex)", Range(0, 1)) = 0.0
        _BrushRoughness ("Độ Nhám Nét Cọ Mực", Range(0, 0.12)) = 0.025
        _PulseSpeed ("Nhịp Thở Ánh Kính", Range(0, 6)) = 1.6
        [HDR] _RimColor ("Viền Vàng Ấm (#E8C56E)", Color) = (1.35, 1.05, 0.52, 1)
        [HDR] _RimAccentColor ("Ánh Đỏ Son Pha Viền (#B83227)", Color) = (1.15, 0.28, 0.20, 1)
        _RimWidth ("Độ Dày Viền Sáng", Range(0.002, 0.10)) = 0.020
        _RimIntensity ("Cường Độ Viền Sáng", Range(0, 2.0)) = 0.85
        _InnerTint ("Sắc Ánh Trong Kính", Color) = (1.05, 0.99, 0.88, 1)
        _OuterDim ("Làm Dịu Vùng Ngoài Kính (Chế độ 1 ảnh)", Range(0, 0.5)) = 0.14

        // Thuộc tính chuẩn cho Unity UI Canvas Mask / Stencil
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
            Name "KinhChieuMaskReveal"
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
            TEXTURE2D(_RevealTex);
            SAMPLER(sampler_RevealTex);
            TEXTURE2D(_MaskTex);
            SAMPLER(sampler_MaskTex);

            float4 _ClipRect;

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _RevealTex_ST;
                half4  _Color;
                float  _RevealOnlyMode;
                float4 _LensCenter;
                float  _LensRadius;
                float  _LensSoftness;
                float  _AspectRatio;
                float  _LensActive;
                float  _UseMaskTex;
                float  _BrushRoughness;
                float  _PulseSpeed;
                half4  _RimColor;
                half4  _RimAccentColor;
                float  _RimWidth;
                float  _RimIntensity;
                half4  _InnerTint;
                float  _OuterDim;
            CBUFFER_END

            float NBHVHash21(float2 p)
            {
                p = frac(p * float2(234.34, 435.345));
                p += dot(p, p + 34.23);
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
                half4 mainCol = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv) * i.color;

                #ifdef UNITY_UI_CLIP_RECT
                half clipMask = NBHVGet2DClipping(i.localPos, _ClipRect);
                mainCol.a *= clipMask;
                #endif

                // Tính khoảng cách từ tâm kính soi có bù tỉ lệ khung hình (giữ hình tròn chuẩn trên chân dung 3:4)
                float2 delta = i.uv - _LensCenter.xy;
                delta.x *= _AspectRatio;
                float dist = length(delta);

                // Tạo độ nhám nhẹ kiểu nét cọ mực quanh chu vi vòng tròn
                float angle = atan2(delta.y, delta.x);
                float t = _Time.y * _PulseSpeed;
                float angularCoord = sin(angle * 3.0 + t * 0.25) * 0.5 + cos(angle * 5.0 - t * 0.18) * 0.5;
                float brushNoise = (NBHVValueNoise(float2(angle * 3.5 + 10.0, t * 0.2)) - 0.5) * 2.0;
                float edgeOffset = (angularCoord * 0.45 + brushNoise * 0.55) * _BrushRoughness;

                float effectiveRadius = max(0.0, _LensRadius + edgeOffset);
                float procMask = 1.0 - smoothstep(effectiveRadius - _LensSoftness, effectiveRadius + _LensSoftness, dist);

                // Hỗ trợ đọc thêm Brush Mask Texture (FX_KinhChieu_Mask) nếu bật
                float invDiameter = rcp(max(_LensRadius * 2.0, 0.001));
                float2 maskUV = delta * invDiameter + 0.5;
                float inBounds = step(0.0, maskUV.x) * step(maskUV.x, 1.0) * step(0.0, maskUV.y) * step(maskUV.y, 1.0);
                float texMask = SAMPLE_TEXTURE2D(_MaskTex, sampler_MaskTex, saturate(maskUV)).r * inBounds;

                float lensOn = saturate(_LensActive) * smoothstep(0.0, 0.01, _LensRadius);
                float revealMask = lerp(procMask, texMask, saturate(_UseMaskTex)) * lensOn;

                // Viền sáng vàng ấm pha đỏ son mảnh quanh mép vòng soi
                float rimBand = 1.0 - smoothstep(0.0, max(_RimWidth, 0.001), abs(dist - effectiveRadius));
                float rimPulse = 0.88 + 0.12 * sin(t * 2.1 + angle * 2.0);
                half3 rimCol = lerp(_RimColor.rgb, _RimAccentColor.rgb, (half)(0.25 + 0.25 * sin(angle * 4.0 - t)));
                half rimWeight = (half)(rimBand * _RimIntensity * rimPulse * lensOn);

                half4 finalCol;

                if (_RevealOnlyMode >= 0.5)
                {
                    // Chế độ 2 ảnh xếp chồng: _MainTex chính là ảnh Revealed, chỉ hiện bên trong vòng soi
                    half3 revealedRgb = mainCol.rgb * _InnerTint.rgb + rimCol * rimWeight * 0.75h;
                    half outAlpha = mainCol.a * (half)saturate(revealMask + rimBand * 0.35 * lensOn);
                    finalCol = half4(revealedRgb, outAlpha);
                }
                else
                {
                    // Chế độ 1 ảnh duy nhất: pha trộn Base (_MainTex) -> Revealed (_RevealTex) trong vòng tròn soi
                    float2 revealUV = TRANSFORM_TEX(i.uv, _RevealTex);
                    half4 revealCol = SAMPLE_TEXTURE2D(_RevealTex, sampler_RevealTex, revealUV) * i.color;

                    #ifdef UNITY_UI_CLIP_RECT
                    revealCol.a *= clipMask;
                    #endif

                    half3 dimmedBase = mainCol.rgb * (half)(1.0 - _OuterDim * lensOn);
                    half3 litReveal = revealCol.rgb * _InnerTint.rgb;
                    half3 blendedRgb = lerp(dimmedBase, litReveal, (half)revealMask);
                    half blendedAlpha = lerp(mainCol.a, revealCol.a, (half)revealMask);

                    // Chỉ phủ viền ánh kính ở vùng có silhouette nhân vật/vật phẩm (tránh đóng khung cứng ra nền trống)
                    blendedRgb += rimCol * rimWeight * saturate(blendedAlpha * 1.2h);
                    finalCol = half4(blendedRgb, blendedAlpha);
                }

                #ifdef UNITY_UI_ALPHACLIP
                clip(finalCol.a - 0.001h);
                #endif

                return finalCol;
            }
            ENDHLSL
        }
    }

    Fallback "Sprites/Default"
}
