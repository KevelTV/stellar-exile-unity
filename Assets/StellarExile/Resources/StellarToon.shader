// Мультяшный шейдер для моделей из палитры (Resources/Models/models.bytes).
// Основной проход: три тона освещения со светло-синей тенью, иней на горизонтальных гранях,
// свет окон из палитры. Первый проход рисует тёмный контур: раздутую копию, видную только сзади.
// Все числа освещения совпадают с превью в Tools/ModelGen/preview.py
Shader "Stellar/Toon"
{
    Properties
    {
        _MainTex ("Palette", 2D) = "white" {}
        _Frost ("Frost", Range(0,1)) = 0.6
        _Outline ("Outline, px", Float) = 2.5
        _OutlineColor ("Outline Color", Color) = (0.04, 0.07, 0.14, 1)
        _Cull ("Cull", Float) = 2
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }

        // Контур
        Pass
        {
            Cull Front

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float _Outline;
            fixed4 _OutlineColor;

            struct appdata
            {
                float4 vertex : POSITION;
                fixed4 color : COLOR;   // сглаженная нормаль, упакованная в цвет вершины
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
            };

            v2f vert (appdata v)
            {
                v2f o;
                float3 sn = v.color.rgb * 2.0 - 1.0;
                float3 wn = UnityObjectToWorldNormal(sn);
                float4 clip = UnityObjectToClipPos(v.vertex);
                // Сдвигаем вершину в плоскости экрана по направлению нормали: толщина в пикселях
                float2 dir = mul((float3x3)UNITY_MATRIX_VP, wn).xy;
                dir = dir / max(length(dir), 0.0001);
                clip.xy += dir * _Outline * 2.0 * clip.w / _ScreenParams.xy;
                o.pos = clip;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                return _OutlineColor;
            }
            ENDCG
        }

        // Основной проход
        Pass
        {
            Cull [_Cull]

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float _Frost;
            // Общие значения, которые задают SceneRig и ColonyCity
            fixed4 _StellarTint;    // цвет времени суток
            float _StellarGlow;     // яркость окон: падает без энергии
            float _StellarFrost;    // сила инея на всей сцене

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 n : TEXCOORD1;
                float wy : TEXCOORD2;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.n = UnityObjectToWorldNormal(v.normal);
                o.wy = mul(unity_ObjectToWorld, v.vertex).y;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 tex = tex2D(_MainTex, i.uv);
                float3 n = normalize(i.n);

                float ndl = dot(n, normalize(float3(-0.15, 0.8, 0.55)));
                float lit = smoothstep(-0.2, 0.45, ndl);
                float3 toon = lerp(float3(0.42, 0.48, 0.70), float3(1.08, 1.06, 1.0), lit);
                // Чем ближе к земле, тем темнее: объём без теней
                float ao = lerp(0.72, 1.0, saturate(i.wy * 0.8 + 0.3));

                // Иней ложится на почти горизонтальные грани, яркие акценты не закрывает
                float sat = max(tex.r, max(tex.g, tex.b)) - min(tex.r, min(tex.g, tex.b));
                float frost = smoothstep(0.7, 0.92, n.y) * _Frost * _StellarFrost * (1.0 - smoothstep(0.25, 0.6, sat));
                float3 albedo = lerp(tex.rgb, float3(0.91, 0.945, 0.98), frost);
                float3 col = albedo * toon * ao * _StellarTint.rgb;

                // Прозрачность ячейки палитры: 0 обычный цвет, 0.5 свет от сети, 1 светится всегда
                float always = step(0.9, tex.a);
                float powered = step(0.4, tex.a) * (1.0 - step(0.6, tex.a));
                float glow = lerp(_StellarGlow, 1.0, always);
                col = lerp(col, tex.rgb * glow, max(always, powered));
                return fixed4(col, 1.0);
            }
            ENDCG
        }
    }
}
