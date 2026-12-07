#ifndef TURBULENCE_SHADER_LOGIC
#define TURBULENCE_SHADER_LOGIC

// Entry point used by shaders generated before per-node displacement parity.
float3 TurbulenceCoord(float3 coord, float power, float seed)
{
    const float3 xOffset = float3(12414.0, 65124.0, 31337.0) / 65536.0;
    const float3 yOffset = float3(26519.0, 18128.0, 60493.0) / 65536.0;
    const float3 zOffset = float3(53820.0, 11213.0, 44845.0) / 65536.0;
    float dx = GetPerlin(coord + xOffset, seed, 1.0, 2.0, 0.5, 6.0) * power;
    float dy = GetPerlin(coord + yOffset, seed + 1.0, 1.0, 2.0, 0.5, 6.0) * power;
    float dz = GetPerlin(coord + zOffset, seed + 2.0, 1.0, 2.0, 0.5, 6.0) * power;
    return coord + float3(dx, dy, dz);
}

// The per-node combiner writes its displacement into an RFloat render texture.
// Only its red channel contributes when downstream nodes sample RGB.
float3 XNoiseTurbulenceDisplacement(float power, float seed)
{
    float3 origin = float3(12414.0, 65124.0, 31337.0) / 65536.0;
    float sample = Normalize(GetPerlin(XNoiseSamplePoint(origin), seed, 1.0, 2.0, 0.5, 6.0));
    precise float displacement = _XNoiseDisplacement.x + (sample * power) / UNIT_SCALE;
    return float3(displacement, 0.0, 0.0);
}

#endif
