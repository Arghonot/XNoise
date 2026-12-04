#ifndef CHECKER_SHADER_LOGIC
#define CHECKER_SHADER_LOGIC

float GetChecker(float3 coord)
{
    int ix = (int)abs(floor(coord.x));
    int iy = (int)abs(floor(coord.y));
    int iz = (int)abs(floor(coord.z));
    return ((ix + iy + iz) % 2 == 0) ? 0.0 : 1.0;
}

#endif
