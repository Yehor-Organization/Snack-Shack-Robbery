"""Grand hotel, oil rig, submarine and cheese cave. Loaded by props.py. Metres; the front faces -Y."""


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
    way.append(pts[-1]); d = (way[1] - way[0]).normalized(); u = d.cross(Vector((0, 0, 1)) if abs(d.z) < .9 else Vector((0, 1, 0))).normalized(); rs = []
    for i, p in enumerate(way):
        d = (way[min(i + 1, len(way) - 1)] - way[max(i - 1, 0)]).normalized(); u = (u - d * u.dot(d)).normalized(); v = d.cross(u); q = r[i] if isinstance(r, (list, tuple)) else r
        rs.append([p + u * (q * math.cos(2 * math.pi * k / n)) + v * (q * math.sin(2 * math.pi * k / n)) for k in range(n)])
    b.rings(rs, color, W, level=0)


# ------------------------------------------------------------------ the grand hotel
def hotel_limo(b):
    """Stretch limousine, 7.6 m long, nose at -Y, with a flag of the hotel."""
    arch = lambda y: [(y + .43 * math.cos(math.radians(a)), .31 + .43 * math.sin(math.radians(a))) for a in range(10, 171, 20)]
    extrude(b, [(-3.72, .34), (-3.78, .60), (-3.70, .84), (-2.1, .98), (2.75, 1.0), (3.70, .92), (3.78, .60), (3.72, .34)] + arch(2.72) + arch(-2.62), -.93, .93, "black", .07)
    b.plain((0, 0, .42), (1.5, 6.9, .25), "ink")
    extrude(b, [(-2.02, .97), (-1.36, 1.46), (2.10, 1.50), (2.86, .99)], -.80, .80, "ink", .08); extrude(b, [(-1.42, 1.44), (-1.30, 1.53), (2.02, 1.57), (2.16, 1.47)], -.76, .76, "black", .05)
    for s in (1, -1):
        for y in (-2.62, 2.72): wheel(b, s * .83, y, .34, .21, "white", n=20)
        for y in (-.62, .42, 1.42): b.block((s * .795, y, 1.23), (.04, .09, .50), "black", .012)
        b.plain((s * .932, 0, .80), (.008, 5.0, .030), "steel"); b.plain((s * .932, .05, .48), (.010, 4.3, .05), "steel")
        for y in (-1.45, -.62, .42, 1.42): b.plain((s * .931, y, .66), (.004, .010, .50), "charcoal")
        for y in (-1.02, 1.0): b.block((s * .940, y, .88), (.03, .17, .035), "steel", .008)
        b.block((s * .60, -3.72, .66), (.38, .12, .19), GLOW, .05); b.block((s * .60, -3.70, .66), (.46, .10, .25), "steel", .04); b.block((s * .68, 3.72, .72), (.26, .12, .30), "red", .04)
        b.block((s * 1.0, -1.66, 1.06), (.16, .10, .12), "black", .03); b.tube([(s * .74, -3.52, .86), (s * .74, -3.52, 1.18)], .010, "steel", W, 5, level=0); b.block((s * .74, -3.41, 1.11), (.012, .22, .13), "red", .004)
    b.block((0, -3.77, .60), (.68, .08, .32), "steel", .03)
    for i in range(7): b.plain((-.27 + i * .09, -3.815, .60), (.022, .02, .26), "charcoal")
    b.block((0, -3.80, .38), (1.84, .14, .15), "steel", .05); b.block((0, 3.80, .38), (1.84, .14, .15), "steel", .05)
    b.block((0, 3.885, .40), (.52, .02, .13), "cream", .005); b.text("CRUMB 1", .10, "ink", back(3.897, 0, .40), 1); b.block((0, -3.885, .40), (.52, .02, .13), "cream", .005); b.text("CRUMB 1", .10, "ink", front(-3.897, 0, .40), 1)
    b.turned([(.03, 0), (.045, .02), (.015, .06), (.03, .10), (.004, .13)], "gold", 10, (0, -3.60, .855))        # a tiny crumpet on the bonnet
    b.block((0, .55, 1.585), (.85, .60, .03), "charcoal", .01); b.tube([(-.42, 2.4, 1.32), (-.44, 2.5, 1.85)], .008, "steel", W, 4, level=0)


def hotel_door(b):
    """Revolving door in a brass drum, 2.7 m wide and 3.4 m tall. The openings look along Y."""
    for z, h in ((.03, .06), (2.62, .20)): b.turned([(1.32, z - h / 2), (1.35, z - h / 2 + .01), (1.35, z + h / 2 - .01), (1.32, z + h / 2)], "brass", 36)
    b.turned([(1.42, 2.72), (1.46, 2.76), (1.46, 2.98), (1.40, 3.04), (.9, 3.20), (.35, 3.28), (.02, 3.30)], "maroon", 36); b.turned([(1.475, 2.84), (1.49, 2.86), (1.49, 2.90), (1.475, 2.92)], "gold", 36); b.ball((0, 0, 3.36), .10, "gold", W, 14, 9)
    for s in (1, -1):
        g = [[((1.31 - o) * s * math.cos(t), (1.31 - o) * math.sin(t)) for t in [-.80 + 1.6 * i / 10 for i in range(11)]] for o in (0, .03)]
        out = g[0] + g[1][::-1]; b.rings([[(x, y, z) for x, y in out] for z in (.06, 2.52)], "glass", W, level=0)
        for t in (-.80, -.27, .27, .80): _bar(b, (1.30 * s * math.cos(t), 1.30 * math.sin(t), .05), (1.30 * s * math.cos(t), 1.30 * math.sin(t), 2.53), .035, "brass", 8)
        t = [-.80 + 1.6 * i / 8 for i in range(9)]; b.tube([(1.345 * s * math.cos(a), 1.345 * math.sin(a), .95) for a in t], .022, "brass", W, 6, level=0)
    b.turned([(.06, .04), (.06, 2.54)], "brass", 14)
    for i in range(4):
        v = len(b.verts); b.plain((.66, 0, 1.34), (1.08, .02, 2.18), "glass")
        for z in (.16, 2.46): b.block((.66, 0, z), (1.20, .05, .18), "brass", .015)
        b.block((1.235, 0, 1.30), (.05, .05, 2.36), "brass", .012); b.block((.66, 0, .62), (1.12, .045, .05), "brass", .012); b.tube([(.80, -.03, 1.0), (.80, -.09, 1.03), (.80, -.09, 1.37), (.80, -.03, 1.40)], .014, "gold", W, 6, level=0); _shift(b, v, _rz(45 + i * 90))
    b.shape([(x * .94, y * .94) for x, y in circle(1.28, 30)], "red_dark", top(.063))


def hotel_trolley(b, light=False):
    """Birdcage luggage trolley, 1.15 m along X, 1.95 m tall."""
    b.block((0, 0, .27), (1.16, .66, .09), "maroon", .03); b.block((0, 0, .215), (1.20, .70, .045), "brass", .015)
    for sx in (1, -1):
        for sy in (1, -1): b.turned([(.055, -.02), (.085, -.018), (.085, .018), (.055, .02)], "charcoal", 14, (sx * .46, sy * .25, .086), AY); b.block((sx * .46, sy * .25, .165), (.06, .07, .05), "brass", .012)
        a = [(sx * .54, -.29, .30), (sx * .54, -.29, 1.35), (sx * .48, -.24, 1.62), (sx * .30, -.13, 1.80), (0, 0, 1.86)]
        for m in (1, -1): b.tube([(x, y * m, z) for x, y, z in a], .020, "gold", W, 6 if light else 9, level=0)
        _bar(b, (sx * .54, -.29, .72), (sx * .54, .29, .72), .016, "gold", 7)
    for y in (-.21, .21): _bar(b, (-.45, y, 1.66), (.45, y, 1.66), .014, "gold", 6)
    b.ball((0, 0, 1.90), .055, "gold", W, 12, 8)
    for x, y, z, w, d, h, c, t in ((-.24, .02, .32, .50, .34, .44, "teal", 3), (.29, -.04, .32, .40, .30, .58, "tan", -5), (-.22, .02, .765, .42, .28, .24, "leather", 8)):
        v = len(b.verts); b.block((0, 0, h / 2), (w, d, h), c, .035)
        for u in (-.30, .30): b.plain((w * u, 0, h / 2), (.035, d + .012, h + .012), "gold" if c != "tan" else "leather")
        b.tube([(-.07, 0, h - .01), (-.05, 0, h + .045), (.05, 0, h + .045), (.07, 0, h - .01)], .010, "ink", W, 5, level=0); _shift(b, v, _at(x, y, z, t))
    if not light: b.turned([(.14, 0), (.16, .02), (.16, .16), (.17, .17), (.17, .22), (.03, .23)], "red", 18, (.29, -.04, .915)); b.turned([(.163, .10), (.165, .12), (.163, .14)], "cream", 18, (.29, -.04, .915))


