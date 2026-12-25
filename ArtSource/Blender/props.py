"""Builds everything in the store that is not a person, in the same smooth style and palette as the characters.

Run inside Blender, then call make("can") or export_all(). Sizes are real metres, fronts face -Y, and every prop
stands on z = 0 unless noted. Shapes stay light: rounded corners get their smooth look from weighted normals.
"""
import bpy, bmesh, math, os
from mathutils import Vector, Matrix

HERE = os.path.dirname(os.path.abspath(__file__))
C = {"__file__": os.path.join(HERE, "characters.py"), "__name__": "characters"}
exec(compile(open(C["__file__"], encoding="utf-8").read(), C["__file__"], "exec"), C)
Builder, scene, swatch_uv, palette_material, ROOT = C["Builder"], C["scene"], C["swatch_uv"], C["palette_material"], C["ROOT"]
FONT = os.path.join(ROOT, "Assets", "Fonts", "SnackCut.ttf")
OUT = os.path.join(ROOT, "Assets", "Models", "Props")
GLOW = "glow"      # this colour gets its own material, so lamps can shine
W = "Prop"


class Prop(Builder):
    def __init__(self):
        super().__init__(0)

    def block(self, c, s, color, bevel=None, rot=None):
        """A box with softly rounded edges all round. bevel is in metres."""
        e = min(bevel if bevel else min(s) * .12, min(s) * .45)
        x, y, z = (k / 2 for k in s)
        rs = []
        for zz, i in ((-z, e), (-z + e * .3, e * .3), (-z + e, 0), (z - e, 0), (z - e * .3, e * .3), (z, e)):
            a, b = x - i, y - i
            # On thin, very round blocks the corners would meet in the middle and fold over.
            k = min(e, min(a, b) * .92)
            rs.append([(a, -b + k, zz), (a, b - k, zz), (a - k * .3, b - k * .3, zz), (a - k, b, zz), (-a + k, b, zz), (-a + k * .3, b - k * .3, zz), (-a, b - k, zz), (-a, -b + k, zz),
                       (-a + k * .3, -b + k * .3, zz), (-a + k, -b, zz), (a - k, -b, zz), (a - k * .3, -b + k * .3, zz)])
        m = rot or Matrix()
        self.rings([[Vector(c) + m @ Vector(p) for p in r] for r in rs], color, W, level=0)

    def plain(self, c, s, color):
        """A cheap box for long, thin or far-away parts."""
        x, y, z = (k / 2 for k in s)
        self.rings([[Vector(c) + Vector(p) for p in ((x, -y, zz), (x, y, zz), (-x, y, zz), (-x, -y, zz))] for zz in (-z, z)], color, W, level=0)

    def ball(self, c, r, color, weight, n=14, m=9, rot=None):
        super().ball(c, r if isinstance(r, (tuple, list, Vector)) else (r, r, r), color, weight, n, m, rot)

    def turned(self, profile, color, n=24, at=(0, 0, 0), rot=None):
        """A round shape from (radius, height) pairs."""
        m = rot or Matrix()
        self.rings([[Vector(at) + m @ Vector((r * math.cos(2 * math.pi * k / n), r * math.sin(2 * math.pi * k / n), z)) for k in range(n)] for r, z in profile], color, W, level=0)

    def sheet(self, grid, color, thick=.0012):
        """A thin raised patch. grid is rows of (point, outward direction)."""
        h, w = len(grid), len(grid[0])
        vs = [Vector(p) + Vector(d) * thick for row in grid for p, d in row]
        fs = [(j * w + i, j * w + i + 1, (j + 1) * w + i + 1, (j + 1) * w + i) for j in range(h - 1) for i in range(w - 1)]
        if fs:
            a, b, c = (vs[k] for k in fs[0][:3])
            if (b - a).cross(c - a).dot(Vector(grid[0][0][1])) < 0:
                fs = [f[::-1] for f in fs]
        self.raw(vs, fs, [color] * len(fs), W)

    def shape(self, points, color, place):
        """A flat outline, given as (x, y), put into the world by place(x, y)."""
        vs = [Vector(place(x, y)) for x, y in points]
        n = Vector(place(0, 0, 1)) - Vector(place(0, 0))
        area = sum(points[i][0] * points[(i + 1) % len(points)][1] - points[(i + 1) % len(points)][0] * points[i][1] for i in range(len(points)))
        f = tuple(range(len(vs)))
        self.raw(vs, [f if area > 0 else f[::-1]], [color], W)

    def text(self, words, size, color, place, quality=2):
        """Lettering in the game's own font, centred on place(0, 0)."""
        cu = bpy.data.curves.new("Words", "FONT")
        cu.body, cu.size, cu.resolution_u, cu.align_x, cu.align_y = words, size, quality, "CENTER", "CENTER"
        cu.font = bpy.data.fonts.load(FONT, check_existing=True)
        ob = bpy.data.objects.new("Words", cu)
        scene().collection.objects.link(ob)
        bpy.context.view_layer.update()
        me = ob.evaluated_get(bpy.context.evaluated_depsgraph_get()).to_mesh()
        vs = [Vector(place(v.co.x, v.co.y)) for v in me.vertices]
        fs = [tuple(p.vertices) if p.normal.z > 0 else tuple(p.vertices)[::-1] for p in me.polygons]
        bpy.data.objects.remove(ob, do_unlink=True)
        self.raw(vs, fs, [color] * len(fs), W)


def front(y, x0=0.0, z0=0.0):
    return lambda x, z, o=0.0: (x0 + x, y - o, z0 + z)


def back(y, x0=0.0, z0=0.0):
    return lambda x, z, o=0.0: (x0 - x, y + o, z0 + z)


def top(z, x0=0.0, y0=0.0, turn=0.0):
    c, s = math.cos(turn), math.sin(turn)
    return lambda x, y, o=0.0: (x0 + x * c - y * s, y0 + x * s + y * c, z + o)


def side(x, sgn, y0=0.0, z0=0.0):
    return lambda y, z, o=0.0: (x + sgn * o, y0 + sgn * y, z0 + z)


def circle(r, n=20, x=0.0, y=0.0, ry=None):
    return [(x + r * math.cos(2 * math.pi * i / n), y + (ry or r) * math.sin(2 * math.pi * i / n)) for i in range(n)]


def burst(r, points=14, inner=.80):
    return [((r if i % 2 == 0 else r * inner) * math.cos(math.pi * i / points), (r if i % 2 == 0 else r * inner) * math.sin(math.pi * i / points)) for i in range(points * 2)]


def raise_by(place, o):
    return lambda x, y, k=0.0: place(x, y, o + k)


# ------------------------------------------------------------------ products
def can(b, light=False):
    n = 14 if light else 28
    b.turned([(.060, .003), (.064, .000), (.0675, .004), (.0675, .010), (.0650, .015)], "steel", n)
    b.turned([(.0650, .015), (.0665, .018), (.0665, .064), (.0672, .066), (.0672, .074), (.0665, .076), (.0665, .232), (.0672, .234), (.0672, .242), (.0665, .244), (.0665, .260), (.0650, .264)][::3 if light else 1] + ([(.0650, .264)] if light else []), lambda r, k: ("red" if light or r not in (2, 3, 4, 6, 7, 8) else "cream"), n)
    b.turned([(.0650, .264), (.0675, .268), (.0675, .276), (.0640, .280), (.0610, .277), (.0600, .272)], "steel", n)
    def wrap(a0):
        return lambda x, z, o=0.0: ((.0672 + .0006 + o) * math.sin(a0 + x / .0672), -(.0672 + .0006 + o) * math.cos(a0 + x / .0672), z)
    for a0 in ((0,) if light else (0, math.pi)):
        w = wrap(a0)
        m = 5 if light else 11
        rows = [math.sin(math.radians(-88 + 176 * j / (m - 1))) for j in range(m)]
        oval = [[(w((i / (m - 1) * 2 - 1) * .060 * math.sqrt(1 - q * q), .154 + q * .068), (math.sin(a0), -math.cos(a0), 0)) for i in range(m)] for q in rows]
        b.sheet(oval, "cream", .0004)
        if light:
            continue
        b.text("BEANS", .0315, "red_dark", lambda x, y, w=w: w(x * .92, .176 + y, .0016), 1)
        for x, z, t in ((-.020, .128, .4), (.004, .120, -.3), (.026, .131, .6)):
            p = Vector(w(x, z, .000))
            b.ball(p, (.0120, .0050, .0078), "brown", W, 10, 6, Matrix.Rotation(a0 + x / .0672, 4, "Z") @ Matrix.Rotation(t, 4, "Y"))
    if not light:
        b.turned([(.012, .2722), (.012, .2750), (.008, .2758)], "steel", 12, (.0, .008, 0))
        b.block((0, -.018, .2765), (.022, .040, .0026), "steel", .0010)


