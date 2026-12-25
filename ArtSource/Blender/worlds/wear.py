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


# ================================================================== the second collection
def moved(rows, dx=0.0, dy=0.0):
    return [(x + dx, y + dy, z) for x, y, z in rows]


def bent(b, pts, radii, color, n=14):
    """A tube whose rings never twist, for thick curved things."""
    pts = [Vector(p) for p in pts]
    radii = radii if isinstance(radii, (list, tuple)) else [radii] * len(pts)
    out, u = [], None
    for i, (p, r) in enumerate(zip(pts, radii)):
        d = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized()
        u = d.orthogonal() if u is None else u - d * u.dot(d)
        u.normalize()
        v = d.cross(u)
        out.append([p + u * (r * math.cos(2 * math.pi * k / n)) + v * (r * math.sin(2 * math.pi * k / n)) for k in range(n)])
    b.rings(out, color, W, level=0)


def hat_beret(b):
    on_head(b, 1.03)
    b.rings([loop(z, k) for z, k in ((1.684, -.003), (1.687, .003), (1.700, .003), (1.703, -.001))], "red_dark", W, level=0)
    b.rings([moved(loop(z, k), dx) for z, k, dx in ((1.700, .001, 0), (1.704, .010, .002), (1.711, .021, .005), (1.722, .032, .008), (1.736, .038, .011), (1.750, .037, .014), (1.762, .029, .015), (1.772, .014, .016), (1.779, -.008, .016), (1.784, -.036, .017), (1.787, -.085, .020))], "red", W, level=0)
    b.tube([(.020, .004, 1.782), (.022, .004, 1.800), (.027, .006, 1.812)], [.005, .004, .003], "red_dark", W, 7, level=0)


def hat_viking(b):
    on_head(b, 1.05)
    C["dome"](b, "steel", 1.690, .118, None, 40)
    b.rings([loop(z, k) for z, k in ((1.682, -.003), (1.685, .007), (1.712, .007), (1.715, .000))], "brass", W, level=0)
    for along in (0, 1):        # the two bands over the top
        pts = []
        for t in range(6, 175, 12):
            c = math.copysign(abs(math.cos(math.radians(t))) ** .75, math.cos(math.radians(t)))
            pts.append((0, .004 - c * .121, 1.694 + .118 * math.sin(math.radians(t))) if along else (c * .105, .004, 1.694 + .118 * math.sin(math.radians(t))))
        bent(b, pts, .0065, "brass", 8)
    b.ball((0, .004, 1.814), (.014, .014, .012), "brass", W, 14, 8)
    for i in range(16):
        x, y, z = loop(1.698, .008, 48)[i * 3]
        b.ball((x, y, z), .0042, "gold", W, 8, 6)
    for s in (1, -1):
        b.turned([(.026, -.012), (.029, .000), (.026, .012)], "brass", 18, (s * .112, .004, 1.742), Matrix.Rotation(s * math.radians(78), 4, "Y"))
        bent(b, [(s * .104, .004, 1.741), (s * .140, .004, 1.750), (s * .172, .002, 1.775), (s * .190, -.002, 1.812), (s * .192, -.008, 1.852), (s * .182, -.014, 1.886)], [.024, .023, .020, .015, .009, .002], "cream", 18)


def hat_wizard(b):
    on_head(b, 1.04)
    brim(b, "navy", 1.700, .078, lambda a: .014 * math.cos(3 * a) - .006, .006)
    high = .30
    def cone(a, q, o=0.0):      # a point on the hat, q from the brim to the tip
        k = (1 - q) ** 1.12 + .004
        bend = .085 * q ** 2.4
        return Vector((.106 * k * math.cos(a) + o * math.cos(a) + bend, .004 + (.121 * k + o) * math.sin(a) + .050 * q ** 2, 1.698 + high * q - .035 * q ** 4))
    b.rings([[cone(2 * math.pi * i / 36, j / 14) for i in range(36)] for j in range(15)], "navy", W, level=0)
    b.rings([[cone(2 * math.pi * i / 36, q, o) for i in range(36)] for q, o in ((.012, -.002), (.018, .004), (.090, .004), (.096, -.002))], "mustard", W, (False, False), 0)
    for a, q, r, n in ((-1.75, .24, .020, 5), (-.75, .34, .015, 5), (-2.65, .38, .014, 5), (-1.40, .52, .012, 5), (.4, .22, .018, 5), (1.6, .30, .018, 5), (2.7, .20, .014, 5), (1.0, .50, .012, 5)):
        b.shape(star(r, n=n), "gold", lambda x, z, o=0.0, a=a, q=q: cone(a + x / (.115 * (1 - q)), q + z / high, .0022 + o))


def knitted(b, color, dark):
    """A soft cap with a rolled edge, for the animal hats."""
    C["dome"](b, color, 1.690, .116, None, 40)
    b.rings([loop(z, k) for z, k in ((1.672, -.003), (1.676, .006), (1.688, .009), (1.700, .006), (1.703, -.002))], dark, W, level=0)


def hat_bunny(b):
    on_head(b, 1.03)
    knitted(b, "white", "lip1")
    for s in (1, -1):
        lean = Matrix.Rotation(s * .16, 4, "Y")
        at = Vector((s * .046, .010, 1.776))
        rows = [(0, .022), (.040, .029), (.090, .033), (.140, .030), (.180, .020), (.200, .006)]
        b.rings([[at + lean @ Vector((w * math.cos(2 * math.pi * i / 18), .013 * (w / .033) ** .5 * math.sin(2 * math.pi * i / 18) + .10 * (h / .2) ** 3 * (.25 if s > 0 else .12), h)) for i in range(18)] for h, w in rows], "white", W, level=0)
        deep = lambda h: .013 * (max(.004, w_at(h)) / .033) ** .5
        w_at = lambda h: next(a[1] + (c[1] - a[1]) * (h - a[0]) / (c[0] - a[0]) for a, c in zip(rows, rows[1:]) if a[0] <= h <= c[0])
        bend = lambda h, s=s: .10 * (h / .2) ** 3 * (.25 if s > 0 else .12)
        b.sheet([[(at + lean @ Vector((w_at(h) * .62 * q, -deep(h) * math.sqrt(1 - (.62 * q) ** 2) + bend(h), h)), (0, -1, 0)) for q in (-1, -.5, 0, .5, 1)] for h in (.026, .040, .065, .090, .115, .140, .160, .176)], "lip1", .0016)


def hat_frog(b):
    on_head(b, 1.04)
    knitted(b, "leaf", "leaf_dark")
    for s in (1, -1):
        b.ball((s * .054, -.052, 1.790), (.034, .032, .034), "leaf", W, 18, 12)
        b.ball((s * .056, -.068, 1.796), (.023, .021, .023), "white", W, 16, 10)
        b.ball((s * .057, -.0845, 1.797), (.011, .007, .012), "ink", W, 12, 8)
        b.ball((s * .066, -.1000, 1.722), (.013, .005, .009), "lip1", W, 12, 8, Matrix.Rotation(s * .6, 4, "Z"))
    b.tube([(-.040, -.1130, 1.738), (-.022, -.1215, 1.727), (0, -.1245, 1.723), (.022, -.1215, 1.727), (.040, -.1130, 1.738)], .0032, "leaf_dark", W, 7, level=0)


