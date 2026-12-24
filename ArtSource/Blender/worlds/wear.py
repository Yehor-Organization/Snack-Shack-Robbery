"""Hats, face pieces and bags for the locker. Drawn right on the thief's head or back, then moved so that (0, 0, 0) is
the head bone (hats, faces) or the chest bone (bags): in Unity they are hung on that bone without any offset."""
HEAD_AT, CHEST_AT = Vector((0, .005, 1.52)), Vector((0, 0, 1.18))
K, NARROW = 1.02, .95       # the thief's head_scale and head_width


def on_head(b, grow=1.0):
    b.post = lambda v: Vector((v[0] * K * NARROW * grow, v[1] * K * grow + .004, 1.507 + (v[2] - 1.507) * K)) - HEAD_AT


def on_back(b, forward=0.0):
    b.post = lambda v: Vector((v[0], v[1] - forward, v[2])) - CHEST_AT


def loop(z, k=0.0, n=40, lift=None):
    """A ring round the head, k metres away from a cap's edge."""
    ring = C["oval"](z, .103 + k, .119 + k, .123 + k, oy=.004, n=n, p=2.05)
    return [(x, y, zz + (lift(math.atan2(y, x)) if lift else 0)) for x, y, zz in ring]


def brim(b, color, z, reach, lift=None, thick=.005, inside=-.004):
    f = (lambda q: (lambda a: lift(a) * q * q)) if lift else (lambda q: None)
    b.rings([loop(z, inside, lift=f(0) if lift else None), loop(z, reach * .5, lift=f(.5)), loop(z, reach * .97, lift=f(.97)), loop(z - thick * .5, reach, lift=f(1)),
             loop(z - thick, reach * .97, lift=f(.97)), loop(z - thick, reach * .5, lift=f(.5)), loop(z - thick, inside, lift=f(0) if lift else None)], color, W, (False, False), 0)


def star(r, x=0.0, y=0.0, inner=.45, n=5):
    return [(x + (r if i % 2 == 0 else r * inner) * math.cos(math.pi / 2 + math.pi * i / n), y + (r if i % 2 == 0 else r * inner) * math.sin(math.pi / 2 + math.pi * i / n)) for i in range(n * 2)]


# ------------------------------------------------------------------ hats
def hat_beanie(b):
    on_head(b, 1.03)
    C["dome"](b, "red", 1.690, .124, None, 40)
    for i in range(20):         # knitted ribs
        a = 2 * math.pi * i / 20
        b.tube([((.103 * math.cos(math.radians(t)) ** .75 + .0015) * math.cos(a), .004 + (.120 * math.cos(math.radians(t)) ** .75 + .0015) * math.sin(a), 1.690 + .124 * math.sin(math.radians(t))) for t in (4, 25, 45, 62, 76)], .0042, "red", W, 5, level=0)
    b.rings([loop(z, k) for z, k in ((1.676, -.004), (1.680, .006), (1.690, .010), (1.712, .010), (1.720, .006), (1.722, -.004))], "red_dark", W, level=0)
    b.ball((0, .004, 1.822), (.026, .026, .022), "red_dark", W, 16, 10)


def hat_cap(b):
    on_head(b, 1.03)
    C["dome"](b, "teal", 1.690, .112, None, 40)
    straight = b.post
    b.post = lambda v: straight((-v[0], .008 - v[1], v[2]))        # worn backwards
    C["visor"](b, "mustard", 1.700, .062, .30)
    b.post = straight
    b.rings([loop(z, k) for z, k in ((1.682, -.004), (1.685, .003), (1.700, .003), (1.703, -.002))], "mustard", W, level=0)
    b.ball((0, .004, 1.804), (.010, .010, .006), "mustard", W, 12, 6)
    b.shape(circle(.026, 24), "cream", front(-.1215, 0, 1.727)); b.shape(star(.019), "red", front(-.1228, 0, 1.727))


