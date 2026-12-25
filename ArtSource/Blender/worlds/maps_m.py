"""Hot springs, dinosaur park and pyramid. Loaded by props.py. Metres; the front faces -Y."""


def _shift(b, first, m):
    """Moves everything made since vertex `first`."""
    b.verts[first:] = [tuple(m @ Vector(v)) for v in b.verts[first:]]


def _at(x, y, z=0.0, turn=0.0):
    return Matrix.Translation((x, y, z)) @ Matrix.Rotation(math.radians(turn), 4, "Z")


def _rx(a): return Matrix.Rotation(math.radians(a), 4, "X")
def _ry(a): return Matrix.Rotation(math.radians(a), 4, "Y")
def _rz(a): return Matrix.Rotation(math.radians(a), 4, "Z")


def _bar(b, p, q, r, color, n=5):
    b.tube([p, q], r, color, W, n, level=0)


def _oval(y, z, w, h, n=22): return [(w * math.cos(t), y, z + h * math.sin(t)) for t in [2 * math.pi * i / n for i in range(n)]][::-1]


def _between(table, y):
    """Reads a value off a table of (y, value) pairs."""
    if y <= table[0][0]: return table[0][1]
    for (a, p), (c, q) in zip(table, table[1:]):
        if y <= c: return p + (q - p) * (y - a) / (c - a)
    return table[-1][1]


