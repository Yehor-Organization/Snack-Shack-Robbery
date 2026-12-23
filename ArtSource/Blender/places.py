"""Models for the mission locations: farm, petrol station, street fair, warehouse, getaway vehicles and new loot.
Loaded by props.py, which provides Prop, the placing helpers and PROPS. Metres; the front faces -Y."""

AX = Matrix.Rotation(math.radians(90), 4, "Y")       # turned shapes lie along X
AY = Matrix.Rotation(math.radians(-90), 4, "X")      # turned shapes lie along Y


def noise(i, k=0):
    return (math.sin(i * 127.1 + k * 311.7) * 43758.5453) % 1


def extrude(b, profile, x0, x1, color, inset=.03):
    """A side outline given as (y, z), stretched from x0 to x1 with softened edges."""
    n = len(profile)
    if sum(profile[i][0] * profile[(i + 1) % n][1] - profile[(i + 1) % n][0] * profile[i][1] for i in range(n)) < 0:
        profile = profile[::-1]
    cy, cz = sum(p[0] for p in profile) / n, sum(p[1] for p in profile) / n
    size = max(max(abs(p[0] - cy), abs(p[1] - cz)) for p in profile)
    ring = lambda x, i: [(x, cy + (y - cy) * (1 - i / size), cz + (z - cz) * (1 - i / size)) for y, z in profile]
    b.rings([ring(x0, inset), ring(x0 + inset, 0), ring(x1 - inset, 0), ring(x1, inset)], color, W, level=0)


def blob(b, c, r, color, seed=0, rough=.13, n=12, m=7, flat=.85):
    """A lumpy ball of leaves."""
    rs = []
    for j in range(m):
        t = math.pi * (j + .35) / (m - .3)
        rs.append([(c[0] + r * math.sin(t) * k * math.cos(a), c[1] + r * math.sin(t) * k * math.sin(a), c[2] - r * flat * math.cos(t) * (1 + rough * (noise(seed + j * 7) - .5)))
                   for a, k in ((2 * math.pi * i / n, 1 + rough * 2 * (noise(seed + i * 3 + j * 17) - .5)) for i in range(n))])
    b.rings(rs, color, W, level=0)


def crown(b, c, r, color, seed=0, rough=.13, n=12, m=7, flat=.85):
    """A ball of foliage with soft rolling lumps."""
    def at(t, a):
        k = (1 + rough * math.sin(t) * (.55 * math.sin(3 * a + seed) + .45 * math.sin(5 * a - 3 * t + seed * 1.7) + .35 * math.sin(4 * t + 2 * a + seed * .6)))
        return Vector((c[0] + r * math.sin(t) * k * math.cos(a), c[1] + r * math.sin(t) * k * math.sin(a), c[2] - r * flat * math.cos(t) * (1 + (k - 1) * .6)))
    b.rings([[tuple(at(math.pi * (j + .35) / (m - .3), 2 * math.pi * i / n)) for i in range(n)] for j in range(m)], color, W, level=0)


def leaf(b, pts, w, color):
    """A pointed strap leaf along pts."""
    rs = []
    for i, p in enumerate(pts):
        d = Vector(pts[min(i + 1, len(pts) - 1)]) - Vector(pts[max(i - 1, 0)])
        s = d.cross(Vector((0, 0, 1)))
        s = (s.normalized() if s.length > 1e-5 else Vector((1, 0, 0))) * w * max(.06, math.sin(math.pi * (.12 + .86 * i / (len(pts) - 1))))
        u = s.cross(d).normalized() * .004
        rs.append([Vector(p) + s, Vector(p) + u, Vector(p) - s, Vector(p) - u])
    b.rings(rs, color, W, level=0)


def wheel(b, x, y, r, w, hub="steel", tyre="ink", n=22):
    b.turned([(r * .62, -w / 2), (r * .94, -w / 2), (r, -w * .32), (r, w * .32), (r * .94, w / 2), (r * .62, w / 2)], tyre, n, (x, y, r), AX)
    b.turned([(r * .55, -w * .53), (r * .60, -w * .50), (r * .60, w * .50), (r * .55, w * .53)], hub, n, (x, y, r), AX)
    for s in (1, -1):
        b.turned([(r * .16, -.02), (r * .16, .02)], "charcoal", 10, (x + s * w * .53, y, r), AX)
        for i in range(5):
            a = 2 * math.pi * i / 5
            b.plain((x + s * w * .545, y + r * .36 * math.cos(a), r + r * .36 * math.sin(a)), (.012, r * .16, r * .16), "charcoal")


# ------------------------------------------------------------------ loot
def eggs(b, light=False):
    b.block((0, 0, .035), (.30, .12, .07), "grey", .012)
    b.block((0, .075, .10), (.30, .025, .13), "grey", .010)
    b.shape([(-.11, -.035), (.11, -.035), (.11, .035), (-.11, .035)], "mustard", front(.0620, 0, .10))
    b.text("EGGS", .055, "red_dark", front(.0615, 0, .10), 1)
    for i in range(6):
        for j in (-1, 1):
            c = "cream" if noise(i, j) > .45 else "tan"
            b.turned([(.008, .062), (.021, .072), (.0235, .090), (.018, .108), (.007, .119)], c, 7 if light else 14, (-.122 + i * .049, j * .027, 0))


def honey(b, light=False):
    n = 12 if light else 24
    b.turned([(.055, 0), (.066, .008), (.070, .03), (.070, .115), (.056, .137)], "orange", n)
    b.turned([(.058, .137), (.063, .139), (.063, .170), (.058, .174)], "mustard", n)
    b.turned([(.0708, .035), (.0708, .105)], "cream", n)
    f = front(-.0715, 0, .07)
    b.shape(circle(.026, 16), "mustard", f)
    b.text("BEE", .024, "ink", raise_by(f, .001), 1)


def pumpkin(b, light=False):
    n = 20 if light else 40
    rs = []
    for j in range(8):
        t = math.pi * (j + .3) / 7.6
        rs.append([(r * math.cos(a), r * math.sin(a), .125 - .125 * math.cos(t) * (1 - .12 * (1 - math.sin(t)))) for a, r in ((2 * math.pi * i / n, .165 * math.sin(t) ** .75 * (1 - .07 * abs(math.cos(5 * 2 * math.pi * i / n)) ** 3)) for i in range(n))])
    b.rings(rs, "orange", W, level=0)
    b.tube([(0, 0, .22), (.004, .004, .255), (.025, .010, .285)], .018, "leaf_dark", W, 7, level=0)
    leaf(b, [(0, 0, .25), (-.05, -.03, .265), (-.11, -.06, .235)], .035, "leaf")


