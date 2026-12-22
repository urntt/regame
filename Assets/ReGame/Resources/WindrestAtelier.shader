Shader "Windrest/Atelier"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Background" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Cull Off
            ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            float4 vert(float3 p : POSITION) : SV_POSITION
            {
                return TransformObjectToHClip(p);
            }

            float hash21(float2 p)
            {
                float3 q = frac(float3(p.xyx)*float3(.1364,.1773,.1717));
                q += dot(q,q.zyx+18.13);
                return frac((q.x + q.y)*q.z);
            }

            float stars(float2 p, float spread, float t)
            {
                p *= spread;
                float2 id = floor(p);
                float seed = hash21(id);
                float2 d = abs(frac(p) - .15 - .7*float2(hash21(id+5.3),hash21(id-17.3)));
                float r = .014 + .024 * seed;
                float b = (.5+.45*sin(seed*90+t));
                float glint = 1-smoothstep(0,.12,max(d.x,d.y)+6*min(d.x,d.y));
                float strength = 1-smoothstep(.002,r,length(d));
                return (strength + glint*step(.8,seed)) * b * step(.37,seed);
            }

            float orbit(float2 p, float r, float thickness, float aa)
            {
                return 1-smoothstep(thickness,thickness+aa,abs(length(p)-r));
            }

            half4 frag(float4 p : SV_POSITION) : SV_Target
            {
                float2 uv = (p.xy-.5*_ScaledScreenParams.xy)/_ScaledScreenParams.y;
                #if UNITY_UV_STARTS_AT_TOP
                    uv.y = -uv.y;
                #endif
                float t = _Time.y;
                float d = length(uv);
                float haze = exp(-5.8*d*d);
                float3 bg = lerp(float3(.006,.012,.038),float3(.014,.158,.187),haze);
                float folds = sin(uv.x*14+sin(uv.y*8+t*.16)) + .25*cos(uv.x*63+uv.y*9+t*.15);
                bg += float3(.009,.074,.082)*saturate(folds)*haze;
                bg += float3(.036,.018,.084)*smoothstep(-.21,.64,uv.x-uv.y);
                bg += stars(uv,20,t)*float3(.54,.76,.94)+stars(uv*1.63+13,27,t*.4)*.23;
                float aa = 1.2/_ScaledScreenParams.y;
                float angle = atan2(uv.y,uv.x+.00001) + t*.013;
                float wave = .424+.036*sin(6*angle);
                float lines = orbit(uv,.399,.00027,aa)+orbit(uv,.411,.0009,aa)+
                    orbit(uv,.447,.00019,aa)+.31*orbit(uv,wave,.00018,aa);
                float spokes = smoothstep(.82,.967,cos(angle*96));
                lines += spokes*step(.412,d)*step(d,.421+.014*step(.98,cos(angle*12)));
                float cross = smoothstep(.97,.999,cos(12*angle));
                float diamond = 1-smoothstep(.01,.01+aa,abs(d-.447)+
                    .08*abs(frac(angle*1.9098593+.5)-.5));
                bg += (lines*.19+diamond*.62 + cross*exp(-120*abs(d-.428))*.13)*float3(1,.7,.26);
                return half4(bg,1);
            }
            ENDHLSL
        }
    }
}
