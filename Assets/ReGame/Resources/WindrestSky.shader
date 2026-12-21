Shader "Windrest/Sky"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            float4 _WindHaze, _WindSky, _WindSun, _WindLight, _WindCloud;
            float _WindEclipse;
            struct V { float4 p : POSITION; };
            struct P { float4 p : SV_POSITION; float3 dir : TEXCOORD0; };
            P vert(V v)
            {
                P o;
                o.p = TransformObjectToHClip(v.p.xyz);
                o.dir = v.p.xyz;
                return o;
            }

            float hash21(float2 p)
            {
                float3 t = frac(p.xyx * float3(0.1031,0.103,0.0973));
                t += dot(t,t.yzx + 33.33);
                return frac((t.x + t.y) * t.z);
            }

            float noise(float2 p)
            {
                float2 g = floor(p);
                float2 uv = frac(p);
                uv = uv * uv * (3.0 - 2.0 * uv);
                float low = lerp(hash21(g), hash21(g+float2(1,0)), uv.x);
                float high = lerp(hash21(g+float2(0,1)), hash21(g+1), uv.x);
                return lerp(low, high, uv.y);
            }

            half4 frag(P i) : SV_Target
            {
                float3 d = normalize(i.dir);
                float height = saturate(d.y * 1.45);
                float3 col = lerp(_WindHaze.rgb, _WindSky.rgb, pow(height, 0.54));
                float ds = distance(d, _WindSun.xyz);
                col += _WindLight.rgb * (exp(-ds * 3.8) * 0.52 + exp(-ds * 16) * 0.79 +
                                          (1.0 - smoothstep(0.040,0.044,ds)) * 3.7);
                float2 p = d.xz / (abs(d.y) + 0.095);
                p *= d.y < 0.0 ? 3.3 : 1.2;
                p.x -= _Time.y * 0.020;
                float v = noise(p)*0.58 + noise(p*2.35+21.2)*0.25 + noise(p*5.03)*0.12 + noise(p*12.14)*0.05;
                float dense = smoothstep(0.53,0.585,v) * 0.66 + smoothstep(0.59,0.73,v)*0.27;
                float3 lightCloud = _WindCloud.rgb * (0.93 + 0.12 * smoothstep(0.60,0.64,v));
                if (d.y > 0)
                    col = lerp(col, lightCloud, dense * smoothstep(0.02,0.25,d.y));
                else
                {
                    float3 sea = lerp(_WindSky.rgb*0.66, _WindHaze.rgb, 0.57);
                    sea = lerp(sea, lightCloud, 0.39 * v + 0.42 * smoothstep(0.39,0.58,v));
                    col = lerp(col, sea, smoothstep(0,0.4,-d.y));
                }

                // Fine stars are most visible in the upper sky over the vault.
                float2 st = d.xz / max(0.13,d.y + 0.34) * 126;
                float star = step(0.983, hash21(floor(st))) * (1-smoothstep(0.01,0.16,length(frac(st)-0.5)));
                col += star * saturate(d.y*5) * _WindSky.a;
                if (_WindSky.a > 0 && d.y > 0.015)
                {
                    float az = atan2(d.x,d.z);
                    float ripple = 0.24 + 0.091*sin(az*3.0 + _Time.y*.084)
                        + 0.052*cos(az*7 - _Time.y*.071);
                    float fold = noise(float2(az*33+_Time.y*.13, d.y*.74));
                    float shimmer = 0.26 + 0.67*fold + 0.067*sin(az*243+_Time.y);
                    float curtain = (d.y-ripple) * 6.9;
                    float light = smoothstep(-0.26,0.10,curtain)*exp(-abs(curtain)*1.35);
                    float3 hue = lerp(float3(.07,.47,.54),float3(.41,.091,.60),saturate(curtain+.18));
                    hue = lerp(hue,float3(.95,.21,.08),_WindEclipse);
                    col += light*shimmer*hue*(1-dense*.61)*saturate(_WindSky.a/3.5);
                }
                if (_WindEclipse > .5)
                {
                    float angle = atan2(d.y-_WindSun.y,d.x-_WindSun.x);
                    float plumes = .16 + .047*sin(angle*7+_Time.y*.25) + .023*cos(angle*13-_Time.y*.41);
                    float rim = abs(ds-.109);
                    float3 flame = float3(1.0,.264,.031)*exp(-rim*7.6/plumes);
                    float visible = smoothstep(.106,.111,ds);
                    col = lerp(float3(.019,.003,.032),col+flame*2.83,visible);
                    col += float3(1.19,.87,.39)*exp(-rim*442);
                }
                return half4(col,1);
            }
            ENDHLSL
        }
    }
}