def hat_top(b):
    on_head(b, 1.03)
    brim(b, "ink", 1.700, .052, lambda a: .020 * abs(math.cos(a)) ** 2)
    b.rings([loop(z, k) for z, k in ((1.692, -.002), (1.730, .000), (1.800, .003), (1.880, .012), (1.900, .016), (1.905, .012), (1.905, -.02))], "ink", W, level=0)
    b.rings([loop(z, k) for z, k in ((1.701, .000), (1.703, .004), (1.735, .0045), (1.737, .001))], "red", W, (False, False), 0)


def hat_party(b):
    on_head(b)
    tilt = Matrix.Rotation(-.16, 4, "Y") @ Matrix.Rotation(.10, 4, "X")
    at, n, rows = Vector((.012, -.006, 1.738)), 28, 9
    colors = ("mustard", "teal", "red")
    b.rings([[at + tilt @ Vector((.072 * (1 - j / rows) * math.cos(2 * math.pi * k / n), .072 * (1 - j / rows) * math.sin(2 * math.pi * k / n), .19 * j / rows)) for k in range(n)] for j in range(rows)] + [[at + tilt @ Vector((.001 * math.cos(2 * math.pi * k / n), .001 * math.sin(2 * math.pi * k / n), .19)) for k in range(n)]], lambda r, k: colors[(r + k // 5) % 3], W, level=0)
    for i in range(12):
        a = 2.4 * i
        b.ball(at + tilt @ Vector((.020 * math.cos(a), .020 * math.sin(a), .190 + .012 * math.sin(i * 1.7))), .013, ("cream", "mustard", "red")[i % 3], W, 8, 6)
    b.rings([[at + tilt @ Vector((r * math.cos(2 * math.pi * k / n), r * math.sin(2 * math.pi * k / n), z)) for k in range(n)] for r, z in ((.070, -.004), (.077, .002), (.074, .009), (.066, .008))], "cream", W, level=0)
    for s in (1, -1):           # elastic under the chin
        b.tube([(s * .066, .000, 1.742), (s * .092, -.004, 1.690), (s * .093, -.022, 1.620), (s * .078, -.050, 1.555), (s * .040, -.088, 1.510), (0, -.098, 1.500)], .0016, "cream", W, 5, level=0)


def hat_straw(b):
    on_head(b, 1.04)
    brim(b, "straw", 1.698, .095, lambda a: -.018 + .022 * math.cos(2 * a), .006)
    b.rings([loop(z, k) for z, k in ((1.690, -.002), (1.740, -.004), (1.785, -.014), (1.806, -.030), (1.812, -.060), (1.806, -.088))], "straw", W, level=0)
    b.rings([loop(z, k) for z, k in ((1.700, -.002), (1.702, .003), (1.728, .002), (1.730, -.003))], "red", W, (False, False), 0)
    for q in (.30, .62, .90):   # woven rows
        b.tube([(x, y, z + .0035) for x, y, z in loop(1.698, .095 * q, lift=lambda a, q=q: (-.018 + .022 * math.cos(2 * a)) * q * q)] + [tuple(Vector(loop(1.698, .095 * q, lift=lambda a, q=q: (-.018 + .022 * math.cos(2 * a)) * q * q)[0]) + Vector((0, 0, .0035)))], .0022, "wood", W, 4, level=0)
    b.tube([(.090, -.075, 1.715), (.125, -.095, 1.765), (.150, -.100, 1.790)], [.003, .002, .001], "leaf", W, 6, level=0)
    b.ball((.092, -.074, 1.716), (.016, .016, .016), "mustard", W, 12, 8)


def hat_chef(b):
    on_head(b, 1.03)
    b.rings([loop(z, k) for z, k in ((1.684, -.003), (1.687, .004), (1.755, .006), (1.760, .000))], "white", W, level=0)
    p = Builder(0)
    for i in range(9):
        a = 2 * math.pi * i / 9
        p.ball((.088 * math.cos(a), .004 + .098 * math.sin(a), 1.808 + .006 * math.sin(i * 2.1)), (.054, .054, .050), "white", W, 16, 10)
    p.ball((0, .004, 1.835), (.095, .105, .052), "white", W, 20, 12)
    p.ball((0, .004, 1.780), (.098, .112, .040), "white", W, 20, 12)
    b.fuse(p, .006, 3, 2600, "white", W)
    b.shape(circle(.020, 20), "red", front(-.1265, 0, 1.722)); b.text("BUN", .016, "cream", front(-.1280, 0, 1.722), 1)


def hat_hard(b):
    on_head(b, 1.05)
    C["dome"](b, "mustard", 1.690, .118, None, 40)
    brim(b, "mustard", 1.694, .016)
    C["visor"](b, "mustard", 1.698, .048, .25)
    for x, r in ((0, .010), (.036, .006), (-.036, .006)):
        b.tube([(x, .004 - math.copysign(abs(math.cos(math.radians(t))) ** .75, math.cos(math.radians(t))) * .121 * (1 - (x / .13) ** 2), 1.691 + .120 * math.sin(math.radians(t)) * (1 - (x / .19) ** 2)) for t in range(30, 152, 10)], r, "mustard", W, 8, .7, level=0)
    b.shape([(-.022, -.010), (.022, -.010), (.022, .010), (-.022, .010)], "ink", front(-.1290, 0, 1.722)); b.text("SITE 9", .011, "mustard", front(-.1302, 0, 1.722), 1)


def hat_cowboy(b):
    on_head(b, 1.04)
    brim(b, "wood_dark", 1.700, .078, lambda a: .062 * abs(math.cos(a)) ** 3 - .010 * abs(math.sin(a)), .006)
    rows = []
    for z, k in ((1.692, -.002), (1.730, -.002), (1.780, -.010), (1.812, -.020), (1.826, -.034), (1.826, -.060)):
        q = max(0, (z - 1.74) / .086)
        rows.append([(x * (1 - .16 * q * (y < 0)), y, zz - .030 * q * math.exp(-(x / .030) ** 2)) for x, y, zz in loop(z, k)])
    b.rings(rows, "wood_dark", W, level=0)
    b.rings([loop(z, k) for z, k in ((1.702, -.002), (1.704, .003), (1.722, .003), (1.724, -.002))], "leather", W, (False, False), 0)
    b.shape(star(.024), "gold", front(-.1235, 0, 1.752)); b.shape(circle(.008, 12), "brass", front(-.1250, 0, 1.752))


def hat_crown(b):
    on_head(b, 1.02)
    n = 48
    def rows(k):
        low, high = loop(1.700, k, n), []
        for i, (x, y, z) in enumerate(loop(1.745, k + .010, n)):
            high.append((x, y, 1.738 + .056 * abs(1 - (i % 6) / 3) ** 1.3))
        return low, high
    out_low, out_high = rows(.004)
    in_low, in_high = rows(-.002)
    b.rings([in_low, out_low, out_high, in_high, in_low], "gold", W, (False, False), 0)
    b.rings([loop(z, k) for z, k in ((1.698, .002), (1.700, .008), (1.714, .009), (1.716, .003))], "brass", W, (False, False), 0)
    for i in range(8):
        x, y, z = out_high[i * 6]
        b.ball((x, y, z + .006), .0085, "cream", W, 12, 8)
        x, y, z = loop(1.728, .009, n)[(i * 6 + 3) % n]
        b.ball((x, y, z), (.0085, .0085, .0100), ("red", "teal")[i % 2], W, 12, 8)
    C["dome"](b, "maroon", 1.700, .072, None, 36)


def hat_police(b):
    on_head(b, 1.04)
    b.rings([loop(z, k) for z, k in ((1.684, -.004), (1.687, .002), (1.722, .003), (1.726, .000))], "navy_dark", W, level=0)
    b.rings([loop(z, k, lift=lambda a: -.016 * math.sin(a)) for z, k in ((1.716, .000), (1.736, .020), (1.752, .030), (1.764, .026), (1.776, .000), (1.788, -.050), (1.792, -.090))], "navy", W, level=0)
    C["visor"](b, "ink", 1.700, .052, .55)
    b.shape([(-.017, .016), (-.017, -.004), (0, -.022), (.017, -.004), (.017, .016), (0, .022)], "gold", front(-.1290, 0, 1.728)); b.shape(star(.011), "navy", front(-.1302, 0, 1.728))
    b.tube([(-.090, -.066, 1.700), (-.050, -.108, 1.702), (0, -.125, 1.703), (.050, -.108, 1.702), (.090, -.066, 1.700)], .0036, "gold", W, 8, level=0)


def hat_pirate(b):
    on_head(b, 1.05)
    C["dome"](b, "ink", 1.690, .098, None, 40)
    # Three turned-up sides: the brim stands up in front and at the back corners
    lift = lambda a: .092 - .075 * abs(math.cos(1.5 * (a + math.pi / 2))) ** 3 if False else .088 * abs(math.cos(1.5 * (a + math.pi / 2))) ** .8 + .004
    n = 60
    rows = [loop(1.692, -.004, n), loop(1.692, .010, n)]
    for q in (.35, .7, 1.0):
        rows.append([(x, y, 1.692 + lift(math.atan2(y - .004, x)) * q) for x, y, z in loop(1.692, .020 + .034 * (1 - .75 * q * 0) * q ** .5, n)])
    inner = [[(x * .965, y * .965, z) for x, y, z in r] for r in rows[::-1][:4]]
    b.rings(rows + inner, "ink", W, (False, False), 0)
    edge = rows[-1] + [rows[-1][0]]
    b.tube(edge, .0042, "gold", W, 6, level=0)
    q = front(-.1745, 0, 1.742)
    b.shape(circle(.017, 20, 0, .004), "cream", q); b.shape([(-.009, -.018), (.009, -.018), (.010, -.006), (-.010, -.006)], "cream", raise_by(q, .0004))
    for s in (1, -1):
        b.shape(circle(.0045, 10, s * .0065, .004), "ink", raise_by(q, .0012))
        b.shape([(s * -.028, -.026), (s * -.024, -.030), (s * .028, -.010), (s * .024, -.006)][::s], "cream", raise_by(q, -.0004))


# ------------------------------------------------------------------ faces
def strap(b, color, r=.004, z=1.642, flat=2.2):
    k = .004
    b.tube([(x, y, z) for x, y in ((-.066, -.082), (-.088, -.045), (-.0985, .010), (-.0985, .060), (-.066, .112), (0, .127), (.066, .112), (.0985, .060), (.0985, .010), (.088, -.045), (.066, -.082))], r, color, W, 7, flat, 0)


def face_mask(b):
    on_head(b)
    for s in (1, -1):
        c = Vector((s * .0345, -.0965, 1.6385))
        rs = [[c + Vector((rx * math.cos(a), .012 * abs(math.cos(a)) * (1 if math.cos(a) * s > 0 else .1) - lift, rz * math.sin(a))) for a in [2 * math.pi * i / 32 for i in range(32)]]
              for rx, rz, lift in ((.0205, .0120, .000), (.0210, .0125, .005), (.0320, .0260, .0065), (.0430, .0320, .004), (.0440, .0325, -.006))]
        b.rings(rs, "ink", W, (False, False), 0)
    b.tube([(-.016, -.106, 1.642), (0, -.113, 1.644), (.016, -.106, 1.642)], .017, "ink", W, 9, level=0)
    strap(b, "ink", .0065, flat=2.6)
    for s in (1, -1):           # the knot's loose ends
        b.tube([(s * .004, .128, 1.642), (s * .018, .140, 1.622), (s * .024, .138, 1.590)], [.007, .008, .003], "ink", W, 7, .5, 0)


def lens(b, color, s, rx, rz, y=-.1015, x=.0350, z=1.6385):
    c = Vector((s * x, y, z))
    n = 24
    ring = lambda k, o: [c + Vector((rx * k * math.cos(a), .009 * k * abs(math.cos(a)) * (1 if math.cos(a) * s > 0 else .25) - o, rz * k * math.sin(a))) for a in [2 * math.pi * i / n for i in range(n)]]
    b.rings([ring(1, -.002), ring(1, .001), ring(.6, .003), ring(.05, .0035)], color, W, level=0)


def temples(b, color, r=.0030, y=-.094):
    for s in (1, -1):
        b.tube([(s * .062, y, 1.644), (s * .086, -.060, 1.646), (s * .0985, -.010, 1.646), (s * .1005, .022, 1.641), (s * .097, .040, 1.625)], r, color, W, 7, 1.6, 0)


def face_shades(b):
    on_head(b)
    for s in (1, -1):
        lens(b, "ink", s, .0270, .0185)
        c = Vector((s * .0350, -.1015, 1.6385))
        b.tube([c + Vector((.0275 * math.cos(a), .009 * abs(math.cos(a)) * (1 if math.cos(a) * s > 0 else .25) - .001, .0190 * math.sin(a))) for a in [2 * math.pi * i / 24 for i in range(25)]], .0030, "black", W, 7, level=0)
        b.tube([(s * .010, -.1055, 1.6555), (s * .040, -.103, 1.6590), (s * .064, -.092, 1.6540)], .0040, "gold", W, 7, level=0)
    b.tube([(-.012, -.1045, 1.650), (0, -.108, 1.652), (.012, -.1045, 1.650)], .0032, "gold", W, 7, level=0)
    temples(b, "black")


def face_monocle(b):
    on_head(b)
    c = Vector((.0350, -.1015, 1.6385))
    b.tube([c + Vector((.0245 * math.cos(a), .006 * abs(math.cos(a)) * (1 if math.cos(a) > 0 else .2), .0245 * math.sin(a))) for a in [2 * math.pi * i / 28 for i in range(29)]], .0034, "gold", W, 8, level=0)
    b.tube([(.0585, -.096, 1.630), (.074, -.088, 1.595), (.076, -.074, 1.555), (.066, -.060, 1.520), (.056, -.066, 1.488)], .0016, "brass", W, 6, level=0)


def face_goggles(b):
    on_head(b)
    for s in (1, -1):
        lens(b, "teal", s, .0270, .0190, -.108)
        c = Vector((s * .0350, -.1000, 1.6385))
        ring = lambda k, o: [c + Vector((.0275 * k * math.cos(a), .011 * abs(math.cos(a)) * (1 if math.cos(a) * s > 0 else .15) - o, .0195 * k * math.sin(a))) for a in [2 * math.pi * i / 28 for i in range(28)]]
        b.rings([ring(1.10, -.010), ring(1.22, .000), ring(1.20, .008), ring(1.02, .010), ring(.97, .006)], "orange", W, (False, False), 0)
        b.shape([(s * .026, 1.650), (s * .033, 1.650), (s * .027, 1.632), (s * .022, 1.634)][::s], "cream", lambda x, z, o=0.0: (x, -.1128 - o, z))
    b.tube([(-.012, -.108, 1.642), (0, -.113, 1.644), (.012, -.108, 1.642)], .0050, "orange", W, 8, level=0)
    strap(b, "navy", .0050)


def face_star(b):
    on_head(b)
    for s in (1, -1):
        q = lambda x, z, o=0.0, s=s: (s * .038 + x, -.1080 + .10 * max(0, x * s) - o, 1.6390 + z)
        for k, color, o in ((.0400, "gold", 0), (.0400, "gold", .005), (.0300, "maroon", .0062)):
            b.shape(star(k, inner=.56), color, raise_by(q, o))
        outer = star(.0400, inner=.56)
        vs = [Vector(q(x, z, o)) for o in (0, .005) for x, z in outer]
        m = len(outer)
        b.raw(vs, [(i, (i + 1) % m, m + (i + 1) % m, m + i) for i in range(m)] + [(m + i, m + (i + 1) % m, (i + 1) % m, i) for i in range(m)], ["gold"] * (2 * m), W)
        b.shape([(-.006, .012), (.000, .012), (-.006, -.004), (-.010, -.002)], "cream", raise_by(q, .0072))
    b.tube([(-.012, -.108, 1.640), (0, -.113, 1.643), (.012, -.108, 1.640)], .0034, "gold", W, 7, level=0)
    temples(b, "gold", y=-.100)


def hair_quiff(b):
    """The thief's own hair on top, shown only without a hat."""
    on_head(b)
    p = Builder(0)
    p.ball((0, .004, 1.735), (.084, .096, .040), "hair_ginger", W, 24, 12)
    for x, h, turn in ((-.052, .012, -.012), (-.026, .026, -.006), (.002, .034, .004), (.030, .028, .012), (.054, .014, .016)):
        p.tube([(x, -.070 + 5 * x * x, 1.722), (x, -.084 + 5 * x * x, 1.744 + h * .5), (x + turn * .5, -.052, 1.758 + h), (x + turn, .004, 1.764 + h * .75), (x * .9 + turn, .054, 1.750 + h * .2), (x * .7, .086, 1.722)], [.016, .028, .036, .036, .030, .014], "hair_ginger", W, 14, level=0)
    b.fuse(p, .0045, 14, 3000, "hair_ginger", W)


# ------------------------------------------------------------------ bags
def straps(b, color, low=1.12):
    for s in (1, -1):
        b.tube([(s * .070, .150, 1.395), (s * .092, .085, 1.476), (s * .104, .005, 1.496), (s * .108, -.075, 1.462), (s * .110, -.122, 1.395), (s * .118, -.138, 1.300), (s * .142, -.112, 1.200), (s * .172, -.030, low + .020), (s * .160, .070, low), (s * .100, .150, low + .010)], .0085, color, W, 10, 1.9, 1)


def sack(b, color, tie):
    p = Builder(0)
    p.ball((0, .232, 1.200), (.148, .108, .140), color, W, 24, 16)
    p.ball((.020, .236, 1.130), (.150, .104, .092), color, W, 24, 14)
    p.rings([C["oval"](z, a, a * .85, a * .85, oy=y, n=20) for z, a, y in ((1.28, .110, .215), (1.33, .070, .205), (1.372, .034, .200), (1.392, .032, .200), (1.420, .056, .204), (1.446, .066, .208), (1.440, .040, .206))], color, W, level=0)
    b.fuse(p, .0075, 3, 4200, color, W)
    b.rings([C["oval"](z, a, a * .9, a * .9, oy=.200, n=20) for z, a in ((1.372, .036), (1.374, .043), (1.392, .043), (1.394, .036))], tie, W, level=0)
    for s in (1, -1):
        b.tube([(0, .240, 1.384), (s * .030, .262, 1.392), (s * .046, .262, 1.366), (s * .040, .268, 1.335)], [.006, .006, .006, .004], tie, W, 8, level=0)


def bag_red(b):
    on_back(b); straps(b, "red_dark"); on_back(b, .028); sack(b, "red", "mustard")
    for x, z, w, t in ((-.062, 1.190, .030, .25), (.055, 1.120, .026, -.2)):     # patches
        c, s_ = math.cos(t), math.sin(t)
        y = .232 + .1085 * math.sqrt(max(0, 1 - (x / .155) ** 2 - ((z - 1.18) / .16) ** 2)) + .006
        b.block((x, y, z), (w * 1.6, .006, w * 1.6), "orange", .002, Matrix.Rotation(-x * 3.2, 4, "Z") @ Matrix.Rotation(t, 4, "Y"))


def bag_money(b):
    on_back(b); straps(b, "leather"); on_back(b, .028); sack(b, "tan", "leather")
    face = lambda x, z, o=0.0: (-x, .232 + .1085 * math.sqrt(max(.02, 1 - (x / .150) ** 2 - ((z + .015) / .150) ** 2)) + .004 + o, 1.180 + z)
    n = 9
    grid = [[(face(.062 * math.cos(math.pi * (1 - i / (n - 1))) * math.sin(math.pi * (j + .02) / (n - .96)), .062 * math.cos(math.pi * (j + .02) / (n - .96))), (0, 1, 0)) for i in range(n)] for j in range(n)]
    b.sheet(grid, "cream", .003)
    b.text("$", .115, "leaf_dark", lambda x, y: face(x, y, .0055), 3)


def bag_teddy(b):
    on_back(b); straps(b, "leather"); on_back(b, .034)
    p = Builder(0)
    p.ball((0, .200, 1.170), (.098, .080, .105), "tan", W, 22, 14)
    p.ball((0, .215, 1.318), (.086, .076, .076), "tan", W, 22, 14)
    p.ball((0, .278, 1.300), (.036, .030, .028), "tan", W, 14, 10)
    for s in (1, -1):
        p.ball((s * .068, .205, 1.386), (.030, .018, .030), "tan", W, 14, 10)
        p.ball((s * .100, .245, 1.205), (.034, .056, .034), "tan", W, 14, 10, Matrix.Rotation(s * .5, 4, "Z"))
        p.ball((s * .064, .268, 1.080), (.038, .058, .038), "tan", W, 14, 10)
    b.fuse(p, .0065, 3, 5200, "tan", W)
    b.ball((0, .250, 1.165), (.062, .038, .072), "cream", W, 18, 12)
    b.ball((0, .306, 1.312), (.012, .008, .009), "ink", W, 12, 8)
    b.tube([(-.016, .302, 1.290), (0, .309, 1.284), (.016, .302, 1.290)], .0022, "ink", W, 6, level=0)
    for s in (1, -1):
        b.ball((s * .032, .282, 1.336), .0088, "ink", W, 12, 8); b.ball((s * .029, .2895, 1.340), .0028, "white", W, 8, 6)
        b.ball((s * .068, .222, 1.386), (.017, .006, .017), "cream", W, 12, 8); b.ball((s * .066, .322, 1.080), (.022, .008, .022), "cream", W, 12, 8)
        b.ball((s * .024, .280, 1.250), (.023, .010, .015), "red", W, 12, 8, Matrix.Rotation(s * .3, 4, "Y"))
    b.ball((0, .284, 1.250), .010, "red_dark", W, 10, 8)


def suit_space(b):
    """The moon suit's neck ring and chest box."""
    on_back(b)
    b.rings([C["oval"](z, a, a * .98, a * 1.10, oy=.012, n=36, p=2.05) for z, a in ((1.462, .098), (1.470, .112), (1.492, .114), (1.500, .102), (1.494, .096))], "steel", W, (False, False), 0)
    b.block((0, -.150, 1.285), (.150, .050, .110), "white", .010)
    b.block((-.036, -.177, 1.300), (.050, .006, .040), "teal", .002)
    for i, color in enumerate(("red", "mustard", "leaf")):
        b.ball((.020 + i * .022, -.177, 1.312), (.0075, .006, .0075), color, W, 12, 8)
    b.block((.042, -.177, 1.272), (.056, .006, .012), "charcoal", .002); b.block((-.036, -.177, 1.256), (.050, .006, .010), "orange", .002)
    for s in (1, -1):
        b.tube([(s * .060, -.150, 1.240), (s * .090, -.165, 1.200), (s * .130, -.130, 1.170), (s * .160, -.050, 1.160)], .009, "steel", W, 10, level=1)


WEAR = {f.__name__: f for f in (hat_beanie, hat_cap, hat_top, hat_party, hat_straw, hat_chef, hat_hard, hat_cowboy, hat_crown, hat_police, hat_pirate, face_mask, face_shades, face_monocle, face_goggles, face_star, hair_quiff, bag_red, bag_money, bag_teddy, suit_space)}
for _name, _make in WEAR.items():
    PROPS[_name] = (_make, ())