def hotel_service(b, light=False):
    """Room service: a trolley with a white cloth, 1.15 m along X. Top at 0.86; the dome stands at the back."""
    n = 14 if light else 28
    b.rings([[((x + (.012 if (i % 2 and z < .5) else 0) * (1 if x > 0 else -1)), y + (.012 if (i % 2 and z < .5) else 0) * (1 if y > 0 else -1), z) for i, (x, y) in enumerate([(-.57 + 1.14 * k / 7, -.31) for k in range(8)] + [(.57, -.31 + .62 * k / 4) for k in range(1, 4)] + [(.57 - 1.14 * k / 7, .31) for k in range(8)] + [(-.57, .31 - .62 * k / 4) for k in range(1, 4)])] for z in (.20, .45, .84, .86)], "white", W, level=0)
    b.plain((0, 0, .15), (1.0, .50, .05), "wood_dark")
    for sx in (1, -1):
        for sy in (1, -1): b.turned([(.04, -.015), (.062, -.012), (.062, .012), (.04, .015)], "charcoal", 12, (sx * .42, sy * .2, .064), AY)
    b.tube([(.57, -.24, .84), (.68, -.24, .95), (.68, .24, .95), (.57, .24, .84)], .016, "brass", W, 7, level=0)
    b.plain((0, -.318, .72), (.22, .01, .12), "gold"); b.text("GC", .09, "maroon", front(-.325, 0, .72), 1)
    b.turned([(.19, .862), (.20, .868), (.17, .876)], "steel", n, (-.25, .13, 0)); b.turned([(.165, .876), (.168, .90), (.15, .98), (.10, 1.04), (.02, 1.065)], "steel", n, (-.25, .13, 0)); b.ball((-.25, .13, 1.085), .022, "gold", W, 10, 7)
    b.turned([(.075, .86), (.085, .87), (.095, 1.02), (.10, 1.03), (.088, 1.03)], "steel", n, (.28, .16, 0)); b.tube([(.28, .16, .95), (.31, .17, 1.18)], [.038, .036], "leaf_dark", W, 10, level=0); b.tube([(.31, .17, 1.17), (.318, .173, 1.27)], .015, "gold", W, 8, level=0)
    b.turned([(.03, .86), (.034, .94), (.026, .95)], "glass", 10, (.05, .19, 0)); b.tube([(.05, .19, .93), (.055, .185, 1.12)], .004, "leaf", W, 4, level=0); b.ball((.056, .184, 1.14), .026, "red", W, 8, 6)


def hotel_keys(b):
    """Key cabinet behind the reception, 2.6 m wide, 2.5 m tall, against a wall at +Y."""
    b.block((0, .0, .45), (2.60, .46, .90), "wood_dark", .02); b.block((0, -.01, .93), (2.68, .52, .06), "brass", .015); b.block((0, .10, 1.65), (2.50, .24, 1.40), "wood_dark", .02); b.block((0, .06, 2.41), (2.66, .36, .14), "wood", .03)
    for i in (-1, 0, 1): b.block((i * .84, -.236, .45), (.74, .02, .66), "wood", .008); b.ball((i * .84 + .28, -.255, .50), .022, "gold", W, 9, 6)
    for r in range(4):
        for c in range(9):
            x, z = -1.08 + c * .27, 1.12 + r * .30; b.plain((x, -.022, z), (.225, .02, .25), "ink"); k = (r * 5 + c * 3) % 7
            if k < 5: b.turned([(.022, 0), (.022, .008)], "gold", 9, (x, -.040, z + .06), AY); b.plain((x, -.038, z - .02), (.012, .008, .12), "gold"); b.plain((x + .012, -.038, z - .07), (.022, .008, .014), "gold")
            if k in (4, 5): b.block((x, -.040, z - .08), (.15, .02, .07), "cream", .004, _ry(8 - k * 3))
    b.turned([(.30, -.03), (.34, -.02), (.34, .02), (.30, .03)], "gold", 28, (0, .02, 2.74), AY); b.shape(circle(.29, 26), "cream", front(-.015, 0, 2.74))
    for a, l, w in ((60, .15, .022), (-60, .22, .015)): t = math.radians(a); b.shape([(w * math.cos(t), -w * math.sin(t)), (l * math.sin(t), l * math.cos(t)), (-w * math.cos(t), w * math.sin(t))], "ink", front(-.021, 0, 2.74))
    for i in range(12): t = i * math.pi / 6; b.plain((.24 * math.sin(t), -.022, 2.74 + .24 * math.cos(t)), (.018, .008, .018), "maroon")


def hotel_lobsters(b):
    """The restaurant's lobster tank on a sideboard, 1.9 m wide. Nobody has the heart to order one."""
    b.block((0, 0, .38), (1.90, .66, .76), "wood_dark", .03); b.block((0, 0, .79), (2.0, .76, .06), "brass", .015)
    for i in (-1, 1): b.block((i * .46, -.335, .38), (.80, .02, .58), "wood", .01); b.ball((i * .12, -.355, .42), .022, "gold", W, 9, 6)
    for x in (-.91, .91):
        for y in (-.29, .29): b.block((x, y, 1.20), (.05, .05, .76), "brass", .01)
    b.block((0, 0, 1.60), (1.90, .66, .06), "brass", .015); b.plain((0, 0, .845), (1.80, .56, .05), "straw"); b.plain((0, 0, 1.50), (1.78, .55, .012), "iris_blue"); b.plain((0, .27, 1.18), (1.80, .02, .64), "iris_blue")
    for x, y, t, s in ((-.52, -.05, 25, 1), (.10, .0, -168, .62), (.60, -.06, 70, .75)):
        v = len(b.verts); b.rings([[(w * math.cos(a), y0, .06 + h * math.sin(a)) for a in [2 * math.pi * k / 10 for k in range(10)]] for y0, w, h in ((-.17, .02, .02), (-.12, .05, .045), (-.02, .058, .05), (.06, .045, .04), (.15, .035, .03), (.20, .05, .012), (.25, .055, .008))], "red", W, level=0)
        for q in (1, -1):
            b.tube([(q * .04, -.08, .05), (q * .11, -.15, .05), (q * .09, -.23, .05)], .013, "red", W, 6, level=0); b.ball((q * .085, -.28, .05), (.032, .065, .022), "red", W, 9, 6); b.block((q * .085, -.345, .066), (.05, .02, .014), "cream", .004)        # a rubber band round each claw
            b.tube([(q * .02, -.16, .08), (q * .07, -.28, .15), (q * .13, -.32, .19)], .004, "red_dark", W, 4, level=0); b.ball((q * .02, -.17, .09), .010, "ink", W, 6, 5)
            for u in range(3): b.tube([(q * .045, -.03 + u * .04, .04), (q * .11, -.03 + u * .055, .055), (q * .14, -.02 + u * .06, .008)], .006, "red_dark", W, 4, level=0)
        _shift(b, v, Matrix.Translation((x, y, .87)) @ _rz(t) @ Matrix.Scale(s, 4))
    for i, (x, y) in enumerate(((-.80, .12), (.36, .18), (-.15, -.18))): blob(b, (x, y, .90), .07 + i * .012, "grey", i, .2, 8, 5)
    for x, h in ((-.70, .42), (-.74, .30), (.78, .46), (.33, .36)): b.tube([(x, .14, .87), (x + .03, .15, .87 + h * .35), (x - .02, .13, .87 + h * .7), (x + .02, .14, .87 + h)], [.016, .020, .016, .004], "leaf", W, 5, level=0)
    b.block((0, -.345, 1.70), (.95, .02, .16), "maroon", .006); b.block((0, -.30, 1.65), (.05, .08, .06), "brass", .01); b.text("TODAY'S STAFF", .115, "gold", front(-.357, 0, 1.70), 1)


for _n, _f in (("hotel_limo", hotel_limo), ("hotel_door", hotel_door), ("hotel_keys", hotel_keys), ("hotel_lobsters", hotel_lobsters)): PROPS[_n] = (_f, ())
for _n, _f in (("hotel_trolley", hotel_trolley), ("hotel_service", hotel_service)): PROPS[_n] = (_f, (1, 1))
PROPS["sign_crumpet"] = (lambda b: shop_sign(b, "THE GRAND CRUMPET", "maroon", "gold", 9.0), ())


