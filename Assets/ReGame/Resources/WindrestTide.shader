Shader "Windrest/Tide"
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

            struct V { float4 p : POSITION; half3 n : NORMAL; half4 color : COLOR; };
            struct P { float4 p : SV_POSITION; float3 ws : TEXCOORD0; half3 color : COLOR; half2 tangent : TEXCOORD1; };
            P vert(V v)
            {
                P o;
                o.ws = TransformObjectToWorld(v.p.xyz);
                o.p = TransformWorldToHClip(o.ws);
                o.color = SRGBToLinear(v.color.rgb);
                o.tangent = TransformObjectToWorldNormal(v.n).zx * half2(1,-1);
                return o;
            }

            half4 frag(P i) : SV_Target
            {
                float t = _Time.y;
                float x = dot(i.ws.xz,i.tangent);
                float u = i.ws.y + t * 10;
                // Continuous bright filaments in a moving sheet of water or molten metal.
                float belts = sin(x*3.94 + .27*sin(u*.69)) + .73*cos(x*7.5 + i.ws.y*.13);
                float crest = sin(1.6*x + u*.58) + .42*sin(-u*1.72 + x*3.9);
                float shine = .27*smoothstep(.5,1.69,belts) + .4*smoothstep(1.68,2.48,belts+crest);
                if (dot(i.tangent,i.tangent) < .1)
                {
                    float2 q = i.ws.xz;
                    float ripple = .84*sin(length(q)*1.95-t*2.81) + .65*cos(q.x*2.31+q.y+t);
                    ripple += .5*cos(q.y*2.1+t*.61 + sin(q.x*.63));
                    shine = smoothstep(1.06,1.92,ripple)*.54;
                }
                half3 highlight = i.color.r > i.color.b ? half3(1,.76,.13) : half3(.63,1,1);
                half3 flow = lerp(i.color*(.75+.15*belts),highlight,shine);
                float d = max(0,distance(i.ws,_WorldSpaceCameraPos.xyz)-7)*_WindHaze.w;
                d += saturate((-i.ws.y - 1.5)/26)*1.36;
                return half4(lerp(flow,_WindHaze.rgb,1-exp2(-d*(.32+.51*d))),1);
            }
            ENDHLSL
        }
    }
}
