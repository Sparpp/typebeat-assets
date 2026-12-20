#define HIGH_PRECISION_VERTEX

#include "sh_Utils.h"
#include "sh_Masking.h"

layout(location = 2) in highp vec2 v_TexCoord;

layout(std140, set = 0, binding = 0) uniform m_BorderData
{
    // Border thickness, relative to the square size (0.5 or more = filled).
    mediump float thickness;
    // Anti-aliasing width in screen pixels.
    mediump float smoothing;
};

layout(location = 0) out vec4 o_Colour;

void main(void)
{
    // 0 -> 1 over the whole (unclipped) square.
    highp vec2 pixelPos = v_TexCoord / (v_TexRect.zw - v_TexRect.xy);

    // Distance to the nearest edge, in unit space (0 on the edge, 0.5 at the centre).
    highp vec2 edgeDst = min(pixelPos, 1.0 - pixelPos);
    highp float dst = min(edgeDst.x, edgeDst.y);

    // One screen pixel expressed in unit space, so the smoothing stays
    // the same width whatever the size of the square on screen.
    highp vec2 w = fwidth(pixelPos);
    highp float aa = max(max(w.x, w.y) * smoothing, 1e-5);

    // Pixel coverage on both sides of the border band.
    lowp float outer = clamp(dst / aa + 0.5, 0.0, 1.0);
    lowp float inner = clamp((thickness - dst) / aa + 0.5, 0.0, 1.0);

    lowp float alpha = outer * inner;

    lowp vec4 col = getRoundedColor(vec4(1.0), v_TexCoord);

    o_Colour = vec4(col.rgb, col.a * alpha);
}
