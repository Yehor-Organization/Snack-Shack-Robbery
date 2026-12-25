"""Christmas market, race track and canal city. Loaded by props.py. Metres; the front faces -Y."""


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


def _bar(b, p, q, r, color, n=6):
    b.tube([p, q], r, color, W, n, level=0)


def _pipe(b, pts, r, color, n=10, bend=.12, steps=4):
    """A tube with round elbows that never twists. color may be a function of (ring, side)."""
    pts = [Vector(p) for p in pts]; way = [pts[0]]
    for i in range(1, len(pts) - 1):
        a, c, e = pts[i - 1], pts[i], pts[i + 1]; k = min(bend, (a - c).length * .45, (e - c).length * .45); u, v = c + (a - c).normalized() * k, c + (e - c).normalized() * k
        for j in range(steps + 1): t = j / steps; way.append(u * ((1 - t) ** 2) + c * (2 * t * (1 - t)) + v * (t * t))
    way.append(pts[-1]); _run(b, way, r, color, n)


def _run(b, way, r, color, n=10, twist=0.0):
    """A tube through points that are already smooth. twist turns it a little from ring to ring, for candy cane stripes."""
    way = [Vector(p) for p in way]
    d = (way[1] - way[0]).normalized(); u = d.cross(Vector((0, 0, 1)) if abs(d.z) < .9 else Vector((0, 1, 0))).normalized(); rs = []
    for i, p in enumerate(way):
        d = (way[min(i + 1, len(way) - 1)] - way[max(i - 1, 0)]).normalized(); u = (u - d * u.dot(d)).normalized(); v = d.cross(u); q = r[i] if isinstance(r, (list, tuple)) else r
        rs.append([p + u * (q * math.cos(2 * math.pi * k / n + i * twist)) + v * (q * math.sin(2 * math.pi * k / n + i * twist)) for k in range(n)])
    b.rings(rs, color, W, level=0)


def _slab(b, outline, y0, y1, color, soft=.02, core=(0, 0)):
    """A board standing along X with this (x, z) outline, from y0 to y1, its edges softened towards core."""
    cx, cz = core
    def r(y, i): return [(cx + (x - cx) * (1 - i / max(.05, math.hypot(x - cx, z - cz))), y, cz + (z - cz) * (1 - i / max(.05, math.hypot(x - cx, z - cz)))) for x, z in outline]
    b.rings([r(y0, soft), r(y0 + soft, 0), r(y1 - soft, 0), r(y1, soft)], color, W, level=0)


def _star(b, at, r, thick, color, points=5, inner=.45, turn=0.0):
    """A fat star looking along Y."""
    o = [(at[0] + q * math.sin(a), at[1], at[2] + q * math.cos(a)) for q, a in [((r if i % 2 == 0 else r * inner), math.pi * i / points + turn) for i in range(points * 2)]]
    tip = lambda s: [(at[0] + (p[0] - at[0]) * .04, at[1] + s * thick, at[2] + (p[2] - at[2]) * .04) for p in o]
    b.rings([tip(-1), o, tip(1)], color, W, level=0)


def _present(b, x, y, z, w, d, h, turn, color, ribbon, light=False):
    v = len(b.verts); b.plain((0, 0, h / 2), (w, d, h), color)
    b.plain((0, 0, h / 2), (w * .16, d + .02, h + .02), ribbon); b.plain((0, 0, h / 2), (w + .024, d * .16, h + .012), ribbon)
    for s in (1, -1): b.ball((s * .07 * (1 + w), 0, h + .05), (.07 * (1 + w), .045, .05), ribbon, W, 5 if light else 8, 3 if light else 5, _ry(s * -22))
    _shift(b, v, _at(x, y, z, turn))