def cereal(b, light=False):
    """Natural pose: front faces -Y. 0.40 wide, 0.10 deep, 0.50 tall."""
    if light:
        b.plain((0, 0, .245), (.390, .094, .490), "mustard")
        for f in (front(-.0475), back(.0475)):
            b.shape([(-.195, .33), (.195, .33), (.195, .47), (-.195, .47)], "red", f)
            b.shape(circle(.13, 10, 0, .16, .085), "cream", f)
        return
    b.block((0, 0, .243), (.392, .096, .486), "mustard", .009)
    b.block((0, .004, .488), (.380, .060, .012), "mustard", .004)
    b.block((0, -.012, .4935), (.150, .040, .008), "red_dark", .003)
    for f in (front(-.0484), back(.0484)):
        wave = [(-.194, .345)] + [(-.194 + .388 * i / 14, .335 + .012 * math.sin(i / 14 * math.pi * 3)) for i in range(15)] + [(.194, .474), (-.194, .474)]
        b.shape(wave[1:], "red", f)
        b.text("CRUNCH", .098, "cream", lambda x, y, f=f: f(x, .412 + y, .0010), 1)
        b.shape(burst(.052, 12), "cream", lambda x, y, o=0, f=f: f(x + .135, .290 + y, .0010 + o))
        b.text("BIG", .040, "red", lambda x, y, f=f: f(x + .135, .290 + y, .0020), 1)
        s = -1 if f(0, 0)[1] < 0 else 1
        # Bowl with cereal rings and a spoon, standing slightly proud of the box
        b.shape([(-.118 * math.cos(a) - .02, .150 - .110 * math.sin(a)) for a in [math.pi * i / 16 for i in range(17)]], "teal", lambda x, y, o=0, f=f: f(x, y, .0012 + o))
        b.shape(circle(.118, 24, -.02, .150, .034), "cream", lambda x, y, o=0, f=f: f(x, y, .0020 + o))
        for x, z, c in ((-.085, .152, "orange"), (-.050, .166, "red"), (-.040, .138, "leaf"), (-.005, .150, "orange"), (.018, .168, "leaf"), (.030, .140, "red"), (.060, .154, "orange"), (-.012, .190, "red"), (-.066, .200, "leaf")):
            c0 = Vector(f(x, z, .003))
            m = Matrix.Rotation(math.radians(90), 4, "X")
            pts = [c0 + m @ Vector((.0135 * math.cos(a), .0135 * math.sin(a), 0)) for a in [2 * math.pi * i / 8 for i in range(9)]]
            b.tube(pts, .0052, c, W, 5, level=0)
        b.tube([f(.085, .165, .003), f(.125, .215, .003), f(.150, .245, .003)], [.004, .004, .006], "steel", W, 6, .5, level=0)
        b.shape([(-.150, .030), (.150, .030), (.150, .012), (-.150, .012)], "red", f)
    for s in (1, -1):
        f = side(s * .1966, s)
        for i in range(6):
            b.shape([(-.030, .300 - i * .026), (.030 - (i % 3) * .010, .300 - i * .026), (.030 - (i % 3) * .010, .308 - i * .026), (-.030, .308 - i * .026)], "brown", f)
        b.shape([(-.036, .330), (.036, .330), (.036, .400), (-.036, .400)], "red", f)


def chocolate(b, light=False):
    """Lies flat: 0.30 long (x), 0.10 wide, 0.03 high. Unwrapped at one end."""
    if light:
        b.plain((-.022, 0, .0145), (.246, .094, .026), "maroon")
        b.plain((.122, 0, .0135), (.046, .084, .018), "brown")
        return
    b.block((-.024, 0, .0145), (.240, .096, .027), "maroon", .007)
    # Silver foil, torn open
    ring = []
    for x, k in ((.094, 1.0), (.101, 1.01), (.108, .98)):
        ring.append([(x + (.004 if i % 2 else -.002) * (x > .10), .0465 * k * (1 if math.cos(a) > 0 else -1) * min(1, abs(math.cos(a)) * 1.5), .0145 + .0128 * k * max(-1, min(1, 1.5 * math.sin(a)))) for i, a in enumerate([2 * math.pi * (i + .5) / 20 for i in range(20)])])
    b.rings(ring, "steel", W, level=0)
    b.block((-.146, 0, .0145), (.010, .092, .006), "steel", .002)
    b.block((.115, 0, .0120), (.066, .083, .014), "brown", .003)
    for x in (.101, .127):
        for y in (-.0275, 0, .0275):
            b.block((x if x > .11 else .108, y, .0200), (.036 if x > .11 else .010, .0245, .008), "brown", .0035)
    for t, z in ((top(.0284, -.030), 1),):
        b.shape([(-.106, -.036), (.104, -.036), (.104, .036), (-.106, .036)], "red", t)
        b.shape([(-.106, -.028), (.104, -.028), (.104, .028), (-.106, .028)], "maroon", raise_by(t, .0003))
        b.text("CHOCO", .058, "gold", lambda x, y, t=t: t(x, y, .0009), 1)


# ------------------------------------------------------------------ store furniture
def aisle(b, length, light=False, main="red", trim="mustard"):
    """A whole shelf unit running along x from 0. `length` is the board length; the end panels are 6% each."""
    e, total = length * .06, length * 1.12
    boards = (.50, 1.25, 2.00, 2.75)
    # End panels
    for x0 in (0, total - e):
        cx = x0 + e / 2
        b.block((cx, 0, 1.98), (e, 1.0, 3.92), "wall", .035) if not light else b.plain((cx, 0, 1.98), (e, 1.0, 3.92), "wall")
        b.plain((cx, 0, .09), (e + .03, 1.03, .18), "charcoal")
        b.block((cx, 0, 3.72), (e + .06, 1.08, .50), main, .05) if not light else b.plain((cx, 0, 3.72), (e + .06, 1.08, .50), main)
        if light:
            continue
        b.plain((cx, 0, 3.43), (e + .07, 1.09, .05), trim)
    x0, x1 = e, total - e
    mid, span = (x0 + x1) / 2, x1 - x0
    b.plain((mid, 0, .07), (span, .80, .14), "charcoal")
    for i, z in enumerate(boards):
        b.plain((mid, 0, z), (span, .965, .085), "cream" if i else "cream")
        for s in (1, -1):       # price rail with tickets
            b.plain((mid, s * .490, z), (span, .020, .100), main)
            if light or z > 2.5:
                continue
            f = front(-.5005) if s < 0 else back(.5005)
            n = int(span / 1.25)
            for j in range(n):
                u = -span / 2 + (j + .5) * span / n
                xx = mid + u
                g = front(-.5005, xx, z) if s < 0 else back(.5005, xx, z)
                b.shape([(-.070, -.036), (.070, -.036), (.070, .036), (-.070, .036)], "cream", g)
                b.shape([(-.058, -.010), (.010, -.010), (.010, .012), (-.058, .012)], "charcoal", raise_by(g, .0008))
                b.shape(circle(.020, 8, .038, 0), "mustard", raise_by(g, .0008))
    # Uprights and open wire backs: you can still see through, exactly like the guards do
    posts = max(2, round(span / 2.7))
    for i in range(posts + 1):
        b.plain((x0 + span * i / posts + (.03 if i == 0 else -.03 if i == posts else 0), 0, 1.60), (.045, .060, 3.0), "steel")
    if not light:
        for z in (.72, .94, 1.47, 1.69, 2.22, 2.44, 2.97):
            b.plain((mid, 0, z), (span, .010, .010), "steel")


def counter(b):
    """Checkout, 9 m along x, 1 m deep and 1 m tall. The cashier stands at +Y, customers at -Y."""
    b.plain((0, 0, .06), (8.86, .88, .12), "charcoal")
    b.block((0, 0, .50), (8.94, .94, .80), "teal", .03)
    b.plain((0, -.475, .30), (8.90, .012, .050), "mustard"); b.plain((0, .475, .30), (8.90, .012, .050), "mustard")
    b.block((0, 0, .945), (9.0, 1.0, .110), "cream", .030)
    f = front(-.4715)
    for x, word in ((-3.3, "PAY"), (0, "SMILE"), (3.3, "BYE!")):
        b.shape([(x + px, .60 + py) for px, py in burst(.205, 14, .82)], "red", f)
        b.text(word, .66 / max(4, len(word) + .6), "cream", lambda u, v, x=x: f(x + u, .60 + v, .004), 1)
    for till in (-2.35, 2.35):
        # Belt
        b.block((till - .55, -.03, 1.004), (2.30, .62, .020), "black", .008)
        for s in (1, -1):
            b.block((till - .55, -.03 + s * .345, 1.012), (2.34, .045, .040), "steel", .010)
        for i in range(9):
            b.plain((till - 1.55 + i * .25, -.03, 1.0150), (.012, .60, .003), "charcoal")
        b.block((till - 1.20, -.03, 1.048), (.050, .52, .055), "mustard", .012)
        # Scanner glass
        b.block((till + .82, -.03, 1.004), (.34, .48, .018), "steel", .006)
        b.shape([(till + .70, -.20), (till + .94, -.20), (till + .94, .14), (till + .70, .14)], "teal", top(1.0140))
        b.plain((till + .82, -.03, 1.0150), (.20, .008, .002), "red")
        # Register: base with drawer, sloping keyboard, screen
        x, y = till + 1.35, .16
        b.block((x, y, 1.065), (.46, .44, .13), "charcoal", .018)
        b.block((x, y + .224, 1.060), (.40, .012, .080), "grey", .005)
        b.block((x, y + .234, 1.060), (.10, .012, .018), "steel", .004)
        tilt = Matrix.Rotation(math.radians(-12), 4, "X")
        b.block((x, y + .06, 1.150), (.42, .30, .050), "grey", .014, tilt)
        for i in range(5):
            for j in range(3):
                p = Vector((x, y + .06, 1.150)) + tilt @ Vector((-.150 + i * .064, -.070 + j * .066, .029))
                b.block(p, (.048, .048, .016), "red" if (i, j) == (4, 2) else "leaf" if (i, j) == (4, 1) else "cream", .006, tilt)
        b.tube([(x, y - .13, 1.12), (x, y - .15, 1.24), (x, y - .15, 1.34)], .020, "steel", W, 10, level=0)
        lean = Matrix.Rotation(math.radians(8), 4, "X")
        b.block((x, y - .14, 1.42), (.38, .040, .25), "charcoal", .014, lean)
        for sg, col in ((1, "teal"), (-1, "leaf")):
            c0 = Vector((x, y - .14, 1.42))
            b.shape([(-.165, -.100), (.165, -.100), (.165, .100), (-.165, .100)], col, lambda u, v, o=0, sg=sg, c0=c0: tuple(c0 + lean @ Vector((-sg * u, sg * (.0206 + o), v))))
            b.text("$$$" if sg < 0 else "HELLO", .085, "cream", lambda u, v, sg=sg, c0=c0: tuple(c0 + lean @ Vector((-sg * u, sg * .0225, v))), 1)
        # Card reader on a stalk
        b.tube([(x - .32, -.30, 1.00), (x - .32, -.30, 1.12), (x - .32, -.32, 1.16)], .014, "steel", W, 8, level=0)
        face = Matrix.Rotation(math.radians(38), 4, "X")
        b.block((x - .32, -.335, 1.185), (.095, .165, .034), "ink", .012, face)
        c0 = Vector((x - .32, -.335, 1.185))
        b.shape([(-.036, .020), (.036, .020), (.036, .066), (-.036, .066)], "leaf", lambda u, v, o=0, c0=c0: tuple(c0 + face @ Vector((u, v, .0178 + o))))
        for i in range(3):
            for j in range(3):
                b.ball(c0 + face @ Vector((-.024 + i * .024, -.052 + j * .022, .017)), (.008, .006, .004), "steel", W, 8, 5)
        # Lane number lamp
        b.tube([(till - 1.95, .40, 1.0), (till - 1.95, .40, 2.25)], .022, "steel", W, 10, level=0)
        b.block((till - 1.95, .40, 2.40), (.36, .20, .36), "mustard", .05)
        for g in (front(.2985, till - 1.95, 2.40), back(.5015, till - 1.95, 2.40)):
            b.shape(circle(.130, 20), "cream", g)
            b.text("1" if till < 0 else "2", .20, "red", lambda u, v, g=g: g(u, v, .003), 2)


