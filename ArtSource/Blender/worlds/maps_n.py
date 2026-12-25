"""Wizard school, airship, Atlantis and the giant's kitchen. Loaded by props.py. Metres; the front faces -Y."""


def _shift(b, first, m):
    """Moves everything made since vertex `first`."""
    b.verts[first:] = [tuple(m @ Vector(v)) for v in b.verts[first:]]


def _at(x, y, z=0.0, turn=0.0):
    return Matrix.Translation((x, y, z)) @ Matrix.Rotation(math.radians(turn), 4, "Z")


def _rx(a): return Matrix.Rotation(math.radians(a), 4, "X")
def _ry(a): return Matrix.Rotation(math.radians(a), 4, "Y")
def _rz(a): return Matrix.Rotation(math.radians(a), 4, "Z")


def _loft(b, sections, color, n=24, power=2.0):
    """A smooth body along Y. sections are (y, centre height, half width, half height)."""
    rs = []
    for p, z, w, h in sections:
        r = []
        for k in range(n):
            t = 2 * math.pi * (k + .5) / n; c, s = math.cos(t), math.sin(t)
            r.append((w * math.copysign(abs(c) ** (2 / power), c), p, z + h * math.copysign(abs(s) ** (2 / power), s)))
        rs.append(r)
    b.rings(rs, color, W, level=0)


def _bar(b, p, q, r, color, n=5):
    b.tube([p, q], r, color, W, n, level=0)


def _pipe(b, pts, r, color, n=10, bend=.12):
    """A tube with round elbows that never twists."""
    pts = [Vector(p) for p in pts]; way = [pts[0]]
    for i in range(1, len(pts) - 1):
        a, c, e = pts[i - 1], pts[i], pts[i + 1]; k = min(bend, (a - c).length * .45, (e - c).length * .45); u, v = c + (a - c).normalized() * k, c + (e - c).normalized() * k
        for t in (0, .25, .5, .75, 1): way.append(u * ((1 - t) ** 2) + c * (2 * t * (1 - t)) + v * (t * t))
    way.append(pts[-1]); _snake(b, way, r, color, n)


def _snake(b, way, r, color, n=10, flat=1.0):
    """A tube along many points that never twists. r is a number or one per point."""
    way = [Vector(p) for p in way]
    d = (way[1] - way[0]).normalized(); u = d.cross(Vector((0, 0, 1)) if abs(d.z) < .9 else Vector((0, 1, 0))).normalized(); rs = []
    for i, p in enumerate(way):
        d = (way[min(i + 1, len(way) - 1)] - way[max(i - 1, 0)]).normalized(); u = (u - d * u.dot(d)).normalized(); v = d.cross(u); q = r[i] if isinstance(r, (list, tuple)) else r
        rs.append([p + u * (q * math.cos(2 * math.pi * k / n)) + v * (q * flat * math.sin(2 * math.pi * k / n)) for k in range(n)])
    b.rings(rs, color, W, level=0)


def _plate(b, outline, thick, color, m=None):
    """An outline given as (x, z), standing upright, with a thickness along Y. m moves it."""
    m = m or Matrix(); b.rings([[m @ Vector((x, y, z)) for x, z in outline] for y in (-thick / 2, thick / 2)], color, W, level=0)


def _smooth(points, steps=6):
    """A soft closed curve through the given points (Catmull-Rom)."""
    n = len(points); out = []
    for i in range(n):
        p = [points[(i + k - 1) % n] for k in range(4)]
        for s in range(steps):
            t = s / steps
            out.append(tuple(.5 * (2 * p[1][c] + (p[2][c] - p[0][c]) * t + (2 * p[0][c] - 5 * p[1][c] + 4 * p[2][c] - p[3][c]) * t * t + (3 * p[1][c] - p[0][c] - 3 * p[2][c] + p[3][c]) * t ** 3) for c in range(2)))
    return out


# ------------------------------------------------------------------ the wizard school
def wiz_broom(b):
    """A flying broomstick for three, 4.9 m long, handle at -Y. It hovers by itself."""
    _snake(b, [(0, -2.35, 1.38), (0, -2.1, 1.26), (0, -1.75, 1.12), (0, -1.2, 1.03), (0, -.4, 1.0), (0, .4, 1.0), (0, 1.2, 1.0)], [.03, .055, .062, .066, .070, .072, .075], "wood_dark", 14)
    for y, z in ((-1.62, 1.09), (.98, 1.0), (-.52, 1.0)): b.ball((.02, y, z), (.085, .07, .085), "wood_dark", W, 12, 8)
    _loft(b, [(1.0, 1.0, .06, .06), (1.10, 1.0, .15, .15), (1.32, 1.0, .19, .19), (1.62, 1.0, .33, .32), (2.0, 1.0, .40, .38), (2.30, 1.0, .36, .34), (2.45, 1.0, .20, .20)], lambda i, j: "tan" if j % 2 else "straw", 22)
    for i in range(34):
        a = i * 2.4; r = .20 + .14 * noise(i, 2); q = .30 + .20 * noise(i, 5); l = 2.35 + .28 * noise(i, 7)
        b.tube([(.17 * math.cos(a), 1.34, 1 + .17 * math.sin(a)), ((r + .12) * math.cos(a), 1.75, 1 + (r + .12) * math.sin(a)), (q * math.cos(a), l, 1 + q * math.sin(a))], [.020, .018, .006], ("straw", "tan", "wood")[i % 3], W, 5, level=0)
    for y, c in ((1.14, "red_dark"), (1.24, "gold"), (1.34, "red_dark")): b.turned([(.12, -.04), (.205, -.035), (.215, 0), (.205, .035), (.12, .04)], c, 20, (0, y, 1.0), AY)
    for i, y in enumerate((-1.0, -.18, .62)):
        z = 1.05 if i else 1.08
        extrude(b, [(y - .30, z + .03), (y - .26, z + .13), (y - .05, z + .07), (y + .18, z + .09), (y + .30, z + .20), (y + .33, z + .17), (y + .26, z), (y - .24, z - .02)], -.17, .17, ("maroon", "teal", "navy")[i], .035)
        for s in (1, -1):
            _bar(b, (s * .15, y - .05, z), (s * .30, y - .10, .56), .012, "leather", 5); b.tube([(s * .30 + .07, y - .10, .42), (s * .30 + .06, y - .10, .54), (s * .30, y - .10, .58), (s * .30 - .06, y - .10, .54), (s * .30 - .07, y - .10, .42), (s * .30 + .07, y - .10, .42)], .012, "brass", W, 6, level=0)
            b.ball((s * .172, y - .02, z + .04), .014, "gold", W, 7, 5)
    # a lantern on the tip, handlebars and a learner's plate
    b.tube([(0, -2.28, 1.34), (0, -2.42, 1.30), (0, -2.42, 1.20)], .010, "ink", W, 5, level=0); b.turned([(.02, .30), (.09, .25), (.10, .23), (.07, .22)], "brass", 12, (0, -2.42, .90)); b.turned([(.062, .03), (.066, .06), (.062, .22)], GLOW, 12, (0, -2.42, .90)); b.turned([(.03, 0), (.09, .01), (.09, .035), (.05, .04)], "brass", 12, (0, -2.42, .90))
    for i in range(4): a = math.pi / 4 + i * math.pi / 2; _bar(b, (.080 * math.cos(a), -2.42 + .080 * math.sin(a), .93), (.080 * math.cos(a), -2.42 + .080 * math.sin(a), 1.14), .008, "brass", 4)
    b.tube([(-.34, -1.42, 1.34), (-.24, -1.62, 1.30), (0, -1.68, 1.14), (.24, -1.62, 1.30), (.34, -1.42, 1.34)], .020, "brass", W, 8, level=0)
    for s in (1, -1): b.tube([(s * .30, -1.50, 1.325), (s * .36, -1.38, 1.345)], .030, "leather", W, 8, level=0)
    _bar(b, (0, 2.0, 1.35), (0, 2.12, 1.86), .012, "steel", 5); b.block((0, 2.10, 1.74), (.34, .02, .34), "white", .006); b.text("L", .30, "red", back(2.119, 0, 1.74), 1)


def wiz_candles(b, light=False):
    """Nine candles that float in the air by themselves, in a cloud 2.6 m wide and 1.5 m tall."""
    for i in range(9):
        a, r = i * 2.4, .28 + .118 * i; x, y, z, h, t = r * math.cos(a), r * math.sin(a), 1.05 * noise(i, 3), .20 + .16 * noise(i, 8), .034 + .012 * noise(i, 1)
        n = 6 if light else 10
        b.turned([(.006, z - .03), (t * .8, z), (t, z + .02), (t, z + h), (t * .7, z + h + .006), (.008, z + h - .004)], "cream", n, (x, y, 0))
        if not light:
            for k in range(3): u = a + k * 2.1; b.ball((x + t * .95 * math.cos(u), y + t * .95 * math.sin(u), z + h - .02 - .03 * k), (.010, .010, .030), "white", W, 6, 5)
            _bar(b, (x, y, z + h - .01), (x, y, z + h + .025), .004, "ink", 4)
        b.turned([(.003, 0), (.017, .022), (.019, .036), (.010, .066), (.002, .092)], GLOW, 6 if light else 9, (x, y, z + h + .018))


def wiz_cauldron(b, light=False):
    """An iron cauldron on a fire, 1.4 m wide and 1.3 m tall, with something green that looks back."""
    n = 16 if light else 30
    b.turned([(.04, .30), (.30, .31), (.54, .44), (.67, .72), (.63, .96), (.53, 1.08), (.57, 1.13), (.62, 1.15), (.62, 1.21), (.54, 1.21), (.50, 1.12), (.02, 1.115)], lambda i, j: "leaf" if i == 10 else "charcoal" if i in (6, 7, 8) else "ink", n)
    for k in range(3): a = k * 2.094 + .5; b.tube([(.42 * math.cos(a), .42 * math.sin(a), .50), (.60 * math.cos(a), .60 * math.sin(a), .25), (.62 * math.cos(a), .62 * math.sin(a), 0)], [.07, .055, .065], "ink", W, 8, level=0)
    for i in range(4 if light else 11): a = i * 2.4; r = .10 + .034 * i; q = .045 + .05 * noise(i, 4); b.ball((r * math.cos(a), r * math.sin(a), 1.12 + q * .3), q, GLOW if i % 5 == 1 else "grass" if i % 2 else "leaf", W, 9, 6)
    for i in range(5): a = i * 1.257; b.tube([(.06 * math.cos(a), .06 * math.sin(a), .10), (.42 * math.cos(a), .42 * math.sin(a), .045)], .045, "brown" if i % 2 else "leather", W, 7, level=0)
    for i in range(6): a = i * 1.047 + .3; b.turned([(.01, .06), (.05, .10), (.055, .15), (.025, .24), (.004, .31)], GLOW if i % 2 else "orange", 7, (.15 * math.cos(a), .15 * math.sin(a), 0))
    if light: return
    for s in (1, -1): ring(b, .11, .020, "charcoal", (s * .70, 0, .84), AY, 16, 6)
    b.tube([(.10, .12, 1.05), (.34, .30, 1.62), (.36, .32, 1.72)], .022, "wood", W, 7, level=0)
    for s in (1, -1): b.ball((s * .15 - .05, -.16, 1.17), .070, "white", W, 12, 8); b.ball((s * .15 - .05, -.215, 1.20), .034, "ink", W, 9, 6)        # whatever it is, it is awake
    v = len(b.verts); b.turned([(.0, 0), (.16, .002), (.16, .014)], "cream", 16, (0, 0, 0), _rx(90)); b.text("TUE", .12, "red_dark", front(-.022), 1); _shift(b, v, Matrix.Translation((0, -.662, .82)) @ _rx(-9))


def wiz_workbench(b):
    """A potions table, 2.2 m wide. Top at 0.90; the glassware stands at the back, the front edge is free."""
    b.block((0, 0, .86), (2.2, .96, .08), "wood_dark", .02); b.block((0, 0, .74), (2.0, .78, .14), "wood", .02); b.block((0, .06, .26), (1.96, .64, .05), "wood", .012)
    for sx in (1, -1):
        for sy in (1, -1): b.turned([(.045, 0), (.06, .04), (.045, .12), (.06, .30), (.05, .50), (.065, .68), (.03, .70)], "wood_dark", 10, (sx * .94, sy * .36, 0))
    b.block((.36, -.398, .74), (.50, .02, .10), "wood_dark", .005); b.ball((.36, -.42, .74), .018, "brass", W, 8, 6)
    for i, (x, r, c) in enumerate(((-.86, .13, "teal"), (-.52, .10, "maroon"), (.78, .14, "leaf"))):
        b.turned([(.02, 0), (r * .5, .004), (r * .95, r * .55), (r, r * .95), (r * .75, r * 1.6), (.030, r * 2.0), (.028, r * 2.9), (.040, r * 2.95), (.020, r * 2.9)], c, 18, (x, .24, .90)); b.turned([(.015, 0), (.024, .008), (.020, .05)], "tan", 8, (x, .24, .90 + r * 2.92))
    # the still: a flask over a flame, a coil and a bottle that catches it
    for a in (0, 2.09, 4.19): _bar(b, (.02 + .13 * math.cos(a), .24 + .13 * math.sin(a), .90), (.02 + .09 * math.cos(a), .24 + .09 * math.sin(a), 1.12), .010, "ink", 4)
    b.turned([(.02, .90), (.045, .905), (.04, .96), (.012, .985)], "brass", 10, (.02, .24, 0)); b.turned([(.004, .985), (.018, 1.01), (.003, 1.07)], GLOW, 7, (.02, .24, 0)); b.turned([(.02, 1.13), (.10, 1.17), (.14, 1.26), (.11, 1.35), (.034, 1.42), (.030, 1.50), (.01, 1.51)], "orange", 18, (.02, .24, 0))
    b.tube([(.02 + .0, .24, 1.49)] + [(.30 + .055 * math.cos(t), .24 + .055 * math.sin(t), 1.55 - .032 * t) for t in [k * .7 for k in range(20)]] + [(.40, .24, 1.10)], .013, "brass", W, 6, level=0); b.turned([(.02, .90), (.07, .905), (.07, 1.03), (.03, 1.08), (.03, 1.13), (.01, 1.13)], "iris_blue", 14, (.42, .24, 0))
    for i, (w, c) in enumerate(((.30, "red_dark"), (.27, "navy"), (.24, "mustard"))): b.block((-.22, .27, .928 + i * .056), (w, .22, .052), c, .008, _rz(6 - i * 9))
    for i, (x, c) in enumerate(((-.7, "leaf_dark"), (-.4, "mustard"), (-.1, "red"), (.2, "teal"), (.5, "cream"))): b.turned([(.02, 0), (.10, .004), (.11, .04), (.11, .20), (.085, .24), (.085, .27), (.095, .275), (.095, .31), (.02, .315)], lambda i, j, c=c: "tan" if i > 5 else c, 14, (x, .10, .285))


def wiz_bookcase(b, light=False):
    """A crooked bookcase, 2.3 m wide and 3.9 m tall. Every storey was built by somebody else. An owl lives on top."""
    n = 0
    for t, (x, w, a, h) in enumerate(((0, 2.24, 0, .92), (.07, 2.06, 2.5, .88), (-.06, 1.94, -3.5, .84), (.10, 1.72, 4.5, .78))):
        v = len(b.verts); d = .52 - .03 * t; c = ("wood_dark", "brown")[t % 2]
        b.plain((0, d / 2 - .03, h / 2), (w - .04, .04, h), "leather"); b.block((0, 0, .035), (w + .06, d + .04, .07), c, .015); b.block((0, 0, h - .012), (w + .04, d + .03, .05), c, .012)
        for s in (1, -1): b.block((s * (w / 2 - .035), 0, h / 2), (.07, d, h - .04), c, .012)
        for row, z in enumerate((.07, h / 2 + .03)):
            if row: b.plain((0, 0, z - .015), (w - .12, d - .06, .03), c)
            p = -w / 2 + .09
            while p < w / 2 - .16:
                n += 1; q = .05 + .045 * noise(n, 1); hh = (h / 2 - .10) * (.72 + .26 * noise(n, 2)); k = ("red_dark", "navy", "leaf_dark", "mustard", "teal", "maroon", "cream", "denim", "olive")[int(noise(n, 3) * 9)]
                if light: q = .20
                if noise(n, 5) < .10: p += .14; continue
                if noise(n, 6) < .12 and not light: b.block((p + .10, -.02, z + hh / 2 - .02), (q, .30, hh), k, .006, _ry(16)); p += .22; continue
                b.plain((p + q / 2, -.02 - .05 * noise(n, 4), z + hh / 2), (q - .006, .32, hh), k)
                if not light and q > .07: b.plain((p + q / 2, -.02 - .05 * noise(n, 4) - .161, z + hh * .72), (q - .02, .012, .02), "gold")
                p += q
        _shift(b, v, Matrix.Translation((x, 0, (0, .90, 1.76, 2.58)[t])) @ _ry(a))
    if light: return
    b.turned([(.02, 0), (.13, .01), (.13, .03), (.04, .05), (.045, .20), (.02, .205)], "cream", 12, (-.52, -.05, 3.44)); b.turned([(.003, .21), (.018, .24), (.003, .30)], GLOW, 7, (-.52, -.05, 3.44))
    b.turned([(.02, 0), (.13, .02), (.17, .16), (.16, .30), (.13, .38), (.145, .46), (.11, .55), (.02, .58)], lambda i, j: "tan" if j in (9, 10, 11, 12, 13) and i < 3 else "brown", 16, (.42, 0, 3.35))
    for s in (1, -1):
        b.turned([(.0, .0), (.060, .002), (.060, .012)], "cream", 14, (.42 + s * .058, -.125, 3.79), _rx(90)); b.turned([(.0, .0), (.030, .002), (.030, .010)], "ink", 10, (.42 + s * .055, -.139, 3.79), _rx(90)); b.turned([(.032, 0), (.002, .10)], "brown", 6, (.42 + s * .085, -.02, 3.88), _ry(s * 14)); b.ball((.42 + s * .165, .02, 3.58), (.04, .11, .16), "leather", W, 9, 7)
    b.turned([(.022, 0), (.002, .06)], "orange", 6, (.42, -.135, 3.765), _rx(110))


