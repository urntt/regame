Shader "Windrest/Mist"
{
    Properties
    {
        _Tint ("Tint", Color) = (1,1,1,1)
        _Glow ("Glow", Float) = 1
        _Outline ("Preview tint", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
                half _Glow;
                half _Outline;
            CBUFFER_END
            struct V { float4 p : POSITION; half4 color : COLOR; };
            struct P { float4 p : SV_POSITION; half4 color : COLOR; float depth : TEXCOORD0; };
            P vert(V v)
            {
                P o;
                o.p = TransformObjectToHClip(v.p.xyz);
                o.depth = o.p.w;
                o.color = half4(SRGBToLinear(v.color.rgb), v.color.a);
                return o;
            }
            half4 frag(P i) : SV_Target
            {
                half3 color = lerp(i.color.rgb, half3(1,1,1), _Outline);
                // A falling marker can cross the first-person camera. Keep the ground warning in view.
                half fade = smoothstep(.32, .91, i.depth);
                return half4(color * _Tint.rgb * _Glow, i.color.a * _Tint.a * fade);
            }
            ENDHLSL
        }
    }
}
