#ifndef CHECKER_SHADER_LOGIC
#define CHECKER_SHADER_LOGIC

float GetChecker(float3 coord)
{
    int3 cell = (int3)floor(coord);
    return ((cell.x ^ cell.y ^ cell.z) & 1) == 0 ? 1.0 : 0.0;
}

#endif