def _chess(b, white):
    c, t = ("cream", "gold") if white else ("charcoal", "red_dark")
    b.turned([(.04, 0), (.64, 0), (.68, .03), (.68, .15), (.62, .19), (.60, .22), (.60, .26), (.52, .32), (.40, .40), (.05, .42)], lambda i, j: t if i in (4, 5) else c, 30); return c, t


def wiz_pawn(b, white=True):
    """A chess pawn as tall as a child: 1.75 m."""
    c, t = _chess(b, white); b.turned([(.05, .40), (.38, .41), (.30, .56), (.22, .80), (.20, 1.02), (.26, 1.07), (.34, 1.10), (.34, 1.15), (.22, 1.19), (.05, 1.20)], lambda i, j: t if i in (5, 6, 7) else c, 26); b.ball((0, 0, 1.44), .31, c, W, 24 if white else 26, 15)        # not the same mesh twice: the picture of the second one showed the first


def wiz_rook(b, white=True):
    """A chess rook, 2.05 m."""
    c, t = _chess(b, white); b.turned([(.05, .40), (.42, .41), (.36, .60), (.33, 1.10), (.36, 1.36), (.44, 1.44), (.47, 1.48), (.47, 1.56), (.50, 1.60), (.52, 1.80), (.40, 1.80), (.40, 1.72), (.04, 1.70)], lambda i, j: t if i in (5, 6) else "ink" if i == 11 else c, 28)
    for i in range(6): a = i * math.pi / 3; b.block((.46 * math.cos(a), .46 * math.sin(a), 1.90), (.13, .30, .28), c, .03, Matrix.Rotation(a, 4, "Z"))
    for a in (0, 120, 240): v = len(b.verts); b.block((0, -.36, 1.05), (.13, .06, .34), "ink", .02); _shift(b, v, _rz(a))


def wiz_king(b, white=True):
    """The chess king, 2.75 m, with a donut where others have a cross."""
    c, t = _chess(b, white); b.turned([(.05, .40), (.44, .41), (.34, .66), (.27, 1.10), (.26, 1.46), (.32, 1.52), (.42, 1.56), (.42, 1.62), (.30, 1.66), (.30, 1.70), (.38, 1.90), (.44, 2.10), (.40, 2.16), (.28, 2.24), (.10, 2.30), (.02, 2.31)], lambda i, j: t if i in (5, 6, 7, 11) else c, 28)
    for i in range(8): a = i * math.pi / 4; b.ball((.43 * math.cos(a), .43 * math.sin(a), 2.17), .055, t, W, 9, 6)
    ring(b, .145, .068, "tan", (0, 0, 2.50), _rx(90), 24, 10); ring(b, .145, .060, "lip1", (0, -.022, 2.50), _rx(90), 24, 10)
    for i in range(9): a = i * .7; b.block((.145 * math.cos(a), -.082, 2.50 + .145 * math.sin(a)), (.014, .012, .036), ("red", "teal", "mustard")[i % 3], .003, _ry(i * 50))


def wiz_knight(b, white=True):
    """The chess knight, 2.2 m, looking towards -Y."""
    c, t = _chess(b, white); b.turned([(.05, .40), (.42, .41), (.38, .50), (.44, .56), (.44, .62), (.34, .66), (.05, .67)], lambda i, j: t if i in (2, 3) else c, 26)
    head = _smooth([(-.10, .62), (.34, .62), (.40, 1.00), (.38, 1.45), (.22, 1.86), (.02, 2.06), (-.14, 1.98), (-.46, 1.66), (-.66, 1.46), (-.60, 1.28), (-.42, 1.28), (-.22, 1.38), (-.10, 1.30), (-.24, 1.02)], 5)
    extrude(b, head, -.19, .19, c, .07)
    for s in (1, -1):
        b.ball((s * .185, -.24, 1.74), (.030, .055, .055), "ink", W, 10, 7); b.ball((s * .17, -.57, 1.44), (.03, .04, .035), "ink", W, 8, 6); b.turned([(.075, 0), (.05, .12), (.004, .26)], c, 8, (s * .10, .02, 1.96), _ry(s * 10)); _bar(b, (s * .175, -.62, 1.34), (s * .185, -.40, 1.36), .012, "ink", 5)
        b.tube([(s * .20, -.44, 1.60), (s * .205, -.40, 1.33)], .018, t, W, 6, level=0); b.tube([(s * .20, -.43, 1.50), (s * .21, .0, 1.42), (s * .20, .30, 1.30)], .018, t, W, 6, level=0)
    for i in range(7): u = i / 6; b.block((0, .16 + .27 * math.sin(u * 1.9) , 1.96 - u * 1.08), (.15, .16, .22), t, .05, _rx(-38 + u * 60))


def wiz_plant(b, light=False):
    """A snapping plant, 2.2 m tall, in a pot with teeth marks. Do not pat."""
    n = 14 if light else 24
    b.turned([(.04, 0), (.34, .01), (.44, .46), (.50, .48), (.50, .60), (.42, .60), (.40, .52), (.03, .54)], lambda i, j: "soil" if i == 6 else "orange", n)
    def head(p, s, turn, tilt):
        v = len(b.verts); m = 8 if light else 18
        b.ball((0, .02, .17), (.30, .44, .17), "leaf", W, m, 9, _rx(-20)); b.ball((0, .02, -.13), (.27, .42, .13), "leaf", W, m, 9, _rx(14)); b.ball((0, .06, .02), (.23, .34, .13), "red", W, m, 7); b.ball((0, -.22, -.04), (.09, .26, .035), "lip1", W, 10, 6, _rx(8))
        for i in range(9):
            a = math.radians(-170 + i * 20)
            for up in (1, -1):
                x, y = .27 * math.cos(a), .02 + .40 * math.sin(a); b.turned([(.030, 0), (.002, .10 if up > 0 else .085)], "white", 5, (x, y, (.10 + (-y) * .36) if up > 0 else (-.10 + y * .22)), _rx(180) if up > 0 else None)
        for i in range(5): b.ball((.15 * math.cos(i * 1.3), .10 * math.sin(i * 2.1), .325 - .03 * (i % 2)), (.045, .045, .02), "leaf_dark", W, 7, 5)
        _shift(b, v, Matrix.Translation(p) @ _rz(turn) @ _rx(tilt) @ Matrix.Scale(s, 4))
    b.tube([(0, 0, .50), (.10, .10, .90), (.02, .16, 1.35), (-.02, .02, 1.72)], [.075, .062, .055, .06], "leaf_dark", W, 9, level=0); head((-.02, -.12, 1.78), 1.12, 0, -4)
    b.tube([(-.08, .05, .50), (-.36, .05, .82), (-.52, -.04, 1.12)], [.045, .038, .035], "leaf_dark", W, 7, level=0); head((-.55, -.10, 1.18), .60, -28, 8)
    b.tube([(.08, .05, .50), (.40, .02, .74), (.56, -.02, .96)], [.045, .038, .035], "leaf_dark", W, 7, level=0); head((.59, -.07, 1.0), .48, 34, 4)
    for i in range(7):
        a = i * .9 + .3; l = .55 + .22 * noise(i, 2); c, s = math.cos(a), math.sin(a)
        for o, up, k in ((0, 1, "leaf_dark" if i % 2 else "grass"), (-.012, -1, "leaf_dark")):
            b.sheet([[(((.10 + l * u) * c - w * q * s, (.10 + l * u) * s + w * q * c, .56 + o + .34 * math.sin(u * 2.6) + .03 * abs(q)), (0, 0, up)) for q in (-1, 0, 1)] for u, w in ((0, .03), (.3, .10), (.6, .11), (.85, .06), (1, .008))], k)


def wiz_orrery(b):
    """Brass planets round a glowing sun, 3.4 m across and 2.7 m tall. Made to be turned slowly."""
    b.turned([(.04, 0), (.62, 0), (.66, .04), (.66, .12), (.52, .18), (.30, .24), (.12, .34), (.09, .60), (.15, .72), (.15, .80), (.07, .90), (.06, 1.55), (.02, 1.56)], lambda i, j: "wood_dark" if i < 5 else "brass", 28)
    b.ball((0, 0, 1.86), .30, GLOW, W, 22, 14)
    for i in range(10): a = i * .628; b.turned([(.05, 0), (.002, .20)], "gold", 5, (.28 * math.cos(a), .28 * math.sin(a), 1.86), Matrix.Rotation(a, 4, "Z") @ _ry(90))
    for r, z, a, q, c, k in ((.62, 1.05, 20, .085, "mustard", 0), (.92, 1.16, 150, .125, "teal", 0), (1.20, 1.28, 262, .105, "red", 0), (1.52, 1.42, 75, .19, "orange", 1), (1.46, .94, 200, .15, "iris_blue", 2)):
        t = math.radians(a); c0, s0 = math.cos(t), math.sin(t); b.turned([(.05, -.03), (.10, -.025), (.10, .025), (.05, .03)], "brass", 14, (0, 0, z)); b.tube([(0, 0, z), (r * .9 * c0, r * .9 * s0, z), (r * c0, r * s0, z + .10), (r * c0, r * s0, 1.86)], .016, "brass", W, 6, level=0); b.ball((r * c0, r * s0, 1.86), q, c, W, 18, 11)
        if k == 1: ring(b, q * 1.65, .024, "cream", (r * c0, r * s0, 1.86), _rx(24), 26, 6, .35)
        if k == 2: b.ball((r * c0 + .22, r * s0, 1.98), .04, "white", W, 10, 7)
    ring(b, 1.70, .022, "brass", (0, 0, 1.86), _rx(9), 44, 6); ring(b, 1.70, .022, "gold", (0, 0, 1.86), _rx(-28) @ _rz(40), 44, 6)


def wiz_portrait(b, k=0):
    """A framed portrait, 1.3 m wide and 1.75 m tall, for a wall at y = 0. Its eyes follow everybody."""
    robe, hat, beard, words = (("navy", "maroon", "white", "PROF. PORKPIE"), ("maroon", "leaf_dark", "hair_ginger", "MADAM MUFFIN"), ("leaf_dark", "navy", "hair_grey", "SIR LOIN"))[k]
    b.block((0, -.045, 0), (1.32, .09, 1.76), "gold", .03); b.block((0, -.075, 0), (1.14, .07, 1.58), "brass", .02); b.plain((0, -.112, 0), (1.02, .02, 1.46), "olive" if k == 0 else "brown" if k == 1 else "denim")
    f = lambda o: front(-.122 - o)
    b.shape([(-.46, -.73), (.46, -.73), (.40, -.38), (.20, -.18), (-.20, -.18), (-.40, -.38)], robe, f(.008)); b.shape([(-.10, -.73), (.10, -.73), (.06, -.2), (-.06, -.2)], "gold", f(.016)); b.shape(circle(.20, 22, 0, .06, .25), "skin1", f(.024))
    if k != 1: b.shape(_smooth([(-.21, .02), (-.10, -.06), (0, -.03), (.10, -.06), (.21, .02), (.17, -.28), (.05, -.50), (0, -.56), (-.05, -.50), (-.17, -.28)], 4), beard, f(.032))
    else: [b.shape(circle(.10, 14, s * .22, y), beard, f(.032)) for s in (1, -1) for y in (.10, -.05)]
    b.shape(_smooth([(-.36, .20), (0, .13), (.36, .20), (.20, .28), (.10, .50), (.16, .66), (-.04, .56), (-.18, .28)], 4), hat, f(.040)); b.shape(burst(.07, 5, .45), "gold", lambda x, y, o=0: f(.048)(x + .02, y + .36, o))
    for s in (1, -1): b.shape(circle(.055, 14, s * .085, .075), "white", f(.048)); b.shape(circle(.026, 12, s * .085 + .012, .070), "ink", f(.056)); b.shape([(s * .085 - .06, .135 + s * .012), (s * .085 + .06, .135 - s * .012), (s * .085 + .06, .155 - s * .012), (s * .085 - .06, .155 + s * .012)], beard if k == 0 else "ink", f(.056))
    b.shape(circle(.035, 10, 0, .0), "skin2", f(.048)); b.shape([(-.06, -.115), (.06, -.100), (.05, -.085), (-.05, -.10)], "mouth", f(.056))
    b.block((0, -.115, -.795), (.62, .05, .13), "cream", .01); b.text(words, .075, "ink", front(-.150, 0, -.795), 1)


def wiz_hat(b):
    """The Talking Hat on its stool, 2.1 m tall. It decides who gets seconds."""
    legs(b, .24, .24, .62, .035); b.block((0, 0, .66), (.66, .66, .08), "wood", .03); b.block((0, 0, .72), (.60, .60, .07), "maroon", .03); _bar(b, (-.22, -.22, .24), (.22, -.22, .24), .018, "wood", 6); _bar(b, (-.22, .22, .24), (.22, .22, .24), .018, "wood", 6)
    n = 26
    b.rings([[((r * (1 + .10 * math.sin(3 * a + i))) * math.cos(a) + ox, (r * (1 + .06 * math.sin(2 * a))) * math.sin(a) + oy, z + .035 * w * math.sin(2 * a + 1)) for a in [2 * math.pi * k / n for k in range(n)]] for i, (r, z, ox, oy, w) in enumerate(((.05, .775, 0, 0, 0), (.62, .80, 0, 0, 1), (.66, .83, 0, 0, 1), (.62, .86, 0, 0, 1), (.36, .88, 0, 0, .3), (.35, 1.02, 0, 0, 0), (.31, 1.26, .01, .01, 0), (.27, 1.34, .02, .02, 0), (.25, 1.55, .05, .05, 0), (.18, 1.72, .11, .11, 0), (.12, 1.88, .22, .16, 0), (.07, 1.98, .36, .18, 0), (.03, 2.0, .47, .16, 0), (.008, 1.96, .53, .13, 0)))], "brown", W, level=0)
    b.rings([[((r) * math.cos(a), (r) * math.sin(a), z) for a in [2 * math.pi * k / n for k in range(n)]] for r, z in ((.30, .90), (.375, .91), (.372, 1.0), (.30, 1.01))], "red_dark", W, level=0); b.block((0, -.375, .955), (.14, .03, .13), "gold", .012); b.block((0, -.393, .955), (.08, .012, .07), "red_dark", .003)
    b.tube([(-.20, -.285, 1.13), (-.10, -.335, 1.08), (0, -.345, 1.09), (.10, -.335, 1.08), (.20, -.285, 1.14)], [.012, .030, .034, .030, .012], "ink", W, 8, level=0)
    for s in (1, -1): b.tube([(s * .04, -.305, 1.29), (s * .11, -.285, 1.33), (s * .19, -.225, 1.31)], [.012, .030, .010], "ink", W, 7, level=0); b.tube([(s * .03, -.315, 1.36), (s * .11, -.290, 1.42), (s * .20, -.215, 1.38)], [.016, .030, .014], "brown", W, 7, level=0); b.ball((s * .11, -.300, 1.325), .014, GLOW, W, 7, 5)
    b.block((-.17, -.245, 1.52), (.16, .02, .15), "tan", .006, _rz(-32)); b.block((.22, -.18, 1.20), (.02, .12, .13), "olive", .006, _rz(-40))


def wiz_books(b):
    """Eleven books that have learnt to fly, in a ring 7 m wide. Made to be turned."""
    for i in range(11):
        a = i * 360 / 11 + 14 * noise(i, 1); r = 2.7 + .8 * noise(i, 2); z = 1.7 * noise(i, 3); s = .85 + .5 * noise(i, 4); c = ("red_dark", "navy", "teal", "mustard", "maroon", "leaf_dark")[i % 6]; f = 18 + 30 * noise(i, 5); v = len(b.verts)
        for q in (1, -1): w = len(b.verts); b.plain((q * .135, 0, .010), (.26, .36, .014), c); b.block((q * .125, 0, .034), (.23, .32, .034), "white", .010); [b.plain((q * .13, -.11 + k * .055, .0545), (.16, .012, .004), "grey") for k in range(5)]; _shift(b, w, _ry(-q * f))
        _shift(b, v, _rz(a) @ Matrix.Translation((r, 0, z)) @ _rx(12 - 24 * noise(i, 6)) @ Matrix.Scale(s, 4))


for _n, _f in (("wiz_broom", wiz_broom), ("wiz_workbench", wiz_workbench), ("wiz_orrery", wiz_orrery), ("wiz_hat", wiz_hat), ("wiz_books", wiz_books)): PROPS[_n] = (_f, ())
for _n, _f in (("wiz_candles", wiz_candles), ("wiz_cauldron", wiz_cauldron), ("wiz_bookcase", wiz_bookcase), ("wiz_plant", wiz_plant)): PROPS[_n] = (_f, (1, 1))
for _n, _f in (("pawn", wiz_pawn), ("rook", wiz_rook), ("king", wiz_king), ("knight", wiz_knight)):
    PROPS["wiz_%s_white" % _n] = (lambda b, f=_f: f(b, True), ()); PROPS["wiz_%s_black" % _n] = (lambda b, f=_f: f(b, False), ())
