Shader "Custom/Sol"
{
    Properties
    {
        [Header(Shape in world units)]
        _Radius ("Star Radius", Float) = 1
        _PixelsPerUnit ("Pixels Per World Unit", Float) = 32

        [Header(Color)]
        [HDR] _Color ("Star Color / Temperature Tint", Color) = (1, 0.46, 0.08, 1)
        _Temperature ("Temperature (Kelvin)", Range(1000, 40000)) = 5778
        _TemperatureWeight ("Use Temperature (0 = Color, 1 = Kelvin x Color)", Range(0, 1)) = 0
        _Brightness ("Brightness", Range(0, 8)) = 1.5
        _Opacity ("Opacity", Range(0, 1)) = 1

        [Header(Animation)]
        _AnimationSpeed ("Animation Speed", Float) = 1
        _AnimationTime ("Animation Time (-1 = Unity Time)", Float) = -1
        _Seed ("Seed", Float) = 0
        _FlowAngle ("Flow Direction (Degrees, 0 = Right, 90 = Up)", Range(0, 360)) = 0

        [Header(Surface)]
        _SurfaceScale ("Surface Cells Per Radius", Range(1, 64)) = 12
        _SurfaceStrength ("Surface Strength", Range(0, 1)) = 0.85
        _SurfaceContrast ("Surface Contrast", Range(0, 4)) = 1.8
        _FlowStrength ("Surface Flow", Range(0, 2)) = 0.65

        [Header(Inner spherical gradient)]
        _InnerGradientStrength ("Inner Gradient Strength", Range(0, 1)) = 0.65
        _InnerEdgeBrightness ("Inner Edge Brightness", Range(0, 1)) = 0.35
        _InnerGradientPower ("Inner Gradient Falloff", Range(0.25, 4)) = 1

        [Header(Sunspots)]
        _SpotScale ("Spot Cells Per Radius", Range(1, 32)) = 4
        _SpotCoverage ("Spot Coverage", Range(0, 1)) = 0.3
        _SpotDarkness ("Spot Darkness", Range(0, 1)) = 0.85
        _SpotSpeed ("Spot Animation Speed", Range(0, 4)) = 0.3
        _SpotWarpStrength ("Spot Shape Distortion", Range(0, 2)) = 0.75
        _SpotDetail ("Spot Contour Detail", Range(0, 1)) = 0.45

        [Header(Bright rim)]
        _RimWidth ("Rim Width (World Units)", Float) = 0.06
        _RimIntensity ("Rim Intensity", Range(0, 8)) = 1.4

        [Header(Corona)]
        [HDR] _CoronaColor ("Corona Tint (Multiplies Star Color)", Color) = (1, 0.8, 0.5, 1)
        _CoronaThickness ("Corona Thickness (World Units)", Float) = 0.3
        _CoronaIntensity ("Corona Intensity", Range(0, 8)) = 1.2
        _CoronaFalloff ("Corona Falloff", Range(0.5, 8)) = 2
        _CoronaRays ("Corona Ray Strength", Range(0, 1)) = 0.65
        _CoronaRayScale ("Corona Ray Frequency", Range(1, 32)) = 10
        _CoronaSpeed ("Corona Animation Speed", Range(0, 4)) = 0.4

        [Header(Optional prominences)]
        [Toggle(SOL_PROMINENCES)] _Prominences ("Enable Prominences", Float) = 0
        _ProminenceHeight ("Prominence Height (World Units)", Float) = 0.35
        _ProminenceWidth ("Prominence Width (World Units)", Float) = 0.025
        _ProminenceCount ("Prominence Count", Range(1, 16)) = 6
        _ProminenceIntensity ("Prominence Intensity", Range(0, 8)) = 1.6
        _ProminenceSpeed ("Prominence Animation Speed", Range(0, 4)) = 0.25

        // SpriteRenderer compatibility. The texture is intentionally not sampled.
        [HideInInspector] [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        [HideInInspector] _RendererColor ("Renderer Color", Color) = (1, 1, 1, 1)
        [HideInInspector] _Flip ("Flip", Vector) = (1, 1, 1, 1)
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "IgnoreProjector" = "True"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
            // Dynamic batching would destroy the object-space pixel grid.
            "DisableBatching" = "True"
        }

        Cull Off
        ZWrite Off
        Lighting Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            // Keep both variants in builds so scripts can toggle prominences at runtime.
            #pragma multi_compile_local _ SOL_PROMINENCES
            #include "UnityCG.cginc"

            float _Radius, _PixelsPerUnit;
            half4 _Color, _CoronaColor, _RendererColor;
            float4 _Flip;
            float _Temperature;
            half _TemperatureWeight, _Brightness, _Opacity;
            float _AnimationSpeed, _AnimationTime, _Seed, _FlowAngle;
            float _SurfaceScale, _FlowStrength;
            half _SurfaceStrength, _SurfaceContrast;
            half _InnerGradientStrength, _InnerEdgeBrightness, _InnerGradientPower;
            float _SpotScale, _SpotSpeed;
            half _SpotCoverage, _SpotDarkness;
            float _SpotWarpStrength;
            half _SpotDetail;
            float _RimWidth;
            half _RimIntensity;
            float _CoronaThickness, _CoronaRayScale, _CoronaSpeed;
            half _CoronaIntensity, _CoronaFalloff, _CoronaRays;
            float _ProminenceHeight, _ProminenceWidth, _ProminenceCount, _ProminenceSpeed;
            half _ProminenceIntensity;

            struct appdata
            {
                float4 vertex : POSITION;
                half4 color : COLOR;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 positionInUnits : TEXCOORD0;
                half3 starColor : TEXCOORD1;
                float2 flowDirection : TEXCOORD2;
                half4 tint : COLOR;
            };

            // Arithmetic hash: no texture reads or trigonometry in surface noise.
            float Hash(float2 p)
            {
                float3 q = frac(float3(p.x, p.y, p.x) * 0.1031);
                q += dot(q, q.yzx + 33.33);
                return frac((q.x + q.y) * q.z);
            }

            float Noise(float2 p)
            {
                float2 cell = floor(p);
                float2 f = frac(p);
                float2 u = f * f * (3.0 - 2.0 * f);
                return lerp(
                    lerp(Hash(cell), Hash(cell + float2(1, 0)), u.x),
                    lerp(Hash(cell + float2(0, 1)), Hash(cell + float2(1, 1)), u.x), u.y);
            }

            float SpotGradient(float2 cell, float2 offset)
            {
                // Gradients around a diamond, without per-pixel sin/cos or texture reads.
                float2 gradient = abs(frac(Hash(cell) + float2(0.0, 0.25)) * 2.0 - 1.0) * 2.0 - 1.0;
                gradient *= rsqrt(max(dot(gradient, gradient), 0.0001));
                return dot(gradient, offset);
            }

            float SpotNoise(float2 p)
            {
                // Three-corner simplex gradient noise avoids the square plateaus of value noise.
                const float skew = 0.366025404;
                const float unskew = 0.211324865;
                float2 cell = floor(p + (p.x + p.y) * skew);
                float2 a = p - cell + (cell.x + cell.y) * unskew;
                float2 corner = a.x > a.y ? float2(1, 0) : float2(0, 1);
                float2 b = a - corner + unskew;
                float2 c = a - 1.0 + 2.0 * unskew;
                float3 weight = max(0.5 - float3(dot(a, a), dot(b, b), dot(c, c)), 0.0);
                weight *= weight;
                weight *= weight;
                float3 gradients = float3(SpotGradient(cell, a), SpotGradient(cell + corner, b),
                    SpotGradient(cell + 1.0, c));
                return saturate(0.5 + 35.0 * dot(weight, gradients));
            }

            // Approximate blackbody RGB, evaluated only at vertices.
            half3 TemperatureColor(float kelvin)
            {
                float t = clamp(kelvin, 1000.0, 40000.0) * 0.01;
                float3 rgb;
                if (t <= 66.0)
                {
                    rgb.r = 1.0;
                    rgb.g = 0.39008158 * log(t) - 0.63184144;
                    rgb.b = t <= 19.0 ? 0.0 : 0.54320679 * log(max(t - 10.0, 1.0)) - 1.19625409;
                }
                else
                {
                    rgb.r = 1.29293619 * pow(t - 60.0, -0.13320476);
                    rgb.g = 1.12989086 * pow(t - 60.0, -0.07551485);
                    rgb.b = 1.0;
                }
                rgb = saturate(rgb);
                #ifndef UNITY_COLORSPACE_GAMMA
                    rgb = GammaToLinearSpace(rgb);
                #endif
                return rgb;
            }

            v2f vert(appdata IN)
            {
                v2f OUT;
                IN.vertex.xy *= _Flip.xy;
                OUT.vertex = UnityObjectToClipPos(IN.vertex);
                float2 worldScale = float2(
                    length(unity_ObjectToWorld._m00_m10_m20),
                    length(unity_ObjectToWorld._m01_m11_m21));
                OUT.positionInUnits = IN.vertex.xy * worldScale;
                OUT.starColor = _Color.rgb * _Brightness;
                if (_TemperatureWeight > 0.0)
                    OUT.starColor *= lerp(half3(1, 1, 1), TemperatureColor(_Temperature), saturate(_TemperatureWeight));
                OUT.tint = IN.color * _RendererColor;
                OUT.tint.a *= _Color.a * saturate(_Opacity);
                // The angle is constant over the object; evaluate trigonometry at vertices only.
                sincos(_FlowAngle * 0.017453293, OUT.flowDirection.y, OUT.flowDirection.x);
                return OUT;
            }

            half4 frag(v2f IN) : SV_Target
            {
                float pixelSize = rcp(max(_PixelsPerUnit, 1.0));
                // Quantize position BEFORE all shape, color and animation calculations.
                float2 p = (floor(IN.positionInUnits / pixelSize) + 0.5) * pixelSize;
                float radius = max(_Radius, 0.0);
                if (radius <= 0.0)
                    return half4(0, 0, 0, 0);

                float distanceFromCenter = length(p);
                float outside = distanceFromCenter - radius;
                float reach = max(_CoronaThickness, 0.0);
                #if defined(SOL_PROMINENCES)
                    reach = max(reach, max(_ProminenceHeight, 0.0) + max(_ProminenceWidth, 0.0));
                #endif
                if (outside > reach + pixelSize)
                    return half4(0, 0, 0, 0);

                float time = (_AnimationTime < 0.0 ? _Time.y : _AnimationTime) * _AnimationSpeed;
                float2 seed = float2(_Seed * 0.75487766, _Seed * 0.56984029);
                half3 starColor = IN.starColor * IN.tint.rgb;
                half alpha = IN.tint.a;

                // The disc and halo take separate paths; noise is not evaluated for both.
                UNITY_BRANCH
                if (outside <= 0.0)
                {
                    float2 uv = p / max(radius, 0.0001);
                    float2 travel = IN.flowDirection * time;
                    half surface = 1.0;
                    UNITY_BRANCH
                    if (_SurfaceStrength > 0.0)
                    {
                        // Sample against the travel direction so visible features move along it.
                        // All octaves and the warp share these advected coordinates.
                        float2 q = uv * max(_SurfaceScale, 0.001) + seed - travel * 0.18;
                        if (_FlowStrength > 0.0)
                        {
                            float2 flow = float2(
                                Noise(q * 0.55),
                                Noise(q * 0.55 + float2(7.3, 19.1)));
                            q += (flow - 0.5) * _FlowStrength * 2.0;
                        }
                        float cells = Noise(q) * 0.7
                            + Noise(q * 2.03 + float2(13.7, 2.1)) * 0.3;
                        cells = saturate((cells - 0.5) * _SurfaceContrast + 0.5);
                        surface = lerp(1.0, lerp(0.3, 1.15, cells), saturate(_SurfaceStrength));
                    }

                    UNITY_BRANCH
                    if (_SpotCoverage > 0.0 && _SpotDarkness > 0.0)
                    {
                        float2 spotUV = uv * max(_SpotScale, 0.001) + seed + float2(31.4, 5.7);
                        spotUV -= travel * (0.13 * _SpotSpeed);
                        if (_SpotWarpStrength > 0.0)
                        {
                            float bend = Noise(spotUV * 0.9 + float2(8.7, 23.1));
                            spotUV += float2(bend - 0.5, bend * bend - 0.3333333) * (_SpotWarpStrength * 2.0);
                        }
                        float spotNoise = SpotNoise(spotUV);
                        if (_SpotDetail > 0.0)
                        {
                            // Rotate the detail octave to keep its contours off the base grid.
                            float2 detailUV = float2(spotUV.x * 0.8 - spotUV.y * 0.6,
                                spotUV.x * 0.6 + spotUV.y * 0.8);
                            spotNoise += (SpotNoise(detailUV * 2.73 + float2(11.9, 4.3)) - 0.5)
                                * (saturate(_SpotDetail) * 0.35);
                        }
                        float threshold = lerp(-0.12, 1.0, saturate(_SpotCoverage));
                        half spot = 1.0 - smoothstep(threshold, threshold + 0.12, spotNoise);
                        surface *= 1.0 - spot * saturate(_SpotDarkness);
                    }

                    UNITY_BRANCH
                    if (_InnerGradientStrength > 0.0)
                    {
                        float edge = pow(saturate(dot(uv, uv)), max(_InnerGradientPower, 0.01));
                        surface *= lerp(1.0, saturate(_InnerEdgeBrightness),
                            edge * saturate(_InnerGradientStrength));
                    }

                    // A clean bright rim overrides surface noise and sunspots.
                    half rim = _RimWidth > 0.0
                        ? 1.0 - smoothstep(_RimWidth, _RimWidth + pixelSize, -outside) : 0.0;
                    half3 color = starColor * lerp(surface, _RimIntensity, rim);
                    return half4(color * alpha, alpha);
                }

                float2 direction = p / max(distanceFromCenter, 0.0001);
                half corona = 0.0;
                UNITY_BRANCH
                if (_CoronaThickness > 0.0 && _CoronaIntensity > 0.0 && outside < _CoronaThickness)
                {
                    half rays = 1.0;
                    if (_CoronaRays > 0.0)
                    {
                        float n = Noise(direction * _CoronaRayScale + seed
                            + float2(time * 0.21, -time * 0.16) * _CoronaSpeed);
                        rays = lerp(1.0, 0.45 + n * 0.55, saturate(_CoronaRays));
                    }
                    float fade = saturate(1.0 - outside / max(_CoronaThickness * rays, 0.0001));
                    corona = pow(fade, max(_CoronaFalloff, 0.01)) * _CoronaIntensity;
                }

                half prominence = 0.0;
                #if defined(SOL_PROMINENCES)
                    UNITY_BRANCH
                    if (_ProminenceHeight > 0.0 && _ProminenceWidth > 0.0 && _ProminenceIntensity > 0.0)
                    {
                        // One local arch per angular sector; no search loop or noise octaves.
                        float count = clamp(floor(_ProminenceCount + 0.5), 1.0, 16.0);
                        float sector = (atan2(direction.y, direction.x) * 0.159154943 + 0.5) * count;
                        float index = min(floor(sector), count - 1.0);
                        float random = Hash(float2(index + 17.0, _Seed + 3.0));
                        float sectorWidth = 6.283185307 * radius / count;
                        float tangent = (sector - index - 0.5) * sectorWidth;
                        float life = frac(time * _ProminenceSpeed * 0.15 + random);
                        float envelope = sin(life * 3.141592654);
                        float height = max(_ProminenceHeight * lerp(0.55, 1.0, random) * envelope, 0.0001);
                        float width = min(_ProminenceWidth, sectorWidth * 0.12);
                        float halfSpan = max(min(height * 0.9, sectorWidth * 0.32), 0.0001);
                        float2 ellipse = float2(tangent / halfSpan, outside / height);
                        float ellipseLength = max(length(ellipse), 0.0001);
                        float gradient = length(ellipse / float2(halfSpan, height)) / ellipseLength;
                        float arcDistance = abs(ellipseLength - 1.0) / max(gradient, 0.0001);
                        half arc = 1.0 - smoothstep(width * 0.5, width * 0.5 + pixelSize * 0.5, arcDistance);
                        prominence = arc * smoothstep(0.0, 0.2, envelope) * _ProminenceIntensity;
                    }
                #endif

                // Premultiplied alpha keeps the opaque disc solid and the halo emissive.
                half3 emission = starColor * (_CoronaColor.rgb * corona + prominence);
                return half4(emission * alpha, saturate(corona + prominence) * alpha);
            }
            ENDCG
        }
    }
    FallBack Off
}
