#ifndef TRANSLATE_SHADER_LOGIC
#define TRANSLATE_SHADER_LOGIC

float3 TranslateCoord(float3 coord, float x, float y, float z)
{
    return coord + float3(x, y, z);
}

#endif