for _k in range(3): PROPS["wiz_portrait_%d" % (_k + 1)] = (lambda b, k=_k: wiz_portrait(b, k), ())
PROPS["sign_academy"] = (lambda b: shop_sign(b, "CRUMBLEDORE ACADEMY", "navy", "gold", 7.0), ())


# ------------------------------------------------------------------ the airship
def _hull_radius(y): return 12.0 * max(0.0, 1 - abs(y / 43.0) ** 2.7) ** .55


def air_envelope(b):
    """The gas bag of the airship: 86 m along Y, nose at -Y, 24 m thick, its middle at z = 0. Cream with red pleats, like a dumpling."""
    n = 40; ys = [-42.9, -42.5, -41.6, -40, -37.5, -34, -29, -23, -16, -8, 0, 8, 16, 23, 29, 34, 37.5, 40, 41.6, 42.5, 42.9]
    _loft(b, [(y, 0, max(.15, _hull_radius(y)), max(.15, _hull_radius(y))) for y in ys], lambda i, j: "red_dark" if i < 3 or i > 17 else "mustard" if j % 10 == 4 else "red" if (j + 1) % 10 in (4, 6) else "cream", n)
    for y in (-37.5, -29, -16, 0, 16, 29, 37.5): ring(b, _hull_radius(y) + .02, .16, "tan" if y else "gold", (0, y, 0), _rx(90), 40, 5)
    b.turned([(.2, 0), (1.3, .2), (1.4, .7), (.9, 1.3), (.3, 1.6), (.05, 2.1)], "gold", 20, (0, -42.4, 0), _rx(90))
    for a in (0, 90, 180, 270):        # four tail fins
        v = len(b.verts); o = [(26.5, 9.2), (31, 15.2), (35, 17.2), (40.5, 17.6), (42.5, 15.8), (42.2, 9.0), (41.0, 3.5), (36, 5.5)]
        b.rings([[(x, cy + (y - cy) * k, cz + (z - cz) * k) for y, z in o] for x, k in ((-.34, .94), (-.20, 1), (.20, 1), (.34, .94)) for cy, cz in ((37, 11),)], "red", W, level=0)
        b.rings([[(x, y, z) for y, z in ((38.2, 10.2), (40.9, 10.2), (40.7, 15.9), (38.6, 15.9))] for x in (-.39, .39)], "cream", W, level=0); _bar(b, (0, 41.9, 9.4), (0, 42.6, 16.0), .20, "gold", 6); _shift(b, v, _ry(a))
    for s in (1, -1):
        def on(u, w, o=0, s=s):
            a = (w - 1.5) / 11.8; r = _hull_radius(u * 1.0) + .10 + o; return (s * r * math.cos(a), s * u, r * math.sin(a))
        b.text("THE FLYING DUMPLING", 4.0, "navy", on, 1)
    for x in (-3.2, 3.2): b.tube([(x, y, -math.sqrt(max(0, _hull_radius(y) ** 2 - x * x)) - .12) for y in range(-33, 34, 3)], .22, "wood_dark", W, 6, level=0)


def air_biplane(b):
    """The captain's biplane, nose at -Y, 5.2 m long, 6.4 m wide, with a hook on top to hang from the airship."""
    _loft(b, [(-2.02, .95, .30, .30), (-1.95, .95, .46, .46), (-1.55, .95, .52, .52), (-1.1, .96, .50, .52), (-.4, .98, .46, .50), (.6, 1.0, .40, .44), (1.6, 1.08, .24, .30), (2.5, 1.16, .10, .18), (2.75, 1.18, .05, .12)], lambda i, j: "cream" if i in (0, 1) else "gold" if i == 2 else "red", 24, 2.3)
    b.turned([(.05, 0), (.26, 0), (.26, .04), (.04, .05)], "ink", 18, (0, -2.03, .95), _rx(90)); b.turned([(.04, 0), (.17, .02), (.15, .14), (.03, .26)], "gold", 16, (0, -2.05, .95), _rx(90))
    for i in range(7): a = i * .897; b.turned([(.03, 0), (.085, .01), (.085, .15), (.03, .16)], "steel", 8, (.36 * math.cos(a), -1.80, .95 + .36 * math.sin(a)), _ry(90 - math.degrees(a)))
    for i in range(2): v = len(b.verts); b.block((.52, 0, 0), (.84, .035, .17), "wood", .015); b.plain((.88, 0, 0), (.11, .038, .172), "mustard"); _shift(b, v, Matrix.Translation((0, -2.16, .95)) @ _ry(i * 180 + 35))
    def wing(z, half, y, dy):
        b.rings([[(x, y + dy * k + c, z + h + .06 * abs(x) / half * (1 if z > 1.2 else 1.6)) for c, h in ((-.46 * q, 0), (-.40 * q, .055 * q), (-.1, .085 * q), (.40 * q, .02), (.44 * q, 0), (.1, -.035 * q), (-.40 * q, -.03 * q))] for x, k, q in ((-half, 1, .72), (-half + .16, .8, .95), (-half * .62, .5, 1), (-half * .40, .3, 1), (0, 0, 1), (half * .40, .3, 1), (half * .62, .5, 1), (half - .16, .8, .95), (half, 1, .72))], lambda i, j: "cream" if i in (1, 6) else "red", W, level=0)
    wing(2.02, 3.2, -.85, .10); wing(.62, 2.9, -.62, .10)
    for s in (1, -1):
        for y0, y1 in ((-1.10, -.92), (-.55, -.40)): b.tube([(s * 2.2, y1, .72), (s * 2.35, y0, 2.02)], .028, "wood", W, 6, level=0); b.tube([(s * .34, y1, 1.36), (s * .52, y0, 2.02)], .024, "wood", W, 6, level=0)
        _bar(b, (s * .55, -.75, 2.0), (s * 2.2, -.75, .72), .008, "ink", 4); _bar(b, (s * .50, -.65, .68), (s * 2.32, -.75, 2.02), .008, "ink", 4)
        _pipe(b, [(s * .26, -1.25, .56), (s * .52, -1.30, .28), (s * .62, -1.30, .22)], .030, "charcoal", 7); wheel(b, s * .66, -1.30, .24, .11, "gold", n=18)
        b.rings([[(s * x, y, 1.20 + o) for x, y in ((.02, 2.15), (.75, 2.35), (.92, 2.55), (.88, 2.80), (.02, 2.80))] for o in (-.025, .025)], "cream", W, level=0)
        g = lambda x, z, o=0, s=s: (s * (.478 - .12 * (s * x) - .09 * (abs(z) > .15) + o), .15 + s * x, 1.02 + z); b.text("1", .34, "cream", raise_by(g, .012), 1)
        b.shape(circle(.30, 18), "cream", lambda x, y, o=0, s=s: (s * 2.62 + x, -.80 + y, 2.158 + o))
        b.shape(circle(.13, 14), "red", lambda x, y, o=0, s=s: (s * 2.62 + x, -.80 + y, 2.168 + o))
    b.rings([[(o, y, z) for y, z in ((2.12, 1.24), (2.45, 1.86), (2.72, 1.98), (2.92, 1.80), (2.90, 1.02), (2.70, 1.02))] for o in (-.028, .028)], "red", W, level=0); b.plain((0, 2.80, 1.42), (.062, .07, .64), "cream"); _pipe(b, [(0, 2.55, 1.05), (0, 2.68, .60), (0, 2.74, .50)], .022, "charcoal", 6); b.ball((0, 2.76, .46), .07, "ink", W, 9, 6)
    for y in (-.22, .62):
        ring(b, .27, .045, "leather", (0, y, 1.46), None, 22, 7); b.turned([(.02, 0), (.25, 0), (.25, .02)], "ink", 18, (0, y, 1.445)); b.block((0, y + .20, 1.56), (.34, .08, .30), "brown", .03)
        b.shape([(-.20, 0), (.20, 0), (.14, .20), (-.14, .20)], "glass", lambda x, z, o=0, y=y: (x, y - .30 - z * .4 - o, 1.48 + z)); b.shape([(.20, 0), (-.20, 0), (-.14, .20), (.14, .20)], "glass", lambda x, z, o=0, y=y: (x, y - .295 - z * .4 - o, 1.48 + z))
    for s in (1, -1): _bar(b, (s * .30, -.75, 2.08), (0, -.75, 2.62), .024, "steel", 6)
    b.tube([(0, -.75, 2.60), (0, -.75, 2.78), (0, -.66, 2.92), (0, -.54, 2.90), (0, -.50, 2.80)], .030, "brass", W, 8, level=0)


def air_cloud(b, light=False):
    """A fat white cloud, about 11 m wide. Looks good from all sides, and scaled up."""
    n, m = (9, 6) if light else (15, 9)
    for x, y, z, r, c in ((0, 0, .2, 2.7, "white"), (-2.6, .3, -.3, 2.0, "white"), (2.5, -.2, -.2, 2.15, "white"), (-4.2, -.1, -.8, 1.25, "white"), (4.3, .3, -.75, 1.35, "white"), (-1.2, -1.6, -.6, 1.7, "white"), (1.4, 1.7, -.5, 1.75, "white"), (.9, -.2, 1.5, 1.7, "white"), (-1.3, .4, 1.1, 1.5, "white")): b.ball((x, y, z), (r * 1.12, r, r * .80), c, W, n, m)


def air_engine(b):
    """An engine pod, 3.6 m along Y, nose at -Y, on a strut that reaches down to the deck. The propeller is separate: its hub is at (0, -1.98, 1.85)."""
    _loft(b, [(-1.75, 1.85, .30, .30), (-1.70, 1.85, .62, .62), (-1.45, 1.85, .74, .74), (-.9, 1.85, .78, .78), (.2, 1.85, .74, .74), (1.1, 1.85, .52, .52), (1.7, 1.85, .22, .22), (1.85, 1.85, .06, .06)], lambda i, j: "gold" if i in (0, 1) else "brass" if i == 3 and j % 4 == 0 else "teal", 26)
    b.turned([(.04, 0), (.52, 0), (.52, .03), (.04, .04)], "ink", 22, (0, -1.755, 1.85), _rx(90)); b.turned([(.04, 0), (.20, .02), (.18, .22), (.05, .24)], "steel", 14, (0, -1.74, 1.85), _rx(90))
    for i in range(8): a = i * math.pi / 4 + .39; b.block((.66 * math.cos(a), -1.36, 1.85 + .66 * math.sin(a)), (.34, .30, .20), "steel", .04, _ry(-math.degrees(a))); b.tube([(.80 * math.cos(a), -1.2, 1.85 + .80 * math.sin(a)), (.84 * math.cos(a), -.7, 1.85 + .84 * math.sin(a)), (.80 * math.cos(a), -.1, 1.85 + .80 * math.sin(a))], .045, "brass", W, 7, level=0)
    for y in (-.95, .15): b.turned([(.70, -.05), (.80, -.04), (.80, .04), (.70, .05)], "brass", 26, (0, y, 1.85), AY)
    b.rings([[(w * math.cos(t), y + l * math.sin(t), z) for t in [2 * math.pi * k / 14 for k in range(14)]] for z, w, l, y in ((0, .36, .95, 0), (.12, .20, .72, 0), (.70, .14, .55, 0), (1.2, .18, .70, 0))], lambda i, j: "charcoal" if i == 0 else "red_dark", W, level=0)
    b.block((0, -.42, 2.63), (.10, .80, .16), "gold", .03); b.block((.745, .30, 1.95), (.05, .62, .24), "cream", .012); b.text("HOT SOUP", .13, "red_dark", lambda x, z, o=0: (.777 + o, .30 + x, 1.95 + z), 1)


def air_prop(b):
    """A four-bladed propeller, 3.4 m across, turning about Y; the hub is at the origin."""
    b.turned([(.03, -.16), (.20, -.14), (.22, 0), (.17, .16), (.04, .30)], "gold", 18, (0, 0, 0), _rx(90))
    for i in range(4):
        v = len(b.verts); b.rings([[(x, -t * math.sin(p) + h * math.cos(p), t * math.cos(p) + h * math.sin(p)) for t, h in ((-w, 0), (-w * .5, .03), (w * .5, .03), (w, 0), (w * .5, -.02), (-w * .5, -.02))] for x, w, p in ((.10, .08, .9), (.40, .13, .75), (.95, .19, .52), (1.45, .17, .40), (1.66, .10, .36), (1.70, .03, .36))], lambda k, j: "mustard" if k >= 3 else "wood_dark", W, level=0); _shift(b, v, _ry(i * 90))


def air_boiler(b):
    """The steam engine: 3.4 m along X, 3.1 m tall with its pipes. Runs on soup."""
    b.block((0, .05, .14), (3.3, 1.3, .28), "charcoal", .04)
    b.turned([(.10, -1.42), (.50, -1.40), (.62, -1.30), (.62, 1.0), (.50, 1.12), (.08, 1.14)], "teal", 28, (-.12, .10, 1.10), _ry(90))
    for x in (-1.32, -.62, .10, .82): b.turned([(.58, -.05), (.655, -.045), (.655, .045), (.58, .05)], "brass", 28, (x, .10, 1.10), _ry(90))
    for x in (-1.1, .6): b.block((x, .10, .42), (.24, .95, .34), "ink", .04)
    b.turned([(.04, 0), (.36, 0), (.38, .03), (.38, .10), (.30, .12), (.29, .06), (.03, .05)], lambda i, j: GLOW if i == 5 else "ink", 22, (-.62, -.52, 1.0), _rx(90))
    v = len(b.verts); b.turned([(.04, 0), (.36, 0), (.38, .03), (.38, .06), (.20, .10), (.03, .11)], "charcoal", 20, (0, 0, 0), _rx(90)); b.block((.10, -.13, 0), (.30, .05, .06), "brass", .015); _shift(b, v, Matrix.Translation((-1.04, -.74, 1.0)) @ _rz(-70) @ Matrix.Translation((-.02, 0, 0)))
    for i, x in enumerate((.02, .36, .70)): b.turned([(.03, 0), (.13, .005), (.145, .02), (.145, .05), (.12, .055)], "brass", 18, (x, -.50, 1.28), _rx(90 - 12)); g = lambda u, w, o=0, x=x: (x + u, -.562 - o + w * .21, 1.292 + w); b.shape(circle(.115, 16), "cream", g); t = (.6, 2.2, 1.2)[i]; b.shape([(-.010, 0), (.010, 0), (.09 * math.cos(t) + .005, .09 * math.sin(t)), (.09 * math.cos(t) - .005, .09 * math.sin(t))], "red", raise_by(g, .008))
    _pipe(b, [(-.95, .10, 1.65), (-.95, .10, 2.35), (-.95, .42, 2.60), (-.95, .42, 3.10)], .15, "red_dark", 14, .2); _pipe(b, [(.25, .10, 1.66), (.25, .10, 2.10), (1.35, .10, 2.10), (1.35, .10, .60)], .085, "brass", 12, .16); b.turned([(.04, 0), (.22, .02), (.24, .10), (.12, .22), (.10, .34), (.02, .36)], "brass", 16, (.62, .10, 1.66)); ring(b, .13, .020, "red", (.62, .10, 2.02), None, 16, 6)
    # flywheel and piston on the right
    ring(b, .57, .065, "red", (1.38, -.30, .90), _ry(90), 30, 8); b.turned([(.04, -.12), (.10, -.11), (.10, .11), (.04, .12)], "charcoal", 12, (1.38, -.30, .90), _ry(90))
    for i in range(3): a = i * math.pi / 3 + .3; _bar(b, (1.38, -.30 + .55 * math.cos(a), .90 + .55 * math.sin(a)), (1.38, -.30 - .55 * math.cos(a), .90 - .55 * math.sin(a)), .030, "red", 6)
    _bar(b, (1.50, -.30, 1.22), (1.50, .28, 1.60), .032, "steel", 7); b.turned([(.04, 0), (.12, 0), (.12, .50), (.04, .52)], "steel", 14, (1.50, .32, 1.36)); b.block((-.30, -.605, .14), (1.0, .03, .19), "cream", .008); b.text("NO SLURPING", .13, "ink", front(-.628, -.30, .14), 1)
    b.block((-1.42, -.50, .42), (.40, .34, .30), "wood", .02); [blob(b, (-1.42 + .10 * math.cos(i * 2.4), -.50 + .09 * math.sin(i * 2.4), .60 + .03 * i), .085, ("orange", "leaf", "tan")[i % 3], i, .2, 8, 5) for i in range(5)]