def hat_bellhop(b):
    on_head(b, 1.03)
    b.rings([loop(z, k) for z, k in ((1.690, -.003), (1.693, .003), (1.764, .001), (1.772, -.005), (1.775, -.030), (1.776, -.090))], "red", W, level=0)
    for low, high in ((1.692, 1.706), (1.752, 1.762)):
        b.rings([loop(z, k) for z, k in ((low - .001, .001), (low, .0060), (high, .0055), (high + .001, .001))], "gold", W, (False, False), 0)
    b.ball((0, .004, 1.780), (.013, .013, .009), "gold", W, 14, 8)
    b.text("GRAND", .020, "gold", lambda x, z: (x, .004 - .1255 * math.sqrt(max(.01, 1 - (x / .112) ** 2)), 1.729 + z), 1)
    b.tube([(-.104, -.010, 1.700), (-.099, -.030, 1.620), (-.080, -.055, 1.545), (-.040, -.095, 1.508), (0, -.105, 1.500), (.040, -.095, 1.508), (.080, -.055, 1.545), (.099, -.030, 1.620), (.104, -.010, 1.700)], .0028, "ink", W, 7, 2, 0)


def hat_diver(b):
    on_head(b)
    c, r = Vector((0, -.004, 1.640)), .178
    b.rings([[c + Vector((r * math.cos(t) * math.cos(2 * math.pi * i / 40), r * math.cos(t) * math.sin(2 * math.pi * i / 40), r * math.sin(t))) for i in range(40)] for t in [math.radians(-56 + 146 * j / 15) for j in range(15)] + [math.radians(89.5)]], "brass", W, level=0)
    b.rings([[(q * math.cos(2 * math.pi * i / 40), -.004 + q * math.sin(2 * math.pi * i / 40), z) for i in range(40)] for z, q in ((1.470, .100), (1.472, .128), (1.486, .132), (1.500, .126), (1.506, .098))], "gold", W, level=0)
    for i in range(10):
        a = 2 * math.pi * (i + .5) / 10
        b.ball((.129 * math.cos(a), -.004 + .129 * math.sin(a), 1.492), .0085, "brass", W, 8, 6)
    ports = ((Matrix.Rotation(math.radians(90), 4, "X"), .066), (Matrix.Rotation(math.radians(66), 4, "Y"), .042), (Matrix.Rotation(math.radians(-66), 4, "Y"), .042))
    for turn, q in ports:
        out = math.sqrt(r * r - q * q)
        b.turned([(q * 1.02, out - .014), (q * 1.26, out - .002), (q * 1.26, out + .010), (q * 1.10, out + .016), (q * .98, out + .010)], "gold", 30, c, turn)
        b.turned([(q * 1.00, out + .002), (q * .7, out + .010), (q * .35, out + .014), (.001, out + .015)], "glass", 30, c, turn)
        for i in range(8 if q > .05 else 6):
            a = 2 * math.pi * i / (8 if q > .05 else 6)
            b.ball(c + turn @ Vector((q * 1.18 * math.cos(a), q * 1.18 * math.sin(a), out + .012)), .0060, "brass", W, 8, 6)
    b.tube([(-.030, -.200, 1.688), (-.044, -.199, 1.664)], .0055, "white", W, 7, .4, 0)
    b.turned([(.020, 0), (.022, .006), (.014, .014), (.014, .030), (.018, .032), (.018, .040), (.002, .041)], "gold", 16, c + Vector((0, .02, r - .006)))


def hat_cheese(b):
    on_head(b, 1.0)
    tri = [(0, -.265), (.215, .150), (-.215, .150)]
    def outline(k):             # a wedge with round corners
        out = []
        for i, (x, y) in enumerate(tri):
            for q in range(6):
                a = [-math.pi, -.15, math.pi / 2 - .05][i] + q / 5 * [math.pi, math.pi / 2 + .20, math.pi / 2 + .20][i]
                out.append((x * .90 + (.018 + k) * math.cos(a), y * .92 + (.018 + k) * math.sin(a)))
        return out
    b.rings([[(x, y, z) for x, y in outline(k)] for z, k in ((1.704, -.006), (1.708, .000), (1.822, .000), (1.826, -.006))], lambda i, k: "orange" if i in (0, 2) else "mustard", W, level=0)
    away = Vector((.86, -.46, 0)).normalized()
    for s in (1, -1):
        for t, z, q in ((.25, 1.760, .020), (.48, 1.790, .012), (.52, 1.738, .014), (.74, 1.768, .022), (.90, 1.735, .010)):
            foot = Vector((s * tri[1][0] * .9 * t, tri[0][1] * .92 + (tri[1][1] - tri[0][1]) * .92 * t, z)) + Vector((away.x * s, away.y, 0)) * .0196
            go = Vector((.46 * s, .86, 0)).normalized()
            b.shape(circle(q, 16) if s > 0 else circle(q, 16), "brass", lambda u, v, o=0.0, foot=foot, go=go, s=s: foot + go * u * s + Vector((away.x * s, away.y, 0)) * o + Vector((0, 0, v)))
    for x, y, q in ((-.060, .060, .024), (.070, .020, .017), (.010, -.090, .016), (.110, .105, .014), (-.010, .110, .012)):
        b.shape(circle(q, 16), "brass", top(1.8272, x, y))


def rims(b, outline, color, glass, r=.0034, arms=None):
    """Glasses from any outline round (0, 0)."""
    for s in (1, -1):
        q = lambda x, z, o=0.0, s=s: (s * .038 + x, -.1080 + .10 * max(0, x * s) - o, 1.6390 + z)
        pts = outline(s)
        b.shape(pts, glass if isinstance(glass, str) else glass[0 if s > 0 else 1], q)
        b.shape(pts[::-1], color, lambda x, z, o=0.0, q=q: q(x, z, -.0010 - o))
        b.tube([q(x, z) for x, z in pts + pts[:2]], r, color, W, 7, level=0)
    b.tube([(-.012, -.108, 1.642), (0, -.113, 1.645), (.012, -.108, 1.642)], r, color, W, 7, level=0)
    temples(b, arms or color, y=-.100)


def face_heart(b):
    on_head(b)
    def heart(s):
        out = []
        for i in range(28):
            t = 2 * math.pi * i / 28
            out.append((.0315 * math.sin(t) ** 3, .0021 * (13 * math.cos(t) - 5 * math.cos(2 * t) - 2 * math.cos(3 * t) - math.cos(4 * t)) - .001))
        return out[::-1]
    rims(b, heart, "red", "maroon", .0040)


def face_3d(b):
    on_head(b)
    def pane(s):
        return [(-.0265, -.018), (.0265, -.018), (.0295, -.014), (.0295, .016), (.0265, .020), (-.0265, .020), (-.0295, .016), (-.0295, -.014)]
    rims(b, pane, "white", ("red", "teal"), .0050)