# ================================================================== the Christmas market
def xmas_tree(b, light=False):
    """The town's tree in a big tub, 7 m wide and 12 m tall."""
    n, tiers = (16, 6) if light else (26, 8)
    b.turned([(1.0, .02), (1.62, .02), (1.70, .10), (1.62, .62), (1.70, .70), (1.70, .82), (1.58, .84), (1.50, .70), (.3, .70)], "red_dark", 20 if light else 32); b.turned([(1.60, .28), (1.695, .30), (1.68, .42), (1.58, .44)], "gold", 20 if light else 32)
    b.turned([(.30, .60), (.34, .8), (.30, 1.9)], "wood_dark", 12)
    for t in range(tiers):
        f = t / tiers; r = 3.45 * (1 - f) ** .92 + .42; z = 1.35 + f * 8.6; h = 2.5 * (1 - f) + 1.15
        def edge(k, j, r=r, t=t): return r * (1 + (.075 if k % 2 else -.03) * j + .03 * math.sin(k * 1.7 + t * 2.1) * j)
        prof = [(.30, .50, 0), (.72, .20, .5), (1.0, 0, 1), (.97, .10, 1), (.52, h * .42, .5), (.24, h * .80, 0), (.08, h, 0)]
        b.rings([[(edge(k, j) * q * math.cos(2 * math.pi * k / n + t * .3), edge(k, j) * q * math.sin(2 * math.pi * k / n + t * .3), z + up) for k in range(n)] for q, up, j in prof], "leaf_dark" if t % 2 else "teal" if t == tiers else "leaf_dark", W, level=0)
        # snow lying on the branches, thick on top and ragged below
        def lies(q): return h * (.10 + (1 - q) * .667) if q > .52 else h * (.42 + (.52 - q) * 1.357)
        rows = [(.06, 0, .0), (.76, 1, -.05), (.79, 1, .05), (.40, .4, .09), (.10, 0, .09)]
        b.rings([[(w * math.cos(2 * math.pi * k / n + t * .3), w * math.sin(2 * math.pi * k / n + t * .3), z + lies(w / r) + up) for k in range(n) for w in (r * (q + .15 * math.sin(k * 2.3 + t) * j),)] for q, j, up in rows], "white", W, level=0)
        many = max(4, int((6 if light else 9) * (1 - f)) + 3)
        for i in range(many):
            a = 2 * math.pi * (i + .5 * (t % 2)) / many; q = r * 1.01
            b.ball((q * math.cos(a), q * math.sin(a), z - .05), .20 - .08 * f, ("red", "gold", "iris_blue", "mustard", "maroon")[(i * 2 + t) % 5], W, 6 if light else 9, 4 if light else 5)
            a += math.pi / many; b.ball((q * .97 * math.cos(a), q * .97 * math.sin(a), z + .20), .085, GLOW, W, 5, 3)
        if not light:       # beads, hung from branch to branch
            m = 6 * max(3, many // 2); _run(b, [(r * .88 * math.cos(a), r * .88 * math.sin(a), z + h * .10 + .22 + .10 * math.cos(a * m / 6)) for a in [2 * math.pi * i / m for i in range(m + 1)]], .030, "gold", 4)
    _star(b, (0, 0, 11.0), .72, .16, GLOW); _bar(b, (0, 0, 9.9), (0, 0, 10.7), .06, "gold", 8)


def xmas_stall(b, light=False, cloth="red", kind="ginger", words="GINGERBREAD"):
    """A wooden market hut along X, 3 m wide. Its counter is at 0.98 m and sticks out in front, with snow on the roof."""
    def box(c, s, color, e=None): b.plain(c, s, color) if light else b.block(c, s, color, e)
    box((0, .02, .07), (2.96, 1.76, .14), "wood_dark", .02)
    for i in range(6 if light else 11): m = 6 if light else 11; w = 2.84 / m; b.plain((-1.42 + w * (i + .5), -.72, .53), (w - .012, .06, .80), "wood" if i % 2 else "card")
    box((0, -.72, .955), (3.06, .52, .05), "wood", .015); box((0, -.985, .90), (3.06, .03, .16), cloth, .008)
    b.plain((0, .82, 1.26), (2.84, .06, 2.26), "wood_dark")
    for i in range(5 if light else 10): m = 5 if light else 10; w = 2.76 / m; b.plain((-1.38 + w * (i + .5), .865, 1.26), (w - .02, .03, 2.20), "card" if i % 2 else "wood")
    for z in (.55, 1.95): b.plain((0, .892, z), (2.60, .025, .12), "wood_dark")
    for s in (1, -1):
        b.plain((s * 1.40, .312, 1.258), (.07, 1.044, 2.25), "wood"); box((s * 1.40, -.72, 1.26), (.11, .11, 2.30), "wood_dark", .015); b.plain((s * 1.40, -.46, .53), (.06, .50, .80), "wood")
        b.plain((s * 1.40, .0, 2.33), (.10, 1.74, .12), "wood_dark")
        # gable end, then the roof with its snow
        b.rings([[(s * 1.40 + e, y, z) for y, z in ((-.78, 2.36), (.86, 2.36), (.04, 2.96))] for e in (-.03, .03)], "card", W, level=0)
        run = lambda y, z, t: [(s * -.02, z), (s * y, z - .62), (s * y, z - .62 - t), (s * -.02, z - t)]
        b.rings([[(x, .04 + p, q) for p, q in run(1.02, 3.06, .07)] for x in (-1.66, 1.66)], "wood_dark", W, level=0)
        k = 8 if light else 17
        b.rings([[(-1.70 + 3.40 * i / k, .04 + p * (1 + .035 * math.sin(i * 1.9) * (1 if j in (1, 2) else 0)), q + (.02 * math.sin(i * 1.3) if j in (0, 1) else 0)) for j, (p, q) in enumerate([(s * -.03, 3.20), (s * 1.08, 2.55), (s * 1.10, 2.44), (s * -.03, 3.08)])] for i in range(k + 1)], "white", W, level=0)
    b.plain((0, -1.03, 2.36), (3.26, .05, .10), "wood")
    m = 6 if light else 10
    for i in range(m):
        w = 3.2 / m; x = -1.6 + w * (i + .5); o = [(-w / 2, .30), (w / 2, .30), (w / 2, .06)] + [(w / 2 * math.cos(a), .06 - .10 * math.sin(a)) for a in [math.pi * j / 6 for j in range(1, 6)]] + [(-w / 2, .06)]
        b.rings([[(x + p, y, 2.02 + q) for p, q in o] for y in (-1.045, -1.02)], cloth if i % 2 else "cream", W, level=0)
    for i in range(7 if light else 12): x = -1.55 + 3.1 * i / (6 if light else 11); b.ball((x, -1.10, 2.30 - .04 * abs(math.sin(i * 1.6))), .042, GLOW, W, 4 if light else 6, 3 if light else 4)
    box((0, -1.16, 2.68), (2.0, .06, .40), "wood_dark", .03); box((0, -1.195, 2.68), (1.90, .03, .32), cloth, .015)
    if not light: b.text(words, min(.24, 1.75 / (len(words) * .58)), "cream", front(-1.218, 0, 2.68), 1)
    for s in (1, -1): b.plain((s * .8, -1.06, 2.56), (.06, .16, .06), "wood_dark")
    for z in (1.34, 1.80): b.plain((0, .66, z), (2.70, .26, .035), "wood")
    if light and kind != "mugs": return
    # what they sell, in the back where nobody can reach it
    if kind == "ginger":
        for i in range(7):
            x = -1.10 + i * .37
            b.turned([(.08, 1.36), (.095, 1.38), (.095, 1.56), (.06, 1.60), (.075, 1.61), (.075, 1.65), (.02, 1.66)], lambda r, k, i=i: "mustard" if r > 3 else ("card_dark", "glass", "red")[i % 3], 8 if light else 14, (x, .64, 0))
            if i % 2 == 0: _heart(b, x + .1, .755, 2.06, .13, "card_dark", "white")
            b.plain((x, .62, 1.87), (.20, .16, .10), ("red", "cream", "leaf")[i % 3])
    elif kind == "mugs":
        for x in (-.75, .1): b.turned([(.05, .985), (.26, 1.0), (.30, 1.10), (.30, 1.46), (.32, 1.50), (.26, 1.50), (.25, 1.42), (.05, 1.40)], "brass", 12 if light else 24, (x, .10, 0)); b.tube([(x + .1, .05, 1.38), (x + .3, -.05, 1.70)], .014, "steel", W, 5, level=0)
        b.block((-.33, .10, .92), (2.0, .72, .12), "charcoal", .02)
        if light: return
        for i in range(8): b.turned([(.04, 0), (.055, .01), (.06, .12), (.048, .12), (.044, .03)], ("red", "teal", "cream")[i % 3], 8 if light else 12, (-1.15 + i * .33, .64, 1.36)); b.turned([(.04, 0), (.055, .01), (.06, .12), (.048, .12), (.044, .03)], ("teal", "mustard", "red")[i % 3], 8 if light else 12, (-1.0 + i * .29, .64, 1.82))
    elif kind == "toys":
        for i in range(6):
            x = -1.05 + i * .42; c = ("red", "teal", "mustard", "navy")[i % 4]
            if i % 2: b.ball((x, .64, 1.46), .10, c, W, 12, 8); b.ball((x, .64, 1.91), .09, "gold", W, 10, 7)
            else:
                b.turned([(.05, 1.36), (.07, 1.38), (.07, 1.52), (.05, 1.54), (.055, 1.60), (.04, 1.62)], lambda r, k, c=c: "skin1" if r == 3 else c, 10, (x, .64, 0)); b.turned([(.04, 1.61), (.055, 1.62), (.055, 1.72), (.02, 1.73)], "ink", 10, (x, .64, 0))
                b.block((x, .64, 1.88), (.26, .12, .10), c, .02); [b.turned([(.04, -.02), (.055, -.015), (.055, .015), (.04, .02)], "ink", 10, (x + q, .57, 1.85), AY) for q in (-.08, .08)]
    else:
        for i in range(9): x = -1.12 + i * .28; b.ball((x, .62, 1.47), .10, ("red", "gold", "iris_blue", "leaf", "maroon")[i % 5], W, 8 if light else 14, 6 if light else 9); b.turned([(.02, 0), (.03, .01), (.03, .05), (.01, .055)], "gold", 8, (x, .62, 1.56))
        for i in range(5): _star(b, (-1.0 + i * .5, .62, 1.97), .15, .04, "gold" if i % 2 else GLOW)


def _tilted(b, c, s, color, rot):
    """A cheap box, turned."""
    v = len(b.verts); b.plain((0, 0, 0), s, color); _shift(b, v, Matrix.Translation(c) @ rot)


def _heart(b, x, y, z, r, color, icing):
    o = [(x + r * 1.0 * math.sin(t) ** 3, z + r * (.8125 * math.cos(t) - .3125 * math.cos(2 * t) - .125 * math.cos(3 * t) - .0625 * math.cos(4 * t))) for t in [2 * math.pi * i / 20 for i in range(20)]]
    _slab(b, o, y - .02, y + .02, color, .006, (x, z)); b.shape([(x + (p - x) * .62, z + (q - z) * .62) for p, q in o], icing, front(y - .029))


def _deer(b, x, y, z=0.0, turn=0.0, stride=0.0, nose="black", bells=True):
    """A reindeer along Y, nose at -Y, 1.9 m long, 1.95 m to the top of its antlers. stride lifts its legs into a gallop."""
    first = len(b.verts); el = lambda y, z, w, h, n=16: [(w * math.cos(t), y, z + h * math.sin(t)) for t in [2 * math.pi * i / n for i in range(n)]][::-1]
    b.rings([el(*r) for r in ((-.56, .98, .07, .10), (-.50, .96, .17, .20), (-.30, .93, .215, .245), (0, .92, .225, .235), (.30, .95, .215, .235), (.48, .97, .17, .20), (.56, .98, .07, .10))], "brown", W, level=0)
    b.rings([el(*r) for r in ((-.60, 1.00, .05, .12), (-.575, 1.02, .175, .22), (-.46, 1.02, .215, .255), (-.36, .98, .20, .22))], "cream", W, level=0)
    limb(b, [(-.44, 1.02), (-.62, 1.24), (-.74, 1.44)], [.165, .125, .100], "brown", 12, 3)
    limb(b, [(-.70, 1.48), (-.86, 1.42), (-1.06, 1.32)], [.112, .098, .068], "brown", 12, 3); b.ball((0, -1.145, 1.315), (.052, .046, .046), nose, W, 10, 7)
    for s in (1, -1):
        b.ball((s * .092, -.86, 1.475), (.022, .030, .030), "ink", W, 8, 6); b.ball((s * .15, -.66, 1.53), (.09, .035, .045), "brown", W, 9, 6, _ry(s * -24))
        for y0, d in ((-.40, -1), (.40, 1)):
            k = stride * d * (1 if s > 0 else .7); b.tube([(s * .085, y0, 1.00), (s * .118, y0, .82), (s * .13, y0 + k * .26, .50 + abs(k) * .10), (s * .13, y0 + k * .30 + (.06 if d > 0 else -.02), .28 + abs(k) * .14), (s * .13, y0 + k * .42, .07 + abs(k) * .16)], [.06, .098, .060, .044, .038], "brown", W, 9, level=0)
            b.turned([(.030, -.07), (.054, -.066), (.044, .02), (.030, .05)], "ink", 9, (s * .13, y0 + k * .42, .07 + abs(k) * .16))
        b.tube([(s * .05, -.70, 1.56), (s * .13, -.64, 1.72), (s * .27, -.60, 1.84), (s * .30, -.68, 1.98)], [.026, .024, .020, .010], "tan", W, 7, level=0)
        for p, q in (((s * .13, -.64, 1.72), (s * .14, -.82, 1.86)), ((s * .21, -.615, 1.79), (s * .17, -.60, 1.97)), ((s * .28, -.62, 1.88), (s * .40, -.60, 1.95))): b.tube([p, q], [.020, .009], "tan", W, 6, level=0)
    b.ball((0, .60, 1.06), (.05, .075, .09), "cream", W, 9, 6)
    if bells:
        ring(b, .185, .026, "red", (0, -.53, 1.13), _rx(52), 18, 6)
        b.rings([el(y1, .925, w, .262) for y1, w in ((-.10, .238), (-.08, .246), (.00, .246), (.02, .238))], "red", W, level=0)
        for i in range(5): a = math.radians(200 + i * 35); b.ball((.252 * math.cos(a), -.04, .925 + .27 * math.sin(a)), .028, "gold", W, 7, 5)
        b.ball((0, -.70, 1.00), .045, "gold", W, 9, 6)
    _shift(b, first, _at(x, y, z, turn))


def santa_sled(b):
    """Santa's sleigh with two reindeer in front, 5.4 m long along Y, noses at -Y."""
    side = [(-1.02, .62), (-1.22, .95), (-1.16, 1.20), (-.98, 1.24), (-.90, 1.10), (-.62, .92), (.10, .84), (.50, .98), (.82, 1.30), (1.10, 1.56), (1.34, 1.58), (1.40, 1.36), (1.20, .90), (1.00, .52), (.70, .36), (-.70, .36)]
    v = len(b.verts)
    for s in (1, -1): extrude(b, side, s * .56 - .045, s * .56 + .045, "red", .015); _run(b, [(s * .612, y, z) for y, z in side[1:12]], .030, "gold", 7); _star(b, (0, 0, 0), .15, .03, "gold"); _shift(b, len(b.verts) - 30, Matrix.Translation((s * .615, .52, .72)) @ _rz(90))
    b.block((0, .0, .40), (1.10, 1.90, .10), "red_dark", .02); b.block((0, -.99, .80), (1.08, .07, .60), "red", .02, _rx(-14)); b.block((0, 1.25, 1.10), (1.08, .10, .98), "red", .03, _rx(-14))
    b.block((0, .22, .62), (1.02, .54, .34), "wood_dark", .02); b.block((0, .20, .85), (1.00, .60, .15), "leather", .06); b.block((0, .55, 1.15), (1.00, .15, .58), "leather", .06, _rx(-12)); b.block((0, .60, 1.45), (1.04, .17, .10), "white", .045)
    # the sack
    b.turned([(.15, .42), (.25, .48), (.27, .80), (.27, 1.15), (.30, 1.50), (.26, 1.75), (.13, 1.86), (.20, 1.98), (.05, 1.96)], "maroon", 16, (0, .90, .03)); ring(b, .14, .025, "gold", (0, .90, 1.89), None, 14, 6)
    b.plain((0, .92, .98), (1.02, .44, .06), "red_dark"); _present(b, -.40, .92, 1.01, .22, .32, .72, 0, "teal", "gold"); _present(b, .40, .92, 1.01, .22, .32, .60, 0, "mustard", "red")
    for s in (1, -1):
        _run(b, [(s * .50, y, z) for y, z in ((1.42, .045), (.9, .035), (0, .035), (-.8, .035), (-1.20, .06), (-1.50, .20), (-1.62, .42), (-1.52, .62), (-1.36, .62), (-1.34, .50))], .034, "gold", 8)
        for y in (-.62, .1, .82): _bar(b, (s * .50, y, .04), (s * .48, y, .42), .024, "gold", 7)
        b.block((s * .50, -1.10, 1.36), (.12, .12, .16), GLOW, .03); b.block((s * .50, -1.10, 1.46), (.16, .16, .04), "ink", .012); b.block((s * .50, -1.10, 1.26), (.16, .16, .04), "ink", .012)
    for y in (-.62, .1, .82): _bar(b, (-.50, y, .30), (.50, y, .30), .022, "gold", 6)
    # shaft, reins and the crew
    _bar(b, (0, -1.0, .52), (0, -3.10, .74), .035, "wood", 8); _bar(b, (-.60, -1.75, .62), (.60, -1.75, .62), .03, "wood", 8)
    for s, r in ((1, "red"), (-1, "black")): _deer(b, s * .46, -2.65, 0, 0, .9, r); _run(b, [(s * .30, -3.30, 1.38), (s * .28, -2.6, 1.34), (s * .20, -1.6, 1.28), (s * .14, -.70, 1.20), (s * .10, -.1, 1.04)], .010, "leather", 5)


def xmas_deer(b): _deer(b, 0, 0, 0, 0, 0, "black")
def xmas_rudolf(b): _deer(b, 0, 0, 0, 0, .12, "red"); b.ball((0, -1.165, 1.315), (.068, .060, .062), "red", W, 12, 8)


def xmas_cane(b, light=False):
    """A candy cane as a post, 2.7 m tall, hooked towards -Y, in a little heap of snow."""
    way = [(0, 0, z) for z in [i * .11 for i in range(20)]] + [(0, -.38 + .38 * math.cos(a), 2.12 + .38 * math.sin(a)) for a in [math.pi * i / 9 for i in range(10)]] + [(0, -.76, 2.0), (0, -.76, 1.90)]
    if light: way = way[::2] + way[-1:]
    _run(b, way, .115, lambda r, k: "red" if k % 6 < 3 else "white", 12, .60 if light else .30)
    b.turned([(.02, -.02), (.42, 0), (.34, .10), (.18, .17), (.02, .18)], "white", 14); b.tube([(-.02, -.13, 1.56), (-.18, -.17, 1.40)], [.03, .055], "leaf", W, 7, level=0)
    for s in (1, -1): b.ball((s * .11, -.12, 1.62), (.12, .05, .08), "leaf", W, 9, 6, _ry(s * 20))
    b.ball((0, -.15, 1.62), .055, "gold", W, 9, 6)


def xmas_ginger_man(b):
    """A gingerbread man as big as a grown-up, 2.1 m tall. Somebody has already tried his head."""
    discs = [(0, 0, .40), (0, .62, .37)] + [(s * (.24 + .11 * i), .13 + .035 * i, .20 - .004 * i) for s in (1, -1) for i in range(5)] + [(s * (.10 + .055 * i), -.22 - .13 * i, .235) for s in (1, -1) for i in range(5)]
    n, o = 160, []
    for i in range(n):
        a = 2 * math.pi * i / n; ux, uz = math.cos(a), math.sin(a); far = 0
        for x, z, r in discs:
            p = x * ux + z * uz; q = x * x + z * z - p * p
            if q < r * r and p + math.sqrt(r * r - q) > far: far = p + math.sqrt(r * r - q)
        for x, z, r in ((.10, 1.05, .13), (.28, .97, .13)):                       # two bites
            p = x * ux + z * uz; q = x * x + z * z - p * p
            if q < r * r and p > 0: far = min(far, p - math.sqrt(r * r - q))
        o.append((far * ux, far * uz))
    o = [o[i] for i in range(n) if i % 2 == 0 or 40 <= i <= 90]; n = len(o)
    o = [((o[i - 1][0] + 2 * o[i][0] + o[(i + 1) % n][0]) / 4, (o[i - 1][1] + 2 * o[i][1] + o[(i + 1) % n][1]) / 4) for i in range(n)]
    c = 1.04; _slab(b, [(x, z + c) for x, z in o], -.13, .13, "card_dark", .05, (0, c))
    for y in (-.135, .135): _run(b, [(x * .90, y, c + z * .915) for x, z in o + o[:2]], .022, "white", 5)
    for s in (1, -1):
        b.ball((s * .13, -.13, 1.72), (.045, .03, .055), "ink", W, 10, 7); b.ball((s * .20, -.13, 1.57), (.06, .015, .04), "lip1", W, 10, 6); b.ball((s * .145, -.156, 1.74), (.014, .01, .014), "white", W, 6, 4)
    _run(b, [(.17 * math.sin(a), -.135, 1.62 - .12 * math.cos(a)) for a in [-1.1 + 2.2 * i / 8 for i in range(9)]], .017, "white", 6)
    for z, k in ((1.22, "red"), (1.02, "leaf"), (.82, "mustard")): b.ball((0, -.13, z), (.06, .045, .06), k, W, 12, 8)
    for s in (1, -1): b.ball((s * .13, -.145, 1.40), (.13, .04, .085), "red", W, 10, 7, _ry(s * 14))
    b.ball((0, -.16, 1.40), (.045, .035, .045), "red_dark", W, 9, 6); b.turned([(.02, -.02), (.52, 0), (.44, .09), (.24, .15), (.02, .16)], "white", 16, (0, .02, 0))


def xmas_nutcracker(b, light=False):
    """A wooden soldier on guard, 2.75 m tall on his plinth."""
    n = 10 if light else 18
    b.block((0, 0, .11), (1.0, .84, .22), "wood_dark", .03); b.block((0, 0, .235), (.90, .74, .05), "leaf_dark", .015)
    for s in (1, -1):
        b.block((s * .16, -.05, .32), (.23, .42, .14), "ink", .05); b.turned([(.10, .30), (.125, .34), (.135, .66), (.145, .72), (.10, .73)], "ink", n, (s * .16, 0, 0)); b.turned([(.10, .70), (.125, .74), (.135, 1.0), (.10, 1.08)], "white", n, (s * .16, 0, 0))
        # arm, epaulette, hand
        b.tube([(s * .36, 0, 1.60), (s * .45, -.01, 1.36), (s * .44, -.08, 1.12)], [.085, .085, .070], "red", W, 10, level=0); b.turned([(.05, -.04), (.088, -.035), (.088, .035), (.05, .04)], "gold", 10, (s * .44, -.095, 1.12)); b.ball((s * .44, -.115, 1.02), (.075, .085, .080), "skin1", W, 10, 7)
        b.ball((s * .355, 0, 1.655), (.15, .14, .07), "gold", W, 12, 7)
        for i in range(0 if light else 4): _bar(b, (s * (.27 + i * .055), -.11, 1.63), (s * (.28 + i * .06), -.135, 1.55), .013, "gold", 4)
    b.turned([(.20, .96), (.33, 1.0), (.30, 1.16), (.27, 1.24), (.34, 1.52), (.33, 1.66), (.18, 1.72), (.05, 1.72)], "red", n + 4); b.turned([(.25, 1.155), (.315, 1.17), (.300, 1.27), (.24, 1.285)], "ink", n + 4); b.block((0, -.312, 1.22), (.13, .03, .11), "gold", .012)
    for i in range(3): z = 1.34 + i * .11; b.plain((0, -.300 - .017 * i, z), (.34, .025, .028), "gold"); b.ball((0, -.322 - .014 * i, z), .028, "gold", W, 6, 4)
    # a head with a great deal of jaw
    b.turned([(.12, 1.70), (.22, 1.74), (.245, 1.84), (.245, 2.06), (.20, 2.14), (.05, 2.14)], "skin1", n + 2); b.block((0, -.20, 1.795), (.20, .13, .15), "skin1", .03); b.block((0, -.258, 1.865), (.24, .03, .065), "white", .008); b.plain((0, -.276, 1.865), (.23, .006, .008), "ink")
    for i in range(0 if light else 3): b.plain((-.06 + i * .06, -.276, 1.865), (.007, .007, .060), "ink")
    b.ball((0, -.265, 1.985), (.042, .055, .046), "skin2", W, 10, 7)
    for s in (1, -1): b.ball((s * .095, -.225, 2.055), (.034, .022, .042), "white", W, 9, 6); b.ball((s * .092, -.245, 2.052), (.016, .012, .021), "ink", W, 7, 5); b.ball((s * .09, -.262, 1.93), (.095, .032, .030), "white", W, 10, 6, _ry(s * 18)); b.block((s * .095, -.228, 2.115), (.10, .03, .022), "hair_grey", .008, _ry(s * -10)); b.ball((s * .165, -.185, 1.955), (.045, .02, .04), "lip1", W, 8, 5)
    b.tube([(0, -.20, 1.76), (0, -.235, 1.66), (0, -.225, 1.54)], [.095, .080, .02], "white", W, 10, level=0); b.turned([(.20, 1.80), (.262, 1.83), (.262, 2.10), (.20, 2.13)], "hair_grey", n, (0, .035, 0))
    b.turned([(.20, 2.08), (.265, 2.10), (.255, 2.16), (.290, 2.56), (.27, 2.60), (.04, 2.61)], "ink", n + 4); b.turned([(.24, 2.095), (.285, 2.105), (.282, 2.155), (.24, 2.165)], "gold", n + 4); b.block((0, -.285, 2.38), (.15, .04, .17), "gold", .02); b.ball((0, -.308, 2.38), (.04, .02, .05), "red", W, 9, 6); b.tube([(0, -.25, 2.52), (0, -.26, 2.66), (0, -.21, 2.76)], [.03, .05, .01], "red", W, 8, level=0)
    _bar(b, (-.44, -.20, .28), (-.44, -.20, 2.05), .022, "wood", 8); b.turned([(.012, 2.03), (.04, 2.05), (.002, 2.26)], "steel", 8, (-.44, -.20, 0)); _bar(b, (-.44, -.115, 1.02), (-.44, -.20, 1.02), .03, "skin1", 7)


def xmas_machine(b):
    """The elves' toy machine, 3.4 m along X, 2.9 m tall: scrap in at the top, toys out on the right."""
    b.block((0, 0, .12), (3.3, 1.5, .24), "charcoal", .03)
    for i in range(12): b.plain((-1.52 + i * .277, -.762, .12), (.14, .01, .10), "mustard")
    b.turned([(.30, -1.02), (.62, -1.00), (.68, -.92), (.68, .92), (.62, 1.00), (.30, 1.02)], "teal", 28, (-.40, .05, 1.02), AX)
    for x in (-1.12, -.40, .32): b.turned([(.60, -.05), (.71, -.045), (.71, .045), (.60, .05)], "brass", 28, (x, .05, 1.02), AX); b.block((x, .05, .32), (.16, 1.0, .20), "ink", .02)
    b.turned([(.18, 1.55), (.20, 1.80), (.50, 2.36), (.54, 2.38), (.54, 2.46), (.48, 2.46), (.16, 1.86)], "red", 24, (-.80, .10, 0)); b.turned([(.52, 2.33), (.565, 2.35), (.565, 2.41), (.52, 2.43)], "gold", 24, (-.80, .10, 0))
    for i, (x, y, z) in enumerate(((-.92, .02, 2.42), (-.70, .20, 2.40), (-.78, -.08, 2.48), (-.98, .24, 2.38))): b.block((x, y, z), (.20, .20, .20), ("mustard", "leaf", "iris_blue", "red_dark")[i], .03, _rz(i * 25) @ _rx(20 + i * 17))
    # a chimney like a candy cane
    way = [(.0, .20, z) for z in [1.5 + i * .09 for i in range(10)]] + [(.22 - .22 * math.cos(a), .20, 2.36 + .22 * math.sin(a)) for a in [math.pi * i / 7 for i in range(1, 8)]] + [(.44, .20, 2.24)]
    _run(b, way, .085, lambda r, k: "red" if k % 6 < 3 else "white", 12, .34); b.ball((.44, .20, 2.06), (.12, .12, .10), "white", W, 10, 7)
    # cog wheels in front
    for x, z, r, c, t in ((-.92, 1.02, .34, "gold", 0), (-.40, .80, .24, "red", .2), (.02, 1.10, .29, "mustard", .1)):
        m = int(r * 34); o = [(q * math.cos(a), q * math.sin(a)) for i in range(m) for q, a in ((r * .84, t + 2 * math.pi * (i - .24) / m), (r, t + 2 * math.pi * (i - .16) / m), (r, t + 2 * math.pi * (i + .16) / m), (r * .84, t + 2 * math.pi * (i + .24) / m))]
        _slab(b, [(x + p, z + q) for p, q in o], -.80, -.72, c, .012, (x, z)); b.turned([(.05, 0), (r * .32, .01), (r * .32, .05), (.04, .07)], "charcoal", 14, (x, -.80, z), _rx(90)); _bar(b, (x, -.76, z), (x, -.40, z), .05, "steel", 10)
        for i in range(4): a = t + math.pi / 2 * i + .4; b.shape(circle(r * .13, 10, x + r * .56 * math.cos(a), z + r * .56 * math.sin(a)), "charcoal", front(-.809))
    # stamping box, conveyor and a toy that just came out
    b.block((.86, 0, 1.18), (.62, 1.06, 1.20), "red", .05); b.block((.86, 0, 1.82), (.70, 1.14, .10), "gold", .02); b.block((1.18, 0, .86), (.05, .62, .52), "ink", .01); b.block((.86, -.545, 1.42), (.44, .03, .36), "cream", .01)
    b.shape(circle(.13, 20, .86, 1.42), "white", front(-.569)); b.plain((.88, -.576, 1.46), (.10, .008, .018), "red"); [b.plain((.86 + .11 * math.cos(a), -.574, 1.42 + .11 * math.sin(a)), (.016, .008, .016), "ink") for a in (0, .8, 1.57, 2.36, 3.14)]
    for i, c in enumerate(("red_dark", "leaf", "mustard")): b.ball((.70 + i * .16, -.545, 1.06), (.05, .035, .05), c, W, 10, 6)
    b.block((1.42, 0, .56), (.60, .66, .10), "charcoal", .03); b.block((1.42, 0, .37), (.10, .5, .30), "ink", .02)
    v = len(b.verts); b.block((0, 0, .15), (.16, .12, .18), "leaf", .02); b.block((0, 0, .31), (.14, .12, .12), "mustard", .02); [b.block((s * .05, -.01, .035), (.06, .10, .07), "ink", .015) for s in (1, -1)]; [b.ball((s * .035, -.062, .325), .016, "ink", W, 7, 5) for s in (1, -1)]; [_bar(b, (s * .08, 0, .22), (s * .14, -.05, .14), .02, "leaf", 6) for s in (1, -1)]; b.turned([(.05, .36), (.06, .37), (.004, .50)], "red", 10); _shift(b, v, _at(1.45, .02, .612, 70))
    _bar(b, (-1.42, -.35, .24), (-1.55, -.52, 1.22), .025, "steel", 8); b.ball((-1.56, -.535, 1.27), .07, "red", W, 12, 8); _pipe(b, [(-1.36, .05, 1.02), (-1.56, .05, 1.02), (-1.56, .05, 1.90), (-1.18, .10, 2.10)], .05, "brass", 10)


def xmas_presents(b, light=False):
    """A heap of presents, 1.7 m wide."""
    for x, y, z, w, d, h, t, c, r in ((-.45, .10, 0, .70, .60, .50, 6, "red", "gold"), (.36, .16, 0, .62, .62, .66, -9, "teal", "cream"), (-.10, -.42, 0, .46, .42, .34, 24, "mustard", "red"), (.62, -.36, 0, .40, .36, .28, -30, "leaf_dark", "gold"), (-.40, .14, .53, .46, .42, .36, -14, "cream", "red"), (.34, .18, .69, .40, .38, .24, 18, "maroon", "gold"), (-.66, -.36, 0, .34, .30, .26, -18, "iris_blue", "white"), (-.36, .14, .93, .26, .26, .22, 30, "leaf", "white")): _present(b, x, y, z, w, d, h, t, c, r, light)
    if not light: b.ball((.18, -.66, .13), .13, "red", W, 14, 9); b.ball((.18, -.66, .13), (.134, .134, .035), "white", W, 14, 5); b.tube([(.93, .02, .02), (.93, .02, .50), (.93, -.10, .60), (.93, -.20, .50)], .025, "white", W, 8, level=0)


def xmas_pyramid(b, light=False):
    """A Christmas pyramid: three wooden floors with figures and candles, 2.6 m wide, 4.2 m tall. Its fan is a model of its own."""
    n = 6; hexa = lambda r, z: [(r * math.cos(math.pi * (k + .5) / 3), r * math.sin(math.pi * (k + .5) / 3), z) for k in range(6)]
    slab = lambda r, z, h, c: b.rings([hexa(r - .03, z), hexa(r, z + .03), hexa(r, z + h - .03), hexa(r - .03, z + h)], c, W, level=0)
    slab(1.42, 0, .42, "wood"); slab(1.50, .41, .10, "red"); slab(1.10, 1.62, .12, "red"); slab(.80, 2.72, .11, "red"); slab(.50, 3.56, .10, "red"); b.turned([(.09, .4), (.09, 3.75), (.13, 3.80), (.11, 3.98), (.03, 4.10)], "wood_dark", 12)
    if light: n = 4
    for r0, z0, r1, z1 in ((1.36, .50, 1.02, 1.64), (.98, 1.73, .73, 2.74), (.70, 2.82, .44, 3.58)):
        for k in range(6): a = math.pi * (k + .5) / 3; _bar(b, (r0 * math.cos(a), r0 * math.sin(a), z0), (r1 * math.cos(a), r1 * math.sin(a), z1), .045, "wood", n)
    for i in range(6): a = math.pi * i / 3; b.block((1.24 * math.cos(a), 1.24 * math.sin(a), .22), (.03, .70, .26), "leaf_dark" if i % 2 else "red_dark", .01, _rz(60 * i))
    def candle(x, y, z):
        if light: b.ball((x, y, z + .20), (.035, .035, .16), GLOW, W, 5, 3); return
        b.turned([(.03, 0), (.075, .01), (.075, .04), (.03, .05)], "gold", 8, (x, y, z)); b.turned([(.032, .03), (.032, .26), (.01, .27)], "cream", 8, (x, y, z)); b.ball((x, y, z + .33), (.028, .028, .055), GLOW, W, 7, 5)
    for k in range(6): a = math.pi * (k + .5) / 3; candle(1.40 * math.cos(a), 1.40 * math.sin(a), .505); candle(1.0 * math.cos(a), 1.0 * math.sin(a), 1.735)
    def man(x, y, z, c, hat, t):
        if light: b.turned([(.06, 0), (.125, .01), (.05, .36), (.09, .46), (.004, .66)], lambda r, k: c if r < 2 else hat, 6, (x, y, z)); return
        v = len(b.verts); b.turned([(.06, 0), (.125, .01), (.10, .18), (.05, .36), (.02, .38)], c, 8 if light else 12); b.ball((0, 0, .43), .075, "skin1", W, 8 if light else 10, 7); b.turned([(.05, .455), (.095, .46), (.09, .49), (.03, .62), (.004, .66)], hat, 8 if light else 12); b.ball((0, -.06, .40), (.05, .03, .06), "white", W, 7, 5); _shift(b, v, _at(x, y, z, t))
    for i in range(6): a = math.pi * i / 3 + .2; man(.78 * math.cos(a), .78 * math.sin(a), .505, ("red", "teal", "mustard")[i % 3], ("leaf", "red", "navy")[i % 3], math.degrees(a) + 90)
    for i in range(4): a = math.pi * i / 2 + .5; man(.52 * math.cos(a), .52 * math.sin(a), 1.735, ("white", "red")[i % 2], ("gold", "leaf")[i % 2], math.degrees(a) + 90)
    for i in range(3): a = math.pi * 2 * i / 3; _star(b, (.32 * math.cos(a), .32 * math.sin(a), 3.0), .14, .035, "gold")


def xmas_rotor(b):
    """The fan on top of the pyramid, 3 m across, its hub at the origin. Warm air from the candles turns it."""
    b.turned([(.03, -.02), (.15, 0), (.17, .05), (.12, .16), (.04, .22), (.06, .27), (.004, .34)], "red", 16)
    for i in range(10):
        v = len(b.verts); b.block((.86, 0, 0), (1.24, .34, .03), "tan" if i % 2 else "wood", .012, _rx(28)); b.plain((.22, 0, 0), (.30, .06, .035), "wood_dark"); _shift(b, v, Matrix.Translation((0, 0, .08)) @ _rz(36 * i))


def xmas_icing(b):
    """Three metres of icing (or snow) dripping from an edge, front at -Y. Its top is at z = 0."""
    o, n = [(1.5, 0), (-1.5, 0)], 60
    drops = ((.12, .22), (.40, .36), (.70, .18), (.98, .42), (1.28, .24), (1.55, .33), (1.86, .20), (2.12, .40), (2.42, .26), (2.72, .35), (2.92, .16))
    for i in range(n + 1):
        x = 3 * i / n; o.append((x - 1.5, -.13 - max([0] + [(d - .13) * max(0, 1 - ((x - at) / .15) ** 2) ** .5 for at, d in drops])))
    b.rings([[(x, y, z + (0 if z == 0 else e)) for x, z in o] for y, e in ((-.075, .02), (-.05, 0), (.03, 0), (.045, .01))], "white", W, level=0)


def xmas_snowfort(b):
    """A snow castle built by children, 3.2 m wide and open at the back (+Y), with a stock of snowballs. 1.25 m high."""
    k = 9
    for h in range(4):
        m = k + (h % 2)
        for i in range(m):
            if h == 3 and i % 2: continue
            a = math.radians(188 + 164 * (i + .5) / m); r = 1.36 - .05 * h; v = len(b.verts); b.block((0, 0, .155), (.50 - .02 * h, .40 - .04 * h, .30), "white" if (i * 3 + h) % 4 else "shirt_blue", .07); _shift(b, v, _at(r * math.cos(a) * 1.08, .42 + r * math.sin(a), h * .295, math.degrees(a) + 90))
    b.turned([(.2, -.02), (1.62, 0), (1.52, .07), (1.30, .10), (.3, .02)], "white", 24, (0, .42, 0))
    for i, (x, y, z) in enumerate(((-.62, .30, .13), (-.40, .22, .13), (-.52, .12, .13), (-.74, .14, .13), (-.52, .22, .30), (.66, .16, .13), (.80, .30, .13))): b.ball((x, y, z), .11, "white", W, 9, 6)
    _bar(b, (1.38, .36, .5), (1.42, .36, 2.05), .022, "wood", 7); b.rings([[(1.44, .345 + e, 2.02), (1.44, .345 + e, 1.62), (2.0, .40 + e, 1.80)] for e in (0, .03)], "red", W, level=0)


PROPS["xmas_snowfort"] = (xmas_snowfort, ())
PROPS["xmas_tree"] = (xmas_tree, (1, 1))
for _n, _a in (("red", ("red", "ginger", "GINGERBREAD")), ("green", ("leaf_dark", "mugs", "HOT PUNCH")), ("blue", ("navy", "toys", "WOODEN TOYS")), ("gold", ("mustard", "baubles", "BAUBLES"))): PROPS["xmas_stall_" + _n] = (lambda b, light=False, a=_a: xmas_stall(b, light, *a), (1, 1))
for _n, _f in (("xmas_cane", xmas_cane), ("xmas_nutcracker", xmas_nutcracker), ("xmas_presents", xmas_presents), ("xmas_pyramid", xmas_pyramid)): PROPS[_n] = (_f, (1, 1))
for _n, _f in (("santa_sled", santa_sled), ("xmas_deer", xmas_deer), ("xmas_rudolf", xmas_rudolf), ("xmas_ginger_man", xmas_ginger_man), ("xmas_machine", xmas_machine), ("xmas_rotor", xmas_rotor), ("xmas_icing", xmas_icing)): PROPS[_n] = (_f, ())
for _n, _w, _c, _i, _s in (("jingle", "JINGLE SQUARE", "red_dark", "gold", 6.4), ("elves", "SANTA'S WORKSHOP", "leaf_dark", "cream", 6.4), ("ginger", "CRUMBLE COTTAGE", "maroon", "white", 4.4)):
    PROPS["sign_" + _n] = (lambda b, a=(_w, _c, _i, _s): shop_sign(b, *a), ())


# ================================================================== the race track
def _tyre(b, x, y, z, r, w, color="ink", n=14, rot=None):
    """A tyre lying flat (or turned by rot), its lowest side at z."""
    b.turned([(r * .48, w * .45), (r * .56, 0), (r * .90, 0), (r, w * .22), (r, w * .78), (r * .90, w), (r * .56, w), (r * .48, w * .55)], color, n, (x, y, z), rot)


def race_car(b, light=False, paint="red", stripe="cream", num="7", pit=False):
    """A friendly fat racing car, 4.5 m long, nose at -Y. pit: up on stands, without its back wheels and engine cover."""
    n, z0 = (14, 14) if light else (20, 24), .16 if pit else 0; first = len(b.verts); n, m = n
    _loft(b, [(-2.12, .31, .07, .05), (-2.06, .32, .15, .09), (-1.70, .37, .21, .13), (-1.10, .46, .27, .19), (-.55, .53, .36, .25), (.0, .55, .42, .28)] + ([(.55, .55, .42, .29), (.70, .55, .36, .24)] if pit else [(.60, .57, .42, .30), (1.20, .58, .32, .28), (1.75, .56, .19, .20), (1.95, .54, .08, .09)]), lambda r, k: stripe if k in (m // 4 - 1, m // 4) else paint, m, 2.6)
    for s in (1, -1):
        _loft(b, [(-.42, .40, .10, .10), (-.36, .41, .19, .17), (.0, .42, .23, .19), (.70, .42, .20, .18), (1.12, .40, .10, .10)], paint, m, 3.2); _shift(b, len(b.verts) - m * 5, Matrix.Translation((s * .52, 0, 0)))
        b.block((s * .52, -.41, .42), (.26, .04, .20), "ink", .015)
        b.shape(circle(.135, 18, 0, 0), "white", side(s * .765, s, .28, .43)); b.text(num, .20, "ink", side(s * .772, s, .28, .43), 1)
        wheel(b, s * .80, -1.35, .33, .28, stripe, n=n)
        if not pit: wheel(b, s * .80, 1.30, .39, .38, stripe, n=n)
        for y, z, zz in ((-1.35, .33, .44), (1.30, .39, .56)):
            if light: break
            for d in (-.22, .18): _bar(b, (s * .20, y + d * 1.3, zz), (s * .68, y, z + .04), .018, "charcoal", 5)
        b.tube([(s * .27, -.42, .86), (s * .47, -.44, .90)], .012, "charcoal", W, 5, level=0); b.block((s * .52, -.44, .91), (.15, .06, .09), paint, .025)
        b.block((s * .77, -2.02, .24), (.03, .46, .20), stripe, .012); b.block((s * .56, 1.98, .98), (.03, .50, .42), stripe, .012)
        if not pit: _pipe(b, [(s * .28, .95, .72), (s * .40, 1.15, .78), (s * .40, 2.05, .72)], .045, "steel", 8, .1)
    b.block((0, -2.02, .20), (1.52, .36, .035), paint, .012); b.block((0, -1.90, .27), (1.52, .16, .025), stripe, .010)
    b.block((0, 1.98, 1.12), (1.09, .34, .04), paint, .015, _rx(-8)); b.block((0, 2.10, .98), (1.09, .20, .03), stripe, .012, _rx(-18)); b.block((0, 1.86, .72), (.09, .16, .60), "charcoal", .03)
    # cockpit
    b.rings([[(.235 * math.cos(t), -.02 + q * math.sin(t), z) for t in [2 * math.pi * k / 16 for k in range(16)]] for z, q in ((.60, .36), (.835, .40))], "ink", W, level=0); ring(b, .30, .045, "ink", (0, -.02, .815), Matrix.Scale(1.35, 4, Vector((0, 1, 0))), 20, 6)
    b.block((0, .26, .90), (.36, .12, .34), "leather", .05, _rx(-10)); b.tube([(0, -.34, .74), (0, -.24, .90)], .02, "charcoal", W, 6, level=0); ring(b, .11, .018, "charcoal", (0, -.23, .91), _rx(60), 14, 5)
    b.rings([[((.31 - e) * math.cos(t), -.02 - (.46 - e) * math.sin(t), z) for e in (0, .02) for t in ([math.pi * (.12 + .76 * i / 8) for i in range(9)] if e == 0 else [math.pi * (.88 - .76 * i / 8) for i in range(9)])] for z in (.83, 1.00)], "glass", W, level=0)
    if not pit:
        _loft(b, [(.42, 1.02, .13, .17), (.46, 1.03, .165, .205), (.62, 1.03, .165, .205), (.95, .97, .13, .19), (1.35, .84, .075, .13), (1.72, .74, .03, .05)], paint, 12 if light else 16, 2.4); b.ball((0, .43, 1.09), (.10, .04, .085), "ink", W, 12, 7)
    else:
        b.block((0, 1.10, .58), (.44, .72, .36), "steel", .04)
        for s in (1, -1):
            for i in range(3): b.turned([(.05, 0), (.065, .01), (.065, .10), (.05, .11)], "red_dark" if i % 2 else "brass", 8, (s * .13, .86 + i * .22, .75)); b.tube([(s * .22, .88 + i * .22, .60), (s * .38, .92 + i * .22, .66), (s * .42, 1.20 + i * .1, .50)], .035, "tan", W, 6, level=0)
        _bar(b, (-.62, 1.36, .44), (.62, 1.36, .44), .05, "charcoal", 8)
    f = lambda x, y, o=0.0: (x, -1.66 + y, .512 + y * .205 + o); b.shape(circle(.13, 18), "white", raise_by(f, .012)); b.text(num, .19, "ink", raise_by(f, .021), 1)
    if pit:
        _shift(b, first, _rx(0) @ Matrix.Translation((0, 0, z0)))
        for s in (1, -1):
            b.turned([(.02, .43), (.05, .43), (.05, .37), (.03, .36), (.03, .12), (.18, .02), (.18, 0), (.02, 0)], "red", 8, (s * .52, 1.30, z0 - .10)); _tyre(b, s * .82, -1.35, 0, .30, .16, "charcoal")


def race_tyre_wall(b, light=False):
    """Stacked tyres with a painted front, 2.9 m along X, 1.05 m high and 0.7 m deep. Two can stand next to each other."""
    for i in range(4):
        for h in range(4): _tyre(b, -1.08 + i * .72 + .02 * math.sin(i * 5 + h * 3), .02 * math.cos(i * 3 + h * 2), h * .262, .355, .255, ("red", "white")[(i + h) % 2] if h in (1, 3) or (i + h) % 4 == 0 else "ink", 8 if light else 14)
    b.block((0, -.368, .62), (2.86, .02, .16), "charcoal", .006)
    if not light: b.block((0, -.382, .62), (1.5, .008, .11), "mustard", .003); b.text("DRIVE CAREFULLY", .095, "ink", front(-.389, 0, .62), 1)


def race_gantry(b, light=False):
    """The start gantry over the track: 13.4 m along X, 6.4 m tall, feet at x = +-6.4. Five red lamps."""
    for s in (1, -1):
        b.block((s * 6.4, 0, .15), (.9, .9, .30), "tile_a", .04)
        for x, y in ((-.22, -.22), (.22, -.22), (.22, .22), (-.22, .22)): _bar(b, (s * 6.4 + x, y, .28), (s * 6.4 + x, y, 5.9), .045, "steel", 6)
        for i in range(4 if light else 9):
            h = 5.5 / (4 if light else 9); z = .32 + i * h
            for k, (p, q) in enumerate((((-.22, -.22), (.22, -.22)), ((.22, -.22), (.22, .22)), ((.22, .22), (-.22, .22)), ((-.22, .22), (-.22, -.22)))): p, q = (p, q) if (i + k) % 2 else (q, p); _bar(b, (s * 6.4 + p[0], p[1], z), (s * 6.4 + q[0], q[1], z + h), .022, "steel", 4)
    for y in (-.22, .22):
        for z in (4.9, 5.9): _bar(b, (-6.6, y, z), (6.6, y, z), .045, "steel", 6)
        k = 7 if light else 14
        for i in range(k): x = -6.2 + 12.4 * i / k; _bar(b, (x, y, 4.9 if i % 2 else 5.9), (x + 12.4 / k, y, 5.9 if i % 2 else 4.9), .022, "steel", 4)
    b.block((0, -.32, 5.48), (8.2, .10, 1.30), "red", .04); b.block((0, .32, 5.48), (8.2, .10, 1.30), "navy", .04)
    b.text("FULL THROTTLE", .92, "cream", front(-.379, 0, 5.52), 1); b.text("FINISH", 1.0, "cream", back(.379, 0, 5.52), 1)
    for i in range(20):
        for j in range(2):
            if (i + j) % 2 == 0: b.plain((-3.9 + i * .4105, 0, 6.24 + j * .22), (.40, .60, .215), "white")
            elif not light: b.plain((-3.9 + i * .4105, 0, 6.24 + j * .22), (.40, .58, .215), "ink")
    b.block((0, -.30, 4.50), (3.6, .30, .62), "ink", .06)
    for i in range(5): b.turned([(.17, 0), (.235, .01), (.235, .16), (.21, .17), (.20, .02)], "charcoal", 12, (-1.36 + i * .68, -.44, 4.50), _rx(90)); b.ball((-1.36 + i * .68, -.47, 4.50), (.18, .06, .18), "red" if i < 4 else GLOW, W, 10, 6)


def race_podium(b):
    """First, second and third place, 4.2 m wide, with a backdrop 3.1 m tall."""
    b.block((0, .62, 1.55), (4.2, .16, 3.10), "navy", .03); b.block((0, .62, 3.12), (4.36, .24, .14), "gold", .03)
    for x in range(21):
        for z in range(2):
            if (x + z) % 2 == 0: b.plain((-2.0 + x * .20, .535, 2.74 + z * .20), (.20, .02, .20), "white")
    b.text("WINNERS EAT FIRST", .34, "gold", front(.532, 0, 2.38), 1)
    for x, h, c, t in ((0, .78, "gold", "1"), (-1.30, .52, "steel", "2"), (1.30, .34, "brass", "3")):
        b.block((x, 0, h / 2), (1.26, 1.0, h), "white", .03); b.block((x, 0, h + .012), (1.18, .92, .045), "red", .012); b.block((x, -.505, h / 2), (.62 if h > .5 else .44, .02, h * .72), c, .006); b.text(t, h * .72, "ink", front(-.523, x, h / 2), 1)
    ring(b, .34, .06, "leaf", (0, .50, 1.66), _rx(90), 22, 7); _star(b, (0, .50, 1.66), .20, .05, "gold")
    for i in range(14): a = 2 * math.pi * i / 14; b.ball((.40 * math.cos(a), .47, 1.66 + .40 * math.sin(a)), (.09, .025, .045), "leaf_dark", W, 7, 4, _ry(-math.degrees(a) - 50))
    b.turned([(.03, .80), (.075, .81), (.075, 1.02), (.03, 1.12), (.03, 1.22), (.036, 1.23), (.02, 1.25)], lambda r, k: "gold" if r > 3 else "leaf_dark", 12, (.36, -.22, .025))
    for x in (-1.5, 1.5): _bar(b, (x, .70, 2.4), (x, 1.12, .04), .04, "steel", 7); b.plain((x, 1.10, .03), (.30, .24, .06), "charcoal")
    for z in (.9, 2.1): b.plain((0, .71, z), (3.9, .05, .10), "steel")


def race_cup(b):
    """The Grand Prix cup as a monument: 3 m of polished gold on a stone foot."""
    b.block((0, 0, .15), (1.5, 1.5, .30), "tile_b", .04); b.block((0, 0, .60), (1.10, 1.10, .62), "charcoal", .04); b.block((0, -.558, .60), (.74, .02, .30), "gold", .006); b.text("GRAND PRIX", .115, "ink", front(-.573, 0, .60), 1)
    b.turned([(.30, .85), (.46, .92), (.46, 1.00), (.30, 1.08), (.12, 1.22), (.11, 1.40), (.17, 1.46), (.11, 1.52), (.20, 1.64), (.44, 1.86), (.56, 2.20), (.60, 2.62), (.66, 2.70), (.64, 2.76), (.57, 2.72), (.52, 2.30), (.05, 2.20)], "gold", 30)
    for s in (1, -1): _run(b, [(s * (.55 + .30 * math.sin(a)), 0, 2.16 + .30 * math.cos(a)) for a in [-.25 + 3.3 * i / 14 for i in range(15)]], .05, "gold", 8); b.ball((s * .50, 0, 1.84), .07, "brass", W, 10, 7)
    _star(b, (0, -.57, 2.26), .19, .06, "white"); b.turned([(.565, 2.44), (.61, 2.46), (.612, 2.54), (.565, 2.56)], "brass", 30)


def race_tools(b, light=False):
    """The mechanics' tool cabinet on wheels, 1.3 m wide, 1.6 m with its back board."""
    b.block((0, 0, .56), (1.26, .56, .88), "red", .03); b.block((0, 0, 1.02), (1.32, .62, .05), "charcoal", .015)
    for sx in (1, -1):
        for sy in (1, -1): b.turned([(.04, -.02), (.06, -.018), (.06, .018), (.04, .02)], "ink", 10, (sx * .52, sy * .20, .06), AX)
    for i, h in enumerate((.10, .12, .16, .24)):
        z = .93 - sum((.10, .12, .16, .24)[:i]) - i * .03 - h / 2; out = .22 if i == 1 else 0; b.block((-.02, -.285 - out, z), (1.16, .03, h), "red_dark", .008); b.plain((-.02, -.312 - out, z + h * .22), (.60, .02, .022), "steel")
        if out: b.plain((-.02, -.18 - out / 2 + .02, z - .04), (1.10, out + .02, .02), "charcoal"); [_bar(b, (-.5 + k * .16, -.33, z + .02), (-.44 + k * .16, -.46, z + .02), .014, "steel", 5) for k in range(7)]
    b.block((0, .27, 1.34), (1.26, .04, .58), "steel", .01)
    if light: return
    for i in range(6):          # spanners, from small to large
        x, l = -.52 + i * .125, .14 + i * .04; b.plain((x, .24, 1.50 - l / 2), (.022, .02, l), "charcoal"); b.turned([(.012, -.010), (.026 + .003 * i, -.009), (.026 + .003 * i, .009), (.012, .010)], "charcoal", 8, (x, .24, 1.50), AY)
    _bar(b, (.36, .235, 1.52), (.36, .235, 1.22), .016, "wood", 6); b.block((.36, .225, 1.52), (.16, .05, .06), "charcoal", .015)
    b.turned([(.05, 1.045), (.075, 1.05), (.075, 1.20), (.03, 1.26), (.03, 1.29), (.01, 1.30)], "mustard", 12, (.44, -.05, 0)); b.turned([(.03, 1.045), (.045, 1.05), (.05, 1.14), (.04, 1.14), (.035, 1.06)], "cream", 10, (-.46, -.08, 0)); b.block((.02, -.05, 1.07), (.34, .10, .045), "iris_blue", .015, _rz(20)); _bar(b, (-.28, -.16, 1.065), (-.06, .06, 1.065), .02, "steel", 6)


def race_tyre_rack(b, light=False):
    """Eight new tyres on a rack, 2.5 m along X, 1.75 m tall."""
    for s in (1, -1):
        for y in (-.27, .27): b.plain((s * 1.22, y, .88), (.05, .05, 1.76), "red")
        b.plain((s * 1.22, 0, 1.73), (.05, .50, .05), "red")
    for z in (.10, .96):
        for y in (-.17, .17): _bar(b, (-1.22, y, z), (1.22, y, z), .028, "steel", 6)
    for r in range(2):
        for i in range(4): x = -.90 + i * .60; _tyre(b, x - .17, 0, .10 + .345 + r * .86, .36, .34, "ink", 10 if light else 18, AX); c = ("red", "mustard", "white", "leaf")[(i + r) % 4]; [ring(b, .295, .016, c, (x + s * .172, 0, .445 + r * .86), AX, 10 if light else 18, 4) for s in (1, -1)]
    b.block((0, -.29, 1.62), (1.1, .03, .20), "cream", .008); b.text("NOT DONUTS", .14, "red_dark", front(-.309, 0, 1.62), 1)


def race_fuel(b):
    """Fuel tower on a trolley with a fat hose, 2.6 m tall."""
    b.block((0, 0, .20), (1.10, .90, .14), "charcoal", .03)
    for sx in (1, -1):
        for sy in (1, -1): _tyre(b, sx * .46 - .05, sy * .36, .13, .13, .10, "ink", 10, AX); _bar(b, (sx * .40, sy * .30, .24), (sx * .30, sy * .22, 1.70), .03, "steel", 6)
    b.turned([(.30, 1.30), (.46, 1.36), (.50, 1.44), (.50, 2.26), (.46, 2.36), (.20, 2.44), (.10, 2.45), (.10, 2.54), (.02, 2.55)], "mustard", 26); b.turned([(.49, 1.80), (.512, 1.81), (.512, 1.95), (.49, 1.96)], "ink", 26); b.text("SODA", .20, "ink", front(-.52, 0, 2.10), 1)
    _pipe(b, [(0, 0, 1.36), (0, -.02, 1.06), (.58, -.10, 1.02), (.66, -.14, .50), (.62, -.50, .06), (-.10, -.62, .055), (-.62, -.40, .055)], .05, "ink", 9, .22); _bar(b, (-.60, -.41, .07), (-.84, -.32, .075), .055, "red", 9); _bar(b, (-.82, -.325, .075), (-.96, -.27, .075), .032, "steel", 8)
    b.turned([(.10, 0), (.13, .01), (.13, .05), (.10, .06)], "cream", 14, (0, -.30, .92), _rx(90)); b.plain((.02, -.37, .95), (.012, .01, .08), "red"); b.plain((0, -.27, .92), (.05, .10, .05), "steel")


def race_flag(b):
    """A chequered flag, 5 m tall, blowing towards +X."""
    b.turned([(.20, 0), (.24, .02), (.24, .10), (.08, .16)], "charcoal", 14); b.turned([(.045, .1), (.035, 4.95), (.07, 5.0), (.07, 5.06), (.01, 5.12)], "steel", 10)
    at = lambda u, v: Vector((.05 + 1.95 * u, .20 * math.sin(u * 7.2 + v * .8) * u, 4.85 - 1.30 * v - .10 * u * u))
    for i in range(12):
        for j in range(4):
            q = [at((i + p) / 12, (j + r) / 4) for p, r in ((0, 0), (1, 0), (1, 1), (0, 1))]; c = "ink" if (i // 2 + j) % 2 else "white"; o = Vector((0, .008, 0)); b.raw([v - o for v in q], [(3, 2, 1, 0)], [c], W); b.raw([v + o for v in q], [(0, 1, 2, 3)], [c], W)


def race_merch(b, light=False):
    """Fan stall, 2.7 m along X, counter at 0.98 m: caps, scarves and foam fingers."""
    b.block((0, .05, .46), (2.6, .70, .92), "navy", .03); b.block((0, 0, .95), (2.72, .96, .06), "white", .015)
    for i in range(13): b.plain((-1.2 + i * .20, -.306, .12 + .20 * (i % 2)), (.20, .02, .20), "white"); b.plain((-1.2 + i * .20, -.306, .12 + .20 * ((i + 1) % 2)), (.20, .016, .20), "ink")
    b.text("FAN SHOP", .30, "gold", front(-.306, 0, .68), 1)
    for s in (1, -1): b.block((s * 1.28, .40, 1.70), (.07, .07, 1.50), "steel", .012)
    b.block((0, .40, 1.92), (2.5, .04, .96), "red", .01); b.block((0, .40, 2.46), (2.76, .12, .10), "white", .02)
    for i in range(4):          # foam fingers: we are number one
        x, c = -.92 + i * .61, ("mustard", "teal", "orange", "leaf")[i]; b.block((x, .33, 1.74), (.26, .09, .28), c, .04); b.block((x - .06, .33, 2.02), (.10, .085, .40), c, .035); b.block((x + .15, .33, 1.74), (.12, .08, .09), c, .03, _ry(-30))
        for k in range(3): b.plain((x + .02 + .035 * k, .282, 1.80), (.010, .008, .12), "ink") if not light else None
    for i in range(3): x = -.80 + i * .80; c = ("red", "navy", "mustard")[i]; b.turned([(.10, .98), (.105, .99), (.09, 1.06), (.03, 1.10), (.01, 1.105)], c, 10 if light else 16, (x, .20, 0)); b.block((x, .07, .995), (.16, .12, .016), c, .006)


def race_truck(b, light=False, paint="red", stripe="cream", words="TEAM CRUMB"):
    """A racing team's transporter, 9.8 m along Y with its cab at -Y, 3.7 m tall, 2.6 m wide."""
    n = 12 if light else 20
    b.block((0, 1.35, 2.22), (2.50, 7.0, 2.60), paint, .08); b.plain((0, 1.35, .80), (2.0, 6.8, .24), "ink"); b.block((0, 1.35, 3.56), (2.30, 6.7, .10), stripe, .03)
    b.block((0, -3.50, 1.72), (2.44, 2.10, 2.30), stripe, .16); b.block((0, -3.40, .62), (2.30, 2.2, .34), "charcoal", .05); b.block((0, -4.50, .60), (2.46, .24, .42), paint, .07); b.block((0, -3.30, 3.02), (2.20, 1.4, .42), paint, .14)
    b.block((0, -4.555, 2.12), (2.10, .04, .82), "ink", .012); b.block((0, -4.565, 1.28), (1.40, .04, .46), "charcoal", .01)
    for i in range(4): b.plain((0, -4.592, 1.12 + i * .10), (1.30, .014, .03), "steel")
    for s in (1, -1):
        b.block((s * .92, -4.62, .66), (.34, .05, .18), GLOW, .02); b.block((s * 1.235, -3.75, 2.10), (.03, .80, .72), "ink", .01); b.block((s * 1.34, -4.30, 2.05), (.18, .08, .46), "charcoal", .03); b.block((s * 1.05, 4.87, .95), (.30, .05, .18), "red", .02)
        for y in (-3.55, 2.95, 3.95): wheel(b, s * 1.02, y, .48, .34, "steel", n=n)
        for j in range(3): b.plain((s * 1.262, 1.35, 1.20 + j * .16), (.012, 6.85, .09), stripe if j != 1 else "ink")
        for i in range(8):
            if not light: b.plain((s * 1.262, -1.70 + i * .30, 3.18 + .15 * (i % 2)), (.012, .30, .15), "white"); b.plain((s * 1.262, -1.70 + i * .30, 3.33 - .15 * (i % 2)), (.010, .30, .15), "ink")
        b.text(words, .62, stripe, side(1.262 * s, s, 1.55, 2.28), 1)
        b.block((s * .62, 4.875, 2.20), (1.16, .05, 2.40), stripe, .02); b.plain((s * .16, 4.91, 2.0), (.05, .03, 1.5), "steel")
    b.tube([(-1.12, -2.36, 1.0), (-1.12, -2.36, 3.7)], .07, "steel", W, 8, level=0)


for _n, _a in (("red", ("red", "cream", "TEAM CRUMB")), ("teal", ("teal", "mustard", "CHEDDAR GP")), ("blue", ("navy", "orange", "SODA RACING"))): PROPS["race_truck_" + _n] = (lambda b, light=False, a=_a: race_truck(b, light, *a), (1, 1))
PROPS["race_car_red"] = (race_car, (1, 1))
for _n, _a in (("teal", ("teal", "mustard", "4")), ("yellow", ("mustard", "ink", "88")), ("blue", ("navy", "red", "13")), ("white", ("white", "maroon", "2"))): PROPS["race_car_" + _n] = (lambda b, light=False, a=_a: race_car(b, light, *a), (1, 1))
PROPS["race_car_pit"] = (lambda b, light=False: race_car(b, light, "orange", "white", "21", True), (1, 1))
for _n, _f in (("race_tyre_wall", race_tyre_wall), ("race_gantry", race_gantry), ("race_tools", race_tools), ("race_tyre_rack", race_tyre_rack), ("race_merch", race_merch)): PROPS[_n] = (_f, (1, 1))
for _n, _f in (("race_podium", race_podium), ("race_cup", race_cup), ("race_fuel", race_fuel), ("race_flag", race_flag)): PROPS[_n] = (_f, ())
for _n, _w, _c, _i, _s in (("pitlane", "PIT LANE", "ink", "mustard", 4.4), ("spanner", "THE GREASY SPANNER", "maroon", "cream", 6.4), ("control", "RACE CONTROL", "navy", "cream", 4.4)):
    PROPS["sign_" + _n] = (lambda b, a=(_w, _c, _i, _s): shop_sign(b, *a), ())


# ================================================================== the canal city
def _hull(b, half, wide, low, high, sheer, outside, rim, inside, m=26, deck=.30):
    """A slim wooden boat along Y, open in the middle, closed at both ends."""
    rs = []
    for i in range(m + 1):
        u = -1 + 2 * i / m; y = half * u; w = max(.035, wide * (1 - abs(u) ** 2.3) ** .85); t = high + sheer * abs(u) ** 2.6; z = low + (high + sheer * .55 - low) * abs(u) ** 3.2; f = t - .03 - deck * max(0, 1 - abs(u / .82) ** 6)
        i0, i1 = max(.012, w - .07), max(.008, w - .10)
        rs.append([(w, y, t), (w * .97, y, (t + z) / 2), (w * .62, y, z), (-w * .62, y, z), (-w * .97, y, (t + z) / 2), (-w, y, t), (-i0, y, t + .012), (-i1, y, f), (i1, y, f), (i0, y, t + .012)])
    b.rings(rs, lambda r, k: rim if k in (5, 9) else inside if k in (6, 7, 8) else outside, W, level=0)


def gondola_boat(b):
    """A black and gold gondola with a red love seat, 8.2 m along Y, its steel comb at -Y. The water is at z = 0.1."""
    _hull(b, 3.9, .72, .02, .52, .62, "ink", "gold", "red_dark")
    # the comb on the bow, and the curl at the stern
    extrude(b, [(-3.72, .92), (-3.92, 1.10), (-4.02, 1.40), (-4.00, 1.66), (-3.86, 1.80), (-3.66, 1.78), (-3.62, 1.66), (-3.78, 1.62), (-3.86, 1.46), (-3.82, 1.24), (-3.62, 1.06)], -.025, .025, "steel", .010)
    for i in range(6): b.block((0, -4.06 + .015 * abs(i - 3), 1.14 + i * .085), (.045, .20, .045), "steel", .010, _rx(4 * (i - 2)))
    b.block((0, -3.72, 1.40), (.045, .22, .045), "steel", .010)
    _run(b, [(0, 3.70, 1.02), (0, 3.90, 1.22), (0, 4.00, 1.46), (0, 3.92, 1.66), (0, 3.76, 1.68), (0, 3.70, 1.56)], [.05, .05, .045, .04, .035, .03], "gold", 9)
    # the seat for two
    for s in (1, -1):
        b.block((s * .30, .10, .43), (.52, .58, .16), "red", .06); b.block((s * .50, .16, .60), (.10, .62, .26), "gold", .035); b.ball((s * .50, -.16, .74), .055, "gold", W, 10, 7)
        b.block((s * .34, -1.30, .36), (.36, .36, .14), "red", .05); b.block((s * .52, -.60, .50), (.05, .90, .16), "gold", .02)
        for y in (-2.2, -1.7, 1.9): b.ball((s * (.74 * (1 - abs(y / 3.9) ** 2.3) ** .85 - .03), y, .545 + .62 * abs(y / 3.9) ** 2.6), .045, "gold", W, 8, 6)
        _run(b, [(s * .60, .5, .80), (s * .66, .1, .70), (s * .68, -.6, .62), (s * .66, -1.3, .66)], .022, "gold", 6)
    b.block((0, .46, .82), (1.08, .13, .72), "red", .06, _rx(-10)); b.tube([(-.56, .50, 1.10), (-.35, .52, 1.26), (0, .53, 1.34), (.35, .52, 1.26), (.56, .50, 1.10)], .045, "gold", W, 9, level=0); _heart(b, 0, .50, 1.36, .13, "gold", "red")
    # carpet, bouquet, lantern and oar
    b.plain((0, 1.40, .56), (.70, 1.0, .05), "maroon"); b.plain((0, 1.40, .59), (.52, .84, .02), "gold"); b.plain((0, 2.95, .87), (.34, .60, .05), "maroon")
    b.turned([(.05, .28), (.10, .32), (.13, .56), (.11, .57)], "teal", 12, (0, -2.05, .10)); [b.ball((.11 * math.cos(i * 1.3), -2.05 + .11 * math.sin(i * 1.3), .76 + .05 * (i % 3)), .075, ("red", "lip1", "white", "mustard")[i % 4], W, 8, 6) for i in range(7)]; [b.ball((.09 * math.cos(i * 1.6 + .5), -2.05 + .09 * math.sin(i * 1.6 + .5), .70), (.09, .09, .05), "leaf", W, 7, 5) for i in range(4)]
    _bar(b, (0, 2.45, .78), (0, 2.45, 1.32), .018, "gold", 7); b.turned([(.03, 1.30), (.09, 1.32), (.09, 1.35), (.03, 1.36)], "gold", 8, (0, 2.45, 0)); b.turned([(.06, 1.355), (.075, 1.36), (.085, 1.54), (.05, 1.545)], GLOW, 8, (0, 2.45, 0)); b.turned([(.04, 1.54), (.11, 1.555), (.05, 1.64), (.01, 1.70)], "gold", 8, (0, 2.45, 0))
    b.block((.60, 2.05, .80), (.07, .12, .44), "wood", .025); b.block((.64, 2.0, 1.0), (.16, .07, .07), "wood", .025); _bar(b, (.62, 3.3, 1.72), (.68, -1.2, .52), .026, "wood", 8); b.block((.69, -1.72, .385), (.035, 1.10, .15), "wood", .014, _rx(-14.6) @ _rx(29.2))


def canal_barge(b):
    """The greengrocer's boat, 5.6 m along Y: crates of vegetables, pizza boxes and a parasol."""
    _hull(b, 2.8, .92, .02, .46, .34, "teal", "cream", "wood", 20, .24)
    for i, (x, y, z, t, c) in enumerate(((-.40, -1.30, .30, 5, "red"), (.42, -1.25, .30, -4, "leaf"), (0, -.50, .30, 88, "orange"), (-.45, .15, .30, 3, "maroon"), (.45, .20, .30, -6, "mustard"), (-.36, -1.25, .55, -8, "leaf_dark"))):
        v = len(b.verts); b.plain((0, 0, .03), (.70, .46, .05), "wood")
        for s in (1, -1):
            for q in (.08, .20): b.plain((s * .34, 0, q), (.025, .46, .085), "tan"); b.plain((0, s * .22, q), (.70, .025, .085), "tan")
        for k in range(11): b.ball((-.25 + .125 * (k % 5) + .05 * (k // 5 % 2), -.13 + .13 * (k // 5), .22 + .02 * (k % 3)), (.085, .085, .07 if c != "leaf" else .09), c, W, 7, 5)
        _shift(b, v, _at(x * .82, y, z - .02, t) @ Matrix.Scale(.80, 4))
    for i in range(6): b.plain((.02 * math.sin(i * 2), .95, .33 + i * .062), (.48, .48, .055), "white" if i % 2 else "card")
    b.block((0, 1.60, .52), (1.20, .34, .06), "wood_dark", .015); _bar(b, (0, .52, .25), (0, .52, 2.45), .028, "wood", 8)
    k = 10; v = [(1.25 * math.cos(2 * math.pi * i / k), .52 + 1.25 * math.sin(2 * math.pi * i / k), 2.12) for i in range(k)]; b.rings([[(x, y, z - .05) for x, y, z in v], v, [(x * .5, .52 + (y - .52) * .5, 2.36) for x, y, z in v], [(x * .03, .52 + (y - .52) * .03, 2.50) for x, y, z in v]], lambda r, i: "mustard" if i % 2 else "white", W, level=0)


def canal_poles(b):
    """Three striped mooring poles leaning on each other, 3.6 m tall."""
    for x, y, h, c, lx, ly in ((-.24, .06, 3.5, "iris_blue", .10, .0), (.22, .12, 3.15, "red", -.10, -.02), (.02, -.26, 2.8, "iris_blue", .02, .12)):
        way = [(x + lx * z / h, y + ly * z / h, z) for z in [-.02 + (h + .02) * i / 16 for i in range(17)]]; _run(b, way, .085, lambda r, k, c=c: c if k % 6 < 3 else "white", 12, .38)
        b.turned([(.06, -.02), (.11, 0), (.11, .05), (.05, .08), (.09, .14), (.10, .20), (.07, .26), (.01, .29)], "gold", 12, (x + lx, y + ly, h))


def canal_parapet(b, light=False):
    """One side of a bridge: a stone balustrade, 7 m along X and 0.36 m deep. The walk is flat, only the railing makes a hump."""
    up = lambda x: .78 + .62 * math.cos(math.pi * x / 7.0)
    b.plain((0, 0, .09), (6.7, .32, .18), "tile_b")
    k = 10 if light else 20
    for a, h, c, w in ((0, .13, "cream", .17), (-.13, .05, "tile_a", .13)): b.rings([[(x, y, up(x) + a + z) for y, z in ((-w, -h / 2), (w, -h / 2), (w, h / 2 - .02), (w - .03, h / 2), (-w + .03, h / 2), (-w, h / 2 - .02))] for x in [-3.3 + 6.6 * i / k for i in range(k + 1)]], c, W, level=0)
    n = 9 if light else 17
    for i in range(n): x = -3.04 + 6.08 * i / (n - 1); t = up(x) - .15; b.turned([(.055, .17), (.075, .22), (.05, .17 + (t - .17) * .30), (.085, .17 + (t - .17) * .55), (.045, .17 + (t - .17) * .86), (.07, t + .02)], "tile_a", 5 if light else 8, (x, 0, 0))
    for s in (1, -1): b.block((s * 3.38, 0, .55), (.40, .40, 1.10), "cream", .03); b.block((s * 3.38, 0, 1.13), (.48, .48, .08), "tile_a", .02); b.turned([(.08, 1.16), (.10, 1.20), (.16, 1.30), (.16, 1.40), (.09, 1.50), (.01, 1.54)], "tile_b", 8 if light else 14, (s * 3.38, 0, 0))
    for s in (1, -1): b.block((0, s * .13, .80), (.62, .10, .86), "cream", .025); _star(b, (0, s * .20, .88), .20, .04, "gold", 8, .5)


def canal_lamp(b):
    """A cast iron lamp with three pink globes, 3.7 m tall."""
    b.turned([(.26, 0), (.30, .02), (.30, .16), (.20, .22), (.16, .50), (.20, .56), (.09, .66), (.06, 1.0), (.05, 2.7), (.10, 2.74), (.10, 2.80), (.045, 2.86), (.04, 3.22), (.09, 3.26), (.09, 3.29), (.02, 3.30)], "leaf_dark", 14)
    b.ball((0, 0, 3.45), .17, GLOW, W, 14, 9); b.turned([(.15, 3.52), (.16, 3.54), (.08, 3.62), (.03, 3.72), (.01, 3.74)], "lip1", 14)
    for i in range(3):
        a = math.radians(90 + i * 120); c, s = math.cos(a), math.sin(a); _run(b, [(c * r, s * r, z) for r, z in ((.03, 2.55), (.14, 2.50), (.28, 2.52), (.42, 2.62), (.48, 2.76), (.48, 2.86))], .024, "leaf_dark", 7); b.ball((c * .28, s * .28, 2.66), .05, "gold", W, 8, 6)
        b.turned([(.04, 2.84), (.09, 2.87), (.09, 2.90), (.04, 2.91)], "leaf_dark", 10, (c * .48, s * .48, 0)); b.ball((c * .48, s * .48, 3.04), .15, GLOW, W, 12, 8); b.turned([(.13, 3.10), (.145, 3.12), (.07, 3.19), (.02, 3.27), (.008, 3.28)], "lip1", 12, (c * .48, s * .48, 0))


def canal_campanile(b, light=False):
    """The clock tower on the square: 4.2 m wide, 19 m tall, with a clock on every side and an open belfry."""
    b.block((0, 0, .30), (4.2, 4.2, .60), "tile_b", .05); b.block((0, 0, .70), (3.95, 3.95, .22), "cream", .04); b.plain((0, 0, 6.2), (3.4, 3.4, 11.0), "red_dark"); b.block((0, 0, 11.55), (3.9, 3.9, .22), "cream", .04); b.block((0, 0, 11.78), (4.1, 4.1, .26), "tile_a", .05)
    for i in range(4):
        v = len(b.verts)
        for s in (1, -1): b.plain((s * 1.52, -1.73, 6.1), (.44, .10, 10.7), "maroon")
        for x in (-.55, .55): b.plain((x, -1.715, 5.6), (.10, .05, 7.6), "maroon")
        for z in (4.0, 6.8): b.plain((0, -1.725, z), (.46, .08, 1.10), "cream"); b.plain((0, -1.755, z), (.30, .06, .92), "ink")
        b.turned([(1.20, 0), (1.30, .02), (1.30, .10), (1.16, .14)], "gold", 20 if light else 32, (0, -1.70, 9.75), _rx(90)); b.shape(circle(1.17, 20 if light else 32), GLOW if i % 2 == 0 else "cream", front(-1.852, 0, 9.75)); b.shape(circle(.60, 20), "iris_blue", front(-1.861, 0, 9.75))
        for k in range(0, 12, 3 if light else 1): a = k * math.pi / 6; _tilted(b, (.98 * math.sin(a), -1.865, 9.75 + .98 * math.cos(a)), (.07 if k % 3 else .11, .02, .20 if k % 3 else .28), "navy", _ry(math.degrees(a)))
        for a, l, w in ((-60, .62, .09), (100, .92, .06)): t = math.radians(a); _tilted(b, (l * .42 * math.sin(t), -1.885 - .02 * (l > .7), 9.75 + l * .42 * math.cos(t)), (w, .016, l), "ink", _ry(a))
        b.turned([(.08, 0), (.08, .06)], "gold", 12, (0, -1.87, 9.75), _rx(90)); _star(b, (0, -1.87, 10.06), .10, .02, "gold")
        # belfry: a corner pier, a slim column and the beam above
        b.block((-1.55, -1.55, 13.3), (.62, .62, 2.9), "red_dark", .03); b.turned([(.16, 11.9), (.20, 11.95), (.13, 12.05), (.12, 14.3), (.21, 14.45), (.21, 14.6)], "cream", 12, (0, -1.58, 0)); b.block((0, -1.55, 14.72), (3.8, .60, .30), "cream", .04); b.block((0, -1.62, 12.30), (2.5, .10, .10), "cream", .02)
        for k in range(0 if light else 6): b.turned([(.04, 11.9), (.06, 12.05), (.04, 12.27)], "cream", 6, (-1.05 + k * .42, -1.62, 0))
        _shift(b, v, _rz(90 * i))
    b.turned([(.10, 14.2), (.22, 14.1), (.34, 13.7), (.44, 13.2), (.62, 12.95), (.60, 12.90), (.40, 13.0), (.05, 13.1)], "brass", 20); b.ball((0, 0, 12.92), .13, "charcoal", W, 9, 7); b.block((0, 0, 14.30), (3.0, .16, .16), "wood_dark", .03)
    b.block((0, 0, 14.98), (4.2, 4.2, .24), "tile_a", .05); b.rings([[(s * r, t * r, z) for s, t in ((1, -1), (1, 1), (-1, 1), (-1, -1))] for r, z in ((1.9, 15.05), (1.85, 15.2), (1.0, 17.0), (.12, 18.6))], "teal", W, level=0)
    b.ball((0, 0, 18.68), .22, "gold", W, 14, 9); _bar(b, (0, 0, 18.8), (0, 0, 19.3), .03, "gold", 7)
    for y, z, r in ((0, 19.30, .20), (-.26, 19.52, .13)): b.ball((y, 0, z), (r, .06, r * .85), "gold", W, 12, 8)
    for s in (-.33, -.19): b.block((s, 0, 19.66), (.07, .05, .12), "gold", .015)
    _run(b, [(.16, 0, 19.28), (.36, 0, 19.30), (.44, 0, 19.50), (.36, 0, 19.64)], .03, "gold", 6)


def canal_gelato(b, light=False):
    """Ice cream counter, 3 m along X, 2.7 m tall. The ledge for customers is at 1.02 m."""
    b.block((0, .08, .48), (2.9, .94, .96), "white", .04)
    for i in range(12): b.plain((-1.33 + i * .242, -.402, .50), (.12, .02, .80), ("lip1", "iris_blue", "mustard")[i % 3])
    b.block((0, -.48, .995), (3.04, .36, .05), "cream", .015); b.block((0, .30, .99), (2.94, .60, .06), "steel", .01)
    for i in range(6):
        for j in range(2):
            x, y = -1.16 + i * .464, .14 + j * .30; c = ("lip1", "white", "brown", "leaf", "mustard", "red", "iris_blue", "cream", "tan", "orange", "lip2", "maroon")[(i * 5 + j * 3) % 12]
            b.plain((x, y, 1.05), (.42, .27, .08), "steel"); crown(b, (x, y, 1.10), .17, c, i + j * 7, .28, 8 if light else 12, 4 if light else 6, .62)
    b.rings([[(x, y, z) for y, z in ((-.27, 1.03), (-.22, 1.40), (-.06, 1.52), (-.06, 1.50), (-.20, 1.385), (-.245, 1.03))] for x in (-1.44, 1.44)], "glass", W, level=0); b.block((0, .10, 1.53), (2.92, .36, .03), "steel", .008)
    for s in (1, -1):
        for y in (-.28, .54): b.block((s * 1.44, y, 1.72), (.05, .05, 1.46), "gold", .010)
        for y, h in ((.26, .20), (.18, .16)): b.turned([(.012, 0), (.085, h), (.07, h + .01)], "tan", 10, (s * 1.18 + y * .4, y, 1.545))
    m = 6 if light else 12
    for i in range(m):
        w = 3.1 / m; x = -1.55 + w * i; b.rings([[(q, y, z) for y, z in ((-.66, 2.28), (.66, 2.62), (.66, 2.56), (-.66, 2.22))] for q in (x, x + w)], "lip1" if i % 2 else "white", W, level=0)
        o = [(0, 0)] + [(w * k / 5, -.05 - .10 * math.sin(math.pi * k / 5)) for k in range(6)] + [(w, 0)]; b.rings([[(x + p, y, 2.26 + q) for p, q in o] for y in (-.69, -.668)], "lip1" if i % 2 else "white", W, level=0)
    b.block((0, .56, 1.32), (.5, .03, .30), "leaf_dark", .01); b.text("NO SAMPLES", .07, "white", front(.542, 0, 1.36), 1)


def canal_cone(b):
    """The gelateria's giant cone with a face, 2.3 m tall."""
    b.turned([(.40, 0), (.44, .02), (.44, .10), (.14, .16)], "lip1", 20); b.turned([(.08, .10), (.13, .25), (.40, 1.18), (.36, 1.22)], "tan", 20)
    for i in range(10):
        a = 2 * math.pi * i / 10
        for d in (1, -1): _run(b, [((.108 + .29 * t) * 1.02 * math.cos(a + d * t * 1.1), (.108 + .29 * t) * 1.02 * math.sin(a + d * t * 1.1), .19 + .97 * t) for t in (0, .33, .66, 1)], .013, "card_dark", 4)
    b.turned([(.36, 1.14), (.45, 1.16), (.46, 1.26), (.40, 1.28)], "tan", 20)
    for x, y, z, r, c, s in ((0, 0, 1.46, .43, "lip1", 1), (-.05, .04, 1.85, .34, "cream", 4), (.04, .02, 2.14, .25, "leaf", 9)): crown(b, (x, y, z), r, c, s, .10, 18, 10, .80)
    for s in (1, -1): b.ball((s * .15, -.385, 1.55), (.05, .035, .07), "ink", W, 10, 7); b.ball((s * .165, -.415, 1.58), (.016, .012, .018), "white", W, 6, 4); b.ball((s * .26, -.335, 1.42), (.07, .03, .045), "red", W, 9, 6)
    _run(b, [(.11 * math.sin(a), -.418, 1.44 - .07 * math.cos(a)) for a in [-1.2 + 2.4 * i / 8 for i in range(9)]], .015, "ink", 6); b.ball((.06, .0, 2.40), .085, "red", W, 12, 8); b.tube([(.06, 0, 2.46), (.10, .02, 2.58)], .010, "leaf_dark", W, 5, level=0); b.block((-.22, .10, 2.26), (.05, .05, .50), "brown", .01, _ry(-24))


def canal_masks(b):
    """A wall of carnival masks, 2.7 m along X, 2.6 m tall, against a wall at +Y."""
    b.block((0, .06, 1.42), (2.6, .08, 2.20), "maroon", .02); b.block((0, .05, 2.56), (2.76, .16, .12), "gold", .03); b.block((0, .05, .28), (2.76, .20, .56), "wood_dark", .03)
    for s in (1, -1): b.block((s * 1.32, .05, 1.42), (.10, .14, 2.24), "gold", .03)
    looks = (("white", "gold", 0), ("gold", "red", 1), ("teal", "gold", 2), ("red", "ink", 3), ("cream", "maroon", 1), ("navy", "gold", 0), ("mustard", "teal", 2), ("white", "ink", 4))
    for i, (c, e, kind) in enumerate(looks):
        v = len(b.verts)
        b.ball((0, 0, 0), (.185, .085, .245), c, W, 14, 8)
        for s in (1, -1):
            b.ball((s * .078, -.062, .055), (.052, .022, .030), "ink", W, 8, 5, _ry(s * -16)); _run(b, [(s * .078 + .064 * math.cos(a), -.076 + .010 * abs(math.cos(a)), .055 + .042 * math.sin(a) + s * .018 * math.cos(a)) for a in [2 * math.pi * k / 9 for k in range(10)]], .009, e, 4)
        if kind == 4: b.tube([(0, -.05, .02), (0, -.17, -.02), (0, -.33, -.13), (0, -.40, -.24)], [.055, .050, .032, .008], c, W, 12, level=0)      # the plague doctor
        else: b.ball((0, -.092, -.02), (.026, .030, .055), c, W, 8, 6); b.ball((0, -.082, -.125), (.050, .016, .018), "red" if c != "red" else "gold", W, 9, 5)
        if kind == 1: [b.turned([(.012, 0), (.045, .04), (.03, .16), (.004, .22)], (c, e)[k % 2], 8, ((k - 2) * .085, .0, .17 - .02 * abs(k - 2)), _ry((k - 2) * 24)) or b.ball(((k - 2) * .18, 0, .39 - .055 * abs(k - 2)), .024, "gold", W, 7, 5) for k in range(5)]
        if kind in (2, 0): [leaf(b, [((k - 2) * .035, .01, .19), ((k - 2) * .075, .0, .32), ((k - 2) * .125, -.01, .43 - .035 * abs(k - 2))], .050, (e, c, "lip1")[k % 3]) for k in range(5)]
        if kind == 3: [b.tube([(s * .10, 0, .17), (s * .17, -.02, .27), (s * .15, -.04, .37)], [.045, .032, .005], e, W, 9, level=0) for s in (1, -1)]
        _shift(b, v, Matrix.Translation((-.93 + (i % 4) * .62, -.045, 1.92 - (i // 4) * .80)))
    b.text("DO NOT TOUCH THE NOSES", .10, "gold", front(-.058, 0, .40), 1)


def canal_cat(b):
    """The city's saint: a winged cat on a column, 5.4 m tall."""
    b.block((0, 0, .12), (1.5, 1.5, .24), "tile_b", .04); b.block((0, 0, .36), (1.15, 1.15, .28), "tile_a", .04); b.turned([(.36, .45), (.44, .52), (.40, .62), (.33, .72), (.29, 3.55), (.36, 3.66), (.30, 3.72)], "tile_b", 20); b.block((0, 0, 3.86), (.96, .96, .24), "cream", .06); b.block((0, 0, 4.02), (.82, 1.05, .10), "tile_a", .02)
    c = "brass"
    b.tube([(0, .22, 4.10), (0, .18, 4.32), (0, .02, 4.62), (0, -.08, 4.84)], [.24, .26, .20, .13], c, W, 14, level=0); b.ball((0, -.12, 5.02), (.20, .19, .175), c, W, 16, 10); b.ball((0, -.28, 4.965), (.085, .06, .055), c, W, 10, 7); b.ball((0, -.335, 4.99), (.022, .016, .016), "ink", W, 7, 5)
    for s in (1, -1):
        b.turned([(.075, 0), (.05, .09), (.004, .18)], c, 8, (s * .12, -.10, 5.14), _ry(s * 14)); b.ball((s * .078, -.285, 5.05), (.026, .018, .034), "leaf", W, 8, 6); b.tube([(s * .10, -.10, 4.62), (s * .11, -.22, 4.32), (s * .11, -.26, 4.12)], [.09, .065, .06], c, W, 9, level=0); b.ball((s * .11, -.30, 4.11), (.075, .11, .05), c, W, 9, 6); b.ball((s * .20, .16, 4.22), (.13, .24, .18), c, W, 11, 7)
        for k in range(5): a = 52 - k * 17; l = .40 - .025 * k; b.ball((s * (.10 + l * .9 * math.cos(math.radians(a))), .20 + .012 * k, 4.62 + l * .9 * math.sin(math.radians(a))), (l, .032, .085), "gold", W, 12, 7, _ry(-s * a))
    _run(b, [(0, .40, 4.14), (.16, .52, 4.13), (.36, .44, 4.15), (.40, .20, 4.20), (.34, .04, 4.26)], [.055, .05, .045, .04, .025], c, 8); b.block((.0, -.40, 4.12), (.26, .20, .08), "cream", .02, _rz(8)); b.plain((.0, -.40, 4.168), (.20, .13, .01), "gold")


for _n, _f in (("canal_parapet", canal_parapet), ("canal_campanile", canal_campanile), ("canal_gelato", canal_gelato)): PROPS[_n] = (_f, (1, 1))
for _n, _f in (("gondola_boat", gondola_boat), ("canal_barge", canal_barge), ("canal_poles", canal_poles), ("canal_lamp", canal_lamp), ("canal_cone", canal_cone), ("canal_masks", canal_masks), ("canal_cat", canal_cat)): PROPS[_n] = (_f, ())
for _n, _w, _c, _i, _s in (("gelateria", "GELATERIA", "lip2", "cream", 4.4), ("masks", "CASA DEL NASO", "navy", "gold", 4.6), ("canalpizza", "PIZZERIA AL CANALE", "leaf_dark", "cream", 6.2)):
    PROPS["sign_" + _n] = (lambda b, a=(_w, _c, _i, _s): shop_sign(b, *a), ())
