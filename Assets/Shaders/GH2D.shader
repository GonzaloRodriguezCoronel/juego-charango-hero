
Shader "GH2D"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
        }

        LOD 100

        Cull Off
        ZTest Always
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float3 worldPos : TEXCOORD1;
                fixed4 color : COLOR;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;

            uniform half _GH_Distance;
            uniform half _GH_Fade;

            v2f vert(appdata v)
            {
                v2f o;

                o.vertex = UnityObjectToClipPos(v.vertex);

                o.worldPos = mul(
                    unity_ObjectToWorld,
                    v.vertex
                ).xyz;

                o.uv = TRANSFORM_TEX(
                    v.uv,
                    _MainTex
                );

                // Recibir el color del SpriteRenderer
                o.color = v.color;

                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // Obtener la textura original
                fixed4 col = tex2D(_MainTex, i.uv);

                // Detectar el color especial enviado por Player.cs
                // RGB: 0.2, 0.7, 1.0
                bool energiaActiva =
                    i.color.b > 0.99 &&
                    i.color.r < 0.5 &&
                    i.color.g > 0.6 &&
                    i.color.g < 0.8;

                if (energiaActiva)
                {
                    // Convertir la textura a escala de grises
                    float brillo = dot(
                        col.rgb,
                        float3(0.299, 0.587, 0.114)
                    );

                    // Un solo color azul electrico
                    fixed3 azulAndino = fixed3(
                        0.1,
                        0.6,
                        1.0
                    );

                    // Conservar sombras y volumen de las notas
                    col.rgb = azulAndino *
                        (0.35 + brillo * 0.65);

                    // Mantener transparencia original
                    col.a *= i.color.a;
                }
                else
                {
                    // Colores normales de las notas
                    col *= i.color;
                }

                // Mantener el efecto original de distancia
                col.a *= (
                    1 - saturate(
                        (i.worldPos.z - _GH_Distance) /
                        _GH_Fade
                    )
                );

                return col;
            }

            ENDCG
        }
    }
}