def face_beard(b):
    on_head(b)
    p = Builder(0)
    for i in range(21):
        a = math.radians(-86 + 8.6 * i)
        k = math.cos(a)
        p.ball((.083 * math.sin(a), -.002 - .090 * k, 1.622 - .086 * k ** .9), (.016 + .008 * k, .017 + .006 * k, .026 + .016 * k), "white", W, 14, 10)
    for x, y, z, rx, ry, rz in ((0, -.084, 1.500, .062, .040, .060), (0, -.090, 1.460, .050, .034, .056), (0, -.096, 1.418, .032, .024, .046), (.004, -.100, 1.386, .014, .012, .030)):
        p.ball((x, y, z), (rx, ry, rz), "white", W, 22, 14)
    b.fuse(p, .0042, 14, 3200, "white", W)
    for s in (1, -1):
        b.tube([(s * .001, -.127, 1.600), (s * .016, -.131, 1.603), (s * .034, -.124, 1.594), (s * .050, -.111, 1.588), (s * .062, -.099, 1.594), (s * .068, -.090, 1.606)], [.006, .0105, .0105, .0085, .005, .0015], "cream", W, 14, level=0)


def face_clown(b):
    on_head(b)
    rims(b, lambda s: circle(.0295, 26), "mustard", "white", .0050, "teal")
    for s in (1, -1):
        q = lambda x, z, o=0.0, s=s: (s * .038 + x, -.1080 + .10 * max(0, x * s) - o, 1.6390 + z)
        for k in range(4):      # crossed eyes
            a = math.pi / 2 * k
            b.shape([(.018 * math.cos(a) * .9, .018 * math.sin(a) * .9), (.0045 * math.cos(a + math.pi / 4), .0045 * math.sin(a + math.pi / 4)), (.0045 * math.cos(a - math.pi / 4), .0045 * math.sin(a - math.pi / 4))][::-1], "teal", raise_by(q, .0016))
    b.ball((0, -.139, 1.610), (.026, .025, .025), "red", W, 20, 14)
    b.ball((-.009, -.160, 1.620), (.006, .003, .005), "white", W, 8, 6)


def face_doctor(b):
    on_head(b)
    def cover(a, q, o=0.0):     # q: 0 at the chin, 1 on the nose
        ahead = .118 + .024 * math.sin(math.pi * (.25 + .62 * q))
        return Vector(((.090 - .010 * (1 - q)) * math.sin(a), .004 - ahead * math.cos(a) ** .9 - o * math.cos(a), 1.520 + .098 * q - .018 * abs(math.sin(a)) ** 2 * (q - .4)))
    angles = [math.radians(-66 + 132 * i / 20) for i in range(21)]
    outer = [[cover(a, j / 9, .0022 * (j % 2)) for a in angles] for j in range(10)]
    grid = [[(p, (math.sin(a), -math.cos(a), 0)) for p, a in zip(row, angles)] for row in outer]
    b.sheet(grid, "shirt_blue", .002)
    b.sheet([[(p, (-d[0], -d[1], 0)) for p, d in row] for row in grid], "white", .001)
    edge = outer[0] + [r[-1] for r in outer[1:]] + outer[-1][::-1][1:] + [r[0] for r in outer[::-1][1:]]
    b.tube(edge, .0026, "white", W, 6, level=0)
    for s in (1, -1):
        for q in (0, 1):
            e = cover(s * math.radians(66), q)
            b.tube([e, (s * .094, -.020, 1.588 + .034 * q), (s * .1000, .006, 1.606 + .034 * q), (s * .098, .026, 1.622 + .008 * q)], .0016, "white", W, 5, level=0)


def bag_guitar(b):
    on_back(b); straps(b, "leather")
    base = b.post
    turn = Matrix.Translation((0, .185, 1.130)) @ Matrix.Rotation(.52, 4, "Y")
    p = Builder(0)
    p.post = lambda v: turn @ Vector(v)
    p.ball((0, 0, -.060), (.135, .042, .115), "orange", W, 28, 14); p.ball((0, 0, .075), (.100, .040, .085), "orange", W, 28, 14); p.ball((0, 0, .010), (.090, .040, .080), "orange", W, 24, 12)
    b.fuse(p, .0065, 3, 3600, "orange", W)
    b.post = lambda v: base(turn @ Vector(v))
    b.block((0, .006, .300), (.040, .024, .340), "wood_dark", .006); b.block((0, .000, .505), (.062, .022, .100), "ink", .008)
    b.turned([(.030, .0425), (.036, .0455), (.030, .047)], "wood_dark", 24, (0, 0, .040), Matrix.Rotation(math.radians(-90), 4, "X")); b.shape(circle(.031, 24, 0, .040), "ink", back(.0462))
    b.block((0, .044, -.080), (.080, .010, .018), "wood_dark", .003)
    for i in range(4):
        x = -.012 + i * .008
        b.tube([(x, .052, -.080), (x, .050, .060), (x * .9, .022, .300), (x * .9, .016, .470)], .0011, "white", W, 4, level=0)
        for s in (1, -1):
            if i < 3: b.ball((s * .038, .000, .475 + i * .028), (.010, .006, .007), "steel", W, 8, 6)
    for i in range(5): b.block((0, .0185, .200 + i * .052), (.041, .003, .004), "steel", .001)
    b.shape(star(.022), "cream", back(.0440, .062, -.105))
    b.post = base


def bag_turtle(b):
    on_back(b); straps(b, "leaf_dark"); on_back(b, .022)
    c = Vector((0, .160, 1.205))
    b.ball(c, (.152, .040, .182), "tan", W, 30, 14)
    dome = lambda x, z, o=0.0: Vector((c.x - x, c.y + .012 + (.100 + o) * math.sqrt(max(.0, 1 - (x / .143) ** 2 - (z / .172) ** 2)), c.z + z))
    b.rings([[c + Vector((.143 * math.cos(t) * math.cos(a), .012 + .100 * math.sin(t), .172 * math.cos(t) * math.sin(a))) for a in [2 * math.pi * i / 32 for i in range(32)]][::-1] for t in [math.radians(k) for k in (0, 14, 28, 42, 56, 70, 82, 89.5)]], "leaf_dark", W, level=0)
    spots = [(0, 0, .046)] + [(.078 * math.cos(a), .092 * math.sin(a), .034) for a in [math.pi / 6 + math.pi * i / 3 for i in range(6)]]
    for x, z, r in spots:
        hexagon = [(r * math.cos(math.pi * k / 3 + (math.pi / 6 if x or z else 0)), r * math.sin(math.pi * k / 3 + (math.pi / 6 if x or z else 0))) for k in range(6)]
        fine = [((p[0] * (3 - q) + n[0] * q) / 3, (p[1] * (3 - q) + n[1] * q) / 3) for p, n in zip(hexagon, hexagon[1:] + hexagon[:1]) for q in range(3)]
        rows = [[dome(x + u * k, z + v * k, o) for u, v in fine] for k, o in ((1.0, .000), (.92, .007), (.5, .010), (.02, .011))]
        b.rings(rows if (rows[0][1] - rows[0][0]).cross(rows[1][0] - rows[0][0]).y > 0 else [r[::-1] for r in rows], "leaf", W, level=0)
    p = Builder(0)
    p.ball((0, .190, 1.420), (.048, .050, .052), "leaf", W, 18, 12); p.tube([(0, .165, 1.340), (0, .175, 1.400)], .030, "leaf", W, 12, level=0)
    for s in (1, -1):
        p.ball((s * .150, .165, 1.320), (.050, .018, .034), "leaf", W, 14, 8, Matrix.Rotation(s * .6, 4, "Y")); p.ball((s * .130, .165, 1.080), (.040, .018, .034), "leaf", W, 14, 8, Matrix.Rotation(-s * .7, 4, "Y"))
    b.fuse(p, .005, 2, 2400, "leaf", W)
    for s in (1, -1): b.ball((s * .024, .229, 1.436), .010, "ink", W, 10, 8); b.ball((s * .022, .2375, 1.440), .0032, "white", W, 6, 5)
    b.tube([(-.018, .236, 1.408), (0, .242, 1.402), (.018, .236, 1.408)], .002, "leaf_dark", W, 6, level=0)


