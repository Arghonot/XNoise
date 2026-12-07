Shader "Xnoise/Generators/CheckerSurfaceShader"
{
    Properties
    {
        _Radius("radius",Float) = 1.0
        _TurbulenceMap("Turbulence Map", 2D) = "black" {}
    }
    SubShader
    {
        Cull Off
        ZWrite Off
        ZTest Always
        Tags { "RenderType" = "Opaque" }
        LOD 100

        CGINCLUDE
        #include "UnityCG.cginc"
        #include "../CGINCs/LibnoiseUtils.cginc"
        #include "../CGINCs/XnoiseCommon.cginc"
        #include "../CGINCs/Checker.cginc"

        struct appdata
        {
            float4 vertex : POSITION;
            float2 uv : TEXCOORD0;
        };

        struct v2f
        {
            float2 uv : TEXCOORD0;
            float4 vertex : SV_POSITION;
        };

        v2f vert(appdata v)
        {
            v2f o;
            o.vertex = UnityObjectToClipPos(v.vertex);
            o.uv = v.uv;

            return o;
        }

        ENDCG
        Pass
        {
            Name "PLANAR"
            Tags { "Projection" = "Planar" }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag_Planar

            float frag_Planar(v2f i) : SV_Target
            {
                return GetChecker(GetPointPlanarFromUV(i.uv) * 2.0);
            }
            ENDCG
        }
        Pass
        {
            Name "SPHERICAL"
            Tags { "Projection" = "Spherical" }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag_Spherical

            float frag_Spherical(v2f i) : SV_Target
            {
                return GetChecker(GetPointSphericalFromUV(i.uv) * 2.0);
            }
            ENDCG
        }
        Pass
        {
            Name "CYLINDRICAL"
            Tags { "Projection" = "Cylindrical" }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag_Cylindrical

            float frag_Cylindrical(v2f i) : SV_Target
            {
                return GetChecker(GetPointCylindricalFromUV(i.uv) * 2.0);
            }
            ENDCG
        }
    }
}