def desk(b):
    """Small counter by the entrance: 2 x 1 x 1 m."""
    b.plain((0, 0, .06), (1.88, .88, .12), "charcoal")
    b.block((0, 0, .50), (1.94, .94, .80), "teal", .03)
    b.block((0, 0, .945), (2.0, 1.0, .110), "cream", .030)
    for f in (front(-.4715), back(.4715)):
        b.shape([(-.62, .36), (.62, .36), (.62, .76), (-.62, .76)], "mustard", f)
        b.text("LOST BAGS", .220, "red_dark", lambda u, v, f=f: f(u, .56 + v, .003), 1)


def bag(b):
    """Canvas tote, 0.60 x 0.30 x 0.50 including handles."""
    rs = []
    for z, x, y in ((.000, .235, .100), (.012, .262, .122), (.060, .276, .134), (.160, .283, .140), (.260, .280, .130), (.335, .272, .112), (.352, .274, .114), (.356, .268, .108), (.350, .262, .102), (.300, .258, .100)):
        ring = []
        for k in range(32):
            a = 2 * math.pi * k / 32
            c, s = math.cos(a), math.sin(a)
            fold = 1 + .018 * math.sin(a * 5 + z * 9) * min(1, z * 8)
            ring.append((x * fold * math.copysign(abs(c) ** .55, c), y * fold * math.copysign(abs(s) ** .55, s), z))
        rs.append(ring)
    b.rings(rs, lambda r, k: "red" if r in (4, 5, 6) else "leather" if r == 9 else "cream", W, level=0)
    for s in (1, -1):
        b.tube([(-.105 * 1, s * .128, .230)] + [(-.105 * math.cos(a), s * (.116 - .016 * math.sin(a)), .335 + .150 * math.sin(a)) for a in [math.pi * i / 12 for i in range(13)]] + [(.105, s * .128, .230)], .0125, "red_dark", W, 8, .5, level=0)
        for x in (-.105, .105):
            b.block((x, s * .137, .236), (.050, .010, .050), "red_dark", .004)
    for f in (front(-.1445), back(.1445)):
        b.shape([(x, y + .125) for x, y in burst(.092, 14, .82)], "mustard", f)
        b.text("SNACK", .056, "red_dark", lambda u, v, f=f: f(u, .125 + v, .003), 1)


def backpack(b):
    """Overstuffed backpack, centred, worn with +Y away from the body. 0.35 x 0.25 x 0.47."""
    p = Builder(1)
    p.box((0, 0, 0), (.33, .20, .42), "white", W, .42, level=2)
    p.ball((0, .045, .035), (.150, .085, .160), "white", W, 20, 14)
    p.ball((.07, .03, .150), (.085, .075, .075), "white", W, 14, 10); p.ball((-.06, .035, .165), (.080, .070, .075), "white", W, 14, 10)
    b.fuse(p, .009, 8, 1800, "olive", W)
    q = Builder(1)
    q.box((0, .125, -.085), (.225, .085, .165), "white", W, .40, level=2)
    b.fuse(q, .009, 5, 700, "leather", W)
    b.tube([(-.105, .150, -.030), (0, .172, -.022), (.105, .150, -.030)], .0045, "gold", W, 6, level=0)
    b.block((.100, .160, -.046), (.012, .008, .034), "gold", .003)
    b.tube([(-.150, .060, .110), (-.090, .125, .150), (0, .142, .165), (.090, .125, .150), (.150, .060, .110)], .0055, "gold", W, 6, level=0)
    b.tube([(-.035, -.045, .215), (-.030, -.055, .262), (.030, -.055, .262), (.035, -.045, .215)], .011, "leather", W, 8, level=0)
    for s in (1, -1):
        b.tube([(s * .095, -.080, .185), (s * .105, -.170, .200), (s * .112, -.275, .150), (s * .118, -.295, .020), (s * .135, -.210, -.120), (s * .140, -.085, -.165)], .017, "leather", W, 8, .5, level=0)
    # What gives the thief away: snacks poking out of the top
    b.block((.055, .035, .245), (.060, .022, .130), "red", .006, Matrix.Rotation(.25, 4, "Y"))
    b.block((-.060, .040, .240), (.050, .020, .110), "mustard", .006, Matrix.Rotation(-.30, 4, "Y"))


def box(b):
    """Delivery box, 0.80 m, centred."""
    s = .80
    b.block((0, 0, 0), (s, s, s), "card", .018)
    for z in (1, -1):
        b.plain((0, 0, z * .4008), (s * .97, .012, .002), "card_dark")
        b.plain((0, 0, z * .4014), (s * .985, .115, .003), "cream")
    for f in (front(-.4008), back(.4008)):
        b.shape([(-.0575, .400), (-.0575, .250), (-.030, .262), (0, .250), (.030, .262), (.0575, .250), (.0575, .400)], "cream", raise_by(f, .001))
    for f in (front(-.4008), back(.4008), side(.4008, 1), side(-.4008, -1)):
        b.shape([(-.30, -.24), (.30, -.24), (.30, .06), (-.30, .06)], "red_dark", f)
        b.shape([(-.285, -.225), (.285, -.225), (.285, .045), (-.285, .045)], "card", raise_by(f, .0008))
        b.text("SNACKS", .165, "red_dark", lambda u, v, f=f: f(u, -.09 + v, .002), 1)
        for x in (.235, .300):      # this way up
            b.shape([(x - .010, .13), (x + .010, .13), (x + .010, .20), (x + .026, .20), (x, .235), (x - .026, .20), (x - .010, .20)], "ink", f)
    for sg in (1, -1):
        b.shape([(p[0] * 1.0, p[1] + .205) for p in circle(.075, 16, 0, 0, .024)], "leather", side(sg * .4008, sg))


def camera_body(b):
    """Security camera head. Pivot at the joint, lens towards -Y, 0.46 long."""
    b.block((0, -.215, .010), (.180, .400, .165), "white", .036)
    b.block((0, -.225, .104), (.215, .470, .018), "white", .008)       # sun shield
    b.block((0, -.225, .092), (.190, .420, .012), "red", .004)
    b.turned([(.086, 0), (.086, .024), (.078, .030), (.066, .024)], "charcoal", 24, (0, -.408, .010), Matrix.Rotation(math.radians(90), 4, "X"))
    b.turned([(.058, .000), (.054, .016), (.040, .024), (.020, .028)], "ink", 20, (0, -.408, .010), Matrix.Rotation(math.radians(90), 4, "X"))
    b.ball((-.016, -.434, .028), (.009, .004, .009), "steel", W, 8, 6)
    for i in range(8):
        a = 2 * math.pi * (i + .5) / 8
        b.ball((.070 * math.cos(a), -.437, .010 + .070 * math.sin(a)), (.0052, .003, .0052), "maroon", W, 6, 4)
    b.ball((.062, -.385, .104 + .012), (.011, .011, .008), "red", W, 10, 6)
    b.turned([(.026, -.012), (.030, .0), (.026, .012)], "charcoal", 14, (0, -.012, .010), Matrix.Rotation(math.radians(90), 4, "X"))
    for i in range(4):
        b.plain((.0915, -.13 - i * .030, .010), (.003, .012, .080), "grey"); b.plain((-.0915, -.13 - i * .030, .010), (.003, .012, .080), "grey")


def camera_arm(b):
    """Wall mount at the origin, arm towards -Y ending at (0, -.31, .10)."""
    b.turned([(.125, -.040), (.135, -.030), (.135, -.010), (.105, .012), (.060, .026)], "white", 28, (0, 0, 0), Matrix.Rotation(math.radians(90), 4, "X"))
    for i in range(4):
        a = math.pi / 4 + math.pi / 2 * i
        b.ball((.108 * math.cos(a), -.012, .108 * math.sin(a)), (.010, .008, .010), "steel", W, 8, 5)
    b.tube([(0, .0, 0), (0, -.06, .004), (0, -.15, .040), (0, -.24, .078), (0, -.31, .100)], [.040, .036, .030, .030, .034], "white", W, 14, level=0)
    b.ball((0, -.31, .10), (.052, .052, .052), "charcoal", W, 16, 10)
    b.tube([(.045, .0, -.05), (.052, -.09, -.052), (.044, -.20, .010), (.020, -.29, .065)], .007, "ink", W, 6, level=0)


PLANTS = ("tree", "pine", "bush")     # smooth all over


def lamp_short(b):
    """Ceiling light, 2.4 m along x."""
    b.block((0, 0, .070), (2.4, .62, .100), "steel", .025)
    for s in (1, -1):
        b.block((0, s * .305, -.030), (2.4, .070, .150), "white", .022)
        b.block((s * 1.15, 0, -.030), (.10, .60, .150), "white", .022)
    b.plain((0, 0, .000), (2.2, .56, .040), GLOW)
    b.plain((0, 0, -.035), (.030, .56, .075), "white")


def lamp(b):
    """Ceiling light, 17 m along x, hanging down from z = .125 to -.125."""
    b.block((0, 0, .070), (17.0, .92, .100), "steel", .025)
    for s in (1, -1):
        b.block((0, s * .455, -.030), (17.0, .070, .150), "white", .022)
        b.block((s * 8.45, 0, -.030), (.10, .90, .150), "white", .022)
    b.plain((0, 0, .000), (16.8, .84, .040), GLOW)
    for i in range(1, 6):
        b.plain((-8.5 + i * 17 / 6, 0, -.035), (.030, .84, .075), "white")