def bag_basket(b):
    on_back(b); straps(b, "leather"); on_back(b, .030)
    ring = lambda z, k=0.0, n=40: [(( .088 + (z - 1.04) * .19 + k) * 1.12 * math.cos(2 * math.pi * i / n), .232 + (.088 + (z - 1.04) * .19 + k) * .84 * math.sin(2 * math.pi * i / n), z) for i in range(n)]
    b.rings([ring(1.040, -.010), ring(1.044), ring(1.355), ring(1.358, -.012), ring(1.330, -.014), ring(1.328, -.10)], "tan", W, level=0)
    for j in range(9):
        r = ring(1.062 + j * .033, .002)
        b.tube([(x + (x * .030 if (i + j) % 2 else 0), y + ((y - .232) * .030 if (i + j) % 2 else 0), z) for i, (x, y, z) in enumerate(r)] + [r[0]], .0055, "straw" if j % 2 else "wood", W, 6, level=0)
    r = ring(1.357, .000); b.tube(r + [r[0]], .0105, "wood_dark", W, 8, level=0)
    for i in range(34):
        a, q = i * 2.4, .118 * math.sqrt((i + .5) / 34)
        b.ball((q * 1.10 * math.cos(a), .232 + q * .82 * math.sin(a), 1.372 + .046 * (1 - (q / .118) ** 2)), .0215, ("maroon", "maroon", "leaf")[i % 3 if i % 5 == 0 else 0], W, 10, 7)
    for t in (.5, 2.6):
        m = Matrix.Translation((.060 * math.cos(t), .232 + .05 * math.sin(t), 1.428)) @ Matrix.Rotation(t, 4, "Z") @ Matrix.Rotation(-.3, 4, "Y")
        leaf = [(.052 * k * math.cos(a), .052 * k * math.sin(a)) for a, k in ((0, 1), (.5, .62), (1.0, .95), (1.7, .55), (2.3, .75), (3.14, .3), (3.98, .75), (4.58, .55), (5.28, .95), (5.78, .62))]
        b.shape(leaf, "leaf", lambda x, y, o=0.0, m=m: m @ Vector((x, y, o))); b.shape(leaf[::-1], "leaf_dark", lambda x, y, o=0.0, m=m: m @ Vector((x, y, -.001 - o)))


def bag_tv(b):
    on_back(b); straps(b, "leather"); on_back(b, .030)
    b.block((0, .235, 1.205), (.310, .190, .240), "wood", .022); b.block((0, .334, 1.205), (.286, .012, .216), "wood_dark", .005)
    b.block((-.030 * -1, .343, 1.208), (.200, .012, .176), "charcoal", .005)
    face = lambda x, z, o=0.0: (.030 - x, .3500 + .010 * (1 - (x / .095) ** 2) * (1 - (z / .080) ** 2) + o, 1.208 + z)
    b.sheet([[(face(-.088 + .176 * i / 10, -.074 + .148 * j / 8), (0, 1, 0)) for i in range(11)] for j in range(9)], "teal", .001)
    for s in (1, -1): b.shape(circle(.012, 16, s * .034, .022), "cream", raise_by(face, .0022))
    smile = [(.052 * math.cos(a), .046 * math.sin(a) - .004) for a in [math.pi + math.pi * i / 12 for i in range(13)]]
    b.shape(smile + [(x * .74, z * .66 - .004) for x, z in smile[::-1]], "cream", raise_by(face, .0022))
    for z in (1.262, 1.216): b.turned([(.017, 0), (.017, .010), (.012, .016), (.001, .017)], "brass", 16, (-.108, .339, z), Matrix.Rotation(math.radians(-90), 4, "X"))
    for k in range(4): b.block((-.108, .3415, 1.172 - k * .013), (.036, .005, .006), "ink", .001)
    for s in (1, -1): b.tube([(s * .012, .235, 1.322), (s * .075, .235, 1.420)], .0030, "steel", W, 6, level=0); b.ball((s * .076, .235, 1.422), .0085, "red", W, 10, 8)
    b.turned([(.034, 0), (.030, .012), (.012, .018)], "charcoal", 18, (0, .235, 1.321))


def bag_jetpack(b):
    on_back(b); straps(b, "charcoal"); on_back(b, .022)
    b.block((0, .160, 1.230), (.120, .060, .220), "charcoal", .012); b.block((0, .196, 1.290), (.070, .016, .050), "mustard", .005); b.block((0, .196, 1.215), (.070, .012, .060), "steel", .004)
    b.shape(circle(.014, 16, 0, .006), "red", back(.2050, 0, 1.290))
    for s in (1, -1):
        at = (s * .088, .205, 1.0)
        b.turned([(.040, .075), (.060, .085), (.064, .105), (.064, .330), (.060, .338)], "steel", 26, at)
        b.turned([(.0625, .334), (.062, .352), (.050, .392), (.026, .424), (.002, .436)], "red", 26, at)
        b.turned([(.0665, .140), (.0675, .142), (.0675, .162), (.0665, .164)], "mustard", 26, at); b.turned([(.0665, .285), (.0675, .287), (.0675, .300), (.0665, .302)], "red", 26, at)
        b.turned([(.026, .078), (.034, .050), (.048, .018), (.052, .010), (.046, .012), (.026, .050)], "charcoal", 22, at)
        b.turned([(.040, .024), (.030, -.030), (.014, -.075), (.001, -.095)], "orange", 18, at); b.turned([(.030, .022), (.020, -.020), (.001, -.052)], "mustard", 14, (at[0], at[1] + .004, at[2] - .002))
        b.shape([(0, 0), (.055, -.020), (.055, .012), (0, .090)] if s > 0 else [(0, 0), (0, .090), (-.055, .012), (-.055, -.020)], "red", lambda x, z, o=0.0, s=s: (s * .150 + x, .205 + o, 1.090 + z))
        b.shape(([(0, 0), (.055, -.020), (.055, .012), (0, .090)] if s > 0 else [(0, 0), (0, .090), (-.055, .012), (-.055, -.020)])[::-1], "red", lambda x, z, o=0.0, s=s: (s * .150 + x, .203 - o, 1.090 + z))


