Shader "Stellar/VertexColor"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)
        _Shade ("Fake Light", Float) = 0
        [HideInInspector] _SrcBlend ("Src", Float) = 1
        [HideInInspector] _DstBlend ("Dst", Float) = 0
        [HideInInspector] _ZWrite ("ZWrite", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Blend [_SrcBlend] [_DstBlend]
            ZWrite [_ZWrite]
            Cull Off

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            float _Shade;
            fixed4 _StellarTint;   // общий цвет времени суток: задаёт SceneRig, днём белый

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                // Мультяшное освещение без настоящих теней: свет сверху-сзади, грани получают
                // три полутона. Тень не чёрная, а холодная синяя, как в Whiteout Survival
                float3 n = UnityObjectToWorldNormal(v.normal);
                float3 wp = mul(unity_ObjectToWorld, v.vertex).xyz;
                float ndl = dot(n, normalize(float3(-0.15, 0.8, 0.55)));
                float lit = smoothstep(-0.35, 0.55, ndl);
                float3 toon = lerp(float3(0.42, 0.48, 0.70), float3(1.08, 1.06, 1.0), lit);
                // Чем ближе к земле, тем темнее: даёт объём вместо теней
                float ao = lerp(0.72, 1.0, saturate(wp.y * 0.8 + 0.3));
                o.color = v.color * _Color;
                o.color.rgb *= lerp(float3(1, 1, 1), toon * ao * _StellarTint.rgb, _Shade);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                return tex2D(_MainTex, i.uv) * i.color;
            }
            ENDCG
        }
    }
}