def door(b):
    """Staff double door: 5 m wide (x), 3 m tall, 0.10 thick, centred on x."""
    for s in (1, -1):
        cx = s * 1.25
        b.block((cx, 0, 1.49), (2.44, .085, 2.96), "teal", .020)
        for f in (front(-.0432, cx), back(.0432, cx)):
            b.shape([(-1.16, .06), (1.16, .06), (1.16, .56), (-1.16, .56)], "steel", f)
        for sg in (1, -1):
            for x in (-1, 0, 1):
                for z in (.10, .52):
                    b.ball((cx + x * 1.08, sg * .044, z), (.016, .008, .016), "grey", W, 8, 5)
            m = Matrix.Rotation(math.radians(90), 4, "X")
            b.turned([(.275, -.020), (.300, -.012), (.300, .010), (.270, .020), (.245, .010)], "white", 32, (cx, sg * .046, 2.12), m)
            b.turned([(.250, -.004), (.250, .004)], "glass", 28, (cx, sg * .066, 2.12), m)
            for k in (-.10, .02):
                f = front(-.0712, cx, 2.12) if sg < 0 else back(.0712, cx, 2.12)
                b.shape([(k - .05, -.16), (k - .01, -.16), (k + .11, .16), (k + .07, .16)], "white", f)
            b.tube([(s * .17, sg * .045, .95), (s * .17, sg * .105, .99), (s * .17, sg * .105, 1.41), (s * .17, sg * .045, 1.45)], .018, "steel", W, 10, level=0)
            b.block((s * .17, sg * .048, 1.20), (.11, .012, .64), "steel", .005)
        for z in (.4, 1.5, 2.6):
            b.block((s * 2.46, -.050, z), (.050, .030, .20), "steel", .008)


def staff_sign(b):
    """Hangs above the staff door; centred, faces -Y."""
    b.block((0, 0, 0), (3.2, .10, .72), "mustard", .035)
    f = front(-.0505)
    b.shape([(-1.52, -.29), (1.52, -.29), (1.52, .29), (-1.52, .29)], "ink", f)
    b.shape([(-1.49, -.26), (1.49, -.26), (1.49, .26), (-1.49, .26)], "mustard", raise_by(f, .001))
    b.text("STAFF ONLY", .400, "ink", lambda u, v: f(u, v, .003), 2)


def storefront(b):
    """Big sign over the entrance. Centred, faces -Y (the street)."""
    b.block((0, 0, 0), (9.6, .30, 2.10), "red", .10)
    f = front(-.1505)
    b.block((0, -.04, 1.05), (9.7, .32, .13), "mustard", .05); b.block((0, -.04, -1.05), (9.7, .32, .13), "mustard", .05)
    b.text("SNACK SHACK", 1.42, "red_dark", lambda u, v: f(u + .045, v - .045, .004), 3)
    b.text("SNACK SHACK", 1.42, "cream", lambda u, v: f(u, v, .020), 3)
    for i in range(16):
        b.ball((-4.65 + i * .62, -.215, 1.05), (.050, .040, .050), "cream", W, 10, 6)
        b.ball((-4.65 + i * .62, -.215, -1.05), (.050, .040, .050), "cream", W, 10, 6)


def awning(b):
    """Striped canopy, 10 m wide, sticking 1.7 m out towards -Y from its top back edge at the origin."""
    n = 20
    for i in range(n):
        x0 = -5 + 10 * i / n
        w, col = 10 / n, "red" if i % 2 == 0 else "cream"
        rs = []
        for y, z in ((0, 0), (-.60, -.16), (-1.20, -.38), (-1.70, -.62)):
            rs.append([(x0, y, z), (x0 + w, y, z), (x0 + w, y, z - .030), (x0, y, z - .030)])
        b.rings(rs, col, W, level=0)
        lip = [(x0 + w / 2 + w / 2 * math.cos(a), -.92 + .0 - .13 * math.sin(a)) for a in [math.pi * k / 8 for k in range(9)]]
        for g in (lambda x, z, o=0.0: (x, -1.702 - o, z), lambda x, z, o=0.0: (x, -1.690 + o, z)):
            pts = [(x0 + w, -.60)] + [(x0, -.60)] + [(p[0], p[1]) for p in reversed(lip)]
            vs = [Vector(g(*p)) for p in pts]
            face = tuple(range(len(vs)))
            nrm = (vs[1] - vs[0]).cross(vs[2] - vs[1])
            want = Vector(g(0, 0, 1)) - Vector(g(0, 0))
            b.raw(vs, [face if nrm.dot(want) > 0 else face[::-1]], [col], W)
    for x in (-4.9, 4.9):
        b.tube([(x, 0, -.75), (x, -1.62, -.66)], .025, "steel", W, 8, level=0)


def door_frame(b):
    """Entrance surround: opening 3 m wide, 3 m tall, wall 1 m thick; centred on x, y from -.5 to .5."""
    for s in (1, -1):
        b.block((s * 1.47, 0, 1.52), (.10, 1.10, 3.04), "steel", .025)
        # Theft gates
        b.block((s * 1.18, -.95 * -1, .80), (.09, .46, 1.60), "white", .040)
        b.block((s * 1.18, .95, .06), (.18, .60, .12), "charcoal", .030)
        for f in (side(s * 1.18 + .0455, 1, .95), side(s * 1.18 - .0455, -1, .95)):
            b.shape([(-.15, .30), (.15, .30), (.15, 1.38), (-.15, 1.38)], "teal", f)
    b.block((0, 0, 3.00), (3.04, 1.10, .10), "steel", .025)
    b.block((0, .56, 3.36), (1.30, .10, .50), "leaf", .040)
    f = back(.6105, 0, 3.36)
    b.text("EXIT", .400, "cream", lambda u, v: f(u, v, .003), 2)
    b.block((0, 0, .012), (2.6, 1.6, .024), "charcoal", .010)


def wall_trim(b, length):
    """Skirting, stripes and rail for a wall along x, sticking out towards -Y. Centred on x."""
    b.block((0, -.020, .11), (length, .040, .22), "charcoal", .012)
    b.plain((0, -.006, .92), (length, .012, 1.40), "teal")
    b.block((0, -.025, 1.66), (length, .050, .11), "mustard", .015)
    b.plain((0, -.007, 6.30), (length, .014, .50), "red")
    b.plain((0, -.009, 5.98), (length, .018, .09), "mustard")
    n = int(length / 1.2)
    for i in range(n + 1):
        b.plain((-length / 2 + length * i / n, -.010, .92), (.030, .020, 1.38), "navy")


# ------------------------------------------------------------------ the store itself
def ceiling(b):
    """Tiled ceiling, 29 x 59 m, underside at z = 0, hanging down a little."""
    b.plain((0, 0, .03), (59, 29, .04), "white")
    for i in range(1, 30):
        b.plain((-29.5 + i * 59 / 30, 0, .004), (.05, 29, .022), "steel")
    for i in range(1, 15):
        b.plain((0, -14.5 + i * 29 / 15, .002), (59, .05, .022), "steel")
    for y in (-6.3, 6.3):       # air ducts with bands and vents
        b.block((0, y, -.34), (56, .62, .52), "steel", .12)
        for i in range(9):
            b.block((-26 + i * 6.5, y, -.34), (.14, .70, .60), "grey", .10)
            b.block((-23 + i * 6.5, y, -.60), (.80, .40, .05), "charcoal", .015)


def floor(b):
    """Checkered floor with a coloured border, 29 x 59 m, on z = 0."""
    nx, ny = 58, 28
    w, h = 59 / nx, 29 / ny
    for i in range(nx):
        for j in range(ny):
            edge = min(i, j, nx - 1 - i, ny - 1 - j)
            c = "red" if edge == 1 and (i + j) % 2 else "tile_a" if (i + j) % 2 else "tile_b"
            x, y = -29.5 + i * w, -14.5 + j * h
            b.raw([Vector((x, y, 0)), Vector((x + w, y, 0)), Vector((x + w, y + h, 0)), Vector((x, y + h, 0))], [(0, 1, 2, 3)], [c], W)


def street(b):
    """Pavement and car park in front of the store, 60 x 26 m, from the wall (y = 0) out towards -Y."""
    b.plain((0, -14.5, -.05), (60, 23, .06), "charcoal")
    for i in range(30):
        for j in range(2):
            b.plain((-29 + i * 2, -.75 - j * 1.5, -.03), (1.97, 1.47, .10), "tile_b" if (i + j) % 2 else "tile_a")
    b.plain((0, -3.09, -.03), (60, .18, .12), "steel")
    for i in range(17):
        x = -24 + i * 3
        if abs(x) > 2:
            b.plain((x, -7.4, -.012), (.12, 5.0, .012), "cream")
            if i % 2 and i < 16:
                b.block((x + 1.5, -5.2, .05), (1.7, .20, .14), "mustard", .04)
    for i in range(5):       # crossing to the door
        b.plain((-1.6 + i * .8, -5.6, -.012), (.45, 4.2, .012), "cream")
    b.plain((0, -14.0, -.012), (60, .12, .012), "mustard")


def window(b, words="OPEN", color="red"):
    """Shop window, 4 x 3 m, centred, both sides visible in a 1 m wall."""
    for s in (-1, 1):
        y = s * .505
        b.block((0, y, 0), (4.1, .10, 3.1), "cream", .04)
        f = front(y - .0505) if s < 0 else back(y + .0505)
        for i in (-1, 1):
            b.shape([(i * .985 - .90, -1.38), (i * .985 + .90, -1.38), (i * .985 + .90, 1.38), (i * .985 - .90, 1.38)], "glass", f)
            for k in (-.35, -.05):
                b.shape([(i * .985 + k - .30, -.7), (i * .985 + k - .18, -.7), (i * .985 + k + .42, .8), (i * .985 + k + .30, .8)], "white", raise_by(f, .001))
        b.block((0, s * .60, -1.60), (4.3, .24, .10), "leather", .03)
    f = front(-.557)
    b.shape([(x, y + .15) for x, y in burst(.80, 18, .84)], color, f)
    b.text(words, 2.0 / max(4, len(words) + .6), "cream" if color != "mustard" else "red_dark", lambda u, v: f(u, .15 + v, .004), 2)


