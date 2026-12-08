#ifndef ROTATE_SHADER_LOGIC
#define ROTATE_SHADER_LOGIC

#include "LibnoiseUtils.cginc"
#include "XnoiseCommon.cginc"

// Rotation matrix matches LibNoise.Operator.Rotate.SetAngles (CPU module semantics):
//   row0 = [ys*xs*zs+yc*zc, xc*zs,  ys*zc-yc*xs*zs ]
//   row1 = [ys*xs*zc-yc*zs, xc*zc, -yc*xs*zc-ys*zs ]
//   row2 = [-ys*xc,         xs,     yc*xc           ]
float3 RotateCoord(float3 coord, float xDeg, float yDeg, float zDeg)
{
    float xr = radians(xDeg);
    float yr = radians(yDeg);
    float zr = radians(zDeg);
    float xc = cos(xr); float xs = sin(xr);
    float yc = cos(yr); float ys = sin(yr);
    float zc = cos(zr); float zs = sin(zr);
    float3x3 rot = float3x3(
        ys*xs*zs + yc*zc,  xc*zs,           ys*zc - yc*xs*zs,
        ys*xs*zc - yc*zs,  xc*zc,          -yc*xs*zc - ys*zs,
        -ys*xc,             xs,              yc*xc
    );
    return mul(rot, coord);
}

float3 XNoiseRotateLikeRenderer(float3 coord, float3 eulerDegrees)
{
    // Older generated assets pass only the coordinate and do not initialize sample state.
    float4 q = XNoiseEulerToQuaternion(eulerDegrees);
    float3 displacement = GetTurbulenceOffset(_XNoiseSampleUV);
    float3 position = coord - displacement;
    float3 t = 2.0 * cross(q.xyz, position);
    return position + q.w * t + cross(q.xyz, t) + displacement;
}

float3 XNoiseRotateSample(float3 coord, float3 eulerDegrees)
{
    if (all(eulerDegrees == 0.0))
        return coord;

    _XNoiseSampleEuler.xyz += eulerDegrees;
    _XNoiseSampleEuler.w = 1.0;
    return XNoiseSamplePoint(_XNoiseOrigin);
}
#endif
