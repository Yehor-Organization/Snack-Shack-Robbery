"""More things to steal. Every file in this folder is loaded by props.py. Metres; the front faces -Y."""


def lemonade(b, light=False):
    n = 14 if light else 28
    b.turned([(.052, 0), (.062, .01), (.070, .20), (.074, .235), (.066, .235), (.064, .205)], "mustard", n)
    b.shape(circle(.064, n), "cream", top(.206)); b.shape(circle(.045, 18), "white", front(-.071, 0, .11)); b.shape(circle(.034, 18), "mustard", front(-.0725, 0, .11))
    b.tube([(.068, 0, .19), (.118, 0, .17), (.114, 0, .08), (.064, 0, .06)], .009, "cream", W, 8, level=0)
    b.tube([(.01, .01, .16), (.035, .02, .31)], .006, "red", W, 7, level=0); b.turned([(.034, -.006), (.036, 0), (.034, .006)], "leaf", 16, (-.052, 0, .238), AX)


def cookies(b, light=False):
    n = 14 if light else 28
    b.turned([(.10, 0), (.115, .015), (.115, .15), (.10, .17), (.10, .185)], "red", n); b.shape(circle(.099, n), "cream", top(.172))
    b.shape(circle(.062, 22), "cream", front(-.1165, 0, .09)); b.text("COOKIES", .026, "red_dark", front(-.119, 0, .09), 1)
    for i, (x, y, z, t) in enumerate(((-.04, .01, .20, .5), (.045, -.02, .195, -.4), (.0, .04, .215, .15))):
        m = Matrix.Rotation(t, 4, "Y"); b.turned([(.046, -.008), (.052, 0), (.044, .010), (.002, .012)], "tan", 18, (x, y, z), m)
        for k in range(5): a = k * 2.4; p = m @ Vector((.026 * math.cos(a), .026 * math.sin(a), .012)); b.ball((x + p.x, y + p.y, z + p.z), .007, "brown", W, 6, 4)


def cupcake(b, light=False):
    n = 16 if light else 32
    b.rings([[((r + (.005 if i % 2 else -.003)) * math.cos(2 * math.pi * i / n), (r + (.005 if i % 2 else -.003)) * math.sin(2 * math.pi * i / n), z) for i in range(n)] for r, z in ((.050, 0), (.072, .085))], "teal", W, level=0)
    for r, z, h in ((.078, .098, .024), (.060, .130, .022), (.038, .158, .020)): b.turned([(r * .6, z - h), (r, z), (r * .75, z + h * .8), (.004, z + h)], "cream", n)
    for i in range(8 if light else 18): a, r = i * 2.4, .068 - i * .0024; b.ball((r * math.cos(a), r * math.sin(a), .112 + i * .0036), .0055, ("red", "mustard", "teal")[i % 3], W, 6, 4)
    b.ball((0, 0, .193), .019, "red", W, 12, 8); b.tube([(0, 0, .208), (.012, 0, .235)], .003, "leaf_dark", W, 5, level=0)


def fish(b, light=False):
    n = 12 if light else 20
    prof = ((-.20, .010, .022), (-.15, .022, .050), (-.06, .034, .072), (.05, .032, .066), (.13, .020, .040), (.18, .010, .020))
    b.rings([[(x, w * math.cos(2 * math.pi * i / n), .080 + h * math.sin(2 * math.pi * i / n)) for i in range(n)] for x, w, h in prof], lambda i, j: "cream" if n * .55 < j < n * .95 else "teal", W, level=0)
    for s in (1, -1): b.ball((-.155, s * .020, .094), .010, "white", W, 8, 6); b.ball((-.158, s * .027, .095), .005, "ink", W, 6, 5)
    b.shape([(.16, -.012), (.255, -.065), (.232, 0), (.255, .065), (.16, .012)], "teal", front(0, 0, .080)); b.shape([(.16, .012), (.255, .065), (.232, 0), (.255, -.065), (.16, -.012)], "teal", lambda x, z, o=0: (x, .003 + o, .080 + z))
    b.block((.0, 0, .152), (.10, .008, .034), "navy", .003, Matrix.Rotation(.12, 4, "Y"))