def folded_rig(b):
    """The rig worker's overalls, folded up with gloves on top: how the outfit lies on show."""
    for i, (w, h) in enumerate(((.40, .050), (.385, .045), (.37, .040))):
        z = .025 + i * .047
        b.block((0, 0, z), (w, .29 - i * .01, h), "orange", .018); b.block((0, -.1455 + i * .005, z), (w * .97, .006, .012), "steel", .002)
    b.block((0, -.02, .1405), (.36, .040, .006), "steel", .002); b.block((-.10, .06, .1405), (.10, .070, .006), "cream", .002); b.text("RIG 7", .026, "ink", top(.1446, -.10, .06), 1)
    for s in (1, -1): b.block((s * .035 + .09, .065, .150), (.050, .085, .022), "mustard", .009, Matrix.Rotation(s * .2, 4, "Z"))


for _f in (hat_beret, hat_viking, hat_wizard, hat_bunny, hat_frog, hat_bellhop, hat_diver, hat_cheese, face_heart, face_3d, face_beard, face_clown, face_doctor, bag_guitar, bag_turtle, bag_basket, bag_tv, bag_jetpack, folded_rig):
    PROPS[_f.__name__] = (_f, ())


# ================================================================== the third collection
def hat_santa(b):
    on_head(b, 1.04)
    b.rings([moved(loop(z, k), dx, dy) for z, k, dx, dy in ((1.700, -.002, 0, 0), (1.740, -.004, 0, 0), (1.780, -.022, .004, .002), (1.815, -.046, .018, .008), (1.836, -.066, .044, .014))], "red", W, level=0)
    bent(b, [(.036, .016, 1.822), (.070, .020, 1.832), (.104, .024, 1.814), (.128, .026, 1.776), (.138, .026, 1.734)], [.050, .042, .033, .024, .014], "red", 18)
    p = Builder(0)
    for x, y, z in loop(1.695, .008, 26): p.ball((x, y, z), (.021, .021, .021), "white", W, 10, 7)
    b.fuse(p, .0045, 2, 2200, "white", W)
    b.ball((.139, .026, 1.712), (.027, .027, .027), "white", W, 16, 11)


def hat_racer(b):
    on_head(b, 1.07)
    C["dome"](b, "red", 1.665, .148, None, 44)
    b.rings([loop(z, k) for z, k in ((1.652, -.004), (1.655, .004), (1.670, .005), (1.673, -.002))], "ink", W, level=0)
    for x, w, color in ((0, .024, "white"), (.034, .010, "navy"), (-.034, .010, "navy")):
        rows = []
        for t in range(16, 168, 8):
            c = math.copysign(abs(math.cos(math.radians(t))) ** .75, math.cos(math.radians(t)))
            rows.append([(Vector((x + q * w, .004 - c * .1215 * math.sqrt(1 - ((x + q * w) / .125) ** 2), 1.668 + .1465 * math.sin(math.radians(t)) * math.sqrt(1 - ((x + q * w) / .125) ** 2))), (0, -c, math.sin(math.radians(t)))) for q in (-.5, 0, .5)])
        b.sheet(rows, color, .0025)
    C["visor"](b, "ink", 1.704, .044, .25)
    for s in (1, -1):
        b.shape(circle(.024, 26), "white", lambda u, v, o=0.0, s=s: (s * (.1085 + o), -s * -u if False else .010 + s * u, 1.712 + v)); b.text("7", .036, "ink", lambda u, v, o=0.0, s=s: (s * (.1100 + o), .010 + s * u, 1.712 + v), 1)
        b.tube([(s * .101, -.008, 1.664), (s * .099, -.028, 1.600), (s * .078, -.058, 1.540), (s * .036, -.095, 1.506), (0, -.104, 1.500)], .0036, "ink", W, 7, 2, 0)


def hat_gondola(b):
    on_head(b, 1.04)
    brim(b, "straw", 1.702, .064, None, .008)
    b.rings([loop(z, k) for z, k in ((1.694, -.002), (1.752, .000), (1.758, -.005), (1.759, -.030), (1.759, -.090))], "straw", W, level=0)
    b.rings([loop(z, k) for z, k in ((1.708, -.002), (1.709, .004), (1.740, .004), (1.741, -.002))], "red", W, (False, False), 0)
    for q in (.35, .68): r = loop(1.7055, .064 * q); b.tube(r + [r[0]], .0018, "wood", W, 4, level=0)
    for k, (dx, dz) in enumerate(((.014, -.120), (-.012, -.150))):
        rows = [[(Vector((dx * t + q * .013, .131 + .022 * math.sin(t * 2.6) + .003 * k, 1.722 + dz * t)), (0, 1, 0)) for q in (1, 0, -1)] for t in [i / 9 for i in range(10)]]
        b.sheet(rows, "red" if k else "red_dark", .0016); b.sheet([[(p, (0, -1, 0)) for p, d in r] for r in rows], "red_dark", .0004)


def hat_pharaoh(b):
    on_head(b, 1.04)
    C["dome"](b, "gold", 1.690, .108, None, 44)
    def flap(s):        # the striped cloth down both sides of the face
        outer = [(.106, .030), (.128, .012), (.150, -.004), (.160, -.020), (.150, -.034), (.112, -.040)]
        rows = []
        for i in range(13):
            t = i / 12; z = 1.735 - .270 * t; wide = .80 + .42 * math.sin(math.pi * min(1, t * 1.02) * .62) - .34 * max(0, t - .72) / .28
            rows.append([(s * (.096 + (x - .096) * wide), y - .010 * t, z) for x, y in outer] + [(s * (.094 + (x - .096) * wide * .84), y + .012 - .010 * t, z) for x, y in outer[::-1]])
        return rows if s > 0 else [r[::-1] for r in rows]
    for s in (1, -1): b.rings(flap(s), lambda r, k: "navy" if r % 2 else "gold", W, level=0)
    b.rings([loop(z, k) for z, k in ((1.690, -.002), (1.693, .008), (1.716, .008), (1.719, .000))], "navy", W, level=0)
    b.rings([loop(z, k) for z, k in ((1.699, .004), (1.701, .011), (1.709, .011), (1.711, .004))], "gold", W, (False, False), 0)
    bent(b, [(0, -.128, 1.700), (0, -.146, 1.722), (0, -.136, 1.750), (0, -.144, 1.778), (0, -.166, 1.786)], [.009, .010, .010, .011, .005], "gold", 12)     # the cobra
    b.ball((0, -.139, 1.762), (.021, .006, .022), "brass", W, 14, 9)
    for s in (1, -1): b.ball((s * .007, -.158, 1.791), .0032, "red", W, 8, 6)


