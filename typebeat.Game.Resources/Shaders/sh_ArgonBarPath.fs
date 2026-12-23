#ifndef ARGON_BAR_PATH_FS
#define ARGON_BAR_PATH_FS

#undef HIGH_PRECISION_VERTEX
#define HIGH_PRECISION_VERTEX

#include "sh_Utils.h"
#include "sh_Masking.h"

layout(location = 2) in highp vec2 v_TexCoord;

layout(std140, set = 0, binding = 0) uniform m_ArgonBarPathParameters
{
    highp vec4 barColour;
    highp vec4 glowColour;
    highp vec2 size;
    highp vec2 progressRange;
    highp float pathRadius;
    highp float glowPortion;
};

layout(location = 0) out vec4 o_Colour;

highp float segmentDistance(highp vec2 p, highp vec2 a, highp vec2 b)
{
    highp vec2 pa = p - a;
    highp vec2 ba = b - a;
    highp float t = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-8), 0.0, 1.0);
    return length(pa - ba * t);
}

highp vec2 rotate(highp vec2 v, highp float angle)
{
    highp float c = cos(angle);
    highp float s = sin(angle);
    return vec2(v.x * c - v.y * s, v.x * s + v.y * c);
}

// Segment a to b covering [s0, s0 + len] of the line, clipped to [lo, hi].
highp float partialSegment(highp vec2 p, highp vec2 a, highp vec2 b, highp float s0, highp float len, highp float lo, highp float hi)
{
    if (hi < s0 - 1e-4 || lo > s0 + len + 1e-4)
        return 1e6;

    highp float inv = 1.0 / max(len, 1e-6);
    highp float f0 = clamp((lo - s0) * inv, 0.0, 1.0);
    highp float f1 = clamp((hi - s0) * inv, 0.0, 1.0);
    return segmentDistance(p, mix(a, b, f0), mix(a, b, f1));
}

// Arc from radial direction ra turning by theta in the sense of sgn, clipped the same way.
highp float partialArc(highp vec2 p, highp vec2 c, highp float radius, highp vec2 ra, highp float sgn, highp float theta,
                       highp float s0, highp float len, highp float lo, highp float hi)
{
    if (hi < s0 - 1e-4 || lo > s0 + len + 1e-4)
        return 1e6;

    highp float inv = 1.0 / max(len, 1e-6);
    highp vec2 e0 = rotate(ra, sgn * theta * clamp((lo - s0) * inv, 0.0, 1.0));
    highp vec2 e1 = rotate(ra, sgn * theta * clamp((hi - s0) * inv, 0.0, 1.0));

    highp vec2 q = p - c;
    bool inside = sgn * (e0.x * q.y - e0.y * q.x) >= 0.0
                  && sgn * (q.x * e1.y - q.y * e1.x) >= 0.0
                  && dot(q, e0 + e1) >= 0.0;

    if (inside)
        return abs(length(q) - radius);

    return min(length(q - e0 * radius), length(q - e1 * radius));
}

void main(void)
{
    highp vec2 p = (v_TexCoord - v_TexRect.xy) / (v_TexRect.zw - v_TexRect.xy) * size;

    highp float r = pathRadius;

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

    // Nearly level corners are treated as straight.
    bool curved = g.y > 1e-3;
    highp float theta = atan(g.y, g.x);
    highp float k = curved ? (1.0 + g.x) / g.y : 0.0;
    highp float r1 = t1 * k;
    highp float r2 = t2 * k;

    // Piece lengths along the line.
    highp float l1 = a1.x - p0.x;
    highp float l2 = curved ? r1 * theta : length(b1 - a1);
    highp float l3 = length(a2 - b1);
    highp float l4 = curved ? r2 * theta : length(b2 - a2);
    highp float l5 = p3.x - b2.x;
    highp float total = l1 + l2 + l3 + l4 + l5;

    highp vec2 range = clamp(progressRange, 0.0, 1.0);
    highp float lo = min(range.x, range.y) * total;
    highp float hi = max(range.x, range.y) * total;

    highp float s = 0.0;
    highp float d = partialSegment(p, p0, a1, s, l1, lo, hi);
    s += l1;

    if (curved)
        d = min(d, partialArc(p, a1 + vec2(0.0, r1), r1, vec2(0.0, -1.0), 1.0, theta, s, l2, lo, hi));
    else
        d = min(d, partialSegment(p, a1, b1, s, l2, lo, hi));
    s += l2;

    d = min(d, partialSegment(p, b1, a2, s, l3, lo, hi));
    s += l3;

    if (curved)
        d = min(d, partialArc(p, b2 - vec2(0.0, r2), r2, vec2(-g.y, g.x), -1.0, theta, s, l4, lo, hi));
    else
        d = min(d, partialSegment(p, a2, b2, s, l4, lo, hi));
    s += l4;

    d = min(d, partialSegment(p, b2, p3, s, l5, lo, hi));

    // Core, short blend, then the glow falloff.
    highp float core = pathRadius * (1.0 - glowPortion);
    highp float glowWidth = pathRadius - core;

    lowp vec4 colour = mix(barColour, glowColour, clamp(d - (core - 1.0), 0.0, 1.0));

    if (d > core)
    {
        highp float u = glowWidth > 0.0 ? clamp((d - core) / glowWidth, 0.0, 1.0) : 1.0;
        highp float f = 1.0 - u;
        f *= f;
        f *= f;
        f *= f;
        colour.a *= f;
    }

    o_Colour = getRoundedColor(colour, v_TexCoord);
}

#endif
