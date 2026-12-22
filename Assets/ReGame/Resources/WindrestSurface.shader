Shader "Windrest/Surface"
{
    Properties
    {
        _Tint ("Tint", Color) = (1,1,1,1)
        _Flash ("Flash", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        CBUFFER_START(UnityPerMaterial)
            half4 _Tint;
            half _Flash;
        CBUFFER_END

        float4 _WindHaze, _WindShade, _WindLight;
        float4 _WindLantern[8];
        int _WindLanternCount;
        float4 _WindSky;
        struct Vertex
        {
            float4 p : POSITION;
            half3 n : NORMAL;
            half4 color : COLOR;
            float2 effect : TEXCOORD0;
        };

        float3 positionWS(Vertex v)
        {
            float3 pos = TransformObjectToWorld(v.p.xyz);
            float wind = sin(pos.x * 0.62 + pos.z * 0.45 - _Time.y * 2.05);
            pos.xz += float2(1,0.47) * v.effect.x *
                      (0.30 + wind * 0.55 + sin(pos.x * 2.35 + pos.y * 1.2 - _Time.y * 3.2) * 0.23);
            return pos;
        }
        ENDHLSL
        Pass
        {
            Name "Forward"
            Tags { "LightMode"="UniversalForward" }
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH

            struct Pixel
            {
                float4 p : SV_POSITION;
                float3 ws : TEXCOORD0;
                half3 n : TEXCOORD1;
                half4 color : COLOR;
                half light : TEXCOORD2;
                half warmth : TEXCOORD3;
            };

            Pixel vert(Vertex v)
            {
                Pixel o;
                o.ws = positionWS(v);
                o.p = TransformWorldToHClip(o.ws);
                o.n = TransformObjectToWorldNormal(v.n);
                o.color = half4(SRGBToLinear(v.color.rgb), v.color.a);
                half night = saturate(_WindSky.a/3.5);
                o.light = v.effect.y < 0 ? -v.effect.y*night : v.effect.y;
                o.warmth = 0;
                if (night > .005)
                {
                    for (int k=0; k<_WindLanternCount; k++)
                    {
                        float3 lamp = _WindLantern[k].xyz - o.ws;
                        float d2 = dot(lamp,lamp);
                        half far = saturate(1-d2*_WindLantern[k].w);
                        half angle = saturate(dot(o.n,lamp)*rsqrt(.04+d2));
                        o.warmth += night*far*far*(.23+angle*.83);
                    }
                }
                return o;
            }

            half4 frag(Pixel i) : SV_Target
            {
                half3 n = normalize(i.n);
                Light sun = GetMainLight(TransformWorldToShadowCoord(i.ws));
                half lit = saturate((dot(n, sun.direction) + 0.12h) * 0.90h);
                half visibility = sun.shadowAttenuation;
                half facing = saturate(n.y * 0.52h + 0.5h);
                half3 ambient = _WindShade.rgb * lerp(0.54h, 1.05h, facing);
                ambient += half3(0.093h, 0.061h, 0.042h) * (1.0h - facing);
                float2 drift = i.ws.xz * float2(.18,.24) - _Time.y * float2(.23,.09);
                half clouds = saturate((sin(drift.x) + sin(drift.y) + .54 * sin(drift.y*1.83-drift.x) - .94)*.65);
                half3 radiance = ambient + sun.color * lit * visibility * (1.0h-clouds*.31h);
                radiance += half3(1.23,.52,.094)*i.warmth;
                half3 color = i.color.rgb * _Tint.rgb * radiance;
                float3 toEye = _WorldSpaceCameraPos.xyz - i.ws;
                float distance = length(toEye);
                half rim = 1 - saturate(abs(dot(n, toEye / max(0.001, distance))));
                color += _WindLight.rgb * (rim * rim * rim * lit * 0.095h * visibility);
                color += i.color.rgb * _Tint.rgb * i.light;
                // Keep silhouettes and body colors legible under repeated strikes.
                color += (color * 0.67h + half3(.22,.106,.04) + rim * rim * half3(.70,.40,.12)) * _Flash;
                float fog = max(0, distance - 7) * _WindHaze.w;
                float belowCloud = saturate((-i.ws.y - 5.0) / 35);
                fog += belowCloud * 1.6;
                color = lerp(color, _WindHaze.rgb, 1.0 - exp2(-fog * (0.43 + 0.55 * fog)));
                return half4(color, 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ColorMask 0
            Cull Off
            ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            float3 _LightDirection;
            float4 vert(Vertex v) : SV_POSITION
            {
                float3 normal = TransformObjectToWorldNormal(v.n);
                float3 p = ApplyShadowBias(positionWS(v), normal, _LightDirection);
                float4 clip = TransformWorldToHClip(p);
                #if UNITY_REVERSED_Z
                    clip.z = min(clip.z, UNITY_NEAR_CLIP_VALUE * clip.w);
                #else
                    clip.z = max(clip.z, UNITY_NEAR_CLIP_VALUE * clip.w);
                #endif
                return clip;
            }
            half4 frag() : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
