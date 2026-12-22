Shader "UI/BackgroundColorize"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _Strength ("Effect Strength", Range(0, 1)) = 1

        [Header(Grain)]
        _NoiseTex ("Noise Texture (RGB + Alpha)", 2D) = "gray" {}
        _NoiseTint ("Noise Tint", Color) = (1, 1, 1, 1)
        _NoiseStrength ("Noise Strength", Range(0, 1)) = 0
        _NoiseSpeed ("Noise Changes Per Second", Float) = 15

        [Header(UI Masking)]
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15

        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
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
        Blend One OneMinusSrcAlpha
        ColorMask [_ColorMask]

        // All Images using this shader share the background captured before
        // the first one draws each frame. See BackgroundColorize.txt for limits.
        GrabPass
        {
            "_UIBackgroundColorizeTexture"
        }

        Pass
        {
            Name "COLORIZE"

            CGPROGRAM
            #pragma target 2.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                fixed4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                float4 grabPosition : TEXCOORD1;
                half4 clipMask : TEXCOORD2;
                float4 noisePosition : TEXCOORD3;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            sampler2D _UIBackgroundColorizeTexture;
            sampler2D _NoiseTex;
            fixed4 _Color;
            fixed4 _TextureSampleAdd;
            half4 _NoiseTint;
            float4 _MainTex_ST;
            float4 _NoiseTex_ST;
            float4 _NoiseTex_TexelSize;
            float4 _ClipRect;
            float _UIMaskSoftnessX;
            float _UIMaskSoftnessY;
            half _Strength;
            half _NoiseStrength;
            float _NoiseSpeed;
            // Global value supplied by BackgroundColorizeTime before UI rendering.
            float _UIBackgroundColorizeUnscaledTime;

            v2f vert(appdata_t IN)
            {
                v2f OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);

                OUT.vertex = UnityObjectToClipPos(IN.vertex);
                OUT.texcoord = TRANSFORM_TEX(IN.texcoord, _MainTex);
                OUT.color = IN.color * _Color;
                // Accounts for the render API's screen texture orientation.
                OUT.grabPosition = ComputeGrabScreenPos(OUT.vertex);

                // Change only the sampling offset; no per-frame UI mesh updates.
                // At Tiling = (1, 1), one noise texel occupies one screen pixel.
                float noiseFrame = floor(_UIBackgroundColorizeUnscaledTime * max(_NoiseSpeed, 0.0));
                float2 noiseOffset = frac(noiseFrame * float2(0.754877666, 0.569840296));
                float2 noiseTiling = _ScreenParams.xy * _NoiseTex_TexelSize.xy * _NoiseTex_ST.xy;
                OUT.noisePosition = OUT.grabPosition;
                OUT.noisePosition.xy = OUT.grabPosition.xy * noiseTiling
                    + OUT.grabPosition.w * (_NoiseTex_ST.zw + noiseOffset);

                // Match UI/Default's RectMask2D softness in screen pixels.
                float2 pixelSize = OUT.vertex.w;
                pixelSize /= abs(mul((float2x2)UNITY_MATRIX_P, _ScreenParams.xy));
                float4 clampedRect = clamp(_ClipRect, -2e10, 2e10);
                OUT.clipMask = half4(IN.vertex.xy * 2 - clampedRect.xy - clampedRect.zw,
                    0.25 / (0.25 * half2(_UIMaskSoftnessX, _UIMaskSoftnessY) + abs(pixelSize)));
                return OUT;
            }

            half4 frag(v2f IN) : SV_Target
            {
                half4 mask = (tex2D(_MainTex, IN.texcoord) + _TextureSampleAdd) * IN.color;
                half coverage = saturate(mask.a);

                #ifdef UNITY_UI_CLIP_RECT
                    half2 clipping = saturate((_ClipRect.zw - _ClipRect.xy - abs(IN.clipMask.xy))
                        * IN.clipMask.zw);
                    coverage *= clipping.x * clipping.y;
                #endif

                half4 noise = tex2Dproj(_NoiseTex, UNITY_PROJ_COORD(IN.noisePosition));
                half noiseAlpha = saturate(noise.a * _NoiseTint.a * _NoiseStrength);
                half colorizeWeight = saturate(_Strength) * (1.0h - noiseAlpha);
                half alpha = coverage * (colorizeWeight + noiseAlpha);

                #ifdef UNITY_UI_ALPHACLIP
                    clip(alpha - 0.001h);
                #endif

                half3 background = tex2Dproj(_UIBackgroundColorizeTexture,
                    UNITY_PROJ_COORD(IN.grabPosition)).rgb;
                half luminance = dot(background, half3(0.2126h, 0.7152h, 0.0722h));

                // Premultiplied weights let grain and colorization fade
                // independently, while sprite/Image/CanvasGroup alpha masks both.
                half3 color = luminance * mask.rgb * colorizeWeight
                    + noise.rgb * _NoiseTint.rgb * noiseAlpha;
                return half4(color * coverage, alpha);
            }
            ENDCG
        }
    }

    FallBack Off
}