def hanging(b, words, number):
    """Aisle sign on two rods, centred, seen from both ends."""
    b.block((0, 0, 0), (1.9, .10, .86), "teal", .035)
    b.block((0, 0, .46), (2.0, .16, .10), "mustard", .03)
    for x in (-.8, .8):
        b.tube([(x, 0, .48), (x, 0, 4.2)], .012, "steel", W, 6, level=0)
    for f in (front(-.0505), back(.0505)):
        b.shape(circle(.32, 28, -.56), "cream", f)
        b.text(number, .50, "red", lambda u, v, f=f: f(-.56 + u, v, .003), 2)
        b.text(words, .34, "cream", lambda u, v, f=f: f(.33 + u, v, .003), 1)


def bottle(b, x, y, z, color, h=.27, r=.036):
    b.turned([(r * .9, 0), (r, .010), (r, h * .55), (r * .45, h * .80), (r * .40, h * .93)], color, 8, (x, y, z))
    b.turned([(r * .48, h * .93), (r * .48, h)], "red", 6, (x, y, z))
    b.turned([(r * 1.03, h * .16), (r * 1.03, h * .44)], "cream", 8, (x, y, z))


def fridge(b, light=False, words="COLD DRINKS", color="teal", cols=("leaf", "orange", "maroon", "mustard", "iris_blue", "red"), kind="bottle"):
    """Drinks fridge, 2.4 wide, 0.9 deep, 2.6 tall."""
    b.plain((0, 0, .07), (2.34, .80, .14), "charcoal")
    b.block((0, .36, 1.36), (2.4, .10, 2.46), "white", .03)
    for s in (1, -1):
        b.block((s * 1.16, 0, 1.19), (.08, .86, 2.10), "white", .03)       # up to the coloured top, not beside it
    b.block((0, 0, .22), (2.4, .88, .20), "white", .04)
    b.block((0, -.02, 2.42), (2.4, .90, .40), color, .05)
    b.text(words, .27, "cream", lambda u, v: (u, -.474, 2.42 + v), 1)
    b.plain((0, -.36, 2.195), (2.2, .10, .03), GLOW)
    b.plain((0, .30, 1.25), (2.2, .02, 1.9), "glass")
    for j, z in enumerate((.34, .80, 1.26, 1.72)):
        b.plain((0, -.02, z), (2.22, .64, .024), "steel")
        for i in range(12):
            if (i * 7 + j * 3) % 11 == 0:
                continue
            c = cols[(i // (2 if kind == "bottle" else 3) + j) % len(cols)]
            if light:
                b.plain((-1.01 + i * .184, -.18, z + .14), (.07, .07, .25), c)
                continue
            for y in (-.20, .06):
                x, h = -1.01 + i * .184, z + .013
                if kind == "bottle":
                    bottle(b, x, y, h, c, .30, .044)
                elif kind == "carton":
                    b.plain((x, y, h + .11), (.10, .10, .22), c)
                    b.rings([[(x - .05, y - .05, h + .22), (x + .05, y - .05, h + .22), (x + .05, y + .05, h + .22), (x - .05, y + .05, h + .22)], [(x - .05, y - .005, h + .275), (x + .05, y - .005, h + .275), (x + .05, y + .005, h + .275), (x - .05, y + .005, h + .275)]], "white", W, level=0)
                    b.plain((x, y - .052, h + .10), (.094, .008, .07), "red" if c in ("white", "cream") else "white")
                elif kind == "tub":
                    for k in range(1 + (i + j) % 2):
                        b.turned([(.058, 0), (.072, .115), (.076, .117), (.076, .140), (.066, .143)], lambda r_, k_, c=c: c if r_ < 1 else "white", 12, (x, y, h + k * .145))
                else:
                    for k in range(2):
                        b.turned([(.036, 0), (.043, .012), (.043, .115), (.034, .130)], c, 10, (x, y, h + k * .133))
                        b.turned([(.0436, .045), (.0436, .075)], "white", 10, (x, y, h + k * .133))
    for s in (1, -1):       # door frames, no glass surface needed
        cx = s * .565
        for dx in (-.545, .545):
            b.block((cx + dx, -.425, 1.26), (.050, .050, 1.90), "charcoal", .012)
        for z in (.335, 2.185):
            b.block((cx, -.425, z), (1.10, .050, .050), "charcoal", .012)
        b.tube([(s * .085, -.45, 1.02), (s * .085, -.50, 1.06), (s * .085, -.50, 1.52), (s * .085, -.45, 1.56)], .014, "steel", W, 8, level=0)


def produce(b, light=False, roof="leaf", first=0):
    """Fruit stand, 2.4 wide, 1.4 deep, two sloping rows of crates under a small striped roof."""
    b.block((0, 0, .25), (2.4, 1.10, .50), "card_dark", .03)
    for i in range(5):
        for s in (1, -1):
            b.plain((-.96 + i * .48, s * .556, .25), (.40, .014, .36), "card")
    fruit = (("red", .062), ("orange", .064), ("leaf", .060), ("mustard", .058), ("maroon", .050), ("leaf", .070))
    for k, s in enumerate((-1, 1)):
        tilt = Matrix.Rotation(math.radians(16 * -s), 4, "X")
        for i in range(3):
            c = Vector((-.78 + i * .78, s * .36, .68))
            m = lambda v, c=c: c + tilt @ Vector(v)
            b.block(c + tilt @ Vector((0, 0, -.10)), (.74, .62, .03), "card", .008, tilt)
            for sx in (1, -1):
                b.block(m((sx * .355, 0, 0)), (.03, .62, .20), "card", .008, tilt)
                b.block(m((0, sx * .300, 0)), (.74, .03, .20), "card", .008, tilt)
            col, r = fruit[((k * 3 + i) * (5 if first else 1) + first) % 6]
            if light:
                b.block(m((0, 0, .06)), (.66, .55, .12), col, .05, tilt)
                continue
            b.block(m((0, 0, .0)), (.66, .55, .10), col, .02, tilt)
            n = 0
            for u in range(5):
                for v in range(4):
                    n += 1
                    p = m((-.26 + u * .13 + .02 * math.sin(n * 2.3), -.20 + v * .132 + .015 * math.cos(n * 1.7), .070 + .022 * math.sin(n * 3.1)))
                    b.ball(p, (r, r, r * .94), col, W, 9, 6)
                    b.ball(p + Vector((0, 0, r * .92)), (.006, .006, .014), "brown", W, 5, 3)
            t = m((0, s * .318, .02))
            b.shape([(-.13, -.055), (.13, -.055), (.13, .055), (-.13, .055)], "ink", front(t.y - .010, t.x, t.z) if s < 0 else back(t.y + .010, t.x, t.z))
            b.text("FRESH", .085, "cream", (lambda f: lambda u, v: f(u, v, .003))(front(t.y - .010, t.x, t.z) if s < 0 else back(t.y + .010, t.x, t.z)), 1)
    for x in (-1.12, 1.12):
        b.tube([(x, 0, .5), (x, 0, 2.20)], .026, "steel", W, 8, level=0)
    for i in range(12):
        for s in (1, -1):
            x = -1.32 + (i + .5) * .22
            rs = [[(x - .11, s * y, z), (x + .11, s * y, z), (x + .11, s * y, z - .025), (x - .11, s * y, z - .025)] for y, z in ((0, 2.34), (.42, 2.20), (.76, 2.00), (.765, 1.88))]
            b.rings(rs, roof if i % 2 else "cream", W, level=0)


def trolley(b):
    """Shopping trolley, 0.55 wide, 0.95 long (front -Y), 1.0 tall."""
    def rim(z, x, y0, y1):
        return [(-x, y0, z), (x, y0, z), (x, y1, z), (-x, y1, z)]
    levels = [(.46, .17, -.34, .28), (.58, .195, -.38, .31), (.70, .22, -.42, .34), (.82, .245, -.46, .37)]
    for i, (z, x, y0, y1) in enumerate(levels):
        c = rim(z, x, y0, y1)
        b.tube(c + [c[0], c[1]], .010 if i in (0, 3) else .0055, "steel", W, 5, level=0)
    lo, hi = levels[0], levels[-1]
    for t in [k / 6 for k in range(7)]:
        for s in (1, -1):
            b.tube([(s * lo[1], lo[2] + (lo[3] - lo[2]) * t, lo[0]), (s * hi[1], hi[2] + (hi[3] - hi[2]) * t, hi[0])], .005, "steel", W, 4, level=0)
        x = -1 + 2 * t
        for e in (2, 3):
            b.tube([(x * lo[1], lo[e], lo[0]), (x * hi[1], hi[e], hi[0])], .005, "steel", W, 4, level=0)
        b.tube([(x * lo[1], lo[2], lo[0]), (x * lo[1], lo[3], lo[0])], .005, "steel", W, 4, level=0)
    for s in (1, -1):
        b.tube([(s * .245, .37, .82), (s * .25, .46, .98)], .012, "steel", W, 6, level=0)
        b.tube([(s * .20, .30, .46), (s * .235, .34, .30), (s * .235, .34, .13)], .014, "steel", W, 6, level=0)
        b.tube([(s * .235, .34, .16), (s * .18, -.36, .16)], .014, "steel", W, 6, level=0)
        for y, x in ((.34, .235), (-.36, .18)):
            b.turned([(.030, -.016), (.058, -.014), (.058, .014), (.030, .016)], "ink", 14, (s * x, y, .058), Matrix.Rotation(math.radians(90), 4, "Y"))
    b.tube([(-.27, .46, .98), (.27, .46, .98)], .021, "red", W, 10, level=0)
    b.block((0, .455, .93), (.20, .020, .075), "mustard", .008)


def baskets(b):
    """Stack of hand baskets, 0.5 x 0.36 x 0.75."""
    for i in range(6):
        z = .05 + i * .085
        c = "red" if i % 2 == 0 else "teal"
        b.rings([[(sx * x, sy * y, zz) for sx, sy in ((1, -1), (1, 1), (-1, 1), (-1, -1))] for x, y, zz in ((.19, .13, z), (.235, .165, z + .19), (.25, .18, z + .195), (.25, .18, z + .215), (.225, .155, z + .215), (.18, .12, z + .02))], c, W, level=0)
        for s in (1, -1):
            b.block((s * .10, -.171 if i % 2 else -.168, z + .15), (.09, .012, .035), "cream", .005)
    b.tube([(-.235, -.03, .70), (-.20, -.05, .80), (.20, -.05, .80), (.235, -.03, .70)], .011, "charcoal", W, 6, level=0)
    b.plain((0, 0, .025), (.44, .34, .05), "charcoal")


def display(b):
    """Pyramid of cartons with a sale sign, 1.8 x 1.2 footprint, 2.3 tall."""
    b.block((0, 0, .08), (1.8, 1.2, .16), "card", .02)
    for i in range(5):
        b.plain((-.72 + i * .36, 0, .165), (.26, 1.2, .02), "card_dark")
    n = 0
    for row, z in ((4, .38), (3, .78), (2, 1.18)):
        for i in range(row):
            for y in ((-.28, .28) if row > 2 else (0,)):
                n += 1
                c = Vector(((i - (row - 1) / 2) * .43, y, z))
                b.block(c, (.41, .50, .39), "red" if n % 2 else "mustard", .014)
                for f in (front(c.y - .2505, c.x, c.z), back(c.y + .2505, c.x, c.z)):
                    if (f(0, 0)[1] > c.y) == (y >= 0) or row == 2:
                        b.shape(circle(.135, 14), "cream", f)
                        b.text("YUM", .115, "red_dark", lambda u, v, f=f: f(u, v, .003), 1)
    b.tube([(0, 0, 1.36), (0, 0, 1.60)], .02, "steel", W, 8, level=0)
    b.block((0, 0, 1.92), (1.30, .06, .66), "teal", .03)
    for f in (front(-.0305), back(.0305)):
        b.text("SALE!", .42, "cream", lambda u, v, f=f: f(u, 1.92 + v, .003), 1)


def display_bags(b):
    """Round tower of crisp bags, 1.5 m across, with a WOW sign."""
    b.turned([(.72, 0), (.76, .02), (.76, .14), (.72, .16)], "navy", 32)
    n = 0
    for z, r, count in ((.16, .58, 14), (.58, .44, 11), (1.00, .30, 8)):
        b.turned([(r + .10, z), (r + .10, z + .02)], "steel", 28)
        for i in range(count):
            n += 1
            m = Matrix.Rotation(2 * math.pi * i / count, 4, "Z") @ Matrix.Translation((0, -r, z + .02)) @ Matrix.Rotation(math.radians(-9), 4, "X")
            c = ("orange", "leaf", "red", "teal")[(n + int(z * 3)) % 4]
            rs = [[m @ Vector((a * math.copysign(abs(math.cos(t)) ** .6, math.cos(t)), d * math.sin(t), h)) for t in [2 * math.pi * q / 12 for q in range(12)]] for a, d, h in ((.112, .006, 0), (.112, .008, .022), (.110, .052, .09), (.112, .060, .19), (.110, .040, .30), (.112, .007, .345), (.113, .006, .372))]
            b.rings(rs, lambda q, _, c=c: "cream" if q in (0, 5) else c, W, level=0)
            b.shape(burst(.062, 9, .8), "mustard", lambda x, y, o=0, m=m: m @ Vector((x, -.0615 - o, .19 + y)))
    b.tube([(0, 0, 1.0), (0, 0, 1.72)], .02, "steel", W, 8, level=0)
    for g in (lambda x, y, o=0.0: (x, -.031 - o, 1.98 + y), lambda x, y, o=0.0: (-x, .031 + o, 1.98 + y)):
        b.shape(burst(.46, 16, .84), "orange", g)
        b.text("WOW!", .34, "cream", lambda u, v, g=g: g(u, v, .003), 1)
    b.turned([(.36, -.030), (.36, .030)], "red_dark", 24, (0, 0, 1.98), Matrix.Rotation(math.radians(90), 4, "X"))


def plant(b):
    """Potted plant, 1.7 m."""
    b.turned([(.16, 0), (.19, .02), (.23, .36), (.255, .37), (.255, .43), (.225, .43), (.215, .38)], "orange", 24)
    b.turned([(.215, .385), (.01, .40)], "leather", 16)
    for i in range(15):
        a, h, r = i * 2.39996, .75 + .85 * ((i * 5) % 15) / 15, .20 + .32 * (1 - ((i * 5) % 15) / 18)
        c, s = math.cos(a), math.sin(a)
        pts = [(0, 0, .38), (c * r * .35, s * r * .35, h * .75), (c * r * .8, s * r * .8, h), (c * r * 1.3, s * r * 1.3, h - .12)]
        out = []
        for t in [k / 7 for k in range(8)]:
            p = sum((Vector(q) * w for q, w in zip(pts, ((1 - t) ** 3, 3 * t * (1 - t) ** 2, 3 * t * t * (1 - t), t ** 3))), Vector())
            out.append(p)
        b.tube(out, [.008, .010, .016, .045, .080, .085, .055, .006], "leaf" if i % 3 else "leaf_dark", W, 6, .16, level=0)


# ------------------------------------------------------------------ variety: posters and shelf stock
def art(b, kind, k):
    """A picture about 0.6 m across, drawn round (0, 0). k(o) gives a placing function raised by o."""
    s = lambda pts, col, o=.001: b.shape(pts, col, k(o))
    move = lambda pts, x, y, a=0: [(x + p[0] * math.cos(a) - p[1] * math.sin(a), y + p[0] * math.sin(a) + p[1] * math.cos(a)) for p in pts]
    bar = lambda w, h: [(-w / 2, -h / 2), (w / 2, -h / 2), (w / 2, h / 2), (-w / 2, h / 2)]
    if kind == "burst":
        s(burst(.31, 16, .84), "mustard"); b.text("YUM!", .25, "red", k(.003), 1)
    elif kind == "donut":
        s(circle(.27, 28), "tan"); s([(x * (1 + .05 * math.sin(i * 1.9)), y * (1 + .05 * math.sin(i * 1.9))) for i, (x, y) in enumerate(circle(.24, 28))], "maroon", .002); s(circle(.085, 18), "cream", .003)
        for i in range(16):
            a = i * 2.39996
            s(move(bar(.050, .015), (.13 + .055 * (i % 3) / 2) * math.cos(a), (.13 + .055 * (i % 3) / 2) * math.sin(a), a * 2.3), ("mustard", "cream", "teal", "orange")[i % 4], .004)
    elif kind == "cone":
        s([(-.13, .0), (0, -.32), (.13, .0)], "tan")
        for i in range(3):
            s(move(bar(.008, .24), -.055 + i * .055, -.12 + abs(i - 1) * .03, .45), "brown", .002)
        for x, y, c in ((-.09, .06, "cream"), (.09, .06, "red"), (0, .18, "brown")):
            s(circle(.125, 20, x, y), c, .003 + .001 * (y > .1))
        s(circle(.035, 12, .02, .32), "red_dark", .005)
    elif kind == "cup":
        s([(-.14, -.30), (.14, -.30), (.19, .16), (-.19, .16)], "red"); s([(-.158, -.12), (.158, -.12), (.172, .02), (-.172, .02)], "cream", .002)
        b.text("SLURP", .098, "red_dark", lambda u, v: k(.004)(u, -.05 + v), 1)
        s(move(bar(.43, .05), 0, .185), "cream", .003); s(move(bar(.030, .24), .06, .31, -.18), "teal", .002)
    elif kind == "pizza":
        s([(-.26, .17), (0, -.32), (.26, .17)], "mustard"); s([(-.29, .16), (.29, .16), (.27, .25), (0, .29), (-.27, .25)], "tan", .002)
        for x, y, r in ((-.09, .07, .055), (.10, .06, .050), (0, -.08, .050), (.01, .115, .035)):
            s(circle(r, 14, x, y), "red", .003)
        for x, y in ((-.03, .02), (.05, -.02), (-.15, .12)):
            s(circle(.016, 8, x, y), "leaf_dark", .004)
    elif kind == "popcorn":
        for i in range(6):
            x0, x1 = -.17 + i * .0567, -.17 + (i + 1) * .0567
            s([(x0 * .78, -.31), (x1 * .78, -.31), (x1, .06), (x0, .06)], "red" if i % 2 == 0 else "cream")
        for i in range(13):
            a = i * 2.39996
            s(circle(.058, 10, .15 * math.cos(a) * (i / 13) ** .5 * 1.1, .13 + .10 * math.sin(a) * (i / 13) ** .5), "mustard" if i % 3 == 0 else "cream", .002 + i * .0002)
    elif kind == "banana":
        out = [(.30 * math.cos(math.radians(a)), .30 * math.sin(math.radians(a)) + .14) for a in range(195, 346, 10)]
        s(out + [(x * .80, (y - .14) * .52 + .13) for x, y in reversed(out)], "mustard"); s(circle(.022, 8, .292, .075), "brown", .002); s(circle(.018, 8, -.292, .075), "brown", .002)
        s(circle(.10, 18, -.02, .12), "red", .003); s([(-.02, .21), (.03, .29), (.06, .25)], "leaf", .004)
    elif kind == "wanted":
        s(move(bar(.56, .56), 0, 0), "tan"); s(circle(.17, 24, 0, .02, .20), "skin1", .002); s(circle(.185, 24, 0, .14, .09), "ink", .003)
        s([(-.18, .00), (.18, .00), (.17, .10), (-.17, .10)], "ink", .004)
        for x in (-.07, .07):
            s(circle(.034, 12, x, .05, .026), "cream", .005); s(circle(.014, 8, x + .008, .05), "ink", .006)
        s(move(bar(.10, .016), 0, -.095, .12), "red_dark", .004); s([(-.24, -.28), (.24, -.28), (.15, -.16), (-.15, -.16)], "charcoal", .003)
    elif kind == "camera":
        s(circle(.29, 28), "white"); s(circle(.22, 26), "charcoal", .002); s(circle(.14, 22), "teal", .003); s(circle(.07, 16), "ink", .004); s(circle(.030, 10, .05, .06), "white", .005)
    elif kind == "chili":
        out = [(.26 * math.cos(math.radians(a)) + .02, .26 * math.sin(math.radians(a)) + .06) for a in range(150, 341, 12)]
        s(out + [(x * .55 + .02, y * .62 + .05) for x, y in reversed(out[:-1])], "red"); s(circle(.055, 12, -.205, .20), "leaf_dark", .002); s(move(bar(.022, .13), -.215, .28, .3), "leaf", .003)
        for x in (.13, .22, .31):
            s([(x - .035, .10), (x + .035, .10), (x + .012, .30 - x * .3)], "orange", .002)


POSTERS = {     # picture, top line, bottom line, paper, band, header
    "yum": ("burst", "TODAY ONLY", "2 FOR 1", "cream", "teal", "SNACKS"), "donut": ("donut", "FRESH BAKED", "DONUTS", "teal", "maroon", "TREATS"),
    "cone": ("cone", "TOO HOT?", "COOL OFF", "mustard", "red", "CHILL"), "cup": ("cup", "THIRSTY?", "BIG GULPS", "teal", "navy", "SIPS"),
    "pizza": ("pizza", "NIGHT SHIFT", "PIZZA", "leaf_dark", "red_dark", "MUNCH"), "popcorn": ("popcorn", "MOVIE NIGHT", "POP POP", "navy", "teal", "SALTY"),
    "banana": ("banana", "GO BANANAS", "EAT FRUIT", "cream", "leaf", "FRESH"), "wanted": ("wanted", "WANTED", "SNACK THIEF", "cream", "ink", "NOTICE"),
    "camera": ("camera", "SMILE!", "WE SEE YOU", "red_dark", "ink", "HELLO"), "chili": ("chili", "DARE YOU", "HOT CHIPS", "mustard", "maroon", "SPICY"),
}


def poster(b, name):
    """End-panel advert: framed poster centred at 2.05 m and header lettering at 3.71 m. The panel is the plane y = 0."""
    kind, head, foot, paper, band, word = POSTERS[name]
    dark = paper not in ("cream", "mustard")
    b.text(word, .235, "cream", front(-.0345, 0, 3.71), 1)
    b.block((0, -.012, 2.05), (.80, .036, 1.50), "leather" if paper != "cream" else band, .012)
    f = front(-.0305)
    k = lambda o: raise_by(f, o)
    b.shape([(-.36, 1.34), (.36, 1.34), (.36, 2.76), (-.36, 2.76)], paper, k(.0))
    b.shape([(-.36, 1.34), (.36, 1.34), (.36, 1.62), (-.36, 1.62)], band, k(.001))
    b.text(foot, min(.150, 1.02 / len(foot)), "cream", lambda x, z: k(.003)(x, 1.48 + z), 1)
    b.text(head, min(.115, .98 / len(head)), "cream" if dark else "red_dark", lambda x, z: k(.003)(x, 2.62 + z), 1)
    art(b, kind, lambda o: (lambda x, z, q=0.0: k(.001 + o)(x, 2.10 + z, q)))


def big_poster(b, name):
    """The same adverts as wide wall boards, 3 x 1.6 m, centred. The wall is the plane y = 0."""
    kind, head, foot, paper, band, word = POSTERS[name]
    dark = paper not in ("cream", "mustard")
    b.block((0, -.02, 0), (3.12, .06, 1.72), "leather", .02)
    f = front(-.0505)
    b.shape([(-1.5, -.80), (1.5, -.80), (1.5, .80), (-1.5, .80)], paper, f)
    b.shape([(-1.5, -.80), (-.30, -.80), (-.55, .80), (-1.5, .80)], band, raise_by(f, .001))
    art(b, kind, lambda o: (lambda x, z, q=0.0: f(-.96 + x * 1.9, z * 1.9, .002 + o + q)))
    b.text(head, min(.34, 2.35 / len(head)), "cream" if dark else "red_dark", lambda x, z: f(.56 + x, .28 + z, .004), 1)
    b.text(foot, min(.44, 2.75 / len(foot)), "mustard" if dark else "ink", lambda x, z: f(.56 + x, -.25 + z, .004), 1)


def stock(b, kind, light=False):
    """Spare goods for the top shelf, 2.4 m along x, 0.8 deep, on z = 0. Each kind has gaps, so rows look used."""
    rnd = lambda i: (math.sin(i * 127.1 + len(kind) * 31.7) * 43758.5) % 1
    n = 0
    for s in (1, -1):
        x = -1.15
        while x < 1.08:
            n += 1
            r = rnd(n)
            y = s * (.24 + .03 * r)
            if kind == "jars":
                c = ("orange", "leaf", "red", "maroon", "mustard")[int(n / 3) % 5]
                if r > .15:
                    if light: b.plain((x, y, .12), (.14, .14, .24), c)
                    else:
                        b.turned([(.066, 0), (.075, .012), (.075, .165), (.056, .195)], c, 12, (x, y, 0)); b.turned([(.062, .195), (.064, .2), (.064, .235), (.056, .24)], "cream", 12, (x, y, 0))
                        b.turned([(.0765, .05), (.0765, .13)], "cream", 12, (x, y, 0))
                x += .185
            elif kind == "rolls":
                for j in range(2 if r > .4 else 1):
                    if light: b.plain((x, y, .13 + j * .26), (.24, .24, .25), "white")
                    else:
                        b.turned([(.112, .005), (.120, .015), (.120, .235), (.112, .245), (.040, .245), (.036, .230)], "white", 16, (x, y, j * .25)); b.turned([(.1212, .07), (.1212, .18)], ("teal", "red", "navy")[int(n / 4) % 3], 16, (x, y, j * .25))
                x += .265
            elif kind == "cartons":
                c = ("orange", "leaf", "iris_blue", "red")[int(n / 4) % 4]
                if r > .12:
                    b.plain((x, y, .15), (.125, .125, .30), "white" if light else c)
                    if not light:
                        b.rings([[(x - .062, y - .062, .30), (x + .062, y - .062, .30), (x + .062, y + .062, .30), (x - .062, y + .062, .30)], [(x - .062, y - .006, .365), (x + .062, y - .006, .365), (x + .062, y + .006, .365), (x - .062, y + .006, .365)], [(x - .062, y - .006, .39), (x + .062, y - .006, .39), (x + .062, y + .006, .39), (x - .062, y + .006, .39)]], "white", W, level=0)
                        g = front(y - .0627, x, .16) if s < 0 else back(y + .0627, x, .16)
                        b.shape(circle(.040, 12), "cream", g); b.shape(circle(.026, 10), "mustard", raise_by(g, .0006))
                x += .150
            elif kind == "bags":
                c = ("red", "mustard", "teal", "maroon", "leaf")[int(n / 2) % 5]
                if r > .1:
                    if light: b.plain((x, y, .20), (.26, .10, .38), c)
                    else:
                        tilt = Matrix.Rotation((r - .5) * .12, 4, "Y")
                        rs = [[Vector((x, y, 0)) + tilt @ Vector((a * math.copysign(abs(math.cos(t)) ** .6, math.cos(t)), d * math.sin(t), z)) for t in [2 * math.pi * i / 14 for i in range(14)]] for a, d, z in ((.128, .006, .0), (.128, .008, .025), (.124, .050, .08), (.128, .066, .19), (.124, .046, .31), (.128, .008, .365), (.130, .006, .395))]
                        b.rings(rs, lambda i, _, c=c: "cream" if i in (0, 5) else c, W, level=0)
                        g = front(y - .0675, x, .19) if s < 0 else back(y + .0675, x, .19)
                        b.shape(burst(.075, 10, .8), "cream", g); b.text(("ZAP", "POW", "OOH", "MMM", "WOW")[int(n / 2) % 5], .062, "ink", lambda u, v, g=g: g(u, v, .002), 1)
                x += .275
            elif kind == "crates":
                w = .34 + .12 * r
                h = .26 + .14 * rnd(n + 50)
                if x + w < 1.2:
                    b.plain((x + w / 2, y, h / 2), (w - .03, .34, h), ("card", "card_dark")[n % 2])
                    if not light:
                        b.plain((x + w / 2, y, h + .001), (.06, .345, .003), "cream")
                        g = front(y - .1705, x + w / 2, h / 2) if s < 0 else back(y + .1705, x + w / 2, h / 2)
                        b.text(("CHIPS", "SOUP", "CANDY", "SODA")[n % 4], .085, "red_dark", lambda u, v, g=g: g(u, v, .002), 1)
                x += w
            else:       # bottles
                c = ("leaf", "maroon", "orange", "iris_blue")[int(n / 5) % 4]
                if r > .1:
                    if light: b.plain((x, y, .17), (.09, .09, .34), c)
                    else: bottle(b, x, y, 0, c, .38, .050)
                x += .128


AISLES = tuple(("AISLE", str(i)) for i in range(1, 8))     # products are stocked at random, so no names



PROPS = {
    "can": (can, (1, 1)), "cereal": (cereal, (1, 1)), "chocolate": (chocolate, (1, 1)),
    "counter": (counter, ()), "desk": (desk, ()), "bag": (bag, ()), "backpack": (backpack, ()), "box": (box, ()),
    "camera_body": (camera_body, ()), "camera_arm": (camera_arm, ()), "lamp": (lamp, ()), "door": (door, ()), "staff_sign": (staff_sign, ()),
    "storefront": (storefront, ()), "awning": (awning, ()), "door_frame": (door_frame, ()),
    "wall_long": (lambda b: wall_trim(b, 59.0), ()), "wall_front_a": (lambda b: wall_trim(b, 16.0), ()), "wall_front_b": (lambda b: wall_trim(b, 10.0), ()),
    "ceiling": (ceiling, ()), "floor": (floor, ()), "window": (window, ()), "street": (street, ()), "fridge": (fridge, (1, 1)), "produce": (produce, (1, 1)),
    "trolley": (trolley, ()), "baskets": (baskets, ()), "display": (display, ()), "plant": (plant, ()),
    "wall_back_a": (lambda b: wall_trim(b, 18.0), ()), "wall_back_b": (lambda b: wall_trim(b, 6.0), ()),
}
for _c, _m, _t in (("red", "red", "mustard"), ("teal", "teal", "orange"), ("mustard", "mustard", "red_dark"), ("navy", "navy", "leaf")):
    for _l in (16, 11):
        PROPS["aisle%d_%s" % (_l, _c)] = (lambda b, light=False, l=_l, m=_m, t=_t: aisle(b, float(l), light, m, t), (1, 1))
for _k in POSTERS:
    PROPS["poster_" + _k] = (lambda b, k=_k: poster(b, k), ())
for _k in ("donut", "cup", "popcorn", "wanted", "camera", "pizza", "cone"):
    PROPS["board_" + _k] = (lambda b, k=_k: big_poster(b, k), ())
for _k in ("jars", "rolls", "cartons", "bags", "crates", "bottles"):
    PROPS["stock_" + _k] = (lambda b, light=False, k=_k: stock(b, k, light), (1, 1))
for _k, _a in (("milk", ("MILK & JUICE", "iris_blue", ("white", "orange", "cream", "leaf"), "carton")), ("ice", ("ICE CREAM", "red", ("maroon", "cream", "tan", "teal"), "tub")), ("soda", ("SODA POP", "orange", ("red", "navy", "leaf", "mustard"), "can"))):
    PROPS["fridge_" + _k] = (lambda b, light=False, a=_a: fridge(b, light, *a), (1, 1))
PROPS["produce_red"] = (lambda b, light=False: produce(b, light, "red", 2), (1, 1))
PROPS["display_chips"] = (lambda b: display_bags(b), ())
for _w in ("DEALS", "SNACKS"):
    PROPS["window_" + _w.lower()] = (lambda b, w=_w: window(b, w, "teal" if w == "DEALS" else "mustard"), ())
for _w, _n in AISLES:
    PROPS["aisle_sign_" + _n] = (lambda b, w=_w, n=_n: hanging(b, w, n), ())
# Models whose front should not face the camera axis they were drawn on
# The mission locations have their own file
exec(compile(open(os.path.join(HERE, "places.py"), encoding="utf-8").read(), os.path.join(HERE, "places.py"), "exec"), globals())

# The apartment and the later locations
exec(compile(open(os.path.join(HERE, "worlds.py"), encoding="utf-8").read(), os.path.join(HERE, "worlds.py"), "exec"), globals())
# One file per group of locations. They share all the helpers above, but not each other's functions.
for _file in sorted(f for f in os.listdir(os.path.join(HERE, "worlds")) if f.endswith(".py")):
    _space = dict(globals())
    _before = dict(PROPS)
    exec(compile(open(os.path.join(HERE, "worlds", _file), encoding="utf-8").read(), os.path.join(HERE, "worlds", _file), "exec"), _space)
    _twice = [n for n, v in _before.items() if PROPS[n] is not v]
    assert not _twice, (_file, "uses names that are taken", _twice)
PLANTS = tuple(PLANTS) + ("palm", "hedge", "topiary", "cherry_tree", "cypress", "tree_giant")

TURN = {"cereal": 90, "chocolate": 90}


def glow_material():
    mat = bpy.data.materials.get("Glow") or bpy.data.materials.new("Glow")
    mat.use_nodes = True
    n = next(x for x in mat.node_tree.nodes if x.type == "BSDF_PRINCIPLED")
    n.inputs["Base Color"].default_value = (1, .96, .86, 1)
    n.inputs["Emission Color"].default_value, n.inputs["Emission Strength"].default_value = (1, .95, .82, 1), 1.2
    return mat


MOVES = ("tree", "pine", "palm", "bush", "hedge", "topiary", "plant", "corn", "grass_tall", "flowers", "bunting", "balloons", "lights_string",
         "cherry_tree", "cypress", "tree_giant", "banana_plant", "jun_fern", "pineapple_bush", "dead_tree")
FIRM = ("brown", "card_dark", "card", "wood", "wood_dark", "soil", "leather", "charcoal", "cream", "tan", "hair_brown", "hair_grey", "grey", GLOW)


def sway(name, p, color):
    """What World.shader needs to know about a point: how far up it can lean in metres, and how loose it is (0 to 1)."""
    x, z = p[0], max(0, p[2])
    if name == "bunting":
        drop = min(.34, max(0, 3.4 - .45 * (1 - (x / 3) ** 2) - z))
        return (0, 0) if color == "ink" else (drop, drop / .34)
    if name == "lights_string":
        free = 0 if color == "wood" else max(0, 1 - (x / 3) ** 2)
        return .25 * free, .4 * free
    if name == "balloons":
        free = min(1, max(0, (z - .24) / 2.2))
        return .45 * free, free
    if name in ("hedge", "topiary", "tree_giant"):      # clipped, or with a house in it
        return 0, 0 if color in FIRM or color == "orange" else .35
    if name in ("plant", "pineapple_bush"):              # the pot stands still
        up = max(0, z - (.42 if name == "plant" else .55))
        return up, min(1, up / .5)
    return z, 0 if color in FIRM and name not in ("flowers", "corn") else min(1, z / .5)      # still at the roots


def mesh_of(name, light=False, turn=0):
    b = Prop()
    PROPS[name][0](b, True) if light else PROPS[name][0](b)
    if turn:
        m = Matrix.Rotation(math.radians(turn), 4, "Z")
        b.verts = [tuple(m @ Vector(v)) for v in b.verts]
    me = bpy.data.meshes.new(name)
    me.from_pydata(b.verts, [], b.faces)
    uv = me.uv_layers.new(name="UVMap")
    me.materials.append(palette_material())
    if GLOW in b.colors:
        me.materials.append(glow_material())
    for poly, color in zip(me.polygons, b.colors):
        for li in poly.loop_indices:
            uv.data[li].uv = (.5, .5) if color == GLOW else swatch_uv(color)
        poly.material_index = 1 if color == GLOW else 0
    if name in MOVES:
        loose = me.uv_layers.new(name="Sway")
        for poly, color in zip(me.polygons, b.colors):
            for li, vi in zip(poly.loop_indices, poly.vertices):
                loose.data[li].uv = sway(name, me.vertices[vi].co, color)
        me.uv_layers.active_index = 0
    bm = bmesh.new()
    bm.from_mesh(me)
    bmesh.ops.dissolve_degenerate(bm, dist=1e-6, edges=bm.edges)
    bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4], ngon_method="EAR_CLIP")
    bm.to_mesh(me)
    bm.free()
    me.shade_smooth()
    if name not in PLANTS:
        me.set_sharp_from_angle(angle=math.radians(50))
    return me


