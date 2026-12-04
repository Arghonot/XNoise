#ifndef ROTATE_SHADER_LOGIC
#define ROTATE_SHADER_LOGIC

// Rotation matrix matches LibNoise.Operator.Rotate.SetAngles:
//   row0 = [ys*xs*zs+yc*zc, xc*zs,  ys*zc-yc*xs*zs ]
//   row1 = [ys*xs*zc-yc*zs, xc*zc, -yc*xs*zc-ys*zs ]
//   row2 = [-ys*xc,         xs,     yc*xc           ]
float3 RotateCoord(float3 coord, float xDeg, float yDeg, float zDeg)
{
    float xr = radians(xDeg);
    float yr = radians(yDeg);
    float zr = radians(zDeg);
    float xc = cos(xr); float xs = sin(xr);
    float yc = cos(yr); float ys = sin(yr);
    float zc = cos(zr); float zs = sin(zr);
    float3x3 rot = float3x3(
        ys*xs*zs + yc*zc,  xc*zs,           ys*zc - yc*xs*zs,
        ys*xs*zc - yc*zs,  xc*zc,          -yc*xs*zc - ys*zs,
        -ys*xc,             xs,              yc*xc
    );
    return mul(rot, coord);
}

#endif