def hat_pilot(b):
    on_head(b, 1.03)
    C["dome"](b, "leather", 1.690, .114, None, 44)
    for s in (1, -1):
        b.rings([[(s * (.096 + d), .006 + r * math.cos(a), 1.652 + r * 1.35 * math.sin(a)) for a in [2 * math.pi * i / 22 for i in range(22)]][::s] for r, d in ((.026, -.004), (.034, .002), (.034, .010), (.026, .016), (.002, .018))], "leather", W, level=0)
        b.ball((s * .114, .006, 1.652), (.004, .008, .008), "brass", W, 10, 7)
        b.tube([(s * .101, -.008, 1.612), (s * .086, -.045, 1.555), (s * .046, -.088, 1.510)], .0045, "leather", W, 7, 2, 0)
        c = Vector((s * .040, -.112, 1.748)); lean = Matrix.Rotation(math.radians(64), 4, "X") @ Matrix.Rotation(s * math.radians(14), 4, "Y")
        b.turned([(.026, -.010), (.032, -.006), (.033, .006), (.029, .012), (.025, .010)], "brass", 28, c, lean); b.turned([(.0255, .000), (.0255, .007), (.012, .011), (.001, .012)], "teal", 26, c, lean)
    b.tube([(-.012, -.122, 1.748), (0, -.126, 1.750), (.012, -.122, 1.748)], .005, "brass", W, 8, level=0)
    r = loop(1.742, .0015, 48); b.rings([loop(z, k) for z, k in ((1.731, -.004), (1.732, .0035), (1.748, .001), (1.749, -.006))], "wood_dark", W, (False, False), 0)
    b.rings([loop(z, k) for z, k in ((1.684, -.003), (1.687, .005), (1.700, .005), (1.703, -.002))], "cream", W, level=0)


def hat_octopus(b):
    on_head(b, 1.03)
    p = Builder(0)
    p.ball((0, .010, 1.790), (.104, .108, .092), "orange", W, 26, 16); p.ball((0, .004, 1.722), (.108, .122, .040), "orange", W, 24, 12)
    for i in range(8):
        a = 2 * math.pi * (i + .5) / 8 - math.pi / 2; c, s = math.cos(a), math.sin(a); drop = (.050, .085, .100, .085)[i % 4] if abs(s) < .8 or s > 0 else .030
        curl = .030 * (1 if i % 2 else -1)
        p.tube([(.090 * c, .004 + .104 * s, 1.722), (.122 * c, .004 + .138 * s, 1.708), (.140 * c - s * curl * .4, .004 + .154 * s + c * curl * .4, 1.708 - drop * .55), (.146 * c - s * curl, .004 + .160 * s + c * curl, 1.708 - drop), (.164 * c - s * curl * 1.5, .004 + .178 * s + c * curl * 1.5, 1.700 - drop * .92)], [.030, .026, .019, .013, .007], "orange", W, 12, level=1)
    b.fuse(p, .0055, 4, 6000, "orange", W)
    for s in (1, -1):
        b.ball((s * .040, -.082, 1.806), (.024, .018, .026), "white", W, 16, 11); b.ball((s * .038, -.0975, 1.806), (.011, .006, .014), "ink", W, 12, 8); b.ball((s * .034, -.1030, 1.812), (.0035, .002, .004), "white", W, 6, 5)
    ring(b, .010, .0032, "red_dark", (0, -.0975, 1.768), Matrix.Rotation(math.pi / 2, 4, "X"), 16, 6)
    for x, y, z, r in ((.060, .010, 1.866, .013), (-.030, .040, 1.876, .016), (-.074, -.010, 1.842, .010), (.020, -.030, 1.876, .009)): b.ball((x, y, z), (r, r, r * .7), "red_dark", W, 12, 7)


def hat_thimble(b):
    on_head(b, 1.05)
    rows = ((1.684, -.003), (1.686, .010), (1.692, .013), (1.700, .010), (1.704, .003), (1.780, -.006), (1.850, -.016), (1.872, -.024), (1.884, -.040), (1.888, -.090))
    b.rings([loop(z, k) for z, k in rows], "steel", W, level=0)
    b.rings([loop(z, k) for z, k in ((1.714, .000), (1.716, .0052), (1.726, .0045), (1.728, -.002))], "gold", W, (False, False), 0)
    for j in range(7):          # dimples all over
        z = 1.744 + j * .0185; k = -.002 - (z - 1.74) * .125
        r = loop(z, k + .0006, 88)
        for i in range(0, 88, 4):
            x, y, zz = r[(i + (j % 2) * 2) % 88]
            b.ball((x, y, zz), (.0042, .0042, .0050), "grey", W, 6, 4)


