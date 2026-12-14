
Shader "Sprites/ColorSwap"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}

        _SourceColor ("Source Color", Color) = (0.169, 0.282, 0.553, 1)
        _NewColor ("New Color", Color) = (1, 1, 1, 1)

        _Color ("Tint", Color) = (1,1,1,1)

        [MaterialToggle] PixelSnap ("Pixel snap", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM

            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ PIXELSNAP_ON

            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            sampler2D _MainTex;

            float4 _Color;
            float4 _SourceColor;
            float4 _NewColor;

            v2f vert(appdata_t IN)
            {
                v2f OUT;

                OUT.vertex = UnityObjectToClipPos(IN.vertex);
                OUT.texcoord = IN.texcoord;
                OUT.color = IN.color * _Color;

                #ifdef PIXELSNAP_ON
                OUT.vertex = UnityPixelSnap(OUT.vertex);
                #endif

                return OUT;
            }

            float4 frag(v2f IN) : SV_Target
            {
                float4 c = tex2D(_MainTex, IN.texcoord);

                float3 finalColor = c.rgb;

                if (distance(c.rgb, _SourceColor.rgb) < 0.02)
                {
                    finalColor = _NewColor.rgb;
                }

                float4 final;

                final.rgb = finalColor * IN.color.rgb * c.a;
                final.a = c.a * IN.color.a;

                return final;
            }

            ENDCG
        }
    }
}
