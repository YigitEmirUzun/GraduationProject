Shader "Custom/EnergyOrb"
{
    Properties
    {
        [HDR] _Color ("Rim Color", Color) = (0.3,1.2,3,1)
        [HDR] _CoreColor ("Core Color", Color) = (0.05,0.3,1,1)
        _Alpha ("Alpha", Range(0,1)) = 0.6
        _Fade ("Fade (0 = görünmez)", Range(0,1)) = 1
        _FresnelPower ("Fresnel Power", Range(0.5,8)) = 2.5
        _NoiseScale ("Noise Scale", Float) = 4
        _NoiseSpeed ("Noise Speed", Float) = 0.8
        _NoiseStrength ("Noise Strength", Range(0,1)) = 0.6
        _SoftEdge ("Zemin Kesiþim Geniþliði (m)", Range(0.01,3)) = 0.4
        _EdgeGlow ("Kesiþim Parlaklýðý", Range(0,4)) = 1.5

        [Header(Glow)]
        [HDR] _GlowColor ("Glow Color", Color) = (0.2,0.8,3,1)
        _GlowSize ("Glow Size", Range(0,1.5)) = 0.5
        _GlowPower ("Glow Falloff", Range(0.5,6)) = 2.5
        _GlowIntensity ("Glow Intensity", Range(0,3)) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }

        // ---------- Pass 1: Dýþ hale (glow) ----------
        Pass
        {
            Name "Glow"
            Tags { "LightMode"="SRPDefaultUnlit" }
            Blend SrcAlpha One
            ZWrite Off
            Cull Front

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Color, _CoreColor;
                float _Alpha, _Fade, _FresnelPower;
                float _NoiseScale, _NoiseSpeed, _NoiseStrength;
                float _SoftEdge, _EdgeGlow;
                float4 _GlowColor;
                float _GlowSize, _GlowPower, _GlowIntensity;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
            };

            Varyings vert(Attributes v)
            {
                Varyings o;
                // Küreyi normal yönünde büyüt
                float3 pos = v.positionOS.xyz + v.normalOS * _GlowSize;
                o.positionWS = TransformObjectToWorld(pos);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float3 N = normalize(i.normalWS);
                float3 V = GetWorldSpaceNormalizeViewDir(i.positionWS);
                // Arka yüz çiziyoruz (Cull Front): merkez parlak, kenara doðru sönsün
                float f = pow(saturate(dot(-N, V)), _GlowPower);
                float a = f * _GlowIntensity * _Fade;
                return half4(_GlowColor.rgb, saturate(a));
            }
            ENDHLSL
        }

        // ---------- Pass 2: Küre ----------
        Pass
        {
            Name "Orb"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha One
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Color, _CoreColor;
                float _Alpha, _Fade, _FresnelPower;
                float _NoiseScale, _NoiseSpeed, _NoiseStrength;
                float _SoftEdge, _EdgeGlow;
                float4 _GlowColor;
                float _GlowSize, _GlowPower, _GlowIntensity;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionOS : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float3 normalWS : TEXCOORD2;
            };

            float hash(float3 p)
            {
                p = frac(p * 0.3183099 + 0.1);
                p *= 17.0;
                return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
            }

            float vnoise(float3 x)
            {
                float3 i = floor(x);
                float3 f = frac(x);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(
                    lerp(lerp(hash(i + float3(0,0,0)), hash(i + float3(1,0,0)), f.x),
                         lerp(hash(i + float3(0,1,0)), hash(i + float3(1,1,0)), f.x), f.y),
                    lerp(lerp(hash(i + float3(0,0,1)), hash(i + float3(1,0,1)), f.x),
                         lerp(hash(i + float3(0,1,1)), hash(i + float3(1,1,1)), f.x), f.y),
                    f.z);
            }

            float EyeDepthFromRaw(float raw)
            {
                if (unity_OrthoParams.w > 0.5)
                {
                    #if UNITY_REVERSED_Z
                        raw = 1.0 - raw;
                    #endif
                    return lerp(_ProjectionParams.y, _ProjectionParams.z, raw);
                }
                return LinearEyeDepth(raw, _ZBufferParams);
            }

            Varyings vert(Attributes v)
            {
                Varyings o;
                float w = vnoise(v.positionOS.xyz * _NoiseScale + _Time.y * _NoiseSpeed);
                float3 pos = v.positionOS.xyz + v.normalOS * (w - 0.5) * 0.06 * _NoiseStrength;

                o.positionOS = v.positionOS.xyz;
                o.positionWS = TransformObjectToWorld(pos);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float3 N = normalize(i.normalWS);
                float3 V = GetWorldSpaceNormalizeViewDir(i.positionWS);
                float fresnel = pow(1.0 - saturate(dot(N, V)), _FresnelPower);

                float3 p = i.positionOS * _NoiseScale;
                float n1 = vnoise(p + float3(0, _Time.y * _NoiseSpeed, 0));
                float n2 = vnoise(p * 2.3 - float3(_Time.y * _NoiseSpeed * 0.7, 0, 0));
                float energy = saturate(n1 * 0.6 + n2 * 0.4);

                float2 uv = i.positionCS.xy / _ScaledScreenParams.xy;
                float sceneDepth = EyeDepthFromRaw(SampleSceneDepth(uv));
                float orbDepth = EyeDepthFromRaw(i.positionCS.z);
                float edge = 1.0 - saturate((sceneDepth - orbDepth) / _SoftEdge);

                float3 col = lerp(_CoreColor.rgb, _Color.rgb, fresnel);
                col *= 1.0 + (energy - 0.5) * _NoiseStrength * 2.0;
                col += _Color.rgb * edge * _EdgeGlow;

                float a = fresnel + energy * 0.35 + 0.15 + edge * 0.5;
                a = saturate(a) * _Alpha * _Fade;

                return half4(col * _Fade, a);
            }
            ENDHLSL
        }
    }
}