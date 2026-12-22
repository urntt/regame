Shader "Windrest/Falls"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            float4 _WindHaze;
            struct V { float4 p : POSITION; half4 color : COLOR; };
            struct P { float4 p : SV_POSITION; float3 ws : TEXCOORD0; half3 color : COLOR; };
            P vert(V v)
            {
                P o;
                o.ws = TransformObjectToWorld(v.p.xyz);
                o.p = TransformWorldToHClip(o.ws);
                o.color = SRGBToLinear(v.color.rgb);
                return o;
            }
            half4 frag(P i) : SV_Target
            {
                float variation = dot(i.ws.xz,float2(1.45,2.32));
                float t = i.ws.y + _Time.y * 18.5;
                float foam = sin(t*.47 + variation) + .71 * cos(t*.91 - variation*2.6);
                half3 flow = lerp(i.color,float3(1,1,1),smoothstep(.89,1.52,foam)*.73);
                float fog = max(0,distance(i.ws,_WorldSpaceCameraPos.xyz)-7)*_WindHaze.w;
                fog += saturate((19-i.ws.y)/36)*2.6;
                return half4(lerp(flow,_WindHaze.rgb,1-exp2(-fog*(.43+.55*fog))),1);
            }
            ENDHLSL
        }
    }
}