def _skin(b, q, voxel, tris, light, coat, fields, tint, fine):
    """Melts the parts into one skin and paints the markings into it. Returns a tree to put the face on."""
    skin = Prop()
    tree = skin.fuse(q, voxel, 5, tris // 4 if light else tris, coat, W)
    verts, faces = painted(*skin.fused, fields, fine * (2.5 if light else 1))
    b.big.append((len(b.verts), len(b.verts) + len(verts)))
    b.raw(verts, faces, [tint(sum((verts[k] for k in f), Vector()) / 3) for f in faces], W)
    return tree


def _touch(tree, p, d):
    """Where a ray from p in direction d meets the skin, and the way out there."""
    d = Vector(d).normalized(); loc, nor, _, _ = tree.ray_cast(Vector(p), d)
    if loc is None: loc, nor, _, _ = tree.find_nearest(Vector(p) + d * 3)
    return loc, (-nor if nor.dot(d) > 0 else nor)


def _look(b, at, out, r, lid, iris="iris_brown", n=16):
    """A big friendly eye that looks forward and outward, with a lid of the skin's colour."""
    f = (out + Vector((0, -.75, -.05))).normalized(); c = at - out * r * .30
    b.ball(c, (r, r, r), "eye", W, n, n // 2 + 2)
    b.ball(c + f * r * .42, (r * .68, r * .68, r * .72), iris, W, n, n // 2 + 1)
    b.ball(c + f * r * .66, (r * .50, r * .50, r * .54), "ink", W, n - 2, n // 2)
    b.ball(c + f * r * 1.06 + Vector((0, 0, r * .30)), (r * .15, r * .15, r * .15), "white", W, 7, 5)
    b.ball(c + Vector((0, 0, r * .46)) - f * r * .22, (r * 1.10, r * 1.10, r * .84), lid, W, n, n // 2 + 1)


def _clear(p, columns):
    """Positive away from the legs, so a pale belly doesn't run down them. columns are (x, y, radius), mirrored."""
    return min(math.hypot(abs(p.x) - x, p.y - y) - r for x, y, r in columns)


def _nails(b, feet, color="cream", light=False):
    """Three blunt toenails at the front of every foot. feet are (x, y, radius)."""
    for x, y, r in feet:
        for a in (-42, 0, 42):
            t = math.radians(a); b.ball((x + math.sin(t) * r * .92, y - math.cos(t) * r * .92, r * .30), (r * .27, r * .30, r * .30), color, W, 6 if light else 10, 4 if light else 6)


# ------------------------------------------------------------------ the hot springs
def spa_raft(b):
    """River raft of bent bamboo, 6.6 m long, bow at -Y, with a little thatched roof, two cushions, tea and lanterns."""
    for i in range(11):
        x = -.90 + i * .18; o = noise(i, 3) * .22; c = ("grass", "straw", "grass", "leaf")[i % 4]
        b.tube([(x, 3.0 + o, .15), (x, 1.0, .13), (x, -1.4, .13), (x * .97, -2.2, .20), (x * .92, -2.8, .40), (x * .86, -3.25 + o * .4, .72)], .088, c, W, 8, level=0)
        for y in (2.2, -1.0) if i % 2 else (1.2, -.1):
            y += noise(i, int(y * 10)) * .4; b.turned([(.082, -.03), (.099, -.012), (.099, .012), (.082, .03)], "leaf_dark" if c != "straw" else "wood", 8, (x, y, .13), _rx(90))
    for y, z in ((-2.42, .37), (-1.25, .255), (.45, .255), (1.55, .255), (2.7, .265)): b.tube([(-1.02, y, z), (1.02, y, z)], .055, "wood_dark", W, 8, level=0)
    for y in (-1.25, 1.55, 2.7):
        for x in (-.63, 0, .63): b.block((x, y, .25), (.10, .15, .16), "tan", .03)
    b.block((0, .62, .335), (1.70, 2.5, .05), "straw", .012)                                                   # straw mats
    for x in (-.86, .86): b.block((x, .62, .345), (.05, 2.54, .06), "leaf_dark", .01)
    b.plain((0, .62, .362), (.04, 2.5, .012), "leaf_dark")
    for y, c in ((-.18, "red"), (1.42, "teal")):
        b.block((0, y, .42), (.62, .58, .13), c, .055); b.ball((0, y, .485), (.035, .035, .012), "gold", W, 8, 5)
    b.block((0, .62, .53), (.60, .44, .05), "maroon", .014); [b.plain((sx * .25, .62 + sy * .17, .44), (.04, .04, .15), "ink") for sx in (1, -1) for sy in (1, -1)]              # tea for one and a half
    b.turned([(.05, 0), (.085, .02), (.095, .06), (.07, .11), (.03, .125), (.012, .15)], "teal", 14, (-.10, .62, .555)); b.tube([(-.01, .62, .60), (.03, .62, .64), (.045, .62, .67)], [.018, .013, .010], "teal", W, 7, level=0)
    for x, y in ((.14, .52), (.17, .72)): b.turned([(.024, 0), (.034, .01), (.038, .06), (.030, .058)], "cream", 11, (x, y, .555))
    for sx in (1, -1):
        for y in (-.62, 1.86):
            b.tube([(sx * .84, y, .20), (sx * .84, y, 1.98)], .040, "wood_dark", W, 9, level=0); b.block((sx * .84, y, .36), (.13, .13, .10), "tan", .03)
        b.tube([(sx * .84, -.86, 1.98), (sx * .84, 2.10, 1.98)], .038, "wood_dark", W, 8, level=0)
    arc = [(1.10 * math.cos(math.radians(a)), 1.90 + .62 * math.sin(math.radians(a))) for a in range(0, 181, 18)]
    under = [(1.00 * math.cos(math.radians(a)), 1.88 + .52 * math.sin(math.radians(a))) for a in range(180, -1, -18)]
    loop = arc + under
    b.rings([[(x, y, z) for x, z in loop] for y in (-.98, 2.22)], "straw", W, level=0)
    for y in (-1.0, -.30, .62, 1.54, 2.24): b.rings([[(x * 1.02, y + o, 1.90 + (z - 1.90) * 1.03 + .008) for x, z in loop] for o in (-.05, .05)], "card_dark", W, level=0)
    b.tube([(0, -1.08, 2.565), (0, 2.32, 2.565)], .055, "wood_dark", W, 8, level=0)
    for sx in (1, -1):
        b.tube([(sx * .84, -.84, 1.97), (sx * .84, -.98, 1.90), (sx * .84, -.99, 1.80)], .010, "ink", W, 5, level=0)
        b.turned([(.05, -.15), (.115, -.10), (.135, 0), (.115, .10), (.05, .15)], GLOW, 16, (sx * .84, -.99, 1.60))
        for z in (-.155, .155): b.turned([(.055, -.022), (.066, -.015), (.066, .015), (.055, .022)], "red", 14, (sx * .84, -.99, 1.60 + z))
        for z in (-.05, .05): ring(b, .128, .007, "red", (sx * .84, -.99, 1.60 + z), None, 16, 5)
    b.tube([(.43, 3.52, .10), (.25, 2.75, 1.00), (.12, 2.42, 1.52)], .030, "wood", W, 8, level=0); b.block((.45, 3.70, .06), (.20, .56, .035), "wood", .012, _rx(-20))      # the steering oar
    b.block((.25, 2.72, .62), (.09, .09, .72), "wood_dark", .02)
    for i, c in enumerate(("white", "shirt_blue", "white")): b.block((-.52, 2.30, .33 + i * .075), (.52 - i * .03, .36, .068), c, .028)      # clean towels
    b.turned([(.17, .29), (.205, .30), (.225, .50), (.195, .50), (.18, .33)], "wood", 18, (.56, 2.24, 0)); b.turned([(.222, .38), (.232, .385), (.232, .41), (.224, .415)], "brass", 18, (.56, 2.24, 0))


def _stave(b, r0, r1, a, half, z0, z1, color):
    """One board of a round tub or barrel."""
    k = half * .985; e = .012; P = lambda r, t: (r * math.sin(t), -r * math.cos(t))
    out = lambda i: [P(r0 - i, a - k), P(r0 - i, a + k), P(r1 + i, a + k), P(r1 + i, a - k)]
    b.rings([[(x, y, z) for x, y in out(i)] for z, i in ((z0, 0), (z1 - e, 0), (z1, e))], color, W, level=0)


def spa_tub(b, light=False):
    """A round cedar tub for one, 1.9 m wide and 0.9 m tall, with a step, a ladle and a towel."""
    n = 12 if light else 24
    for i in range(n):
        a = 2 * math.pi * i / n; _stave(b, .92, .84, a, math.pi / n, 0.03, .88 + (i % 3) * .012, ("wood", "card", "wood", "tan")[i % 4])
    for z in (.18, .68): b.turned([(.925, z - .03), (.938, z - .02), (.938, z + .02), (.925, z + .03)], "brass", n * 2)
    b.turned([(.5, .04), (.86, .04), (.86, .10), (.5, .10)], "wood_dark", n); b.shape(circle(.850, n), "iris_blue", top(.74))
    for r, x, y in ((.20, .25, .1), (.13, -.35, -.2)): ring(b, r, .008, "shirt_blue", (x, y, .742), None, 8 if light else 18, 4, .5)
    b.block((0, -1.16, .12), (.80, .40, .24), "wood", .02); b.block((0, -1.16, .25), (.86, .44, .04), "wood_dark", .012)
    b.block((-.62, -.60, .93), (.34, .26, .025), "white", .010, _rz(-46)); b.block((-.70, -.69, .80), (.34, .025, .26), "white", .010, _rz(-46)); b.block((-.715, -.703, .72), (.345, .012, .04), "red", .004, _rz(-46))
    b.tube([(.30, -.93, .92), (.66, -.70, .93), (.92, -.54, .945)], .014, "wood_dark", W, 7, level=0); b.turned([(.055, 0), (.065, .01), (.068, .09), (.055, .09), (.052, .02)], "tan", 14, (.27, -.95, .90))


def spa_bamboo(b, light=False):
    """A clump of tall bamboo, 5.8 m high and 2 m wide."""
    stalks = ((0, 0, 5.4, 0), (.42, .16, 4.7, 40), (-.38, .22, 5.0, 150), (.18, -.40, 4.3, 280), (-.26, -.34, 4.8, 215), (.58, -.26, 3.7, 330), (-.62, -.08, 3.9, 190), (.10, .56, 4.4, 85), (-.18, .62, 3.4, 110))
    for i, (x, y, h, a) in enumerate(stalks):
        lean = .10 + .05 * (i % 4); t = math.radians(a); at = lambda k: Vector((x + math.cos(t) * lean * h * k * k, y + math.sin(t) * lean * h * k * k, h * k)); r = .040 + .009 * (i % 3); c = ("grass", "leaf", "grass", "straw", "leaf")[i % 5]
        if light: b.tube([at(0), at(.55), at(1)], [r, r * .85, r * .3], c, W, 5, level=0)
        else:
            pts, rad = [], []; m = int(h / .55)
            for k in range(m):
                u = k / m; s = 1 - .62 * u; pts += [at(u), at(u + .022)]; rad += [r * s, r * s * 1.22]
            pts.append(at(1)); rad.append(.008); b.tube(pts, rad, c, W, 7, level=0)
        for k in range(5 if light else 13):
            u = .40 + .60 * (k + noise(i, k) * .6) / (5 if light else 13); q = noise(i * 13 + k, 5) * 6.28; l = .42 + .30 * noise(k, i); p = at(min(u, .995)); d = Vector((math.cos(q), math.sin(q), 0)); f = 1.6 if light else 1
            leaf(b, [p, p + d * l * .5 * f + Vector((0, 0, .10)), p + d * l * f + Vector((0, 0, -.16))], .058 * f, ("leaf", "leaf_dark", "grass")[(i + k) % 3])
            if not light: e = Vector((math.cos(q + .8), math.sin(q + .8), 0)); leaf(b, [p, p + e * l * .4 + Vector((0, 0, .02)), p + e * l * .8 + Vector((0, 0, -.22))], .042, ("leaf_dark", "grass", "leaf")[(i + k) % 3])
    for i in range(3 if light else 8): a = i * 2.4; blob(b, (.7 * math.cos(a), .62 * math.sin(a), .03), .10 + .05 * (i % 3), ("grey", "steel", "olive")[i % 3], i, .2, 8, 5)


def spa_spout(b):
    """Bamboo water spout that tips into a stone basin. 1.5 m wide, 1.2 m tall."""
    n = 22
    def basin(z, r, seed, wob=.05): return [(r * (1 + wob * math.sin(3 * a + seed) + wob * .6 * math.sin(5 * a)) * math.cos(a), r * (1 + wob * math.sin(3 * a + seed) + wob * .6 * math.sin(5 * a)) * math.sin(a) * .85, z) for a in [2 * math.pi * i / n for i in range(n)]]
    b.rings([basin(0, .58, 0), basin(.10, .66, 0), basin(.38, .64, 0), basin(.46, .56, 0), basin(.45, .47, 0), basin(.30, .42, 0)], "grey", W, level=0)
    b.shape([(x, y) for x, y, _ in basin(0, .455, 0)], "iris_blue", top(.40))
    ring(b, .12, .007, "shirt_blue", (0, -.02, .402), None, 16, 4, .5); ring(b, .22, .006, "shirt_blue", (0, -.02, .402), None, 20, 4, .5)
    for s in (1, -1): b.tube([(s * .13, .56, 0), (s * .13, .56, 1.06)], .036, "wood_dark", W, 8, level=0)
    b.tube([(-.20, .56, .86), (.20, .56, .86)], .020, "wood", W, 7, level=0)
    v = len(b.verts); b.tube([(0, .42, 0), (0, 0, 0), (0, -.44, 0), (0, -.60, 0)], [.062, .062, .062, .060], "grass", W, 12, level=0)
    for y in (.38, .02, -.36): b.turned([(.058, -.02), (.072, -.008), (.072, .008), (.058, .02)], "leaf_dark", 12, (0, y, 0), _rx(90))
    b.shape(circle(.045, 12), "ink", front(-.602)); _shift(b, v, Matrix.Translation((0, .56, .90)) @ _rx(14))
    b.tube([(0, -.02, .74), (0, -.045, .60), (0, -.05, .41)], [.020, .024, .030], "shirt_blue", W, 7, level=0)
    b.tube([(.72, .50, 0), (.66, .52, 1.18)], .045, "grass", W, 9, level=0); b.tube([(.70, .54, 1.10), (.40, .56, 1.13), (.08, .58, 1.10)], .036, "grass", W, 9, level=0)
    for a, r, c in ((200, .16, "steel"), (235, .11, "grey"), (330, .15, "grey"), (20, .12, "steel"), (150, .13, "olive")): t = math.radians(a); blob(b, (.80 * math.cos(t), .70 * math.sin(t), r * .5), r, c, a, .22, 9, 6)
    b.tube([(-.36, -.42, .485), (-.05, -.30, .50), (.30, -.36, .49)], .012, "wood", W, 6, level=0); b.turned([(.045, 0), (.055, .01), (.056, .07), (.045, .07), (.042, .02)], "wood_dark", 12, (.33, -.37, .455))


def spa_lockers(b):
    """Changing room shelves with baskets, towels and slippers. 2.4 m wide, 2.0 m tall."""
    b.block((0, .205, 1.0), (2.36, .04, 1.94), "wood_dark", .008)
    for x in (-1.18, -.40, .40, 1.18): b.block((x, 0, 1.0), (.05, .48, 2.0), "wood", .012)
    for z in (.05, .52, 1.00, 1.48, 1.97): b.block((0, 0, z), (2.44 if z > 1.9 else 2.38, .50 if z > 1.9 else .47, .05), "card" if z > 1.9 else "wood", .012)
    for i in range(3):
        for j in range(4):
            x, z, k = -.79 + i * .79, .078 + (0, .47, .95, 1.43)[j], (i * 5 + j * 3) % 6
            if k in (0, 3, 5):
                c = ("straw", "card", "tan")[k % 3]; b.rings([[(x + sx * w, -.01 + sy * d, z + h) for sx, sy in ((-1, -1), (-.5, -1.08), (.5, -1.08), (1, -1), (1.06, 0), (1, 1), (0, 1.05), (-1, 1), (-1.06, 0))] for w, d, h in ((.24, .16, 0), (.28, .19, .24), (.25, .16, .24), (.23, .14, .08))], c, W, level=0)
                for h in (.07, .15): b.rings([[(x + sx * w, -.01 + sy * d, z + h + o) for sx, sy in ((-1, -1), (-.5, -1.08), (.5, -1.08), (1, -1), (1.06, 0), (1, 1), (0, 1.05), (-1, 1), (-1.06, 0))] for w, d, o in ((.262, .180, 0), (.274, .188, .012), (.268, .184, .024))], "wood_dark", W, level=0)
                b.block((x, -.01, z + .22), (.42, .26, .12), ("shirt_blue", "red", "white", "teal")[(i + j) % 4], .05)
            elif k in (1, 4):
                for t in range(3): b.block((x + (-.02, .015, 0)[t], -.02, z + .042 + t * .082), (.44, .32, .078), ("white", "teal", "white", "lip1")[(t + i) % 4], .030)
            else:
                for s in (1, -1): b.block((x + s * .10, -.05, z + .020), (.11, .28, .035), "tan", .015); b.tube([(x + s * .10 - .05, -.07, z + .035), (x + s * .10, -.12, z + .080), (x + s * .10 + .05, -.07, z + .035)], .012, "red", W, 5, level=0)
    b.turned([(.10, 2.0), (.12, 2.01), (.13, 2.20), (.11, 2.20), (.10, 2.04)], "wood", 14, (.80, 0, 0)); b.block((-.70, 0, 2.05), (.50, .30, .09), "white", .035); b.block((-.70, 0, 2.13), (.46, .28, .08), "shirt_blue", .03)


def spa_screen(b):
    """A folding screen, 2.3 m wide, painted with the mountain, the moon and somebody's dumplings."""
    wide, high = .60, 1.78
    pivot = Matrix.Translation((-1.13, .10, 0))
    for i in range(4):
        a = 20 if i % 2 == 0 else -20; m = pivot @ _rz(-a); v = len(b.verts)
        b.block((wide / 2, 0, high / 2 + .04), (wide - .012, .035, high), "gold", .008)
        for z in (.055, high + .02): b.block((wide / 2, 0, z), (wide, .05, .05), "ink", .012)
        for x in (.022, wide - .022): b.block((x, 0, high / 2 + .04), (.044, .05, high), "ink", .012)
        f = lambda x, z, o=0.0: (x, -.0190 - o, z)
        g = lambda x, z, o=0.0: (wide - x, .0190 + o, z)
        b.shape([(.05, .09), (wide - .05, .09), (wide - .05, high - .02), (.05, high - .02)], "cream", raise_by(f, .001)); b.shape([(.05, .09), (wide - .05, .09), (wide - .05, high - .02), (.05, high - .02)], "teal", raise_by(g, .001))
        ridge = {0: [(.05, .55), (wide - .05, .86)], 1: [(.05, .90), (.42, 1.30), (wide - .05, 1.36)], 2: [(.05, 1.36), (.20, 1.28), (wide - .05, .92)], 3: [(.05, .86), (wide - .05, .56)]}[i]
        b.shape([(.05, .30)] + [(wide - .05, .30)] + ridge[::-1], "denim", raise_by(f, .009))
        snow = {1: [(.24, 1.105), (.33, 1.12), (.40, 1.06), (.48, 1.14), (wide - .05, 1.08), (wide - .05, 1.36), (.42, 1.30)], 2: [(.05, 1.08), (.13, 1.14), (.21, 1.05), (.30, 1.12), (.36, 1.095), (.20, 1.28), (.05, 1.36)]}.get(i)
        if snow: b.shape(snow, "white", raise_by(f, .017))
        waves = [(.05, .09), (wide - .05, .09), (wide - .05, .34)] + [(wide - .05 - (wide - .10) * k / 8, .34 + (.06 if k % 2 else 0)) for k in range(1, 8)] + [(.05, .34)]
        b.shape(waves, "teal", raise_by(f, .025))
        for k in range(3): b.shape([(.10 + k * .15, .20 + k % 2 * .05), (.22 + k * .15, .20 + k % 2 * .05), (.22 + k * .15, .22 + k % 2 * .05), (.10 + k * .15, .22 + k % 2 * .05)], "white", raise_by(f, .033))
        if i == 3: b.shape(circle(.13, 22, .30, 1.38), "red", raise_by(f, .009))
        if i == 0: 
            for x, z in ((.18, 1.42), (.34, 1.52), (.42, 1.36)): b.shape([(x - .07, z + .035), (x, z), (x + .07, z + .035), (x + .01, z - .012), (x - .01, z - .012)], "ink", raise_by(f, .009))
        for k in range(3): b.shape(circle(.10, 16, .30, .42 + k * .46), "gold", raise_by(g, .009))
        _shift(b, v, m); pivot = m @ Matrix.Translation((wide, 0, 0)) @ _rz(a)


def spa_tea(b):
    """A low tea table with a pot in the middle and a cushion at both ends. 2.9 m along X, top at 0.42."""
    b.block((0, 0, .39), (1.74, .86, .06), "maroon", .018); b.block((0, 0, .335), (1.64, .76, .05), "ink", .012)
    for sx in (1, -1):
        for sy in (1, -1): b.block((sx * .72, sy * .30, .16), (.08, .08, .32), "ink", .02); b.block((sx * .72, sy * .30, .03), (.11, .11, .06), "gold", .02)
        b.block((sx * 1.19, 0, .07), (.56, .60, .13), "teal" if sx > 0 else "navy", .055); b.ball((sx * 1.19, 0, .135), (.034, .034, .013), "gold", W, 8, 5)
    b.turned([(.14, .422), (.155, .425), (.16, .435), (.14, .44)], "wood", 20)
    b.turned([(.055, .441), (.095, .455), (.105, .50), (.080, .56), (.035, .575), (.018, .585), (.022, .60), (.008, .612)], "ink", 18); b.tube([(-.09, 0, .50), (-.145, 0, .54), (-.17, 0, .575)], [.020, .014, .011], "ink", W, 7, level=0); b.tube([(-.07, 0, .555), (-.05, 0, .67), (.05, 0, .67), (.07, 0, .555)], .009, "tan", W, 6, level=0)
    for x, y in ((.30, .12), (-.33, -.10), (.34, -.08)): b.turned([(.022, .421), (.032, .428), (.036, .485), (.029, .483)], "cream", 11, (x, y, 0))
    b.block((-.34, .15, .432), (.20, .15, .018), "wood_dark", .006)
    for k in range(3): b.ball((-.40 + k * .06, .15, .465), (.027, .027, .025), ("lip1", "white", "grass")[k], W, 9, 6)


def spa_stove(b):
    """A clay stove with two iron rice pots, 2.3 m wide, 1.3 m tall and 2.5 m with its chimney."""
    b.block((0, 0, .39), (2.30, .92, .78), "tile_a", .07); b.block((0, 0, .795), (2.38, 1.0, .07), "red_dark", .02); b.block((0, 0, .06), (2.36, .98, .12), "charcoal", .02)
    for s in (1, -1):
        x = s * .56
        b.shape([(-.22, .13), (.22, .13), (.22, .36), (.14, .48), (-.14, .48), (-.22, .36)], "ink", front(-.462, x, 0))
        b.tube([(x - .25, -.462, .12), (x - .25, -.462, .37), (x - .16, -.462, .51), (x + .16, -.462, .51), (x + .25, -.462, .37), (x + .25, -.462, .12)], .034, "red_dark", W, 7, level=0)
        for k in range(3): b.tube([(x - .13 + k * .13, -.40 - .06 * (k % 2), .17), (x - .02 + k * .02, -.485, .20)], .034, "wood_dark", W, 7, level=0)
        b.ball((x, -.462, .27), (.12, .012, .085), "orange", W, 12, 7); b.ball((x, -.472, .24), (.07, .012, .055), GLOW, W, 10, 6)
        b.turned([(.20, .80), (.31, .83), (.345, .90), (.345, .925), (.27, .94), (.28, 1.08), (.26, 1.10)], "ink", 26, (x, .02, 0))
        b.turned([(.29, 1.095), (.30, 1.105), (.30, 1.15), (.28, 1.16)], "wood", 22, (x, .02, 0))
        for y in (-.09, .13): b.block((x, y, 1.18), (.42, .05, .05), "wood_dark", .012)
    b.block((0, .30, 1.62), (.26, .26, 1.64), "tile_b", .03); b.block((0, .30, 2.44), (.34, .34, .08), "red_dark", .02)
    b.turned([(.06, .83), (.075, .84), (.08, .95), (.065, .95)], "cream", 12, (0, -.26, 0)); b.tube([(0, -.26, .88), (.05, -.29, 1.10)], .008, "wood", W, 5, level=0); b.tube([(.01, -.24, .88), (-.05, -.22, 1.12)], .008, "wood", W, 5, level=0)
    for i in range(5): b.tube([(1.24 + (i % 3) * .11, -.30, .06 + i // 3 * .10), (1.24 + (i % 3) * .11, .32, .06 + i // 3 * .10)], .050, ("wood", "wood_dark", "brown")[i % 3], W, 8, level=0)


def spa_steam(b, light=False):
    """Three curls of steam, the sign of every bath house. 2.1 m tall. Put it over warm water and let it turn."""
    for i, (x, h) in enumerate(((-.42, 1.55), (0, 2.10), (.42, 1.70))):
        m = 9 if light else 19; pts = [(x + .15 * math.sin(k / (m - 1) * 6.6 + i * .5), .10 * math.cos(k / (m - 1) * 5 + i), .10 + h * k / (m - 1)) for k in range(m)]
        n = 6 if light else 10
        b.rings([[(px + max(.008, .070 * math.sin(math.pi * (.08 + .88 * k / (m - 1)))) * math.cos(a), py + max(.008, .055 * math.sin(math.pi * (.08 + .88 * k / (m - 1)))) * math.sin(a), pz) for a in [2 * math.pi * j / n for j in range(n)]] for k, (px, py, pz) in enumerate(pts)], "white", W, level=0)


def _koi(b, light, patch, coat):
    q = Prop()
    q.rings([_oval(*r, 16) for r in ((-.40, .0, .02, .02), (-.37, .0, .055, .045), (-.26, .005, .092, .080), (-.08, .01, .102, .092), (.12, .01, .075, .075), (.28, .01, .038, .050), (.36, .01, .020, .045))], coat, W)
    spots = ((.03, -.20, .08, .10), (-.03, .06, .10, .11), (.02, .27, .04, .07), (0, -.38, .03, .06))
    f = lambda p: max(r + .012 * math.sin(p.y * 30) - (p - Vector((x, y, z))).length for x, y, z, r in spots)
    _skin(b, q, .010, 1500, light, coat, (f,), lambda p: patch if f(p) > 0 else coat, .03)
    for s in (1, -1):
        b.ball((s * .074, -.315, .030), (.014, .016, .016), "ink", W, 8, 6)
        b.rings([[(s * x, y, z + o) for x, y, z in ((.070, -.20, -.02), (.20, -.10, -.045), (.19, -.03, -.045), (.075, -.12, -.02))] for o in (.006, -.006)], coat, W, level=0)
        b.rings([[(o, y, z) for y, z in ((.32, .01), (.52, s * .13), (.47, s * .035 + .005))] for o in (.007, -.007)], patch, W, level=0)
        b.tube([(s * .035, -.395, -.005), (s * .070, -.44, -.03)], [.006, .003], patch, W, 4, level=0)
    b.rings([[(o, y, z) for y, z in ((-.16, .085), (-.04, .165), (.10, .120), (.13, .080))] for o in (.006, -.006)], patch, W, level=0)


def spa_koi(b, light=False): _koi(b, light, "orange", "white")
def spa_koi_gold(b, light=False): _koi(b, light, "ink", "mustard")


def spa_macaque(b, light=False):
    """A snow monkey up to its chest in the bath, with a towel on its head. 0.95 m above the water."""
    q, c = Prop(), "hair_grey"
    q.ball((0, .04, .16), (.31, .26, .36), c, W, 18, 12); q.ball((0, -.02, .42), (.25, .21, .20), c, W, 18, 12)
    q.ball((0, -.05, .70), (.205, .200, .205), c, W, 20, 13); q.ball((0, -.20, .655), (.105, .080, .085), c, W, 14, 10); q.ball((0, -.17, .745), (.130, .070, .070), c, W, 14, 9)
    for s in (1, -1):
        limb(q, [(s * .25, .0, .42), (s * .37, -.14, .27), (s * .25, -.36, .215)], [.090, .078, .060], c, 12); q.ball((s * .215, -.415, .215), (.070, .062, .045), c, W, 12, 8)
        q.ball((s * .205, -.03, .71), (.045, .030, .060), c, W, 12, 8); q.ball((s * .145, -.10, .60), (.075, .070, .085), c, W, 12, 8)
        limb(q, [(s * .16, -.22, .06), (s * .20, -.40, .13), (s * .19, -.46, -.02)], [.090, .080, .06], c, 12)
    face = lambda p: min(-.150 - p.y, 1 - ((p.x / .150) ** 2 + ((p.z - .700) / .125) ** 2)) if p.y < -.05 else -1
    hand = lambda p: .080 - min((p - Vector((s * .215, -.43, .225))).length for s in (1, -1))
    ear = lambda p: .040 - min((p - Vector((s * .215, -.05, .71))).length for s in (1, -1))
    tree = _skin(b, q, .017, 4200, light, c, (face, hand, ear), lambda p: "lip1" if face(p) > 0 or ear(p) > 0 else "lip2" if hand(p) > 0 else c, .045)
    on = lambda x, z: _touch(tree, (x, -2, z), (0, 1, 0))
    for s in (1, -1):
        p, o = on(s * .066, .735); b.tube([p + Vector((-.032, -.004, 0)), p + Vector((0, -.010, .014)), p + Vector((.032, -.004, 0))], .0075, "ink", W, 6, level=0)       # eyes shut: bliss
        p, o = on(s * .020, .672); b.ball(p, (.010, .006, .007), "lip4", W, 7, 5)
    b.tube([on(x, z)[0] + Vector((0, -.003, 0)) for x, z in ((-.060, .628), (-.030, .612), (.030, .612), (.060, .628))], .0055, "lip4", W, 6, level=0)
    b.block((0, -.04, .915), (.27, .21, .050), "white", .020, _rx(-4)); b.block((.01, -.03, .955), (.25, .19, .040), "white", .018, _rx(-4)); b.block((0, -.147, .925), (.272, .010, .020), "red", .004)
    ring(b, .42, .012, "shirt_blue", (0, -.04, .02), None, 14 if light else 30, 4, .4); ring(b, .60, .010, "shirt_blue", (0, -.06, .016), None, 14 if light else 34, 4, .4)


for _n, _f in (("spa_raft", spa_raft), ("spa_spout", spa_spout), ("spa_lockers", spa_lockers), ("spa_screen", spa_screen), ("spa_tea", spa_tea), ("spa_stove", spa_stove)): PROPS[_n] = (_f, ())
for _n, _f in (("spa_tub", spa_tub), ("spa_bamboo", spa_bamboo), ("spa_steam", spa_steam), ("spa_koi", spa_koi), ("spa_koi_gold", spa_koi_gold), ("spa_macaque", spa_macaque)): PROPS[_n] = (_f, (1, 1))
PROPS["sign_lotus"] = (lambda b: shop_sign(b, "STEAMING LOTUS BATHS", "navy_dark", "cream", 8.0), ())


# ------------------------------------------------------------------ the dinosaur park
def dino_trike(b, light=False):
    """A three-horned grass muncher, nose at -Y. 4.9 m long, 2.3 m tall, walks on four legs."""
    q, c, spot, belly = Prop(), "leaf", "leaf_dark", "straw"
    q.rings([_oval(*r) for r in ((-1.05, 1.22, .20, .26), (-.90, 1.20, .42, .44), (-.50, 1.16, .58, .56), (.10, 1.14, .68, .62), (.65, 1.14, .64, .60), (1.05, 1.14, .48, .48), (1.30, 1.14, .24, .28))], c, W)
    limb(q, [(1.05, 1.16), (1.60, .98), (2.10, .80), (2.45, .84)], [.38, .24, .13, .05], c, 18)
    q.ball((0, -1.10, 1.25), (.44, .42, .42), c, W, 20, 13); q.ball((0, -1.55, 1.24), (.42, .50, .41), c, W, 22, 14)
    limb(q, [(-1.65, 1.17), (-1.98, 1.04), (-2.18, .92)], [.35, .26, .15], c, 18)
    lean = _rx(-24); mid = Vector((0, -1.14, 1.62))
    q.ball(mid, (.82, .13, .62), c, W, 28, 15, lean)
    knobs = [mid + lean @ Vector((.80 * math.cos(math.radians(a)), 0, .61 * math.sin(math.radians(a)))) for a in range(-15, 196, 21)]
    for p in knobs: q.ball(p, (.095, .085, .095), c, W, 12, 8)
    for s in (1, -1):
        q.ball((s * .40, -1.40, 1.06), (.11, .16, .11), c, W, 12, 8)
        q.ball((s * .42, -.58, .98), (.27, .34, .38), c, W, 18, 12); q.ball((s * .42, .74, 1.00), (.31, .42, .42), c, W, 18, 12)
        limb(q, [(s * .42, -.60, .92), (s * .43, -.64, .52), (s * .43, -.62, .19)], [.24, .185, .205], c, 16); limb(q, [(s * .43, .76, .92), (s * .44, .80, .52), (s * .44, .77, .19)], [.27, .195, .215], c, 16)
    mids = ((-1.05, 1.16), (-.5, 1.10), (.1, 1.06), (1.05, 1.08), (1.6, .90), (2.45, .79))
    under = lambda p: min(_between(mids, p.y) - .24 + .035 * math.sin(p.y * 9) - p.z, .50 - abs(p.x), p.y + 1.0, _clear(p, ((.43, -.62, .27), (.44, .78, .29))))
    dots = ((.38, -.55, 1.58, .20), (-.44, -.30, 1.50, .24), (.20, -.10, 1.74, .22), (.56, .22, 1.36, .19), (-.20, .32, 1.72, .26), (.40, .68, 1.54, .25), (-.52, .74, 1.38, .22), (.02, 1.02, 1.60, .19), (-.24, 1.38, 1.28, .16), (.20, 1.52, 1.18, .15), (0, 1.86, 1.06, .14), (-.62, .20, 1.10, .14), (0, -1.40, 1.68, .13))
    back_ = lambda p: max(r + .03 * math.sin(p.y * 13 + p.z * 8) - (p - Vector((x, y, z))).length for x, y, z, r in dots)
    inv = _rx(24)
    def rim(p):                                   # orange flames all round the front of the collar
        u = inv @ (Vector(p) - mid)
        if u.y > .10 or p.y > -.85: return -.1
        r = math.sqrt((u.x / .82) ** 2 + (u.z / .62) ** 2); a = math.atan2(u.z / .62, u.x / .82)
        return min((r - .66 - .13 * math.cos(a * 8 + .4)) * .5, (u.z + .30) * .8, .12 + .9 * (.9 - r) if r < .9 else .2) if u.y < .02 else -.05
    beak = lambda p: min(-2.13 - p.y + .16 * (p.z - 1.0), 1.12 - p.z)
    tint = lambda p: "tan" if beak(p) > 0 else "orange" if rim(p) > 0 else belly if under(p) > 0 else spot if back_(p) > 0 else c
    tree = _skin(b, q, .042, 6400, light, c, (beak, rim, under, back_), tint, .11)
    for s in (1, -1):
        p, o = _touch(tree, (s * 3, -1.72, 1.36), (-s, 0, 0)); _look(b, p, o, .122, c, "hair_brown", 10 if light else 16)
        b.tube([(s * .20, -1.60, 1.50), (s * .245, -1.80, 1.80), (s * .265, -2.02, 2.00), (s * .260, -2.22, 2.10)], [.105, .082, .050, .012], "cream", W, 8 if light else 13, level=0)
        p, o = _touch(tree, (s * .08, -4, 1.06), (0, 1, 0)); b.ball(p + Vector((0, .012, 0)), (.026, .020, .032), "leaf_dark", W, 8, 6)
        smile = [_touch(tree, (s * 3, y, z), (-s, 0, 0))[0] + Vector((s * .002, 0, 0)) for y, z in ((-2.12, .93), (-2.00, .91), (-1.86, .94), (-1.72, 1.00), (-1.62, 1.08))]; b.tube(smile, .012, "lip4", W, 5, level=0)
        p, o = _touch(tree, (s * 3, -1.52, 1.10), (-s, 0, 0)); b.ball(p - o * .012, (.02 if abs(o.x) > .8 else .05, .070, .050), "lip1", W, 12, 7)                    # blushing
    b.tube([(0, -2.00, 1.20), (0, -2.07, 1.36), (0, -2.10, 1.50)], [.085, .055, .012], "cream", W, 8 if light else 12, level=0)
    _nails(b, [(s * .43, y, r) for s in (1, -1) for y, r in ((-.62, .215), (.77, .225))], "cream", light)


def dino_long(b, light=False):
    """A long-neck, nose at -Y. 6.5 m long, 4.5 m tall. Afraid of guards, not of thieves."""
    q, c, dark, belly = Prop(), "iris_blue", "navy", "tile_a"
    q.rings([_oval(*r, 24) for r in ((-1.35, 1.96, .30, .36), (-1.10, 1.92, .56, .58), (-.60, 1.82, .80, .76), (.10, 1.76, .90, .82), (.80, 1.76, .82, .78), (1.30, 1.80, .58, .60), (1.60, 1.82, .30, .34))], c, W)
    limb(q, [(-.95, 2.08), (-1.52, 2.62), (-1.88, 3.30), (-2.08, 3.98)], [.58, .39, .285, .265], c, 20)
    q.ball((0, -2.28, 4.19), (.280, .40, .270), c, W, 22, 14); q.ball((0, -2.58, 4.09), (.235, .27, .190), c, W, 20, 13)
    limb(q, [(1.25, 1.84), (2.05, 1.50), (2.85, 1.16), (3.55, 1.10)], [.50, .31, .16, .05], c, 18)
    for s in (1, -1):
        q.ball((s * .52, -.72, 1.42), (.34, .42, .48), c, W, 18, 12); q.ball((s * .52, .95, 1.42), (.38, .50, .52), c, W, 18, 12)
        limb(q, [(s * .56, -.75, 1.36), (s * .58, -.78, .76), (s * .58, -.75, .25)], [.33, .255, .275], c, 17); limb(q, [(s * .56, .97, 1.36), (s * .58, 1.02, .76), (s * .58, .98, .26)], [.37, .270, .290], c, 17)
        q.ball((s * .07, -2.62, 4.255), (.055, .060, .040), c, W, 10, 7)
    mids = ((-1.35, 1.80), (-.6, 1.60), (.1, 1.48), (.8, 1.50), (1.6, 1.68), (2.05, 1.40), (2.85, 1.08), (3.55, 1.06))
    throat = ((2.0, -1.30), (2.62, -1.72), (3.30, -2.05), (3.98, -2.26), (4.6, -2.3))
    def under(p):
        low = min(_between(mids, p.y) - .20 + .04 * math.sin(p.y * 7) - p.z, .70 - abs(p.x), _clear(p, ((.57, -.76, .37), (.57, .99, .40)))) if p.y > -1.35 else -1
        front_ = (_between(throat, p.z) - p.y + .02 * math.sin(p.z * 14)) if p.z > 1.9 and p.z < 3.95 else -1
        jaw = 4.03 - p.z if p.y < -2.0 else -1
        return max(low, front_, jaw)
    spine = ((-1.4, 2.5), (-1.0, 2.50), (-.6, 2.50), (.1, 2.52), (.8, 2.48), (1.3, 2.34), (2.05, 1.80), (2.85, 1.32), (3.55, 1.14))
    def band(p):                                  # saddles along the back, rings up the neck
        if p.z > 2.55 and p.y < -1.0: return min(.55 * (abs(math.sin(p.z * 5.2 + p.y * 1.5)) - .72) * .3, p.y - _between(throat, p.z) - .22)
        return min((math.sin(p.y * 6.4 + .6 + .35 * math.sin(p.x * 5)) - .10) * .14, p.z - _between(spine, p.y) + .46 - .20 * math.sin(p.y * 6.4 + .6))
    tint = lambda p: belly if under(p) > 0 else dark if band(p) > 0 else c
    tree = _skin(b, q, .052, 7000, light, c, (under, band), tint, .14)
    for s in (1, -1):
        p, o = _touch(tree, (s * 3, -2.38, 4.29), (-s, 0, 0)); _look(b, p, o, .112, c, "iris_brown", 10 if light else 16)
        p, o = _touch(tree, (s * .075, -2.68, 6), (0, 0, -1)); b.ball(p + Vector((0, -.018, -.006)), (.018, .022, .014), "navy", W, 8, 6)
        smile = [_touch(tree, (s * 3, y, z), (-s, 0, 0))[0] + Vector((s * .002, 0, 0)) for y, z in ((-2.76, 4.035), (-2.66, 4.015), (-2.52, 4.02), (-2.38, 4.06), (-2.28, 4.12))]; b.tube(smile, .010, "navy_dark", W, 5, level=0)
    # Lunch: a mouthful of leaves
    for i in range(5): a = -.9 + i * .45; leaf(b, [Vector((.10 * math.sin(a), -2.78, 4.03)), Vector((.22 * math.sin(a), -2.95, 4.04 - .02 * i)), Vector((.36 * math.sin(a), -3.08, 3.90 - .03 * (i % 3)))], .045, ("leaf", "grass", "leaf_dark")[i % 3])
    _nails(b, [(s * .58, y, r) for s in (1, -1) for y, r in ((-.75, .285), (.98, .300))], "cream", light)


def dino_rex(b, light=False):
    """A tyrant with a very big head and very short arms, nose at -Y. 5.1 m long, 3.4 m tall, walks on two legs."""
    q, c, dark, belly = Prop(), "orange", "red_dark", "cream"
    for p, r in (((0, .30, 1.75), (.50, .64, .57)), ((0, -.15, 1.85), (.53, .55, .58)), ((0, -.55, 2.05), (.46, .45, .50))): q.ball(p, r, c, W, 22, 14)
    limb(q, [(-.62, 2.18), (-.95, 2.55), (-1.18, 2.86)], [.43, .36, .35], c, 20)
    q.ball((0, -1.36, 3.00), (.44, .50, .42), c, W, 22, 14); limb(q, [(-1.45, 2.98), (-1.85, 2.91), (-2.08, 2.88)], [.375, .325, .275], c, 20); limb(q, [(-1.28, 2.78), (-1.68, 2.64), (-1.94, 2.65)], [.28, .225, .175], c, 18)
    limb(q, [(.60, 1.76), (1.30, 1.62), (2.00, 1.44), (2.60, 1.50)], [.47, .31, .17, .05], c, 18)
    for s in (1, -1):
        q.ball((s * .42, .22, 1.42), (.28, .43, .52), c, W, 18, 12); limb(q, [(s * .44, .06, 1.16), (s * .45, .28, .64), (s * .46, .12, .24)], [.25, .155, .155], c, 15)
        q.ball((s * .47, -.06, .155), (.215, .37, .155), c, W, 16, 10)
        limb(q, [(s * .40, -.75, 1.99), (s * .53, -.98, 1.79), (s * .47, -1.17, 1.88)], [.115, .085, .075], c, 12)
        q.ball((s * .255, -1.52, 3.30), (.13, .20, .085), c, W, 12, 8); q.ball((s * .13, -2.24, 3.06), (.075, .085, .055), c, W, 10, 7)
    mids = ((-1.0, 2.15), (-.55, 1.95), (0, 1.70), (.5, 1.58), (1.3, 1.52), (2.0, 1.36), (2.6, 1.46))
    def under(p):
        low = min(_between(mids, p.y) - .16 + .03 * math.sin(p.y * 9) - p.z, .33 - abs(p.x), _clear(p, ((.44, .18, .27),)), p.z - 1.0) if p.y > -.7 else -1
        front_ = min(-.52 - .55 * (p.z - 1.7) - p.y, .34 - abs(p.x)) if 1.55 < p.z < 2.66 else -1
        return max(low, front_, min(2.715 + .02 * math.sin(p.y * 11) - p.z, 1.2 - abs(p.x)) if p.y < -1.42 else -1)
    spine = ((-2.3, 3.16), (-1.36, 3.42), (-.95, 2.95), (-.55, 2.55), (0, 2.44), (.4, 2.33), (.9, 2.12), (1.3, 1.93), (2.0, 1.61), (2.6, 1.55))
    stripe = lambda p: min((math.sin(p.y * 9.5 + 1.2 * abs(p.x) + .5) - .25) * .10, p.z - _between(spine, p.y) + .42 - .25 * abs(math.sin(p.y * 3.1))) if p.y > -1.95 else -1
    tint = lambda p: belly if under(p) > 0 else dark if stripe(p) > 0 else c
    tree = _skin(b, q, .040, 7000, light, c, (under, stripe), tint, .11)
    for s in (1, -1):
        p, o = _touch(tree, (s * 3, -1.66, 3.14), (-s, 0, 0)); _look(b, p, o, .135, c, "leaf", 10 if light else 16)
        p, o = _touch(tree, (s * .12, -5, 3.05), (0, 1, 0)); b.ball(p + Vector((0, .010, 0)), (.030, .022, .024), "lip4", W, 8, 6)
        line = ((-2.24, 2.76), (-2.10, 2.735), (-1.90, 2.75), (-1.70, 2.775), (-1.50, 2.84), (-1.36, 2.93)); on = [_touch(tree, (s * 3, y, z), (-s, 0, 0)) for y, z in line]
        b.tube([p + Vector((s * .002, 0, 0)) for p, _ in on], .015, "lip4", W, 6, level=0)
        for (p, o), l in zip(on[:-1], (.055, .075, .060, .070, .050)): b.rings([[p + o * d + Vector((0, y, z)) for y, z in ((-w, .012), (w, .012), (0, -l))] for d, w in ((-.02, .034), (.016, .020))], "white", W, level=0)       # five teeth a side: he brushes
        for a in (-.05, .05): b.tube([(s * .47 + a, -1.20, 1.90), (s * .47 + a * 1.3, -1.30, 1.89), (s * .47 + a * 1.3, -1.35, 1.83)], [.030, .024, .006], "cream", W, 7, level=0)
        for a in (-.115, 0, .115): b.tube([(s * .47 + a, -.33, .13), (s * .47 + a * 1.25, -.46, .11), (s * .47 + a * 1.25, -.53, .045)], [.058, .045, .010], "cream", W, 6 if light else 9, level=0)
    for i in range(6 if light else 13):
        y = -1.05 + i * (.52 if light else .24); z = _between(spine, y); r = .085 - .004 * i
        b.ball((0, y, z + .005), (r * .45, r * 1.05, r), dark, W, 8, 6)


def dino_baby(b, light=False):
    """Just out of the egg, with half of it still on its head. 1.1 m tall."""
    n = 14 if light else 22
    zig = lambda k: (.055 if k % 2 else -.045) + .025 * math.sin(k * 1.9)
    shell = lambda r, z, w=0: [(r * math.cos(2 * math.pi * k / n), r * math.sin(2 * math.pi * k / n), z + w * zig(k)) for k in range(n)]
    b.rings([shell(.10, 0), shell(.20, .02), shell(.31, .12), shell(.365, .28), shell(.370, .42, 1), shell(.345, .42, 1), shell(.335, .30), shell(.26, .24)], "cream", W, level=0)
    for a, z, r in ((250, .20, .055), (285, .33, .042), (320, .16, .046), (215, .30, .050), (30, .26, .055), (80, .15, .05), (130, .29, .045), (170, .18, .05)):
        t = math.radians(a); R = _between(((0, .12), (.12, .31), (.28, .365), (.42, .37)), z); b.ball((R * math.cos(t), R * math.sin(t), z), (r, .016, r), "teal", W, 11, 6, _rz(a - 90))
    q, c = Prop(), "grass"
    q.ball((0, .02, .44), (.215, .200, .25), c, W, 18, 12); q.ball((0, -.03, .80), (.215, .225, .195), c, W, 20, 13); q.ball((0, -.22, .755), (.150, .150, .110), c, W, 18, 11)
    for s in (1, -1): limb(q, [(s * .16, -.10, .52), (s * .24, -.24, .52), (s * .20, -.36, .475)], [.055, .050, .055], c, 11)
    front_ = lambda p: min(.13 - abs(p.x), -.08 - p.y, .60 - p.z)
    dots = ((.12, .10, .93, .06), (-.13, .05, .92, .05), (0, .18, .78, .07), (.16, .14, .68, .05), (-.17, .12, .72, .05), (.17, .12, .50, .06), (-.14, .17, .54, .06))
    spots = lambda p: max(r - (p - Vector((x, y, z))).length for x, y, z, r in dots)
    tree = _skin(b, q, .014, 2600, light, c, (front_, spots), lambda p: "straw" if front_(p) > 0 else "leaf" if spots(p) > 0 else c, .045)
    for s in (1, -1):
        p, o = _touch(tree, (s * .105, -3, .865), (0, 1, 0)); _look(b, p, o, .070, c, "iris_brown", 10 if light else 15)
        p, o = _touch(tree, (s * .040, -3, .795), (0, 1, 0)); b.ball(p, (.010, .008, .012), "leaf_dark", W, 7, 5)
    b.tube([_touch(tree, (x, -3, z), (0, 1, 0))[0] + Vector((0, -.002, 0)) for x, z in ((-.095, .742), (-.050, .722), (0, .716), (.050, .722), (.095, .742))], .0065, "lip4", W, 5, level=0)
    v = len(b.verts); b.rings([shell(.215, 0, .9), shell(.210, .05), shell(.165, .13), (shell(.085, .185)), shell(.02, .20)], "cream", W, level=0)
    for a, z, r in ((270, .075, .040), (200, .09, .034), (330, .11, .030), (60, .08, .04)): t = math.radians(a); R = _between(((.05, .210), (.13, .165)), z); b.ball((R * math.cos(t), R * math.sin(t), z), (r, .014, r), "teal", W, 9, 5, _rz(a - 90))
    _shift(b, v, Matrix.Translation((.03, .03, .915)) @ _ry(10) @ _rx(-8))


for _n, _f in (("dino_trike", dino_trike), ("dino_long", dino_long), ("dino_rex", dino_rex), ("dino_baby", dino_baby)): PROPS[_n] = (_f, (1, 1))


def dino_gate(b):
    """The gate of the park: 10 m wide, 6.4 m tall, both doors open to the inside (+Y). The way through is 5.2 m wide."""
    for s in (1, -1):
        x = s * 3.55
        for i in range(6):
            w = 1.62 - i * .09; b.block((x + noise(i, s) * .05, 0, .44 + i * .87), (w, w * .92, .86), ("grey", "steel", "grey", "hair_grey")[(i + (s > 0)) % 4], .10)
        for i, (dx, dy, dz, r) in enumerate(((-.55, -.62, .32, .16), (.50, -.66, 1.4, .13), (-.30, -.60, 3.0, .14), (.45, -.52, 4.2, .12))): b.ball((x + dx, dy, dz), (r * 1.6, r * .5, r), "leaf_dark" if i % 2 else "olive", W, 10, 6)
        b.block((x, 0, 5.36), (1.62, 1.50, .22), "wood_dark", .05)
        # tusks and torches
        b.tube([(s * 4.35, -.45, .0), (s * 4.72, -.62, 1.5), (s * 4.62, -.66, 3.0), (s * 4.02, -.62, 4.4), (s * 3.45, -.58, 5.0)], [.24, .22, .17, .11, .03], "cream", W, 14, level=0)
        b.turned([(.10, 5.46), (.14, 5.50), (.17, 5.72), (.36, 5.86), (.38, 5.96), (.30, 5.97)], "charcoal", 18, (x, 0, 0))
        b.turned([(.24, 5.92), (.27, 6.05), (.17, 6.32), (.05, 6.60), (.01, 6.68)], "orange", 12, (x, 0, 0)); b.turned([(.17, 5.99), (.30, 6.02), (.21, 6.20), (.02, 6.40)], GLOW, 12, (x + .04, -.10, 0))
        # a door of heavy planks on iron straps, standing open
        v = len(b.verts)
        for i in range(7): b.block((.20 + i * .37, 0, 2.18 + (i % 2) * .05), (.355, .15, 4.30), ("wood", "wood_dark", "wood", "brown")[(i + (s > 0)) % 4], .03)
        for z in (.75, 2.2, 3.65): b.block((1.32, -.02, z), (2.60, .23, .20), "charcoal", .03); [b.ball((.25 + k * .54, -.14, z), (.045, .025, .045), "steel", W, 8, 5) for k in range(5)]
        for k in range(5): b.turned([(.055, 0), (.004, .42)], "cream", 9, (.38 + k * .46, 0, 4.33))
        _shift(b, v, Matrix.Translation((s * 2.70, .72, 0)) @ (_rz(84) if s > 0 else _rz(96)))
    for k, z in enumerate((5.58, 5.78)): b.tube([(-3.1, -.10 + k * .22, 4.98 + k * .02), (0, -.10 + k * .22, 5.06), (3.1, -.10 + k * .22, 4.98)], .16, "wood", W, 10, level=0)
    for x in (-2.35, 2.35): b.tube([(x, -.36, 5.32), (x, -.38, 4.70)], .03, "straw", W, 6, level=0)
    v = len(b.verts); b.block((0, -.52, 4.55), (5.15, .16, 1.16), "red_dark", .05); b.block((0, -.612, 4.55), (4.94, .03, .96), "maroon", .012)
    b.text("PREHISTORIC PARK", .50, "mustard", front(-.634, 0, 4.63), 2); b.text("NOTHING CAN GO WRONG", .17, "cream", front(-.634, 0, 4.20), 1)
    b.block((0, .44, 4.55), (5.0, .10, 1.0), "red_dark", .04); b.text("THANKS FOR SURVIVING", .36, "cream", back(.496, 0, 4.55), 1); b.block((0, -.20, 4.98), (4.6, .56, .10), "wood_dark", .02)
    for s in (1, -1):                              # a skull over the middle and two footprints beside the words
        for t in (-24, 0, 24): b.shape([(s * 2.18 + .05 * math.sin(math.radians(t)) + math.sin(math.radians(t)) * .12 + dx, 4.24 + .13 * math.cos(math.radians(t)) + dz) for dx, dz in circle(.035, 10, 0, 0, .070)], "mustard", front(-.634))
        b.shape(circle(.066, 12, s * 2.18, 4.20), "mustard", front(-.634))
    b.ball((0, -.36, 5.62), (.46, .52, .42), "cream", W, 20, 13); b.block((0, -.86, 5.46), (.52, .56, .30), "cream", .12); b.block((0, -.80, 5.22), (.44, .50, .10), "eye", .04)
    for s in (1, -1):
        b.ball((s * .24, -.72, 5.70), (.13, .10, .14), "ink", W, 12, 8); b.ball((s * .10, -1.125, 5.54), (.045, .03, .05), "ink", W, 8, 6)
        for k in range(4): b.turned([(.036, 0), (.004, -.12)], "white", 7, (s * .21, -1.02 + k * .13, 5.33))
        b.tube([(s * .24, -.30, 5.86), (s * .36, -.42, 6.10), (s * .40, -.58, 6.26)], [.09, .06, .012], "cream", W, 10, level=0)


def dino_jeep(b):
    """The park's jeep, 4.0 m long, nose at -Y, with an egg strapped into the back seat."""
    arch = lambda y: [(y + .47 * math.cos(math.radians(a)), .42 + .47 * math.sin(math.radians(a))) for a in range(0, 181, 20)]
    extrude(b, [(-1.86, .46), (-1.90, .98), (-1.78, 1.06), (-.78, 1.12), (-.62, .86), (.30, .84), (.38, 1.02), (1.74, 1.02), (1.80, .46)] + arch(1.12) + arch(-1.18), -.78, .78, "mustard", .05)
    b.plain((0, 0, .50), (1.20, 3.4, .20), "ink")
    for s in (1, -1):
        for y in (-1.18, 1.12):
            wheel(b, s * .80, y, .42, .28, "cream", n=22)
            b.tube([(s * .82, y + .55 * math.cos(math.radians(a)), .42 + .55 * math.sin(math.radians(a))) for a in range(-8, 189, 28)], .062, "charcoal", W, 8, level=0)
        # stripes, like something that eats grass
        for i, (y, w, h) in enumerate(((-1.62, .12, .30), (-.78, .13, .44), (-.50, .10, .26), (-.22, .14, .30), (.06, .09, .24), (.34, .13, .40), (.62, .07, .20), (1.66, .10, .34))): b.shape([(y - w, z_) for z_ in (0,)] + [(y - w * .1, h), (y + w, 0)], "leaf_dark", lambda u, z, o=0, s=s, y=y: (s * (.786 + o), -1 * (-u), .56 + z) if s > 0 else (-(.786 + o), 2 * y - u, .56 + z))
        b.block((s * .82, -.12, .42), (.20, 1.30, .06), "charcoal", .02)
        b.block((s * .58, -1.90, .84), (.26, .08, .26), "charcoal", .04); b.ball((s * .58, -1.935, .84), (.105, .045, .105), GLOW, W, 16, 8); b.block((s * .62, 1.80, .80), (.16, .05, .12), "red", .02)
        b.tube([(s * .66, -.70, 1.08), (s * .62, -.52, 1.66)], .032, "charcoal", W, 8, level=0)
        b.tube([(s * .68, .46, .95), (s * .68, .46, 1.80)], .042, "charcoal", W, 9, level=0); b.tube([(s * .68, 1.62, 1.00), (s * .68, 1.56, 1.80)], .042, "charcoal", W, 9, level=0); b.tube([(s * .68, .42, 1.80), (s * .68, 1.60, 1.80)], .042, "charcoal", W, 9, level=0)
        b.block((s * .36, .18, .92), (.50, .52, .14), "red_dark", .05); b.block((s * .36, .44, 1.22), (.50, .14, .60), "red_dark", .05, _rx(-8))
        b.block((s * .86, -.62, 1.28), (.14, .05, .17), "charcoal", .02); _bar(b, (s * .63, -.60, 1.36), (s * .82, -.62, 1.30), .014, "charcoal", 6)
        b.turned([(.075, -.05), (.10, -.04), (.105, .03), (.09, .05)], "charcoal", 14, (s * .42, .34, 1.915), AY); b.shape(circle(.088, 16), GLOW, front(.286, s * .42, 1.915))
    b.tube([(-.62, -.52, 1.66), (.62, -.52, 1.66)], .032, "charcoal", W, 8, level=0); b.plain((0, -.612, 1.37), (1.16, .012, .52), "glass")
    for y in (.42, 1.02, 1.58): b.tube([(-.70, y, 1.82), (.70, y, 1.82)], .036, "charcoal", W, 8, level=0)
    b.block((0, -.62, 1.02), (1.36, .20, .16), "charcoal", .04); ring(b, .17, .020, "ink", (-.36, -.32, 1.20), _rx(62), 22, 7); _bar(b, (-.36, -.32, 1.20), (-.36, -.52, 1.06), .024, "ink", 7)
    b.block((0, 1.22, .92), (1.20, .60, .20), "red_dark", .05); b.block((0, 1.50, 1.18), (1.20, .13, .44), "red_dark", .05, _rx(-8))
    b.ball((0, 1.18, 1.32), (.23, .23, .31), "cream", W, 20, 13)                                              # safety first
    for x, y, z in ((.10, .985, 1.42), (-.13, 1.00, 1.30), (.05, .975, 1.20)): b.ball((x, y, z), (.045, .020, .045), "teal", W, 9, 6)
    b.tube([(-.30, 1.36, 1.44), (-.12, 1.00, 1.37), (.06, .945, 1.27), (.27, 1.06, 1.10), (.32, 1.22, 1.02)], .024, "ink", W, 6, level=0)
    b.block((0, -1.93, .62), (1.50, .14, .18), "charcoal", .05)
    for x in (-.34, .34): b.tube([(x, -1.96, .62), (x, -2.06, .80), (x, -2.02, 1.12)], .034, "charcoal", W, 8, level=0)
    for z in (.82, 1.10): b.tube([(-.34, -2.06 + (z > 1) * .04, z), (.34, -2.06 + (z > 1) * .04, z)], .028, "charcoal", W, 8, level=0)
    for i in range(6): b.plain((-.20 + i * .08, -1.905, .84), (.035, .02, .24), "ink")
    b.block((0, -1.30, 1.115), (.62, .86, .05), "leaf_dark", .02); b.text("07", .34, "cream", top(1.144, 0, -1.28), 1)
    wheel_at = len(b.verts); wheel(b, 0, 0, .36, .22, "cream", n=20); _shift(b, wheel_at, Matrix.Translation((0, 1.93, .52)) @ _rz(90))
    b.block((-.50, 1.86, .74), (.26, .14, .36), "red", .03); b.tube([(-.72, 1.66, 1.0), (-.72, 1.70, 2.55)], .010, "ink", W, 5, level=0); b.block((-.72, 1.90, 2.42), (.012, .38, .22), "orange", .004)
    b.block((0, -1.985, .60), (.44, .02, .12), "cream", .006); b.text("EGG 1", .10, "ink", front(-1.998, 0, .60), 1)


def dino_incubator(b):
    """The egg hatchery: a warm table 2.4 m wide, top at 0.90, with eggs under glass at the back and room in front."""
    b.block((0, .06, .42), (2.36, .96, .72), "white", .04); b.block((0, .06, .05), (2.24, .86, .10), "charcoal", .02); b.block((0, 0, .85), (2.48, 1.12, .10), "steel", .03)
    b.block((0, -.432, .44), (2.10, .03, .50), "teal", .01)
    for i in range(3): b.block((-.70 + i * .56, -.452, .44), (.50, .03, .40), "tile_a", .01); b.block((-.70 + i * .56, -.478, .56), (.18, .03, .03), "steel", .008)
    b.block((.86, -.455, .46), (.30, .03, .38), "ink", .01)
    for k, (x, z) in enumerate(((.77, .58), (.86, .58), (.95, .58), (.77, .48), (.86, .48), (.95, .48))): b.ball((x, -.474, z), (.026, .014, .026), ("leaf", "red", "mustard", "teal", "leaf", "orange")[k], W, 9, 5)
    b.text("37 C", .11, "mustard", front(-.475, .86, .35), 1)
    b.block((0, .27, .93), (2.20, .50, .08), "wood_dark", .02); b.ball((0, .27, .955), (1.04, .21, .055), "straw", W, 26, 8)
    for i in range(5):
        x = -.84 + i * .42; c = ("cream", "shirt_blue", "tan", "white", "grass")[i]; d = ("teal", "navy", "brown", "orange", "leaf_dark")[i]; m = _ry((8, -12, 5, -6, 14)[i])
        b.ball((x, .27, 1.13), (.125, .125, .170), c, W, 18, 12, m)
        for a, u, r in ((-90, .3, .030), (-50, -.2, .024), (-130, -.1, .027), (-80, -.5, .020), (-100, .7, .020)): t = math.radians(a); k = math.sqrt(1 - u * u); b.ball(Vector((x, .27, 1.13)) + m @ Vector((.122 * k * math.cos(t), .122 * k * math.sin(t), .168 * u)), (r, r * .6, r), d, W, 8, 6)
    for x in (-1.06, 1.06):
        b.block((x, .44, 1.40), (.07, .07, .94), "steel", .015); b.block((x, .27, .93 + .02), (.06, .52, .10), "steel", .015)
    for x in (-1.06, 0, 1.06): b.block((x, .02, 1.17), (.035, .035, .42), "steel", .008)
    for y in (.02, .52): b.block((0, y, 1.385), (2.12, .035, .035), "steel", .008)
    b.block((0, .44, 1.86), (2.24, .10, .10), "steel", .02)
    for i in range(3):
        x = -.72 + i * .72; b.tube([(x, .44, 1.82), (x, .30, 1.80), (x, .27, 1.70)], .016, "ink", W, 6, level=0); b.turned([(.03, 1.72), (.05, 1.71), (.15, 1.58), (.155, 1.565), (.13, 1.575)], "red", 18, (x, .27, 0)); b.ball((x, .27, 1.585), (.085, .085, .055), GLOW, W, 12, 7)


def dino_nest(b):
    """A nest as wide as a car: 2.3 m across, straw at 0.34, with an egg that has already hatched."""
    for i in range(58):
        a = i * 2.39996; r = .94 + .12 * noise(i, 2); z = .07 + .30 * noise(i, 7); t = a + math.pi / 2 + (noise(i, 4) - .5) * .7; l = .42 + .22 * noise(i, 9); d = Vector((math.cos(t), math.sin(t), (noise(i, 5) - .5) * .35)); p = Vector((r * math.cos(a), r * math.sin(a), z))
        b.tube([p - d * l + Vector((math.cos(a), math.sin(a), 0)) * .05, p, p + d * l - Vector((math.cos(a), math.sin(a), 0)) * .04], [.028, .036, .018], ("wood", "wood_dark", "card", "brown", "straw")[i % 5], W, 5, level=0)
    b.turned([(.86, .02), (.98, .10), (.92, .24), (.82, .330), (.72, .300)], "wood_dark", 24); b.turned([(.78, .20), (.82, .335), (.72, .352), (0, .340)], "straw", 24)
    for i in range(22): a = i * 2.1; r = .15 + .60 * noise(i, 3); t = i * 1.7; b.tube([(r * math.cos(a) - .13 * math.cos(t), r * math.sin(a) - .13 * math.sin(t), .345), (r * math.cos(a), r * math.sin(a), .362), (r * math.cos(a) + .13 * math.cos(t), r * math.sin(a) + .13 * math.sin(t), .345)], .009, ("straw", "gold", "tan")[i % 3], W, 4, level=0)
    n = 18; v = len(b.verts); at = lambda r, z, w=0: [(r * math.cos(2 * math.pi * k / n), r * math.sin(2 * math.pi * k / n), z + w * (.05 if k % 2 else -.05)) for k in range(n)]
    b.rings([at(.08, 0), at(.17, .03), at(.23, .14), at(.24, .26, 1), at(.225, .26, 1), at(.21, .16), at(.12, .08)], "cream", W, level=0); _shift(b, v, Matrix.Translation((.36, .44, .34)) @ _ry(14) @ _rx(-10))
    v = len(b.verts); b.rings([at(.22, 0, 1), at(.20, .10), at(.12, .19), at(.02, .22)], "cream", W, level=0); _shift(b, v, Matrix.Translation((-.10, .56, .38)) @ _ry(64) @ _rz(20))


def dino_fence(b, light=False, broken=False):
    """Three metres of electric fence, 2.6 m tall. The broken one has met somebody."""
    lean = _rx(-24) if broken else Matrix(); foot = lambda x, tilt=lean: Matrix.Translation((x, 0, .12)) @ tilt
    for x, m in ((-1.5, foot(-1.5, Matrix())), (1.5, foot(1.5))) if broken else ((-1.5, foot(-1.5)),):
        v = len(b.verts); b.block((0, 0, 1.24), (.13, .13, 2.48), "charcoal", .02); b.block((0, -.20, 2.62), (.10, .50, .10), "charcoal", .02, _rx(-32))
        for i in range(7): b.turned([(.045, 0), (.055, .01), (.035, .03), (.05, .045), (.03, .07)], "cream", 6 if light else 9, (0, -.055, .22 + i * .37), _rx(90))
        _shift(b, v, m); b.block((x, 0, .12), (.42, .42, .26), "steel", .03)
    for i in range(7):
        z = .34 + i * .37
        if not broken: b.tube([(-1.5, -.115, z), (0, -.115, z - .02), (1.5, -.115, z)], .013, "steel", W, 3 if light else 5, level=0)
        else:
            l = .35 + .55 * noise(i, 3); b.tube([(-1.5, -.115, z), (-1.5 + l * .5, -.16, z - .06), (-1.5 + l, -.30, max(.04, z - .30)), (-1.5 + l * 1.1, -.42, max(.03, z - .62))], .013, "steel", W, 5, level=0)
            q = foot(1.5) @ Vector((0, -.115, .22 + i * .37)); b.tube([q, q + Vector((-l * .4, -.05, -.05)), q + Vector((-l * .75, -.10, -.32))], .013, "steel", W, 5, level=0)
    if broken:
        b.block((.30, -.62, .055), (.62, .46, .035), "mustard", .01, _rz(28) @ _rx(8)); b.text("OOPS", .17, "ink", lambda x, y, o=0: tuple(Matrix.Translation((.30, -.62, .055)) @ _rz(28) @ _rx(8) @ Vector((x, y, .024 + o))), 1)
        for x, y, r in ((.0, .30, .11), (.7, -.2, .08), (-.5, -.55, .07)): blob(b, (x, y, r * .5), r, "steel", x, .25, 8, 5)
    elif not light:
        b.block((0, -.150, 1.62), (.62, .03, .46), "mustard", .010)
        for z in (1.42, 1.82): b.block((0, -.131, z), (.40, .05, .05), "charcoal", .01)
        b.shape([(-.06, -.17), (.09, .02), (.01, .02), (.06, .17), (-.09, -.03), (-.01, -.03)], "ink", front(-.168, -.18, 1.62)); b.text("ZAP", .22, "red_dark", front(-.168, .10, 1.62), 1)
    else: b.plain((0, -.150, 1.62), (.62, .03, .46), "mustard")


def dino_tower(b):
    """A ranger's watchtower, 8 m tall, 3 m square. People can walk between its legs."""
    for sx in (1, -1):
        for sy in (1, -1):
            b.tube([(sx * 1.45, sy * 1.45, 0), (sx * 1.12, sy * 1.12, 4.5), (sx * 1.12, sy * 1.12, 6.9)], .12, "wood_dark", W, 10, level=0); b.block((sx * 1.45, sy * 1.45, .10), (.44, .44, .24), "steel", .04)
    for t in (0, 90, 180, 270):
        m = _rz(t); P = lambda x, y, z: tuple(m @ Vector((x, y, z)))
        _bar(b, P(-1.24, -1.31, 1.6 + 1.0), P(1.24, -1.31, 1.6 + 1.0), .075, "wood", 8)
        if t != 180: _bar(b, P(-1.27, -1.22, 2.65), P(1.12, -1.10, 4.4), .055, "wood", 7); _bar(b, P(1.27, -1.16, 2.65), P(-1.12, -1.04, 4.4), .055, "wood", 7)
        for k in range(8): b.block(P(-1.225 + k * .35, -1.38, 5.02), (.32, .06, .86), ("wood", "card", "wood", "tan")[(k + t // 90) % 4], .015, m)
        b.block(P(0, -1.38, 5.50), (2.92, .14, .09), "wood_dark", .02, m)
        a, c, d, e = (P(-1.95, -1.95, 6.62), P(1.95, -1.95, 6.62), P(.14, -.14, 7.85), P(-.14, -.14, 7.85)); u = Vector((0, 0, .10)); b.rings([[Vector(q) for q in (a, c, d, e)], [Vector(q) + u for q in (a, c, d, e)]], "straw", W, level=0)
        for k in range(4): f = .12 + k * .26; b.tube([tuple(Vector(a).lerp(Vector(e), f) + u * 1.05), tuple(Vector(c).lerp(Vector(d), f) + u * 1.05)], .035, "card_dark", W, 5, level=0)
        _bar(b, P(-1.12, -1.12, 6.80), P(1.12, -1.12, 6.80), .07, "wood_dark", 7)
    for i in range(8): b.block((-1.24 + i * .355, 0, 4.55), (.34, 2.84, .09), ("wood", "wood_dark")[i % 2], .015)
    b.block((0, -1.45, 5.06), (1.20, .05, .40), "leaf_dark", .012); b.text("RANGER", .24, "cream", front(-1.480, 0, 5.06), 1)
    for x in (-.30, .30): b.tube([(x, 1.98, .02), (x, 1.40, 4.70)], .045, "wood_dark", W, 8, level=0)
    for i in range(11): z = .35 + i * .40; b.tube([(-.30, 1.98 - .124 * z, z), (.30, 1.98 - .124 * z, z)], .030, "wood", W, 6, level=0)
    b.turned([(.05, 5.54), (.06, 5.90)], "charcoal", 10, (.72, -1.36, 0)); v = len(b.verts)
    b.turned([(.10, -.18), (.18, -.14), (.25, .16), (.27, .18), (.235, .19)], "charcoal", 20); b.shape(circle(.232, 22), GLOW, top(.182)); _shift(b, v, Matrix.Translation((.72, -1.40, 6.05)) @ _rx(104))
    b.ball((0, 0, 7.98), (.16, .16, .16), "red", W, 14, 9)


def dino_amber(b):
    """Amber as big as a pumpkin on a stone foot, with a very old mosquito in it. 1.7 m tall."""
    b.block((0, 0, .09), (.94, .94, .18), "charcoal", .03); b.block((0, 0, .50), (.74, .74, .68), "tile_a", .03); b.block((0, 0, .86), (.88, .88, .08), "wood_dark", .02)
    b.block((0, -.385, .56), (.54, .03, .24), "gold", .01); b.text("DO NOT LICK", .070, "ink", front(-.405, 0, .56), 1)
    n = 9; P = lambda r, z, o: [(r * (1 + .12 * noise(i, o)) * math.cos(2 * math.pi * (i + o * .5) / n), r * .82 * (1 + .12 * noise(i, o + 4)) * math.sin(2 * math.pi * (i + o * .5) / n), z) for i in range(n)]
    b.rings([P(.17, .90, 0), P(.32, 1.02, 0), P(.36, 1.28, 0), P(.29, 1.52, 0), P(.13, 1.68, 0)], lambda r, k: ("mustard", "gold", "orange", "mustard", "brass")[(r * 2 + k) % 5], W, level=0)
    y = -.330; b.ball((0, y, 1.27), (.050, .022, .088), "ink", W, 10, 7); b.ball((0, y - .004, 1.39), (.036, .022, .036), "ink", W, 9, 6); b.tube([(0, y - .008, 1.40), (.012, y - .010, 1.50)], .007, "ink", W, 5, level=0)
    for s in (1, -1):
        for k in range(3): b.tube([(s * .03, y - .004, 1.32 - k * .04), (s * .12, y - .010, 1.35 - k * .06), (s * .155, y + .004, 1.25 - k * .06)], .006, "ink", W, 4, level=0)
        b.rings([[(s * x, y - .012 + o, z) for x, z in ((.02, 1.33), (.10, 1.42), (.19, 1.43), (.16, 1.36), (.05, 1.29))] for o in (0, .004)], "cream", W, level=0)


def dino_cycad(b, light=False):
    """An old-fashioned tree: a scaly barrel of a trunk with one big tuft. 3.6 m tall."""
    n = 9 if light else 14; prof = ((.30, 0), (.41, .25), (.43, .75), (.37, 1.45), (.29, 2.05), (.21, 2.40))
    b.turned(list(prof), "brown", n)
    if not light:
        for j in range(9):
            z = .15 + j * .26; r = _between([(q, p) for p, q in prof], z)
            for i in range(9):          # a scale: broad and thick at the top, pointed and flat below
                m = _rz(360 * (i + j % 2 * .5) / 9); w = r * .36; b.rings([[m @ Vector((x, -r - o, z + h)) for x, o, h in ((-w * .3, -.03, -.14), (w * .3, -.03, -.14), (w, .02, .09), (-w, .02, .09))], [m @ Vector((x, -r - o, z + h)) for x, o, h in ((-w * .25, -.02, -.13), (w * .25, -.02, -.13), (w * .8, .075, .085), (-w * .8, .075, .085))]], ("wood_dark", "brown", "leather")[(i + j) % 3], W, level=0)
    for k in range(9 if light else 17):
        a = k * 2.39996; up = .95 - .055 * k * (17 / 9 if light else 1) * .95; l = 1.75 + .25 * noise(k, 2); d = Vector((math.cos(a), math.sin(a), 0)); p0 = Vector((0, 0, 2.32)); at = lambda u: p0 + d * (l * u * (1 - .10 * u)) + Vector((0, 0, l * (up * 1.25 * u - .95 * u * u)))
        c = ("leaf", "leaf_dark", "grass")[k % 3]
        leaf(b, [at(u) for u in ((0, .35, .7, 1) if light else (0, .2, .45, .7, 1))], .17 if light else .055, c)
        if light: continue
        for j in range(8):
            u = .22 + j * .098; p = at(u); w = .34 * math.sin(math.pi * (.16 + .74 * j / 7)); s = Vector((-d.y, d.x, 0)); f = (at(u + .05) - p).normalized()
            for q in (1, -1): leaf(b, [p, p + (s * q + f * .45) * w * .55 + Vector((0, 0, .04)), p + (s * q + f * .7) * w + Vector((0, 0, -.05))], .034, c)
    b.ball((0, 0, 2.52), (.13, .13, .26), "mustard", W, 8 if light else 14, 5 if light else 10)


for _n, _f in (("dino_gate", dino_gate), ("dino_jeep", dino_jeep), ("dino_incubator", dino_incubator), ("dino_nest", dino_nest), ("dino_tower", dino_tower), ("dino_amber", dino_amber)): PROPS[_n] = (_f, ())
for _n, _f in (("dino_fence", dino_fence), ("dino_cycad", dino_cycad)): PROPS[_n] = (_f, (1, 1))
PROPS["dino_fence_broken"] = (lambda b: dino_fence(b, False, True), ())
PROPS["sign_visitors"] = (lambda b: shop_sign(b, "VISITOR CENTRE", "leaf_dark", "mustard", 6.4), ()); PROPS["sign_egglab"] = (lambda b: shop_sign(b, "EGG LAB", "teal", "cream", 3.6), ())
PROPS["sign_nofeeding"] = (lambda b: signpost(b, ("DO NOT FEED", "YOUR FRIENDS", "TO THE REX"), "mustard", "ink"), ())


# ------------------------------------------------------------------ the pyramid
STRIPES = ("navy", "gold", "teal", "gold", "red_dark", "gold")


def _case(scale=1.0, grow=0.0):
    """Outline of a mummy case, (x, z), counter-clockwise as seen from the front."""
    half = ((.50, 0), (.58, .12), (.66, .70), (.80, 1.55), (.80, 1.82), (.70, 2.02), (.52, 2.12), (.50, 2.36), (.42, 2.58), (.24, 2.70))
    pts = [(x + grow, z if z == 0 else z + grow) for x, z in half]; pts = pts + [(-x, z) for x, z in pts[::-1]]
    return [(x * scale, z * scale) for x, z in pts]


def _hieroglyphs(b, place, w, h, cols, rows, seed=0, color="navy"):
    """Rows of small signs: birds, eyes, feet, suns, waves and, now and then, a burger."""
    cw, ch = w / cols, h / rows; k = min(cw, ch) * .40
    for r in range(rows):
        for c in range(cols):
            x, y, n = -w / 2 + cw * (c + .5), h / 2 - ch * (r + .5), int(noise(seed + r * 7 + c * 3, 1) * 7); S = lambda pts, col=color, o=0.0: b.shape([(x + u * k, y + v * k) for u, v in pts], col, raise_by(place, o))
            if n == 0: S([(-.9, -.8), (-.2, -.8), (-.1, -.2), (.6, .0), (.3, .5), (.7, .7), (.1, .9), (-.3, .3), (-.8, -.2)])
            elif n == 1: S([(u, v) for u, v in circle(.8, 12, 0, 0, .42)]); S(circle(.30, 10), "cream", .004)
            elif n == 2: S([(-.8, -.9), (.8, -.9), (.8, -.55), (-.1, -.45), (-.2, .9), (-.6, .9)])
            elif n == 3: S(circle(.7, 14), "red_dark"); S(circle(.25, 8), "gold", .004)
            elif n == 4: S([(-1, -.3), (-.6, .2), (-.2, -.3), (.2, .2), (.6, -.3), (1, .2), (1, -.1), (.6, -.65), (.2, -.15), (-.2, -.65), (-.6, -.15), (-1, -.65)], "teal")
            elif n == 5: S([(-.22, -.9), (.22, -.9), (.16, 0), (-.16, 0)]); S(circle(.42, 10, 0, .40), "gold"); S(circle(.18, 8, 0, .40), color, .004)
            else: S([(-.8, .12), (.8, .12), (.55, .65), (-.55, .65)], "brass"); S([(-.85, -.08), (.85, -.08), (.85, .05), (-.85, .05)], "leaf"); S([(-.8, -.55), (.8, -.55), (.8, -.16), (-.8, -.16)], "brass")


def tomb_coffin(b):
    """A mummy case standing open: 1.7 m wide, 1.2 m deep, 2.8 m tall. There is just enough room inside for a thief."""
    n = len(_case()); outer, inner = _case(1, .03), _case(1, -.13); inner = [(x, max(.05, z)) for x, z in inner]
    ring_ = lambda pts, y: [(x, y, z) for x, z in pts]
    b.rings([ring_(outer, .58), ring_(outer, -.50), ring_(outer, -.58), ring_(inner, -.58), ring_(inner, -.52), ring_(inner, .46)], lambda r, k: "gold" if r in (1, 2, 3) else "navy_dark" if r == 4 else ("mustard", "navy", "mustard", "teal", "mustard", "red_dark")[k % 6], W, level=0)
    for i in range(13): x, z = (noise(i, 1) - .5) * .95, .9 + 1.45 * noise(i, 2); b.shape([(x + (.055 if j % 2 == 0 else .022) * math.sin(j * math.pi / 5), z + (.055 if j % 2 == 0 else .022) * math.cos(j * math.pi / 5)) for j in range(9, -1, -1)], "gold", front(.450))
    b.block((0, .30, .10), (.80, .34, .12), "red_dark", .05); b.block((0, .36, 1.98), (.52, .17, .28), "cream", .07)                # a pillow: he sleeps standing up
    b.block((0, 0, .03), (1.44, 1.36, .06), "tan", .02)


def _pharaoh(b, m, seed=0):
    """The lid of a mummy case with the king on it, standing on z = 0 with its back at y = 0, then moved by m."""
    v = len(b.verts); rim, mid = _case(1, .03), _case(1, -.06); R = lambda pts, y: [(x, y, z) for x, z in pts]
    b.rings([R(rim, 0), R(rim, -.12), R(mid, -.20)], lambda r, k: "gold" if r else "mustard", W, level=0)
    f = lambda x, z, o=0.0: (x, -.206 - o, z)
    for i in range(6): z = .28 + i * .20; w = _between(((0, .44), (.70, .58), (1.55, .72)), z); b.shape([(-w, z), (w, z), (w * 1.02, z + .10), (-w * 1.02, z + .10)], STRIPES[i % 6] if i % 2 == 0 else "teal", f)
    b.block((0, -.225, .80), (.30, .05, 1.10), "cream", .015); _hieroglyphs(b, front(-.253, 0, .80), .26, 1.02, 1, 6, seed)
    # the headcloth, the face and the beard
    b.rings([[(x, y, z) for x, y, z in ((-w, -.19, z), (-w * .9, -.19 - d * .55, z), (-w * .45, -.19 - d, z), (w * .45, -.19 - d, z), (w * .9, -.19 - d * .55, z), (w, -.19, z))] for z, w, d in ((1.62, .30, .10), (1.72, .40, .16), (1.95, .42, .20), (2.20, .43, .24), (2.40, .38, .24), (2.55, .24, .14))], lambda r, k: "navy" if (r + k) % 2 else "gold", W, level=0)
    b.ball((0, -.34, 2.14), (.215, .165, .27), "gold", W, 20, 13); b.block((0, -.47, 2.40), (.44, .10, .07), "gold", .02); b.ball((0, -.52, 2.46), (.035, .05, .07), "teal", W, 9, 6)
    for s in (1, -1):
        b.ball((s * .082, -.475, 2.19), (.052, .030, .030), "white", W, 12, 7); b.ball((s * .082, -.497, 2.19), (.024, .014, .026), "ink", W, 9, 6)
        b.tube([(s * .020, -.492, 2.255), (s * .085, -.497, 2.275), (s * .150, -.460, 2.250)], .011, "navy_dark", W, 6, level=0); b.tube([(s * .125, -.478, 2.185), (s * .185, -.440, 2.170)], .009, "navy_dark", W, 5, level=0)
        b.ball((s * .222, -.33, 2.15), (.030, .045, .070), "gold", W, 9, 6)
        # crossed arms with a fork and a straw
        b.tube([(s * .60, -.20, 1.55), (s * .52, -.29, 1.30), (s * .10, -.36, 1.44), (-s * .16, -.35, 1.56)], [.085, .085, .070, .055], "brass", W, 11, level=0); b.ball((-s * .19, -.37, 1.575), (.075, .070, .075), "gold", W, 11, 8)
        b.tube([(-s * .10, -.40, 1.36), (-s * .19, -.42, 1.58), (-s * .33, -.40, 1.92)], .020, "red" if s > 0 else "steel", W, 8, level=0)
    for x in (-.045, 0, .045): b.tube([(.335 + x * .94, -.40, 1.94 - x * .36), (.375 + x * .94, -.39, 2.04 - x * .36)], .009, "steel", W, 5, level=0)
    b.block((.335, -.40, 1.93), (.125, .03, .035), "steel", .010, _ry(21))
    b.tube([(-.04, -.505, 2.035), (0, -.510, 2.025), (.04, -.505, 2.035)], .010, "lip4", W, 5, level=0); b.block((0, -.470, 1.80), (.075, .075, .25), "navy", .025, _rx(6))
    b.ball((0, -.505, 2.115), (.030, .035, .045), "gold", W, 9, 6)
    ring(b, .235, .035, "teal", (0, -.24, 1.67), _rx(78), 26, 7, .8); _shift(b, v, m)


def tomb_lid(b): _pharaoh(b, Matrix.Translation((0, .10, 0)) @ _rx(-7), 5); b.block((0, .02, .03), (1.0, .50, .06), "tan", .02)


def tomb_sarcophagus(b):
    """A stone box with the king lying on his lid: 1.9 m wide, 3.2 m long (feet at -Y), 1.5 m tall."""
    b.block((0, 0, .08), (2.0, 3.3, .16), "tan", .03); b.block((0, 0, .50), (1.76, 3.06, .72), "card", .04); b.block((0, 0, .90), (1.92, 3.22, .12), "straw", .03)
    for t, w, d in ((0, 1.6, 1.533), (180, 1.6, 1.533), (90, 2.9, .883), (270, 2.9, .883)):
        m = _rz(t); place = lambda x, z, o=0.0, m=m, d=d: tuple(m @ Vector((x, -d - o, .50 + z)))
        b.shape([(-w / 2, -.30), (w / 2, -.30), (w / 2, .30), (-w / 2, .30)], "wall", place)
        for z, c in ((-.25, "teal"), (.25, "red_dark")): b.shape([(-w / 2, z - .04), (w / 2, z - .04), (w / 2, z + .04), (-w / 2, z + .04)], c, raise_by(place, .008))
        _hieroglyphs(b, raise_by(place, .008), w - .1, .36, 5 if w < 2 else 9, 1, t)
    _pharaoh(b, Matrix.Translation((0, -1.36, .955)) @ _rx(-90), 9)


def tomb_statue(b, light=False):
    """A jackal-headed guard with a very long fork. 3.3 m tall."""
    n = 9 if light else 16; k = "ink"
    b.block((0, 0, .16), (1.24, 1.04, .32), "tan", .04); b.block((0, 0, .36), (1.08, .90, .10), "gold", .02)
    if not light: _hieroglyphs(b, front(-.525, 0, .16), 1.05, .20, 6, 1, 2)
    for s, y in ((1, -.16), (-1, .10)):
        b.tube([(s * .19, y + .02, 1.28), (s * .20, y, .92), (s * .20, y + .03, .55), (s * .20, y, .42)], [.15, .115, .085, .09], k, W, n, level=0); b.ball((s * .20, y - .10, .46), (.105, .22, .07), k, W, n, 7); b.turned([(.088, .58), (.106, .59), (.106, .66), (.090, .67)], "gold", n, (s * .20, y + .025, 0))
    m = 2 * (n // 2 + 2); kilt = lambda w, d, z, fold=0: [((w + fold * (i % 2)) * math.cos(2 * math.pi * i / m), (d + fold * (i % 2)) * math.sin(2 * math.pi * i / m) - .02, z) for i in range(m)]
    b.rings([kilt(.42, .34, .90, .02), kilt(.36, .28, 1.18, .015), kilt(.285, .205, 1.42)], lambda r, i: "cream" if i % 4 < 2 else "white", W, level=0)
    b.rings([kilt(.30, .215, 1.38), kilt(.305, .22, 1.40), kilt(.300, .215, 1.50), kilt(.29, .20, 1.52)], "gold", W, level=0); b.block((0, -.315, 1.18), (.17, .05, .50), "teal", .02, _rx(-9)); b.block((0, -.350, 1.16), (.06, .03, .42), "gold", .01, _rx(-9))
    b.rings([[(w * math.cos(2 * math.pi * i / m), d * math.sin(2 * math.pi * i / m), z) for i in range(m)] for z, w, d in ((1.46, .26, .18), (1.70, .29, .20), (1.98, .39, .23), (2.14, .38, .20), (2.24, .20, .14))], k, W, level=0)
    for r, z, c in ((.36, 2.13, "gold"), (.29, 2.19, "teal"), (.22, 2.245, "gold")): b.rings([[(r * q * math.cos(2 * math.pi * i / m), r * q * .66 * math.sin(2 * math.pi * i / m) - .015, z + h) for i in range(m)] for q, h in ((1.08, -.05), (1.12, -.035), (1.02, .03), (.94, .035))], c, W, level=0)
    b.tube([(.40, 0, 2.08), (.53, -.05, 1.74), (.46, -.36, 1.62)], [.115, .090, .070], k, W, n, level=0); b.ball((.45, -.42, 1.62), .085, k, W, n, 7); b.tube([(-.40, 0, 2.08), (-.50, .02, 1.72), (-.47, -.06, 1.38)], [.115, .090, .070], k, W, n, level=0); b.ball((-.47, -.08, 1.30), (.075, .085, .10), k, W, n, 7)
    for x, y, z, r in ((.50, -.17, 1.685, _rx(70)), (-.488, -.02, 1.56, _rx(12))): b.turned([(.080, -.05), (.098, -.04), (.098, .04), (.080, .05)], "gold", n, (x, y, z), r)
    b.tube([(.45, -.42, .40), (.45, -.42, 2.72)], .032, "gold", W, 7, level=0); b.block((.45, -.42, 2.74), (.36, .05, .07), "gold", .02)
    for x in (-.15, -.05, .05, .15): b.tube([(.45 + x, -.42, 2.74), (.45 + x, -.42, 3.12)], [.022, .014], "gold", W, 6, level=0)
    limb(b, [(0, 2.20), (-.02, 2.40), (-.04, 2.52)], [.13, .115, .12], k, n, 3)
    b.ball((0, -.08, 2.62), (.165, .205, .165), k, W, n + 2, 11); limb(b, [(-.18, 2.60), (-.38, 2.54), (-.54, 2.52)], [.105, .075, .055], k, n, 3); b.ball((0, -.585, 2.545), (.035, .025, .028), "charcoal", W, 8, 6)
    for s in (1, -1):
        b.rings([[(s * (.105 + .02 * u) + x, .02 + y, 2.70 + z) for x, y in ((.055 * w, 0), (0, .035 * w), (-.055 * w, 0), (0, -.030 * w))] for u, z, w in ((0, 0, 1), (.6, .20, 1.15), (1.2, .42, .55), (1.4, .52, .10))], k, W, level=0); b.block((s * .118, -.012, 2.90), (.045, .02, .24), "gold", .008)
        b.ball((s * .092, -.235, 2.665), (.042, .030, .026), "gold", W, 9, 6); b.ball((s * .094, -.260, 2.665), (.018, .012, .020), "ink", W, 7, 5)
    for s in (1, -1): b.rings([[(s * x, y, z) for x, y in ((.12, -.05), (.21, -.02), (.21, .10), (.12, .12))] for z in (2.14, 2.40, 2.66)], "navy", W, level=0); [b.rings([[(s * x, y, z + h) for x, y in ((.115, -.056), (.217, -.026), (.217, .106), (.115, .126))] for h in (0, .04)], "gold", W, level=0) for z in (2.20, 2.32, 2.44, 2.56)]


def tomb_cat(b, light=False):
    """A sitting cat of black stone with gold earrings, 1.6 m tall. Somebody left it a fish."""
    n = 11 if light else 20; k = "ink"
    b.block((0, 0, .11), (.78, 1.02, .22), "tan", .03); b.block((0, 0, .24), (.70, .94, .05), "gold", .015)
    b.rings([_oval(0, 0, w, d, n) for w, d in ()] or [[(w * math.cos(2 * math.pi * i / n), y + d * math.sin(2 * math.pi * i / n), z) for i in range(n)] for z, y, w, d in ((.26, .08, .25, .33), (.40, .08, .285, .345), (.62, .05, .25, .27), (.88, -.02, .195, .19), (1.06, -.06, .145, .145), (1.18, -.08, .120, .125))], k, W, level=0)
    for s in (1, -1):
        b.ball((s * .17, .10, .42), (.14, .27, .18), k, W, n, 9); b.ball((s * .19, -.20, .295), (.075, .15, .045), k, W, 10, 7)
        b.tube([(s * .095, -.14, .92), (s * .100, -.26, .62), (s * .100, -.31, .30)], [.095, .068, .060], k, W, n - 4, level=0); b.ball((s * .100, -.35, .285), (.065, .095, .040), k, W, 10, 7)
        b.rings([[(s * (.115 + u * .02) + x, -.07 + y, 1.42 + z) for x, y in ((.072 * w, 0), (0, .040 * w), (-.072 * w, 0), (0, -.032 * w))] for u, z, w in ((0, 0, 1), (1, .12, .70), (1.5, .215, .10))], k, W, level=0); b.block((s * .125, -.108, 1.475), (.050, .014, .085), "gold", .005)
        b.ball((s * .080, -.242, 1.355), (.040, .024, .030), "gold", W, 11, 7); b.ball((s * .080, -.264, 1.355), (.012, .010, .026), "ink", W, 7, 6); ring(b, .035, .007, "gold", (s * .195, -.06, 1.45), _ry(90), 6 if light else 14, 5)
        for a in (-.02, .02): b.tube([(s * .05, -.285, 1.285 + a * .4), (s * .19, -.29, 1.29 + a * 1.6)], .004, "gold", W, 4, level=0)
    b.ball((0, -.09, 1.34), (.185, .180, .160), k, W, n, 11); b.ball((0, -.245, 1.285), (.075, .055, .048), k, W, 12, 8); b.ball((0, -.295, 1.305), (.020, .012, .014), "gold", W, 8, 5)
    for z, r, c in ((1.075, .163, "gold"), (1.035, .180, "teal"), (.990, .200, "gold")): b.turned([(r - .02, z - .022), (r + .006, z - .012), (r + .002, z + .012), (r - .03, z + .02)], c, n, (0, -.055, 0))
    b.ball((0, -.265, .985), (.060, .030, .060), "red", W, 12, 7)
    b.tube([(.10, .38, .32), (.30, .36, .30), (.36, .14, .295), (.33, -.12, .29)], [.055, .050, .045, .030], k, W, 9, level=0)
    b.ball((-.20, -.44, .285), (.045, .02, .02), "shirt_blue", W, 8, 5) if light else [b.ball((-.14, -.435, .290), (.10, .035, .022), "shirt_blue", W, 12, 7), b.rings([[(x, y, z) for x, y in ((-.23, -.435), (-.30, -.395), (-.285, -.435), (-.30, -.475))] for z in (.283, .297)], "shirt_blue", W, level=0), b.ball((-.075, -.450, .305), (.010, .010, .008), "ink", W, 6, 4)]


def tomb_column(b, light=False):
    """A painted lotus column, 4.6 m tall and 1.2 m wide at the top."""
    n = 12 if light else 24
    b.turned([(.62, 0), (.64, .03), (.64, .20), (.60, .24)], "tan", n); b.turned([(.40, .22), (.46, .36), (.46, .52), (.42, .60)], lambda r, k: ("teal", "gold")[k % 2], n)
    prof = [(.42, .58), (.42, 1.20), (.44, 1.24), (.44, 1.36), (.41, 1.40), (.405, 2.10), (.43, 2.14), (.43, 2.26), (.40, 2.30), (.39, 3.02), (.42, 3.06), (.42, 3.18), (.385, 3.22), (.38, 3.42)]
    paint = {0: ("straw", "tan"), 1: ("gold",), 2: ("gold",), 3: ("gold",), 4: ("card", "tan"), 5: ("teal",), 6: ("teal", "navy"), 7: ("teal",), 8: ("straw", "tan"), 9: ("red_dark",), 10: ("red_dark", "gold"), 11: ("red_dark",), 12: ("card", "tan")}
    b.turned(prof, lambda r, k: paint[min(r, 12)][(k // 2) % len(paint[min(r, 12)])], n)
    b.turned([(.38, 3.38), (.42, 3.46), (.46, 3.72), (.58, 4.02), (.76, 4.20), (.78, 4.26), (.60, 4.30)], lambda r, k: ("leaf", "teal", "leaf", "gold")[(k + (r > 2)) % 4] if r < 5 else "gold", n); b.block((0, 0, 4.44), (1.10, 1.10, .32), "tan", .03)
    if not light:
        for t in range(4): m = _rz(t * 90 + 45); _hieroglyphs(b, lambda x, z, o=0, m=m: tuple(m @ Vector((.412 * math.sin(x / .41), -.412 * math.cos(x / .41) - .004 - o, 1.76 + z))), .24, .60, 1, 3, t * 5)


def tomb_wings(b):
    """A winged scarab for a wall or over a door: 3.0 m wide, 1.1 m tall, its middle at the origin and its back at y = 0."""
    for s in (1, -1):
        for row, (l0, z0, c) in enumerate((( .62, .20, ("gold", "teal")), (.98, .10, ("red_dark", "gold")), (1.42, 0, ("navy", "teal")))):
            m = 5 + row * 2
            for i in range(m):
                a = math.radians(6 + i * (74 / (m - 1)) - 40); l = l0 * (1 - .20 * i / m); p, q = Vector((s * .16, 0, z0 * .5)), Vector((s * (.16 + l * math.cos(a)), 0, z0 * .5 + l * math.sin(a) * .75 + .10)); d = (q - p).normalized(); u = Vector((-d.z, 0, d.x)) * .060
                y0, y1 = -.012 * (3 - row) - .02 - .003 * (i % 2), -.012 * (3 - row) - .055 - .003 * (i % 2)
                b.rings([[(v.x, y, v.z) for v in (p - u * .5, q - d * .08 - u, q, q - d * .08 + u, p + u * .5)] for y in (y0, y1)], c[i % 2], W, level=0)
        for k, (z, x, z2) in enumerate(((.10, .30, .28), (-.08, .36, -.14), (-.24, .28, -.44))): b.tube([(s * .15, -.10, z), (s * x, -.12, (z + z2) / 2 + .04), (s * x * .95, -.10, z2)], [.034, .028, .016], "gold", W, 7, level=0)
    b.ball((0, -.08, -.10), (.235, .13, .32), "navy", W, 24, 13); b.ball((0, -.08, .21), (.20, .12, .13), "teal", W, 20, 11); b.ball((0, -.09, .33), (.13, .09, .075), "navy", W, 16, 9)
    b.tube([(0, -.115, .12), (0, -.216, -.06), (0, -.190, -.30), (0, -.12, -.40)], .011, "gold", W, 5, level=0); ring(b, .205, .016, "gold", (0, -.085, .115), None, 26, 6, .7)
    for s in (1, -1): b.tube([(s * .08, -.10, .37), (s * .17, -.12, .47), (s * .15, -.12, .56)], [.030, .024, .012], "gold", W, 7, level=0); b.ball((s * .07, -.155, .35), (.022, .016, .022), "gold", W, 8, 5)
    b.turned([(.17, 0), (.18, .01), (.18, .05), (.16, .065)], "red", 26, (0, -.03, .66), _rx(90)); ring(b, .185, .018, "gold", (0, -.065, .66), _rx(90), 28, 6)


def tomb_gold(b):
    """A heap of treasure, 2.6 m wide and 1.2 m tall: coins, cups, a crown and a golden toaster."""
    crown(b, (0, .05, .18), .95, "gold", 3, .10, 26, 8, .50); crown(b, (-.62, -.12, .10), .55, "gold", 6, .10, 20, 7, .48); crown(b, (.68, .05, .08), .56, "mustard", 9, .10, 20, 7, .46)
    for i in range(52):
        a = i * 2.39996; r = .25 + 1.12 * math.sqrt(noise(i, 3)); x, y = r * math.cos(a) * 1.05, r * math.sin(a) * .72; z = max(.012, .62 * (1 - (x / 1.12) ** 2 - (y / .78) ** 2)) if (x / 1.12) ** 2 + (y / .78) ** 2 < 1 else .012
        b.turned([(.050, -.008), (.058, -.005), (.058, .005), (.050, .008)], ("gold", "mustard", "brass")[i % 3], 10, (x, y, z), _rx(-55 * y if z > .02 else 0) @ _ry(45 * x if z > .02 else 0))
    v = len(b.verts); b.turned([(.15, 0), (.17, .02), (.17, .09), (.155, .10)], "gold", 20)
    for i in range(8): a = i * math.pi / 4; b.turned([(.045, .08), (.012, .24)], "gold", 8, (.150 * math.cos(a), .150 * math.sin(a), 0)); b.ball((.150 * math.cos(a), .150 * math.sin(a), .25), .021, ("red", "teal")[i % 2], W, 8, 5)
    _shift(b, v, Matrix.Translation((.16, -.20, .62)) @ _rx(16) @ _ry(-10))
    for x, y, z, t, c in ((-.42, -.32, .46, 18, "brass"), (.62, -.32, .34, -34, "gold")): v = len(b.verts); b.turned([(.08, 0), (.085, .015), (.022, .04), (.018, .13), (.055, .17), (.095, .24), (.100, .33), (.085, .33), (.05, .22)], c, 16); b.ball((0, -.092, .27), (.020, .014, .020), "red", W, 8, 5); _shift(b, v, Matrix.Translation((x, y, z)) @ _ry(t))
    v = len(b.verts); b.turned([(.12, 0), (.20, .16), (.23, .36), (.17, .54), (.09, .62), (.09, .70), (.13, .74), (.10, .74)], lambda r, k: ("teal", "gold", "teal", "navy", "gold", "gold", "gold")[min(r, 6)], 22)
    for s in (1, -1): b.tube([(s * .10, 0, .66), (s * .22, 0, .62), (s * .21, 0, .46)], .020, "gold", W, 7, level=0)
    _shift(b, v, Matrix.Translation((-.66, .18, .34)) @ _ry(-12))
    v = len(b.verts); b.block((0, 0, .16), (.42, .24, .28), "mustard", .07); b.block((0, -.045, .302), (.30, .035, .012), "ink", .004); b.block((0, .045, .302), (.30, .035, .012), "ink", .004); b.block((0, .045, .34), (.25, .025, .16), "card", .010); b.block((.225, 0, .20), (.04, .06, .04), "ink", .012); b.shape(burst(.075, 8, .6), "red", front(-.123, 0, .16)); _shift(b, v, Matrix.Translation((.44, .16, .50)) @ _rz(-20) @ _ry(8))       # what every king needs
    for i, (x, y, z, c) in enumerate(((-.12, -.52, .40, "red"), (.30, -.50, .36, "teal"), (-.86, -.30, .26, "iris_blue"), (.92, -.22, .24, "red"), (-.02, -.08, .70, "leaf"))): b.ball((x, y, z), (.065, .065, .055), c, W, 6, 4, _rz(i * 25))
    for i in range(16): t = math.pi * i / 15; b.ball((-.55 + .75 * i / 15, -.46 - .10 * math.sin(t), .42 - .10 * math.sin(t) + .05 * i / 15), .026, "white", W, 8, 5)


def tomb_mummy(b):
    """King Tut-Tut on his throne with a cherry pie on his knees, 3.0 m tall. He has been saving it for 4000 years."""
    b.block((0, .12, .12), (1.80, 1.76, .24), "tan", .04); b.block((0, .16, .30), (1.56, 1.48, .14), "gold", .03)
    b.block((0, .26, .66), (1.10, .92, .62), "teal", .04); b.block((0, .20, 1.00), (1.20, 1.04, .10), "gold", .03); b.block((0, .70, 1.72), (1.16, .18, 1.50), "teal", .04); b.block((0, .70, 2.48), (1.30, .24, .14), "gold", .04)
    b.block((0, .58, 1.70), (.92, .06, 1.24), "red_dark", .03)
    for s in (1, -1):
        b.block((s * .58, .22, 1.20), (.14, .92, .32), "gold", .04); b.ball((s * .58, -.28, 1.34), (.12, .14, .13), "gold", W, 16, 10); b.ball((s * .60, .70, 2.68), (.12, .12, .15), "red", W, 14, 9)
        for i in range(3): b.block((s * .562, .26, .48 + i * .17), (.03, .80, .07), ("gold", "navy", "red_dark")[i], .01)
    def wrap(pts, rad, n=12, every=.095):                # a limb wound with bandages: every turn a little shingle
        P = [Vector(p) for p in pts]; out, size = [], []
        for i in range(len(P) - 1):
            m = max(1, round((P[i + 1] - P[i]).length / every))
            for k in range(m): t0, t1 = k / m, (k + .92) / m; q0, q1 = rad[i] + (rad[i + 1] - rad[i]) * t0, rad[i] + (rad[i + 1] - rad[i]) * t1; out += [P[i].lerp(P[i + 1], t0), P[i].lerp(P[i + 1], t1)]; size += [q0 * .955, q1 * 1.03]
        out.append(P[-1]); size.append(rad[-1] * .8); rs = []; u = Vector((1, 0, 0))
        for i, p in enumerate(out):
            d = (out[min(i + 1, len(out) - 1)] - out[max(i - 1, 0)]).normalized(); w = (u - d * u.dot(d)).normalized(); v = d.cross(w); rs.append([p + w * (size[i] * math.cos(2 * math.pi * k / n)) + v * (size[i] * math.sin(2 * math.pi * k / n)) for k in range(n)])
        b.rings(rs, lambda r, k: "cream" if (r // 2) % 3 else "tile_b", W, level=0)
    wrap([(0, .22, 1.02), (0, .20, 1.45), (0, .22, 1.78), (0, .20, 1.92)], [.33, .33, .37, .16], 16)
    wrap([(0, .16, 1.86), (0, .13, 1.98)], [.15, .15], 14); wrap([(0, .12, 1.95), (0, .11, 2.08), (0, .11, 2.28), (0, .13, 2.44)], [.20, .265, .265, .13], 16, .075)
    for s in (1, -1):
        wrap([(s * .17, .10, 1.17), (s * .22, -.44, 1.15)], [.165, .135]); wrap([(s * .22, -.46, 1.22), (s * .23, -.50, .80), (s * .23, -.50, .46)], [.135, .105, .10]); b.ball((s * .23, -.60, .445), (.105, .20, .085), "cream", W, 14, 9)
        wrap([(s * .34, .20, 1.72), (s * .50, .10, 1.46), (s * .30, -.26, 1.42)], [.125, .095, .080]); b.ball((s * .27, -.31, 1.42), (.085, .085, .075), "cream", W, 12, 8)
        b.ball((s * .095, -.135, 2.19), (.062, .040, .050), "ink", W, 14, 9); b.ball((s * .095, -.168, 2.19), (.030, .016, .030), GLOW, W, 10, 7)
    b.block((0, -.128, 2.19), (.40, .06, .115), "ink", .025); b.tube([(-.09, -.150, 2.045), (0, -.158, 2.035), (.09, -.150, 2.045)], .010, "ink", W, 5, level=0)
    b.tube([(.20, .30, 2.10), (.36, .34, 1.98), (.42, .30, 1.72), (.38, .28, 1.60)], [.030, .032, .028, .010], "cream", W, 6, level=0)        # a loose end
    b.turned([(.255, 2.32), (.275, 2.325), (.280, 2.40), (.262, 2.41)], "gold", 24, (0, .115, 0)); b.turned([(.235, 2.38), (.25, 2.50), (.20, 2.74), (.11, 2.90), (.10, 2.95), (.03, 3.02)], lambda r, k: ("red", "white", "red", "white", "red")[min(r, 4)], 22, (0, .12, 0)); b.tube([(0, -.15, 2.38), (0, -.21, 2.46), (0, -.17, 2.55), (0, -.21, 2.60)], [.022, .026, .022, .012], "gold", W, 8, level=0)
    b.turned([(.17, 1.325), (.235, 1.38), (.245, 1.385), (.225, 1.395)], "steel", 26, (0, -.36, 0)); b.turned([(.225, 1.375), (.23, 1.40), (.19, 1.425), (.02, 1.44)], "straw", 26, (0, -.36, 0))
    for i in range(6): a = i * math.pi / 3; b.ball((.12 * math.cos(a), -.36 + .12 * math.sin(a), 1.432), (.028, .028, .020), "red", W, 9, 6)
    b.ball((0, -.36, 1.45), (.035, .035, .025), "red", W, 9, 6)


def tomb_torch(b, light=False):
    """A burning torch on a wall. Its back is at y = 0, the flame about 0.75 m up."""
    b.block((0, -.02, .20), (.20, .05, .46), "brass", .015); b.ball((0, -.06, .28), (.04, .03, .04), "gold", W, 8, 6); b.tube([(0, -.04, .10), (0, -.16, .08), (0, -.26, .20)], .022, "brass", W, 6 if light else 9, level=0)
    n = 8 if light else 14; b.turned([(.030, -.02), (.045, 0), (.070, .34), (.105, .40), (.110, .46), (.085, .465)], lambda r, k: "wood_dark" if r < 2 else "brass", n, (0, -.28, .06))
    b.turned([(.080, .48), (.120, .56), (.095, .72), (.040, .90), (.008, 1.00)], "orange", 7 if light else 10, (0, -.28, 0)); b.turned([(.06, .50), (.108, .56), (.080, .66), (.02, .80)], GLOW, 7 if light else 10, (.012, -.325, 0))


def tomb_altar(b):
    """An offering table: 2.0 m wide, 0.8 m deep, top at 0.95."""
    b.block((0, 0, .06), (2.0, .80, .12), "tan", .025); b.block((0, 0, .44), (1.72, .60, .66), "straw", .02); b.rings([[(sx * w, sy * d, z) for sx, sy in ((1, -1), (1, 1), (-1, 1), (-1, -1))] for z, w, d in ((.74, .86, .30), (.80, .875, .315), (.86, .94, .37), (.875, 1.0, .40), (.95, 1.0, .40))], lambda r, k: "gold" if r == 3 else "tan", W, level=0)
    for i in range(17): x = -.80 + i * .10; b.rings([[(x + sx * .036, y, z) for sx in (-1, 1)] + [(x + sx * .036, y + .01, z) for sx in (1, -1)] for y, z in ((-.306, .745), (-.323, .80), (-.378, .855))], ("teal", "red_dark", "navy")[i % 3], W, level=0)
    b.block((0, -.302, .44), (1.60, .02, .52), "cream", .006); b.shape(circle(.13, 20, 0, .60), "red", front(-.320))
    for s in (1, -1):
        for i in range(6): a = math.radians(-20 + i * 9); l = .62 - i * .06; d = Vector((math.cos(a), math.sin(a))); u = Vector((-d[1], d[0])) * .030 if False else (-math.sin(a) * .030, math.cos(a) * .030); p = (.13, .44 + i * .022); q = (p[0] + l * d[0], p[1] + l * d[1]); b.shape([(s * x, z) for x, z in ((p[0] - u[0] * .5, p[1] - u[1] * .5), (q[0] - u[0], q[1] - u[1]), (q[0] + u[0], q[1] + u[1]), (p[0] + u[0] * .5, p[1] + u[1] * .5))], ("teal", "gold", "navy")[i % 3], front(-.313 - .0015 * i))
        b.block((s * .82, 0, .44), (.10, .64, .66), "tan", .02)
    b.ball((0, -.315, .42), (.10, .045, .14), "navy", W, 16, 10); b.ball((0, -.32, .55), (.07, .035, .045), "teal", W, 12, 8)


def tomb_jars(b):
    """Four jars for what was inside the king: hawk, jackal, cat and duck. 1.7 m wide, 1.0 m tall."""
    b.block((0, 0, .13), (1.70, .52, .26), "tan", .03); b.block((0, 0, .27), (1.60, .46, .04), "gold", .01)
    for i, (c, h) in enumerate((("teal", "mustard"), ("cream", "ink"), ("navy", "charcoal"), ("red_dark", "gold"))):
        x = -.60 + i * .40; b.turned([(.10, .28), (.115, .30), (.165, .54), (.170, .64), (.13, .70), (.125, .72)], lambda r, k, c=c: "gold" if r == 3 else c, 18, (x, 0, 0)); b.shape([(-.05, -.09), (.05, -.09), (.05, .09), (-.05, .09)], "wall" if c != "cream" else "teal", lambda u, z, o=0, x=x: (x + u, -.166 - o + abs(u) * .25, .54 + z))
        b.ball((x, 0, .80), (.105, .105, .110), h, W, 14, 10)
        for s in (1, -1): b.ball((x + s * .045, -.092, .825), (.017, .012, .017), "ink" if h != "ink" and h != "charcoal" else "gold", W, 7, 5)
        if i == 0: b.tube([(x, -.09, .800), (x, -.135, .785), (x, -.150, .750)], [.035, .022, .006], "ink", W, 8, level=0)
        elif i == 1: b.tube([(x, -.06, .785), (x, -.185, .770)], [.050, .026], h, W, 9, level=0); [b.turned([(.032, 0), (.004, .15)], h, 7, (x + s * .055, .01, .88)) for s in (1, -1)]
        elif i == 2: [b.turned([(.036, 0), (.004, .08)], h, 7, (x + s * .060, 0, .88)) for s in (1, -1)]; b.ball((x, -.102, .785), (.014, .010, .010), "lip1", W, 7, 5)
        else: b.block((x, -.130, .785), (.085, .10, .030), "orange", .012); b.ball((x, 0, .915), (.03, .04, .03), h, W, 8, 6)


def tomb_sailcart(b):
    """A sail cart for the desert: a reed boat on three wheels, 4.9 m long, nose at -Y, 5 m to the top of the mast."""
    n = 18
    def hull(y, z, w, h): return [(w * math.cos(t), y, z + (h * .45 if math.sin(t) > 0 else h) * math.sin(t)) for t in [2 * math.pi * (i + .5) / n for i in range(n)]]
    b.rings([hull(*r) for r in ((-2.62, 1.72, .05, .06), (-2.50, 1.46, .11, .13), (-2.20, 1.10, .25, .22), (-1.60, .82, .48, .32), (-.60, .72, .66, .36), (.60, .72, .66, .36), (1.40, .84, .48, .30), (1.90, 1.14, .24, .20), (2.12, 1.52, .10, .12), (2.16, 1.78, .05, .06))], lambda r, k: ("straw", "card")[(k // 2) % 2], W, level=0)
    for y, z, w, h in ((-2.0, 1.00, .34, .26), (-1.1, .765, .60, .35), (1.05, .775, .585, .335), (1.72, 1.01, .345, .24)): b.rings([[(x * 1.035, yy, z + (zz - z) * 1.05) for x, yy, zz in hull(y + o, z, w, h)] for o in (-.05, .05)], "red_dark", W, level=0)
    b.block((0, .16, .895), (1.06, 2.2, .06), "wood", .02)
    for s in (1, -1):
        b.block((s * .56, .10, 1.00), (.08, 2.3, .20), "teal", .03); b.block((s * .56, .10, 1.115), (.11, 2.34, .045), "gold", .015)
        b.ball((s * .20, -2.18, 1.24), (.085, .13, .085), "white", W, 12, 8); b.ball((s * .255, -2.21, 1.25), (.045, .065, .050), "ink", W, 10, 7)
        x = s * 1.12; m = Matrix.Translation((x, .62, .56)); b.turned([(.45, -.07), (.53, -.065), (.56, -.03), (.56, .03), (.53, .065), (.45, .07)], "wood_dark", 26, (x, .62, .56), AX); b.turned([(.47, -.05), (.47, .05)][::1], "gold", 26, (x, .62, .56), AX)
        b.turned([(.06, -.11), (.10, -.09), (.10, .09), (.06, .11)], "gold", 14, (x, .62, .56), AX)
        for k in range(8): a = math.pi * k / 4; b.tube([(x, .62 + .08 * math.cos(a), .56 + .08 * math.sin(a)), (x, .62 + .47 * math.cos(a), .56 + .47 * math.sin(a))], .024, ("red", "cream")[k % 2], W, 6, level=0)
    b.tube([(-1.12, .62, .56), (1.12, .62, .56)], .045, "charcoal", W, 9, level=0); b.block((0, .62, .50), (.40, .20, .14), "wood_dark", .03)
    b.turned([(.24, -.05), (.30, -.045), (.33, -.02), (.33, .02), (.30, .045), (.24, .05)], "wood_dark", 22, (0, -1.72, .33), AX); b.turned([(.255, -.055), (.255, .055)], "gold", 22, (0, -1.72, .33), AX); b.turned([(.05, -.07), (.08, -.06), (.08, .06), (.05, .07)], "red", 12, (0, -1.72, .33), AX)
    for s in (1, -1): b.tube([(s * .09, -1.72, .33), (s * .09, -1.62, .62)], .028, "charcoal", W, 7, level=0)
    b.tube([(0, -.42, .80), (0, -.42, 5.0)], [.070, .040], "wood_dark", W, 12, level=0); b.ball((0, -.42, 5.04), (.085, .085, .085), "gold", W, 12, 8)
    for z, w in ((4.62, 1.34), (1.72, 1.50)): b.tube([(-w, -.50, z), (w, -.50, z)], .040, "wood", W, 9, level=0); b.block((0, -.46, z), (.16, .18, .14), "tan", .04)
    m, rows = 10, 9; at = lambda i, j, o: (lambda u, v: ((-1 + 2 * u) * (1.42 - .14 * v), -.55 - .46 * math.sin(math.pi * v) * (1 - (2 * u - 1) ** 2 * .35) - o, 1.76 + 2.82 * v))(i / m, j / rows)
    grid = lambda o: [at(i, j, o) for j in range(rows + 1) for i in range(m + 1)]; q = m + 1; vs = grid(0) + grid(-.018); k0 = q * (rows + 1); fs, cs = [], []
    for j in range(rows):
        for i in range(m): c = ("cream", "red")[(j // 1) % 2] if j not in (3, 4, 5) or not 2 < i < 7 else "cream"; f = (j * q + i, j * q + i + 1, (j + 1) * q + i + 1, (j + 1) * q + i); fs += [f, tuple(k0 + e for e in f[::-1])]; cs += [c, c]
    for i in range(m): fs += [(i + 1, i, k0 + i, k0 + i + 1), (rows * q + i, rows * q + i + 1, k0 + rows * q + i + 1, k0 + rows * q + i)]; cs += ["gold", "gold"]
    for j in range(rows): fs += [(j * q, (j + 1) * q, k0 + (j + 1) * q, k0 + j * q), ((j + 1) * q + m, j * q + m, k0 + j * q + m, k0 + (j + 1) * q + m)]; cs += ["gold", "gold"]
    b.raw(vs, fs, cs, W)
    def on(x, z, o=0.0): v = (3.17 + z - 1.76) / 2.82; u = (x / (1.42 - .14 * v) + 1) / 2; return (x, -.55 - .46 * math.sin(math.pi * v) * (1 - (2 * u - 1) ** 2 * .35) - .030 - o, 3.17 + z)
    b.shape(circle(.50, 26, 0, 0, .27), "navy", on); b.shape(circle(.40, 26, 0, 0, .19), "white", raise_by(on, .010)); b.shape(circle(.18, 20), "teal", raise_by(on, .020)); b.shape(circle(.09, 14), "ink", raise_by(on, .030))                 # the all-seeing eye. It is hungry
    b.shape([(-.62, .30), (-.30, .43), (.10, .45), (.60, .34), (.10, .37), (-.30, .35)], "navy", on); b.shape([(.44, -.06), (.80, -.20), (.92, -.12), (.94, -.24), (.80, -.28), (.40, -.15)], "navy", on); b.shape([(-.10, -.25), (.02, -.26), (.00, -.58), (-.08, -.58)], "navy", on)
    for s in (1, -1): b.tube([(s * 1.32, -.50, 4.62), (s * .58, .95, 1.12)], .010, "straw", W, 4, level=0); b.tube([(s * 1.48, -.50, 1.72), (s * .58, .55, 1.12)], .010, "straw", W, 4, level=0)
    b.tube([(0, 1.62, 1.12), (0, 1.20, 1.42), (0, .88, 1.46)], .030, "wood", W, 8, level=0); b.ball((0, .86, 1.46), .05, "gold", W, 10, 7)
    b.block((0, .62, .99), (.76, .58, .14), "red", .06); b.block((0, .96, 1.18), (.76, .16, .42), "navy", .07)
    b.turned([(.06, .93), (.15, 1.08), (.17, 1.24), (.09, 1.42), (.08, 1.48), (.11, 1.50), (.08, 1.50)], "orange", 16, (.30, -.05, 0)); b.turned([(.176, 1.18), (.182, 1.19), (.182, 1.24), (.174, 1.25)], "teal", 16, (.30, -.05, 0)); b.block((-.28, -.02, 1.03), (.36, .34, .22), "card", .03); b.text("SNACKS", .085, "ink", front(-.194, -.28, 1.03), 1)


for _n, _f in (("tomb_coffin", tomb_coffin), ("tomb_lid", tomb_lid), ("tomb_sarcophagus", tomb_sarcophagus), ("tomb_wings", tomb_wings), ("tomb_gold", tomb_gold), ("tomb_mummy", tomb_mummy), ("tomb_altar", tomb_altar), ("tomb_jars", tomb_jars), ("tomb_sailcart", tomb_sailcart)): PROPS[_n] = (_f, ())
for _n, _f in (("tomb_statue", tomb_statue), ("tomb_cat", tomb_cat), ("tomb_column", tomb_column), ("tomb_torch", tomb_torch)): PROPS[_n] = (_f, (1, 1))
PROPS["sign_tomb"] = (lambda b: signpost(b, ("KING TUT-TUT", "4000 YEARS OPEN", "NO REFUNDS"), "straw", "red_dark"), ())