def make(name, light=False, turn=0):
    sc = scene()
    label = "Prop_" + name + ("_light" if light else "")
    old = bpy.data.objects.get(label)
    if old:
        bpy.data.objects.remove(old, do_unlink=True)
    ob = bpy.data.objects.new(label, mesh_of(name, light, turn))
    sc.collection.objects.link(ob)
    if name not in PLANTS:
        m = ob.modifiers.new("Normals", "WEIGHTED_NORMAL")
        m.keep_sharp, m.weight = True, 90
    return ob


def tris(ob):
    return sum(len(p.vertices) - 2 for p in ob.data.polygons)


def export(name, keep=False):
    os.makedirs(OUT, exist_ok=True)
    obs = [make(name, False, TURN.get(name, 0))]
    if PROPS[name][1]:
        obs.append(make(name, True, TURN.get(name, 0)))
        for i, ob in enumerate(obs):
            ob.name = "%s_LOD%d" % (name, i)
    else:
        obs[0].name = name + "_model"
    bpy.ops.object.select_all(action="DESELECT")
    for ob in obs:
        ob.select_set(True)
    bpy.context.view_layer.objects.active = obs[0]
    bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, name + ".fbx"), use_selection=True, object_types={"MESH"}, apply_scale_options="FBX_SCALE_ALL",
                             bake_space_transform=True, add_leaf_bones=False, bake_anim=False, use_mesh_modifiers=True, mesh_smooth_type="OFF")
    report = [tris(ob) for ob in obs]
    for ob in [] if keep else obs:
        data = ob.data
        bpy.data.objects.remove(ob, do_unlink=True)
        bpy.data.meshes.remove(data)
    return report