def pizza(b, light=False):
    b.block((0, 0, .022), (.36, .36, .044), "card", .006); b.block((0, 0, .047), (.36, .36, .008), "cream", .003); m = Matrix.Rotation(math.radians(-68), 4, "X")
    b.block((0, .245, .19), (.36, .010, .33), "card", .004, Matrix.Rotation(math.radians(-14), 4, "X"))
    b.turned([(.160, .050), (.166, .060), (.156, .070), (.146, .064)], "tan", 36); b.shape(circle(.150, 32), "mustard", top(.064))
    for i in range(9): a, r = i * 2.4, .125 * math.sqrt((i + .5) / 9); b.turned([(.020, .064), (.020, .068), (.002, .069)], "red", 12, (r * math.cos(a), r * math.sin(a), 0))
    for i in range(6): a, r = i * 2.4 + 1, .12 * math.sqrt((i + .5) / 6); b.ball((r * math.cos(a), r * math.sin(a), .067), (.012, .007, .003), "leaf_dark", W, 7, 4)


def pretzel(b, light=False):
    half = [(.070, -.030, .045), (.045, -.030, .075), (.012, -.020, .105), (-.012, .012, .130), (-.040, .008, .175), (-.085, 0, .200), (-.128, 0, .170), (-.135, 0, .110), (-.105, 0, .055), (-.055, 0, .026)]
    knots = half + [(0, 0, .021)] + [(-x, y if k > 3 else (y - .002 if k < 2 else -y), z) for k, (x, y, z) in reversed(list(enumerate(half)))]
    pts, steps = [], 2 if light else 4
    for k in range(len(knots) - 1):
        a, c, d, e = (Vector(knots[max(0, min(len(knots) - 1, k + o))]) for o in (-1, 0, 1, 2))
        for q in range(steps): t = q / steps; pts.append(tuple(.5 * (2 * c + (d - a) * t + (2 * a - 5 * c + 4 * d - e) * t * t + (3 * c - a - 3 * d + e) * t ** 3)))
    pts.append(knots[-1]); b.tube(pts, .020, "brown", W, 8 if light else 12, level=0)
    for q in (pts[0], pts[-1]): b.ball(q, .020, "brown", W, 9, 7)
    for q in range(4, len(pts) - 3, 5 if light else 4): x, y, z = pts[q]; b.block((x, y - .020, z), (.008, .007, .008), "white", .002)


def lollipop(b, light=False):
    b.tube([(0, 0, 0), (0, 0, .20)], .006, "white", W, 8, level=0); b.turned([(.070, -.012), (.078, 0), (.070, .012), (.002, .014)], "red", 30, (0, 0, .265), Matrix.Rotation(math.radians(90), 4, "X")); b.turned([(.002, -.014), (.070, -.012)], "red", 30, (0, 0, .265), Matrix.Rotation(math.radians(90), 4, "X"))
    for s in (1, -1): b.tube([((.004 + .0105 * t) * math.cos(t * 1.0), s * .0145, .265 + (.004 + .0105 * t) * math.sin(t * 1.0)) for t in [k * .32 for k in range(20)]], .0052, "cream", W, 6, level=0)
    b.ball((0, 0, .185), (.030, .010, .012), "teal", W, 10, 6)


def toy_robot(b, light=False):
    for s in (1, -1):
        b.block((s * .045, -.01, .022), (.060, .095, .044), "red", .010); b.block((s * .045, 0, .070), (.038, .045, .06), "steel", .008)
        b.block((s * .108, 0, .185), (.030, .042, .11), "steel", .010); b.ball((s * .108, 0, .118), .021, "red", W, 10, 7); b.ball((s * .035, -.054, .305), .018, GLOW, W, 12, 8); b.turned([(.022, 0), (.022, .014)], "charcoal", 14, (s * .078, 0, .30), AY)
    b.block((0, 0, .165), (.170, .105, .140), "teal", .018); b.block((0, -.054, .175), (.110, .008, .070), "cream", .006); b.block((0, 0, .300), (.140, .100, .090), "steel", .018); b.block((0, -.052, .272), (.075, .006, .012), "charcoal", .002)
    for i, c in enumerate(("red", "mustard", "leaf")): b.ball((-.032 + i * .032, -.060, .178), .010, c, W, 10, 6)
    b.tube([(0, 0, .345), (0, 0, .385)], .004, "charcoal", W, 6, level=0); b.ball((0, 0, .392), .012, "red", W, 10, 7)