def pie(b, light=False):
    n = 20 if light else 36
    b.turned([(.10, 0), (.105, .003), (.140, .045), (.146, .047), (.146, .052), (.12, .053)], "steel", n)
    b.turned([(.136, .046), (.128, .062), (.02, .070)], "red_dark", n)
    for i in range(5):
        for a in (0, 1):
            p, l = -.09 + i * .045, math.sqrt(max(0, .126 ** 2 - (-.09 + i * .045) ** 2)) * 2
            b.block((p if a else 0, 0 if a else p, .070 + a * .003), (.022, l, .010) if a else (l, .022, .010), "tan", .004)
    for i in range(n // 2):
        a = 4 * math.pi * i / n
        b.ball((.133 * math.cos(a), .133 * math.sin(a), .060), .016, "tan", W, 7, 5)


def crisps(b, light=False):
    rs = [[(a * math.copysign(abs(math.cos(t)) ** .6, math.cos(t)), d * math.sin(t), z) for t in [2 * math.pi * i / (12 if light else 20) for i in range(12 if light else 20)]] for a, d, z in ((.118, .005, 0), (.118, .008, .022), (.112, .040, .06), (.118, .058, .17), (.112, .044, .28), (.118, .008, .325), (.120, .005, .350))]
    b.rings(rs, lambda i, _: "mustard" if i in (0, 5) else "red", W, level=0)
    for g in (front(-.0595, 0, .17), back(.0595, 0, .17)):
        b.shape(burst(.080, 12, .8), "mustard", g)
        b.text("CRUNCH", .036, "red_dark", raise_by(g, .002), 1)


def soda(b, light=False):
    n = 12 if light else 22
    b.turned([(.036, 0), (.044, .010), (.044, .06), (.040, .085), (.044, .11), (.044, .17), (.030, .215), (.016, .245), (.016, .262)], "maroon", n)
    b.turned([(.018, .262), (.018, .284)], "cream", n)
    b.turned([(.0445, .108), (.0445, .168)], "cream", n)
    b.text("FIZZ", .032, "red", front(-.0455, 0, .138), 1)


def teddy(b, light=False):
    n = 9 if light else 16
    ball = lambda c, r, col: b.ball(c, r, col, W, n, max(5, n // 2))
    ball((0, 0, .13), .100, "tan"); ball((0, -.045, .125), .072, "cream"); ball((0, -.01, .285), .083, "tan"); ball((0, -.082, .268), .036, "cream")
    for s in (1, -1):
        ball((s * .066, .0, .355), .031, "tan"); ball((s * .066, -.014, .355), .019, "cream")
        ball((s * .105, -.045, .165), .037, "tan"); ball((s * .075, -.095, .045), .047, "tan"); ball((s * .075, -.135, .050), .027, "cream")
        ball((s * .032, -.083, .300), .009, "ink")
        b.rings([[(s * .012, -.082, .196), (s * .058, -.090, .218), (s * .058, -.090, .172)][::s], [(s * .012, -.094, .196), (s * .058, -.100, .218), (s * .058, -.100, .172)][::s]], "red", W, level=0)
    ball((0, -.115, .280), .012, "ink"); ball((0, -.090, .195), .014, "red_dark")


def donuts(b, light=False):
    b.block((0, 0, .035), (.34, .26, .07), "cream", .008)
    b.block((0, .135, .14), (.34, .012, .20), "teal", .005, Matrix.Rotation(math.radians(-12), 4, "X"))
    b.text("DONUTS", .062, "cream", lambda x, y, o=0: (x, .121 + y * .21 - o, .14 + y), 1)
    for i in range(3):
        for j in range(2):
            c, x, y = ("maroon", "mustard", "red", "cream", "brown", "teal")[i + j * 3], -.105 + i * .105, -.055 + j * .11
            n, prof = 10 if light else 18, [(.018, .072), (.026, .060), (.044, .066), (.047, .078), (.040, .092), (.028, .096), (.018, .088)]
            b.turned([(.046, .055), (.049, .068), (.046, .078)], "tan", n, (x, y, 0))
            b.turned([(.046, .076), (.040, .092), (.028, .097), (.016, .090)], c, n, (x, y, 0))
            b.shape(circle(.013, 10, x, y), "brown", top(.0915))


def sneakers(b, light=False):
    b.block((0, 0, .06), (.34, .20, .12), "orange", .006)
    b.block((0, 0, .128), (.352, .212, .036), "navy", .006)
    f = front(-.1005, 0, .058)
    b.text("ZOOM", .070, "cream", f, 1)
    b.shape([(-.10, 0), (.03, .05), (-.01, .012), (.10, .02), (-.03, -.045), (.0, -.008)], "mustard", lambda x, y, o=0: top(.1465)(x, y, o))


def radio(b, light=False):
    b.block((0, 0, .11), (.40, .12, .22), "red", .025)
    for x in (-.115, .115):
        b.turned([(.078, -.002), (.078, .008), (.066, .010), (.030, .003)], "charcoal", 14 if light else 26, (x, -.060, .095), AY @ Matrix.Rotation(math.pi, 4, "X"))
        b.turned([(.026, 0), (.022, .012)], "steel", 14, (x, -.062, .095), AY @ Matrix.Rotation(math.pi, 4, "X"))
    b.block((0, -.060, .185), (.20, .012, .036), "cream", .004)
    b.plain((.03, -.067, .185), (.004, .003, .030), "red_dark")
    for i in range(4):
        b.block((-.035 + i * .024, -.062, .06), (.016, .014, .016), "steel", .003)
    b.tube([(-.17, 0, .21), (-.16, 0, .265), (.16, 0, .265), (.17, 0, .21)], .011, "charcoal", W, 8, level=0)
    b.tube([(.18, .04, .21), (.24, .04, .40)], .004, "steel", W, 5, level=0)


def console(b, light=False):
    b.block((0, 0, .15), (.36, .12, .30), "navy", .006)
    f = front(-.0605, 0, .15)
    b.shape([(-.175, -.145), (.175, -.145), (.175, -.075), (-.175, -.075)], "red", f)
    b.text("GAME BOX", .050, "cream", lambda x, y, o=0: f(x, -.11 + y, .001), 1)
    b.shape([(-.12, -.03), (-.09, .055), (.09, .055), (.12, -.03), (.075, -.035), (.05, .005), (-.05, .005), (-.075, -.035)], "cream", raise_by(f, .001))
    for x, y, c in ((.06, .032, "red"), (.078, .018, "mustard"), (.042, .018, "teal")):
        b.shape(circle(.009, 10, x, y), c, raise_by(f, .002))
    b.shape([(-.082, .010), (-.072, .010), (-.072, .038), (-.082, .038)], "ink", raise_by(f, .002)); b.shape([(-.091, .019), (-.063, .019), (-.063, .029), (-.091, .029)], "ink", raise_by(f, .002))
    b.shape(burst(.035, 10), "mustard", lambda x, y, o=0: f(.13 + x, .11 + y, .001))


# ------------------------------------------------------------------ nature
def tree(b, light=False):
    b.tube([(0, 0, 0), (.03, .02, 1.1), (-.03, .03, 2.1), (.02, 0, 3.0)], .17, "brown", W, 6 if light else 10, level=0)
    if not light:
        for x, y in ((1.1, .3), (-1.0, .4), (.2, -1.1)):
            b.tube([(0, 0, 1.9), (x * .5, y * .5, 2.6), (x, y, 3.2)], .07, "brown", W, 7, level=0)
        for i in range(5):
            a = i * 1.26
            leafy = [(0, 0, .25), (.22 * math.cos(a), .22 * math.sin(a), .08), (.42 * math.cos(a), .42 * math.sin(a), -.02)]
            b.tube(leafy, .06, "brown", W, 6, level=0)
    n, m = (9, 6) if light else (24, 14)
    for i, (x, y, z, r) in enumerate(((0, 0, 4.2, 1.45), (1.05, .3, 3.4, 1.0), (-1.0, .45, 3.5, 1.05), (.2, -1.05, 3.45, 1.0), (-.1, .9, 4.0, .95))):
        crown(b, (x, y, z), r, "leaf" if i % 2 == 0 else "leaf_dark", i * 11, .13, n, m)


def pine(b, light=False):
    b.tube([(0, 0, 0), (0, 0, 1.4)], .16, "brown", W, 7, level=0)
    n = 10 if light else 20
    for j in range(4 if light else 6):
        k = j / (4 if light else 6)
        r, z, h = 1.55 * (1 - k * .82), .85 + 4.6 * k, 1.75 * (1 - k * .45)
        rs = [[(rr * q * math.cos(a), rr * q * math.sin(a), z + zz - (.16 * r if i % 2 and rr > .3 * r else 0)) for i, a, q in ((i, 2 * math.pi * (i + j * .5) / n, 1 - .16 * (i % 2)) for i in range(n))] for rr, zz in ((r * .35, .10), (r, 0), (r * .55, h * .45), (.03, h))]
        b.rings(rs, "leaf_dark" if j % 2 else "leaf", W, level=0)


def bush(b, light=False):
    for i, (x, y, z, r) in enumerate(((0, 0, .55, .72), (.62, .1, .42, .55), (-.60, -.05, .45, .56), (.15, -.40, .36, .46), (-.2, .42, .40, .48))):
        crown(b, (x, y, z), r, "leaf_dark" if i % 2 else "leaf", i * 9 + 3, .15, 9 if light else 24, 6 if light else 14)


def corn(b, light=False):
    """A 2 x 1.5 m clump of maize, 2.2 m tall. Good to hide in."""
    k = 0
    for i in range(4 if light else 6):
        for j in range(3 if light else 4):
            k += 1
            x, y, h = -.82 + (i + noise(k)) * (.42 if light else .30), -.60 + (j + noise(k, 2) * .8) * (.45 if light else .34), 1.75 + .5 * noise(k, 3)
            b.tube([(x, y, 0), (x + .03, y, h)], .018, "leaf", W, 4, level=0)
            for q in range(3 if light else 6):
                a, z = q * 2.4 + k, .35 + h * .13 * q * (2 if light else 1)
                c, s = math.cos(a), math.sin(a)
                leaf(b, [(x, y, z), (x + .20 * c, y + .20 * s, z + .24), (x + .42 * c, y + .42 * s, z + .18), (x + .58 * c, y + .58 * s, z - .10)], .045, "leaf_dark" if (q + k) % 3 == 0 else "leaf")
            leaf(b, [(x, y, h - .05), (x + .03, y + .02, h + .12), (x + .07, y + .03, h + .26)], .03, "straw")
            if k % 2:
                b.tube([(x + .03, y - .03, h * .55), (x + .09, y - .08, h * .55 + .20)], .032, "mustard", W, 6, level=0)


def grass_tall(b, light=False):
    for i in range(26 if light else 80):
        a, r = noise(i) * 6.28, math.sqrt(noise(i, 1))
        x, y, h, t = r * .95 * math.cos(a), r * .7 * math.sin(a), .65 + .5 * noise(i, 2), noise(i, 3) * 6.28
        leaf(b, [(x, y, 0), (x + .05 * math.cos(t), y + .05 * math.sin(t), h * .6), (x + .22 * math.cos(t), y + .22 * math.sin(t), h)], .030 if not light else .055, ("grass", "leaf", "straw")[i % 3])


def flowers(b):
    for i in range(16):
        x, y, h = noise(i) * 1.2 - .6, noise(i, 1) * .8 - .4, .18 + .14 * noise(i, 2)
        b.tube([(x, y, 0), (x, y, h)], .006, "leaf_dark", W, 4, level=0)
        leaf(b, [(x, y, .02), (x + .07, y, .10), (x + .13, y, .07)], .02, "leaf")
        for q in range(5):
            b.ball((x + .028 * math.cos(q * 1.257), y + .028 * math.sin(q * 1.257), h), .020, ("red", "cream", "mustard")[i % 3], W, 6, 4)
        b.ball((x, y, h + .012), .017, "orange", W, 6, 4)


# ------------------------------------------------------------------ farm
def fence(b):
    """3 m of post and rail along X, 1.2 m tall."""
    for x in (-1.5, 0):
        b.block((x, 0, .60), (.12, .12, 1.25), "wood", .02)
    for i, z in enumerate((.35, .70, 1.05)):
        b.block((0, -.07, z), (3.04, .045, .13), "wood", .012, Matrix.Rotation(math.radians((noise(i) - .5) * 1.6), 4, "Y"))


def hay(b):
    b.block((0, 0, .28), (1.25, .60, .55), "straw", .07)
    for x in (-.30, .30):
        b.block((x, 0, .28), (.035, .615, .565), "wood", .012)
    for i in range(46):
        x, a = (noise(i) - .5) * 1.1, (noise(i, 1) - .5) * 1.4
        s = i % 3
        p = Vector((x, -.302, .05 + .45 * noise(i, 2))) if s == 0 else Vector((x, .302, .05 + .45 * noise(i, 2))) if s == 1 else Vector((x, (noise(i, 2) - .5) * .5, .557))
        d = Vector((math.cos(a) * .09, 0, math.sin(a) * .09)) if s < 2 else Vector((math.cos(a) * .09, math.sin(a) * .09, 0))
        b.tube([p - d, p + d], .006, "mustard" if i % 2 else "cream", W, 3, level=0)


def hay_round(b):
    b.turned([(.70, -.60), (.76, -.57), (.78, 0), (.76, .57), (.70, .60)], "straw", 30, (0, 0, .77), AX)
    for s in (1, -1):
        pts = [(s * .605, (.68 - .62 * i / 60) * math.cos(i * .42), .77 + (.68 - .62 * i / 60) * math.sin(i * .42)) for i in range(61)]
        b.tube(pts, .012, "wood", W, 4, level=0)
    for x in (-.35, 0, .35):
        b.turned([(.785, x - .015), (.785, x + .015)], "cream", 30, (0, 0, .77), AX)


def scarecrow(b):
    b.block((0, .03, .95), (.09, .09, 1.95), "wood", .02)
    b.block((0, .0, 1.38), (1.55, .07, .07), "wood", .02)
    b.rings([[(w * math.cos(t), d * math.sin(t), z) for t in [2 * math.pi * i / 18 for i in range(18)]] for w, d, z in ((.27, .15, .78), (.22, .14, .95), (.25, .15, 1.25), (.20, .12, 1.48), (.07, .07, 1.53))], "red", W, level=0)
    for s in (1, -1):
        b.tube([(s * .18, 0, 1.38), (s * .45, 0, 1.36), (s * .64, 0, 1.37)], .085, "red", W, 12, level=0)
        for i in range(7):
            leaf(b, [(s * .62, 0, 1.37), (s * .74, .05 * math.cos(i), 1.36 + .05 * math.sin(i)), (s * .86, .09 * math.cos(i), 1.33 + .09 * math.sin(i))], .016, "straw")
        b.shape(circle(.024, 10, s * .055, 1.71), "ink", front(-.150, 0, 0))
    b.ball((0, 0, 1.68), .155, "tan", W, 18, 11)
    b.tube([(-.07, -.140, 1.625), (0, -.158, 1.605), (.07, -.140, 1.625)], .008, "ink", W, 5, level=0)
    b.turned([(.30, 1.75), (.32, 1.765), (.18, 1.785), (.155, 1.94), (.10, 1.98)], "straw", 22)
    b.turned([(.180, 1.785), (.172, 1.825)], "red_dark", 22)


def tractor(b):
    body = "red"
    extrude(b, [(-1.75, .75), (-1.80, 1.25), (-1.68, 1.42), (-.35, 1.50), (-.30, .70)], -.36, .36, body, .05)
    for i in range(6):
        b.plain((0, -1.805, .86 + i * .075), (.52, .02, .03), "ink")
    b.block((0, .35, .85), (.55, 1.5, .40), "charcoal", .05)
    for s in (1, -1):
        wheel(b, s * .78, .75, .82, .42, "mustard", n=30)
        for i in range(18):
            a = 2 * math.pi * i / 18
            b.block((s * .78 + (.09 if i % 2 else -.09), .75 + .83 * math.cos(a), .82 + .83 * math.sin(a)), (.22, .07, .07), "ink", .015, Matrix.Rotation(a, 4, "X"))
        wheel(b, s * .55, -1.30, .42, .24, "mustard")
        extrude(b, [(.75 + .92 * math.cos(math.radians(a)), .82 + .92 * math.sin(math.radians(a))) for a in range(15, 166, 15)] + [(.75 + .87 * math.cos(math.radians(a)), .82 + .87 * math.sin(math.radians(a))) for a in range(165, 14, -15)], s * .78 - .24, s * .78 + .24, body, .01)
        b.turned([(.095, 0), (.10, .02), (.085, .05)], GLOW, 16, (s * .20, -1.76, 1.24), Matrix.Rotation(math.radians(90), 4, "X"))
        for y in (.05, 1.05):
            b.tube([(s * .48, y, 1.2), (s * .46, y, 2.45)], .035, "charcoal", W, 8, level=0)
    b.block((0, .55, 2.50), (1.25, 1.45, .10), body, .04)
    b.block((0, .70, 1.25), (.50, .46, .12), "leather", .04); b.block((0, .93, 1.52), (.50, .10, .46), "leather", .04)
    b.tube([(0, -.25, 1.45), (0, .15, 1.62)], .025, "charcoal", W, 7, level=0)
    b.tube([(.19 * math.cos(a), .16 + .05 * math.sin(a), 1.64 + .18 * math.sin(a)) for a in [2 * math.pi * i / 18 for i in range(19)]], .018, "ink", W, 6, level=0)
    b.tube([(.22, -.95, 1.45), (.22, -.95, 2.15), (.22, -.88, 2.25)], .045, "charcoal", W, 9, level=0)


def silo(b):
    b.turned([(1.9, 0), (1.9, .3), (1.8, .32), (1.8, 7.2)], "steel", 36)
    for z in [1 + i * .9 for i in range(7)]:
        b.turned([(1.80, z), (1.84, z + .03), (1.84, z + .09), (1.80, z + .12)], "grey", 36)
    b.turned([(1.92, 7.2), (1.92, 7.3), (1.6, 7.95), (.9, 8.45), (.15, 8.62)], "red", 36)
    for s in (1, -1):
        b.tube([(s * .2, -1.88, .3), (s * .2, -1.88, 7.6)], .025, "charcoal", W, 6, level=0)
    for i in range(18):
        b.tube([(-.2, -1.88, .6 + i * .38), (.2, -1.88, .6 + i * .38)], .016, "charcoal", W, 5, level=0)


def table(b, words=None, cloth="red"):
    """Market table along X, 2.4 x 0.9 m, top at 0.85 m, with a checked cloth."""
    for x in (-1.1, 1.1):
        for y in (-.36, .36):
            b.block((x, y, .41), (.08, .08, .82), "wood", .015)
    b.block((0, 0, .825), (2.4, .9, .05), "wood", .012)
    for i in range(16):
        c = cloth if i % 2 else "cream"
        for y in (-.4535, .4535):
            n = 3
            x0 = -1.2 + i * .15
            b.sheet([[((x0 + .075 * k, y + math.copysign(.012 * math.sin(i * 1.7 + k + z * 9), y), z), (0, math.copysign(1, y), 0)) for k in range(n)] for z in (.50, .68, .845)], c, .004)
        b.plain((x0 + .075, 0, .8525), (.15, .905, .005), c)
    if words:
        b.block((0, -.475, .66), (1.5, .025, .30), "wood", .010)
        b.text(words, 1.35 / max(5, len(words) * .62), "cream", front(-.489, 0, .66), 1)


def crate(b):
    s = .8
    b.plain((0, 0, s / 2), (s - .06, s - .06, s - .06), "wood_dark")
    for z in (.04, .28, .52, .76):
        for t in (1, -1):
            b.block((0, t * (s / 2 - .015), z + (.0 if z < .7 else 0)), (s - .02, .03, .17 if .1 < z < .7 else .08), "wood", .008); b.block((t * (s / 2 - .015), 0, z), (.03, s - .02, .17 if .1 < z < .7 else .08), "wood", .008)
    for x in (1, -1):
        for y in (1, -1):
            b.block((x * (s / 2 - .01), y * (s / 2 - .01), s / 2), (.08, .08, s), "wood", .010)
    for i in range(5):
        b.block((-.32 + i * .16, 0, s - .01), (.145, s - .02, .025), "wood", .008)


def mailbox(b):
    b.block((0, 0, .5), (.09, .09, 1.0), "wood", .015)
    extrude(b, [(-.24, 1.0), (.24, 1.0), (.24, 1.16), (.24, 1.16)] [:3] + [(-.24, 1.16)], -.10, .10, "red", .01)
    b.rings([[(.10 * math.cos(a), y, 1.16 + .10 * math.sin(a)) for a in [2 * math.pi * i / 20 for i in range(20)]][::-1] for y in (-.24, .24)], "red", W, level=0)
    b.plain((.112, .05, 1.20), (.015, .03, .20), "mustard"); b.plain((.112, .0, 1.28), (.015, .12, .05), "mustard")


def signpost(b, lines, color="cream", ink="red_dark"):
    """A painted roadside board, 1.8 m wide."""
    for x in (-.75, .75):
        b.block((x, .05, .95), (.10, .10, 1.95), "wood", .02)
    b.block((0, 0, 1.45), (1.85, .06, .95), "wood", .02); b.block((0, -.03, 1.45), (1.72, .03, .82), color, .012)
    step = .70 / len(lines)
    for i, words in enumerate(lines):
        b.text(words, min(step * .82, 1.55 / (len(words) * .58)), ink, front(-.0465, 0, 1.45 + .35 - step * (i + .5)), 1)


def chicken(b):
    b.rings([[(r * math.cos(t), y, z + r * 1.1 * math.sin(t)) for t in [2 * math.pi * i / 14 for i in range(14)]][::-1] for y, z, r in ((-.13, .23, .03), (-.10, .22, .075), (0, .20, .105), (.10, .22, .08), (.18, .30, .035), (.22, .36, .012))], "white", W, level=0)
    b.tube([(0, -.09, .25), (0, -.14, .34), (0, -.15, .39)], .042, "white", W, 10, level=0); b.ball((0, -.155, .40), .048, "white", W, 12, 8)
    b.tube([(0, -.195, .40), (0, -.235, .388)], .013, "orange", W, 6, level=0); b.ball((0, -.19, .365), .016, "red", W, 7, 5)
    for i in range(3):
        b.ball((0, -.175 + i * .025, .452), .015, "red", W, 7, 5)
    for s in (1, -1):
        b.ball((s * .044, -.172, .41), .008, "ink", W, 6, 4); b.tube([(s * .04, .0, .11), (s * .04, .0, .0), (s * .04, -.05, .005)], .008, "orange", W, 5, level=0)
        blob(b, (s * .098, .02, .215), .055, "cream", 3, .1, 9, 6, .7)


# ------------------------------------------------------------------ petrol station and streets
def pump(b):
    b.block((0, 0, .06), (.95, .75, .12), "grey", .03)
    b.block((0, 0, .95), (.62, .46, 1.70), "red", .06); b.block((0, 0, 1.95), (.68, .50, .34), "cream", .06)
    for g, s in ((front(-.236), -1), (back(.236), 1)):
        b.block((0, s * .232, 1.38), (.46, .03, .42), "charcoal", .015)
        h = raise_by(g, .013)
        for i, w in enumerate(("12.40", "08.15")):
            b.shape([(-.18, 1.42 - i * .18), (.18, 1.42 - i * .18), (.18, 1.55 - i * .18), (-.18, 1.55 - i * .18)], "teal", h); b.text(w, .10, "cream", lambda x, z, h=h, i=i: h(x, 1.485 - i * .18 + z, .002), 1)
        b.text("FUEL", .19, "red", lambda x, z, g=g: g(x, 1.95 + z, .018), 1)
    for s in (1, -1):
        b.block((s * .335, 0, 1.12), (.06, .16, .26), "ink", .02)
        b.tube([(s * .37, -.02, 1.14), (s * .43, -.05, 1.02), (s * .44, -.02, .55), (s * .40, .06, .35), (s * .34, .10, .55), (s * .32, .12, .8)], .020, "ink", W, 7, level=0)
        b.tube([(s * .37, .03, 1.20), (s * .37, -.10, 1.16), (s * .37, -.16, 1.06)], .022, "steel", W, 7, level=0)


def canopy(b):
    """Forecourt roof, 10 x 7 m, 4.6 m clear, on two columns."""
    for x in (-3.2, 3.2):
        b.block((x, 0, 2.3), (.34, .34, 4.6), "cream", .05); b.block((x, 0, .35), (.44, .44, .70), "mustard", .05)
    b.block((0, 0, 4.92), (10, 7, .66), "cream", .08)
    for g, w in ((front(-3.51), 10), (back(3.51), 10), (side(5.01, 1), 7), (side(-5.01, -1), 7)):
        b.shape([(-w / 2 + .08, 4.72), (w / 2 - .08, 4.72), (w / 2 - .08, 4.92), (-w / 2 + .08, 4.92)], "red", g)
    for g in (front(-3.52), back(3.52)):
        b.text("FILL N GO", .44, "red_dark", lambda x, z, g=g: g(x, 5.06 + z, .0), 1)
    for x in (-3.4, 0, 3.4):
        for y in (-1.9, 1.9):
            b.plain((x, y, 4.575), (1.0, .5, .03), GLOW)


def price_sign(b):
    b.block((0, 0, 2.8), (.28, .28, 5.6), "grey", .04)
    b.block((0, 0, 5.0), (2.2, .34, 2.9), "red", .10)
    for g in (front(-.172), back(.172)):
        b.text("FILL", .55, "cream", lambda x, z, g=g: g(x, 6.02 + z), 1); b.text("N GO", .50, "mustard", lambda x, z, g=g: g(x, 5.52 + z), 1)
        for i, (n, p) in enumerate((("REG", "1.49"), ("PLUS", "1.62"))):
            z = 4.72 - i * .62
            b.shape([(-.95, z - .24), (.95, z - .24), (.95, z + .24), (-.95, z + .24)], "cream", raise_by(g, .002)); b.text(n, .24, "ink", lambda x, y, g=g, z=z: g(x - .52, y + z, .006), 1); b.text(p, .32, "red_dark", lambda x, y, g=g, z=z: g(x + .42, y + z, .006), 1)


def shelf_low(b, light=False, main="teal"):
    """Double-sided shop shelf along X: 2.4 x 0.9 m, 1.45 m tall. Shelves at 0.16, 0.60 and 1.04 m."""
    b.block((0, 0, .07), (2.4, .90, .14), "charcoal", .02); b.plain((0, 0, .78), (2.36, .05, 1.34), "cream")
    for z in (.145, .585, 1.025):
        for s in (1, -1):
            b.plain((0, s * .235, z), (2.36, .43, .03), "white")
            b.plain((0, s * .452, z), (2.36, .012, .06), main)
            if not light:
                for i in range(5):
                    b.plain((-1.0 + i * .5, s * .460, z), (.12, .004, .042), "cream")
    for x in (-1.2, 1.2):
        b.block((x, 0, .76), (.05, .90, 1.36), main, .015)
    b.block((0, 0, 1.46), (2.46, .16, .05), main, .015)


def ice_chest(b):
    b.block((0, 0, .52), (1.8, .8, 1.04), "iris_blue", .05); b.block((0, 0, 1.08), (1.84, .84, .09), "white", .03)
    b.text("ICE", .50, "white", front(-.402, 0, .55), 2)
    for x in (-.45, .45):
        b.block((x, -.05, 1.135), (.82, .62, .03), "steel", .012); b.block((x, -.34, 1.16), (.22, .03, .03), "charcoal", .010)


def dumpster(b):
    """2 m wide, 1.3 m deep, 1.4 m tall."""
    extrude(b, [(-.52, .18), (.60, .18), (.66, 1.30), (-.66, 1.12)], -1.0, 1.0, "leaf_dark", .03)
    for x in (-.97, -.35, .35, .97):
        b.block((x, -.60, .68), (.07, .07, .92), "leaf", .02, Matrix.Rotation(math.radians(8.5), 4, "X"))
    for x in (-.5, .5):
        b.block((x, 0, 1.255), (.96, 1.38, .05), "ink", .02, Matrix.Rotation(math.radians(7.8), 4, "X"))
    for x in (-.8, .8):
        for y in (-.4, .45):
            b.turned([(.08, -.03), (.09, 0), (.08, .03)], "ink", 14, (x, y, .09), AX)
    b.text("NO PARKING", .17, "cream", lambda x, z, o=0: (x, -.605 - z * .15 - o - .012, .72 + z), 1)


def vending(b):
    b.block((0, 0, .95), (1.0, .80, 1.90), "red", .05); b.block((-.12, -.39, 1.10), (.66, .04, 1.25), "ink", .02)
    for j in range(5):
        for i in range(5):
            b.block((-.38 + i * .13, -.412, .64 + j * .235), (.095, .02, .15), ("mustard", "teal", "orange", "cream", "leaf")[(i * 2 + j) % 5], .01)
        b.plain((-.12, -.414, .555 + j * .235), (.64, .02, .02), "steel")
    b.block((.34, -.405, 1.25), (.20, .02, .40), "charcoal", .012); b.block((-.12, -.40, .28), (.60, .02, .22), "charcoal", .015)
    b.plain((.34, -.418, 1.38), (.13, .004, .06), GLOW)
    b.text("SNACK ATTACK", .13, "cream", front(-.402, 0, 1.80), 1)


def streetlamp(b):
    b.turned([(.17, 0), (.17, .10), (.09, .35), (.065, .5), (.05, 5.2)], "charcoal", 14)
    b.tube([(0, 0, 5.1), (0, -.3, 5.45), (0, -1.2, 5.55)], .04, "charcoal", W, 8, level=0)
    b.block((0, -1.35, 5.52), (.28, .70, .12), "charcoal", .04); b.plain((0, -1.38, 5.452), (.20, .52, .02), GLOW)


def bench(b):
    for x in (-.7, .7):
        b.tube([(x, -.25, 0), (x, -.22, .42), (x, .20, .42), (x, .30, .90)], .025, "charcoal", W, 7, level=0); b.tube([(x, .22, .42), (x, .28, 0)], .025, "charcoal", W, 7, level=0)
    for i in range(3):
        b.block((0, -.18 + i * .16, .455), (1.7, .13, .04), "wood", .012); b.block((0, .245 + i * .028, .58 + i * .14), (1.7, .035, .11), "wood", .010)


def bin_(b):
    b.turned([(.22, 0), (.25, .02), (.28, .80), (.30, .82), (.30, .88), (.22, .90)], "leaf_dark", 22); b.turned([(.20, .895), (.10, .86)], "ink", 22)
    for z in (.2, .6):
        b.turned([(.262 + z * .03, z), (.262 + z * .03, z + .04)], "mustard", 22)


def tyres(b):
    for i in range(4):
        b.turned([(.20, 0), (.34, .005), (.38, .05), (.38, .15), (.34, .20), (.20, .20)], "ink", 24, (noise(i) * .06 - .03, noise(i, 1) * .06 - .03, i * .20)); b.turned([(.205, .01), (.19, .1), (.205, .19)][::1], "charcoal", 24, (noise(i) * .06 - .03, noise(i, 1) * .06 - .03, i * .20))


# ------------------------------------------------------------------ vehicles
def car(b, light=False, paint="teal", taxi=False):
    """A small hatchback: 1.75 wide, 4.1 long, 1.5 tall."""
    low = [(-2.02, .34), (-2.05, .62), (-1.92, .80), (-1.0, .93), (1.72, .97), (1.98, .88), (2.03, .55), (1.98, .32)]
    arch = lambda y: [(y + .40 * math.cos(math.radians(a)), .30 + .40 * math.sin(math.radians(a))) for a in range(10, 171, 20)]
    prof = low[:]
    prof = [(-2.02, .34), (-2.05, .62), (-1.92, .80), (-1.0, .93), (1.72, .97), (1.98, .88), (2.03, .55), (1.98, .32)] + arch(1.30) + arch(-1.28)
    extrude(b, prof, -.86, .86, paint, .06)
    b.plain((0, 0, .42), (1.45, 3.7, .25), "ink")
    extrude(b, [(-1.02, .92), (-.32, 1.42), (1.15, 1.46), (1.80, .95)], -.76, .76, "ink", .07)
    extrude(b, [(-.36, 1.40), (-.28, 1.47), (1.12, 1.51), (1.22, 1.43)], -.72, .72, paint, .04)
    for s in (1, -1):
        for y in (-1.28, 1.30):
            wheel(b, s * .76, y, .31, .20, "steel", n=14 if light else 22)
        b.block((s * .765, .28, 1.18), (.035, .09, .50), paint, .012)
        b.block((s * .56, -1.99, .66), (.34, .10, .15), GLOW, .04); b.block((s * .62, 1.99, .74), (.24, .08, .22), "red", .03)
        if not light:
            b.block((s * .93, -.62, 1.0), (.15, .10, .11), paint, .03)
            for y in (.0, .85):
                b.block((s * .868, y, .86), (.02, .16, .03), "steel", .006)
            b.plain((s * .861, .28, .66), (.004, .010, .46), "ink"); b.plain((s * .861, -.72, .66), (.004, .010, .46), "ink")
            b.tube([(s * .15, -1.12, .935), (s * .50, -.72, 1.17)], .010, "ink", W, 4, level=0)
    b.block((0, -2.02, .43), (1.60, .12, .16), "charcoal", .04); b.block((0, 2.01, .43), (1.60, .12, .16), "charcoal", .04)
    b.block((0, -2.055, .62), (.60, .03, .10), "ink", .01)
    if not light:
        for y, f in ((-2.085, front(-2.088, 0, .44)), (2.075, back(2.078, 0, .44))):
            b.block((0, y, .44), (.44, .012, .11), "cream", .004); b.text("SNK 1", .085, "ink", f, 1)


def van(b, light=False, paint="cream", words="FAST PARCELS"):
    """Delivery van: 2.0 wide, 5.0 long, 2.3 tall."""
    arch = lambda y: [(y + .44 * math.cos(math.radians(a)), .34 + .44 * math.sin(math.radians(a))) for a in range(10, 171, 20)]
    extrude(b, [(-2.45, .36), (-2.48, .95), (-2.30, 1.12), (-1.72, 1.24), (-1.15, 2.18), (-.95, 2.28), (2.40, 2.32), (2.46, 2.2), (2.46, .36)] + arch(1.55) + arch(-1.55), -.98, .98, paint, .06)
    extrude(b, [(-1.70, 1.27), (-1.17, 2.12), (-1.13, 2.10), (-1.62, 1.27)], -.84, .84, "ink", .01)
    b.plain((0, 0, .45), (1.7, 4.4, .25), "ink")
    for s in (1, -1):
        for y in (-1.55, 1.55):
            wheel(b, s * .88, y, .36, .22, "steel", n=14 if light else 22)
        g = side(s * .985, s)
        ys = lambda y: s * y
        b.shape([(ys(y), z) for y, z in ((-1.45, 1.28), (-1.05, 1.95), (-.60, 1.95), (-.60, 1.28))][::s], "ink", g)
        b.shape([(-2.4, .80), (2.4, .80), (2.4, .98), (-2.4, .98)], "red", g)
        b.text(words, 2.4 / (len(words) * .56), "red_dark", lambda x, z, g=g, s=s: g(x + s * .95, 1.55 + z, .002), 1)
        b.block((s * .72, -2.44, .82), (.34, .10, .22), GLOW, .04); b.block((s * .90, 2.46, 1.0), (.12, .05, .5), "red", .02); b.block((s * 1.08, -1.36, 1.38), (.14, .10, .28), "ink", .03)
    b.block((0, -2.48, .48), (1.9, .14, .24), "charcoal", .05); b.block((0, 2.48, .48), (1.9, .14, .20), "charcoal", .05); b.block((0, -2.47, .82), (.9, .04, .20), "ink", .02)
    b.plain((0, 2.466, 1.35), (.02, .01, 1.7), "ink")


def bicycle(b):
    """Along Y, front wheel at -Y. 1.75 m long."""
    for y in (-.54, .54):
        b.tube([(0, y + .325 * math.cos(a), .34 + .325 * math.sin(a)) for a in [2 * math.pi * i / 28 for i in range(29)]], .019, "ink", W, 8, level=0)
        b.tube([(0, y + .298 * math.cos(a), .34 + .298 * math.sin(a)) for a in [2 * math.pi * i / 28 for i in range(29)]], .010, "steel", W, 5, level=0)
        for i in range(12):
            a = math.pi * 2 * i / 12
            b.tube([(0, y, .34), (0, y + .295 * math.cos(a), .34 + .295 * math.sin(a))], .0025, "steel", W, 3, level=0)
        b.turned([(.022, -.05), (.022, .05)], "steel", 10, (0, y, .34), AX)
    P = dict(head=(0, -.40, .80), low=(0, -.42, .70), seat=(0, .20, .82), crank=(0, .06, .32), rear=(0, .54, .34))
    for a, c in (("head", "seat"), ("low", "crank"), ("seat", "crank")):
        b.tube([P[a], P[c]], .019, "red", W, 9, level=0)
    b.tube([(0, -.36, .92), (0, -.43, .68)], .023, "red", W, 9, level=0)
    for s in (1, -1):
        b.tube([(s * .03, -.43, .68), (s * .05, -.50, .45), (s * .05, -.54, .34)], .013, "red", W, 7, level=0); b.tube([(0, .19, .78), (s * .05, .54, .34)], .010, "red", W, 6, level=0); b.tube([(s * .02, .06, .32), (s * .05, .54, .34)], .011, "red", W, 6, level=0)
        b.tube([(0, -.36, .97), (s * .20, -.36, 1.00), (s * .29, -.22, .98)], .012, "steel", W, 7, level=0); b.tube([(s * .28, -.24, .98), (s * .29, -.12, .97)], .019, "leather", W, 8, level=0)
        b.tube([(s * .06, .06, .32), (s * .08, .06 - s * .11, .32 - s * .12)], .011, "steel", W, 6, level=0); b.block((s * .13, .06 - s * .11, .32 - s * .12), (.10, .07, .022), "ink", .006)
    b.turned([(.09, -.004), (.09, .004)], "charcoal", 20, (.045, .06, .32), AX)
    b.tube([(0, .20, .82), (0, .22, .93)], .013, "steel", W, 7, level=0)
    b.rings([[(w * math.cos(t), y, .955 + .024 * math.sin(t)) for t in [2 * math.pi * i / 12 for i in range(12)]][::-1] for y, w in ((.05, .018), (.10, .024), (.24, .065), (.31, .075), (.34, .05))], "leather", W, level=0)
    for z, x, y in ((.72, .15, .10), (.80, .165, .115), (.88, .18, .13), (.94, .19, .14)):
        c = [(-x, -.62 - y, z), (x, -.62 - y, z), (x, -.62 + y, z), (-x, -.62 + y, z)]
        b.tube(c + [c[0], c[1]], .009, "tan", W, 5, level=0)
    b.block((0, -.62, .715), (.29, .20, .015), "tan", .005)
    b.block((0, -.62, .83), (.30, .20, .20), "wood", .02)


def scooter(b):
    """A moped, front at -Y, 1.8 m long."""
    for y in (-.62, .60):
        wheel(b, 0, y, .24, .11, "steel")
    extrude(b, [(-.10, .20), (.38, .20), (.88, .42), (.92, .66), (.60, .76), (.14, .72), (.02, .36), (-.30, .30), (-.30, .24)], -.17, .17, "mustard", .05)
    b.block((0, -.14, .27), (.34, .50, .05), "charcoal", .02)
    extrude(b, [(-.36, .28), (-.46, .92), (-.41, .94), (-.29, .30)], -.21, .21, "mustard", .02)
    extrude(b, [(-.62 + .30 * math.cos(math.radians(a)), .24 + .30 * math.sin(math.radians(a))) for a in range(30, 161, 13)] + [(-.62 + .26 * math.cos(math.radians(a)), .24 + .26 * math.sin(math.radians(a))) for a in range(160, 29, -13)], -.08, .08, "mustard", .01)
    b.tube([(0, -.42, .90), (0, -.62, .24)], .030, "steel", W, 9, level=0); b.tube([(0, -.40, .88), (0, -.38, 1.02)], .03, "charcoal", W, 9, level=0)
    b.block((0, -.42, 1.02), (.22, .16, .14), "mustard", .05); b.turned([(.065, 0), (.07, .02), (.05, .045)], GLOW, 16, (0, -.49, 1.02), Matrix.Rotation(math.radians(90), 4, "X"))
    for s in (1, -1):
        b.tube([(0, -.38, 1.05), (s * .20, -.37, 1.07), (s * .33, -.31, 1.05)], .013, "steel", W, 7, level=0); b.tube([(s * .22, -.36, 1.07), (s * .34, -.305, 1.05)], .021, "ink", W, 8, level=0)
        b.tube([(s * .18, -.38, 1.07), (s * .24, -.42, 1.24)], .007, "steel", W, 5, level=0); b.turned([(.05, -.008), (.05, .008)], "charcoal", 14, (s * .24, -.42, 1.28), AY)
    b.block((0, .42, .80), (.28, .72, .11), "leather", .045)
    b.block((0, .90, .92), (.40, .38, .36), "red", .04); b.text("PIZZA", .11, "cream", back(1.092, 0, .92), 1)
    b.block((0, .93, .56), (.12, .05, .07), "red_dark", .015)


# ------------------------------------------------------------------ street fair
def tent(b, c1="red", c2="cream"):
    """3 x 3 m market tent, open all round, 2.3 m to the edge."""
    for x in (-1.45, 1.45):
        for y in (-1.45, 1.45):
            b.tube([(x, y, 0), (x, y, 2.35)], .035, "white", W, 8, level=0); b.block((x, y, .04), (.24, .24, .08), "charcoal", .02)
    for q in range(4):
        m = Matrix.Rotation(math.pi / 2 * q, 4, "Z")
        for i in range(8):
            a, z = -1.55 + i * .3875, -1.55 + (i + 1) * .3875
            c = c1 if i % 2 else c2
            rows = [[(m @ Vector((x * (1 - t), -1.55 * (1 - t), 2.35 + 1.05 * t ** 1.35)), m.to_3x3() @ Vector((0, -.6, .8))) for x in (a, z)] for t in (0, .33, .66, .97)]
            b.sheet(rows, c, .004)
            b.sheet([[(p, -d) for p, d in row] for row in rows], c, .004)
            low = 2.08
            for d in (-1, 1):
                b.sheet([[(m @ Vector((x, -1.553, h)), m.to_3x3() @ Vector((0, d, 0))) for x in ((a, (a + z) / 2, z) if h > 2.2 else (a + .02, (a + z) / 2, z - .02))] for h in (2.36, 2.21, low)], c, .003)
    b.ball((0, 0, 3.42), .07, "mustard", W, 12, 8)


def stall_counter(b):
    """Wooden counter along X, 2.4 x 0.7 m, 1.0 m tall."""
    b.block((0, 0, .98), (2.5, .80, .06), "wood", .02)
    for i in range(12):
        b.block((-1.1 + i * .2, -.32, .47), (.19, .035, .94), "red" if i % 2 else "cream", .01)
    for x in (-1.17, 1.17):
        b.block((x, .02, .47), (.05, .66, .94), "wood", .012)
    b.plain((0, .02, .45), (2.3, .62, .03), "wood_dark")


def picnic(b):
    b.block((0, 0, .74), (1.8, .80, .05), "wood", .015)
    for y in (-.70, .70):
        b.block((0, y, .44), (1.8, .28, .05), "wood", .015)
    for x in (-.65, .65):
        for s in (1, -1):
            b.block((x, s * .38, .37), (.07, .09, .84), "wood_dark", .012, Matrix.Rotation(math.radians(s * 27), 4, "X"))
        b.block((x, 0, .41), (.06, 1.6, .08), "wood_dark", .012)


def ferris(b, light=False):
    """The big wheel, 15 m tall."""
    R, H = 6.2, 7.6
    n = 24 if light else 48
    for x in (-.7, .7):
        for r in (R, R * .55):
            b.tube([(x, r * math.cos(a), H + r * math.sin(a)) for a in [2 * math.pi * i / n for i in range(n + 1)]], .07, "red", W, 5 if light else 7, level=0)
        for i in range(12):
            a = 2 * math.pi * i / 12
            b.tube([(x, 0, H), (x, R * math.cos(a), H + R * math.sin(a))], .035, "cream", W, 5, level=0)
        for y in (-3, 3):
            b.tube([(x * 2.1, y, 0), (x * 1.6, 0, H)], .13, "navy", W, 8, level=0)
        if not light:
            for i in range(48):
                a = 2 * math.pi * i / 48
                b.ball((x * 1.12, (R + .02) * math.cos(a), H + (R + .02) * math.sin(a)), .075, GLOW, W, 6, 4)
    b.turned([(.35, -1.25), (.42, -1.15), (.42, 1.15), (.35, 1.25)], "mustard", 20, (0, 0, H), AX)
    for i in range(12):
        a = 2 * math.pi * i / 12
        y, z, c = R * math.cos(a), H + R * math.sin(a), ("teal", "mustard", "orange", "leaf")[i % 4]
        b.tube([(-.7, y, z), (.7, y, z)], .04, "steel", W, 5, level=0)
        b.turned([(.30, -1.35), (.52, -1.25), (.60, -.80), (.60, -.72)], c, 10 if light else 18, (0, y, z)); b.turned([(.66, -.10), (.36, .12), (.05, .20)], c, 10 if light else 18, (0, y, z)); b.tube([(0, y, z - .8), (0, y, z)], .03, "steel", W, 5, level=0)
    b.block((0, 0, .15), (5, 7.5, .30), "charcoal", .06)


def lights_string(b, light=False):
    """6 m of bulbs along X, hung at 3.6 m, with a pole at one end."""
    b.tube([(-3, 0, 0), (-3, 0, 3.7)], .045, "wood", W, 8, level=0)
    pts = [(-3 + 6 * t, 0, 3.6 - .55 * (1 - (2 * t - 1) ** 2)) for t in [i / 16 for i in range(17)]]
    b.tube(pts, .010, "ink", W, 4, level=0)
    for i, p in enumerate(pts[1::2]):
        b.ball((p[0], 0, p[2] - .09), .065, GLOW, W, 6 if light else 10, 4 if light else 7); b.plain((p[0], 0, p[2] - .02), (.03, .03, .05), "ink")


def bunting(b):
    """6 m of flags along X, hung at 3.4 m."""
    at = lambda t: (-3 + 6 * t, 3.4 - .45 * (1 - (2 * t - 1) ** 2))
    b.tube([(at(i / 14)[0], 0, at(i / 14)[1]) for i in range(15)], .008, "ink", W, 4, level=0)
    for i in range(14):
        (x0, z0), (x1, z1) = at((i + .1) / 14), at((i + .9) / 14)
        for d in (1, -1):
            b.sheet([[((x0, 0, z0), (0, d, 0)), ((x1, 0, z1), (0, d, 0))], [(((x0 + x1) / 2 - .01, 0, z0 - .34), (0, d, 0)), (((x0 + x1) / 2 + .01, 0, z0 - .34), (0, d, 0))]], ("red", "mustard", "teal", "orange", "leaf")[i % 5], .003)


def food_truck(b):
    """Snack van with an open hatch on the -Y side, 4.6 m long along X."""
    b.block((0, 0, 1.55), (4.4, 2.0, 2.2), "teal", .16); b.block((2.45, 0, 1.15), (.9, 1.9, 1.35), "teal", .16); b.block((2.55, 0, 1.75), (.62, 1.7, .55), "ink", .10)
    b.block((0, 0, .50), (5.4, 1.7, .22), "charcoal", .05)
    b.block((-.35, -.98, 1.72), (2.7, .10, 1.05), "ink", .03); b.plain((-.35, -1.01, 2.12), (2.4, .06, .06), GLOW)
    b.block((-.35, -1.16, 1.18), (2.8, .42, .06), "wood", .02)
    for i in range(9):
        c = "red" if i % 2 else "cream"
        x = -1.75 + i * .35
        for d in (1, -1):
            b.sheet([[((x + k * .35, -.99, 2.42), (0, -.3 * d, d)) for k in (0, 1)], [((x + k * .35, -1.95, 2.16), (0, -.3 * d, d)) for k in (0, 1)], [((x + k * .35, -1.97, 1.98), (0, -d, 0)) for k in (0, 1)]], c, .004)
    b.block((-.35, 0, 3.0), (2.6, .12, .60), "red", .05)
    for g in (front(-.062), back(.062)):
        b.text("HOT STUFF", .40, "cream", lambda x, z, g=g: g((x - .35) if g(1, 0)[0] > 0 else (x + .35), 3.0 + z), 1)
    for x in (-1.5, 1.9):
        for y in (-.85, .85):
            b.turned([(.22, -.11), (.36, -.10), (.38, 0), (.36, .10), (.22, .11)], "ink", 22, (x, y, .38), AY); b.turned([(.20, -.12), (.20, .12)], "steel", 16, (x, y, .38), AY)
    for y in (-.6, .6):
        b.block((2.90, y, .95), (.06, .30, .20), GLOW, .03)
    for i, c in enumerate(("red", "mustard")):
        b.turned([(.035, 0), (.04, .02), (.04, .13), (.012, .19)], c, 12, (.7 + i * .12, -1.2, 1.21))


def portaloo(b):
    b.block((0, 0, 1.12), (1.1, 1.1, 2.20), "iris_blue", .05); b.block((0, 0, 2.30), (1.18, 1.18, .16), "white", .05); b.block((0, 0, .05), (1.2, 1.2, .10), "charcoal", .02)
    b.block((0, -.55, 1.08), (.80, .04, 1.92), "teal", .015); b.block((.30, -.58, 1.05), (.05, .04, .16), "steel", .01)
    b.text("WC", .30, "cream", front(-.571, 0, 1.60), 1)
    for i in range(4):
        b.plain((0, -.572, .35 + i * .07), (.5, .012, .025), "navy")


def barrier(b):
    b.tube([(-1.1, 0, .12), (-1.1, 0, 1.08), (1.1, 0, 1.08), (1.1, 0, .12), (-1.1, 0, .12), (-1.1, 0, .2)], .021, "steel", W, 7, level=0)
    for i in range(12):
        b.tube([(-.93 + i * .169, 0, .12), (-.93 + i * .169, 0, 1.08)], .008, "steel", W, 5, level=0)
    for x in (-.85, .85):
        b.tube([(x, -.32, .02), (x, 0, .13), (x, .32, .02)], .018, "steel", W, 6, level=0)


def balloons(b):
    b.block((0, 0, .12), (.24, .24, .24), "charcoal", .03)
    for i in range(9):
        a = i * 2.4
        x, y, z = .42 * math.sqrt(i / 9) * math.cos(a), .42 * math.sqrt(i / 9) * math.sin(a), 2.35 - .05 * i + .25 * noise(i)
        b.tube([(0, 0, .24), (x * .6, y * .6, 1.4), (x, y, z - .2)], .0035, "cream", W, 3, level=0)
        b.turned([(.012, -.21), (.06, -.16), (.14, -.04), (.155, .05), (.12, .15), (.04, .19)], ("red", "mustard", "teal", "orange", "leaf", "iris_blue")[i % 6], 16, (x, y, z))


# ------------------------------------------------------------------ warehouse
def rack(b, light=False):
    """Pallet racking along X: 2.8 x 1.1 m, 4.4 m tall. Shelves at 0.14, 1.30 and 2.75 m."""
    for x in (-1.36, 1.36):
        for y in (-.5, .5):
            b.plain((x, y, 2.2), (.09, .08, 4.4), "navy")
        for i in range(5):
            b.tube([(x, -.5, .3 + i * .8), (x, .5, .3 + i * .8 + (.6 if i % 2 else 0))], .018, "navy", W, 4, level=0)
    for z in (.14, 1.30, 2.75):
        for y in (-.52, .52):
            b.plain((0, y, z - .07), (2.66, .05, .12), "orange")
        b.plain((0, 0, z - .012), (2.66, 1.0, .024), "wood")
    k = 0
    for z, hs in ((2.75, 1.05), ):
        x = -1.25
        while x < 1.0:
            k += 1
            w, h = .5 + .35 * noise(k), .45 + (hs - .45) * noise(k, 1)
            if x + w > 1.3:
                break
            b.block((x + w / 2, 0, z + h / 2), (w - .03, .86, h), "card" if k % 2 else "card_dark", .012)
            if not light:
                b.plain((x + w / 2, 0, z + h), (.07, .87, .006), "cream"); b.text(("FRAGILE", "THIS WAY UP", "TOYS", "HEAVY")[k % 4], .075, "red_dark", front(-.432, x + w / 2, z + h * .45), 1)
            x += w


def pallet_boxes(b, light=False):
    for y in (-.42, 0, .42):
        b.plain((0, y, .05), (1.2, .10, .10), "wood_dark")
    for i in range(6):
        b.plain((-.5 + i * .2, 0, .115), (.15, 1.0, .025), "wood")
    k, z = 0, .13
    for layer, (nx, ny, h) in enumerate(((2, 2, .48), (2, 2, .42), (2, 1, .36))):
        for i in range(nx):
            for j in range(ny):
                k += 1
                w, d = 1.12 / nx, .92 / ny
                x, y = -.56 + w * (i + .5) + (noise(k) - .5) * .03, -.46 + d * (j + .5)
                b.block((x, y, z + h / 2), (w - .02, d - .02, h - .01), "card" if (k + layer) % 2 else "card_dark", .012)
                if not light:
                    b.plain((x, y, z + h - .003), (.06, d - .015, .006), "cream")
                    if j == 0:
                        b.text(("RADIOS", "SHOES", "GAMES")[k % 3], .085, "ink", front(y - d / 2 + .008, x, z + h / 2), 1)
        z += h


def forklift(b):
    b.block((0, .35, .62), (1.05, 1.7, .62), "mustard", .10); b.block((0, 1.05, 1.02), (1.0, .42, .55), "charcoal", .10); b.block((0, .35, 1.02), (.55, .55, .14), "ink", .04); b.block((0, .66, 1.28), (.55, .12, .50), "ink", .04)
    for s in (1, -1):
        wheel(b, s * .46, -.28, .33, .24, "steel"); wheel(b, s * .46, .95, .27, .22, "steel")
        b.tube([(s * .45, -.38, .9), (s * .42, -.18, 2.1), (s * .42, .80, 2.15), (s * .44, .95, 1.2)], .032, "charcoal", W, 8, level=0)
        b.block((s * .30, -.72, 1.25), (.10, .12, 2.5), "charcoal", .02); b.block((s * .26, -1.32, .10), (.13, 1.15, .045), "steel", .012); b.block((s * .26, -.80, .42), (.13, .05, .70), "steel", .012)
    for i in range(4):
        b.tube([(-.42, -.05 + i * .25, 2.14), (.42, -.05 + i * .25, 2.14)], .02, "charcoal", W, 6, level=0)
    for z in (.25, .70, 2.45):
        b.block((0, -.78 if z < 2 else -.72, z), (.85, .05, .10), "charcoal", .012)
    b.tube([(0, -.32, .95), (0, -.12, 1.22)], .022, "charcoal", W, 7, level=0); b.tube([(.16 * math.cos(a), -.11 + .10 * math.sin(a), 1.24 + .12 * math.sin(a)) for a in [2 * math.pi * i / 16 for i in range(17)]], .014, "ink", W, 6, level=0)
    b.turned([(.05, 2.18), (.055, 2.26), (.03, 2.31)], "orange", 12, (0, .75, 0)); b.text("3000", .14, "ink", lambda y, z, o=0: (.527 + o, .35 + y, .70 + z), 1)


def container(b, paint="orange", words="CARGO"):
    """Shipping container along X: 6 x 2.4 x 2.6 m. The doors face +X."""
    b.plain((0, 0, 1.3), (5.9, 2.28, 2.5), paint)
    for i in range(28):
        for s in (1, -1):
            b.plain((-2.78 + i * .206, s * 1.155, 1.3), (.10, .05, 2.3), paint)
    for x in (-2.96, 2.96):
        for y in (-1.16, 1.16):
            b.block((x, y, 1.3), (.12, .12, 2.6), "charcoal", .015)
        for z in (.06, 2.54):
            b.block((x, 0, z), (.12, 2.4, .12), "charcoal", .015)
    for y in (-1.16, 1.16):
        for z in (.06, 2.54):
            b.block((0, y, z), (6.0, .12, .12), "charcoal", .015)
    for y in (-.85, -.3, .3, .85):
        b.tube([(3.0, y, .15), (3.0, y, 2.45)], .022, "steel", W, 6, level=0); b.block((3.02, y, 1.1), (.05, .20, .06), "steel", .012)
    for g in (front(-1.182), back(1.182)):
        b.text(words, .85, "cream", lambda x, z, g=g: g(x, 1.35 + z), 1)


def barrel(b, paint="iris_blue"):
    b.turned([(.27, 0), (.29, .015), (.29, .28), (.305, .30), (.29, .32), (.29, .58), (.305, .60), (.29, .62), (.29, .87), (.275, .885), (.27, .87)], paint, 26)
    b.turned([(.265, .862), (.02, .864)], paint, 26); b.turned([(.04, .862), (.04, .885)], "steel", 10, (.15, 0, 0))


def roller_door(b):
    """4 x 3.6 m shutter in its frame; the wall is y = 0."""
    for i in range(18):
        b.block((0, -.03, .10 + i * .195), (3.8, .06, .185), "steel", .02)
    for x in (-2.0, 2.0):
        b.block((x, -.04, 1.85), (.22, .16, 3.7), "mustard", .02)
        for i in range(6):
            b.shape([(-.105, .15 + i * .6), (.105, .30 + i * .6), (.105, .55 + i * .6), (-.105, .40 + i * .6)], "ink", front(-.121, x, 0))
    b.block((0, -.08, 3.75), (4.3, .30, .34), "charcoal", .04)


def clothes_rack(b, light=False):
    """Round rail full of coats, 1.7 m across. There is just room for a thief in the middle."""
    n = 10 if light else 26
    b.tube([(.72 * math.cos(a), .72 * math.sin(a), 1.55) for a in [2 * math.pi * i / 28 for i in range(29)]], .016, "steel", W, 6, level=0)
    for a in (0, 2.09, 4.19):
        b.tube([(.72 * math.cos(a), .72 * math.sin(a), 0), (.72 * math.cos(a), .72 * math.sin(a), 1.55)], .016, "steel", W, 6, level=0)
    for i in range(n):
        a = 2 * math.pi * i / n
        m = Matrix.Rotation(a, 4, "Z") @ Matrix.Translation((.72, 0, 0))
        c, l = ("red", "navy", "mustard", "teal", "maroon", "olive", "orange", "denim")[(i * 3) % 8], .28 + .18 * noise(i)
        w = .16 if light else .058
        b.rings([[m @ Vector((x * hw, y * w * dd, z)) for x, y in ((1, 0), (.7, 1), (0, 1.15), (-.7, 1), (-1, 0), (-.7, -1), (0, -1.15), (-.7 * -1, -1))] for z, hw, dd in ((l, .25, 1.1), (.9, .23, 1), (1.32, .23, .9), (1.44, .13, .7), (1.49, .04, .4))], c, W, level=0)
        if not light:
            b.tube([m @ Vector(p) for p in ((0, 0, 1.47), (0, 0, 1.53), (.02, 0, 1.575), (-.02, 0, 1.565))], .004, "steel", W, 4, level=0)
    if not light:
        b.tube([(0, 0, 1.55), (0, 0, 1.95)], .014, "steel", W, 6, level=0); b.tube([(-.72, 0, 1.55), (.72, 0, 1.55)], .012, "steel", W, 6, level=0)
        b.shape(burst(.24, 14, .84), "red", front(-.012, 0, 1.95)); b.shape(burst(.24, 14, .84), "red", back(.012, 0, 1.95))
        for g in (front(-.015, 0, 1.95), back(.015, 0, 1.95)):
            b.text("COATS", .12, "cream", g, 1)


def shop_sign(b, words, color="red", ink="cream", width=6.0):
    """Lit fascia board, centred; the wall is y = 0."""
    b.block((0, -.10, 0), (width, .20, 1.05), color, .06); b.block((0, -.10, -.50), (width + .1, .24, .08), "mustard", .02); b.block((0, -.10, .50), (width + .1, .24, .08), "mustard", .02)
    b.text(words, min(.78, width * .92 / (len(words) * .58)), ink, front(-.206, 0, 0), 2)


PROPS["lamp_short"] = (lamp_short, ())
L = (1, 1)
for _n, _f in (("eggs", eggs), ("honey", honey), ("pumpkin", pumpkin), ("pie", pie), ("crisps", crisps), ("soda", soda), ("teddy", teddy), ("donuts", donuts), ("sneakers", sneakers), ("radio", radio), ("console", console),
               ("tree", tree), ("pine", pine), ("bush", bush), ("corn", corn), ("grass_tall", grass_tall), ("shelf_low", shelf_low), ("ferris", ferris), ("lights_string", lights_string), ("rack", rack), ("pallet_boxes", pallet_boxes), ("clothes_rack", clothes_rack)):
    PROPS[_n] = (_f, L)
for _n, _f in (("flowers", flowers), ("fence", fence), ("hay", hay), ("hay_round", hay_round), ("scarecrow", scarecrow), ("tractor", tractor), ("silo", silo), ("crate", crate), ("mailbox", mailbox), ("chicken", chicken), ("pump", pump), ("canopy", canopy),
               ("price_sign", price_sign), ("ice_chest", ice_chest), ("dumpster", dumpster), ("vending", vending), ("streetlamp", streetlamp), ("bench", bench), ("bin", bin_), ("tyres", tyres), ("bicycle", bicycle), ("scooter", scooter), ("stall_counter", stall_counter),
               ("picnic", picnic), ("bunting", bunting), ("food_truck", food_truck), ("portaloo", portaloo), ("barrier", barrier), ("balloons", balloons), ("forklift", forklift), ("roller_door", roller_door)):
    PROPS[_n] = (_f, ())
for _c, _p in (("teal", "teal"), ("red", "red"), ("cream", "cream"), ("navy", "navy")):
    PROPS["car_" + _c] = (lambda b, light=False, p=_p: car(b, light, p), L)
PROPS["van"] = (van, L)
PROPS["table_farm"] = (lambda b: table(b, "FARM FRESH"), ()); PROPS["table_plain"] = (lambda b: table(b, None, "teal"), ())
PROPS["sign_farm"] = (lambda b: signpost(b, ("HONEST JO'S", "FARM SHOP", "PAY IN THE TIN")), ()); PROPS["sign_corn"] = (lambda b: signpost(b, ("KEEP OUT", "OF THE CORN"), "mustard", "ink"), ()); PROPS["sign_fair"] = (lambda b: signpost(b, ("TOWN FAIR", "TONIGHT ONLY"), "red", "cream"), ())
for _c, _a in (("red", ("red", "cream")), ("teal", ("teal", "cream")), ("mustard", ("mustard", "red")), ("navy", ("navy", "mustard"))):
    PROPS["tent_" + _c] = (lambda b, a=_a: tent(b, *a), ())
PROPS["container_orange"] = (lambda b: container(b), ()); PROPS["container_teal"] = (lambda b: container(b, "teal", "SHIP IT"), ()); PROPS["barrel_blue"] = (barrel, ()); PROPS["barrel_red"] = (lambda b: barrel(b, "red"), ())
for _n, _w, _c, _i, _s in (("mart", "MINI MART", "teal", "cream", 6.0), ("depot", "BIG BOX DEPOT", "navy", "mustard", 9.0), ("prizes", "PRIZES", "mustard", "red_dark", 2.9), ("treats", "SWEET TREATS", "red", "cream", 2.9), ("toys", "TOY STALL", "teal", "cream", 2.9), ("staff", "STAFF ONLY", "ink", "mustard", 2.2)):
    PROPS["sign_" + _n] = (lambda b, a=(_w, _c, _i, _s): shop_sign(b, *a), ())