def air_helm(b):
    """The bridge: a big spoked wheel, a compass and the telegraph, 2.6 m wide. The pilot stands at -Y."""
    b.block((0, .10, .06), (2.6, 1.0, .12), "wood_dark", .03); b.block((0, .22, .52), (.46, .40, .86), "wood", .05); b.turned([(.05, -.30), (.09, -.28), (.09, .30), (.05, .32)], "brass", 14, (0, .06, 1.12), _rx(90))
    ring(b, .62, .040, "wood_dark", (0, -.22, 1.12), _rx(90), 34, 8); ring(b, .62, .016, "gold", (0, -.263, 1.12), _rx(90), 34, 6); b.turned([(.03, 0), (.14, .01), (.13, .07), (.04, .10)], "gold", 16, (0, -.20, 1.12), _rx(90))
    for i in range(8): a = i * math.pi / 4; c, s = math.cos(a), math.sin(a); b.tube([(.10 * c, -.22, 1.12 + .10 * s), (.62 * c, -.22, 1.12 + .62 * s), (.70 * c, -.22, 1.12 + .70 * s), (.86 * c, -.22, 1.12 + .86 * s)], [.022, .026, .018, .030], "wood", W, 7, level=0)
    b.turned([(.03, .10), (.17, .11), (.12, .18), (.09, .30), (.09, .96), (.20, 1.04), (.22, 1.10), (.22, 1.18), (.18, 1.20), (.17, 1.14), (.02, 1.14)], lambda i, j: "cream" if i == 9 else "brass", 20, (-.95, .12, 0)); b.shape([(-.02, -.12), (.02, -.12), (0, .13)], "red", top(1.150, -.95, .12, .5))
    b.turned([(.03, .10), (.17, .11), (.10, .18), (.07, .30), (.07, .84), (.03, .86)], "brass", 16, (.95, .12, 0)); b.turned([(.04, -.10), (.27, -.09), (.27, .09), (.04, .10)], "brass", 26, (.95, .12, 1.08), _rx(90)); f = front(.018, .95, 1.08); b.shape(circle(.24, 24), "cream", f)
    for i, c in enumerate(("leaf", "mustard", "orange", "red")): t0, t1 = math.pi * (1 - i / 4), math.pi * (1 - (i + 1) / 4); b.shape([(.10 * math.cos(t1), .10 * math.sin(t1)), (.21 * math.cos(t1), .21 * math.sin(t1)), (.21 * math.cos((t0 + t1) / 2), .21 * math.sin((t0 + t1) / 2)), (.21 * math.cos(t0), .21 * math.sin(t0)), (.10 * math.cos(t0), .10 * math.sin(t0))], c, raise_by(f, .008))
    b.text("SOUP", .10, "ink", raise_by(front(.018, .95, .97), .010), 1); _bar(b, (.95, -.01, 1.08), (1.13, -.05, 1.44), .018, "red_dark", 7); b.ball((1.14, -.05, 1.46), .045, "red_dark", W, 10, 7)
    b.tube([(.36, .30, .95), (.40, .28, 1.5), (.38, .20, 1.72)], .028, "brass", W, 8, level=0); b.turned([(.03, 0), (.05, .02), (.10, .16), (.085, .165), (.03, .05)], "brass", 12, (.38, .22, 1.70), _rx(75))


def air_net(b):
    """A cargo net full of crates and sacks, 2.9 m wide, hanging from its ring 3.9 m up."""
    for x, y, z, w, d, h, c, t in ((-.55, -.30, .52, 1.0, .9, .8, "card", 12), (.55, .10, .56, 1.0, 1.0, .9, "wood", -18), (-.20, .62, .60, .9, .7, .9, "card_dark", 30), (-.10, -.15, 1.34, .95, .9, .78, "wood", 38), (.62, -.55, 1.24, .56, .56, .56, "red_dark", 20), (-.70, .30, 1.26, .60, .60, .54, "teal", -30)):
        m = _rz(t); b.block((x, y, z), (w, d, h), c, .03, m); [b.block((x, y, z + s * h * .34), (w + .03, d + .03, .07), "wood_dark" if c in ("wood", "card") else "gold", .01, m) for s in (1, -1)]
    for x, y, z, r, c in ((.30, -.80, .48, .42, "tan"), (-.85, -.72, .42, .32, "cream"), (.90, .75, .46, .36, "tan"), (.30, .45, 1.45, .42, "straw"), (.05, .0, 1.98, .36, "tan")): blob(b, (x, y, z), r, c, int(r * 90), .12, 12, 8, 1.0)
    prof = [(.30, .03), (.95, .10), (1.34, .45), (1.42, .95), (1.24, 1.55), (.80, 2.25), (.36, 2.95), (.07, 3.70)]
    for i in range(14):
        for q in (1, -1): b.tube([(r * math.cos(i * math.pi / 7 + q * k * .20), r * math.sin(i * math.pi / 7 + q * k * .20), z) for k, (r, z) in enumerate(prof)], .020, "leather", W, 4, level=0)
    ring(b, 1.42, .030, "brown", (0, 0, .95), None, 30, 5); ring(b, .30, .025, "brown", (0, 0, .05), None, 14, 5); ring(b, .13, .035, "steel", (0, 0, 3.80), _rx(90), 16, 7)


def air_steamer(b):
    """A round table under a tower of bamboo steamers full of dumplings: 2.7 m across, table top at 0.82, 2.5 m tall."""
    n = 34; b.turned([(.05, 0), (.42, .02), (.40, .08), (.12, .14), (.10, .74), (.30, .78)], "wood_dark", 18)
    b.rings([[((r + (.035 * math.cos(k * math.pi) if z < .5 else 0)) * math.cos(2 * math.pi * k / n), (r + (.035 * math.cos(k * math.pi) if z < .5 else 0)) * math.sin(2 * math.pi * k / n), z) for k in range(n)] for r, z in ((1.33, .34), (1.35, .36), (1.35, .60), (1.33, .80), (1.31, .82), (.05, .822))], lambda i, j: "red_dark" if i == 1 else "white", W, level=0)
    def dumpling(x, y, z, s=1.0, k=0): b.turned([(.02, 0), (.10 * s, .005), (.145 * s, .05 * s), (.13 * s, .11 * s), (.05 * s, .155 * s), (.045 * s, .185 * s), (.004, .19 * s)], lambda i, j: "cream" if (j + i) % 3 == 0 else "white", 15, (x, y, z), _rz(k * 40))
    for i, (z, dx) in enumerate(((.83, 0), (1.17, .03), (1.51, -.02))):
        b.turned([(.04, z + .04), (.60, z), (.62, z + .02), (.62, z + .10), (.605, z + .11), (.605, z + .27), (.62, z + .28), (.62, z + .325), (.56, z + .325), (.55, z + .20), (.04, z + .195)], lambda k, j: "straw" if k in (3, 4, 5) else "wood" if k == 9 else "tan", 30, (dx, 0, 0))
    for i in range(7): a = i * 1.047; dumpling(-.02 + (.34 * math.cos(a) if i < 6 else 0), (.34 * math.sin(a) if i < 6 else 0), 1.71, 1.1, i)
    v = len(b.verts); b.turned([(.05, 0), (.60, 0), (.62, .03), (.60, .09), (.40, .18), (.10, .24), (.02, .245)], lambda i, j: "straw" if j % 2 else "tan", 30); ring(b, .09, .022, "wood_dark", (0, 0, .27), _rx(90), 14, 6); _shift(b, v, Matrix.Translation((-.02, .18, 1.99)) @ _rx(-24))
    for i in range(3): blob(b, (.12 * i - .15, -.12 + .1 * i, 2.18 + .10 * i), .10 - .015 * i, "white", i, .2, 9, 6)        # steam
    for i in range(4): a = i * math.pi / 2 + .785; x, y = .96 * math.cos(a), .96 * math.sin(a); b.turned([(.02, .828), (.13, .832), (.15, .85), (.03, .84)], "teal", 18, (x, y, 0)); dumpling(x, y, .842, .8, i); _bar(b, (x + .17, y - .10, .842), (x + .19, y + .16, .842), .008, "red_dark", 4); _bar(b, (x + .20, y - .10, .842), (x + .215, y + .16, .842), .008, "red_dark", 4)


def air_chutes(b):
    """A rack of parachutes, 2.4 m wide, against a wall at +Y. One hook is empty, and nobody talks about it."""
    b.block((0, .10, 1.35), (2.4, .10, 1.3), "wood_dark", .02); b.block((0, .06, 2.13), (2.2, .06, .26), "red_dark", .015); b.text("IN CASE OF SOUP", .17, "cream", front(.026, 0, 2.13), 1); b.block((0, -.02, .42), (2.4, .46, .08), "wood", .02)
    for x in (-1.05, 1.05): b.block((x, .02, .20), (.10, .36, .40), "wood_dark", .02)
    for i in range(5):
        x = -.92 + i * .46; b.tube([(x, .05, 1.82), (x, -.08, 1.80), (x, -.10, 1.86)], .014, "brass", W, 6, level=0)
        if i == 3: b.block((x, .035, 1.4), (.22, .02, .16), "cream", .004); b.text("OOPS", .075, "red", front(.022, x, 1.4), 1); continue
        c = ("teal", "mustard", "red", "", "leaf_dark")[i]; b.block((x, -.09, 1.34), (.38, .24, .58), c, .09); b.block((x, -.215, 1.24), (.26, .05, .28), c, .02); b.block((x, -.10, 1.47), (.40, .26, .05), "leather", .012)
        for s in (1, -1): b.tube([(x + s * .10, -.06, 1.62), (x + s * .05, -.09, 1.79), (x, -.09, 1.81)], .016, "leather", W, 5, level=0)
        b.tube([(x + .12, -.22, 1.50), (x + .14, -.25, 1.42)], .008, "steel", W, 5, level=0); ring(b, .035, .010, "red", (x + .145, -.25, 1.385), _rx(90), 12, 5)
        b.block((x, -.03, .52), (.30, .20, .12), ("tan", "leather", "tan", "", "leather")[i], .03)


for _n, _f in (("air_envelope", air_envelope), ("air_biplane", air_biplane), ("air_engine", air_engine), ("air_prop", air_prop), ("air_boiler", air_boiler), ("air_helm", air_helm), ("air_net", air_net), ("air_steamer", air_steamer), ("air_chutes", air_chutes)): PROPS[_n] = (_f, ())
PROPS["air_cloud"] = (air_cloud, (1, 1))
PROPS["sign_dumpling"] = (lambda b: shop_sign(b, "MILE HIGH DINER", "teal", "cream", 5.0), ())


# ------------------------------------------------------------------ Atlantis
def atl_fishsub(b):
    """A submarine in the shape of a goldfish, nose at -Y, 5.6 m long and 3.1 m tall. It has a hatch and a worried look."""
    n = 30; secs = [(-2.55, 1.30, .30, .34), (-2.45, 1.32, .52, .62), (-2.15, 1.36, .80, .90), (-1.5, 1.42, 1.04, 1.12), (-.7, 1.46, 1.12, 1.20), (.2, 1.46, 1.02, 1.10), (1.0, 1.44, .74, .84), (1.6, 1.42, .42, .54), (2.0, 1.42, .22, .32), (2.15, 1.42, .16, .24)]
    def paint(i, j):
        a = 360 * (j + 1) / n
        return "red_dark" if i == 0 else "cream" if 215 < a < 325 else "white" if i in (2, 5) and True else "gold" if i == 7 else "orange"
    _loft(b, secs, paint, n)
    b.turned([(.20, 0), (.40, .02), (.42, .08), (.30, .14), (.24, .06), (.04, .05)], lambda i, j: "ink" if i > 3 else "lip1", 22, (0, -2.50, 1.24), _rx(90) @ Matrix.Scale(1, 4))        # its mouth
    for s in (1, -1):
        m = Matrix.Translation((s * .86, -1.62, 1.72)) @ _rz(s * 62) @ _rx(90); b.turned([(.30, -.16), (.40, -.02), (.43, .06), (.40, .13), (.33, .14)], "brass", 26, (0, 0, 0), m); b.ball(tuple(m @ Vector((0, 0, .06))), (.35, .35, .20), "glass", W, 22, 12, _rz(s * 62) @ _rx(90)); b.turned([(.02, .20), (.17, .205), (.16, .262), (.04, .275)], "ink", 18, (0, 0, 0), m)
        for k in range(8): a = k * math.pi / 4; b.ball(tuple(m @ Vector((.415 * math.cos(a), .415 * math.sin(a), .10))), .030, "gold", W, 7, 5)
        b.tube([(s * .72, -1.86, 2.20), (s * .95, -1.55, 2.28), (s * 1.02, -1.28, 2.16)], [.05, .07, .04], "red_dark", W, 8, level=0)
        fin = [(-.05, .0), (.55, .42), (.95, .75), (1.05, .35), (.90, -.05), (.98, -.40), (.45, -.30)]; m = Matrix.Translation((s * 1.02, -.30, 1.12)) @ _rz(s * 38) @ _ry(s * 24)
        b.rings([[m @ Vector((s * x, y + .1, z)) for x, y in fin] for z in (-.035, .035)], "red", W, level=0); [b.tube([tuple(m @ Vector((s * .08, .1 + y * .2, .042))), tuple(m @ Vector((s * .82, .1 + y, .042)))], .022, "gold", W, 5, level=0) for y in (-.28, .02, .42)]
        for y in (-.35, .55): b.turned([(.13, -.03), (.21, -.02), (.22, .03), (.18, .06), (.04, .06)], lambda i, j: "navy" if i == 3 else "brass", 18, (s * (1.07 if y < 0 else .90), y, 1.62), _ry(s * 90))
        b.tube([(s * .62, -1.35, .14), (s * .66, -1.1, .07), (s * .66, .95, .07), (s * .62, 1.2, .14)], .060, "charcoal", W, 9, level=0)
        for y in (-.8, .6): _bar(b, (s * .66, y, .10), (s * .50, y, .62), .05, "charcoal", 8)
    top_fin = _smooth([(-.75, 2.55), (-.2, 3.02), (.45, 3.0), (.95, 2.72), (1.15, 2.1), (.5, 2.3), (-.2, 2.5)], 4)
    b.rings([[(x, y, z) for y, z in top_fin] for x in (-.045, .045)], "red", W, level=0)
    for y, z, u, w in ((-.10, 2.62, -.02, 2.92), (.32, 2.52, .45, 2.88), (.70, 2.36, .86, 2.62)): [_bar(b, (s * .052, y, z), (s * .052, u, w), .020, "gold", 5) for s in (1, -1)]
    tail = _smooth([(1.95, 1.42), (2.45, 2.10), (3.05, 2.55), (2.92, 1.90), (2.62, 1.42), (2.92, .90), (3.05, .35), (2.45, .78)], 4)
    b.rings([[(x, y, z) for y, z in tail] for x in (-.05, .05)], "red", W, level=0)
    for y, z in ((2.82, 2.28), (2.62, 1.80), (2.62, 1.05), (2.82, .60)): [_bar(b, (s * .058, 2.12, 1.42 + (z - 1.42) * .18), (s * .058, y, z), .020, "gold", 5) for s in (1, -1)]
    b.turned([(.05, 2.50), (.34, 2.52), (.36, 2.58), (.36, 2.72), (.30, 2.76), (.10, 2.80), (.02, 2.81)], "brass", 22, (0, -1.02, 0)); ring(b, .14, .025, "red", (0, -1.02, 2.86), None, 16, 6)
    b.tube([(0, -1.85, 2.18), (0, -2.15, 2.62), (0, -2.62, 2.72), (0, -2.86, 2.50)], [.045, .035, .028, .022], "brass", W, 8, level=0); b.ball((0, -2.90, 2.38), .12, GLOW, W, 14, 9); b.turned([(.03, 0), (.10, .02), (.03, .07)], "brass", 10, (0, -2.90, 2.47))        # a lamp like an angler fish
    for s in (1, -1): v = len(b.verts); b.block((s * .34, 0, 0), (.44, .05, .17), "brass", .015, _rx(s * 28)); _shift(b, v, Matrix.Translation((.34, 2.05, 1.05)))
    _bar(b, (.34, 1.35, 1.10), (.34, 2.12, 1.05), .045, "charcoal", 8)


