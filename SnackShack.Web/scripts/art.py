"""Cuts the game's model previews (ArtSource/Blender) out of their plain background, into public/art.

    pip install pillow
    python3 scripts/art.py Props/burger Characters/thief
"""
import os, sys
from PIL import Image, ImageChops, ImageEnhance, ImageFilter

HERE = os.path.dirname(os.path.abspath(__file__))
FROM = os.path.join(HERE, "..", "..", "ArtSource", "Blender")
TO = os.path.join(HERE, "..", "public", "art")

for name in sys.argv[1:]:
    picture = Image.open(os.path.join(FROM, name + ".png")).convert("RGB")
    plain = Image.new("RGB", picture.size, picture.getpixel((0, 0)))
    r, g, b = ImageChops.difference(picture, plain).split()
    shape = ImageChops.lighter(ImageChops.lighter(r, g), b).point(lambda v: 255 if v > 4 else 0)
    shape = shape.filter(ImageFilter.MinFilter(3)).filter(ImageFilter.GaussianBlur(0.7))
    picture = ImageEnhance.Color(ImageEnhance.Brightness(picture).enhance(1.32)).enhance(1.12)
    picture.putalpha(shape)
    picture.crop(shape.getbbox()).save(os.path.join(TO, os.path.basename(name) + ".webp"), quality=88)