def sushi(b, light=False):
    b.block((0, 0, .032), (.34, .20, .020), "wood", .005)
    for s in (1, -1): b.block((s * .12, 0, .011), (.03, .19, .022), "wood_dark", .004)
    for i, c in enumerate(("orange", "red", "orange")): x = -.105 + i * .062; b.block((x, .035, .058), (.040, .088, .032), "white", .012); b.block((x, .035, .080), (.046, .100, .015), c, .006); b.block((x, .035, .070), (.048, .012, .040), "ink", .003) if i == 1 else None
    for i in range(4):
        x, y = .085 + (i % 2) * .052, .042 - (i // 2) * .055; b.turned([(.023, .042), (.025, .046), (.025, .078), (.023, .080)], "ink", 16, (x, y, 0)); b.shape(circle(.020, 14), "white", top(.081, x, y) if False else (lambda u, v, o=0, x=x, y=y: (x + u, y + v, .0812 + o))); b.ball((x, y, .081), (.008, .008, .003), ("orange", "leaf")[i % 2], W, 8, 5)
    for y in (-.062, -.074): b.tube([(-.14, y, .046), (.07, y - .004, .046)], .0035, "red_dark", W, 6, level=0)
    b.ball((-.145, -.03, .050), (.014, .014, .012), "leaf", W, 9, 6)


def noodles(b, light=False):
    n = 14 if light else 28
    b.turned([(.052, 0), (.075, .13), (.079, .135), (.074, .135)], "red", n); b.shape(circle(.073, n), "mustard", top(.128)); b.shape(circle(.034, 18), "cream", front(-.066, 0, .075)); b.text("SLURP", .020, "red_dark", front(-.072, 0, .075), 1)
    for i in range(5 if light else 11): a = i * 2.4; r = .046; b.tube([(r * math.cos(a), r * math.sin(a), .125), (.028 * math.cos(a + .9), .028 * math.sin(a + .9), .152), (r * math.cos(a + 1.9), r * math.sin(a + 1.9), .126)], .0065, "mustard", W, 6, level=0)
    for s in (0, 1): b.tube([(-.01 + s * .014, .01, .11), (.055 + s * .02, .03, .27)], .004, "wood_dark", W, 6, level=0)
    b.ball((-.03, -.03, .142), (.024, .024, .012), "white", W, 12, 7); b.ball((-.03, -.03, .152), (.010, .010, .006), "orange", W, 9, 5)


def banana(b, light=False, c="mustard", tip="brown"):
    for k, (y, s) in enumerate(((-.034, 1.0), (0, 1.06), (.034, .98))):
        pts = [(s * .135 * math.sin(a), y * (1 + .3 * math.cos(a)), .175 - s * .135 * math.cos(a)) for a in [-1.05 + 2.0 * i / 11 for i in range(12)]]
        b.tube(pts[1:-1], .021, c, W, 8 if light else 12, level=0); b.ball(pts[1], (.019, .019, .017), c, W, 8, 6); b.ball(pts[-1], (.012, .011, .014), tip, W, 8, 6); b.ball(pts[-2], (.020, .020, .020), c, W, 8, 6)
    b.ball((-.118, 0, .112), (.022, .036, .022), tip, W, 9, 6)


def hotdog(b, light=False):
    b.block((0, 0, .004), (.24, .10, .008), "white", .003)
    for s in (1, -1): b.tube([(-.085, s * .022, .038), (0, s * .025, .036), (.085, s * .022, .038)], .028, "tan", W, 12, level=0); [b.ball((x, s * .022, .038), .028, "tan", W, 12, 8) for x in (-.085, .085)]
    b.tube([(-.105, 0, .062), (0, 0, .058), (.105, 0, .062)], .020, "red_dark", W, 12, level=0); [b.ball((x, 0, .062), .020, "red_dark", W, 10, 7) for x in (-.105, .105)]
    b.tube([(-.095 + i * .0095, .010 * math.sin(i * 1.35), .080) for i in range(21)], .0045, "mustard", W, 6, level=0)


def headphones(b, light=False):
    b.tube([(.092 * math.sin(a), 0, .125 + .095 * math.cos(a)) for a in [-1.75 + 3.5 * i / 20 for i in range(21)]], .011, "charcoal", W, 10, level=0); b.tube([(.092 * math.sin(a), 0, .137 + .095 * math.cos(a)) for a in [-.8 + 1.6 * i / 10 for i in range(11)]], .015, "red", W, 10, level=0)
    for s in (1, -1): b.turned([(.030, -.020), (.047, -.014), (.050, .008), (.040, .016), (.002, .018)], "red", 24, (s * .092, 0, .062), AY if s > 0 else AY @ Matrix.Rotation(math.pi, 4, "X")); b.turned([(.026, -.030), (.044, -.026), (.044, -.012)], "ink", 22, (s * .092, 0, .062), AY if s > 0 else AY @ Matrix.Rotation(math.pi, 4, "X"))


def trophy(b, light=False):
    n = 16 if light else 32
    b.block((0, 0, .030), (.13, .13, .060), "wood_dark", .008); b.block((0, -.067, .030), (.080, .005, .030), "gold", .002)
    b.turned([(.045, .060), (.040, .072), (.014, .090), (.012, .130), (.030, .145), (.070, .190), (.082, .270), (.088, .278), (.080, .278), (.068, .200), (.004, .165)], "gold", n)
    for s in (1, -1): b.tube([(s * .078, 0, .255), (s * .122, 0, .250), (s * .118, 0, .205), (s * .066, 0, .185)], .008, "gold", W, 9, level=0)
    b.shape(burst(.030, 5, .45), "red", front(-.083, 0, .232))


def taco(b, light=False):
    n = 16
    for s in (1, -1): b.sheet([[((.098 * math.cos(a) * r, s * (.012 + .030 * r * math.sin(a)), .012 + .105 * r * math.sin(a)), (0, s, 0)) for a in [math.pi * i / n for i in range(n + 1)]] for r in (.02, .35, .7, 1.0)], "mustard", .005)
    for i in range(7 if light else 16): x = -.080 + i * (.160 / (6 if light else 15)); h = .012 + .100 * math.sqrt(max(0, 1 - (x / .098) ** 2)); b.ball((x, .008 * math.sin(i * 3.1), h), (.013, .016, .013), ("leaf", "red", "brown", "cream")[i % 4], W, 7, 5)


def pineapple(b, light=False):
    n, m = (10, 7) if light else (16, 11)
    prof = [(.078 * math.sin(math.pi * (.10 + .80 * i / m)) ** .55, .008 + .20 * i / m) for i in range(m + 1)]
    b.rings([[((r + (.006 if (i + j) % 2 else -.002)) * math.cos(2 * math.pi * j / n), (r + (.006 if (i + j) % 2 else -.002)) * math.sin(2 * math.pi * j / n), z) for j in range(n)] for i, (r, z) in enumerate(prof)], lambda i, j: "mustard" if (i + j) % 2 else "orange", W, level=0)
    for k in range(3):
        for i in range(7 - k): a = 2 * math.pi * i / (7 - k) + k * .5; r = .052 - k * .016; b.turned([(.012, 0), (.013, .03), (.001, .10 + k * .022)], "leaf" if k % 2 else "leaf_dark", 6, (r * .4 * math.cos(a), r * .4 * math.sin(a), .200), Matrix.Rotation(a, 4, "Z") @ Matrix.Rotation(.75 - k * .28, 4, "Y"))


def moon_cheese(b, light=False):
    b.ball((0, 0, .125), .125, "cream", W, 16 if light else 28, 10 if light else 18)
    for i in range(7 if light else 16):
        z = 1 - 2 * (i + .5) / 16; a = i * 2.4; r = math.sqrt(1 - z * z); w = Vector((r * math.cos(a), r * math.sin(a), z)); s = .016 + .010 * ((i * 7) % 3)
        q = Vector((0, 0, 1)).rotation_difference(w).to_matrix().to_4x4(); b.turned([(s, .004), (s * 1.15, .008), (s * .8, .010), (s * .7, .003), (.001, .001)], "mustard", 12, tuple(Vector((0, 0, .125)) + w * .1185), q)


for _n, _f in (("lemonade", lemonade), ("cookies", cookies), ("cupcake", cupcake), ("fish", fish), ("pizza", pizza), ("pretzel", pretzel), ("lollipop", lollipop), ("toy_robot", toy_robot), ("sushi", sushi), ("noodles", noodles), ("banana", banana), ("hotdog", hotdog), ("headphones", headphones), ("trophy", trophy), ("taco", taco), ("pineapple", pineapple), ("moon_cheese", moon_cheese)):
    PROPS[_n] = (_f, (1, 1))
PROPS["golden_banana"] = (lambda b, light=False: banana(b, light, "gold", "brass"), (1, 1))


# ------------------------------------------------------------------ for missions 51 to 60
def cotton_candy(b, light=False):
    b.turned([(.004, 0), (.030, .20)], "cream", 14 if light else 20); b.tube([(.0085 * math.cos(a) * (1 + a * .16), .0085 * math.sin(a) * (1 + a * .16), .02 + a * .012) for a in [k * .6 for k in range(24)]], .0022, "red", W, 5, level=0)
    p = Builder(0)
    for x, y, z, r in ((0, 0, .235, .075), (.040, .010, .270, .062), (-.042, -.006, .275, .060), (.004, .034, .300, .064), (0, -.034, .295, .060), (.012, 0, .345, .056), (-.012, .008, .385, .034)): p.ball((x, y, z), (r, r, r * .9), "lip1", W, 16, 10)
    b.fuse(p, .008, 2, 700 if light else 2200, "lip1", W)


def grapes(b, light=False):
    n = (9, 6) if light else (14, 9)
    for j, (count, r, z) in enumerate(((7, .078, .030), (1, 0, .030), (6, .062, .072), (3, .024, .080), (3, .040, .112), (1, 0, .138))):
        for i in range(count): a = 2 * math.pi * i / count + j * .5; b.ball((1.25 * r * math.cos(a), r * math.sin(a), z), .030, "maroon", W, *n)
    b.tube([(0, 0, .150), (.006, .004, .190), (.026, .008, .212)], [.006, .005, .006], "wood_dark", W, 7, level=0)
    leaf = [(.060 * k * math.cos(a), .060 * k * math.sin(a)) for a, k in ((0, 1), (.5, .62), (1.0, .95), (1.7, .55), (2.3, .75), (3.14, .3), (3.98, .75), (4.58, .55), (5.28, .95), (5.78, .62))]
    m = Matrix.Translation((-.052, -.012, .172)) @ Matrix.Rotation(2.8, 4, "Z") @ Matrix.Rotation(.35, 4, "Y")
    b.shape(leaf, "leaf", lambda x, y, o=0.0: m @ Vector((x, y, o))); b.shape(leaf[::-1], "leaf_dark", lambda x, y, o=0.0: m @ Vector((x, y, -.0012 - o)))


def jelly(b, light=False):
    n = 24 if light else 48
    b.turned([(.060, 0), (.120, .010), (.140, .022), (.136, .026), (.100, .016)], "cream", 32)
    ring = lambda r, z: [(r * (1 + .075 * math.cos(8 * a)) * math.cos(a), r * (1 + .075 * math.cos(8 * a)) * math.sin(a), z) for a in [2 * math.pi * i / n for i in range(n)]]
    b.rings([ring(r, z) for r, z in ((.100, .017), (.104, .030), (.094, .080), (.080, .118), (.066, .134), (.040, .138), (.010, .137))], "red", W, level=0)
    b.turned([(.042, .134), (.046, .144), (.034, .158), (.014, .170), (.002, .184)], "white", 20); b.ball((.006, 0, .188), .015, "maroon", W, 12, 8)
    if not light: b.tube([(-.070, -.060, .060), (-.062, -.054, .095), (-.052, -.046, .118)], [.002, .005, .002], "lip1", W, 6, level=0)


def baguette(b, light=False):
    b.rings([[(x, y, z) for x, y in ((-w, -.050), (w, -.050), (w + .006, 0), (w, .050), (-w, .050), (-w - .006, 0))] for z, w in ((0, .070), (.004, .074), (.225, .084), (.230, .083))], "card", W, level=0)
    b.shape(circle(.042, 20), "red", front(-.0530, 0, .115)); b.text("PAIN", .034, "cream", front(-.0550, 0, .115), 1)
    for x, y, t, h in ((-.045, .008, -.10, .43), (.004, -.012, .02, .47), (.048, .012, .13, .41)):
        m = Matrix.Translation((x, y, .02)) @ Matrix.Rotation(t, 4, "Y"); up = lambda z, r, m=m: [m @ Vector((r * math.cos(2 * math.pi * i / 14), r * .85 * math.sin(2 * math.pi * i / 14), z)) for i in range(14)]
        b.rings([up(z, r) for z, r in ((0, .020), (.05, .031), (h * .8, .031), (h * .93, .024), (h, .006))], "tan", W, level=0)
        for k in range(4): z = .25 + k * .045; b.ball(m @ Vector((0, -.0235, z + .014)), (.021, .0045, .0055), "cream", W, 10, 6, m.to_3x3().to_4x4() @ Matrix.Rotation(-.5, 4, "Y"))


def caviar(b, light=False):
    n = 20 if light else 34
    b.turned([(.078, 0), (.084, .005), (.084, .046), (.087, .050), (.082, .054), (.076, .046)], "navy", n); b.turned([(.0848, .012), (.0856, .014), (.0856, .036), (.0848, .038)], "gold", n)
    b.turned([(.077, .047), (.050, .055), (.001, .060)], "ink", n)
    for i in range(22 if light else 60): a, r = i * 2.4, .072 * math.sqrt((i + .5) / (22 if light else 60)); b.ball((r * math.cos(a), r * math.sin(a), .054 + .007 * (1 - (r / .075) ** 2)), .0085, "ink" if i % 4 else "charcoal", W, 7, 5)
    m = Matrix.Translation((.060, .070, .066)) @ Matrix.Rotation(1.15, 4, "X") @ Matrix.Rotation(.15, 4, "Y"); b.turned([(.082, 0), (.087, .004), (.087, .012), (.082, .014), (.001, .014)], "gold", n, m.translation, m.to_3x3().to_4x4())
    b.tube([(-.020, -.020, .072), (-.070, -.060, .092), (-.115, -.095, .104)], [.006, .004, .005], "cream", W, 8, .6, 0)


def lobster(b, light=False):
    n = 14 if light else 22
    b.rings([[(.225 * math.cos(2 * math.pi * i / 36) * k, .150 * math.sin(2 * math.pi * i / 36) * k, z) for i in range(36)] for k, z in ((.6, 0), (.94, .010), (1, .022), (.97, .025), (.8, .016))], "cream", W, level=0)
    seg = lambda x, w, h: [(x, w * math.cos(2 * math.pi * i / n), .030 + h * max(-.35, math.sin(2 * math.pi * i / n))) for i in range(n)]
    b.rings([seg(x, w, h) for x, w, h in ((-.105, .006, .012), (-.095, .024, .032), (-.055, .040, .052), (-.005, .040, .050), (.004, .034, .042))], "red", W, level=0)
    for k in range(5): x = .004 + k * .023; w = .036 - k * .0035; b.rings([seg(x, w * .92, w * 1.05), seg(x + .006, w, w * 1.18), seg(x + .023, w * .90, w)], "red" if k % 2 else "red_dark", W, level=0)
    for t in (-.7, -.35, 0, .35, .7): b.ball((.138 + .022 * math.cos(t), .034 * math.sin(t), .034), (.026, .011, .006), "red", W, 10, 6, Matrix.Rotation(t, 4, "Z"))
    for s in (1, -1):
        b.tube([(-.080, s * .030, .040), (-.098, s * .070, .048), (-.128, s * .082, .044)], [.009, .010, .011], "red", W, 9, level=0)
        turn = Matrix.Rotation(-s * .25, 4, "Z"); b.ball((-.158, s * .080, .048), (.040, .026, .018), "red", W, 14, 9, turn); b.ball((-.196, s * .080, .048), (.030, .011, .011), "red", W, 10, 7, Matrix.Rotation(s * .15, 4, "Z")); b.ball((-.186, s * .056, .046), (.026, .009, .009), "red_dark", W, 10, 7, Matrix.Rotation(-s * .15, 4, "Z"))
        for k in range(3): b.tube([(-.055 + k * .024, s * .036, .036), (-.050 + k * .030, s * .066, .046), (-.044 + k * .034, s * .088, .026)], [.005, .004, .002], "red_dark", W, 6, level=0)
        b.ball((-.101, s * .013, .058), .0065, "ink", W, 8, 6); b.tube([(-.104, s * .008, .050), (-.150, s * .020, .092), (-.130, s * .046, .134)], [.0028, .002, .001], "red_dark", W, 5, level=0)
    b.turned([(.030, -.005), (.033, 0), (.030, .005), (.001, .005)], "mustard", 18, (.060, -.092, .030)); b.turned([(.026, .0052), (.001, .0056)], "cream", 18, (.060, -.092, .030))


def golden_cheese(b, light=False):
    n, r, h = 26 if light else 48, .165, .125
    start, stop = math.radians(-90 + 24), math.radians(270 - 24)
    arc = [start + (stop - start) * i / n for i in range(n + 1)]
    section = lambda k, z: [(0, .012, z)] + [(r * k * math.cos(a), r * k * math.sin(a), z) for a in arc]
    b.rings([section(.955, .070), section(1, .080), section(1, .070 + h - .010), section(.955, .070 + h)], "gold", W, level=0)
    for s in (1, -1):           # holes on the two cut sides
        go = Vector((math.cos(start) * s, math.sin(start), 0)); out = Vector((-go.y * -s, 0, 0)) + Vector((0, 0, 0)); out = Vector((-s * abs(go.y), -abs(go.x), 0))
        for t, z, q in ((.050, .115, .015), (.095, .155, .018), (.125, .105, .013), (.060, .165, .009)): b.shape(circle(q, 14), "brass", lambda u, v, o=0.0, t=t, z=z, go=go, out=out, s=s: Vector((0, .012, 0)) + go * (t + u * s) + out * (.0014 + o) + Vector((0, 0, z + v)))
    for x, y, q in ((-.070, .050, .022), (.060, .080, .016), (.095, .010, .013), (-.020, .110, .012), (-.110, -.010, .014)): b.shape(circle(q, 16), "brass", top(.0712 + h, x, y))
    b.turned([(.100, 0), (.110, .008), (.105, .020), (.050, .034), (.044, .050), (.120, .062), (.125, .070), (.001, .0705)], "maroon", 32)
    b.turned([(.1065, .009), (.1115, .012), (.1115, .018), (.1065, .021)], "gold", 32)
    crown = 20; at = Vector((0, .030, .070 + h))
    ring = lambda q, tall: [at + Vector((q * math.cos(2 * math.pi * i / crown), q * math.sin(2 * math.pi * i / crown), (.018 + (.030 if i % 4 == 2 else 0)) if tall else 0)) for i in range(crown)]
    b.rings([ring(.046, False), ring(.050, False), ring(.054, True), ring(.050, True), ring(.046, False)], "brass", W, (False, False), 0)
    for i in range(5): a = 2 * math.pi * (i * 4 + 2) / crown; b.ball(at + Vector((.052 * math.cos(a), .052 * math.sin(a), .052)), .0075, ("red", "teal")[i % 2], W, 8, 6)


for _f in (cotton_candy, grapes, jelly, baguette, caviar, lobster, golden_cheese):
    PROPS[_f.__name__] = (_f, (1, 1))


def gingerbread(b, light=False):
    """Standing, 0.27 m tall."""
    p = Prop()
    p.ball((0, 0, .212), (.052, .020, .050), "tan", W, 20, 10); p.ball((0, 0, .120), (.046, .020, .056), "tan", W, 18, 10)
    for s in (1, -1): p.tube([(s * .020, 0, .150), (s * .062, 0, .152), (s * .092, 0, .166)], [.021, .021, .020], "tan", W, 12, level=1); p.tube([(s * .020, 0, .092), (s * .034, 0, .050), (s * .042, 0, .022)], [.024, .023, .022], "tan", W, 12, level=1)
    b.fuse(p, .0045, 3, 900 if light else 2600, "tan", W)
    f = -.0205; n = 6 if light else 9
    for s in (1, -1):
        b.ball((s * .018, f, .222), (.0065, .004, .0075), "ink", W, n, 6); b.tube([(s * .076, f + .003, .143), (s * .071, f, .158), (s * .076, f + .003, .176)], .0035, "white", W, 6, level=0); b.tube([(s * .021, f + .003, .040), (s * .037, f - .001, .043), (s * .053, f + .003, .037)], .0035, "white", W, 6, level=0)
    b.tube([(-.020, f, .202), (-.010, f - .0005, .194), (0, f - .001, .191), (.010, f - .0005, .194), (.020, f, .202)], .0030, "white", W, 6, level=0)
    for z, c in ((.150, "red"), (.126, "leaf"), (.102, "red")): b.ball((0, f, z), (.0085, .006, .0085), c, W, n + 1, 7)
    for s in (1, -1): b.ball((s * .017, f - .001, .171), (.015, .007, .010), "red", W, 10, 7, Matrix.Rotation(s * .3, 4, "Y"))
    b.ball((0, f - .004, .171), (.006, .006, .007), "red_dark", W, 8, 6)


def dino_egg(b, light=False):
    """A big speckled egg in a nest, 0.36 m tall."""
    n = 18 if light else 34
    egg = lambda t, a, k=1.0: Vector((.122 * k * math.cos(t) * math.cos(a) * (1 - .12 * math.sin(t)), .122 * k * math.cos(t) * math.sin(a) * (1 - .12 * math.sin(t)), .200 + .158 * k * math.sin(t)))
    b.rings([[egg(math.radians(t), 2 * math.pi * i / n) for i in range(n)] for t in (-86, -64, -42, -20, 0, 20, 42, 62, 78, 88)], "cream", W, level=0)
    for i in range(15):
        t, a, r = -.35 + (i * .37) % 1.45, i * 2.4, .012 + (i * 7 % 5) * .0045
        o = egg(t, a); u = Vector((-math.sin(a), math.cos(a), 0)); v = (egg(t + .02, a) - o).normalized(); w = u.cross(v)
        b.shape(circle(r, 9 if light else 14), ("teal", "leaf")[i % 2], lambda x, y, lift=0.0, o=o, u=u, v=v, w=w: o + u * x + v * y + w * (.0030 + lift - (x * x + y * y) * 3.7))
    for j in range(3 if light else 4):
        r, z = .150 - .012 * j, .020 + j * .022
        for k in range(7 if light else 11): a = 2 * math.pi * (k + j * .5) / (7 if light else 11); e = a + .85; b.tube([(r * math.cos(a), r * math.sin(a), z), ((r + .016) * math.cos((a + e) / 2), (r + .016) * math.sin((a + e) / 2), z + .012), (r * math.cos(e), r * math.sin(e), z + .004)], .0085, ("straw", "wood", "tan")[(k + j) % 3], W, 5, level=0)


def potion(b, light=False):
    """A round flask, 0.27 m tall."""
    n = 16 if light else 30
    b.turned([(.050, 0), (.062, .006), (.090, .050), (.094, .080), (.086, .112)], "maroon", n)
    b.turned([(.086, .112), (.084, .1125), (.060, .142), (.034, .162), (.027, .180), (.027, .212), (.034, .216), (.034, .226), (.027, .229)], "glass", n)
    b.turned([(.022, .200), (.024, .236), (.022, .256), (.018, .260)], "wood", 14)
    b.turned([(.030, .172), (.035, .176), (.035, .184), (.030, .188)], "gold", 20)
    for x, z, r in ((.030, .060, .011), (-.034, .082, .008), (.046, .090, .007), (-.012, .044, .007)): y = -math.sqrt(max(.0001, (.0925 - .4 * abs(z - .075)) ** 2 - x * x)); b.ball((x, y, z), (r, r * .5, r), "lip1", W, 9, 6)
    b.shape(burst(.034, 5, .48), "mustard", front(-.0985, 0, .078))
    b.ball((.034, -.030, .165), (.016, .003, .022), "cream", W, 10, 6, Matrix.Rotation(.3, 4, "Y")); b.tube([(.024, -.026, .180), (.034, -.030, .183)], .002, "straw", W, 5, level=0)


def golden_cookie(b, light=False):
    """A cookie standing on a maroon stand, 0.44 m tall."""
    n = 28 if light else 52
    b.turned([(.120, 0), (.130, .008), (.125, .020), (.060, .036), (.052, .056), (.070, .066), (.072, .076), (.001, .078)], "maroon", 32); b.turned([(.126, .009), (.1315, .012), (.1315, .017), (.126, .020)], "gold", 32)
    c = Vector((0, .002, .258)); wob = lambda a: 1 + .020 * math.sin(5 * a + .4) + .014 * math.sin(9 * a)
    bite = lambda a: 1 - .30 * max(0, 1 - ((a - .85) / .30) ** 2) ** .5 if abs(a - .85) < .30 else 1
    disc = lambda k, y: [c + Vector((.180 * k * wob(a) * bite(a) * math.cos(a), y, .180 * k * wob(a) * bite(a) * math.sin(a))) for a in [2 * math.pi * i / n for i in range(n)]]
    b.rings([disc(.55, -.036), disc(.82, -.032), disc(.96, -.020), disc(1, 0), disc(.96, .020), disc(.82, .032), disc(.55, .036)], "gold", W, level=0)
    for i in range(13):
        a, r = i * 2.4 + 1.7, .142 * math.sqrt((i + .6) / 13); x, z = r * math.cos(a), r * math.sin(a)
        if x > .06 and z > .06: continue
        for s in (1, -1): b.ball(c + Vector((x, s * (.0355 - .4 * max(0, r - .12)), z)), (.017 - .004 * (i % 3), .010, .015), "brass", W, 10, 7, Matrix.Rotation(a, 4, "Y"))
    for x, z, r in ((.155, .200, .010), (.172, .170, .006)): b.ball(c + Vector((x, 0, z - .02)), (r, r, r), "gold", W, 8, 6) if not light and False else None


for _f in (gingerbread, dino_egg, potion, golden_cookie):
    PROPS[_f.__name__] = (_f, (1, 1))