def atl_statue(b):
    """The king of the sea with his trident, 5.4 m tall on a round plinth. The middle prong has always held a sausage."""
    st = "tile_b"
    b.turned([(.05, 0), (1.45, 0), (1.50, .06), (1.50, .26), (1.32, .32), (1.22, .40), (1.18, .95), (1.28, 1.02), (1.30, 1.16), (.05, 1.18)], lambda i, j: "gold" if i in (6, 7) else "tile_a" if i < 4 else "white", 34)
    for i in range(12): a = i * math.pi / 6; b.ball((1.20 * math.cos(a), 1.20 * math.sin(a), .68), (.10, .10, .16), "teal", W, 9, 7)
    # a tail that winds round the plinth and becomes a man
    way = []; rad = []
    for i in range(26):
        t = i / 25; a = -2.6 + 5.2 * t; r = 1.0 * (1 - t) ** .8 + .02; way.append((r * math.cos(a), r * math.sin(a), 1.30 + .10 * t + 1.35 * max(0, t - .55) / .45)); rad.append(.13 + .36 * min(1, t * 1.25))
    _snake(b, way, rad, lambda i, j: "teal" if (i + j) % 2 else "leaf_dark", 14)
    v = len(b.verts); fluke = _smooth([(0, -.05), (.30, .35), (.62, .85), (.18, .62), (0, .55), (-.18, .62), (-.62, .85), (-.30, .35)], 3); _plate(b, fluke, .10, "teal"); _shift(b, v, Matrix.Translation((-.92, -.62, 1.34)) @ _rz(30) @ _rx(-35))
    _loft_z = lambda secs, c: b.rings([[(w * math.cos(t) * (1 if abs(math.cos(t)) < .8 else 1.0), d * math.sin(t) + oy, z) for t in [2 * math.pi * k / 22 for k in range(22)]] for z, w, d, oy in secs], c, W, level=0)
    _loft_z([(2.55, .20, .16, 0), (2.62, .46, .36, 0), (2.85, .44, .33, 0), (3.15, .50, .36, -.02), (3.45, .62, .40, -.03), (3.66, .58, .34, 0), (3.80, .30, .22, 0), (3.92, .17, .17, 0), (4.05, .16, .16, 0)], st)
    b.turned([(.40, 2.60), (.50, 2.62), (.52, 2.72), (.40, 2.76)], "gold", 24); b.ball((0, -.02, 4.28), (.25, .27, .31), st, W, 20, 13)
    b.ball((0, -.29, 4.24), (.045, .07, .07), st, W, 9, 7); [b.ball((s * .10, -.245, 4.31), (.045, .03, .03), "white", W, 9, 6) for s in (1, -1)]; [b.tube([(s * .04, -.27, 4.38), (s * .17, -.21, 4.41)], .028, "tile_a", W, 6, level=0) for s in (1, -1)]
    for i in range(7): x = -.18 + .06 * i; b.tube([(x, -.20 + abs(x) * .3, 4.14), (x * 1.25, -.30 + abs(x) * .3, 3.92), (x * .9 + .03 * math.sin(i * 2), -.34 + abs(x) * .4, 3.66 + .8 * abs(x))], [.055, .060, .012], "white", W, 7, level=0)
    b.turned([(.20, 4.42), (.27, 4.42), (.29, 4.58), (.24, 4.58), (.23, 4.48), (.04, 4.50)], "gold", 20, (0, .0, 0)); [b.turned([(.055, 0), (.004, .22)], "gold", 6, (.26 * math.cos(i * 1.047), .26 * math.sin(i * 1.047), 4.56)) for i in range(6)]
    b.tube([(.52, -.02, 3.56), (.92, -.10, 3.42), (1.10, -.38, 3.78)], [.17, .14, .10], st, W, 12, level=0); b.ball((1.12, -.42, 3.84), .13, st, W, 12, 8); b.tube([(-.52, -.02, 3.56), (-.86, .02, 3.18), (-.60, -.26, 2.86)], [.17, .14, .10], st, W, 12, level=0); b.ball((-.55, -.29, 2.84), .13, st, W, 12, 8)
    for s in (1, -1): b.ball((s * .52, -.01, 3.56), .19, st, W, 14, 9)
    _bar(b, (1.13, -.46, 1.20), (1.13, -.46, 5.00), .045, "gold", 9); b.tube([(.80, -.46, 5.28), (.82, -.46, 5.05), (1.13, -.46, 4.94), (1.44, -.46, 5.05), (1.46, -.46, 5.28)], .045, "gold", W, 8, level=0)
    for x in (.80, 1.13, 1.46): b.turned([(.04, 0), (.085, .03), (.006, .26)], "gold", 8, (x, -.46, 5.24 if x != 1.13 else 5.42)); 
    _bar(b, (1.13, -.46, 4.9), (1.13, -.46, 5.46), .035, "gold", 7); b.tube([(1.02, -.66, 5.12), (1.08, -.55, 5.22), (1.13, -.44, 5.25), (1.18, -.32, 5.22), (1.24, -.22, 5.12)], [.06, .095, .10, .095, .06], "red_dark", W, 10, level=0)


def atl_throne(b):
    """A throne in a giant scallop shell, 3.2 m wide and 3.5 m tall, on a round step."""
    b.turned([(.05, 0), (1.62, 0), (1.66, .04), (1.66, .16), (1.50, .20), (.05, .21)], lambda i, j: "gold" if i == 3 else "teal", 34, (0, 0, 0), Matrix.Scale(.86, 4, Vector((0, 1, 0))))
    for i in range(11):
        a = math.radians(-75 + i * 15); l = 2.35 - .35 * abs(i - 5) / 5; p = lambda u, o=0: (u * l * math.sin(a), .80 + .12 * math.sin(u * math.pi) - .30 * u * u + o, .72 + u * l * math.cos(a))
        _snake(b, [p(.05), p(.25), p(.5), p(.75), p(.94), p(1.0)], [.07, .13, .22, .30, .30, .20], "lip1" if i % 2 else "cream", 12, .55)
        x, y, z = p(1.0); b.ball((x, y - .10, z), .075, "white", W, 10, 7)
    b.block((0, .06, .50), (1.24, .96, .56), "teal", .10); b.block((0, .02, .84), (1.10, .86, .16), "red_dark", .07); b.block((0, .52, 1.30), (.98, .16, .90), "red_dark", .07); [b.ball((x, .425, z), .026, "gold", W, 7, 5) for x in (-.28, 0, .28) for z in (1.08, 1.36, 1.60)]
    for s in (1, -1):
        b.tube([(s * .70, .40, .55), (s * .76, .36, 1.05), (s * .78, .0, 1.16), (s * .76, -.42, 1.12)], [.10, .10, .10, .08], "orange", W, 11, level=0); b.tube([(s * .70, -.36, .22), (s * .78, -.40, .70), (s * .77, -.38, 1.10)], [.12, .08, .08], "orange", W, 10, level=0); b.tube([(s * .77, -.42, .72), (s * .94, -.50, .92), (s * .92, -.52, 1.02)], [.05, .04, .015], "orange", W, 7, level=0); b.ball((s * .77, -.50, 1.18), .12, "white", W, 14, 9)
        b.turned([(.03, 0), (.20, .02), (.26, .16), (.22, .30), (.10, .36), (.02, .37)], "mustard", 14, (s * 1.20, -.62, .19)); [b.turned([(.04, 0), (.002, .16)], "lip1", 5, (s * 1.20 + .22 * math.cos(k * 1.26), -.62 + .22 * math.sin(k * 1.26), .36), Matrix.Rotation(k * 1.26, 4, "Z") @ _ry(70)) for k in range(5)]
    b.turned([(.05, 0), (.17, .0), (.20, .05), (.16, .14), (.03, .16)], "gold", 14, (0, .30, 3.06), _rx(90)); b.block((0, .24, 3.10), (.05, .10, .30), "gold", .01)


def _coral(b, p, d, l, r, color, deep, seed, n):
    q = p + d * l; b.tube([tuple(p), tuple(p + d * l * .5 + Vector((0, 0, .02))), tuple(q)], [r, r * .85, r * .72], color, W, n, level=0)
    if deep == 0: b.ball(tuple(q), r * .95, color, W, n, 5); return
    for k in range(2 if deep < 3 else 3):
        a = noise(seed, k) * 6.28; e = (d + Vector((math.cos(a), math.sin(a), .25)) * (.55 + .3 * noise(seed, k + 9))).normalized(); _coral(b, q, e, l * .74, r * .72, color, deep - 1, seed * 3 + k + 1, n)


def atl_coral(b, light=False):
    """A group of corals, 2.6 m wide and 1.9 m tall, for the sea bed and between the domes."""
    n = 5 if light else 8
    _coral(b, Vector((-.35, .10, .05)), Vector((-.10, 0, 1)), .55, .105, "lip1", 3, 5, n); _coral(b, Vector((.70, .25, .05)), Vector((.10, .1, 1)), .40, .085, "orange", 3 if not light else 2, 11, n)
    blob(b, (.30, -.38, .16), .42, "maroon", 4, .16, 12, 7, .75); blob(b, (-.85, -.25, .10), .34, "mustard", 9, .16, 11, 7, .8); blob(b, (0, .35, .05), .55, "tan", 3, .2, 11, 6, .5)
    for i in range(7): a = i * .9; x, y, h = .95 + .16 * math.cos(a) * (i > 0), -.35 + .16 * math.sin(a) * (i > 0), .30 + .34 * noise(i, 3); b.turned([(.055, 0), (.075, h), (.085, h + .03), (.055, h + .03), (.045, h - .06), (.01, h - .08)], lambda k, j: "ink" if k > 3 else "teal", n + 1, (x, y, .02))
    if not light:
        for i in range(5): a = i * 1.257; b.tube([(-.95, .55, .08), (-.95 + .16 * math.cos(a), .55 + .16 * math.sin(a), .10), (-.95 + .30 * math.cos(a), .55 + .30 * math.sin(a), .05)], [.075, .065, .015], "red", W, 7, level=0)


def atl_kelp(b, light=False):
    """Kelp, 6 m tall, swaying in a clump 1.8 m wide."""
    for i in range(4 if light else 7):
        a = i * 2.4; r = .12 + .10 * i; x, y = r * math.cos(a), r * math.sin(a); h = 4.2 + 1.9 * noise(i, 3); w = .10 + .05 * noise(i, 4); m = 9 if light else 15; t0 = noise(i, 6) * 6
        way = [(x + .28 * math.sin(t0 + 5 * k / m) * k / m * 1.6, y + .22 * math.cos(t0 + 4 * k / m) * k / m, h * k / m) for k in range(m + 1)]
        _snake(b, way, [w * (1.0 + .55 * (k % 2)) * (1 - .85 * (k / m) ** 3) for k in range(m + 1)], ("leaf_dark", "olive", "leaf")[i % 3], 6, .22)
    blob(b, (0, 0, .02), .45, "tan", 2, .2, 10, 5, .45)


def atl_shoal(b, c="orange", t="cream"):
    """A shoal of fifteen fish on a circle of 12 m, swimming anticlockwise from above. Made to be turned slowly round a dome."""
    for i in range(15):
        a = i * 7.5 + 4 * noise(i, 1) + (0 if i < 10 else 150); r = 11.2 + 1.6 * noise(i, 2); z = 2.6 * noise(i, 3); s = .75 + .7 * noise(i, 4); v = len(b.verts)
        _loft(b, [(-.42, 0, .03, .05), (-.34, 0, .08, .13), (-.12, 0, .11, .20), (.12, 0, .09, .17), (.32, 0, .04, .07), (.38, 0, .03, .05)], lambda k, j, c=c, t=t: t if k == 1 or k == 3 else c, 10); _plate(b, [(0, 0), (.24, .20), (.18, 0), (.24, -.20)], .03, t, Matrix.Translation((0, .34, 0)) @ _rz(90)); _plate(b, [(-.10, .16), (.14, .32), (.20, .10)], .025, t, _rz(90))
        for q in (1, -1): b.ball((q * .085, -.28, .04), .030, "ink", W, 7, 5)
        _shift(b, v, _rz(a) @ Matrix.Translation((r, 0, z)) @ _rz(180) @ Matrix.Scale(s, 4))


def atl_whale(b):
    """A friendly whale, 15 m long, 40 m from the origin, so that it swims in a wide circle when it is turned (anticlockwise from above)."""
    n = 30; v = len(b.verts)
    def paint(i, j):
        a = 360 * (j + 1) / n; return ("white" if j % 2 else "steel") if 212 < a < 328 and i < 7 else "navy"
    _loft(b, [(-7.2, .1, .5, .5), (-7.0, .1, 1.3, 1.2), (-6.2, .1, 2.0, 1.75), (-4.6, .1, 2.45, 2.15), (-2.4, .15, 2.55, 2.3), (0, .25, 2.2, 2.1), (2.4, .45, 1.55, 1.6), (4.6, .7, .85, .95), (6.2, .95, .42, .45), (6.9, 1.05, .30, .25)], paint, n)
    fl = _smooth([(0, -.4), (1.1, -.1), (2.6, .9), (1.6, .75), (.35, .55), (0, .8), (-.35, .55), (-1.6, .75), (-2.6, .9), (-1.1, -.1)], 3); b.rings([[(x, 6.9 + y, 1.05 + z + abs(x) * .12) for x, y in fl] for z in (-.12, .12)], "navy", W, level=0)
    for s in (1, -1):
        pec = _smooth([(0, -.6), (1.6, .0), (2.9, 1.5), (1.7, 1.2), (0, .8)], 3); m = Matrix.Translation((s * 2.1, -3.2, -.9)) @ _ry(s * 22); b.rings([[m @ Vector((s * x, y, z)) for x, y in pec] for z in (-.12, .12)], "navy", W, level=0)
        b.ball((s * 2.13, -5.0, .55), (.12, .26, .26), "white", W, 12, 8); b.ball((s * 2.24, -5.05, .56), (.06, .15, .15), "ink", W, 10, 7); b.tube([(s * 1.42, -6.9, -.35), (s * 2.10, -6.0, -.42), (s * 2.42, -4.9, -.25), (s * 2.46, -4.4, .1)], .06, "ink", W, 6, level=0)
    _plate(b, [(1.6, 2.1), (2.6, 2.75), (2.5, 2.0)], .16, "navy", _rz(90)); _shift(b, v, Matrix.Translation((40, 0, 0)) @ _rz(180))


def atl_lamp(b, light=False):
    """A jellyfish that agreed to be a lamp: 2.6 m tall, on a coral stem."""
    n = 12 if light else 24; b.turned([(.04, 0), (.34, 0), (.36, .04), (.30, .12), (.10, .18), (.06, .40), (.055, 1.70), (.12, 1.80), (.02, 1.82)], "teal", 12 if light else 18)
    b.turned([(.04, 1.98), (.34, 1.93), (.46, 1.88), (.50, 1.93), (.48, 2.12), (.38, 2.36), (.20, 2.53), (.02, 2.58)], lambda i, j: "lip1" if i in (2, 3) else GLOW if i > 3 else "cream", n); _bar(b, (0, 0, 1.75), (0, 0, 2.0), .05, "teal", 8)
    for i in range(5 if light else 10):
        a = i * 2 * math.pi / (5 if light else 10); r = .36 if i % 2 else .22; b.tube([(r * math.cos(a), r * math.sin(a), 1.95), (r * 1.15 * math.cos(a + .2), r * 1.15 * math.sin(a + .2), 1.70), (r * .9 * math.cos(a + .1), r * .9 * math.sin(a + .1), 1.42 - .2 * noise(i, 2))], [.030, .024, .006], "lip1" if i % 2 else "skin1", W, 5, level=0)


def atl_buffet(b):
    """A buffet in a row of giant shells, 3.6 m wide. Top at 0.92; the ice with the catch is at the back, the front edge is free."""
    b.block((0, .06, .44), (3.40, 1.10, .84), "teal", .05); b.block((0, .06, .06), (3.46, 1.16, .12), "navy", .02); b.block((0, 0, .885), (3.60, 1.26, .07), "white", .025)
    for x in (-1.13, 0, 1.13):
        for i in range(7): a = math.radians(-66 + i * 22); _snake(b, [(x + .03 * math.sin(a), -.50, .16), (x + .30 * math.sin(a), -.525, .16 + .30 * math.cos(a)), (x + .50 * math.sin(a), -.515, .16 + .52 * math.cos(a))], [.03, .075, .095], "lip1" if i % 2 else "cream", 8, .6)
    b.block((0, .30, .99), (3.30, .52, .16), "glass", .03)
    for i in range(26): b.block((-1.55 + i * .124, .12 + .36 * noise(i, 1), 1.075 + .02 * noise(i, 2)), (.13, .12, .09), "white" if i % 3 else "glass", .02, _rz(i * 37))
    for x, t, c in ((-1.20, 30, "orange"), (-.78, 8, "steel"), (.85, -22, "iris_blue"), (1.28, 12, "orange")):
        v = len(b.verts); _loft(b, [(-.30, 0, .03, .04), (-.22, 0, .07, .10), (0, 0, .09, .13), (.20, 0, .04, .06), (.27, 0, .02, .04)], c, 12); _plate(b, [(0, 0), (.16, .13), (.12, 0), (.16, -.13)], .02, c, Matrix.Translation((0, .24, 0)) @ _rz(90)); [b.ball((q * .055, -.21, .03), .022, "ink", W, 6, 5) for q in (1, -1)]; _shift(b, v, Matrix.Translation((x, .30, 1.20)) @ _rz(t) @ _ry(80))
    blob(b, (0, .32, 1.20), .20, "lip1", 3, .1, 12, 8, .7); [b.tube([(.14 * math.cos(a), .32 + .14 * math.sin(a), 1.16), (.30 * math.cos(a), .32 + .18 * math.sin(a), 1.12), (.40 * math.cos(a + .3), .32 + .20 * math.sin(a + .3), 1.18)], [.05, .035, .01], "lip1", W, 6, level=0) for a in [k * .785 for k in range(8)]]
    for x in (-.45, .45, 1.62): [b.turned([(.0, -.02), (.055, -.018), (.055, .018), (.0, .02)], "mustard", 12, (x + .05 * k, .14, 1.13 + .02 * k), _rx(70)) for k in range(3)]


