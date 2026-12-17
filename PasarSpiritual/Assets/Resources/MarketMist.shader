Shader "Pasar/MarketMist"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
            struct Varyings {
                float4 pos : SV_POSITION;
                float4 screen : TEXCOORD0;
                float2 uv : TEXCOORD1;
                fixed4 color : COLOR;
            };
            Varyings vert(appdata_full v)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.screen = ComputeScreenPos(o.pos);
                COMPUTE_EYEDEPTH(o.screen.z);
                o.uv = v.texcoord.xy * 2 - 1;
                o.color = v.color;
                return o;
            }
            fixed4 frag(Varyings i) : SV_Target
            {
                float z = SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(i.screen));
                float depth = LinearEyeDepth(z);
                #if defined(UNITY_REVERSED_Z)
                    z = 1 - z;
                #endif
                if (unity_OrthoParams.w > .5) depth = lerp(_ProjectionParams.y,_ProjectionParams.z,z);
                float radial = saturate(1 - dot(i.uv,i.uv) / .76);
                i.color.a *= radial * radial * smoothstep(0,1.4,depth - i.screen.z);
                return i.color;
            }
            ENDCG
        }
    }
}
