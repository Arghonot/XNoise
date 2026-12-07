#ifndef CYLINDERS_SHADER_LOGIC
#define CYLINDERS_SHADER_LOGIC

// Requires: LibnoiseUtils.cginc (Normalize)
float GetCylinders(float3 coord, float frequency)
{
    precise float2 scaled = coord.xz * frequency;
    precise float distanceFromCenter = sqrt(scaled.x * scaled.x + scaled.y * scaled.y);
    return Normalize(1.0 - frac(distanceFromCenter) * 4.0);
}

#endif
