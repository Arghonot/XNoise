#ifndef CYLINDERS_SHADER_LOGIC
#define CYLINDERS_SHADER_LOGIC

// Requires: LibnoiseUtils.cginc (Normalize)
float GetCylinders(float3 coord, float frequency)
{
    float distFromCenter = sqrt(coord.x * coord.x + coord.z * coord.z);
    float distFromSmaller = frac(distFromCenter * frequency);
    float distFromLarger = 1.0 - distFromSmaller;
    return Normalize(1.0 - min(distFromSmaller, distFromLarger) * 4.0);
}

#endif