def look(path, name, turn=-30, tilt=18, size=None, light=False, pixels=(700, 600), focus=None, view=None):
    """Renders one prop on its own."""
    ob = make(name, light)
    sc = scene()
    bpy.context.view_layer.update()
    pts = [Vector(c) for c in ob.bound_box]
    mid = Vector(focus) if focus else sum(pts, Vector()) / 8
    reach = view or max((p - mid).length for p in pts) * 1.75
    hold = bpy.data.objects.new("Hold", None)
    sc.collection.objects.link(hold)
    hidden = [o for o in sc.objects if o.type in ("MESH", "ARMATURE") and o is not ob and not o.hide_render]
    for o in hidden:
        o.hide_render = True
    for o in [o for o in sc.objects if o.name.startswith("Preview")]:
        bpy.data.objects.remove(o, do_unlink=True)
    cam = bpy.data.objects.new("PreviewCam", bpy.data.cameras.new("PreviewCam"))
    cam.data.type, cam.data.ortho_scale = "ORTHO", reach
    cam.data.clip_end = 500
    d = Matrix.Rotation(math.radians(turn), 4, "Z") @ Matrix.Rotation(math.radians(-tilt), 4, "X") @ Vector((0, -1, 0))
    cam.location = mid + d * 60
    cam.rotation_euler = (-d).to_track_quat("-Z", "Y").to_euler()
    sc.collection.objects.link(cam)
    sc.camera = cam
    for e, rx, rz in ((2.6, 48, turn - 38), (.7, 60, turn + 60)):
        l = bpy.data.objects.new("PreviewSun", bpy.data.lights.new("PreviewSun", "SUN"))
        l.data.energy, l.data.angle, l.rotation_euler = e, .2, (math.radians(rx), 0, math.radians(rz))
        sc.collection.objects.link(l)
    if not sc.world:
        sc.world = bpy.data.worlds.new("PreviewWorld")
    sc.world.use_nodes = True
    bg = next(x for x in sc.world.node_tree.nodes if x.type == "BACKGROUND")
    bg.inputs[0].default_value, bg.inputs[1].default_value = (.60, .56, .47, 1), .55
    sc.render.engine = "BLENDER_EEVEE"
    sc.view_settings.view_transform = "Standard"
    sc.render.resolution_x, sc.render.resolution_y = pixels
    sc.render.filepath = path
    bpy.ops.render.render(write_still=True, scene=sc.name)
    for o in hidden:
        o.hide_render = False
    n = tris(ob)
    bpy.data.objects.remove(hold, do_unlink=True)
    bpy.data.objects.remove(ob, do_unlink=True)
    return n
