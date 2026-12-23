#ifndef GHOST_FS
#define GHOST_FS

#undef HIGH_PRECISION_VERTEX
#define HIGH_PRECISION_VERTEX

#include "sh_Utils.h"
#include "sh_Masking.h"

layout(location = 2) in highp vec2 v_TexCoord;

layout(std140, set = 0, binding = 0) uniform m_GhostParameters
{
    mediump float time;
};

layout(location = 0) out vec4 o_Colour;

const highp float GHOST_PI = 3.14159265;
const highp float CORNER_RADIUS = 0.0625;

// Coverage from a signed distance in drawn units (positive on the filled side).
highp float coverage(highp float d)
{
    if (v_BlendRange.x <= 0.0)
        return step(0.0, d);

    return clamp(d / v_BlendRange.x, 0.0, 1.0);
}

// Coverage of an edge from an implicit value f (positive on the filled side)
// and its gradient, both in texture units. Converted to drawn units first.
highp float edgeAlpha(highp float f, highp vec2 grad, highp vec2 size)
{
    return coverage(f / max(length(grad / size), 1e-6));
}

void main(void)
{
    highp vec2 size = max(v_TexRect.zw - v_TexRect.xy, vec2(1e-6));
    highp vec2 uv = v_TexCoord;
    highp float ax = abs(uv.x - 0.5);

    // Dome and straight sides: a circle stretched downwards.
    highp vec2 o = vec2(uv.x - 0.5, min(uv.y - 0.375, 0.0));
    highp float ol = max(length(o), 1e-6);
    highp float body = edgeAlpha(0.375 - ol, o / ol, size);

    // Wavy bottom.
    highp float phase = 8.0 * GHOST_PI * (uv.x - 0.5 - time);
    highp float wave = 0.875 + 0.125 * sin(GHOST_PI * uv.x) * (0.5 + 0.5 * cos(phase));

    // Rounded bottom corners: circular lift above the wave, by distance in from the side.
    highp float s = clamp(0.375 - ax, 0.0, CORNER_RADIUS);
    highp float k = CORNER_RADIUS - s;
    highp float lift = CORNER_RADIUS - sqrt(max(CORNER_RADIUS * CORNER_RADIUS - k * k, 0.0));

    // Bottom softness is measured straight up, in drawn units.
    highp float bottom = coverage((wave - lift - uv.y) * size.y);

    // Eyes, using the nearer one.
    highp vec2 e = vec2(ax - 0.125, uv.y - 0.375);
    highp float el = max(length(e), 1e-6);
    highp float eyes = edgeAlpha(el - 0.0625, e / el, size);

    lowp float alpha = min(min(body, bottom), eyes);

    o_Colour = getRoundedColor(vec4(vec3(1.0), alpha), mix(v_TexRect.xy, v_TexRect.zw, v_TexCoord));
}

#endif