def atl_octopus(b):
    """The chef of the deep, 2.9 m wide and 2.7 m tall. Eight arms, eight orders at once."""
    c, d = "lip2", "skin1"
    b.turned([(.05, .28), (.62, .30), (.66, .52), (.52, .80), (.44, 1.0), (.54, 1.24), (.70, 1.55), (.68, 1.88), (.48, 2.14), (.20, 2.24), (.02, 2.25)], c, 26)
    for i in range(6): b.ball((.52 * math.cos(1.0 + i * .42), .44 * math.sin(1.0 + i * .42) + .12, 1.86 + .1 * math.sin(i * 2)), (.08, .08, .06), "lip3", W, 9, 6)
    for s in (1, -1): b.ball((s * .27, -.52, 1.52), (.17, .14, .20), "white", W, 16, 10); b.ball((s * .25, -.635, 1.50), (.08, .05, .10), "ink", W, 12, 8); b.tube([(s * .10, -.62, 1.76), (s * .28, -.62, 1.82), (s * .44, -.52, 1.74)], [.02, .04, .02], "lip3", W, 7, level=0)
    b.tube([(-.16, -.56, 1.22), (0, -.60, 1.16), (.16, -.56, 1.22)], [.02, .035, .02], "mouth", W, 7, level=0); b.tube([(-.24, -.57, 1.30), (-.10, -.66, 1.33), (0, -.655, 1.30), (.10, -.66, 1.33), (.24, -.57, 1.30)], [.008, .035, .025, .035, .008], "ink", W, 7, level=0)
    b.turned([(.05, 2.10), (.40, 2.12), (.40, 2.34), (.50, 2.40), (.56, 2.54), (.46, 2.68), (.20, 2.72), (.02, 2.70)], "white", 20, (0, .02, 0))
    b.turned([(.46, .84), (.58, .80), (.60, .86), (.50, .98)], "red", 24)
    def arm(p, r=.17): _snake(b, _curve(p), [r * (1 - .82 * k / (len(_curve(p)) - 1)) for k in range(len(_curve(p)))], c, 10)
    arm([(.30, -.30, .42), (.72, -.62, .20), (1.10, -.60, .12), (1.36, -.30, .10), (1.20, -.05, .10)]); arm([(-.30, -.30, .42), (-.70, -.66, .20), (-1.10, -.62, .12), (-1.30, -.30, .10), (-1.10, -.10, .10)]); arm([(.30, .30, .42), (.80, .62, .18), (1.20, .60, .10), (1.40, .85, .08)]); arm([(-.30, .30, .42), (-.80, .62, .18), (-1.20, .60, .10), (-1.42, .82, .08)])
    arm([(.45, 0, .62), (.95, -.10, .72), (1.20, -.30, 1.15), (1.10, -.45, 1.60)], .15); arm([(-.45, 0, .62), (-.95, -.10, .72), (-1.20, -.25, 1.20), (-1.32, -.30, 1.70)], .15); arm([(.40, .10, .70), (.90, .20, .95), (1.02, .12, 1.45), (1.30, .05, 1.95)], .14); arm([(-.40, .10, .70), (-.86, .25, .95), (-.92, .16, 1.50), (-.90, .0, 2.0)], .14)
    # what the arms hold: a pan with an egg, a ladle, a pizza and a rolling pin
    b.turned([(.04, 0), (.25, .0), (.30, .08), (.27, .08), (.24, .025), (.04, .025)], "charcoal", 20, (1.10, -.62, 1.62)); _bar(b, (1.12, -.36, 1.66), (1.16, -.06, 1.72), .025, "wood", 7); b.shape(_smooth([(.15, 0), (.05, .14), (-.13, .08), (-.12, -.10), (.06, -.13)], 4), "white", top(1.658, 1.10, -.62)); b.ball((1.10, -.62, 1.665), (.055, .055, .03), "mustard", W, 10, 6)
    _bar(b, (-1.34, -.34, 1.50), (-1.30, -.36, 2.20), .022, "steel", 7); b.turned([(.02, 0), (.09, .02), (.13, .10), (.11, .10), (.04, .04)], "steel", 14, (-1.36, -.46, 2.16))
    b.turned([(.02, 0), (.36, 0), (.38, .03), (.33, .04), (.32, .025), (.03, .025)], lambda i, j: "red" if i > 3 else "tan", 22, (1.30, .05, 1.98), _rx(8)); [b.ball((1.30 + .2 * math.cos(k * 1.3), .05 + .2 * math.sin(k * 1.3), 2.01 + .02 * math.sin(k * 1.3)), (.06, .06, .02), "cream" if k % 2 else "maroon", W, 9, 5) for k in range(5)]
    b.turned([(.02, -.36), (.03, -.34), (.03, -.22), (.075, -.21), (.075, .21), (.03, .22), (.03, .34), (.02, .36)], "wood", 12, (-.90, -.02, 2.08), _ry(80))


def _curve(p, steps=5):
    """Points along a soft line through p."""
    p = [Vector(q) for q in p]; p = [p[0] * 2 - p[1]] + p + [p[-1] * 2 - p[-2]]; out = []
    for i in range(1, len(p) - 2):
        for s in range(steps): t = s / steps; out.append((p[i] * 2 + (p[i + 1] - p[i - 1]) * t + (p[i - 1] * 2 - p[i] * 5 + p[i + 1] * 4 - p[i + 2]) * (t * t) + (p[i] * 3 - p[i - 1] - p[i + 1] * 3 + p[i + 2]) * (t ** 3)) * .5)
    return out + [p[-2]]


def atl_ruin(b, light=False):
    """A broken column with corals and a starfish, 2.7 m tall, and the piece that fell off."""
    n = 12 if light else 24; flute = lambda r, k: r * (1 - .05 * (k % 2))
    b.block((0, 0, .10), (1.15, 1.15, .22), "tile_b", .04); b.turned([(.05, .18), (.50, .19), (.53, .25), (.50, .32), (.44, .36), (.05, .37)], "tile_a", n)
    b.rings([[(flute(r, k) * math.cos(2 * math.pi * k / n), flute(r, k) * math.sin(2 * math.pi * k / n), z + (.22 * math.sin(2 * math.pi * k / n + 1) + .10 * math.sin(k * 2.3)) * (z > 2)) for k in range(n)] for r, z in ((.42, .34), (.40, 1.3), (.385, 2.35))], "tile_a", W, level=0)
    m = Matrix.Translation((1.05, -.25, .38)) @ _rz(28) @ _rx(90); b.rings([[m @ Vector((flute(.38, k) * math.cos(2 * math.pi * k / n), flute(.38, k) * math.sin(2 * math.pi * k / n), z + .06 * math.sin(k * 2.1) * (z > 0))) for k in range(n)] for z in (-.62, .60)], "tile_b", W, level=0)
    _coral(b, Vector((-.55, .30, .05)), Vector((-.1, 0, 1)), .34, .07, "lip1", 2, 7, 6); _coral(b, Vector((.10, .10, 2.30)), Vector((.1, 0, 1)), .20, .045, "orange", 2, 3, 6)
    for i in range(5): a = i * 1.257 + .3; b.tube([(.02, -.42, 1.30), (.14 * math.cos(a), -.425, 1.30 + .14 * math.sin(a)), (.25 * math.cos(a), -.405, 1.30 + .25 * math.sin(a))], [.06, .05, .012], "red", W, 6, level=0)


for _n, _f in (("atl_fishsub", atl_fishsub), ("atl_statue", atl_statue), ("atl_throne", atl_throne), ("atl_whale", atl_whale), ("atl_buffet", atl_buffet), ("atl_octopus", atl_octopus), ("atl_shoal", atl_shoal)): PROPS[_n] = (_f, ())
PROPS["atl_shoal_blue"] = (lambda b: atl_shoal(b, "iris_blue", "mustard"), ())
for _n, _f in (("atl_coral", atl_coral), ("atl_kelp", atl_kelp), ("atl_lamp", atl_lamp), ("atl_ruin", atl_ruin)): PROPS[_n] = (_f, (1, 1))
PROPS["sign_deepdish"] = (lambda b: shop_sign(b, "THE DEEP DISH", "teal", "lip1", 4.4), ())


# ------------------------------------------------------------------ the giant's kitchen: everything here is as big as it looks to a mouse
def gk_racer(b):
    """A clockwork racing car with mouse ears, nose at -Y, 3.9 m long. The key at the back is as big as the driver."""
    secs = [(-1.95, .62, .16, .14), (-1.88, .62, .34, .27), (-1.5, .66, .46, .36), (-.8, .70, .54, .42), (0, .72, .58, .46), (.7, .74, .52, .46), (1.3, .72, .34, .36), (1.62, .70, .12, .16)]
    _loft(b, secs, lambda i, j: "cream" if i in (0, 3) else "red" if i == 6 else "teal", 26, 2.5); b.block((0, -.05, .36), (.98, 2.8, .10), "charcoal", .03)
    for s in (1, -1):
        for y, r, w in ((-1.22, .36, .24), (.92, .44, .30)):
            wheel(b, s * .82, y, r, w, "mustard", n=24); b.turned([(r * .70, 0), (r * .74, .01), (r * .74, .02), (r * .70, .025)], "white", 24, (s * (.82 + w * .5 + (0 if s > 0 else 0)), y, r), _ry(s * 90)); _bar(b, (s * .30, y, r), (s * .74, y, r), .05, "charcoal", 8)
        b.tube([(s * .56, -.75, .86), (s * .72, -.50, .90), (s * .74, .40, .84), (s * .74, 1.45, .74), (s * .74, 1.75, .74)], [.05, .07, .07, .07, .085], "steel", W, 9, level=0)
        for k in range(3): _bar(b, (s * .46, -.86 + k * .20, .88), (s * .72, -.66 + k * .20, .90), .038, "steel", 7)
        b.shape(circle(.23, 22), "white", lambda x, z, o=0, s=s: (s * (.602 + o - .20 * max(0, abs(z) - .02)), .02 + s * x, .74 + z)); b.text("9", .34, "red", lambda x, z, o=0, s=s: (s * (.616 + o - .20 * max(0, abs(z) - .02)), .02 + s * x, .74 + z), 1)
        b.turned([(.04, 0), (.13, .02), (.15, .12), (.13, .13), (.02, .09)], lambda i, j: GLOW if i == 3 else "gold", 16, (s * .34, -1.72, .98), _rx(82)); _bar(b, (s * .30, -1.60, .84), (s * .33, -1.62, .96), .03, "gold", 6)
        b.turned([(.05, -.05), (.27, -.045), (.31, 0), (.27, .045), (.05, .05)], "grey", 22, (s * .38, .78, 1.44), _rx(80) @ _ry(-s * 10)); b.turned([(.02, .05), (.20, .052), (.19, .066)], "lip1", 20, (s * .38, .78, 1.44), _rx(80) @ _ry(-s * 10))        # ears
    b.rings([[(w * math.cos(t), y0 + l * math.sin(t), z) for t in [2 * math.pi * k / 20 for k in range(20)]] for z, w, l, y0 in ((1.08, .36, .46, .20), (1.21, .38, .50, .20), (1.23, .33, .44, .20), (1.10, .30, .40, .20))], lambda i, j: "ink" if i > 1 else "leather", W, level=0)
    b.block((0, .56, 1.30), (.52, .16, .44), "red_dark", .06); ring(b, .17, .022, "ink", (0, -.12, 1.32), _rx(62), 18, 6); _bar(b, (0, -.30, 1.10), (0, -.12, 1.32), .02, "steel", 6)
    b.shape([(-.36, 0), (.36, 0), (.26, .26), (-.26, .26)], "glass", lambda x, z, o=0: (x, -.34 + .35 * z - o, 1.14 + z)); b.shape([(.36, 0), (-.36, 0), (-.26, .26), (.26, .26)], "glass", lambda x, z, o=0: (x, -.33 + .35 * z - o, 1.14 + z))
    for i in range(5): b.plain((-.20 + i * .10, -1.935, .62), (.035, .05, .26 - .05 * abs(i - 2)), "charcoal")
    b.ball((0, -1.99, .74), .075, "lip1", W, 12, 8); [b.tube([(s * .06, -1.96, .70), (s * .30, -2.02, .70 + q), (s * .48, -1.98, .68 + q * 2)], .010, "ink", W, 4, level=0) for s in (1, -1) for q in (.05, -.04)]
    _bar(b, (0, 1.45, .74), (0, 2.02, .82), .055, "brass", 9)        # the key
    for s in (1, -1): ring(b, .27, .065, "gold", (s * .31, 2.08, .82), _rx(90), 24, 9)
    b.block((0, 2.06, .82), (.26, .13, .20), "gold", .04)


def gk_cat(b):
    """The cat, asleep on its cushion: 13 m wide, 12 m deep and 5.6 m tall. Its nose is towards -Y. Never wake it."""
    n = 30; b.turned([(.5, 0), (5.9, .02), (6.35, .30), (6.45, .62), (6.2, .98), (5.4, 1.16), (.4, 1.12)], lambda i, j: "maroon" if i in (2, 3) else "red_dark" if j % 6 < 3 else "maroon", 48); ring(b, 6.42, .10, "gold", (0, 0, .60), None, 48, 6)
    base = 1.05; way = []; rad = []
    for i in range(27):
        t = i / 26; a = math.radians(-62 + 262 * t); q = 2.95 + .15 * math.sin(t * 3); r = 1.35 + 1.05 * math.sin(min(1, t * 1.35 + .10) * math.pi * .5) + .35 * math.sin(max(0, t - .45) / .55 * math.pi); r *= 1 - .55 * max(0, t - .86) / .14
        way.append((q * math.cos(a), q * math.sin(a) + .4, base + r * .92)); rad.append(r)
    _snake(b, way, rad, lambda i, j: "hair_ginger" if i % 4 == 2 else "orange", n)
    # head on its paws
    h = Vector((1.15, -3.15, 2.75)); hm = _rz(16) @ _ry(10)
    P = lambda x, y, z: tuple(h + hm @ Vector((x, y, z)))
    b.ball(tuple(h), (1.75, 1.60, 1.42), "orange", W, 28, 18, hm); [b.ball(P(s * .42, -1.42, -.42), (.62, .46, .42), "cream", W, 18, 11, hm) for s in (1, -1)]; b.ball(P(0, -1.36, -.86), (.55, .42, .30), "cream", W, 16, 9, hm); b.ball(P(0, -1.78, -.16), (.22, .15, .15), "lip1", W, 12, 8, hm)
    b.tube([P(-.44, -1.80, -.68), P(-.20, -1.90, -.74), P(0, -1.90, -.56), P(.20, -1.90, -.74), P(.44, -1.80, -.68)], .035, "ink", W, 6, level=0)
    for s in (1, -1):
        b.tube([P(s * .34, -1.50, .20), P(s * .62, -1.50, .06), P(s * .92, -1.34, .08), P(s * 1.14, -1.16, .22)], [.03, .06, .06, .03], "ink", W, 7, level=0)
        v = len(b.verts); b.turned([(.20, 0), (.68, .0), (.52, .62), (.20, 1.14), (.04, 1.30)], "orange", 14, (0, 0, 0), Matrix.Scale(.42, 4, Vector((0, 1, 0)))); b.turned([(.10, .10), (.46, .10), (.30, .62), (.03, 1.02)], "lip1", 12, (0, -.16, 0), Matrix.Scale(.34, 4, Vector((0, 1, 0)))); _shift(b, v, Matrix.Translation(P(s * 1.05, .10, .82)) @ hm @ _ry(s * 24) @ _rx(-8))
        for k in range(3): b.tube([P(s * .72, -1.70, -.42 - .12 * k), P(s * 1.7, -1.95, -.22 - .28 * k), P(s * 2.6, -1.80, -.34 - .42 * k)], [.022, .018, .006], "white", W, 4, level=0)
        for k in range(3): b.tube([P(s * (.14 + .30 * k), -.95 + .10 * k, 1.12 - .08 * k), P(s * (.16 + .32 * k), -.45 + .10 * k, 1.34 - .10 * k), P(s * (.16 + .34 * k), .15, 1.38 - .12 * k)], [.05, .13, .06], "hair_ginger", W, 7, level=0)
    for x, y, t in ((-.75, -4.15, 12), (2.65, -3.85, 32)):
        m = _rz(t); b.ball((x, y, base + .56), (.80, 1.15, .52), "cream", W, 18, 11, m); [b.tube([tuple(Vector((x, y, base + .62)) + m @ Vector((q * .30, -1.02, .16))), tuple(Vector((x, y, base + .58)) + m @ Vector((q * .30, -1.12, -.22)))], .035, "lip2", W, 5, level=0) for q in (-1, 1)]
    # the tail comes round in front
    tail = []; tr = []
    for i in range(20): t = i / 19; a = math.radians(196 + 108 * t); q = 4.55 + .55 * math.sin(t * 3.1); tail.append((q * math.cos(a), q * math.sin(a) + .2, base + .62 - .06 * t)); tr.append(.66 - .20 * t if t < .92 else .30)
    _snake(b, tail, tr, lambda i, j: "cream" if i > 15 else "hair_ginger" if i % 4 == 1 else "orange", 14)
    b.turned([(.10, .0), (.42, .02), (.44, .14), (.10, .16)], "gold", 16, (2.35, -3.0, 1.62), _rx(70)); b.block((-4.2, -5.02, .62), (1.9, .10, .56), "cream", .03, _rz(-39.6)); 


def gk_fork(b):
    """A fork that fell on its edge, 8.6 m along X and 1.5 m tall. As good as a wall."""
    b.rings([[(x, y * k, z0 + z) for y, z in ((-.13, -h * .6), (-.13, h * .6), (-.07, h), (.07, h), (.13, h * .6), (.13, -h * .6), (.07, -h), (-.07, -h))] for x, h, k, z0 in ((-4.3, .20, .7, .52), (-4.15, .46, .9, .50), (-3.4, .50, 1, .52), (-2.2, .32, 1, .60), (0, .20, .9, .72), (1.0, .22, .9, .75), (1.5, .50, 1, .75), (1.9, .74, 1, .75), (2.25, .75, 1, .75))], "steel", W, level=0)
    for i in range(4): z = .13 + i * .413; b.rings([[(x, y + o, z + q + (.75 - z) * c) for y, q in ((-w, -h), (-w, h), (w, h), (w, -h))] for x, w, h, c, o in ((2.15, .13, .13, 0, 0), (3.0, .13, .12, 0, .03), (3.9, .11, .11, 0, .10), (4.3, .03, .03, .0, .16))], "steel", W, level=0)
    for s in (1, -1): b.rings([[(x, s * (.135 + o), z0 + z) for z in (-h, h)] + [(x, s * (.10 + o), z0 + z) for z in (h, -h)] for x, h, z0, o in ((-4.0, .24, .50, 0), (-3.4, .34, .52, .012), (-2.4, .16, .59, .008))], "white", W, level=0)