# ------------------------------------------------------------------ the oil rig
def rig_copter(b):
    """Rescue helicopter, 8.4 m long with its tail, nose at -Y. The door side is -X."""
    secs = [(-2.62, 1.12, .10, .10), (-2.52, 1.14, .38, .34), (-2.2, 1.22, .70, .62), (-1.6, 1.36, .94, .86), (-.8, 1.48, 1.04, 1.02), (.4, 1.52, 1.04, 1.06), (1.2, 1.62, .90, .92), (1.9, 1.84, .56, .56), (2.6, 1.98, .28, .30), (4.6, 2.12, .17, .20), (5.35, 2.18, .13, .16)]
    n = 28
    def paint(i, j):
        a = 360 * (j + 1) / n
        if i in (1, 2, 3) and 14 < a < 166 and not 84 < a < 96: return "navy"
        return "white" if i in (8, 9) and i % 2 else "red_dark" if 200 < a < 340 and i < 8 else "orange"
    _loft(b, secs, paint, n, 2.3)
    for s in (1, -1):
        b.block((s * 1.035, .12, 1.72), (.05, .62, .52), "navy", .03, _ry(-s * 9))
        if s < 0: b.block((-1.05, .12, 1.30), (.03, 1.15, 1.32), "red_dark", .008, _ry(4)); b.block((-1.072, .12, 1.74), (.05, .66, .50), "navy", .02, _ry(9)); b.block((-1.085, .55, 1.25), (.05, .16, .04), "steel", .01)
        b.text("SOS", .50, "white", lambda x, z, s=s: (s * (1.035 - .55 * max(0, (s * -x + .95) - 1.15)), .95 + s * x, 1.42 + z), 1) if s > 0 else None
        b.tube([(s * .98, -1.75, .20), (s * 1.02, -1.55, .10), (s * 1.02, 1.35, .10), (s * 1.02, 1.55, .10)], .055, "charcoal", W, 9, level=0)
        for y in (-.85, .75): b.tube([(s * .55, y, .72), (s * .88, y, .52), (s * 1.02, y, .12)], .042, "charcoal", W, 8, level=0)
        b.block((s * .45, 4.65, 2.14), (.86, .42, .05), "white", .02); b.block((s * .90, 4.72, 2.20), (.05, .52, .52), "red_dark", .02)
    b.block((0, .10, 2.56), (.86, 2.0, .42), "orange", .14); b.block((0, 1.12, 2.55), (.60, .20, .26), "ink", .06); b.block((0, -.92, 2.56), (.58, .10, .22), "ink", .04)
    b.turned([(.17, 2.72), (.12, 2.84), (.075, 2.96), (.075, 3.16)], "steel", 16, (0, .0, 0)); b.turned([(.20, 3.10), (.26, 3.14), (.26, 3.24), (.12, 3.32), (.02, 3.34)], "charcoal", 18)
    for i in range(4):
        v = len(b.verts); b.block((2.05, 0, 3.19), (3.75, .24, .035), "charcoal", .012); b.plain((3.72, 0, 3.212), (.36, .235, .010), "mustard"); b.block((.30, 0, 3.19), (.36, .10, .07), "steel", .02); _shift(b, v, _rz(28 + i * 90))
    b.rings([[(t * k, y, z) for k, y, z in ((.055, 4.72, 2.1), (.055, 5.10 + o, 2.1 + o * .2), (-.055, 5.10 + o, 2.1 + o * .2), (-.055, 4.72, 2.1))] for t, o in ((1, 0),)] + [[(k * .6, y, 3.25) for k, y in ((.055, 5.28), (.055, 5.68), (-.055, 5.68), (-.055, 5.28))]], "white", W, level=0)
    b.turned([(.07, 0), (.08, .02), (.08, .10), (.03, .13)], "steel", 12, (.10, 5.40, 2.72), AX)
    for i in range(4): v = len(b.verts); b.block((0, 0, .36), (.022, .12, .62), "charcoal", .006); _shift(b, v, Matrix.Translation((.20, 5.40, 2.72)) @ _rx(20 + i * 90))
    b.turned([(.10, 0), (.16, .04), (.16, .14)], "charcoal", 16, (0, -1.98, .62), _rx(105)); b.shape(circle(.14, 16), GLOW, lambda x, z, o=0: (x, -2.125, .585 + z))
    b.turned([(.05, 0), (.07, .02), (.06, .08), (.01, .10)], "red", 10, (0, 2.3, 2.21)); b.block((1.22, .1, 2.44), (.52, .16, .14), "steel", .04); b.tube([(1.42, .1, 2.40), (1.42, .1, 1.95)], .010, "ink", W, 4, level=0); b.block((1.42, .1, 1.90), (.05, .05, .12), "red", .015)


def rig_derrick(b, light=False):
    """The drilling tower, 25 m tall on a 7 m square of legs. People walk through underneath; the drill pipe is in the middle."""
    half = lambda z: 3.3 - 2.35 * max(0, z - 3.2) / 18.8
    lv = [3.2, 6.6, 9.9, 13.1, 16.2, 19.2, 22.0]
    for sx in (1, -1):
        for sy in (1, -1):
            b.block((sx * 3.3, sy * 3.3, 1.6), (.46, .46, 3.2), "mustard", .05); b.block((sx * 3.3, sy * 3.3, .10), (.80, .80, .20), "charcoal", .04)
            _bar(b, (sx * 3.3, sy * 3.3, 3.2), (sx * half(22), sy * half(22), 22.0), .15, "red", 4 if light else 8)
    for i, z in enumerate(lv):
        h = half(z); c = "white" if i % 2 else "red"
        for t in (0, 90, 180, 270):
            m = _rz(t); P = lambda x, y, z: tuple(m @ Vector((x, y, z)))
            _bar(b, P(-h, -h, z), P(h, -h, z), .09 if i else .16, c if i else "mustard", 4 if light else 6)
            if i < len(lv) - 1:
                q, z2 = half(lv[i + 1]), lv[i + 1]
                _bar(b, P(-h, -h, z), P(q, -q, z2), .05, "white" if i % 2 == 0 else "red", 4); _bar(b, P(h, -h, z), P(-q, -q, z2), .05, "white" if i % 2 == 0 else "red", 4)
    for t in (0, 90, 180, 270):
        m = _rz(t); v = len(b.verts); b.block((0, -3.3, 2.94), (6.2, .30, .30), "mustard", .04); b.block((0, -3.47, 3.62), (6.9, .05, .10), "white", .015); b.block((0, -3.47, 4.02), (6.9, .06, .06), "white", .015)
        if not light:
            for x in (-3.4, -1.7, 0, 1.7, 3.4): b.plain((x, -3.47, 3.65), (.06, .06, .80), "white")
        _shift(b, v, m)
    for x, y, w, d in ((0, -2.35, 6.9, 2.2), (0, 2.35, 6.9, 2.2), (-2.35, 0, 2.2, 2.5), (2.35, 0, 2.2, 2.5)): b.plain((x, y, 3.20), (w, d, .10), "charcoal")
    b.block((0, 0, 22.2), (2.4, 2.4, .30), "charcoal", .05); b.block((0, 0, 23.0), (1.2, .9, .9), "mustard", .10); b.turned([(.55, -.16), (.62, -.12), (.62, .12), (.55, .16)], "steel", 20, (0, -.62, 23.0), AY)
    for s in (1, -1): _bar(b, (s * 1.1, 1.1, 22.3), (s * .15, .15, 25.0), .05, "red", 4); _bar(b, (s * 1.1, -1.1, 22.3), (s * .15, -.15, 25.0), .05, "red", 4)
    b.ball((0, 0, 25.1), .20, "red", W, 10, 7)
    for x in (-.22, -.08, .08, .22): _bar(b, (x, 0, 11.6), (x, 0, 22.1), .022, "ink", 4)
    b.block((0, 0, 11.1), (.95, .60, 1.2), "mustard", .10); b.block((0, -.31, 11.1), (.60, .03, .22), "ink", .008); b.tube([(0, 0, 10.55), (0, 0, 10.25), (.18, 0, 10.05), (0, 0, 9.85)], .06, "steel", W, 7, level=0); b.block((0, 0, 9.2), (.62, .62, 1.3), "teal", .08); b.turned([(.20, 8.3), (.26, 8.4), (.26, 8.6)], "steel", 14)
    b.turned([(.13, .9), (.13, 8.4)], "steel", 12)
    for z in (2.2, 5.0, 7.2): b.turned([(.17, z), (.19, z + .04), (.19, z + .26), (.17, z + .30)], "charcoal", 12)
    b.turned([(.85, 0), (.90, .04), (.90, .30), (.60, .36), (.52, .40), (.52, .90), (.62, .94), (.62, 1.06), (.2, 1.10)], lambda i, j: "red" if i in (0, 1, 2) else "steel", 24)
    for i in range(8): a = i * math.pi / 4; b.turned([(.04, 1.05), (.04, 1.12)], "charcoal", 6, (.50 * math.cos(a), .50 * math.sin(a), 0))
    if not light:        # a spare rack of drill pipe leaning in one corner
        for i in range(6): _bar(b, (-2.3 + i * .24, 2.7, 3.26), (-1.55 + i * .14, 1.55, 13.0), .065, "steel" if i % 2 else "grey", 6)


def rig_crane(b):
    """Pedestal crane, cab 5 m up, its boom reaches 13 m towards -Y. Only the pedestal is in the way."""
    b.turned([(1.15, 0), (1.15, .18), (.80, .22), (.80, 4.2), (1.05, 4.4), (1.15, 4.5), (1.15, 4.7)], "mustard", 26); b.turned([(.825, 1.2), (.83, 1.22), (.83, 1.7), (.825, 1.72)], "ink", 26)
    b.block((0, .35, 4.86), (2.3, 3.2, .30), "charcoal", .06); b.block((-.45, 1.15, 5.65), (1.25, 1.5, 1.30), "mustard", .12); b.block((-.45, 1.92, 5.60), (.9, .06, .8), "ink", .02); b.turned([(.12, 6.2), (.12, 6.9), (.15, 6.95)], "charcoal", 10, (-.75, 1.3, 0))
    b.block((.72, -.45, 5.72), (.95, 1.35, 1.40), "white", .10); b.block((.72, -1.14, 5.85), (.78, .05, .85), "navy", .02); b.block((1.205, -.45, 5.90), (.05, .95, .70), "navy", .02); b.block((.72, -.45, 6.46), (1.05, 1.5, .10), "red", .03); b.turned([(.06, 0), (.08, .02), (.06, .12)], "orange", 10, (.72, -.2, 6.5))
    p, q = Vector((-.35, -.9, 5.1)), Vector((-.35, -13.0, 11.6)); d = (q - p).normalized(); u = Vector((1, 0, 0)); w = d.cross(u); L = (q - p).length
    k = lambda t: .42 if .12 < t < .8 else .18 + .24 * min(t / .12, (1 - t) / .2)
    pt = lambda t, a, c: tuple(p + d * (L * t) + u * (a * k(t)) + w * (c * k(t)))
    ts = [i / 13 for i in range(14)]
    for a in (1, -1):
        for c in (1, -1): b.tube([pt(t, a, c) for t in ts], .055, "red", W, 5, level=0)
    for i in range(13):
        z = 1 if i % 2 else -1
        for a in (1, -1): _bar(b, pt(ts[i], a, z), pt(ts[i + 1], a, -z), .028, "white", 4)
        for c in (1, -1): _bar(b, pt(ts[i], z, c), pt(ts[i + 1], -z, c), .028, "white", 4)
    for s in (1, -1): _bar(b, (-.35 + s * .5, 1.0, 5.0), (-.35 + s * .1, 1.4, 8.4), .07, "red", 6); _bar(b, (-.35 + s * .06, 1.4, 8.4), (-.35 + s * .10, -12.4, 11.5), .022, "ink", 4)
    b.turned([(.30, -.08), (.36, -.06), (.36, .06), (.30, .08)], "steel", 16, (-.35, -13.05, 11.55), AX); _bar(b, (-.35, -13.4, 11.5), (-.35, -13.4, 6.3), .020, "ink", 4); b.block((-.35, -13.4, 6.05), (.34, .22, .55), "mustard", .05); b.tube([(-.35, -13.4, 5.8), (-.35, -13.4, 5.6), (-.19, -13.4, 5.42), (-.35, -13.4, 5.26), (-.50, -13.4, 5.40)], .045, "steel", W, 7, level=0)


