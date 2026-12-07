#ifndef XNOISE_COMMON_INCLUDED
#define XNOISE_COMMON_INCLUDED

#define UNIT_SCALE 100.0
#define Multiplier 100000.0

float _Radius;
float3 _OffsetPosition;
float3 _Scale;
float4 _Rotation;
sampler2D _TurbulenceMap;
float4 _TurbulenceMap_ST;
float _TurbulencePower;

// UV of the sample being evaluated. Generated single-pass shaders set it at the start of the
// fragment so coordinate operators can reproduce ApplyTransformOperations (see Rotate.cginc).
static float2 _XNoiseSampleUV;

// Offset that ApplyTransformOperations adds from _TurbulenceMap (same math, kept separate so the
// legacy shaders' code path is unchanged).
float3 GetTurbulenceOffset(float2 uv)
{
    float4 turbulence = tex2D(_TurbulenceMap, uv).xyzw;
    turbulence = (turbulence - 0.5) * 2.0;
    return turbulence.xyz * UNIT_SCALE;
}

float3 ApplyTransformOperations(float3 p, float2 uv)
{
    // Apply Scale
    p *= _Scale;

    // Apply Translation
    p += _OffsetPosition;

    // Apply Rotation (quaternion)
    // q * v * q^-1
    float3 q = _Rotation.xyz;
    float qw = _Rotation.w;
    float3 t = 2.0 * cross(q, p);
    p = p + qw * t + cross(q, t);

    // Sample turbulence (centered around 0)
    float4 turbulence = tex2D(_TurbulenceMap, uv).xyzw;
    turbulence = (turbulence - 0.5) * 2.0;

    // Apply turbulence
    p = p + (turbulence.xyz * UNIT_SCALE);

    return p;
}

float3 GetPointPlanarFromUV(float2 uv)
{
    float3 coord = GetPlanarCartesianFromUV(uv, _OffsetPosition);
    float3 transformedPos = ApplyTransformOperations(coord, uv);

    return transformedPos;
}

float3 GetPointSphericalFromUV(float2 uv)
{
    float3 coord = GetSphericalCartesianFromUV(uv, _Radius);
    float3 transformedPos = ApplyTransformOperations(coord, uv);
    
    return transformedPos;
}

float3 GetPointCylindricalFromUV(float2 uv)
{
    float3 coord = GetCylindricalCartesianFromUV(uv, _OffsetPosition.xyz, _Radius);
    float3 transformedPos = ApplyTransformOperations(coord, uv);
    
    return transformedPos;
}

#endif