def gk_knife(b):
    """A table knife standing on its edge, 9 m along X and 1.35 m tall, with a wooden handle."""
    b.rings([[(x, y, z) for y, z in ((-t, lo), (-t, hi), (t, hi), (t, lo))] for x, lo, hi, t in ((-.3, .30, 1.02, .11), (0, .06, 1.28, .10), (2.6, .02, 1.34, .09), (3.7, .02, 1.22, .08), (4.3, .08, .86, .07), (4.52, .26, .52, .04))], "steel", W, level=0); [b.plain((1.9, s * .108, 1.10), (3.4, .012, .05), "white") for s in (1, -1)]
    b.block((-.42, 0, .66), (.30, .42, .96), "brass", .06); b.rings([[(x, y * k, .66 + z * h) for y, z in ((-.24, -.5), (-.24, .5), (-.15, .85), (.15, .85), (.24, .5), (.24, -.5), (.15, -.85), (-.15, -.85))] for x, h, k in ((-4.5, .40, .6), (-4.32, .64, .95), (-3.4, .70, 1), (-2.0, .56, .95), (-.52, .54, 1))], "wood_dark", W, level=0)
    for x in (-3.7, -2.4, -1.1): b.turned([(.02, -.262), (.11, -.258), (.11, .258), (.02, .262)], "brass", 14, (x, 0, .66), _rx(90))


def gk_spoon(b):
    """A wooden spoon lying on its edge, 8.8 m along X and 1.7 m tall; its hollow side looks to -Y."""
    b.rings([[(3.0 + 1.55 * r * math.cos(t), y + .10 * r * r * 0, .85 + .85 * r * math.sin(t)) for t in [2 * math.pi * k / 26 for k in range(26)]] for r, y in ((.10, .40), (.55, .34), (.86, .14), (1.0, -.10), (.96, -.16), (.88, -.10), (.72, .08), (.45, .20), (.08, .25))], lambda i, j: "wood_dark" if i > 4 else "wood", W, level=0)
    b.rings([[(x, r * math.cos(t) * .9, z + r * math.sin(t)) for t in [2 * math.pi * k / 12 for k in range(12)]] for x, r, z in ((-4.4, .16, .36), (-4.25, .30, .36), (-3.6, .32, .37), (0, .24, .56), (1.5, .28, .74), (1.75, .24, .80))], lambda i, j: "red" if i < 2 else "wood", W, level=0)


def gk_bowl(b):
    """The dog's bowl, 8.6 m across and 1.75 m high, with water in it. REX is not at home."""
    n = 54; b.turned([(.5, 0), (4.30, 0), (4.34, .10), (3.86, 1.52), (3.86, 1.66), (3.74, 1.75), (3.60, 1.70), (3.42, 1.05), (.3, 1.0)], lambda i, j: "teal" if i == 7 else "steel" if i in (6,) else "cream" if i in (3, 4) else "red", n)
    for a0 in (0, 120, 240):
        for k, ch in enumerate("REX"):
            def on(u, w, o=0, c=math.radians(a0 - 90 + (k - 1) * 15)): z = .80 + w; r = 4.36 - .338 * (z - .10) + .03 + o; return (r * math.cos(c + u / r), r * math.sin(c + u / r), z)
            b.text(ch, 1.05, "cream", on, 2)
    for r, w in ((1.1, .05), (2.1, .04)): b.rings([[(q * math.cos(2 * math.pi * k / 40) - .6, q * math.sin(2 * math.pi * k / 40) + .4, z) for q, z in ((r - w, 1.02), (r - w, 1.05), (r + w, 1.05), (r + w, 1.02))] for k in range(41)], "iris_blue", W, level=0)


