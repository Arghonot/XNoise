#ifndef CURVE_SHADER_LOGIC
#define CURVE_SHADER_LOGIC

// Remaps a value [0,1] through a 1D lookup texture (N×1 pixels, sampled along U).
// Default "black" texture produces 0 output — acts as a passthrough to zero.
#define ApplyCurve(v, map) clamp(tex2Dlod((map), float4((v), 0, 0, 0)).x, 0, 1)

#endif
