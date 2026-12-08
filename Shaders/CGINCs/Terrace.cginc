#ifndef TERRACE_SHADER_LOGIC
#define TERRACE_SHADER_LOGIC

// Remaps a value [0,1] through a 1D terrace lookup texture (N×1 pixels, sampled along U).
// Input is clamped to [0, 0.975] to avoid edge artefacts on the last terrace step.
// Default "black" texture produces 0 output.
#define ApplyTerrace(v, map) tex2Dlod((map), float4(clamp((v), 0, 0.975), 0, 0, 0)).x

#endif
