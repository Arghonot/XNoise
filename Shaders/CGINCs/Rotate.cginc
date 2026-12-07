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

// Same convention as UnityEngine.Quaternion.Euler: rotate around Z, then X, then Y (degrees).
float4 XNoiseEulerToQuaternion(float3 eulerDegrees)
{
    float3 h = radians(eulerDegrees) * 0.5;
    float sx = sin(h.x); float cx = cos(h.x);
    float sy = sin(h.y); float cy = cos(h.y);
    float sz = sin(h.z); float cz = cos(h.z);
    return float4(
        cy * sx * cz + sy * cx * sz,
        sy * cx * cz - cy * sx * sz,
        cy * cx * sz - sy * sx * cz,
        cy * cx * cz + sy * sx * sz);
}

// q * v * q^-1, written exactly like ApplyTransformOperations.
float3 XNoiseRotateByQuaternion(float4 q, float3 p)
{
    float3 t = 2.0 * cross(q.xyz, p);
    return p + q.w * t + cross(q.xyz, t);
}

// Rotate operator as rendered by the legacy per-node GPU path (RotateTransformer.GetValueGPU):
// the angles are added to the renderer's rotation, which ApplyTransformOperations applies after
// scale and offset but before the turbulence offset. With an identity renderer rotation this is
// R * (coord - turbulence) + turbulence, written so that zero angles return coord exactly.
float3 XNoiseRotateLikeRenderer(float3 coord, float3 eulerDegrees)
{
    float4 q = XNoiseEulerToQuaternion(eulerDegrees);
    float3 turbulence = GetTurbulenceOffset(_XNoiseSampleUV);
    return XNoiseRotateByQuaternion(q, coord) + (turbulence - XNoiseRotateByQuaternion(q, turbulence));
}

#endif
