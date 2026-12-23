#!/usr/bin/env python3
"""
Renders the game's UI fonts from open-licence sources (SIL Open Font License) into the bitmap font
format the game loads: a binary AngelCode BMFont file (version 3) plus 1024 x 1024 page images,
white with the glyph in the alpha channel, 100 px to the em.

The files keep the folder and file names the game already loads (Fonts/Torus, Fonts/Torus-Alternate,
Fonts/Venera), so no game code changes. Each replacement is sized so its capitals are as tall as the
font it replaces and sits on the same baseline, and it carries the same character set (charsets.json),
so text keeps its size and position on screen. Sora's weights are the ones whose upright strokes are as
thick as the font replaced, and the space is as wide as that font's.

    Torus, Torus-Alternate  ->  Sora (variable weight)
    Venera                  ->  Michroma (one weight; Bold and Black are thickened with an outline;
                                 lowercase letters draw as capitals, as Venera's did)

Needs Pillow and fontTools.

    python3 make_fonts.py <path to typebeat.Game.Resources/Fonts>
"""

import json
import math
import os
import struct
import sys

from fontTools.ttLib import TTFont
from fontTools.varLib import instancer
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
SRC = os.path.join(HERE, "src")

EM = 100          # the game's fonts are all 100 px to the em
SUPERSAMPLE = 4   # rendered at 4x and boxed down, as BMFont's aa=4 does
PAGE = 1024
SPACING = 4

SORA = os.path.join(SRC, "Sora-Variable.ttf")
MICHROMA = os.path.join(SRC, "Michroma-Regular.ttf")

# (folder, file name, extension, source, weight, outline in px at 1x, cap height, baseline, width of a space, capitals only)
TARGETS = [
    ("Torus", "Torus-Light", "bin", SORA, 220, 0, 56, 84, 24, False),
    ("Torus", "Torus-Regular", "bin", SORA, 374, 0, 56, 84, 23, False),
    ("Torus", "Torus-SemiBold", "bin", SORA, 552, 0, 56, 84, 22, False),
    ("Torus", "Torus-Bold", "bin", SORA, 746, 0, 56, 84, 20, False),
    ("Torus-Alternate", "Torus-Alternate-Light", "fnt", SORA, 209, 0, 56, 84, 24, False),
    ("Torus-Alternate", "Torus-Alternate-Regular", "fnt", SORA, 368, 0, 56, 84, 23, False),
    ("Torus-Alternate", "Torus-Alternate-SemiBold", "fnt", SORA, 544, 0, 56, 84, 22, False),
    ("Torus-Alternate", "Torus-Alternate-Bold", "fnt", SORA, 725, 0, 56, 84, 20, False),
    ("Venera", "Venera-Light", "bin", MICHROMA, None, 0, 69, 75, 33, True),
    ("Venera", "Venera-Bold", "bin", MICHROMA, None, 1.25, 69, 75, 31, True),
    ("Venera", "Venera-Black", "bin", MICHROMA, None, 3.0, 69, 75, 30, True),
]


def load(source, weight, size):
    font = ImageFont.truetype(source, size, layout_engine=ImageFont.Layout.BASIC)
    if weight is not None:
        font.set_variation_by_axes([weight])
    return font


def pair_kerning(font):
    """The kerning of a font (at one weight) between two glyphs, in font units: its GPOS "kern" feature, or its kern table."""
    if "GPOS" not in font:
        tables = [t.kernTable for t in font["kern"].kernTables] if "kern" in font else []
        return lambda a, b: next((t[a, b] for t in tables if (a, b) in t), 0)

    gpos = font["GPOS"].table
    scripts = {s.ScriptTag: s.Script for s in gpos.ScriptList.ScriptRecord}
    language = (scripts.get("latn") or scripts["DFLT"]).DefaultLangSys
    features = [gpos.FeatureList.FeatureRecord[i] for i in language.FeatureIndex]
    lookups = sorted({i for f in features if f.FeatureTag == "kern" for i in f.Feature.LookupListIndex})
    lookups = [[getattr(t, "ExtSubTable", t) for t in gpos.LookupList.Lookup[i].SubTable] for i in lookups]
    covered = {id(t): set(t.Coverage.glyphs) for tables in lookups for t in tables}

    def value(a, b):
        total = 0
        for tables in lookups:
            for t in tables:  # in each lookup, the first table that covers the pair decides
                if t.LookupType != 2 or a not in covered[id(t)]:
                    continue
                if t.Format == 1:
                    pairs = t.PairSet[t.Coverage.glyphs.index(a)].PairValueRecord
                    record = next((p for p in pairs if p.SecondGlyph == b), None)
                    if record is None:
                        continue
                else:
                    record = t.Class1Record[t.ClassDef1.classDefs.get(a, 0)].Class2Record[t.ClassDef2.classDefs.get(b, 0)]
                total += getattr(record.Value1, "XAdvance", 0) if record.Value1 else 0
                break
        return total

    return value