def hat_propeller(b):
    on_head(b, 1.03)
    n = 48
    rows = [[(x, y, z) for x, y, z in loop(1.690, 0, n)]] + [[(.103 * math.cos(math.radians(t)) ** .75 * math.cos(2 * math.pi * i / n), .004 + .119 * math.cos(math.radians(t)) ** .75 * math.sin(2 * math.pi * i / n), 1.692 + .112 * math.sin(math.radians(t))) for i in range(n)] for t in (12, 24, 36, 48, 60, 72, 82, 89)]
    b.rings(rows, lambda r, k: ("red", "mustard", "teal", "cream")[k // 6 % 4], W, level=0)
    C["visor"](b, "red", 1.700, .040, .28)
    b.rings([loop(z, k) for z, k in ((1.682, -.004), (1.685, .003), (1.698, .003), (1.701, -.002))], "navy", W, level=0)
    b.tube([(0, .004, 1.800), (0, .004, 1.842)], .005, "steel", W, 8, level=0); b.ball((0, .004, 1.846), (.012, .012, .010), "red", W, 12, 8)
    for s in (1, -1):
        m = Matrix.Translation((0, .004, 1.842)) @ Matrix.Rotation(.5, 4, "Z")
        b.rings([[m @ Vector((s * x, w * math.cos(a), .0035 * math.sin(a) + s * w * math.cos(a) * .45)) for a in [2 * math.pi * i / 14 for i in range(14)]][::s] for x, w in ((.008, .006), (.030, .016), (.062, .021), (.088, .017), (.098, .006))], "mustard" if s > 0 else "teal", W, level=0)


def hat_chicken(b):
    on_head(b, 1.04)
    p = Builder(0)
    p.ball((0, .020, 1.770), (.112, .128, .080), "white", W, 26, 15); p.ball((0, .118, 1.806), (.050, .060, .054), "white", W, 16, 11)
    p.tube([(0, -.070, 1.790), (0, -.104, 1.836), (0, -.112, 1.876)], [.058, .044, .040], "white", W, 16, level=1); p.ball((0, -.114, 1.884), (.041, .042, .040), "white", W, 18, 12)
    for s in (1, -1): p.ball((s * .106, .030, 1.768), (.026, .078, .046), "white", W, 18, 11, Matrix.Rotation(-.22, 4, "X"))
    for x, z in ((0, 1.880), (.026, 1.866), (-.026, 1.866)): p.tube([(x, .130, 1.820), (x * 1.5, .176, z)], [.026, .010], "white", W, 10, level=1)
    b.fuse(p, .0055, 4, 4600, "white", W)
    for y, z, r in ((-.140, 1.922, .012), (-.118, 1.932, .015), (-.094, 1.926, .012)): b.ball((0, y, z), (.008, r, r * 1.2), "red", W, 12, 8)
    b.rings([[(w * math.cos(a), y, 1.880 + h * math.sin(a)) for a in [2 * math.pi * i / 12 for i in range(12)]][::-1] for y, w, h in ((-.184, .001, .001), (-.168, .008, .007), (-.148, .014, .012))], "orange", W, level=0)
    b.ball((0, -.154, 1.858), (.008, .008, .014), "red", W, 10, 7)
    for s in (1, -1): b.ball((s * .031, -.139, 1.894), .0072, "ink", W, 10, 7); b.ball((s * .033, -.1445, 1.897), .0022, "white", W, 6, 5)
    b.rings([loop(z, k) for z, k in ((1.684, -.003), (1.687, .010), (1.706, .013), (1.722, .006), (1.725, -.010))], "straw", W, level=0)


def face_pig(b):
    on_head(b)
    b.rings([[(w * math.cos(a), y, 1.606 + h * math.sin(a)) for a in [2 * math.pi * i / 28 for i in range(28)]][::-1] for y, w, h in ((-.154, .026, .021), (-.156, .032, .027), (-.150, .035, .030), (-.110, .033, .028), (-.102, .024, .020))], "lip1", W, level=0)
    for s in (1, -1): b.ball((s * .0115, -.1555, 1.607), (.0060, .003, .0098), "lip3", W, 12, 8)
    for s in (1, -1): b.tube([(s * .033, -.112, 1.606), (s * .066, -.090, 1.618), (s * .0985, -.010, 1.632), (s * .0985, .060, 1.638), (s * .066, .112, 1.640), (0, .127, 1.640)], .0018, "cream", W, 5, level=0)


def face_alien(b):
    on_head(b)
    def eye(s):
        out = []
        for i in range(30):
            t = 2 * math.pi * i / 30; x, z = .0335 * math.cos(t) * (1 + .10 * math.cos(t)), .0215 * math.sin(t)
            out.append((s * (x * .92 - z * -.38) if s > 0 else -(x * .92 - z * -.38), z * .92 + x * .38))
        return out if s > 0 else out[::-1]
    rims(b, eye, "leaf", "ink", .0052, "leaf_dark")
    for s in (1, -1):
        q = lambda x, z, o=0.0, s=s: (s * .038 + x, -.1080 + .10 * max(0, x * s) - o, 1.6390 + z)
        b.shape([(x * 1.0 + s * -.004, z + .004) for x, z in circle(.0050, 12)], "white", raise_by(q, .0020))
        b.tube([(s * .030, -.106, 1.668), (s * .040, -.112, 1.706), (s * .052, -.120, 1.738)], .0026, "leaf_dark", W, 7, level=0); b.ball((s * .053, -.1205, 1.744), .0105, "leaf", W, 14, 9)


def face_cucumber(b):
    on_head(b)
    for s in (1, -1):
        q = lambda x, z, o=0.0, s=s: (s * .036 + x, -.1070 + .16 * max(0, x * s) - o, 1.6390 + z)
        ringed = lambda r, o: [Vector(q(r * math.cos(a), r * math.sin(a), o)) for a in [2 * math.pi * i / 30 for i in range(30)]]
        b.rings([ringed(.0255, -.004), ringed(.0290, -.002), ringed(.0290, .005), ringed(.0262, .0068)], "leaf_dark", W, (True, False), 0)
        b.rings([ringed(.0262, .0068), ringed(.0200, .0072), ringed(.0010, .0074)], "c_cuke" if "c_cuke" in C["PALETTE"] else "grass", W, (False, True), 0)
        b.shape(circle(.0165, 24), "cream", raise_by(q, .0084))
        for k in range(8): a = 2 * math.pi * k / 8 + .2; b.shape([(.0110 * math.cos(a) + .0032 * math.cos(a + d) * w, .0110 * math.sin(a) + .0032 * math.sin(a + d) * w) for d, w in ((0, 1), (1.57, .5), (3.14, 1), (4.71, .5))], "leaf", raise_by(q, .0096))
    # A folded towel round the head
    b.rings([loop(z, k) for z, k in ((1.672, .000), (1.676, .008), (1.694, .011), (1.712, .008), (1.716, .000))], "white", W, level=0); b.rings([loop(z, k) for z, k in ((1.690, .008), (1.692, .0135), (1.698, .0135), (1.700, .008))], "teal", W, (False, False), 0)


def bag_egg(b):
    """A cracked dinosaur egg with somebody looking out."""
    on_back(b); straps(b, "leather"); on_back(b, .034)
    n = 36; c = Vector((0, .232, 1.170))
    egg = lambda t, a: c + Vector((.138 * math.cos(t) * math.cos(a) * (1 - .10 * math.sin(t)), .112 * math.cos(t) * math.sin(a) * (1 - .10 * math.sin(t)), .172 * math.sin(t)))
    ts = [math.radians(k) for k in (-88, -72, -54, -36, -18, 0, 14)]
    rim = [math.radians(27 + (9 if i % 4 == 0 else -5 if i % 4 == 2 else 1)) for i in range(n)]
    rows = [[egg(t, 2 * math.pi * i / n) for i in range(n)] for t in ts] + [[egg(rim[i], 2 * math.pi * i / n) for i in range(n)]]
    inner = [[c + (p - c) * .93 for p in r] for r in rows[:4:-1]]
    b.rings(rows + inner, "cream", W, (True, True), 0)
    for t, a, r in ((-.15, 1.45, .026), (-.55, 2.2, .020), (.12, 2.35, .016), (-.62, .95, .018), (-.05, .70, .020), (-.90, 1.6, .014), (.20, 1.05, .012)):
        o = egg(t, a); u = (egg(t, a - .02) - o).normalized(); v = (egg(t + .02, a) - o).normalized(); w = u.cross(v); w = w if w.dot(o - c) > 0 else -w
        pts = circle(r, 14); b.shape(pts if u.cross(v).dot(w) > 0 else pts[::-1], "leaf", lambda x, y, lift=0.0, o=o, u=u, v=v, w=w: o + u * x + v * y + w * (.0025 + lift) - w * (x * x + y * y) * 3.6)
    p = Builder(0)
    p.ball((0, .232, 1.290), (.074, .070, .066), "leaf", W, 20, 13); p.ball((0, .290, 1.276), (.046, .044, .034), "leaf", W, 16, 11)
    b.fuse(p, .005, 3, 2200, "leaf", W)
    for s in (1, -1):
        b.ball((s * .034, .284, 1.318), (.017, .015, .018), "white", W, 14, 9); b.ball((s * .034, .2965, 1.320), (.008, .005, .010), "ink", W, 10, 7); b.ball((s * .014, .331, 1.284), (.004, .003, .003), "leaf_dark", W, 7, 5)
        for k in range(3): b.ball((s * .066 + (k - 1) * .011, .300, 1.246), (.0065, .012, .008), "leaf", W, 9, 6)
    for i, z in enumerate((1.352, 1.340, 1.316)): b.rings([[(.0 + r * math.cos(a) * .4, .238 - i * .036 + r * math.sin(a), z + h) for a in [2 * math.pi * k / 8 for k in range(8)]] for r, h in ((.016, -.010), (.010, .010), (.001, .024))], "orange", W, level=0)


def bag_cauldron(b):
    on_back(b); straps(b, "wood_dark"); on_back(b, .040)
    b.turned([(.020, -.120), (.075, -.112), (.118, -.070), (.132, -.010), (.122, .050), (.104, .078), (.104, .088), (.118, .094), (.118, .108), (.106, .112), (.096, .106), (.094, .080)], "black", 34, (0, .240, 1.190))
    b.turned([(.097, .060), (.097, .092), (.050, .096), (.001, .097)], "leaf", 30, (0, .240, 1.190))
    for x, y, r in ((.030, .020, .024), (-.036, .000, .019), (.004, -.040, .016), (-.012, .044, .013), (.060, -.022, .012)): b.ball((x, .240 + y, 1.290), (r, r, r * .9), "grass" if r > .017 else "leaf", W, 14, 9)
    for x, y, z, r in ((.020, .02, 1.345, .012), (-.024, -.01, 1.366, .009), (.004, .0, 1.398, .007)): b.ball((x, .240 + y, z), r, "grass", W, 10, 7)
    for s in (1, -1):
        ring(b, .024, .0055, "brass", (s * .136, .240, 1.236), Matrix.Rotation(math.pi / 2, 4, "Y"), 20, 7); b.turned([(.014, -.040), (.018, -.030), (.012, 0)], "black", 12, (s * .070, .282, 1.092)); b.turned([(.014, -.040), (.018, -.030), (.012, 0)], "black", 12, (s * .070, .198, 1.092))
    b.tube([(-.040, .250, 1.250), (-.078, .270, 1.420)], .0075, "wood", W, 9, level=0)
    b.shape(star(.030), "mustard", lambda x, z, o=0.0: (-x, .240 + .1335 * math.sqrt(max(.1, 1 - (x / .134) ** 2)) + o, 1.180 + z))


def bag_snail(b):
    on_back(b); straps(b, "wood_dark"); on_back(b, .034)
    c = Vector((0, .205, 1.215)); pts, rad = [], []
    for i in range(64):         # the shell: a tube that rolls up
        t = i / 63; a = t * 2 * math.pi * 2.6 + .9; r = .112 * (1 - t) ** .86
        pts.append(c + Vector((r * math.cos(a), .050 * t, r * math.sin(a)))); rad.append(.056 * (1 - t) ** .80 + .004)
    u0 = Vector((0, 1, 0)); out = []
    for i, (p, r) in enumerate(zip(pts, rad)):
        d = (pts[min(i + 1, 63)] - pts[max(i - 1, 0)]).normalized(); v = d.cross(u0).normalized(); u = v.cross(d)
        out.append([p + u * (r * math.cos(2 * math.pi * k / 16)) + v * (r * math.sin(2 * math.pi * k / 16)) for k in range(16)])
    b.rings(out, lambda i, k: "wood" if i // 4 % 3 else "wood_dark", W, level=0)
    p = Builder(0)
    p.tube([(-.130, .205, 1.050), (-.040, .205, 1.040), (.060, .205, 1.046), (.120, .205, 1.090), (.142, .205, 1.180), (.146, .212, 1.250)], [.012, .034, .042, .040, .034, .036], "straw", W, 16, level=1); p.ball((.148, .216, 1.268), (.040, .038, .038), "straw", W, 16, 11)
    b.fuse(p, .005, 3, 2600, "straw", W)
    for s in (1, -1):
        b.tube([(.148 + s * .018, .220, 1.294), (.150 + s * .030, .226, 1.346)], [.007, .005], "straw", W, 9, level=0); b.ball((.150 + s * .031, .227, 1.354), .0125, "white", W, 12, 8); b.ball((.150 + s * .031, .2375, 1.355), .0062, "ink", W, 9, 6)
    b.tube([(.132, .2525, 1.262), (.148, .2565, 1.256), (.164, .2525, 1.262)], .0022, "wood_dark", W, 6, level=0)


def bag_fishbowl(b):
    on_back(b); straps(b, "navy"); on_back(b, .036)
    c = Vector((0, .236, 1.205))
    b.turned([(.001, -.128), (.070, -.122), (.112, -.084), (.132, -.020), (.130, .030), (.115, .070)], "teal", 36, c)                      # water
    b.turned([(.115, .070), (.118, .071), (.001, .073)], "glass", 36, c)
    b.turned([(.092, .098), (.098, .092), (.110, .096), (.110, .106), (.098, .110), (.092, .104)], "glass", 36, c)
    for k in range(3): a = .6 + 2.1 * k; b.tube([c + Vector((.1335 * math.cos(t) * math.cos(a), .1335 * math.cos(t) * math.sin(a), .020 + .098 * math.sin(t))) for t in [math.radians(d) for d in range(8, 58, 8)]], .0035, "glass", W, 7, level=0)
    for s in (1, -1): b.turned([(.128, -.050), (.140, -.046), (.140, -.034), (.130, -.030)], "steel", 36, c) if s > 0 else None
    def fish(at, size, color, turn):
        m = Matrix.Translation(at) @ Matrix.Rotation(turn, 4, "Y")
        b.ball(m @ Vector((0, 0, 0)), (size, size * .34, size * .62), color, W, 16, 10, Matrix.Rotation(turn, 4, "Y"))
        for s in (1, -1): b.ball(m @ Vector((-size * 1.25, 0, s * size * .34)), (size * .46, size * .12, size * .26), color, W, 10, 7, Matrix.Rotation(turn + s * .6, 4, "Y"))
        b.ball(m @ Vector((size * .55, size * .27, size * .14)), size * .16, "white", W, 9, 6); b.ball(m @ Vector((size * .60, size * .39, size * .14)), size * .085, "ink", W, 8, 5)
    fish(c + Vector((.020, .128, .010)), .042, "orange", .15); fish(c + Vector((-.058, .108, -.052)), .024, "mustard", -2.9)
    for x, z, r in ((.075, .040, .007), (.084, .060, .005), (.066, .056, .004)): b.ball(c + Vector((x, .100, z)), r, "white", W, 8, 6)
    for x, h in ((-.080, .085), (-.064, .060), (.050, .050)): bent(b, [c + Vector((x, .092, -.082)), c + Vector((x + .010, .112, -.082 + h * .5)), c + Vector((x - .004, .124, -.082 + h))], [.007, .007, .002], "leaf", 8)


for _f in (hat_santa, hat_racer, hat_gondola, hat_pharaoh, hat_pilot, hat_octopus, hat_thimble, hat_propeller, hat_chicken, face_pig, face_alien, face_cucumber, bag_egg, bag_cauldron, bag_snail, bag_fishbowl):
    PROPS[_f.__name__] = (_f, ())
