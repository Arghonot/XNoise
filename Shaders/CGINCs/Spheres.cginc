#ifndef SPHERES_SHADER_LOGIC
#define SPHERES_SHADER_LOGIC

// Requires: LibnoiseUtils.cginc (Normalize)
float GetSpheres(float3 coord, float frequency)
{
    float distFromCenter = length(coord);
    float distFromSmaller = frac(distFromCenter * frequency);
    float distFromLarger = 1.0 - distFromSmaller;
    return Normalize(1.0 - min(distFromSmaller, distFromLarger) * 4.0);
}

#endif