def make(fonts_dir, charsets, folder, name, ext, source, weight, outline, cap, base, space, caps_only):
    probe = load(source, weight, EM * SUPERSAMPLE)
    _, top, _, bottom = probe.getbbox("H", anchor="ls")
    size = round(EM * SUPERSAMPLE * cap * SUPERSAMPLE / (bottom - top))
    font = load(source, weight, size)
    stroke = round(outline * SUPERSAMPLE)
    outlines = TTFont(source)
    if weight is not None:
        outlines = instancer.instantiateVariableFont(outlines, {"wght": weight})
    cmap = outlines.getBestCmap()
    scale = size / outlines["head"].unitsPerEm / SUPERSAMPLE  # font units to pixels at 1x

    def drawn(ch):
        if caps_only and ch.islower() and len(ch.upper()) == 1:
            return ch.upper()
        return ch

    glyphs = []
    for cid in charsets[name]:
        ch = drawn(chr(cid))
        if cid != 32 and ord(ch) not in cmap:
            continue  # left to the fallback fonts, as before for anything Torus lacked
        advance = round(outlines["hmtx"][cmap[ord(ch)]][0] * scale + 2 * stroke / SUPERSAMPLE)
        if ch.isspace():
            glyphs.append(dict(id=cid, img=None, xo=0, yo=0, xa=space))
            continue
        l, t, r, b = font.getbbox(ch, anchor="ls", stroke_width=stroke)
        x0, x1 = math.floor(l / SUPERSAMPLE), math.ceil(r / SUPERSAMPLE)
        y0, y1 = math.floor(t / SUPERSAMPLE), math.ceil(b / SUPERSAMPLE)
        w, h = max(1, x1 - x0), max(1, y1 - y0)
        big = Image.new("L", (w * SUPERSAMPLE, h * SUPERSAMPLE), 0)
        ImageDraw.Draw(big).text((-x0 * SUPERSAMPLE, -y0 * SUPERSAMPLE), ch, font=font, fill=255, anchor="ls",
                                 stroke_width=stroke, stroke_fill=255)
        img = big.resize((w, h), Image.BOX)
        ink = img.getbbox()  # Pillow's box includes the side bearings; keep only the pixels that are drawn
        if ink is None:
            glyphs.append(dict(id=cid, img=None, xo=0, yo=0, xa=advance))
            continue
        glyphs.append(dict(id=cid, img=img.crop(ink), xo=x0 + ink[0], yo=base + y0 + ink[1], xa=advance))

    # shelf packing, tallest first
    pages, x, y, shelf = [Image.new("L", (PAGE, PAGE), 0)], 0, 0, 0
    for g in sorted(glyphs, key=lambda g: -(g["img"].height if g["img"] else 1)):
        w, h = (g["img"].size if g["img"] else (1, 1))
        if x + w > PAGE:
            x, y, shelf = 0, y + shelf + SPACING, 0
        if y + h > PAGE:
            pages.append(Image.new("L", (PAGE, PAGE), 0))
            x, y, shelf = 0, 0, 0
        if g["img"]:
            pages[-1].paste(g["img"], (x, y))
        # a blank character still gets a (transparent) 1 x 1 cell: the framework cannot load an empty one
        g.update(x=x, y=y, w=w, h=h, page=len(pages) - 1)
        x, shelf = x + w + SPACING, max(shelf, h)

    # kerning between every pair of characters kept
    ids = [g["id"] for g in glyphs if not chr(g["id"]).isspace()]
    names = {cid: cmap[ord(drawn(chr(cid)))] for cid in ids}
    kern = pair_kerning(outlines)
    kerning = []
    for a in ids:
        for b in ids:
            k = round(kern(names[a], names[b]) * scale)
            if k:
                kerning.append((a, b, k))

    folder_path = os.path.join(fonts_dir, folder)
    for stale in os.listdir(folder_path):
        if stale.startswith(name + "_") and stale.endswith(".png"):
            os.remove(os.path.join(folder_path, stale))
    page_names = [f"{name}_{i}.png" for i in range(len(pages))]
    for page, page_name in zip(pages, page_names):
        white = Image.new("L", page.size, 255)
        Image.merge("LA", (white, page)).save(os.path.join(folder_path, page_name), optimize=True)

    family = os.path.splitext(os.path.basename(source))[0].split("-")[0]

    def block(kind, payload):
        return struct.pack("<Bi", kind, len(payload)) + payload

    info = struct.pack("<hBBHBBBBBBBB", EM, 0, 0, 100, SUPERSAMPLE, 0, 0, 0, 0, SPACING, SPACING, 0) + family.encode() + b"\0"
    common = struct.pack("<HHHHHBBBBB", EM, base, PAGE, PAGE, len(pages), 0, 0, 4, 4, 4)
    page_block = b"".join(p.encode() + b"\0" for p in page_names)
    chars = b"".join(struct.pack("<IHHHHhhhBB", g["id"], g["x"], g["y"], g["w"], g["h"], g["xo"], g["yo"], g["xa"], g["page"], 15)
                     for g in sorted(glyphs, key=lambda g: g["id"]))
    kerns = b"".join(struct.pack("<IIh", a, b, k) for a, b, k in kerning)
    with open(os.path.join(folder_path, f"{name}.{ext}"), "wb") as f:
        f.write(b"BMF\x03" + block(1, info) + block(2, common) + block(3, page_block) + block(4, chars) + block(5, kerns))
    print(f"{folder}/{name}.{ext}: {len(glyphs)} characters, {len(kerning)} kerning pairs, {len(pages)} page(s)")


def main():
    fonts_dir = sys.argv[1]
    with open(os.path.join(HERE, "charsets.json")) as f:
        charsets = json.load(f)
    for target in TARGETS:
        make(fonts_dir, charsets, *target)


if __name__ == "__main__":
    main()
