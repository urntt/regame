Shader "Windrest/Fireworks"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+2" "RenderType"="Transparent" }
        Pass
        {
            Cull Off ZWrite Off Blend One One
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

            float4 _WindFireworkTime;
            struct V
            {
                float3 center : POSITION;
                float3 speed : NORMAL;
                float4 values : TEXCOORD0;
                float2 corner : TEXCOORD1;
                half4 tint : COLOR;
            };
            struct P
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                half3 tint : COLOR;
            };

            P vert(V v)
            {
                P o;
                float period = _WindFireworkTime.y;
                float t = frac((_WindFireworkTime.x-v.values.x+1.5)/period)*period-1.5;
                float delay = v.values.y;
                float age = t-delay;
                float life = v.values.z;
                float3 p = TransformObjectToWorld(v.center);
                float tail = saturate(1-delay*3.25);
                float intensity;
                if (life < 0)
                {
                    // Approach the apex from below, then break into sparks.
                    p += float3(age*2.4,age*(11-age*12),0);
                    intensity = smoothstep(-1.15,-.81,age)*(1-smoothstep(-.03,.02,age));
                }
                else
                {
                    float dt = max(age,0);
                    float travel = (1-exp(-1.23*dt))*.813008;
                    p += v.speed*travel + float3(1.14*dt,-2.71*dt*dt,0);
                    float afterglow = smoothstep(0,.061,age)*(1-smoothstep(life*.38,life,age));
                    float twinkle = .82+.18*sin(dot(v.speed,float3(4,5,6))+dt*17);
                    intensity = afterglow*twinkle*saturate(.28+dt*2.9);
                }
                float size = v.values.w*(.42+.58*tail)*saturate(intensity*15);
                float3 view = TransformWorldToView(p);
                view.xy += v.corner*size;
                o.pos = mul(UNITY_MATRIX_P,float4(view,1));
                o.uv = v.corner;
                o.tint = SRGBToLinear(v.tint.rgb)*(intensity*tail*tail*(delay==0 ? 6.9 : 2.83));
                return o;
            }

            half4 frag(P i) : SV_Target
            {
                half falloff = saturate(1-dot(i.uv,i.uv));
                return half4(i.tint*falloff*falloff,0);
            }
            ENDHLSL
        }
    }
}
