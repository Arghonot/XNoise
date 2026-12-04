#ifndef TURBULENCE_SHADER_LOGIC
#define TURBULENCE_SHADER_LOGIC

// Requires: noiseSimplex.cginc, LibnoiseUtils.cginc, Perlin.cginc (GetPerlin)
// Three internal Perlins with seed+0/+1/+2 and fixed XYZ offsets (LibNoise constants).
// Default Perlin params: freq=1, lacunarity=2, persistence=0.5, octaves=6.
float3 TurbulenceCoord(float3 coord, float power, float seed)
{
    float dx = GetPerlin(coord + float3(12414.0/65536.0, 65124.0/65536.0, 31337.0/65536.0), seed,     1.0, 2.0, 0.5, 6.0) * power;
    float dy = GetPerlin(coord + float3(26519.0/65536.0, 18128.0/65536.0, 60493.0/65536.0), seed+1.0, 1.0, 2.0, 0.5, 6.0) * power;
    float dz = GetPerlin(coord + float3(53820.0/65536.0, 11213.0/65536.0, 44845.0/65536.0), seed+2.0, 1.0, 2.0, 0.5, 6.0) * power;
    return coord + float3(dx, dy, dz);
}

#endif
