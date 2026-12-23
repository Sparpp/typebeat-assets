#ifndef ARGON_BAR_PATH_BACKGROUND_FS
#define ARGON_BAR_PATH_BACKGROUND_FS

#undef HIGH_PRECISION_VERTEX
#define HIGH_PRECISION_VERTEX

#include "sh_Utils.h"
#include "sh_Masking.h"

layout(location = 2) in highp vec2 v_TexCoord;

layout(std140, set = 0, binding = 0) uniform m_ArgonBarPathBackgroundParameters
{
    highp vec2 size;
};

layout(location = 0) out vec4 o_Colour;

highp float segmentDistance(highp vec2 p, highp vec2 a, highp vec2 b)
{
    highp vec2 pa = p - a;
    highp vec2 ba = b - a;
    highp float t = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-8), 0.0, 1.0);
    return length(pa - ba * t);
}

// Arc from radial direction ra to rb, turning in the sense of sgn.
// Outside its wedge it returns a large value, the neighbouring segments cover the ends.
highp float arcDistance(highp vec2 p, highp vec2 c, highp float radius, highp vec2 ra, highp vec2 rb, highp float sgn)
{
    highp vec2 q = p - c;
    bool inside = sgn * (ra.x * q.y - ra.y * q.x) >= 0.0 && sgn * (q.x * rb.y - q.y * rb.x) >= 0.0;
    return inside ? abs(length(q) - radius) : 1e6;
}

void main(void)
{
    highp vec2 p = (v_TexCoord - v_TexRect.xy) / (v_TexRect.zw - v_TexRect.xy) * size;

    const highp float r = 10.0;

    // Line points. Narrow bars centre the corners, and nothing goes left of the start.
    highp float x3 = max(size.x - r, r);
    highp float x1 = size.x - r - 70.0;
    highp float x2 = size.x - r - 40.0;
    highp float mid = 0.5 * size.x;
    highp float halfSpan = clamp(mid - r - 20.0, 0.0, 15.0);

    if (mid - halfSpan > x1)
    {
        x1 = mid - halfSpan;
        x2 = mid + halfSpan;
    }

    x1 = clamp(x1, r, x3);
    x2 = clamp(x2, r, x3);

    highp float yb = r + max(size.y - 2.0 * r, 0.0);

    highp vec2 p0 = vec2(r, r);
    highp vec2 p1 = vec2(x1, r);
    highp vec2 p2 = vec2(x2, yb);
    highp vec2 p3 = vec2(x3, yb);

    highp vec2 diag = p2 - p1;
    highp float diagLength = length(diag);
    highp vec2 g = diagLength > 1e-6 ? diag / diagLength : vec2(1.0, 0.0);

    // Tangent lengths, shrunk when a leg is too short.
    highp float t1 = min(10.0, min(x1 - r, 0.5 * diagLength));
    highp float t2 = min(10.0, min(0.5 * diagLength, x3 - x2));

    highp vec2 a1 = p1 - vec2(t1, 0.0);
    highp vec2 b1 = p1 + g * t1;
    highp vec2 a2 = p2 - g * t2;
    highp vec2 b2 = p2 + vec2(t2, 0.0);

    highp float d = min(segmentDistance(p, p0, a1), min(segmentDistance(p, b1, a2), segmentDistance(p, b2, p3)));

    if (g.y > 1e-3)
    {
        // Arc radius = tangent length / tan(half turn angle).
        highp float k = (1.0 + g.x) / g.y;
        highp float r1 = t1 * k;
        highp float r2 = t2 * k;
        d = min(d, arcDistance(p, a1 + vec2(0.0, r1), r1, vec2(0.0, -1.0), vec2(g.y, -g.x), 1.0));
        d = min(d, arcDistance(p, b2 - vec2(0.0, r2), r2, vec2(-g.y, g.x), vec2(0.0, 1.0), -1.0));
    }
    else
    {
        // Nearly level: the arcs are straight.
        d = min(d, min(segmentDistance(p, a1, b1), segmentDistance(p, a2, b2)));
    }

    lowp vec4 inner = vec4(vec3(d / 15.0), 0.2 + 0.04 * d);
    lowp vec4 colour = mix(inner, vec4(1.0), clamp(d - 8.0, 0.0, 1.0));
    colour.a *= clamp(10.0 - d, 0.0, 1.0);

    o_Colour = getRoundedColor(colour, v_TexCoord);
}

#endif
