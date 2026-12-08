#ifndef DISPLACE_SHADER_LOGIC
#define DISPLACE_SHADER_LOGIC

// Controllers are evaluated at the original coord by the caller; their results are passed in as dA/dB/dC.
float3 DisplaceCoord(float3 coord, float dA, float dB, float dC, float influence)
{
    return float3(
        coord.x + dA * influence,
        coord.y + dB * influence,
        coord.z + dC * influence
    );
}

#endif
