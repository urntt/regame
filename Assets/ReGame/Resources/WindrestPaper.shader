Shader "Windrest/Paper"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

            struct V
            {
                float3 vertex : POSITION;
                half3 normal : NORMAL;
                half4 tint : COLOR;
                float2 effect : TEXCOORD0;
                float4 center : TEXCOORD1;
            };
            struct P
            {
                float4 pos : SV_POSITION;
                half3 tint : COLOR;
            };

            P vert(V v)
            {
                P o;
                // Each paper shell ascends independently and shrinks around its own center at both ends.
                float seed = v.center.w;
                float t = frac(seed + _Time.y*(.017+.0093*frac(seed*646.29)));
                float size = smoothstep(0,.094,t)*(1-smoothstep(.79,1,t));
                float drift = seed*52+_Time.y*.26;
                float3 pivot = v.center.xyz + float3(1.68*sin(drift),7.6+40.1*t,1.49*cos(drift*.7));
                float3 p = pivot + size*(v.vertex-v.center.xyz);
                o.pos = TransformObjectToHClip(p);
                half flame = .9+.08*sin(_Time.y*4+seed*72)+.06*sin(drift*31);
                half brightness = .58-.32*v.normal.y;
                o.tint = SRGBToLinear(v.tint.rgb)*(brightness+flame*v.effect.y*1.19);
                return o;
            }

            half4 frag(P i) : SV_Target { return half4(i.tint,1); }
            ENDHLSL
        }
    }
}
