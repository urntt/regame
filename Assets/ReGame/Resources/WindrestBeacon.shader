Shader "Windrest/Beacon"
{
    Properties
    {
        _Tint ("Signal", Color) = (1,1,1,1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+1" "RenderType"="Transparent" }
        Pass
        {
            Cull Off ZWrite Off Blend SrcAlpha One
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
            CBUFFER_END
            float4 _WindSky;
            struct V { float4 pos : POSITION; half4 color : COLOR; };
            struct P
            {
                float4 p : SV_POSITION;
                float3 local : TEXCOORD0;
                float3 eye : TEXCOORD1;
                half2 fade : TEXCOORD2;
            };

            P vert(V v)
            {
                P o;
                o.local = v.pos.xyz;
                o.p = TransformObjectToHClip(v.pos.xyz);
                o.fade = v.color.ar;
                o.eye = TransformWorldToObject(GetCameraPositionWS())-o.local;
                return o;
            }

            half4 frag(P i) : SV_Target
            {
                // The two beams run along local +/- Z. Each of the two shell intersections
                // contributes less near a tangent, imitating a soft shaft in the mist.
                if (i.fade.y < .5)
                {
                    half spot = dot(normalize(i.local),normalize(i.eye));
                    half d = spot*spot;
                    return half4(_Tint.rgb,.218*d*d*d);
                }
                float3 n = normalize(float3(normalize(i.local.xy),-sign(i.local.z)*.13));
                half profile = abs(dot(normalize(i.eye),n));
                half attenuation = i.fade.x*i.fade.x*saturate(dot(i.eye,i.eye)*.027);
                half weight = profile*profile*attenuation;
                half daylight = saturate(_WindSky.a*.55);
                return half4(_Tint.rgb,weight*lerp(.144,.345,daylight));
            }
            ENDHLSL
        }
    }
}