def rig_valves(b, light=False):
    """A wellhead: pipes, flanges and red handwheels. 1.5 m wide, 2 m tall."""
    n = 10 if light else 18
    b.turned([(.42, 0), (.44, .02), (.44, .16), (.24, .18), (.20, .22), (.20, .52), (.32, .54), (.32, .64), (.17, .66), (.17, 1.28), (.28, 1.30), (.28, 1.40), (.14, 1.42), (.14, 1.62), (.20, 1.64), (.20, 1.74), (.04, 1.78)], lambda i, j: "charcoal" if i in (0, 1, 2) else "steel" if i in (6, 7, 11, 12, 15, 16) else "teal", n)
    b.block((0, 0, .95), (.44, .40, .34), "teal", .06)
    for s in (1, -1):
        b.turned([(.11, 0), (.11, .30), (.19, .31), (.19, .39), (.11, .40), (.11, .52)], lambda i, j: "steel" if i in (1, 2, 3) else "teal", n, (s * .14, 0, .95), _ry(s * 90))
    _pipe(b, [(.62, 0, .95), (.80, 0, .95), (.80, 0, 0)], .10, "teal", n // 2 + 3); _pipe(b, [(-.62, 0, .95), (-.80, 0, .95), (-.80, 0, 2.0), (-.80, .5, 2.0)], .10, "teal", n // 2 + 3)
    def hand(at, m, r):
        ring(b, r, .022, "red", at, m, 12 if light else 22, 6)
        for i in range(3): a = i * math.pi / 3; b.tube([tuple(Vector(at) + m @ Vector((r * math.cos(a), r * math.sin(a), 0))), tuple(Vector(at) - m @ Vector((r * math.cos(a), r * math.sin(a), 0)))], .014, "red", W, 5, level=0)
    hand((0, 0, 1.93), Matrix(), .22); _bar(b, (0, 0, 1.74), (0, 0, 1.96), .025, "steel", 7); hand((0, -.42, .95), _rx(90), .19); _bar(b, (0, -.18, .95), (0, -.45, .95), .025, "steel", 7); hand((.38, -.30, .95), _rx(90), .13); _bar(b, (.38, -.10, .95), (.38, -.32, .95), .022, "steel", 7)
    b.turned([(.10, -.03), (.115, -.02), (.115, .03), (.10, .04)], "brass", n, (0, -.24, 1.36), AY); b.shape(circle(.09, 14), "cream", front(-.281, 0, 1.36)); b.plain((.02, -.284, 1.385), (.012, .004, .07), "red")
    b.block((-.80, -.115, 1.45), (.30, .02, .16), "mustard", .005); b.text("HOT!", .11, "ink", front(-.127, -.80, 1.45), 1)


def rig_fryer(b):
    """What the platform is really for: a deep fryer the size of a car, 3 m wide. Baskets of chips hang above the oil."""
    b.block((0, 0, .50), (3.0, 1.5, .76), "steel", .05); b.plain((0, 0, .06), (2.8, 1.3, .12), "charcoal"); b.block((0, .72, 1.45), (3.0, .10, 1.30), "steel", .02); b.block((0, .45, 2.18), (3.1, .70, .20), "steel", .05)
    for x in (-.74, .74):
        b.rings([[(x + sx * w, sy * d - .05, z) for sx, sy in ((1, -1), (1, 1), (-1, 1), (-1, -1))] for w, d, z in ((.70, .60, .88), (.70, .60, .96), (.64, .54, .96), (.64, .54, .91))], "charcoal", W, level=0); b.plain((x, -.05, .915), (1.27, 1.07, .02), "mustard")
        for i in range(12): a = i * 2.4 + x; r = .10 + .036 * i; b.ball((x + r * 1.1 * math.cos(a), -.05 + r * .95 * math.sin(a), .925), (.04 + .02 * (i % 3), .04 + .02 * (i % 3), .02), "straw", W, 7, 4)
        z = 1.32 if x < 0 else 1.02
        for sx in (1, -1):
            for sy in (1, -1): _bar(b, (x + sx * .30, -.05 + sy * .22, z), (x + sx * .34, -.05 + sy * .26, z + .30), .012, "ink", 4)
        for h, w, d in ((0, .30, .22), (.15, .32, .24), (.30, .34, .26)):
            for sy in (1, -1): _bar(b, (x - w, -.05 + sy * d, z + h), (x + w, -.05 + sy * d, z + h), .012, "ink", 4)
            for sx in (1, -1): _bar(b, (x + sx * w, -.05 - d, z + h), (x + sx * w, -.05 + d, z + h), .012, "ink", 4)
        b.plain((x, -.05, z + .01), (.60, .44, .012), "ink")
        for i in range(26): v = len(b.verts); b.plain((0, 0, 0), (.055, .055, .34 + .1 * (i % 3)), "mustard" if i % 3 else "gold"); _shift(b, v, Matrix.Translation((x - .22 + (i % 6) * .088, -.20 + (i // 6) * .075, z + .22 + .03 * (i % 4))) @ _ry(-24 + i * 37 % 50) @ _rx(-20 + i * 23 % 42))
        _bar(b, (x, -.31, z + .30), (x, -.92, z + .46), .018, "ink", 6); b.block((x, -.95, z + .47), (.06, .22, .06), "red", .02, _rx(-14)); _bar(b, (x, .20, z + .30), (x, .30, 2.10), .012, "steel", 5)
    for x in (-1.1, -.37, .37, 1.1): b.turned([(.07, 0), (.08, .02), (.06, .05)], "red", 14, (x, -.752, .62), _rx(90))
    b.block((0, -.765, .34), (1.7, .02, .22), "red", .006); b.text("EXTRA CRISPY", .19, "cream", front(-.778, 0, .34), 1); b.turned([(.17, 2.27), (.17, 3.1)], "steel", 16, (0, .45, 0))
    b.block((-1.20, .655, 1.62), (.34, .03, .26), "ink", .01); b.text("190", .15, "red", front(.638, -1.20, 1.62), 1)


def rig_flare(b):
    """Flare boom: starts on the edge of the deck and leans out over the sea towards -Y, with a big gas flame at 13 m."""
    p, q = Vector((0, 0, .62)), Vector((0, -10.0, 9.4)); d = (q - p).normalized(); u = Vector((1, 0, 0)); w = d.cross(u); L = (q - p).length; ts = [i / 9 for i in range(10)]
    pt = lambda t, a, c: tuple(p + d * (L * t) + u * (a * (.75 - .5 * t)) + w * (c * (.65 - .43 * t)))
    for a, c in ((1, -1), (-1, -1), (0, 1)): b.tube([pt(t, a, c) for t in ts], .06, "steel", W, 5, level=0)
    for i in range(9):
        for (a, c), (e, f) in (((1, -1), (-1, -1)), ((-1, -1), (0, 1)), ((0, 1), (1, -1))): _bar(b, pt(ts[i], a, c), pt(ts[i + 1], e, f), .03, "white", 4); _bar(b, pt(ts[i], a, c), pt(ts[i], e, f), .03, "white", 4)
    b.tube([tuple(p + d * (L * t)) for t in (0, .5, 1.0)] + [(0, -10.4, 10.2), (0, -10.4, 10.7)], .13, "red", W, 9, level=0); b.turned([(.20, 10.5), (.34, 10.8), (.38, 11.15), (.33, 11.15), (.28, 10.9)], "charcoal", 18, (0, -10.4, 0)); b.block((0, .1, .13), (1.9, .9, .26), "charcoal", .04); b.block((0, .1, .40), (.7, .6, .5), "red", .05)
    for i, (x, y, z, r, h, c) in enumerate(((0, 0, 11.0, .42, 3.4, "orange"), (.22, -.10, 11.0, .30, 2.4, "red"), (-.24, .08, 11.0, .28, 2.0, "red"), (.02, -.16, 11.05, .27, 2.5, GLOW), (-.05, .20, 11.0, .24, 1.8, "mustard"))):
        b.rings([[(x + r * k * math.cos(t) + .22 * math.sin(j * .8 + i) * (j / 7), -10.4 + y + r * k * math.sin(t) - .50 * (j / 7) ** 2, z + h * j / 7) for t in [2 * math.pi * m / 10 for m in range(10)]] for j, k in enumerate((.55, .95, 1.1, 1.0, .78, .50, .24, .03))], c, W, level=0)


for _n, _f in (("rig_copter", rig_copter), ("rig_crane", rig_crane), ("rig_fryer", rig_fryer), ("rig_flare", rig_flare)): PROPS[_n] = (_f, ())
for _n, _f in (("rig_derrick", rig_derrick), ("rig_valves", rig_valves)): PROPS[_n] = (_f, (1, 1))
PROPS["sign_rig"] = (lambda b: shop_sign(b, "DEEP FRY PLATFORM", "orange", "white", 8.0), ())


# ------------------------------------------------------------------ the submarine
def sub_scout(b):
    """The Gherkin: a green two-seat mini submarine with a glass bubble, 3.9 m long, nose at -Y."""
    n = 28; bump = lambda i, j: 1 + (.028 if (i * 3 + j * 5) % 7 == 0 else 0)
    prof = [(-1.62, .60), (-1.45, .74), (-1.10, .86), (-.55, .93), (.1, .92), (.7, .84), (1.2, .68), (1.65, .44), (1.90, .24), (1.98, .10)]
    b.rings([[(r * bump(i, j) * math.cos(2 * math.pi * j / n), y, 1.12 + r * bump(i, j) * math.sin(2 * math.pi * j / n)) for j in range(n)] for i, (y, r) in enumerate(prof)], lambda i, j: "leaf" if (j // 2) % 2 else "leaf_dark", W, level=0)
    ring(b, .665, .07, "gold", (0, -1.60, 1.12), _rx(90), 32, 8); b.rings([[(r * math.cos(2 * math.pi * j / 26), y, 1.12 + r * math.sin(2 * math.pi * j / 26)) for j in range(26)] for y, r in ((-1.58, .62), (-1.80, .59), (-2.02, .45), (-2.15, .24), (-2.18, .03))], "glass", W, level=0)
    b.rings([[(.40 * k * math.cos(t), .10 + .52 * k * math.sin(t), z) for t in [2 * math.pi * i / 22 for i in range(22)]] for z, k in ((1.90, 1.12), (2.10, 1.0), (2.36, .96), (2.42, 1.06), (2.48, 1.0))], lambda i, _: "gold" if i > 1 else "leaf_dark", W, level=0); b.turned([(.25, 2.48), (.27, 2.53), (.18, 2.58), (.02, 2.60)], "brass", 18, (0, .10, 0))
    _pipe(b, [(.16, .42, 2.44), (.16, .42, 3.05), (.16, .20, 3.05)], .042, "steel", 9, .10); b.shape(circle(.032, 10), "navy", front(.197, .16, 3.05))
    for s in (1, -1):
        for y in (-.35, .45): r = .925 if y < 0 else .885; b.turned([(.19, -.03), (.205, 0), (.19, .05)], "gold", 20, (s * r, y, 1.26), _ry(s * 90)); b.turned([(.145, 0), (.145, .058), (.02, .070)], "navy", 18, (s * r, y, 1.26), _ry(s * 90))
        b.block((s * 1.06, -.80, .92), (.56, .40, .05), "gold", .02, _ry(s * 10)); b.block((s * .46, 1.62, 1.12), (.72, .42, .06), "gold", .02); b.block((s * .50, -.05, .10), (.14, 2.4, .13), "charcoal", .04)
        for y in (-.75, .65): _pipe(b, [(s * .50, y, .12), (s * .46, y, .42)], .05, "charcoal", 8)
        b.turned([(.09, 0), (.14, .09), (.14, .15), (.12, .16)], "charcoal", 16, (s * .60, -1.42, .52), _rx(90)); b.shape(circle(.115, 16), GLOW, front(-1.583, s * .60, .52))
        b.text("GHERKIN", .24, "cream", lambda x, z, s=s: (s * (.022 + math.sqrt(max(.01, .955 ** 2 - (z - .37) ** 2))), s * x, .75 + z), 1)
    b.block((0, 1.60, 1.60), (.06, .42, .70), "gold", .02); b.block((0, 1.60, .66), (.06, .42, .60), "gold", .02); b.turned([(.09, -.03), (.10, .02), (.06, .14), (.01, .18)], "brass", 12, (0, 2.00, 1.12), _rx(-90))
    for i in range(4): m = Matrix.Translation(Vector((0, 2.06, 1.12))) @ _ry(i * 90); b.block(m @ Vector((0, 0, .24)), (.17, .03, .34), "brass", .010, _ry(i * 90) @ _rz(28))
    b.rings([[(x, y, z) for x, y in ((-.04, 1.88), (.04, 1.88), (.04, 1.94), (-.04, 1.94))] for z in (1.30, 1.31)], "leaf", W, level=0)


def _torpedo(b, y0, x, z, color, n=18):
    v = len(b.verts); b.turned([(.02, -1.62), (.12, -1.58), (.20, -1.42), (.235, -1.20), (.235, 1.05), (.17, 1.42), (.09, 1.60)], lambda i, j: color if i < 3 else "leaf" if i == 3 else "leaf_dark", n, (0, 0, 0), _rx(-90))
    for y in (-1.02, -.94, .9): b.turned([(.237, -.015), (.243, 0), (.237, .015)], "gold", n, (0, y, 0), AY)
    for i in range(4): m = _ry(45 + i * 90); b.block(m @ Vector((0, 1.42, .20)), (.025, .30, .22), "gold", .006, m)
    b.turned([(.05, 0), (.05, .10)], "brass", 8, (0, 1.58, 0), _rx(-90))
    for i in range(3): m = _ry(i * 120); b.block(m @ Vector((0, 1.65, .10)), (.09, .02, .16), "brass", .006, m @ _rz(25))
    _shift(b, v, Matrix.Translation((x, y0, z)))


def sub_torpedo(b, light=False):
    """Three pickle torpedoes on their rack, 3.3 m along Y, 1.25 m wide, 1.6 m tall."""
    for x, z, c in ((-.29, .42, "red"), (.29, .42, "red"), (0, 1.08, "mustard")): _torpedo(b, 0, x, z, c, 10 if light else 18)
    for y in (-.95, .85):
        for s in (1, -1): b.block((s * .60, y, .62), (.09, .12, 1.24), "steel", .02); b.plain((s * .60, y, .02), (.22, .24, .04), "charcoal")
        b.block((0, y, .14), (1.20, .12, .09), "steel", .02); b.block((0, y, .80), (1.20, .12, .07), "steel", .02)
        for x, z in ((-.29, .185), (.29, .185), (0, .845)): b.plain((x, y, z + .01), (.30, .14, .05), "red_dark")
    for s in (1, -1): b.plain((s * .60, -.05, 1.20), (.05, 1.75, .05), "mustard"); b.text("THIS WAY UP", .15, "cream", lambda x, z, s=s: (s * (.29 + .238), s * x, .42 + z), 1) if not light else None


def sub_tubes(b):
    """The torpedo tubes: a bulkhead 3.2 m wide and 2.7 m tall with four round doors, one of them open. Stands against a wall at +Y."""
    b.block((0, .22, 1.35), (3.20, .30, 2.70), "steel", .04); b.plain((0, .06, .05), (3.1, .1, .10), "charcoal")
    for x in (-1.5, 1.5):
        for z in (.25, .75, 1.35, 1.95, 2.45): b.ball((x, .065, z), .028, "charcoal", W, 7, 5)
    for i, (x, z) in enumerate(((-.72, 1.95), (.72, 1.95), (-.72, .80), (.72, .80))):
        b.turned([(.52, 0), (.54, .03), (.54, .10), (.46, .13), (.40, .13)], "brass", 26, (x, .08, z), _rx(90)); lid = i == 3
        if lid: b.shape(circle(.42, 22), "ink", front(-.052, x, z)); b.turned([(.20, 0), (.235, -.02)], "leaf_dark", 16, (x, -.03, z), _rx(90)); b.turned([(.235, -.02), (.20, .12), (.10, .20), (.02, .22)], "red", 16, (x, -.03, z), _rx(90))
        v = len(b.verts); b.turned([(.42, 0), (.44, .03), (.44, .08), (.34, .13), (.16, .16), (.02, .165)], "red" if i % 3 == 0 else "teal", 26, (0, 0, 0), _rx(90)); ring(b, .21, .022, "gold", (0, -.25, 0), _rx(90), 20, 6); b.turned([(.04, .15), (.04, .26)], "steel", 9, (0, 0, 0), _rx(90))
        for k in range(2): m = _ry(k * 90 + 20); _bar(b, tuple(m @ Vector((-.21, -.25, 0))), tuple(m @ Vector((.21, -.25, 0))), .014, "gold", 5)
        _shift(b, v, Matrix.Translation((x, -.05, z)) if not lid else Matrix.Translation((x + .56, -.09, z)) @ _rz(100) @ Matrix.Translation((-.44, 0, 0)))
        b.block((x, -.03, z + .57), (.24, .03, .16), "cream", .006); b.text(str(i + 1), .15, "ink", front(-.047, x, z + .565), 1)
    b.block((0, .03, 1.38), (.26, .10, .60), "mustard", .02); b.ball((0, -.04, 1.55), .045, "red", W, 10, 7); b.ball((0, -.04, 1.38), .045, "leaf", W, 10, 7); _pipe(b, [(0, .03, 1.70), (0, .03, 2.68)], .05, "red", 9); _pipe(b, [(-1.36, .02, 0), (-1.36, .02, 2.68)], .045, "teal", 9)


def sub_engine(b):
    """One of the two diesel engines, 3.6 m along Y, 1.3 m wide, 1.95 m tall."""
    b.plain((0, 0, .08), (1.30, 3.60, .16), "charcoal"); extrude(b, [(-1.55, .16), (-1.55, .85), (-1.45, .95), (1.45, .95), (1.55, .85), (1.55, .16)], -.52, .52, "teal", .05); b.block((0, 0, 1.12), (.72, 2.9, .36), "leaf_dark", .06)
    for i in range(6):
        y = -1.20 + i * .48; b.turned([(.17, 1.28), (.18, 1.30), (.18, 1.46), (.13, 1.50), (.02, 1.51)], "steel", 14, (0, y, 0)); b.turned([(.035, 1.5), (.035, 1.60), (.055, 1.61), (.055, 1.66)], "red" if i % 2 else "gold", 8, (0, y, 0))
        for s in (1, -1): b.block((s * .535, y, .58), (.03, .34, .40), "steel", .01); b.ball((s * .555, y, .58), .035, "brass", W, 8, 5)
        _pipe(b, [(.15, y, 1.38), (.44, y, 1.38), (.44, y, 1.62)], .045, "red_dark", 7, .1)
    b.tube([(.44, -1.40, 1.70), (.44, 1.35, 1.70)], .12, "red_dark", W, 12, level=0); _pipe(b, [(.44, 1.25, 1.70), (.44, 1.55, 1.70), (.44, 1.55, 1.95)], .10, "red_dark", 10)
    b.turned([(.40, 0), (.62, .02), (.62, .14), (.40, .16)], "red", 28, (0, -1.60, .72), _rx(90)); b.turned([(.10, .1), (.10, .24), (.02, .25)], "steel", 12, (0, -1.60, .72), _rx(90))
    for i in range(6): a = i * math.pi / 3; b.turned([(.07, .162), (.07, .168)], "ink", 10, (.34 * math.cos(a), -1.60, .72 + .34 * math.sin(a)), _rx(90))
    b.block((-.42, -.9, 1.42), (.10, .60, .40), "ink", .02)
    for i, c in enumerate(("cream", "cream", "red")): b.turned([(.075, 0), (.08, .012), (.07, .02)], c, 14, (-.468, -1.08 + i * .18, 1.46), _ry(-90))
    for s in (1, -1): b.text("DILL-O-MATIC 2000", .20, "cream", lambda x, z, s=s: (s * .524, s * x, .27 + z), 1)


def sub_periscope(b):
    """The periscope, from the floor plate to the ceiling at 3 m."""
    b.turned([(.55, 0), (.58, .02), (.58, .06), (.50, .08)], "charcoal", 24); b.turned([(.40, .081), (.40, .086)], "mustard", 20); b.turned([(.115, .95), (.13, .97), (.13, 2.55), (.20, 2.57), (.20, 2.70), (.13, 2.72), (.13, 2.90), (.34, 2.92), (.34, 3.0)], lambda i, j: "brass" if i in (3, 4, 5) else "charcoal" if i > 6 else "steel", 20)
    b.block((0, 0, 1.52), (.34, .32, .52), "gold", .06); b.block((0, -.19, 1.60), (.24, .10, .15), "ink", .03); b.turned([(.045, 0), (.06, .05), (.06, .07), (.045, .07)], "ink", 12, (.06, -.235, 1.60), _rx(90)); b.turned([(.045, 0), (.06, .05), (.06, .07), (.045, .07)], "ink", 12, (-.06, -.235, 1.60), _rx(90))
    for s in (1, -1): _pipe(b, [(s * .16, 0, 1.40), (s * .40, 0, 1.40)], .028, "steel", 8); _pipe(b, [(s * .30, 0, 1.40), (s * .52, 0, 1.40)], .042, "red", 10)
    ring(b, .20, .018, "red", (0, 0, 1.12), None, 20, 6)
    for i in range(3): a = i * math.pi / 3; _bar(b, (.2 * math.cos(a), .2 * math.sin(a), 1.12), (-.2 * math.cos(a), -.2 * math.sin(a), 1.12), .012, "red", 5)


def sub_bunks(b, light=False):
    """Three bunks above each other, 2 m along X, 0.8 m deep, 2.2 m tall. The curtain of the middle one is closed."""
    for sx in (1, -1):
        for sy in (1, -1): b.block((sx * .98, sy * .37, 1.10), (.07, .07, 2.20), "steel", .015)
    for i, (z, c) in enumerate(((.38, "navy"), (1.08, "red_dark"), (1.78, "olive"))):
        b.block((0, 0, z), (1.96, .78, .06), "wood_dark", .015); b.block((0, 0, z + .10), (1.86, .70, .14), "white", .04); b.block((.22, -.01, z + .165), (1.36, .73, .09), c, .035); b.block((-.70, .02, z + .20), (.36, .50, .10), "cream", .04); b.block((-.42, -.01, z + .20), (.14, .735, .05), "white", .02); b.plain((.2, -.385, z + .24), (1.3, .02, .03), "steel")
    if not light:
        n = 26; b.rings([[(-.93 + 1.32 * k / n, -.40 + .025 * math.sin(k * 1.5) - (.012 if q else 0), z) for q, ks in ((0, range(n + 1)), (1, range(n, -1, -1))) for k in ks] for z in (1.10, 1.72)], "teal", W, level=0); _bar(b, (-.98, -.40, 1.74), (.98, -.40, 1.74), .014, "brass", 6)
        for z in (.5, .8, 1.2, 1.5, 1.9): _bar(b, (.70, -.43, z), (.94, -.43, z), .014, "steel", 5)
        for x in (.70, .94): _bar(b, (x, -.43, .1), (x, -.43, 2.1), .016, "steel", 6)
        b.block((.45, -.02, 2.02), (.30, .22, .16), "maroon", .04); b.ball((-.62, -.05, .72), (.10, .09, .10), "tan", W, 12, 8); b.ball((-.62, -.13, .72), .03, "ink", W, 7, 5)


def sub_sail(b):
    """The conning tower for on top of the hull: 5 m along Y, 1.6 m wide, 3.4 m tall, with masts to 5.6 m. The bow side is -Y."""
    n = 26; out = lambda k, z: [(k * .80 * math.copysign(abs(math.sin(t)) ** .8, math.sin(t)), -2.35 * k * math.cos(t) * (1.0 if math.cos(t) > 0 else 1.08) + z * .10, z) for t in [2 * math.pi * i / n for i in range(n)]]
    def skin(y, z, s): k = 1.0 + .04 * max(0, 1 - z / 2.7); c = (y - z * .10) / (2.35 * k); c = c / 1.08 if c > 0 else c; return (s * (.80 * k * max(.02, 1 - c * c) ** .4 + .022), y, z)
    b.rings([out(1.06, -.6), out(1.04, 0), out(1.0, 2.7), out(1.05, 2.85), out(1.05, 3.05), out(.98, 3.10)], lambda i, _: "orange" if i > 2 else "mustard", W, level=0); b.rings([out(.90, 3.09), out(.90, 3.13)], "charcoal", W, level=0)
    for s in (1, -1):
        b.block((s * 1.25, -.85, 1.7), (1.25, .95, .10), "orange", .04); b.text("PICKLE", .85, "leaf_dark", lambda x, z, s=s: skin(s * x + .15, .95 + z, s), 1)
        for y in (-1.3, -.6, .1): b.turned([(.17, -.02), (.19, .01), (.17, .05)], "brass", 16, (s * (.765 if y < -1 else .81), y + .2, 2.2), _ry(s * 90)); b.turned([(.13, 0), (.13, .055)], GLOW, 14, (s * (.765 if y < -1 else .81), y + .2, 2.2), _ry(s * 90))
        _pipe(b, [(s * .72, -1.2, 3.05), (s * .72, -1.2, 3.75), (s * .72, 1.6, 3.75), (s * .72, 1.6, 3.05)], .03, "white", 7, .1); _bar(b, (s * .72, .2, 3.05), (s * .72, .2, 3.75), .025, "white", 6)
    _pipe(b, [(.15, -.2, 3.0), (.15, -.2, 5.6), (.15, -.62, 5.6)], .075, "steel", 10, .16); b.shape(circle(.055, 10), "navy", front(-.623, .15, 5.6)); _pipe(b, [(-.18, .45, 3.0), (-.18, .45, 4.9)], .055, "steel", 9); b.block((-.18, .45, 5.0), (1.1, .16, .22), "red", .05); _bar(b, (0, 1.5, 3.0), (0, 1.5, 5.3), .02, "ink", 5); b.block((0, 1.80, 5.05), (.015, .58, .36), "leaf", .004)
    b.turned([(.09, 3.1), (.12, 3.13), (.12, 3.30), (.04, 3.36)], GLOW, 12, (0, -1.7, 0))


for _n, _f in (("sub_scout", sub_scout), ("sub_tubes", sub_tubes), ("sub_engine", sub_engine), ("sub_periscope", sub_periscope), ("sub_sail", sub_sail)): PROPS[_n] = (_f, ())
for _n, _f in (("sub_torpedo", sub_torpedo), ("sub_bunks", sub_bunks)): PROPS[_n] = (_f, (1, 1))
PROPS["sign_pickle"] = (lambda b: shop_sign(b, "THE YELLOW PICKLE", "leaf_dark", "mustard", 7.0), ())


# ------------------------------------------------------------------ the cheese cave
def cheese_mine_cart(b):
    """The royal mine cart: 2.3 m along Y, nose at -Y, on 0.8 m rails. A cheese lamp in front, a crown behind the seat."""
    b.rings([[(sx * w, sy * d + o, z) for sx, sy in ((1, -1), (1, 1), (-1, 1), (-1, -1))] for w, d, o, z in ((.40, .74, 0, .36), (.58, 1.08, 0, 1.02), (.51, 1.01, 0, 1.02), (.42, .80, 0, .50))], "teal", W, level=0); b.block((0, 0, .32), (.62, 1.70, .12), "ink", .03)
    for s in (1, -1):
        b.tube([(s * .59, -1.10, 1.03), (s * .59, 1.10, 1.03)], .040, "gold", W, 8, level=0); b.tube([(-.59, s * 1.10, 1.03), (.59, s * 1.10, 1.03)], .040, "gold", W, 8, level=0)
        for y in (-.58, .58): b.turned([(.21, -.05), (.21, .03), (.26, .04), (.26, .06)], "steel", 20, (s * .42, y, .21), _ry(-s * 90)); b.turned([(.06, -.07), (.06, -.04)], "gold", 10, (s * .42, y, .21), _ry(-s * 90))
        for y in (-.62, 0, .62): b.block((s * .505, y, .70), (.05, .07, .66), "gold", .012, _ry(s * 15))
    b.block((0, .50, .72), (.80, .62, .16), "maroon", .06); b.block((0, .87, 1.31), (.84, .16, .74), "maroon", .07); b.block((0, .985, 1.37), (.92, .07, .64), "gold", .03)
    for i in range(5): x = -.36 + i * .18; b.turned([(.075, 0), (.05, .10), (.004, .25 + (.09 if i == 2 else 0))], "gold", 8, (x, .985, 1.66)); b.ball((x, .985, 1.93 + (.09 if i == 2 else 0)), .035, "red" if i % 2 else "teal", W, 8, 6)
    b.rings([[(x, y, z) for x, y in ((-.24, -1.10), (.24, -1.10), (0, -.66))] for z in (1.10, 1.115, 1.40, 1.415)], lambda i, j: "gold" if i == 1 else "mustard", W, level=0); b.turned([(.10, 0), (.15, .05), (.15, .09), (.13, .10)], "brass", 18, (0, -1.10, 1.26), _rx(90)); b.shape(circle(.128, 18), GLOW, front(-1.202, 0, 1.26))
    _pipe(b, [(.44, .05, .70), (.44, -.08, 1.24)], .022, "steel", 7); b.ball((.44, -.085, 1.28), .05, "red", W, 10, 7); b.block((0, -1.16, .52), (.46, .12, .16), "charcoal", .04)


def cheese_shelf(b, light=False):
    """A ripening rack with twelve huge cheese wheels, 3 m wide, 0.8 m deep, 2.9 m tall."""
    n = 14 if light else 26; tone = ("mustard", "gold", "red_dark", "orange", "cream", "mustard", "leaf_dark")
    for x in (-1.46, 0, 1.46):
        for y in (-.32, .32): b.block((x, y, 1.42), (.11, .11, 2.84), "wood_dark", .02) if not light else b.plain((x, y, 1.42), (.11, .11, 2.84), "wood_dark")
    for j, z in enumerate((.28, 1.13, 1.98)):
        b.plain((0, -.24, z), (3.04, .22, .07), "wood"); b.plain((0, .20, z), (3.04, .30, .07), "wood"); b.plain((0, -.40, z), (3.08, .05, .11), "wood_dark")
        for i in range(4):
            k = (i * 3 + j * 5) % 7; x = -1.10 + i * .73; x += .04 if i in (0, 2) else -.04; r = .315 - .02 * (k % 3); c = tone[k]; m = _rx(90) @ _rz(k * 20)
            b.turned([(r * .93, -.24), (r, -.20), (r, .20), (r * .93, .24)], lambda q, h, c=c: c, n, (x, -.02, z + .035 + r), m)
            if light: continue
            at = Vector((x, -.262, z + .035 + r)); b.shape(circle(r * .42, 16), "cream" if c != "cream" else "maroon", front(-.264, x, at.z)); b.shape(burst(r * .22, 5, .45), "red" if c != "red_dark" else "gold", front(-.267, x, at.z))
            for h in range(4): a = h * 1.7 + k; b.shape(circle(.024 + .008 * (h % 2), 9), "brass" if c != "cream" else "tan", front(-.264, x + r * .70 * math.cos(a), at.z + r * .70 * math.sin(a)))
    b.block((0, 0, 2.86), (3.14, .86, .08), "wood", .02)


def cheese_fall(b):
    """Melted cheese running out of the rock: 3 m wide, 6 m tall, against a wall at +Y. Its pool is on the floor in front."""
    n = 18; rs = []
    for j in range(15):
        t = j / 14; z = 6.0 * (1 - t) + .04; y = .55 - .62 * min(1, t * 6) ** .5 - .30 * t; w = 1.05 + .16 * math.sin(t * 7) + .28 * t ** 2
        rs.append([(-w + 2 * w * i / n, y - .13 * abs(math.sin(i * math.pi / n * 4.0 + .4 * math.sin(t * 5))) - .05 * math.sin(i * 1.7 + t * 9), z) for i in range(n + 1)] + [(w, .70, z), (-w, .70, z)])
    b.rings(rs, lambda i, j: GLOW if j in (4, 13) and i > 0 else "gold" if (j + i // 4) % 3 else "mustard", W, level=0)
    for i, (x, h) in enumerate(((-1.22, 3.2), (1.30, 2.6), (-1.38, 1.7), (1.18, 4.4))): b.rings([[(x + r * math.cos(a), .30 + r * math.sin(a), z) for a in [2 * math.pi * k / 10 for k in range(10)]] for r, z in ((.05, h), (.10, h + .10), (.075, h + .5), (.085, h + 1.1), (.06, h + 1.5))], "mustard", W, level=0)
    b.rings([[(k * (1.75 + .14 * math.sin(a * 3 + 1)) * math.cos(a), -.55 + k * (1.05 + .10 * math.sin(a * 4)) * math.sin(a), z) for a in [2 * math.pi * i / 30 for i in range(30)]] for k, z in ((1.0, 0), (1.02, .05), (.95, .11), (.80, .13))], "gold", W, level=0)
    for i in range(9): a = i * 2.4; q = .3 + .13 * i; b.ball((q * 1.1 * math.cos(a), -.72 + q * .55 * math.sin(a), .13), (.13 + .03 * (i % 3), .13 + .03 * (i % 3), .07), "mustard" if i % 2 else GLOW, W, 10, 6)


def cheese_king(b):
    """Statue of King Brie the First: a mouse on a cheese pedestal with a crown and a fork for a sceptre. 3.6 m tall."""
    b.turned([(1.02, 0), (1.05, .04), (1.05, .30), (.92, .34), (.92, .84), (.96, .88), (.96, .98), (.90, 1.0)], lambda i, j: "teal" if i < 3 else "mustard" if i == 3 else "gold", 30)
    for i in range(9): a = i * 2 * math.pi / 9 + .35; r = .09 + .05 * (i % 3); q = Vector((0, 0, 1)).rotation_difference(Vector((math.cos(a), math.sin(a), 0))).to_matrix().to_4x4(); b.turned([(r, -.03), (r * 1.05, .012), (r * .75, .018), (r * .7, -.01)], "brass", 12, (.915 * math.cos(a), .915 * math.sin(a), .48 + .08 * (i % 3)), q)
    b.block((0, -1.03, .17), (.92, .04, .18), "gold", .01); b.text("KING BRIE I", .13, "ink", front(-1.053, 0, .17), 1)
    b.rings([[(w * math.cos(a), .02 + d * math.sin(a), z) for a in [2 * math.pi * k / 26 for k in range(26)]] for w, d, z in ((.50, .44, 1.0), (.60, .54, 1.25), (.58, .52, 1.6), (.44, .40, 2.0), (.30, .28, 2.25))], "gold", W, level=0)
    b.rings([[((w + .035 + (.02 if k % 2 else 0)) * math.cos(a), .02 + (d + .035 + (.02 if k % 2 else 0)) * math.sin(a), z) for k, a in enumerate([math.pi * (-.10 + 1.20 * q / 18) for q in range(19)])] + [((w - .02) * math.cos(a), .02 + (d - .02) * math.sin(a), z) for a in [math.pi * (1.10 - 1.20 * q / 18) for q in range(19)]] for w, d, z in ((.68, .66, 1.0), (.64, .58, 1.4), (.52, .48, 1.95), (.36, .34, 2.27))], "red_dark", W, level=0)
    ring(b, .34, .09, "white", (0, 0, 2.27), None, 22, 8, .8)
    b.ball((0, -.06, 2.62), (.36, .38, .36), "gold", W, 22, 14); b.rings([[(r * math.cos(a), y, 2.56 + r * .85 * math.sin(a)) for a in [2 * math.pi * k / 16 for k in range(16)]] for y, r in ((-.30, .27), (-.46, .19), (-.60, .10), (-.66, .05))], "gold", W, level=0); b.ball((0, -.68, 2.575), .065, "red", W, 12, 8)
    for s in (1, -1):
        b.turned([(.20, -.03), (.27, -.03), (.29, 0), (.27, .04), (.20, .02), (.02, .0)], lambda i, j: "gold" if i < 3 else "lip1", 20, (s * .36, .06, 2.92), _rz(-s * 16) @ _rx(90)); b.ball((s * .15, -.385, 2.72), .045, "ink", W, 10, 7)
        for z in (-.03, .03): _bar(b, (s * .10, -.58, 2.56 + z), (s * .46, -.60, 2.58 + z * 2.6), .008, "brass", 4)
        b.ball((s * .27, -.50, 1.06), (.16, .27, .10), "gold", W, 12, 8)
    _pipe(b, [(.40, 0, 2.08), (.64, -.18, 1.78), (.62, -.50, 1.92)], [.12] * 6 + [.10], "gold", 11); b.ball((.62, -.52, 1.93), .13, "gold", W, 12, 8); b.tube([(.62, -.54, 1.0), (.62, -.54, 2.75)], .035, "steel", W, 9, level=0); b.block((.62, -.54, 2.80), (.34, .05, .10), "steel", .02)
    for x in (-.14, 0, .14): b.block((.62 + x, -.54, 3.02), (.05, .04, .42), "steel", .012)
    _pipe(b, [(-.40, 0, 2.08), (-.62, -.22, 1.74), (-.34, -.52, 1.70)], [.12] * 6 + [.10], "gold", 11); b.rings([[(x, y, z) for x, y in ((-.62, -.50), (-.10, -.62), (-.18, -.92))] for z in (1.60, 1.62, 1.86, 1.88)], lambda i, _: "orange" if i != 1 else "mustard", W, level=0)
    b.turned([(.22, 2.90), (.25, 2.92), (.25, 3.02), (.22, 3.04)], "brass", 20)
    for i in range(7): a = i * 2 * math.pi / 7; x, y = .235 * math.cos(a), .235 * math.sin(a); b.turned([(.07, 0), (.045, .13), (.004, .30)], "brass", 7, (x, y, 3.02)); b.ball((x, y, 3.34), .035, "red" if i % 2 else "teal", W, 8, 6)
    _pipe(b, [(.10, .50, 1.10), (.60, .80, 1.08), (.95, .35, 1.14), (.92, -.05, 1.32)], .045, "lip1", 8, .3)


def cheese_crystal(b, light=False):
    """A cluster of glowing teal salt crystals, 1.5 m wide and 1.7 m tall."""
    n = 6
    for i in range(6 if light else 13):
        a = i * 2.4; q = .06 + .042 * i; h = 1.62 - .10 * i + .16 * (i % 3); r = .19 - .009 * i; tilt = 5 + 3.4 * i; m = Matrix.Translation((q * math.cos(a), q * math.sin(a), -.05)) @ Matrix.Rotation(math.radians(tilt), 4, Vector((-math.sin(a), math.cos(a), 0)))
        b.rings([[m @ Vector((k * r * math.cos(2 * math.pi * j / n + i), k * r * math.sin(2 * math.pi * j / n + i), z)) for j in range(n)] for k, z in ((.75, 0), (1.0, h * .30), (.90, h * .78), (.03, h))], lambda g, j, i=i: "iris_blue" if (j + i) % 3 == 0 else "shirt_blue" if (j + i) % 3 == 1 else "glass", W, level=0)
    for i in range(4 if light else 9): a = i * 2.4 + 1; q = .42 + .03 * i; blob(b, (q * math.cos(a), q * math.sin(a), .06), .16 + .05 * (i % 3), "charcoal" if i % 2 else "iris_brown", i * 3, .25, 8, 5)


def cheese_kettle(b):
    """Copper fondue kettle over a fire, 2 m wide, with forks as long as oars. 2.3 m tall."""
    b.turned([(.30, .52), (.70, .60), (.96, .90), (1.02, 1.25), (.98, 1.55), (1.06, 1.60), (1.06, 1.68), (.96, 1.68), (.92, 1.56)], lambda i, j: "orange" if i < 4 else "brass", 34); b.shape(circle(.925, 32), "gold", top(1.575)); b.turned([(1.022, 1.18), (1.05, 1.20), (1.05, 1.27), (1.025, 1.30)], "brass", 34)
    for i in range(9): a = i * 2.4; q = .12 + .085 * i; b.ball((q * math.cos(a), q * math.sin(a), 1.575), (.07 + .02 * (i % 3), .07 + .02 * (i % 3), .045), "mustard" if i % 2 else GLOW, W, 9, 5)
    for i in range(3): a = i * 2.094 + .5; _pipe(b, [(.72 * math.cos(a), .72 * math.sin(a), .75), (.95 * math.cos(a), .95 * math.sin(a), .40), (.98 * math.cos(a), .98 * math.sin(a), 0)], .065, "charcoal", 9)
    for i, (a, c) in enumerate(((.4, "red"), (2.2, "teal"), (4.4, "mustard"))): x, y = math.cos(a), math.sin(a); _bar(b, (.30 * x, .30 * y, 1.40), (1.18 * x, 1.18 * y, 2.14), .022, "steel", 7); _bar(b, (1.02 * x, 1.02 * y, 2.005), (1.34 * x, 1.34 * y, 2.275), .045, c, 9); b.block((.36 * x, .36 * y, 1.50), (.22, .20, .18), "tan", .05, _rz(20 * i))
    for i in range(6): a = i * math.pi / 3; b.turned([(.055, -.42), (.07, -.38), (.07, .38), (.055, .42)], "wood_dark", 8, (.26 * math.cos(a), .26 * math.sin(a), .09), _rz(math.degrees(a)) @ _ry(82))
    for i in range(7): a = i * 2.4; q = .05 + .055 * i; b.turned([(.09, .10), (.12, .20), (.07, .36), (.004, .54 - .03 * i)], ("orange", "red", GLOW)[i % 3], 7, (q * math.cos(a), q * math.sin(a), 0))
    for i, (a, l) in enumerate(((-1.5, .30), (-1.2, .18), (.9, .24), (3.0, .28))): x, y = 1.045 * math.cos(a), 1.045 * math.sin(a); b.rings([[(x + r * math.cos(t), y + r * math.sin(t), z) for t in [2 * math.pi * k / 8 for k in range(8)]] for r, z in ((.02, 1.62 - l - .08), (.055, 1.62 - l), (.035, 1.62 - l * .4), (.05, 1.70))], "gold", W, level=0)


def cheese_vault(b):
    """The vault door, standing open: a round steel plug 2.9 m across on a post, with a cheese wheel for a handle. Thickness along Y."""
    b.block((-1.62, .10, 1.65), (.34, .50, 3.30), "charcoal", .05); b.block((0, .10, .06), (3.3, .8, .12), "charcoal", .03)
    for z in (.95, 2.25): b.block((-1.42, .10, z), (.62, .40, .30), "steel", .05)
    b.turned([(1.34, .28), (1.45, .24), (1.45, .02), (1.32, -.02), (1.32, -.14), (1.18, -.20), (1.10, -.20)], lambda i, j: "charcoal" if i in (0, 5) else "steel" if i != 1 else ("grey" if (j // 2) % 2 else "steel"), 40, (0, .10, 1.62), _rx(90) @ _ry(0))
    b.turned([(1.12, .285), (1.16, .30), (1.12, .33), (1.02, .33)], "gold", 36, (0, .10, 1.62), _rx(90)); b.shape(circle(1.03, 34), "teal", front(-.232, 0, 1.62))
    for i in range(10): a = 2 * math.pi * i / 10; b.turned([(.055, 0), (.055, .22), (.04, .25)], "steel", 10, (1.24 * math.cos(a), -.17, 1.62 + 1.24 * math.sin(a)), _rx(90)) if i % 2 == 0 else b.ball((1.24 * math.cos(a), -.17, 1.62 + 1.24 * math.sin(a)), .05, "brass", W, 9, 6)
    b.turned([(.46, 0), (.50, .03), (.50, .20), (.46, .23)], "mustard", 28, (0, -.28, 1.62), _rx(90)); b.turned([(.10, -.06), (.10, .02)], "steel", 12, (0, -.28, 1.62), _rx(90))
    for x, z, r in ((.18, .20, .07), (-.22, .12, .09), (.02, -.24, .06), (-.10, .32, .045), (.28, -.10, .05)): b.shape(circle(r, 12), "brass", front(-.513, x, 1.62 + z))
    for i in range(5): a = 2 * math.pi * i / 5 + .3; _bar(b, (.44 * math.cos(a), -.38, 1.62 + .44 * math.sin(a)), (.74 * math.cos(a), -.38, 1.62 + .74 * math.sin(a)), .035, "steel", 8); b.ball((.78 * math.cos(a), -.38, 1.62 + .78 * math.sin(a)), .075, "red", W, 10, 7)


for _n, _f in (("cheese_mine_cart", cheese_mine_cart), ("cheese_fall", cheese_fall), ("cheese_king", cheese_king), ("cheese_kettle", cheese_kettle), ("cheese_vault", cheese_vault)): PROPS[_n] = (_f, ())
for _n, _f in (("cheese_shelf", cheese_shelf), ("cheese_crystal", cheese_crystal)): PROPS[_n] = (_f, (1, 1))
PROPS["sign_bigcheese"] = (lambda b: shop_sign(b, "BIG CHEESE MINE", "wood_dark", "mustard", 6.0), ())