def gk_slipper(b, c="maroon", d="red_dark"):
    """A tartan slipper, 7.6 m long, toe at -Y. It has no heel, so a thief can walk in from behind (+Y) and hide in the toe."""
    sole = _smooth([(0, -3.8), (1.25, -3.2), (1.62, -1.9), (1.35, 0), (1.20, 1.8), (1.05, 3.2), (0, 3.75), (-1.05, 3.2), (-1.20, 1.8), (-1.35, 0), (-1.62, -1.9), (-1.25, -3.2)], 4)
    b.rings([[(x * k, y * k, z) for x, y in sole] for z, k in ((0, .97), (.04, 1.0), (.14, 1.0), (.18, .97))], "charcoal", W, level=0); b.rings([[(x * k, y * k, z) for x, y in sole] for z, k in ((.17, .95), (.24, .95), (.27, .91))], "tan", W, level=0)
    m = 16; way = ((.75, 1.40, 2.25), (.0, 1.44, 2.15), (-.9, 1.54, 1.90), (-1.8, 1.60, 1.62), (-2.6, 1.46, 1.32), (-3.25, 1.08, .98), (-3.62, .62, .66))
    arch = lambda y, w, h, t: [((w - t) * math.copysign(abs(math.cos(a)) ** .8, math.cos(a)), y, .16 + (h - t) * math.sin(a) ** .85 if 0 < a < math.pi - .001 else .16) for a in [math.pi * k / m for k in range(m + 1)]]
    b.rings([arch(y, w, h, 0) + arch(y + (.0 if i else .0), w, h, .16)[::-1] for i, (y, w, h) in enumerate(way)], lambda i, j: "ink" if j > m else ("mustard" if (j % 5 == 2 or i == 3) else d if (i + j // 3) % 2 else c), W, level=0)
    b.rings([arch(-3.62, .62, .66, 0), [(x * .3, -3.80, .16 + (z - .16) * .4) for x, y, z in arch(-3.62, .62, .66, 0)]], c, W, level=0)
    for i in range(15): a = math.pi * i / 14; b.ball((1.36 * math.cos(a), .82, .28 + 1.98 * math.sin(a) ** .9), (.27, .25, .27), "cream", W, 10, 7)
    b.ball((0, -2.25, 1.72), .34, "cream", W, 12, 8)


def gk_matchhouse(b, c="red", d="mustard", no="7"):
    """A house made of a matchbox on its end: 2.9 m wide, 2.3 m deep, 4.9 m tall, with a playing card for a roof."""
    b.block((0, 0, 1.75), (2.70, 2.0, 3.50), "card", .04); b.block((0, -.02, 1.78), (2.78, 2.02, 3.30), "cream", .02)
    for s in (1, -1): b.plain((s * 1.402, 0, 1.8), (.02, 1.5, 2.9), "brown")
    f = front(-1.036); b.shape([(-1.30, .16), (1.30, .16), (1.30, 3.36), (-1.30, 3.36)], c, f); b.shape([(-1.18, .28), (1.18, .28), (1.18, 3.24), (-1.18, 3.24)], "cream", raise_by(f, .014)); b.shape([(-1.10, 2.36), (1.10, 2.36), (1.10, 3.16), (-1.10, 3.16)], c, raise_by(f, .028)); b.text("MATCHES", .36, "cream", raise_by(front(-1.036, 0, 2.90), .042), 1); b.text("No. " + no, .24, d, raise_by(front(-1.036, 0, 2.54), .042), 1)
    b.block((-.50, -1.06, .92), (.92, .10, 1.72), "wood_dark", .04); b.block((-.50, -1.12, .90), (.76, .06, 1.58), "teal" if c != "teal" else "red_dark", .03); b.ball((-.22, -1.17, .92), .06, "gold", W, 10, 7); b.block((-.50, -1.40, .05), (1.1, .66, .12), "tan", .03)
    b.block((.62, -1.07, 1.38), (.84, .10, .84), "wood", .03); b.block((.62, -1.10, 1.38), (.66, .10, .66), GLOW, .02); b.plain((.62, -1.158, 1.38), (.05, .02, .66), "wood"); b.plain((.62, -1.158, 1.38), (.66, .02, .05), "wood"); b.block((.62, -1.20, .88), (.92, .26, .16), "wood_dark", .03); [b.ball((.62 + (i - 2) * .17, -1.22, 1.02), .085, ("red", "mustard", "lip1")[i % 3], W, 9, 6) for i in range(5)]
    for s in (1, -1):        # two halves of a folded card
        m = Matrix.Translation((s * .86, 0, 4.06)) @ _ry(s * 38); b.block((s * .86, 0, 4.06), (2.12, 2.54, .06), "white", .02, _ry(s * 38))
        for x, y in ((-.5, -.6), (.4, -.6), (-.5, .6), (.4, .6), (-.05, 0)): b.shape([tuple(q) for q in ((.20, 0), (0, .27), (-.20, 0), (0, -.27))], "red", lambda u, w, o=0, x=x, y=y, m=m: tuple(m @ Vector((x + u, y + w, .040 + o))))
    b.rings([[(x, y, z) for x, z in ((-1.35, 3.48), (1.35, 3.48), (0, 4.60))] for y in (-.98, .98)], "card_dark", W, level=0); b.turned([(.0, 0), (.16, .0), (.16, .03), (.0, .03)], d, 16, (0, -.985, 3.92), _rx(90))
    b.turned([(.10, 0), (.24, .0), (.21, .62), (.25, .64), (.25, .74), (.14, .76), (.05, .70)], lambda i, j: "ink" if i == 5 else "steel" if (i + j) % 2 else "grey", 16, (.82, .45, 4.0))        # a thimble for a chimney


def gk_teapot(b):
    """The mayor's house: a teapot, 6.3 m wide with spout and handle, 5.6 m tall. Round door and three lit windows at -Y."""
    n = 40; prof = [(.5, 0), (1.55, .0), (1.62, .14), (1.90, .40), (2.30, 1.15), (2.42, 2.0), (2.24, 2.85), (1.70, 3.50), (1.42, 3.62), (1.50, 3.70), (1.48, 3.84), (.4, 3.86)]
    b.turned(prof, lambda i, j: "gold" if i in (1, 9) else "teal" if i == 5 or (i == 4 and j % 4 < 2) else "cream", n); b.turned([(.5, 3.80), (1.36, 3.82), (1.36, 3.92), (1.10, 4.24), (.55, 4.50), (.22, 4.56), (.18, 4.70), (.34, 4.86), (.36, 5.02), (.22, 5.18), (.03, 5.22)], lambda i, j: "teal" if i < 2 or i > 5 else "cream", 30)
    _snake(b, _curve([(2.10, 0, 1.30), (2.70, 0, 1.70), (2.95, 0, 2.60), (3.40, 0, 3.30)]), [.60 - .30 * k / 15 for k in range(16)], "cream", 18); b.turned([(.20, 0), (.36, 0), (.36, .12), (.20, .12)], "gold", 16, (3.38, 0, 3.24), _ry(32)); [blob(b, (3.62 + .14 * i, 0, 3.85 + .55 * i), .22 + .09 * i, "white", i, .2, 9, 6) for i in range(3)]
    _snake(b, _curve([(-2.10, 0, 3.02), (-2.75, 0, 3.10), (-3.10, 0, 2.40), (-2.90, 0, 1.55), (-2.22, 0, 1.10)]), .20, "teal", 12)
    def on(u, z, o=0, c=0.0):
        r = 2.42
        for (r0, z0), (r1, z1) in zip(prof, prof[1:]):
            if z0 <= z <= z1 and z1 > z0: r = r0 + (r1 - r0) * (z - z0) / (z1 - z0); break
        a = -math.pi / 2 + c + u / 2.35; return ((r + o) * math.cos(a), (r + o) * math.sin(a), z)
    v = len(b.verts); b.block((0, -2.18, .95), (1.36, .80, 1.90), "wood_dark", .10); b.turned([(.05, -.40), (.68, -.40), (.68, .40), (.05, .40)], "wood_dark", 24, (0, -2.18, 1.86), _rx(90)); b.block((0, -2.60, .90), (1.04, .08, 1.72), "red", .03); b.turned([(.05, -.04), (.52, -.04), (.52, .04), (.05, .04)], "red", 22, (0, -2.60, 1.74), _rx(90)); b.ball((.34, -2.68, 1.05), .08, "gold", W, 10, 7); b.shape(circle(.20, 16), GLOW, front(-2.652, 0, 1.82)); b.block((0, -2.86, .07), (1.7, .7, .14), "tan", .04)
    for c, z in ((-.62, 1.95), (.62, 1.95), (0, 3.02)):
        p = Vector(on(0, z, .02, c)); t = c; m = _rz(math.degrees(c)); tilt = -22 if z > 2.9 else 0; q = m @ _rx(90 + tilt); b.turned([(.05, -.10), (.42, -.10), (.42, .10), (.34, .12), (.05, .12)], lambda i, j: GLOW if i == 3 else "gold", 22, tuple(p), q); [b.block(tuple(p + q @ Vector((0, 0, .13))), s, "gold", .01, q) for s in ((.72, .05, .03), (.05, .72, .03))]


def gk_reel(b, c="red"):
    """A cotton reel, 1.05 m high and 1.3 m across: a mouse calls it a table."""
    b.turned([(.10, 0), (.62, 0), (.65, .03), (.65, .14), (.62, .17), (.34, .26), (.05, .27)], "wood", 26); b.turned([(.05, .78), (.34, .79), (.62, .88), (.65, .91), (.65, 1.02), (.62, 1.05), (.15, 1.05), (.14, .95), (.02, .95)], lambda i, j: "ink" if i > 5 else "wood", 26)
    b.turned([(.30, .20)] + [((.47 if k % 2 else .50) + .03 * math.sin(k / 12 * math.pi), .22 + .05 * k) for k in range(13)] + [(.30, .84)], c, 24); b.tube([(.45, -.22, .30), (.62, -.40, .10), (.80, -.62, .03), (1.05, -.60, .03), (1.15, -.85, .03)], .022, c, W, 5, level=0)


def gk_bricks(b, light=False):
    """A stack of toy bricks somebody trod on, 3.6 m wide and 2.7 m tall."""
    def brick(x, y, z, nx, ny, c, t=0):
        v = len(b.verts); u = .60; b.block((0, 0, .42), (nx * u - .02, ny * u - .02, .84), c, .04)
        for i in range(nx):
            for j in range(ny): b.turned([(.05, .82), (.185, .83), (.185, .98), (.17, 1.0), (.05, 1.0)], c, 8 if light else 16, ((i - (nx - 1) / 2) * u, (j - (ny - 1) / 2) * u, 0))
        _shift(b, v, _at(x, y, z, t))
    brick(-.35, .10, 0, 4, 2, "red", 0); brick(1.25, -.20, 0, 2, 2, "mustard", 24); brick(.0, .10, .85, 3, 2, "iris_blue", 0); brick(-.55, .10, 1.70, 2, 2, "leaf", 0); brick(-1.55, -.95, 0, 1, 2, "white", -35)


def gk_cup(b):
    """A teacup on its side, 5 m across, its mouth towards -Y. The tea left long ago; a brown puddle remembers it."""
    v = len(b.verts); n = 40; b.turned([(.3, 0), (1.25, 0), (1.30, .16), (1.10, .30), (1.95, .85), (2.36, 1.90), (2.52, 3.30), (2.50, 3.42), (2.38, 3.40), (2.22, 1.95), (1.80, 1.02), (.3, .62)], lambda i, j: "gold" if i in (6, 7) else "brown" if i == 10 else "white" if i > 7 else "iris_blue" if i == 4 and j % 5 < 2 or i == 1 else "white", n)
    for k in range(7): a = k * .897 + .3; r = 2.47; [b.ball(((r + .0) * math.cos(a + q), (r + .0) * math.sin(a + q), 2.72 + w), (.13, .13, .13), "red" if q == 0 and w == 0 else "lip1", W, 8, 6) for q, w in ((0, 0), (.09, 0), (-.09, 0), (0, .2), (0, -.2))]
    way = _curve([(0, 2.30, 2.70), (0, 3.20, 2.80), (0, 3.55, 2.05), (0, 3.05, 1.25), (0, 2.05, 1.20)]); _snake(b, way, .20, "gold", 12)
    _shift(b, v, Matrix.Translation((0, 1.75, 2.44)) @ _rz(8) @ _rx(84)); b.shape(_smooth([(-1.7, -1.9), (0, -1.6), (1.6, -2.0), (2.1, -3.0), (.9, -3.9), (-.6, -3.5), (-2.0, -3.1)], 5), "brown", top(.03)); b.shape(_smooth([(-.7, -2.3), (.6, -2.3), (1.0, -2.9), (0, -3.2), (-1.0, -2.8)], 5), "leather", top(.05))


def gk_hoops(b, light=False):
    """A heap of breakfast hoops, 3.2 m wide and 1.5 m tall."""
    for i in range(6 if light else 13):
        a, r = i * 2.4, .16 + .105 * i; z = (.17, .17, .50, .20, .80, .19, .42, .17, .17, .55, .17, .17, .17)[i] + (.30 if i < 3 else 0); t = 14 * noise(i, 2) if z < .25 else 50 * noise(i, 3); ring(b, .33, .165, ("mustard", "orange", "tan", "red", "leaf")[i % 5], (r * math.cos(a), r * math.sin(a), z), _rz(i * 50) @ _rx(t), 10 if light else 18, 6 if light else 9)
    if not light: ring(b, .33, .165, "tan", (-1.25, -.55, .40), _rz(30) @ _rx(68), 18, 9)


def gk_milk(b):
    """A milk carton, 4 m wide and 9.6 m tall."""
    b.block((0, 0, 3.6), (4.0, 4.0, 7.2), "white", .10); b.rings([[(x, y, z) for x, y in ((-1.97, -q), (1.97, -q), (1.97, q), (-1.97, q))] for q, z in ((1.96, 7.12), (.16, 8.75), (.14, 9.55))], lambda i, j: "iris_blue" if i == 0 else "white", W, level=0); b.turned([(.2, 0), (.62, 0), (.66, .05), (.66, .50), (.60, .55), (.1, .55)], "red", 24, (0, -1.0, 7.95), _rx(48))
    for s, g in ((1, front(-2.02)), (-1, back(2.02))): b.text("MILK", 1.75, "iris_blue", raise_by(lambda x, z, o=0, g=g: g(x, z + 5.3, o), .02), 2); b.shape(_smooth([(-1.4, .6), (-.5, 1.4), (.2, 1.1), (.4, 2.2), (-.5, 2.9), (-1.5, 2.2)], 4), "ink", g); b.shape(_smooth([(1.0, .5), (1.8, .7), (1.7, 1.8), (.9, 1.6)], 4), "ink", g); b.shape(_smooth([(.8, 2.8), (1.6, 2.6), (1.8, 3.5), (1.1, 3.8)], 4), "ink", g)
    for s in (1, -1): b.shape(_smooth([(-1.4, 1.0), (-.2, .7), (.6, 1.8), (-.3, 3.0), (-1.3, 2.6)], 4), "ink", side(s * 2.02, s)); b.shape(_smooth([(.5, 4.2), (1.5, 4.0), (1.6, 5.2), (.7, 5.4)], 4), "ink", side(s * 2.02, s))


def gk_broccoli(b, light=False):
    """A broccoli as big as a tree: 5.6 m tall."""
    n = 8 if light else 14; b.tube([(0, 0, 0), (.05, 0, .9), (0, .05, 2.2), (0, 0, 3.2)], [.75, .62, .58, .70], "leaf", W, n, level=0); k0 = 0
    for i in range(6): a = i * 1.047 + .2; b.tube([(0, 0, 1.7 + .1 * (i % 3)), (.85 * math.cos(a), .85 * math.sin(a), 2.5), (1.45 * math.cos(a), 1.45 * math.sin(a), 3.4)], [.38, .30, .36], "leaf", W, n - 2 if light else 10, level=0)
    for i in range(16 if light else 30):
        t = (i + .5) / (16 if light else 30); a = i * 2.4; q = math.acos(1 - 1.35 * t); r = 1.75; blob(b, (r * math.sin(q) * math.cos(a) * 1.05, r * math.sin(q) * math.sin(a) * 1.05, 3.75 + r * .72 * math.cos(q)), .72 + .16 * noise(i, 2), "leaf_dark" if i % 3 else "leaf", i * 5, .30, 7 if light else 9, 5 if light else 6, .85)


def gk_sardines(b, light=False):
    """A bed in a sardine tin, 2.7 m long along Y, its lid rolled up at the head (+Y)."""
    o = _smooth([(-.66, -1.35), (.66, -1.35), (.80, -1.1), (.80, 1.1), (.66, 1.35), (-.66, 1.35), (-.80, 1.1), (-.80, -1.1)], 2 if light else 3)
    b.rings([[(x * k, y * k, z) for x, y in o] for z, k in ((0, .97), (.04, 1.0), (.40, 1.0), (.44, 1.03), (.48, 1.0), (.46, .95), (.24, .95))], lambda i, j: "gold" if i in (3, 4) else "red" if i == 2 or i == 1 else "steel", W, level=0)
    b.block((0, -.02, .34), (1.42, 2.34, .30), "cream", .10); b.block((0, -.36, .44), (1.50, 1.62, .26), "iris_blue", .11); b.block((0, .43, .50), (1.52, .22, .22), "white", .08); b.block((0, .84, .56), (1.0, .46, .24), "white", .11, _rx(12)); [b.plain((x, -.36, .578), (.10, 1.40, .008), "mustard") for x in (-.45, 0, .45)]
    b.turned([(.08, -.70), (.20, -.70), (.21, -.68), (.21, .68), (.20, .70), (.08, .70)], "steel", 16, (0, 1.42, .66), _ry(90)); b.block((.30, 1.42, .95), (.10, .05, .30), "brass", .015); b.text("SARDINES", .22, "cream", lambda x, z, o=0: (.808 + o, x, .22 + z), 1)


def gk_crumbs(b, light=False):
    """Cookie crumbs the size of boulders, the tallest 1.3 m."""
    for x, y, r, c, s in ((0, 0, .85, "tan", 3), (1.15, -.35, .50, "card", 8), (-.95, -.50, .42, "tan", 5), (.55, .85, .38, "card", 12), (-1.45, .35, .26, "tan", 6)):
        blob(b, (x, y, r * .62), r, c, s, .20, 8 if light else 11, 5 if light else 7, .8)
        for i in range(2 if light else 4): a = i * 1.9 + s; b.ball((x + r * .80 * math.cos(a), y + r * .80 * math.sin(a), r * (.55 + .30 * noise(i, s))), (r * .24, r * .24, r * .20), "leather", W, 7, 5)


def gk_candle(b, c="red"):
    """A birthday candle, 3.9 m tall, burning."""
    n = 16; b.rings([[(r * math.cos(2 * math.pi * k / n), r * math.sin(2 * math.pi * k / n), z) for k in range(n)] for r, z in [(.10, 0), (.62, 0), (.60, .10), (.30, .30)] + [(.24, .30 + i * .17) for i in range(17)] + [(.16, 3.06), (.03, 3.02)]], lambda i, j: "cream" if i < 3 else c if (j + i * 2) % 8 < 4 else "white", W, level=0)
    _bar(b, (0, 0, 3.0), (.02, 0, 3.26), .025, "ink", 5); b.turned([(.02, 3.16), (.14, 3.30), (.165, 3.42), (.10, 3.66), (.015, 3.92)], GLOW, 12)


def gk_magnets(b):
    """Fridge magnets, 8.6 m wide: NO MICE. Every letter its own colour, and none of them straight."""
    for i, (ch, x, z, c, t) in enumerate((("N", -2.0, 1.55, "red", -8), ("O", .2, 1.62, "mustard", 6), ("M", -3.2, -1.35, "teal", 7), ("I", -1.1, -1.55, "orange", -5), ("C", .7, -1.30, "leaf", 10), ("E", 2.7, -1.55, "iris_blue", -9))):
        a = math.radians(t); g = lambda u, w, o=0, x=x, z=z, a=a: (x + u * math.cos(a) - w * math.sin(a), -o, z + u * math.sin(a) + w * math.cos(a)); b.text(ch, 3.0, "ink", lambda u, w, o=0, g=g: g(u + .10, w - .10, .02), 2); b.text(ch, 3.0, c, lambda u, w, o=0, g=g: g(u, w, .16), 2)
    b.shape(_smooth([(3.0, .9), (3.9, 1.3), (4.2, 2.2), (3.3, 2.6), (2.4, 2.1)], 4), "orange", front(-.06)); b.shape(circle(.13, 12, 3.1, 1.95), "ink", front(-.09))


def gk_broom(b):
    """A broom 21 m tall, leaning back against the wall behind it (+Y)."""
    v = len(b.verts); b.block((0, 0, 2.75), (5.4, 1.5, 1.1), "red", .25); b.turned([(.2, 0), (.70, 0), (.62, .9), (.45, 1.2), (.2, 1.2)], "red", 20, (0, 0, 3.25)); b.turned([(.2, 3.8), (.38, 3.8), (.38, 21.0), (.30, 21.3), (.05, 21.4)], lambda i, j: "wood", 18); b.turned([(.39, 18.0), (.42, 18.05), (.42, 20.0), (.39, 20.05)], "mustard", 18)
    for i in range(13):
        for j in range(3): x, y = -2.45 + i * .408, -.45 + j * .45; b.tube([(x, y, 2.4), (x * 1.06, y * 1.15, 1.1), (x * 1.16 + .06 * math.sin(i * 3 + j), y * 1.4, .0)], [.17, .18, .13], "straw" if (i + j) % 2 else "mustard", W, 6, level=0)
    _shift(b, v, _rx(-7))


def gk_fly(b):
    """A fly as big as a cat, 6 m from the origin, for turning in a circle (anticlockwise from above)."""
    v = len(b.verts); b.ball((0, .10, 0), (.24, .34, .22), "charcoal", W, 14, 9); b.ball((0, -.24, .02), (.19, .17, .18), "ink", W, 12, 8); [b.ball((s * .13, -.32, .07), (.11, .10, .13), "red_dark", W, 12, 8) for s in (1, -1)]
    for s in (1, -1): b.rings([[(s * x, y, .20 + z + x * .30) for x, y in ((.06, .0), (.42, -.10), (.70, .10), (.66, .34), (.30, .30))] for z in (-.006, .006)], "glass", W, level=0); [b.tube([(s * .14, y, -.10), (s * .34, y * 1.4, -.12), (s * .40, y * 1.7, -.30)], .014, "ink", W, 4, level=0) for y in (-.14, .04, .22)]
    _shift(b, v, Matrix.Translation((6, 0, 0)) @ _rz(180) @ _ry(-12))


for _n, _f in (("gk_racer", gk_racer), ("gk_cat", gk_cat), ("gk_fork", gk_fork), ("gk_knife", gk_knife), ("gk_spoon", gk_spoon), ("gk_bowl", gk_bowl), ("gk_slipper", gk_slipper), ("gk_matchhouse", gk_matchhouse), ("gk_teapot", gk_teapot), ("gk_reel", gk_reel), ("gk_cup", gk_cup), ("gk_milk", gk_milk), ("gk_candle", gk_candle), ("gk_magnets", gk_magnets), ("gk_broom", gk_broom), ("gk_fly", gk_fly)): PROPS[_n] = (_f, ())
for _n, _f in (("gk_bricks", gk_bricks), ("gk_hoops", gk_hoops), ("gk_broccoli", gk_broccoli), ("gk_sardines", gk_sardines), ("gk_crumbs", gk_crumbs)): PROPS[_n] = (_f, (1, 1))
PROPS["gk_matchhouse_teal"] = (lambda b: gk_matchhouse(b, "teal", "orange", "12"), ())
PROPS["gk_reel_teal"] = (lambda b: gk_reel(b, "teal"), ()); PROPS["gk_reel_mustard"] = (lambda b: gk_reel(b, "mustard"), ()); PROPS["gk_candle_blue"] = (lambda b: gk_candle(b, "iris_blue"), ())
PROPS["sign_crumbhill"] = (lambda b: shop_sign(b, "CRUMB HILL", "leaf_dark", "cream", 4.4), ())


def wiz_telescope(b):
    """A brass telescope on three legs, 2.6 m tall, looking up towards -Y. Somebody drew a moustache on the moon with it."""
    for i in range(3): a = i * 2.094 + math.pi / 2; b.tube([(.06 * math.cos(a), .06 * math.sin(a), 1.32), (.62 * math.cos(a), .62 * math.sin(a), .03)], [.045, .035], "wood_dark", W, 9, level=0); b.ball((.62 * math.cos(a), .62 * math.sin(a), .04), .055, "gold", W, 9, 6); _bar(b, (0, 0, .70), (.33 * math.cos(a), .33 * math.sin(a), .70), .018, "gold", 6)
    b.turned([(.03, 1.18), (.12, 1.20), (.14, 1.30), (.10, 1.40), (.06, 1.46), (.02, 1.46)], "gold", 18); m = Matrix.Translation((0, 0, 1.56)) @ _rx(52)
    b.turned([(.04, -.95), (.07, -.94), (.075, -.80), (.10, -.78), (.10, -.30), (.135, -.28), (.135, .28), (.165, .30), (.165, 1.00), (.20, 1.02), (.21, 1.16), (.17, 1.16), (.15, 1.05), (.02, 1.04)], lambda i, j: "glass" if i == 12 else "gold" if i in (2, 4, 6, 8, 9, 10) else "ink" if i == 0 else "navy" if i in (5, 7) else "brass", 26, (0, 0, 0), m)
    for u in (-.10, .10): v = len(b.verts); ring(b, .145, .018, "gold", (0, 0, 0), None, 22, 6); _shift(b, v, m @ Matrix.Translation((0, 0, u)))
    v = len(b.verts); b.turned([(.02, -.24), (.035, -.23), (.035, .20), (.05, .22), (.05, .26), (.02, .26)], "gold", 12); _shift(b, v, m @ Matrix.Translation((0, .20, -.45))); b.turned([(.02, -.03), (.10, -.03), (.10, .03), (.02, .03)], "gold", 16, (.19, 0, 1.56), _ry(90)); _bar(b, (.10, 0, 1.56), (.24, 0, 1.56), .02, "gold", 6)


PROPS["wiz_telescope"] = (wiz_telescope, ())


def atl_clam(b):
    """A giant clam, 2.9 m wide and 2.4 m tall, wide open. It is guarding a pearl as big as a pumpkin."""
    n = 27
    def shell(up):
        rows = []
        for i, u in enumerate((.10, .30, .55, .78, .94, 1.0)):
            rows.append([(1.45 * u * math.cos(t) * (1 + .045 * math.cos(9 * t) * u), 1.05 * u * math.sin(t) * (1 + .06 * math.cos(9 * t) * u), (.62 * u ** 2.2 + .05 * math.cos(9 * t) * u)) for t in [2 * math.pi * k / n for k in range(n)]])
        inner = [[(x * .93, y * .93, z + .10) for x, y, z in r] for r in rows[::-1]]; return rows + inner
    v = len(b.verts); b.rings(shell(0), lambda i, j: "lip1" if i < 5 else "white" if i == 5 else "cream", W, level=0); _shift(b, v, Matrix.Translation((0, 0, .06)))
    v = len(b.verts); b.rings(shell(1), lambda i, j: ("lip1" if (j // 3) % 2 else "skin1") if i < 5 else "white" if i == 5 else "cream", W, level=0); _shift(b, v, Matrix.Translation((0, 1.50, 1.46)) @ _rx(70))
    b.turned([(.05, .16), (.80, .20), (.92, .34), (.70, .44), (.05, .46)], "lip3", 26, (0, 0, 0), Matrix.Scale(.72, 4, Vector((0, 1, 0)))); b.ball((0, -.08, .78), .36, "white", W, 26, 17); b.ball((-.12, -.32, .92), (.07, .04, .07), GLOW, W, 9, 6)


PROPS["atl_clam"] = (atl_clam, ())


def gk_drum(b):
    """The inside of a washing machine, 6.6 m across, turning about the X axis, with the giant's socks in it. Its open side is at +X."""
    m = _ry(90); b.turned([(.3, -1.9), (3.2, -1.9), (3.3, -1.7), (3.3, .0), (3.12, .0), (3.10, -1.6), (.3, -1.7)], lambda i, j: "steel" if i > 3 and j % 5 else "grey", 40, (0, 0, 0), m)
    for i in range(3):
        a = i * 2.094; v = len(b.verts); b.block((0, 0, 2.86), (1.3, .5, .55), "white", .12); _shift(b, v, Matrix.Translation((-.85, 0, 0)) @ _rx(math.degrees(a)))
    for i, (a, r, c, t) in enumerate(((.3, 1.7, "red", "white"), (1.5, 2.1, "iris_blue", "mustard"), (2.7, 1.5, "teal", "cream"), (3.9, 2.0, "lip1", "maroon"), (5.1, 1.8, "mustard", "red"), (.9, .5, "white", "iris_blue"))):
        way = _curve([(-1.0 + .3 * math.sin(i), r * math.cos(a), r * math.sin(a)), (-.6, (r + .5) * math.cos(a + .35), (r + .5) * math.sin(a + .35)), (-.7, (r + .2) * math.cos(a + .8), (r + .2) * math.sin(a + .8)), (-.4, (r - .5) * math.cos(a + 1.1), (r - .5) * math.sin(a + 1.1))]); _snake(b, way, [.30 + .10 * math.sin(k * .9) for k in range(len(way))], lambda k, j, c=c, t=t: t if k % 3 == 1 else c, 12, .75)


def gk_porthole(b):
    """The round door of a washing machine, 8 m across, towards -Y, for a wall. It has no glass, so that one can look in."""
    prof = [(3.05, .30), (3.05, -.10), (3.25, -.36), (3.75, -.42), (4.0, -.22), (4.02, .30)]
    b.rings([[(r * math.cos(2 * math.pi * k / 56), y, r * math.sin(2 * math.pi * k / 56)) for r, y in prof] for k in range(57)], lambda i, j: "charcoal" if j in (0, 1) else "steel" if j == 2 else "white", W, level=0)
    b.block((-3.55, -.52, 0), (.5, .3, 1.7), "grey", .10); [b.block((3.95, -.12, z), (.7, .5, .8), "steel", .08) for z in (-1.5, 1.5)]


def gk_mousetrap(b):
    """A mousetrap, 5.4 m long along X and 2.7 m wide, already sprung, with a warning. The board is at 0.36."""
    b.block((0, 0, .18), (5.4, 2.7, .36), "wood", .04); b.shape([(-2.5, -1.2), (2.5, -1.2), (2.5, -.86), (-2.5, -.86)], "red_dark", top(.372)); b.text("FREE CHEESE", .30, "cream", top(.386, 0, -1.03), 1)
    for s in (1, -1): b.tube([(-.35 + .10 * math.cos(k * .8), s * (.35 + .035 * k), .62 + .16 * math.sin(k * .8)) for k in range(22)], .045, "steel", W, 6, level=0)
    _bar(b, (-.35, -1.24, .62), (-.35, 1.24, .62), .05, "grey", 8); b.tube([(-.35, -1.15, .62), (1.9, -1.15, .46), (2.02, 0, .46), (1.9, 1.15, .46), (-.35, 1.15, .62)], .075, "steel", W, 9, level=0)
    b.block((-1.45, .15, .42), (1.3, 1.1, .08), "brass", .03); _bar(b, (-2.5, .9, .46), (-.5, .95, .52), .035, "steel", 7); b.tube([(-2.5, .9, .40), (-2.5, .9, .62), (-2.35, .9, .62)], .05, "brass", W, 7, level=0)


for _n, _f in (("gk_drum", gk_drum), ("gk_porthole", gk_porthole), ("gk_mousetrap", gk_mousetrap)): PROPS[_n] = (_f, ())
