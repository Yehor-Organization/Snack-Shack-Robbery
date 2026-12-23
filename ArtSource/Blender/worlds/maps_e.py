"""Models for the building site, the zoo, the ski lodge, the arctic station and the jungle temple.
Loaded by props.py like every file in this folder. Metres; the front faces -Y."""


def loop(b, section, color, at=(0, 0, 0), rot=None, n=28):
    """A hollow round thing: section is a closed outline of (radius, height), swept all the way round."""
    m = rot or Matrix()
    b.rings([[Vector(at) + m @ Vector((r * math.cos(a), r * math.sin(a), z)) for r, z in section] for a in [2 * math.pi * i / n for i in range(n + 1)]], color, W, level=0)


def pipe(b, pts, r, color, n=12):
    """Like b.tube, but it follows any bend without twisting."""
    p = [Vector(q) for q in pts]
    rr = r if isinstance(r, (list, tuple)) else [r] * len(p)
    out, u = [], None
    for i, c in enumerate(p):
        d = (p[min(i + 1, len(p) - 1)] - p[max(i - 1, 0)]).normalized()
        u = d.cross(Vector((0, 0, 1)) if abs(d.z) < .9 else Vector((0, 1, 0))) if u is None else u - d * u.dot(d)
        u = u.normalized()
        v = d.cross(u)
        out.append([c + u * (rr[i] * math.cos(2 * math.pi * k / n)) + v * (rr[i] * math.sin(2 * math.pi * k / n)) for k in range(n)])
    b.rings(out, color, W, level=0)


def limb(b, pts, r, color, n=12):
    """A tube with round ends."""
    rr = r if isinstance(r, (list, tuple)) else [r] * len(pts)
    pipe(b, pts, list(rr), color, n)
    for p, q in ((pts[0], rr[0]), (pts[-1], rr[-1])):
        b.ball(p, q, color, W, n, 7)


def curve(knots, steps=4):
    """A smooth line through the knots."""
    k = [Vector(p) for p in knots]
    out = []
    for i in range(len(k) - 1):
        a, c, d, e = k[max(0, i - 1)], k[i], k[i + 1], k[min(len(k) - 1, i + 2)]
        for q in range(steps):
            t = q / steps
            out.append(tuple((c * 2 + (d - a) * t + (a * 2 - c * 5 + d * 4 - e) * (t * t) + (c * 3 - a - d * 3 + e) * (t * t * t)) * .5))
    return out + [tuple(k[-1])]


def spot(b, center, radii, way, size, color, flat=.10):
    """A flat patch on an egg-shaped body."""
    w = Vector(way).normalized()
    s = 1 / math.sqrt(sum((w[i] / radii[i]) ** 2 for i in range(3)))
    p = Vector(center) + w * s
    n = Vector([(p[i] - center[i]) / radii[i] ** 2 for i in range(3)]).normalized()
    b.ball(p, (size, size * .8, size * flat), color, W, 8, 4, Vector((0, 0, 1)).rotation_difference(n).to_matrix().to_4x4())


