Shader "Unlit/LanternWireOverlay_Hidden"
{
    Properties
    {
        _WireColor ("Wire Color", Color) = (1,1,1,1)
        _EmissionStrength ("Emission Strength", Float) = 1.0
        _WireScale ("Wire Scale", Float) = 4.0
        _LineThickness ("Line Thickness", Float) = 0.02
        _LanternPosition ("Lantern Position", Vector) = (0,0,0,0)
        _LanternRadius ("Lantern Radius", Float) = 3.0
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        LOD 100

        Pass
        {
            // This makes the object invisible except the wire lines
            ZWrite Off
            ZTest LEqual
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldPos : TEXCOORD0;
                float3 worldNorm : TEXCOORD1;
            };

            float4 _WireColor;
            float _EmissionStrength;
            float _WireScale;
            float _LineThickness;
            float3 _LanternPosition;
            float _LanternRadius;

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.worldNorm = normalize(mul((float3x3)unity_ObjectToWorld, v.normal));
                return o;
            }

            float WireGrid(float2 uv)
            {
                float2 f = abs(frac(uv) - 0.5);
                float v = step(_LineThickness, min(f.x, f.y));
                return 1.0 - v;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float3 n = abs(normalize(i.worldNorm));
                float3 w = n * n;
                w /= (w.x + w.y + w.z + 1e-6);

                float3 p = i.worldPos * _WireScale;

                float wire =
                    WireGrid(p.yz) * w.x +
                    WireGrid(p.xz) * w.y +
                    WireGrid(p.xy) * w.z;

                float dist = distance(i.worldPos, _LanternPosition);
                float mask = saturate(1.0 - smoothstep(_LanternRadius * 0.8, _LanternRadius, dist));

                float wireEffect = wire * mask;

                float3 col = wireEffect * _WireColor.rgb * _EmissionStrength;

                return float4(col, wireEffect);
            }

            ENDCG
        }
    }
}
