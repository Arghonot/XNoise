#ifndef XNOISE_COMMON_INCLUDED
#define XNOISE_COMMON_INCLUDED

#define UNIT_SCALE 100.0
#define Multiplier 100000.0

float _Radius;
float3 _OffsetPosition;
float3 _Scale;
float4 _Rotation;
float4 _XNoiseEuler;
sampler2D _TurbulenceMap;
float4 _TurbulenceMap_ST;
float _TurbulencePower;

// UV of the sample being evaluated. Generated single-pass shaders set it at the start of the
// fragment so coordinate operators can reproduce ApplyTransformOperations (see Rotate.cginc).
static float2 _XNoiseSampleUV;
static int _XNoiseProjection;
static float3 _XNoiseOrigin;
static float3 _XNoiseScale;
static float4 _XNoiseSampleEuler;
static float3 _XNoiseDisplacement;

// Offset that ApplyTransformOperations adds from _TurbulenceMap (same math, kept separate so the
// legacy shaders' code path is unchanged).
float3 GetTurbulenceOffset(float2 uv)
{
    float4 turbulence = tex2D(_TurbulenceMap, uv).xyzw;
    turbulence = (turbulence - 0.5) * 2.0;
    return turbulence.xyz * UNIT_SCALE;
}

float4 XNoiseEulerToQuaternion(float3 degrees)
{
    precise float3 h = radians(degrees) * 0.5;
    float3 s = sin(h), c = cos(h);
    precise float4 q = float4(
        c.y * s.x * c.z + s.y * c.x * s.z,
        s.y * c.x * c.z - c.y * s.x * s.z,
        c.y * c.x * s.z - s.y * s.x * c.z,
        c.y * c.x * c.z + s.y * s.x * s.z);
    return q;
}

float3 XNoiseTransformPoint(float3 position, float3 scale, float3 origin, float4 rotation, float3 displacement)
{
    precise float3 p = position * scale + origin;
    float3 q = rotation.xyz;
    float3 t = 2.0 * cross(q, p);
    p = p + rotation.w * t + cross(q, t);
    p += (displacement - 0.5) * 2.0 * UNIT_SCALE;
    return p;
}

float3 ApplyTransformOperations(float3 p, float2 uv)
{
    float4 rotation = _XNoiseEuler.w != 0.0 ? XNoiseEulerToQuaternion(_XNoiseEuler.xyz) : _Rotation;
    return XNoiseTransformPoint(p, _Scale, _OffsetPosition, rotation, tex2D(_TurbulenceMap, uv).rgb);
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

// Coordinate operators change the same render parameters passed down by the per-node evaluator.
void XNoiseBeginSample(int projection, float2 uv)
{
    _XNoiseProjection = projection;
    _XNoiseOrigin = _OffsetPosition;
    _XNoiseScale = _Scale;
    _XNoiseSampleEuler = _XNoiseEuler;
    _XNoiseDisplacement = tex2D(_TurbulenceMap, uv).rgb;
}

float3 XNoiseSamplePoint(float3 origin)
{
    float3 p;
    if (_XNoiseProjection == 0)
        p = GetPlanarCartesianFromUV(_XNoiseSampleUV, origin);
    else if (_XNoiseProjection == 1)
        p = GetSphericalCartesianFromUV(_XNoiseSampleUV, _Radius);
    else
        p = GetCylindricalCartesianFromUV(_XNoiseSampleUV, origin, _Radius);

    float4 rotation = _XNoiseSampleEuler.w != 0.0 ? XNoiseEulerToQuaternion(_XNoiseSampleEuler.xyz) : _Rotation;
    return XNoiseTransformPoint(p, _XNoiseScale, origin, rotation, _XNoiseDisplacement);
}

#endif