def crag(b, x, y, z, r, h, color, seed, sides=6, lean=.0, tip=.35):
    """A faceted rock or a lump of ice that stands on the ground."""
    rs = []
    for j, (k, u) in enumerate(((1.0, 0), (1.02, .22), (.86, .55), (.62, .82), (tip, 1.0))):
        rs.append([(x + lean * u * h + r * k * (1 + .28 * (noise(seed + i, j // 2) - .5)) * math.cos(2 * math.pi * i / sides + seed), y + r * k * (1 + .28 * (noise(seed + i, j // 2 + 5) - .5)) * math.sin(2 * math.pi * i / sides + seed), z + h * u * (1 + (.16 * (noise(seed + i * 3, 9) - .5) if j else 0))) for i in range(sides)])
    b.rings(rs, color, W, level=0)


# ------------------------------------------------------------------ building site
def con_crane(b):
    """Tower crane: mast at the origin, 25 m tall, the jib along +X with a crate on the hook."""
    p = "mustard"
    b.block((0, 0, .25), (4.4, 4.4, .5), "steel", .08); b.block((0, 0, .60), (2.4, 2.4, .3), "grey", .05)
    for sx in (1, -1):
        for sy in (1, -1): b.plain((sx * .75, sy * .75, 11.4), (.16, .16, 21.4), p)
    for i in range(12):
        z = .8 + i * 1.75
        for s in (1, -1):
            b.plain((0, s * .75, z), (1.4, .08, .08), p); b.plain((s * .75, 0, z), (.08, 1.4, .08), p)
            k = 1 if i % 2 else -1
            if i < 11: b.tube([(-.7 * k, s * .75, z), (.7 * k, s * .75, z + 1.75)], .045, p, W, 4, level=0); b.tube([(s * .75, .7 * k, z), (s * .75, -.7 * k, z + 1.75)], .045, p, W, 4, level=0)
    b.block((0, 0, 22.0), (2.2, 2.2, .4), "charcoal", .06); b.block((1.15, -1.35, 21.55), (1.5, 1.3, 1.7), "white", .10); b.block((1.55, -1.36, 21.75), (.80, 1.34, .9), "ink", .05)
    b.text("NO. 9", .30, "red", front(-2.01, 1.05, 21.02), 1)
    # The jib: a triangle of three long bars
    for x0, x1, s in ((.9, 25, 1), (-9, -.9, 1)):
        m, l = (x0 + x1) / 2, x1 - x0
        for y in (-.6, .6): b.plain((m, y, 22.35), (l, .13, .13), p)
        b.plain((m, 0, 23.35), (l, .13, .13), p)
        n = round(l / 1.6)
        for i in range(n):
            u, v = x0 + l * i / n, x0 + l * (i + 1) / n
            for y in (-.6, .6): b.tube([(u, y, 22.35), ((u + v) / 2, 0, 23.35), (v, y, 22.35)], .04, p, W, 4, level=0)
            b.plain((u, 0, 22.35), (.07, 1.2, .07), p)
    for s in (1, -1): b.tube([(s * .7, 0, 22.1), (0, 0, 26.4)], .09, p, W, 5, level=0); b.tube([(0, s * .7, 22.1), (0, 0, 26.4)], .09, p, W, 5, level=0)
    b.tube([(0, 0, 26.3), (15, 0, 23.4)], .035, "ink", W, 5, level=0); b.tube([(0, 0, 26.3), (-8.4, 0, 23.4)], .035, "ink", W, 5, level=0); b.ball((0, 0, 26.45), .13, "red", W, 10, 7)
    for i in range(3): b.block((-8.3 + i * .95, 0, 21.65), (.85, 1.5, 1.9), "steel" if i % 2 else "grey", .06)
    b.block((13, 0, 22.15), (1.1, 1.3, .28), "charcoal", .05)
    for y in (-.25, .25): b.plain((13, y, 16.3), (.03, .03, 11.5), "ink")
    b.block((13, 0, 10.45), (.5, .7, .55), "red", .08); ring(b, .16, .05, "steel", (13, 0, 10.0), Matrix.Rotation(math.radians(90), 4, "X"), 14, 6)
    for sx in (1, -1):
        for sy in (1, -1): b.tube([(13, 0, 9.9), (13 + sx * .8, sy * .8, 8.6)], .022, "ink", W, 4, level=0)
    b.block((13, 0, 7.75), (1.8, 1.8, 1.7), "wood", .05)
    for z in (7.1, 8.4): b.block((13, 0, z), (1.88, 1.88, .22), "wood_dark", .04)
    for f in (front(-.905, 13, 7.75), back(.905, 13, 7.75)): b.text("LUNCH", .46, "red_dark", f, 1)


def con_dumper(b):
    """Dumper truck, nose at -Y: 2.7 wide, 5.8 long, 3.1 tall."""
    p = "mustard"
    b.block((0, .1, .92), (1.25, 5.1, .42), "charcoal", .06)
    for y in (-1.65, 1.25, 2.05 + .45):
        for s in (1, -1): wheel(b, s * 1.02, y, .60, .46, p, n=26)
    # Cab over the front axle
    b.block((0, -2.05, 1.30), (2.30, 1.35, .75), p, .12); b.block((0, -1.92, 2.05), (2.10, 1.10, 1.05), p, .12); b.block((0, -2.38, 2.12), (1.80, .24, .66), "ink", .05); b.block((0, -1.90, 2.62), (2.2, 1.2, .12), "charcoal", .04)
    for s in (1, -1):
        b.block((s * 1.04, -1.95, 2.14), (.06, .72, .58), "ink", .02); b.ball((s * .82, -2.73, 1.32), (.17, .07, .17), GLOW, W, 16, 9); ring(b, .18, .03, "charcoal", (s * .82, -2.72, 1.32), Matrix.Rotation(math.radians(90), 4, "X"), 18, 6)
        b.block((s * 1.06, -1.62, 1.18), (.50, 1.42, .10), "charcoal", .03); b.tube([(s * 1.05, -2.40, 2.35), (s * 1.34, -2.60, 2.35), (s * 1.34, -2.60, 2.15)], .022, "charcoal", W, 6, level=0); b.block((s * 1.34, -2.60, 2.02), (.05, .16, .34), "ink", .02)
        b.block((s * 1.06, -2.28, .62), (.34, .40, .07), "steel", .02)
    b.block((0, -2.78, .88), (2.35, .20, .34), "charcoal", .05)
    for i in range(4): b.block((0, -2.735, 1.16 + i * .10), (.95, .05, .045), "ink", .015)
    b.text("DUMPY", .27, "red_dark", front(-2.728, 0, 1.585), 1)
    # The tipper: a deep tub with a shield over the cab
    def tub(x, y0, y1, z): return [(x, y0, z), (x, y1, z), (-x, y1, z), (-x, y0, z)]
    b.rings([tub(.92, -.85, 2.40, 1.18), tub(1.30, -1.15, 2.95, 2.30), tub(1.32, -1.17, 2.97, 2.42), tub(1.20, -1.05, 2.85, 2.42), tub(1.15, -1.0, 2.75, 2.15)], lambda r, k: p if r < 3 else "charcoal", W, level=0)
    b.block((0, -1.55, 2.86), (2.5, 1.25, .12), p, .04, Matrix.Rotation(math.radians(7), 4, "X")); b.block((0, -1.09, 2.60), (2.5, .12, .50), p, .03)
    for y in (-.45, .35, 1.15, 1.95):
        for s in (1, -1): b.tube([(s * .99, y, 1.24), (s * 1.31, y, 2.30)], .06, "brass", W, 6, level=0)
    for i, (x, y, r) in enumerate(((0, .2, .95), (.35, 1.4, .92), (-.4, 1.9, .80), (-.35, -.2, .72), (.4, -.35, .70))): blob(b, (x, y, 2.08), r, "soil", i * 13, .16, 14, 8, .62)
    b.tube([(1.0, -1.2, 1.5), (1.0, -1.2, 3.05), (1.0, -1.05, 3.2)], .055, "steel", W, 9, level=0); b.turned([(.10, 0), (.10, .05), (.08, .20), (.04, .24)], "orange", 16, (-.7, -1.75, 2.93))


def con_scaffold(b, net=False):
    """3 x 1.3 m of scaffolding along X, 5 m tall. You can walk under the boards."""
    for x in (-1.45, 1.45):
        for y in (-.6, .6):
            b.tube([(x, y, .04), (x, y, 5.0)], .032, "steel", W, 7, level=0); b.block((x, y, .025), (.22, .22, .05), "wood_dark", .01)
            for z in (2.05, 2.55, 3.05, 4.05, 4.55): b.block((x, y, z), (.095, .095, .10), "brass", .02)
    for z in (2.05, 4.05):
        for y in (-.6, .6): b.tube([(-1.62, y, z), (1.62, y, z)], .028, "steel", W, 6, level=0)
        for x in (-1.45, 1.45): b.tube([(x, -.75, z + .05), (x, .75, z + .05)], .028, "steel", W, 6, level=0)
        for i in range(5): b.block((.02 * (i % 3) - .02, -.48 + i * .24, z + .115), (3.10, .225, .05), "wood" if i % 2 else "tan", .012)
    for y in (-.6, .6):
        for z in (2.55, 3.05, 4.55, 5.0 - .05): b.tube([(-1.55, y, z), (1.55, y, z)], .024, "steel", W, 6, level=0)
    b.tube([(-1.45, .66, .2), (1.45, .66, 2.05)], .024, "steel", W, 6, level=0); b.tube([(1.45, .66, 2.05), (-1.45, .66, 4.05)], .024, "steel", W, 6, level=0)
    for x in (.62, 1.02): b.tube([(x, -.95, 0), (x, -.62, 2.75)], .024, "red", W, 6, level=0)
    for i in range(8): t = (.25 + i * .30) / 2.75; b.tube([(.62, -.95 + .33 * t, 2.75 * t), (1.02, -.95 + .33 * t, 2.75 * t)], .016, "red", W, 5, level=0)
    b.turned([(.12, 0), (.15, .26), (.155, .27), (.13, .27), (.10, .05)], "teal", 14, (-.9, -.25, 2.19)); b.block((-.2, .2, 2.25), (.42, .22, .10), "red_dark", .015)
    if net:
        for s, d in ((.715, 1), (.705, -1)): b.sheet([[((-1.5 + 3.0 * i / 12, s + .035 * math.sin(i * 1.9 + j * .8), .12 + 4.7 * j / 8), (0, d, 0)) for i in range(13)] for j in range(9)], "leaf_dark", .004)


def con_pipe(b):
    """Concrete pipe along X, 3 m long. Its inside is 1.7 m wide and reaches the ground."""
    n = 32
    loop(b, [(.88, -1.5), (1.02, -1.5), (1.02, 1.15), (1.12, 1.20), (1.12, 1.5), (.88, 1.5)], "steel", (0, 0, .82), AX, n)
    for x in (-.9, .1): loop(b, [(1.0, x - .03), (1.032, x - .02), (1.032, x + .02), (1.0, x + .03)], "grey", (0, 0, .82), AX, n)
    for s in (1, -1): b.block((-.4, s * .98, .11), (.5, .34, .22), "wood_dark", .02)
    b.text("NINE", .30, "red_dark", lambda x, z, o=0: (-.4 + x, -1.024 * math.cos((z) / 1.024) - o, .82 + 1.024 * math.sin(z / 1.024)), 1)


def con_mixer(b):
    """A cement mixer on two wheels, 1.5 m tall."""
    m = Matrix.Translation(Vector((0, -.05, .88))) @ Matrix.Rotation(math.radians(38), 4, "X")
    b.turned([(.16, -.46), (.36, -.42), (.46, -.20), (.46, .06), (.30, .44), (.33, .47), (.33, .52), (.26, .52), (.24, .30)], lambda r, k: "charcoal" if r > 6 else "orange", 28, (0, -.05, .88), Matrix.Rotation(math.radians(38), 4, "X"))
    loop(b, [(.45, -.10), (.50, -.08), (.50, -.02), (.45, 0)], "ink", (0, -.05, .88), Matrix.Rotation(math.radians(38), 4, "X"), 28)
    for s in (1, -1):
        b.tube([(s * .56, -.42, .0), (s * .54, -.05, .90), (s * .56, .40, .18)], .035, "teal", W, 8, level=0); b.turned([(.07, -.05), (.07, .05)], "steel", 12, (s * .51, -.05, .88), AX); wheel(b, s * .62, .42, .19, .09, "teal", n=16)
    b.tube([(-.56, .42, .19), (.56, .42, .19)], .025, "steel", W, 7, level=0); b.tube([(-.56, -.40, .06), (.56, -.40, .06)], .03, "teal", W, 7, level=0)
    b.block((.0, .42, .62), (.46, .32, .40), "teal", .05); b.block((0, .42, .85), (.30, .20, .06), "ink", .02); b.tube([(.10, .30, .40), (.10, .42, .19)], .03, "teal", W, 6, level=0); b.tube([(-.10, .30, .40), (-.10, .42, .19)], .03, "teal", W, 6, level=0)
    ring(b, .19, .014, "ink", (-.70, -.05, .92), AX, 18, 6); b.plain((-.70, -.05, .92), (.012, .36, .02), "ink"); b.plain((-.70, -.05, .92), (.012, .02, .36), "ink"); b.tube([(-.70, -.05, .92), (-.54, -.05, .90)], .018, "steel", W, 6, level=0)
    b.shape(circle(.235, 20), "grey", lambda x, y, o=0: tuple(m @ Vector((x, y, .40 + o))))


def con_bricks(b):
    """A pallet of bricks, 1.2 x 0.9 x 1.1 m. The top row has been started."""
    for y in (-.36, 0, .36): b.block((0, y, .05), (1.2, .10, .10), "wood_dark", .01)
    for i in range(6): b.block((-.50 + i * .20, 0, .115), (.16, .92, .03), "wood", .008)
    b.plain((0, 0, .50), (1.08, .76, .72), "maroon")
    for j in range(7):
        z, o = .185 + j * .105, .06 * (j % 2)
        for i in range(5):
            for s in (1, -1):
                c = ("red_dark", "maroon", "red_dark", "hair_ginger")[int(noise(i + j * 7, s) * 4)]
                b.plain((-.46 + i * .225 + o * .5, s * .385, z), (.205, .09, .09), c)
        for i in range(3):
            for s in (1, -1): b.plain((s * .555, -.23 + i * .225 + o * .3, z), (.07, .19, .09), "red_dark" if (i + j) % 3 else "hair_ginger")
    for i in range(7):
        x, y = -.40 + (i % 4) * .24, -.22 + (i // 4) * .22; b.block((x, y, .925 + (.09 if i == 9 else 0)), (.21, .10, .085), "red_dark" if i % 3 else "hair_ginger", .008, Matrix.Rotation((noise(i) - .5) * .5, 4, "Z"))
    for x in (-.3, .3): b.plain((x, 0, .52), (.03, .872, .80), "steel")


def con_cone(b):
    b.block((0, 0, .02), (.42, .42, .04), "ink", .015); b.turned([(.16, .04), (.11, .28)], "orange", 18); b.turned([(.112, .28), (.075, .45)], "white", 18); b.turned([(.076, .45), (.035, .66), (.02, .67)], "orange", 18)


# ------------------------------------------------------------------ zoo
def zoo_elephant(b):
    """Looks to -Y, 3.6 m long, 2.5 m tall."""
    c, body, r = "grey", (0, .35, 1.50), (.86, 1.30, .84)
    b.ball(body, r, c, W, 22, 13); b.ball((0, -.75, 1.70), (.62, .62, .66), c, W, 18, 10); b.ball((0, -1.28, 1.95), (.52, .56, .56), c, W, 20, 12); b.ball((0, -1.25, 2.28), (.34, .40, .24), c, W, 16, 9)
    for s in (1, -1):
        for y in (-.42, 1.10):
            limb(b, [(s * .46, y, 1.25), (s * .48, y, .60), (s * .48, y, .18)], [.34, .27, .27], c, 14); b.turned([(.27, 0), (.30, .05), (.28, .18)], c, 16, (s * .48, y, 0))
            for k in (-1, 0, 1): b.ball((s * .48 + k * .14, y - .28 + abs(k) * .05, .07), (.06, .035, .06), "cream", W, 8, 5)
        # Ears stand off the head like sails
        m = Matrix.Rotation(s * math.radians(28), 4, "Z") @ Matrix.Rotation(s * math.radians(-8), 4, "Y")
        b.ball((s * .74, -1.02, 1.92), (.46, .07, .58), c, W, 16, 9, m); b.ball((s * .75, -1.065, 1.90), (.36, .05, .46), "hair_grey", W, 14, 7, m)
        b.ball((s * .34, -1.70, 2.06), .055, "ink", W, 10, 7); b.ball((s * .345, -1.70, 2.12), (.09, .06, .035), c, W, 10, 6)
        limb(b, curve([(s * .25, -1.62, 1.68), (s * .30, -1.88, 1.50), (s * .30, -2.12, 1.58)], 4), [.075, .072, .068, .064, .058, .052, .046, .036, .022], "cream", 10)
    path = curve([(0, -1.60, 1.90), (0, -1.92, 1.62), (0, -2.02, 1.18), (0, -2.02, .78), (0, -2.22, .56), (0, -2.46, .66), (0, -2.50, .86)], 4)
    pipe(b, path, [.24 - .165 * i / (len(path) - 1) for i in range(len(path))], c, 14)
    for i in range(3, len(path) - 4, 2): p = Vector(path[i]); d = (Vector(path[i + 1]) - Vector(path[i - 1])).normalized(); q = .24 - .165 * i / (len(path) - 1); loop(b, [(q - .01, -.015), (q + .008, 0), (q - .01, .015)], "charcoal", p, Vector((0, 0, 1)).rotation_difference(d).to_matrix().to_4x4(), 14)
    limb(b, [(0, 1.62, 1.75), (0, 1.80, 1.45), (0, 1.82, 1.05)], [.05, .035, .025], c, 8); b.ball((0, 1.82, .98), (.05, .05, .12), "ink", W, 8, 6)
    # Somebody dressed it up
    b.ball((0, .30, 1.60), (.875, .62, .78), "red", W, 24, 11); b.ball((0, .30, 1.62), (.89, .40, .78), "mustard", W, 24, 11)


def zoo_giraffe(b):
    """Looks to -Y, 4.6 m tall."""
    c, body, r = "mustard", (0, .25, 1.95), (.46, .88, .50)
    b.ball(body, r, c, W, 22, 14); b.ball((0, -.45, 2.12), (.36, .42, .48), c, W, 16, 10)
    neck = curve([(0, -.45, 2.15), (0, -.72, 2.85), (0, -.86, 3.55), (0, -.90, 4.05)], 4); pipe(b, neck, [.30 - .15 * i / (len(neck) - 1) for i in range(len(neck))], c, 16)
    b.ball((0, -.96, 4.16), (.20, .28, .20), c, W, 16, 10); b.ball((0, -1.24, 4.06), (.135, .26, .125), "cream", W, 14, 9, Matrix.Rotation(math.radians(12), 4, "X"))
    for s in (1, -1):
        b.tube([(s * .08, -.86, 4.28), (s * .09, -.82, 4.50)], .026, c, W, 8, level=0); b.ball((s * .09, -.82, 4.53), .048, "brown", W, 10, 7); b.ball((s * .185, -1.05, 4.22), .042, "ink", W, 9, 6); b.ball((s * .055, -1.485, 4.09), .017, "brown", W, 7, 5)
        b.ball((s * .27, -.80, 4.24), (.15, .045, .075), c, W, 10, 7, Matrix.Rotation(s * -.35, 4, "Y"))
        for y in (-.42, .84):
            limb(b, [(s * .24, y, 1.80), (s * .23, y, .98), (s * .22, y - .02, .14)], [.19, .095, .08], c, 12); b.ball((s * .23, y, .98), (.115, .115, .13), c, W, 11, 8); b.turned([(.10, 0), (.115, .03), (.085, .18)], "brown", 14, (s * .22, y - .02, 0))
        for i in range(17):
            a, u = i * 2.4, (i + .5) / 17 * 1.7 - .85; w = math.sqrt(1 - u * u); q = Vector((s * abs(w * math.cos(a)) + s * .02, u, w * math.sin(a) * .9 + .12)); spot(b, body, r, (q.x * r[0], q.y * r[1], q.z * r[2]), .12 + .04 * noise(i), "brown", .16)
        for i in range(6): k = 1 + i * 1.8; j = int(k); p = Vector(neck[j]); q = .30 - .15 * j / (len(neck) - 1); w = Vector((s, .35 * (1 if i % 2 else -1), .25)).normalized(); b.ball(p + w * q * .97, (.10 - .008 * i, .10 - .008 * i, .02), "brown", W, 9, 5, Vector((0, 0, 1)).rotation_difference(w).to_matrix().to_4x4())
    for i in range(12): p = Vector(neck[1 + i if i + 1 < len(neck) else -1]); b.ball(p + Vector((0, .30 - .15 * (i + 1) / len(neck), .02)), (.022, .055, .08), "brown", W, 7, 5)
    limb(b, [(0, 1.08, 2.10), (0, 1.22, 1.75), (0, 1.22, 1.45)], [.04, .025, .018], c, 7); b.ball((0, 1.22, 1.36), (.04, .04, .11), "brown", W, 8, 6)


def zoo_monkey(b, fur="brown", snack=True):
    """Sits and looks to -Y, 0.8 m tall, with a banana it did not pay for."""
    b.ball((0, .02, .26), (.165, .145, .21), fur, W, 18, 11); b.ball((0, -.045, .26), (.115, .105, .15), "tan", W, 16, 9)
    b.ball((0, -.02, .60), (.165, .155, .150), fur, W, 18, 11); b.ball((0, -.095, .565), (.105, .085, .080), "tan", W, 14, 9); b.ball((0, -.165, .575), (.022, .014, .014), "brown" if fur != "brown" else "ink", W, 8, 5)
    b.tube([(-.05, -.166, .540), (0, -.178, .525), (.05, -.166, .540)], .006, "ink", W, 5, level=0)
    for s in (1, -1):
        b.ball((s * .055, -.120, .635), (.055, .055, .060), "tan", W, 12, 8); b.ball((s * .050, -.168, .640), .021, "ink", W, 9, 6); b.ball((s * .046, -.186, .647), .007, "white", W, 6, 4)
        b.ball((s * .185, .0, .605), (.045, .028, .060), fur, W, 10, 7); b.ball((s * .190, -.018, .605), (.030, .020, .042), "tan", W, 9, 6)
        limb(b, curve([(s * .10, -.03, .13), (s * .24, -.17, .20), (s * .17, -.27, .05)], 4), .052, fur, 10); b.ball((s * .17, -.33, .035), (.045, .085, .035), "tan", W, 10, 7)
    limb(b, curve([(-.14, 0, .41), (-.25, -.08, .28), (-.17, -.25, .22)], 4), .042, fur, 10); b.ball((-.16, -.28, .22), .045, "tan", W, 9, 7)
    if snack:
        limb(b, curve([(.14, 0, .41), (.26, -.12, .36), (.17, -.24, .46)], 4), .042, fur, 10); b.ball((.16, -.265, .48), .045, "tan", W, 9, 7)
        pipe(b, curve([(.165, -.30, .38), (.155, -.33, .48), (.125, -.31, .58), (.09, -.27, .63)], 3), [.010, .022, .026, .028, .028, .027, .024, .018, .012, .008], "mustard", 9)
    else:
        limb(b, curve([(.13, 0, .42), (.25, .02, .58), (.20, .0, .80)], 4), .042, fur, 10); b.ball((.195, 0, .83), .045, "tan", W, 9, 7)
    limb(b, curve([(0, .14, .10), (0, .34, .06), (.12, .46, .20), (.05, .42, .42), (-.08, .40, .36)], 4), .024, fur, 8)


def zoo_flamingo(b, bow=False):
    """1.35 m tall, on one leg, looks to -Y. bow puts its head down."""
    c = "lip1"
    b.ball((0, .06, .78), (.15, .25, .155), c, W, 18, 11, Matrix.Rotation(math.radians(-14), 4, "X"))
    for s in (1, -1): b.ball((s * .115, .10, .80), (.055, .22, .115), "red", W, 14, 8, Matrix.Rotation(math.radians(-16), 4, "X"))
    b.ball((0, .32, .82), (.07, .11, .05), "red", W, 10, 6)
    b.tube([(.03, .04, .66), (.03, .06, .38), (.02, .03, .02)], [.022, .015, .013], "lip2", W, 8, level=0); b.ball((.03, .06, .38), .026, "lip2", W, 8, 6)
    for a in (-.6, 0, .6): b.tube([(.02, .03, .012), (.02 + .11 * math.sin(a), .03 - .11 * math.cos(a), .008)], [.013, .006], "lip2", W, 6, level=0)
    if bow: b.tube([(-.04, .04, .66), (-.04, .06, .38), (-.05, -.02, .02)], [.022, .015, .013], "lip2", W, 8, level=0); neck = curve([(0, -.13, .84), (0, -.34, .92), (0, -.42, .70), (0, -.32, .42), (0, -.40, .24)], 5)
    else: b.tube([(-.04, .04, .66), (-.05, -.12, .56), (-.03, .06, .50)], [.022, .015, .012], "lip2", W, 8, level=0); neck = curve([(0, -.13, .84), (0, -.32, .86), (0, -.34, 1.02), (0, -.20, 1.14), (0, -.22, 1.28)], 5)
    pipe(b, neck, [.075 - .042 * min(1, i / 9) for i in range(len(neck))], c, 11); h = Vector(neck[-1]); q = -1 if bow else 1
    b.ball(h, (.052, .068, .052), c, W, 12, 8); b.tube([h + Vector((0, -.05, 0)), h + Vector((0, -.115, -.012)), h + Vector((0, -.150, -.055))], [.032, .027, .018], "white", W, 9, level=0); b.tube([h + Vector((0, -.150, -.055)), h + Vector((0, -.158, -.095))], [.018, .006], "ink", W, 9, level=0)
    for s in (1, -1): b.ball(h + Vector((s * .045, -.022, .014)), .010, "ink", W, 7, 5)


def zoo_snake(b):
    """A fat python, coiled up, 1 m across. It is asleep, probably."""
    pts, rad = [], []
    for i in range(64):
        t = i / 63; a = t * 2 * math.pi * 2.9; r = .42 - .27 * t; pts.append((r * math.cos(a), r * math.sin(a), .09 + .30 * t)); rad.append(.03 + .065 * min(1, t * 5))
    x, y, z = pts[-1]
    neck = curve([(x, y, z), (.05, -.02, .50), (.0, -.16, .62), (0, -.30, .60)], 4)[1:]
    pts += neck; rad += [.080 - .025 * i / (len(neck) - 1) for i in range(len(neck))]
    n = 10; p = [Vector(q) for q in pts]; rows = []
    for i, c in enumerate(p):
        d = (p[min(i + 1, len(p) - 1)] - p[max(i - 1, 0)]).normalized(); u = d.cross(Vector((0, 0, 1))).normalized(); v = u.cross(d)
        rows.append([c + u * (rad[i] * math.cos(2 * math.pi * k / n)) + v * (rad[i] * math.sin(2 * math.pi * k / n)) for k in range(n)])
    b.rings(rows, lambda i, k: ("brown" if i % 6 < 3 else "olive") if 0 < k < 4 else "mustard" if k in (0, 4) else "olive", W, level=0)
    b.ball((0, -.36, .60), (.075, .11, .05), "olive", W, 14, 9)
    for s in (1, -1): b.ball((s * .055, -.38, .635), .018, "gold", W, 8, 6); b.ball((s * .064, -.392, .638), .009, "ink", W, 6, 4); b.tube([(0, -.46, .59), (0, -.52, .588), (s * .025, -.56, .59)], .005, "red", W, 5, level=0)


def zoo_croc(b):
    """A crocodile, 3 m long, looks to -Y and smiles."""
    n = 14
    rows = ((-1.62, .10, .05, .17), (-1.45, .15, .07, .18), (-1.05, .17, .08, .19), (-.86, .25, .13, .23), (-.62, .24, .14, .24), (-.25, .36, .19, .25), (.20, .38, .20, .25), (.60, .27, .16, .22), (.95, .15, .12, .17), (1.35, .07, .08, .12), (1.62, .02, .03, .08))
    b.rings([[(w * math.cos(2 * math.pi * k / n), y, z + h * math.sin(2 * math.pi * k / n)) for k in range(n)] for y, w, h, z in rows], lambda i, k: "leaf_dark" if k < n / 2 else "straw", W, level=0)
    for i in range(13): y = -.55 + i * .165; b.rings([[(q * .035 * m, y + e * .06 * m, z) for q, e in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for z, m in ((.36 - max(0, i - 4) * .020, 1), (.50 - max(0, i - 4) * .032, .15))], "olive", W, level=0)
    for s in (1, -1):
        b.ball((s * .13, -.90, .36), (.065, .075, .070), "leaf_dark", W, 11, 8); b.ball((s * .155, -.94, .375), .038, "gold", W, 9, 6); b.ball((s * .172, -.965, .378), .017, "ink", W, 7, 5); b.ball((s * .05, -1.60, .225), .022, "ink", W, 7, 5)
        for i in range(8): b.turned([(.018, 0), (.002, -.055 if i % 2 else -.04)], "white", 6, (s * (.105 + .055 * i / 8), -1.54 + i * .085, .19))
        for y in (-.35, .55): limb(b, [(s * .28, y, .20), (s * .52, y - .06, .16), (s * .50, y - .16, .06)], [.085, .07, .055], "leaf_dark", 9); b.ball((s * .50, y - .22, .035), (.075, .11, .035), "leaf_dark", W, 10, 6)


def zoo_penguin(b, light=False):
    """0.85 m tall, looks to -Y."""
    n = 14 if light else 30
    b.turned([(.10, .04), (.20, .08), (.235, .22), (.225, .40), (.165, .55), (.135, .62), (.150, .70), (.135, .79), (.075, .845), (.01, .86)], lambda r, k: "white" if abs((k + .5) / n - .75) < (.09, .16, .19, .17, .12, 0, 0, 0, 0, 0)[r] else "ink", n)
    if light: b.ball((0, -.15, .70), (.03, .09, .025), "orange", W, 6, 4); return
    for s in (1, -1):
        b.ball((s * .062, -.075, .715), (.060, .078, .062), "white", W, 12, 8); b.ball((s * .062, -.146, .728), .017, "ink", W, 8, 6); b.ball((s * .108, -.03, .665), (.045, .07, .05), "mustard", W, 10, 7)
        b.ball((s * .245, .01, .36), (.030, .080, .190), "ink", W, 12, 9, Matrix.Rotation(s * math.radians(-17), 4, "Y")); b.ball((s * .095, -.10, .025), (.075, .125, .028), "orange", W, 12, 6)
    b.tube([(0, -.12, .69), (0, -.19, .685), (0, -.245, .670)], [.034, .024, .006], "orange", W, 10, level=0); b.ball((0, .20, .09), (.06, .10, .035), "ink", W, 9, 6)


def zoo_train(b):
    """The zoo's road train, nose at -Y: a little steam engine with one open coach. 1.5 x 7.0 m, 2.4 m tall."""
    b.block((0, -2.15, .42), (1.30, 2.5, .20), "charcoal", .04); b.block((0, -2.15, .56), (1.42, 2.6, .10), "mustard", .03)
    b.turned([(.40, -.02), (.47, .0), (.47, 1.45), (.40, 1.50)], "red", 30, (0, -3.10, 1.10), AY)
    for y in (-2.95, -2.45, -1.95): loop(b, [(.46, -.03), (.49, -.03), (.49, .03), (.46, .03)], "gold", (0, y, 1.10), AY, 30)
    b.turned([(.38, 0), (.38, .05), (.30, .08), (.02, .09)], "charcoal", 26, (0, -3.10, 1.10), Matrix.Rotation(math.radians(90), 4, "X"))
    # A friendly face on the front
    for s in (1, -1): b.ball((s * .13, -3.20, 1.20), (.075, .04, .095), "white", W, 12, 8); b.ball((s * .12, -3.235, 1.19), (.035, .02, .045), "ink", W, 9, 6)
    b.tube([(-.17, -3.195, .99), (0, -3.215, .92), (.17, -3.195, .99)], .016, "white", W, 7, level=0)
    b.turned([(.15, 1.50), (.13, 1.60), (.13, 1.88), (.22, 2.04), (.22, 2.08), (.15, 2.08), (.13, 1.95)], "charcoal", 20, (0, -2.80, 0)); b.turned([(.15, 1.5), (.15, 1.62), (.10, 1.72), (.02, 1.75)], "gold", 18, (0, -2.25, 0)); b.ball((0, -3.12, 1.66), (.12, .08, .12), GLOW, W, 14, 8); b.block((0, -3.03, 1.60), (.22, .14, .22), "charcoal", .03)
    # Cab
    b.block((0, -1.20, 1.05), (1.36, .85, .95), "red", .05); b.block((0, -1.20, 2.22), (1.56, 1.25, .10), "teal", .04)
    for sx in (1, -1):
        for y in (-1.58, -.82): b.block((sx * .62, y, 1.84), (.08, .08, .72), "gold", .015)
        for y, r in ((-2.95, .24), (-2.35, .24), (-1.25, .38)): wheel(b, sx * .62, y, r, .14, "gold", n=16)
        b.block((sx * .72, -2.1, .33), (.05, 1.9, .07), "steel", .02)
    b.block((0, -.98, 1.60), (.90, .10, .45), "leather", .04)
    for x in (-.66, -.40, -.13, .13, .40, .66): b.tube([(x * 1.0, -3.60 + abs(x) * .25, .10), (x * .7, -3.40, .46)], .028, "mustard", W, 6, level=0)
    b.block((0, -3.42, .48), (1.25, .14, .12), "red_dark", .03)
    b.tube([(0, -.95, .45), (0, -.05, .45)], .05, "ink", W, 8, level=0)
    # Coach
    b.block((0, 1.70, .50), (1.42, 3.5, .16), "charcoal", .04)
    for sx in (1, -1):
        b.block((sx * .70, 1.70, .74), (.06, 3.4, .42), "teal", .02); b.block((sx * .71, 1.70, .96), (.09, 3.46, .06), "mustard", .02)
        for y in (.75, 2.70): wheel(b, sx * .60, y, .26, .14, "gold", n=16)
        for y in (.10, 1.70, 3.30): b.block((sx * .66, y, 1.55), (.07, .07, 1.25), "gold", .015)
        for i in range(14): b.shape([(-.115, 0), (.115, 0), (0, -.17)], "cream" if i % 2 else "red", lambda y, z, o=0, i=i, sx=sx: (sx * (.80 + o), .19 + i * .2325 + sx * y, 2.16 + z))
    for y in (.02, 3.38): b.block((0, y, .74), (1.42, .06, .42), "teal", .02)
    b.rings([[(x, y, z) for x, z in ((-.80, 2.15), (-.55, 2.28), (0, 2.34), (.55, 2.28), (.80, 2.15))] for y in (-.05, 3.45)], "red", W, level=0)
    for y in (.62, 1.72, 2.82): b.block((0, y, .80), (1.25, .42, .10), "wood", .03); b.block((0, y + .22, 1.10), (1.25, .07, .50), "wood", .025, Matrix.Rotation(math.radians(-8), 4, "X"))
    for s in (1, -1): b.text("ZOO EXPRESS", .30, "cream", side(s * .7315, s, 1.70, .74), 1)


def sign_zoo(b):
    """Entrance arch, 7 m wide and 4.6 m tall; 5 m clear between the posts."""
    for s in (1, -1):
        b.tube([(s * 2.85, 0, 0), (s * 2.85, 0, 3.9)], [.24, .20], "wood", W, 12, level=0)
        for z in (.5, 1.9, 3.3): loop(b, [(.20, z - .06), (.265, z - .04), (.265, z + .04), (.20, z + .06)], "tan", (s * 2.85, 0, 0), None, 16)
        b.block((s * 2.85, 0, .10), (.80, .80, .20), "steel", .05)
        for i in range(6): a = i * 1.047; leaf(b, [(s * 2.85, 0, .20), (s * 2.85 + .35 * math.cos(a), .35 * math.sin(a), .62), (s * 2.85 + .66 * math.cos(a), .66 * math.sin(a), .48)], .09, "leaf" if i % 2 else "leaf_dark")
    b.rings([[(3.35 * math.sin(a) * k, y, 2.85 + z * math.cos(a)) for a, k, z in [(-1.12 + 2.24 * i / 14, 1.0, 1.75) for i in range(15)] + [(1.12 - 2.24 * i / 14, .97, .80) for i in range(15)]] for y in (-.09, .09)], "wood_dark", W, level=0)
    for i, ch in enumerate("POCKET ZOO"):
        a = -.80 + i * .178
        for f, s in ((-.10, 1), (.10, -1)): b.text(ch, .72, "mustard" if i % 2 else "cream", lambda x, z, o=0, a=a, f=f, s=s: (s * (3.30 * math.sin(a) + x * math.cos(a) + z * math.sin(a)), f - s * (o + .004), 2.85 + 1.27 * math.cos(a) - x * math.sin(a) * .55 + z), 1)
    for s in (1, -1): b.ball((s * 2.85, 0, 3.98), .27, "mustard", W, 14, 9)


def zoo_rock(b, light=False, main="steel", dark="grey", moss=None):
    """A heap of boulders, about 2.6 x 2 m and 1.5 m tall."""
    for i, (x, y, r, h) in enumerate(((0, .1, .95, 1.5), (.85, -.15, .62, .95), (-.82, .15, .66, 1.05), (.30, -.62, .46, .55), (-.45, -.60, .42, .42))): crag(b, x, y, -.05, r, h, dark if i % 2 else main, i * 5 + 2, 6 if light else 9)
    if moss and not light:
        for i, (x, y, z, r) in enumerate(((0, .1, 1.42, .42), (.85, -.15, .88, .30), (-.82, .15, .98, .32))): blob(b, (x, y, z), r, moss, i * 7, .2, 11, 6, .32)


# ------------------------------------------------------------------ ski lodge
def ski_sled(b):
    """A long sledge, nose at -Y: 1 x 2.9 m."""
    for s in (1, -1):
        run = curve([(s * .40, 1.35, .05), (s * .40, .2, .03), (s * .40, -.9, .04), (s * .38, -1.34, .22), (s * .34, -1.42, .52), (s * .30, -1.22, .66)], 4)
        pipe(b, run, .030, "steel", 8); pipe(b, [(p[0], p[1], p[2] + .055) for p in run], .036, "red", 8)
        for y in (-.75, .1, .95): b.tube([(s * .40, y, .07), (s * .36, y, .34)], .028, "wood_dark", W, 8, level=0)
        b.block((s * .36, .12, .35), (.07, 2.35, .06), "wood_dark", .02); b.tube([(s * .43, .30, .40), (s * .47, .42, .66), (s * .47, 1.15, .66), (s * .43, 1.22, .40)], .022, "red", W, 7, level=0)
    for i in range(6): b.block((-.30 + i * .12, .12, .395), (.105, 2.45, .035), "wood" if i % 2 else "tan", .012)
    for y in (-.75, .95): b.block((0, y, .345), (.80, .09, .05), "wood_dark", .015)
    b.tube([(-.30, -1.22, .70), (.30, -1.22, .70)], .036, "red", W, 8, level=0)
    b.block((0, .62, .46), (.62, .95, .10), "red_dark", .04); b.block((0, 1.18, .72), (.72, .09, .62), "wood", .04, Matrix.Rotation(math.radians(-12), 4, "X")); b.block((0, 1.12, .74), (.58, .06, .48), "red_dark", .025, Matrix.Rotation(math.radians(-12), 4, "X"))
    b.tube(curve([(-.30, -1.18, .70), (-.22, -.6, .62), (0, -.30, .60), (.22, -.6, .62), (.30, -1.18, .70)], 5), .013, "cream", W, 6, level=0)
    b.block((0, -.62, .52), (.50, .36, .22), "teal", .06); b.block((0, -.62, .52), (.06, .375, .235), "leather", .015); b.turned([(.055, .66), (.06, .68), (.06, .80), (.04, .84)], "charcoal", 12, (.0, -1.10, -.0)); b.ball((0, -1.10, .755), (.066, .066, .05), GLOW, W, 12, 7)
    b.text("WHEEE", .19, "cream", back(1.245, 0, .74), 1)


def ski_rack(b):
    """2.2 m of skis and poles along X, 2 m tall."""
    b.block((0, .16, .06), (2.3, .50, .12), "wood_dark", .02); b.block((0, .30, 1.15), (2.3, .06, .12), "wood", .015); b.block((0, .30, .55), (2.3, .06, .10), "wood", .015)
    for s in (1, -1): b.block((s * 1.10, .30, .78), (.09, .09, 1.50), "wood", .015)
    for i, c in enumerate(("red", "teal", "mustard", "navy", "orange")):
        for k in (-1, 1):
            x = -.86 + i * .43 + k * .058; h = 1.86 + .06 * ((i * 3) % 4)
            pts = [(0, .10), (.35, .13), (1.1, .205), (1.6, .235), (h - .10, .245), (h, .19), (h + .07, .10)]
            b.rings([[(x + sx * w, y + sy * .010, z + .12) for sx, sy in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for (z, y), w in zip(pts, (.044, .042, .036, .040, .046, .036, .008))], c, W, level=0)
            b.block((x, .150, .98), (.070, .060, .26), "ink", .015)
        x = -.645 + i * .43
        if i < 4: b.tube([(x, .05, .13), (x, .235, 1.32)], .010, "steel", W, 6, level=0); b.tube([(x, .222, 1.24), (x, .246, 1.40)], .018, "ink", W, 7, level=0); b.turned([(.045, 0), (.045, .012)], "ink", 12, (x, .062, .21))


def ski_gondola(b):
    """A lift cabin, 1.7 m wide. Its floor is at z = 0 and the cable passes at 4.1 m."""
    b.rings([[(x * k, y * k, z) for x, y in ((.85, -.62), (.85, .62), (.62, .85), (-.62, .85), (-.85, .62), (-.85, -.62), (-.62, -.85), (.62, -.85))] for k, z in ((.80, 0), (.95, .10), (1.0, .30), (1.0, .95), (.985, 1.0), (.95, 1.75), (.90, 1.92), (.70, 2.06))], lambda r, k: "glass" if r == 4 else "charcoal" if r == 0 else "red", W, level=0)
    for x, y in ((.85, -.62), (.85, .62), (.62, .85), (-.62, .85), (-.85, .62), (-.85, -.62), (-.62, -.85), (.62, -.85)): b.tube([(x * .985, y * .985, .98), (x * .95, y * .95, 1.77)], .035, "red", W, 6, level=0)
    b.block((0, 0, .72), (1.76, 1.28, .10), "cream", .03); b.block((0, 0, .72), (1.28, 1.76, .10), "cream", .03); b.block((0, -.862, .82), (.05, .03, 1.5), "charcoal", .01); b.text("9", .34, "cream", front(-.862, .34, .46), 2); b.text("9", .34, "cream", back(.862, .34, .46), 2)
    b.block((0, 0, 2.12), (.60, .60, .14), "charcoal", .04); pipe(b, curve([(0, 0, 2.15), (0, .30, 2.6), (0, .34, 3.5), (0, 0, 4.0)], 4), .055, "steel", 9); b.block((0, 0, 4.03), (.80, .16, .20), "charcoal", .05)
    for s in (1, -1): b.turned([(.11, -.04), (.13, -.03), (.09, 0), (.13, .03), (.11, .04)], "ink", 16, (s * .26, 0, 4.18), AY)


def ski_pylon(b):
    """Lift tower, 9 m tall. The cables run along Y at x = -2.2 and 2.2, 8.7 m up."""
    b.turned([(.55, 0), (.55, .25), (.34, .30), (.26, 8.4), (.20, 8.6)], "steel", 20); b.block((0, 0, 8.45), (4.9, .30, .30), "red", .06)
    for s in (1, -1):
        b.tube([(s * .2, 0, 7.4), (s * 1.6, 0, 8.35)], .07, "red", W, 7, level=0); b.block((s * 2.2, 0, 8.52), (.14, 1.7, .12), "charcoal", .03)
        for y in (-.70, -.25, .25, .70): b.turned([(.15, -.04), (.17, -.03), (.13, 0), (.17, .03), (.15, .04)], "ink", 14, (s * 2.2, y, 8.70), AX)
        b.tube([(s * .16, -.36, .4), (s * .16, -.30, 8.2)], .020, "charcoal", W, 5, level=0)
    for i in range(18): z = .6 + i * .42; b.tube([(-.16, -.355 + z * .007, z), (.16, -.355 + z * .007, z)], .015, "charcoal", W, 5, level=0)
    b.block((0, -.40, 3.2), (.62, .05, .62), "mustard", .02); b.text("9", .44, "ink", front(-.428, 0, 3.2), 1)


def ski_fireplace(b):
    """A stone fireplace, open on two sides, for the middle of a hall: 3.2 x 1.8 m, chimney to 5.4 m."""
    b.block((0, 0, .11), (3.5, 2.2, .22), "grey", .05)
    k = 0
    for j in range(5):
        for s in (1, -1):
            for y in (-.42, .42):
                k += 1; b.block((s * (1.22 + .03 * noise(k)), y + (.10 if j % 2 else -.10) * (1 if y > 0 else 1) * .5, .40 + j * .335), (.70 + .08 * noise(k, 1), .80 + .05 * noise(k, 2), .325), ("steel", "grey", "hair_grey", "steel")[k % 4], .07)
    b.block((0, 0, 2.02), (3.5, 2.05, .24), "wood_dark", .05)
    rows = [(1.45, .82, 2.14), (1.35, .78, 2.7), (.72, .58, 3.4), (.66, .54, 5.4)]
    b.rings([[(x * w, y * d, z) for x, y in ((1, -1), (1, 1), (-1, 1), (-1, -1))] for w, d, z in rows], "hair_grey", W, level=0)
    for i in range(46):
        s, u = (1 if i % 2 else -1), noise(i, 3) * 2 - 1; z = 2.36 + 2.9 * ((i // 2) / 23)
        w, d = (1.40, .80) if z < 2.75 else (1.35 - (z - 2.7) * .9, .78 - (z - 2.7) * .28) if z < 3.4 else (.69, .56); w = max(w, .66)
        b.plain((u * w * .72, s * d, z), (.44, .10, .20), ("steel", "grey", "tile_b")[i % 3])
    for i, (x, y, a) in enumerate(((-.20, -.18, .25), (.22, -.16, -.3), (0, .20, .05), (.02, 0, .9))): d = Vector((math.cos(a) * .48, math.sin(a) * .48, 0)); c = Vector((x, y, .34 + (.15 if i == 3 else 0))); b.tube([c - d, c + d], .095, "brown", W, 10, level=0); [b.ball(c + d * q, (.10, .10, .085), "tan", W, 9, 6) for q in (1, -1)]
    for i, (x, y, h, r) in enumerate(((0, 0, .95, .20), (-.26, .06, .66, .15), (.27, -.05, .72, .15), (.10, .20, .50, .11), (-.12, -.20, .50, .11))): b.turned([(r * .55, .36), (r, .52), (r * .8, .36 + h * .5), (r * .3, .36 + h * .85), (.005, .36 + h)], "orange" if i % 2 else GLOW, 10, (x, y, 0))
    for s in (1, -1): b.tube([(-.62, s * .60, .24), (-.62, s * .60, .50), (.62, s * .60, .50), (.62, s * .60, .24)], .022, "ink", W, 6, level=0)
    for x, c in ((-1.2, "red"), (-.75, "leaf_dark"), (.8, "red")): b.block((x, -1.055, 1.70), (.16, .05, .36), c, .02); b.block((x + .05, -1.065, 1.55), (.24, .055, .12), c, .025); b.block((x, -1.06, 1.88), (.18, .065, .08), "white", .02)
    b.turned([(.055, 2.14), (.07, 2.16), (.07, 2.32), (.055, 2.36)], "gold", 14, (.0, -.88, 0)); b.turned([(.04, 2.14), (.09, 2.22), (.05, 2.36), (.06, 2.44)], "teal", 16, (-1.35, -.90, 0)); b.turned([(.04, 2.14), (.09, 2.22), (.05, 2.36), (.06, 2.44)], "teal", 16, (1.4, .90, 0))


def ski_snowman(b):
    """1.9 m tall with its hat."""
    for z, r in ((.42, .50), (1.02, .37), (1.45, .25)): blob(b, (0, 0, z), r, "white", int(z * 10), .05, 20, 13, .92)
    b.tube([(0, -.24, 1.46), (0, -.36, 1.45), (0, -.50, 1.42)], [.045, .032, .006], "orange", W, 10, level=0)
    for s in (1, -1):
        b.ball((s * .09, -.215, 1.54), .028, "ink", W, 9, 6)
        b.tube([(s * .32, 0, 1.12), (s * .62, -.05, 1.28), (s * .82, -.08, 1.50)], [.024, .020, .012], "brown", W, 7, level=0); b.tube([(s * .66, -.055, 1.32), (s * .84, -.10, 1.33)], [.014, .008], "brown", W, 6, level=0)
    for i in range(5): a = -.6 + i * .3; b.ball((.12 * math.sin(a), -.238 + .02 * abs(a), 1.375 - .035 * math.cos(a * 1.6)), .016, "ink", W, 7, 5)
    for z in (.88, 1.02, 1.16): b.ball((0, -.355 + abs(z - 1.02) * .10, z), .030, "ink", W, 9, 6)
    loop(b, [(.17, 1.20), (.255, 1.21), (.265, 1.28), (.19, 1.30)], "red", (0, 0, 0), None, 22); b.block((.15, -.335, 1.06), (.12, .07, .36), "red", .02, Matrix.Rotation(math.radians(-14), 4, "X")); b.block((.15, -.362, .93), (.125, .075, .05), "cream", .015, Matrix.Rotation(math.radians(-14), 4, "X"))
    b.turned([(.29, 1.63), (.30, 1.65), (.19, 1.665), (.175, 1.90), (.16, 1.92)], "ink", 22, (.02, 0, 0)); loop(b, [(.17, 1.67), (.19, 1.67), (.187, 1.73), (.17, 1.73)], "red", (.02, 0, 0), None, 22)


def pine_snow(b, light=False):
    """The pine tree, with snow lying on every branch."""
    b.tube([(0, 0, 0), (0, 0, 1.4)], .16, "brown", W, 7, level=0)
    n, t = (10, 4) if light else (18, 5)
    for j in range(t):
        k = j / t; r, z, h = 1.55 * (1 - k * .82), .85 + 4.6 * k, 1.75 * (1 - k * .45)
        for q, (c, up, w) in enumerate((("leaf_dark" if j % 2 else "leaf", 0, 1.0), ("white", .09, .86))):
            if light and q: rs = ((r * .80, .18), (r * .50, h * .52), (.03, h + .08))
            else: rs = ((r * .35, .10), (r, 0), (r * .55, h * .45), (.03, h)) if not q else ((r * .80, .12), (r * .86, .12), (r * .52, h * .47), (.03, h + .06))
            b.rings([[(rr * (1 - .16 * (i % 2)) * math.cos(a), rr * (1 - .16 * (i % 2)) * math.sin(a), z + zz - (.16 * r * (1 if not q else .75) if i % 2 and rr > .3 * r else 0)) for i, a in ((i, 2 * math.pi * (i + j * .5) / n) for i in range(n))] for rr, zz in rs], c, W, level=0)


def ski_moose(b):
    """A moose head for on the wall (y = 0), 1.5 m wide. It looks surprised."""
    b.rings([[(x * k, y, z * k) for x, z in circle(.34, 20, 0, 0, .44)][::-1] for k, y in ((1.0, 0), (1.0, -.04), (.90, -.07))], "wood_dark", W, level=0)
    limb(b, [(0, -.05, -.04), (0, -.28, .04), (0, -.42, .14)], [.24, .20, .17], "brown", 16); b.ball((0, -.50, .16), (.17, .20, .18), "brown", W, 16, 10); b.ball((0, -.72, .04), (.145, .22, .135), "tan", W, 16, 10, Matrix.Rotation(math.radians(18), 4, "X"))
    for s in (1, -1):
        b.ball((s * .12, -.60, .24), .050, "white", W, 11, 7); b.ball((s * .125, -.645, .245), .022, "ink", W, 8, 6); b.ball((s * .06, -.925, .03), (.026, .018, .020), "ink", W, 8, 5); b.ball((s * .24, -.42, .24), (.12, .04, .055), "brown", W, 10, 7, Matrix.Rotation(s * -.4, 4, "Y"))
        pipe(b, curve([(s * .08, -.46, .30), (s * .26, -.44, .42), (s * .50, -.40, .44), (s * .70, -.38, .62)], 4), [.035] * 8 + [.036, .034, .030, .024, .014], "cream", 9); b.ball((s * .50, -.40, .50), (.17, .035, .09), "cream", W, 12, 7, Matrix.Rotation(s * -.25, 4, "Y"))
        for i in range(4): x = .34 + i * .095; b.tube([(s * x, -.41, .50), (s * (x + .02), -.44, .72 + .04 * (i % 2))], [.024, .008], "cream", W, 7, level=0)
    b.ball((0, -.64, -.16), (.05, .04, .10), "brown", W, 9, 6)


# ------------------------------------------------------------------ arctic station
def ice_igloo(b):
    """5 m across, 2.5 m tall, hollow. The way in is 1.7 m wide and faces -Y."""
    R, T = 2.45, .28
    k = 0
    rows = [0, .24, .46, .67, .88, 1.08, 1.28, math.pi / 2]
    for j in range(7):
        a0, a1 = rows[j], rows[j + 1]; n = max(5, round(20 * math.cos(a0)))
        for i in range(n):
            t0 = 2 * math.pi * (i + (j % 2) * .5) / n; t1 = t0 + 2 * math.pi / n; mid = (t0 + t1) / 2; k += 1
            d = abs((mid + math.pi / 2 + math.pi) % (2 * math.pi) - math.pi)
            if j < 4 and d < (.36 if j < 3 else .20): continue
            g = .012; o = .02 * noise(k)
            P = lambda r, a, t: (r * math.cos(a) * math.cos(t), r * math.cos(a) * math.sin(t), (r + (.10 if a else 0)) * math.sin(a) if a else 0)
            if j == 6: P = lambda r, a, t: (r * math.cos(a) * math.cos(t), r * math.cos(a) * math.sin(t), (r + .10) * math.sin(a))
            top_ = min(a1, 1.50)
            b.rings([[P(r, a0 + (g if j else 0), t0 + g), P(r, a0 + (g if j else 0), t1 - g), P(r, top_ - g, t1 - g), P(r, top_ - g, t0 + g)] for r in (R - T, R + o)], ("white", "white", "eye", "glass")[int(noise(k, 4) * 3.5)], W, level=0)
    b.rings([[(r * math.cos(t), r * math.sin(t), z) for t in [2 * math.pi * i / 24 for i in range(24)]] for r, z in ((1.30, 1.96), (.9, 2.24), (.30, 2.40), (.01, 2.42))], "white", W, level=0)
    # The tunnel
    for q in range(3):
        y1 = -1.95 - q * .50; y0 = y1 - .48
        for i in range(8):
            u, v = math.pi * i / 8 + .012, math.pi * (i + 1) / 8 - .012
            S = lambda r, a: (r * math.cos(a), max(0, .85 * 0 + r * 1.55 * math.sin(a)))
            b.rings([[(S(.88, u)[0], y, S(.88, u)[1]), (S(1.12, u)[0], y, S(1.10, u)[1]), (S(1.12, v)[0], y, S(1.10, v)[1]), (S(.88, v)[0], y, S(.88, v)[1])] for y in (y0, y1)], "white" if (i + q) % 3 else "glass", W, level=0)


def ice_snowcat(b):
    """Tracked snow vehicle, nose at -Y: 2.5 wide, 4.9 long, 2.7 tall."""
    p = "orange"
    for s in (1, -1):
        track = [(-1.95, .62), (-1.70, .16), (-1.45, .04), (1.45, .04), (1.75, .16), (1.95, .62), (1.70, .84), (-1.70, .84)]
        extrude(b, track, s * .92 - .32, s * .92 + .32, "ink", .02)
        for i in range(13): y = -1.44 + i * .24; b.plain((s * .92, y, .035), (.70, .07, .07), "charcoal"); b.plain((s * .92, y, .845), (.70, .07, .05), "charcoal")
        for y in (-1.35, -.68, 0, .68, 1.35): b.turned([(.26, -.03), (.29, -.02), (.29, .02), (.26, .03)], "steel", 20, (s * 1.245, y, .42), AX); b.turned([(.09, -.05), (.09, .05)], "charcoal", 12, (s * 1.25, y, .42), AX)
        b.block((s * .95, 0, .95), (.72, 3.7, .08), "charcoal", .025); b.ball((s * .62, -2.02, 1.08), (.13, .06, .13), GLOW, W, 14, 8); b.turned([(.085, 0), (.095, .06), (.06, .10)], GLOW, 12, (s * .55, -1.33, 2.56), Matrix.Rotation(math.radians(90), 4, "X"))
    b.block((0, 0, .90), (1.35, 3.8, .55), p, .10); b.block((0, -1.55, 1.18), (1.50, .95, .50), p, .12)
    extrude(b, [(-1.30, 1.10), (-1.05, 2.30), (.62, 2.38), (.72, 1.10)], -.90, .90, p, .06)
    extrude(b, [(-1.345, 1.48), (-1.165, 2.18), (-1.02, 2.18), (-1.02, 1.48)], -.76, .76, "ink", .03)
    for s in (1, -1): b.block((s * .905, -.55, 1.82), (.04, .72, .62), "ink", .015); b.block((s * .905, .28, 1.82), (.04, .56, .62), "ink", .015); b.block((s * .925, -.12, 1.35), (.03, .14, .04), "steel", .01)
    b.block((0, -.24, 2.42), (1.72, 1.62, .09), "white", .035); b.block((0, -1.28, 2.56), (1.3, .08, .08), "charcoal", .02)
    b.block((0, 1.35, 1.18), (1.75, 1.15, .12), "charcoal", .03)
    for x in (-.83, .83): b.block((x, 1.38, 1.42), (.06, 1.15, .08), "steel", .02); b.block((x, 1.90, 1.32), (.06, .06, .28), "steel", .015); b.block((x, .88, 1.32), (.06, .06, .28), "steel", .015)
    b.block((-.35, 1.32, 1.55), (.80, .80, .62), "teal", .06); b.block((-.35, 1.32, 1.55), (.10, .82, .64), "leather", .02); b.turned([(.20, 1.24), (.22, 1.26), (.22, 1.80), (.20, 1.82)], "red", 18, (.48, 1.55, 0)); b.turned([(.20, 1.24), (.22, 1.26), (.22, 1.80), (.20, 1.82)], "mustard", 18, (.48, 1.06, 0))
    # Plough
    b.rings([[(x, y, z) for y, z in ((-2.36, .10), (-2.22, .10), (-2.10, .42), (-2.20, .86), (-2.34, .86), (-2.24, .42))] for x in (-1.25, 1.25)], "steel", W, level=0)
    for s in (1, -1): b.tube([(s * .5, -2.15, .42), (s * .5, -1.70, .62)], .055, "charcoal", W, 8, level=0)
    b.text("ZERO", .30, "white", front(-2.032, 0, 1.20), 1); b.tube([(.75, .55, 2.40), (.80, .62, 3.3)], [.014, .006], "ink", W, 5, level=0); b.turned([(.09, 2.47), (.09, 2.52), (.07, 2.64), (.03, 2.68)], "red", 14, (-.45, .25, 0))


def ice_radar(b):
    """A dish on a lattice tower, 7.5 m tall, looking up towards -Y."""
    for sx in (1, -1):
        for sy in (1, -1): b.tube([(sx * 1.05, sy * 1.05, 0), (sx * .55, sy * .55, 4.2)], .075, "steel", W, 8, level=0); b.block((sx * 1.05, sy * 1.05, .08), (.40, .40, .16), "grey", .03)
    for j in range(3):
        z0, z1 = .15 + j * 1.35, 1.45 + j * 1.35; w0, w1 = 1.05 - .5 * z0 / 4.2, 1.05 - .5 * z1 / 4.2
        for s in (1, -1):
            b.tube([(-w0, s * w0, z0), (w1, s * w1, z1)], .035, "red" if j % 2 else "steel", W, 6, level=0); b.tube([(s * w0, w0, z0), (s * w1, -w1, z1)], .035, "red" if j % 2 else "steel", W, 6, level=0)
            b.tube([(-w1, s * w1, z1), (w1, s * w1, z1)], .035, "steel", W, 6, level=0); b.tube([(s * w1, -w1, z1), (s * w1, w1, z1)], .035, "steel", W, 6, level=0)
    b.block((0, 0, 4.28), (1.5, 1.5, .16), "charcoal", .04); b.turned([(.40, 4.36), (.40, 4.60), (.24, 4.70), (.24, 5.1)], "grey", 20)
    m = Matrix.Rotation(math.radians(52), 4, "X"); at = Vector((0, .05, 5.45))
    b.turned([(.20, -.40), (.32, -.20), (1.0, .06), (1.60, .42), (1.95, .80), (1.98, .84), (1.92, .84), (1.55, .50), (.96, .16), (.02, .0)], lambda r, k: "white" if r < 6 else "tile_a", 36, at, m)
    for i in range(3): a = i * 2.094 + .5; b.tube([at + m @ Vector((1.35 * math.cos(a), 1.35 * math.sin(a), .36)), at + m @ Vector((.08 * math.cos(a), .08 * math.sin(a), 1.55))], .03, "steel", W, 6, level=0)
    b.turned([(.10, 1.42), (.14, 1.48), (.14, 1.66), (.06, 1.74)], "red", 16, at, m)
    for s in (1, -1): b.block((s * .30, .12, 5.0), (.10, .34, .40), "charcoal", .03)


def ice_spire(b, light=False):
    """A wall of broken ice, 3.4 m along X, up to 3.6 m tall."""
    n = 5 if light else 7
    for i, (x, y, r, h, l) in enumerate(((-1.15, .05, .62, 2.5, -.06), (-.35, .10, .72, 3.5, .03), (.55, .05, .66, 2.9, .05), (1.25, 0, .55, 2.1, .08), (-.75, -.42, .42, 1.3, -.1), (.15, -.50, .46, 1.6, .06), (.95, -.42, .38, 1.0, .12))):
        if light and i > 4: break
        crag(b, x, y, -.05, r, h, ("glass", "white", "shirt_blue", "white", "white", "glass", "shirt_blue")[i], i * 9 + 4, n, l, .22)
    if not light: b.ball((0, 0, .02), (1.75, .85, .30), "white", W, 18, 7)


def ice_dome(b):
    """The frame of a glass dome, 11 m across and 5.2 m tall, open 2.4 m wide towards -Y."""
    n, R = 12, 5.5
    P = lambda a, t: (R * math.cos(a) * math.cos(t), R * math.cos(a) * math.sin(t), .5 + 4.7 * math.sin(a))
    lat = (0, .42, .84, 1.24); T = lambda i, j: 2 * math.pi * (i + .5 + (j % 2) * .5) / n - math.pi / 2
    for j in range(4):
        for i in range(n):
            door = j == 0 and i == n - 1
            if not door: b.tube([P(lat[j], T(i, j)), P(lat[j], T(i + 1, j))], .055, "white", W, 6, level=0)
            b.ball(P(lat[j], T(i, j)), .085, "steel", W, 8, 6)
            if j < 3:
                o = 0 if j % 2 else -1
                for q in (0, 1):
                    if j == 0 and (i, q) in ((n - 1, 1), (0, 0)): continue        # the way in
                    b.tube([P(lat[j], T(i, j)), P(lat[j + 1], T(i + o + q, j + 1))], .045, "white", W, 6, level=0)
            else: b.tube([P(lat[j], T(i, j)), (0, 0, 5.2)], .045, "white", W, 6, level=0)
    for i in range(n):
        a, c = P(0, T(i, 0)), P(0, T(i + 1, 0))
        if i == n - 1: continue
        k = 6
        b.rings([[(a[0] * r, a[1] * r, 0), (c[0] * r, c[1] * r, 0), (c[0] * r, c[1] * r, .5), (a[0] * r, a[1] * r, .5)] for r in (.975, 1.02)], "teal" if i % 2 else "navy", W, level=0)
    b.turned([(.35, 5.12), (.42, 5.20), (.35, 5.34), (.05, 5.40)], "red", 18)
    x = P(0, T(n - 1, 0))
    for s in (1, -1): b.block((s * (abs(x[0]) - .12), x[1], 1.2), (.20, .30, 2.4), "red", .04)
    b.block((0, x[1], 2.46), (2 * abs(x[0]) + .1, .36, .20), "red", .04); b.block((0, x[1] + .45, 2.46), (2.3, .9, .08), "white", .02)
    b.text("KEEP WARM", .16, "white", front(x[1] - .184, 0, 2.46), 1)


# ------------------------------------------------------------------ jungle temple
def jun_head(b, light=False):
    """A very angry stone monkey, 2.9 m tall on its plinth. Looks to -Y."""
    n = 14 if light else 24
    b.block((0, 0, .22), (1.7, 1.5, .44), "grey", .06); b.block((0, 0, .54), (1.4, 1.25, .22), "steel", .05)
    b.block((0, .05, 1.55), (1.25, 1.05, 1.85), "steel", .28); b.block((0, -.05, 2.42), (1.40, 1.15, .42), "grey", .10); b.block((0, -.05, 2.68), (1.05, .90, .20), "steel", .06)
    b.block((0, -.56, 1.18), (.92, .34, .74), "steel", .14); b.block((0, -.735, 1.12), (.74, .06, .40), "ink", .02)
    for i in range(5):
        if light and i % 2: continue
        for s in (1, -1): b.block((-.27 + i * .135, -.755, 1.12 + s * .125), (.105, .06, .13), "cream", .025)
    for s in (1, -1):
        b.block((s * .62, .0, 1.72), (.40, .34, .62), "grey", .14) ; b.block((s * .70, -.12, 1.72), (.16, .16, .38), "charcoal", .05)
        b.turned([(.20, -.02), (.20, .05), (.15, .07)], "charcoal", n, (s * .28, -.46, 1.86), Matrix.Rotation(math.radians(90), 4, "X")); b.ball((s * .27, -.53, 1.85), (.085, .05, .085), "gold", W, 12, 7)
        b.block((s * .27, -.545, 2.06), (.50, .22, .16), "grey", .05, Matrix.Rotation(s * math.radians(-20), 4, "Y"))
    b.block((0, -.66, 1.56), (.26, .20, .14), "grey", .05); b.shape(burst(.14, 8, .5), "gold", front(-.63, 0, 2.43))
    if light: return
    for i, (x, y, z, r) in enumerate(((.45, .2, 2.76, .26), (-.55, -.30, .62, .22), (.62, -.45, .42, .26), (-.50, .1, 2.62, .20), (-.72, -.55, .42, .18))): blob(b, (x, y, z), r, "leaf_dark" if i % 2 else "olive", i * 5, .2, 10, 6, .35)
    for x, l in ((.50, .9), (-.42, .5), (.58, .55)): b.tube([(x, -.64, 2.55), (x + .03, -.68, 2.3), (x, -.68, 2.55 - l)], .018, "leaf", W, 5, level=0)


def jun_gate(b):
    """The way into the temple: a stone monkey face, 8 m wide and 6 m tall. The mouth is 3 m wide and 3.1 m high."""
    for s in (1, -1):
        for j in range(4): b.block((s * (2.62 + .06 * noise(j, s)), 0, .40 + j * .80), (2.15, 1.5 - .05 * j, .78), "steel" if j % 2 else "hair_grey", .09)
        b.block((s * 3.55, .05, 1.0), (.95, 1.3, 2.0), "grey", .12); b.block((s * 3.45, .1, 4.05), (1.15, .75, 1.65), "grey", .30); b.block((s * 3.45, -.24, 4.05), (.62, .20, 1.0), "charcoal", .09)
        b.turned([(.72, -.04), (.72, .10), (.60, .16)], "charcoal", 28, (s * 1.18, -.78, 4.55), Matrix.Rotation(math.radians(90), 4, "X")); b.ball((s * 1.12, -.93, 4.50), (.34, .16, .34), "gold", W, 20, 11); b.ball((s * 1.05, -1.06, 4.44), (.13, .07, .15), "ink", W, 12, 8)
        b.block((s * 1.16, -.90, 5.28), (1.75, .55, .42), "grey", .12, Matrix.Rotation(s * math.radians(-15), 4, "Y"))
    b.block((0, 0, 3.62), (6.4, 1.5, .85), "steel", .12); b.block((0, 0, 4.72), (5.6, 1.45, 1.7), "hair_grey", .30); b.block((0, .05, 5.72), (4.7, 1.3, .55), "steel", .14)
    b.block((0, -.92, 3.95), (1.05, .45, .50), "grey", .14)
    for s in (1, -1): b.ball((s * .24, -1.13, 3.90), (.12, .06, .10), "ink", W, 10, 7)
    for i in range(6): x = -1.25 + i * .5; b.rings([[(x + q * w, -.62 + e * d, z) for q, e in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for w, d, z in ((.21, .14, 3.24), (.19, .13, 2.98), (.05 if i in (0, 5) else .15, .05, 2.62 if i in (0, 5) else 2.82))], "cream", W, level=0)
    b.shape(burst(.36, 10, .55), "gold", front(-.612, 0, 5.72)); b.ball((0, -.62, 5.72), (.16, .05, .16), "red_dark", W, 14, 8)
    for i, (x, y, z, r) in enumerate(((-1.7, 0, 6.0, .55), (.9, .1, 6.05, .48), (2.9, 0, 5.0, .55), (-3.5, .1, 4.95, .50), (3.7, -.2, 2.1, .45), (-3.7, -.3, 2.1, .38))): blob(b, (x, y, z), r, "leaf_dark" if i % 2 else "olive", i * 5, .2, 14, 7, .35)
    for i, (x, l) in enumerate(((-2.35, 1.9), (-1.95, 1.0), (2.2, 2.4), (2.55, 1.3), (1.75, .8))):
        b.tube([(x, -.76, 6.0 - .55), (x + .06, -.86, 5.2), (x - .03, -.84, 5.45 - l)], .030, "leaf", W, 6, level=0)
        for k in range(4): z = 5.2 - l * k / 4.2; leaf(b, [(x, -.85, z), (x + (.18 if k % 2 else -.18), -.95, z + .03), (x + (.32 if k % 2 else -.32), -.93, z - .12)], .06, "leaf_dark" if k % 2 else "leaf")


def jun_torch(b):
    """A stone fire bowl on a post, 1.7 m tall."""
    b.block((0, 0, .08), (.46, .46, .16), "grey", .03); b.turned([(.14, .16), (.10, .30), (.10, 1.05), (.16, 1.15)], "steel", 12); loop(b, [(.09, .60), (.125, .62), (.125, .70), (.09, .72)], "gold", n=14)
    b.turned([(.12, 1.12), (.30, 1.26), (.33, 1.36), (.28, 1.36), (.24, 1.28)], "charcoal", 18)
    for i, (x, y, h, r) in enumerate(((0, 0, .46, .15), (-.12, .04, .28, .10), (.12, -.04, .32, .10), (.02, .13, .24, .08), (0, -.12, .24, .08))): b.turned([(r * .6, 1.28), (r, 1.36), (r * .7, 1.28 + h * .55), (r * .25, 1.28 + h * .85), (.004, 1.28 + h)], "orange" if i % 2 else GLOW, 9, (x, y, 0))


def jun_altar(b):
    """Where the golden banana lies: 1.3 x 0.8 m, its top at 1.05 m."""
    b.block((0, 0, .10), (1.6, 1.1, .20), "grey", .03); b.block((0, 0, .54), (1.05, .62, .72), "steel", .06); b.block((0, 0, .96), (1.3, .80, .16), "hair_grey", .03); b.block((0, 0, 1.040), (1.12, .64, .02), "red_dark", .006)
    for s in (1, -1):
        for y in (-.30, .30): b.block((s * .50, y, .54), (.16, .12, .74), "gold", .02)
        b.shape(burst(.17, 10, .55), "gold", front(-.312, s * .24, .56)) ; b.shape(circle(.06, 12), "red_dark", front(-.314, s * .24, .56))
    b.block((0, -.405, .96), (1.1, .02, .05), "gold", .006); b.block((0, .405, .96), (1.1, .02, .05), "gold", .006)


def jun_vines(b, light=False):
    """A curtain of vines, 3 m along X. It hangs from 3.2 m down to the ground, so somebody can stand behind it."""
    b.tube([(-1.5, 0, 3.15), (-.5, .05, 3.05), (.5, -.05, 3.10), (1.5, 0, 3.15)], .07, "leaf_dark", W, 7, level=0)
    n = 8 if light else 17
    for i in range(n):
        x = -1.42 + 2.84 * i / (n - 1); y = .10 * math.sin(i * 2.3); l = 2.95 - 1.1 * noise(i, 2) * (1 if i % 3 == 0 else .3)
        pts = [(x + .04 * math.sin(i + k), y + .05 * math.cos(i * 2 + k), 3.12 - l * k / 4) for k in range(5)]; b.tube(pts, .016, "leaf", W, 4, level=0)
        for k in range(5 if light else 10):
            t = (k + noise(i, k)) / (5.2 if light else 10.4); z = 3.05 - l * t; s = 1 if (k + i) % 2 else -1; w = (.10 if light else .068)
            leaf(b, [(x, y, z), (x + s * .13, y - .09, z + .02), (x + s * .23, y - .11 if k % 3 else y + .10, z - .16)], w, ("leaf", "leaf_dark", "olive")[(i + k * 2) % 3])


def jun_raft(b):
    """A raft of logs and barrels, bow at -Y: 2.4 x 4.2 m, with a sail made of leaves. It lies in the water at z = 0."""
    for i in range(7):
        x = -1.02 + i * .34; l = 1.95 + .16 * noise(i); b.turned([(.12, -l), (.165, -l + .03), (.17, 0), (.165, l - .03), (.12, l)], "wood" if i % 2 else "tan", 12, (x, 0, .14), AY)
        for s in (1, -1): b.turned([(.10, -.004), (.10, .004)], "cream", 10, (x, s * (l + .002), .14), AY)
    for y in (-1.35, 0, 1.35): b.tube([(-1.22, y, .36), (1.22, y, .36)], .065, "wood_dark", W, 9, level=0); [ring(b, .10, .022, "cream", (-1.02 + i * .34, y, .30), AX, 10, 5) for i in (0, 2, 4, 6)]
    b.tube([(0, .35, .28), (0, .35, 3.0)], [.07, .05], "wood_dark", W, 10, level=0); b.tube([(-1.0, .33, 2.80), (1.0, .33, 2.80)], .040, "wood", W, 8, level=0); b.tube([(-.95, .33, 1.05), (.95, .33, 1.05)], .035, "wood", W, 8, level=0)
    for s, o in ((-1, 0), (1, .012)): b.sheet([[(((-.90 + 1.8 * i / 10) * (1 - .05 * math.sin(j / 6 * 3.14)), .33 - .26 * math.sin(math.pi * j / 6) + o, 1.08 + 1.68 * j / 6), (0, s, 0)) for i in range(11)] for j in range(7)], "leaf", .002)
    for i in range(1, 6): b.tube([(-.88 + i * .293, .33 - .26 * math.sin(math.pi * j / 6) - .008, 1.08 + 1.68 * j / 6) for j in range(7)], .014, "leaf_dark", W, 5, level=0)
    f = lambda x, z, o=0: (x, .055 - o, 1.95 + z); b.shape(circle(.36, 22), "cream", lambda x, z, o=0: f(x, z, .012 + o)); b.tube([(.20 * math.cos(a) - .02, .035, 1.98 + .22 * math.sin(a)) for a in [-2.9 + i * .28 for i in range(9)]], [.012, .030, .042, .048, .050, .046, .038, .026, .012], "mustard", W, 8, level=0)
    b.block((-.62, 1.15, .74), (.62, .62, .62), "wood", .04); b.block((-.62, 1.15, .74), (.65, .10, .65), "wood_dark", .02); b.turned([(.24, .42), (.29, .46), (.32, .78), (.29, 1.10), (.24, 1.14)], "brown", 18, (.62, 1.20, 0))
    for z in (.58, .98): loop(b, [(.29, z - .03), (.325, z - .03), (.325, z + .03), (.29, z + .03)], "steel", (.62, 1.20, 0), None, 18)
    b.tube([(.70, -1.5, .44), (.80, 1.7, .48)], .026, "wood_dark", W, 7, level=0); b.block((.67, -1.78, .44), (.24, .62, .04), "red", .015)
    b.tube([(-.9, -1.55, .30), (-.9, -1.55, 1.10)], .035, "wood_dark", W, 7, level=0); b.block((-.9, -1.55, 1.18), (.18, .18, .24), "charcoal", .03); b.ball((-.9, -1.55, 1.18), (.115, .115, .085), GLOW, W, 12, 7)


def jun_fern(b, light=False):
    """A big jungle plant, 1.6 m tall and 2.4 m wide."""
    n = 9 if light else 16
    for i in range(n):
        a = i * 2.4; k = i / n; r, h = 1.15 - .55 * k, .75 + .85 * k; c, s = math.cos(a), math.sin(a)
        leaf(b, [(0, 0, .02), (c * r * .30, s * r * .30, h * .72), (c * r * .66, s * r * .66, h), (c * r, s * r, h * .66), (c * r * 1.08, s * r * 1.08, h * .38)], .15 if light else .11, ("leaf", "leaf_dark", "olive", "leaf")[i % 4])
        if not light and i % 3 == 0: b.tube([(c * r * .28, s * r * .28, h * .70 + .012), (c * r * .66, s * r * .66, h + .012), (c * r, s * r, h * .66 + .012)], .010, "grass", W, 4, level=0)
    if not light:
        for i in range(3): a = i * 2.1 + .4; b.tube([(.05 * math.cos(a), .05 * math.sin(a), .1), (.18 * math.cos(a), .18 * math.sin(a), 1.05)], .016, "leaf_dark", W, 5, level=0); b.turned([(.02, 0), (.07, .06), (.05, .20), (.005, .30)], "red" if i != 1 else "orange", 9, (.18 * math.cos(a), .18 * math.sin(a), 1.02))


L = (1, 1)
for _n, _f, _l in (("con_crane", con_crane, ()), ("con_dumper", con_dumper, ()), ("con_scaffold", con_scaffold, ()), ("con_pipe", con_pipe, ()), ("con_mixer", con_mixer, ()), ("con_bricks", con_bricks, ()), ("con_cone", con_cone, ()),
                   ("zoo_elephant", zoo_elephant, ()), ("zoo_giraffe", zoo_giraffe, ()), ("zoo_monkey", zoo_monkey, ()), ("zoo_flamingo", zoo_flamingo, ()), ("zoo_snake", zoo_snake, ()), ("zoo_croc", zoo_croc, ()), ("zoo_penguin", zoo_penguin, L), ("zoo_train", zoo_train, ()), ("sign_zoo", sign_zoo, ()), ("zoo_rock", zoo_rock, L),
                   ("ski_sled", ski_sled, ()), ("ski_rack", ski_rack, ()), ("ski_gondola", ski_gondola, ()), ("ski_pylon", ski_pylon, ()), ("ski_fireplace", ski_fireplace, ()), ("ski_snowman", ski_snowman, ()), ("ski_moose", ski_moose, ()), ("pine_snow", pine_snow, L),
                   ("ice_igloo", ice_igloo, ()), ("ice_snowcat", ice_snowcat, ()), ("ice_radar", ice_radar, ()), ("ice_spire", ice_spire, L), ("ice_dome", ice_dome, ()),
                   ("jun_head", jun_head, ()), ("jun_gate", jun_gate, ()), ("jun_torch", jun_torch, ()), ("jun_altar", jun_altar, ()), ("jun_vines", jun_vines, L), ("jun_raft", jun_raft, ()), ("jun_fern", jun_fern, L)):
    PROPS[_n] = (_f, _l)
PROPS["con_scaffold_net"] = (lambda b: con_scaffold(b, True), ())
PROPS["zoo_monkey_wave"] = (lambda b: zoo_monkey(b, "hair_ginger", False), ()); PROPS["zoo_flamingo_bow"] = (lambda b: zoo_flamingo(b, True), ())
PROPS["jun_rock"] = (lambda b, light=False: zoo_rock(b, light, "hair_grey", "grey", "olive"), L)
PROPS["sign_tower9"] = (lambda b: signpost(b, ("TOWER NINE", "HARD HATS ONLY", "NO SNACKING"), "mustard", "ink"), ()); PROPS["sign_jungle"] = (lambda b: signpost(b, ("TEMPLE OF BANANAS", "TURN BACK", "OR ELSE"), "tan", "red_dark"), ())
PROPS["sign_reptiles"] = (lambda b: shop_sign(b, "REPTILES", "leaf_dark", "mustard", 4.2), ()); PROPS["sign_zoocafe"] = (lambda b: shop_sign(b, "MONKEY CAFE", "orange", "cream", 4.6), ())
PROPS["sign_ski"] = (lambda b: shop_sign(b, "MOUNT MARSHMALLOW", "maroon", "cream", 8.6), ()); PROPS["sign_zero"] = (lambda b: shop_sign(b, "STATION ZERO", "navy", "orange", 5.6), ())
