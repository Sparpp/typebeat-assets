#ifndef TRIANGLE_BORDER_FS
#define TRIANGLE_BORDER_FS

#undef HIGH_PRECISION_VERTEX
#define HIGH_PRECISION_VERTEX

#include "sh_Utils.h"
#include "sh_Masking.h"

layout(location = 2) in highp vec2 v_TexCoord;

layout(std140, set = 0, binding = 0) uniform m_BorderData
{
    highp float thickness;
    highp float texelSize;
};

layout(location = 0) out vec4 o_Colour;

void main(void)
{
    highp vec2 p = v_TexCoord;

    // Inward distance: min of the base and the nearer slanted side (1 / sqrt(5) normalises it).
    highp float d = min(1.0 - p.y, (p.y - 2.0 * abs(p.x - 0.5)) * 0.4472136);

    lowp float alpha;

    if (texelSize > 0.0)
    {
        // Rising ramp below texelSize, falling ramp from thickness after it, smoothstep shape.
        highp float t = d < texelSize ? d : thickness + texelSize - d;
        t = clamp(t / texelSize, 0.0, 1.0);
        alpha = t * t * (3.0 - 2.0 * t);
    }
    else
    {
        alpha = step(0.0, d) * step(d, thickness);
    }

    o_Colour = getRoundedColor(vec4(vec3(1.0), alpha), v_TexCoord);
}

#endif
