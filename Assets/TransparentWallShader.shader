Shader "Custom/TransparentWallShader"
{
    Properties
    {
        _MainTex ("Base (RGB)", 2D) = "white" { }
        _Transparency ("Transparency", Range(0,1)) = 0.1
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Overlay" }
        
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha // Standard transparency blending
            ZWrite Off                      // Disabling ZWrite to handle transparency properly
            ColorMask RGB                   // Only writing RGB channels (not the alpha channel)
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
                float4 pos : POSITION;
            };

            float _Transparency;

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                return half4(1, 1, 1, _Transparency); // Set transparency (adjust this value to control transparency)
            }
            ENDCG
        }
    }
}