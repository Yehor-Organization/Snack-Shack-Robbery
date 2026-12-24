"""Hospital, subway station and TV station. Loaded by props.py. Metres; the front faces -Y."""


def RX(d): return Matrix.Rotation(math.radians(d), 4, "X")
def RY(d): return Matrix.Rotation(math.radians(d), 4, "Y")
def RZ(d): return Matrix.Rotation(math.radians(d), 4, "Z")


def _quad(b, x0, z0, x1, z1, color, place, o=0.0):
    b.shape([(x0, z0), (x1, z0), (x1, z1), (x0, z1)], color, raise_by(place, o))


def _moved(b, first, m):
    b.verts[first:] = [tuple(m @ Vector(v)) for v in b.verts[first:]]


def _hull(b, sections, color, n=28, power=2.0):
    """A smooth body along Y. sections are (y, centre height, half width, half height)."""
    rs = []
    for y, z, w, h in sections:
        rs.append([(w * math.copysign(abs(math.cos(t)) ** (2 / power), math.cos(t)), y, z + h * math.copysign(abs(math.sin(t)) ** (2 / power), math.sin(t))) for t in [2 * math.pi * (k + .5) / n for k in range(n)]])
    b.rings(rs, color, W, level=0)


def _plaster(b, place, size, o=0.0):
    """Two crossed sticking plasters: the badge of Saint Biscuit's."""
    for i, t in enumerate((math.pi / 4, -math.pi / 4)):
        c, s = math.cos(t), math.sin(t); at = lambda x, z, k=0.0, c=c, s=s, i=i: place(x * c - z * s, x * s + z * c, o + i * .006 + k)
        l, w = size, size * .30
        b.shape([(-l + w * .5, -w), (l - w * .5, -w), (l, -w * .5), (l, w * .5), (l - w * .5, w), (-l + w * .5, w), (-l, w * .5), (-l, -w * .5)], "tan", at)
    at = raise_by(place, o + .012); c = s = math.cos(math.pi / 4) * size * .32
    b.shape([(-c * 1.4, 0), (0, -c * 1.4), (c * 1.4, 0), (0, c * 1.4)], "cream", at)


# ------------------------------------------------------------------ the hospital
def ambulance(b):
    """Box-body ambulance: 2.2 wide, 5.8 long, 3.0 tall. Nose at -Y."""
    arch = lambda y: [(y + .46 * math.cos(math.radians(a)), .36 + .46 * math.sin(math.radians(a))) for a in range(10, 171, 20)]
    extrude(b, [(-2.82, .40), (-2.84, .98), (-2.66, 1.18), (-2.06, 1.32), (-1.46, 2.12), (-1.18, 2.24), (-.86, 2.24), (-.86, .40)] + arch(-1.86), -.99, .99, "cream", .07)
    extrude(b, [(-2.045, 1.355), (-1.49, 2.10), (-1.45, 2.08), (-1.98, 1.345)], -.84, .84, "ink", .01)
    extrude(b, [(-.90, .40), (-.90, 2.62), (-.76, 2.74), (2.72, 2.74), (2.84, 2.62), (2.84, .40)] + arch(1.72), -1.09, 1.09, "white", .07)
    b.plain((0, 0, .46), (1.7, 5.2, .26), "ink")
    for s in (1, -1):
        for y in (-1.86, 1.72): wheel(b, s * .92, y, .38, .24, "steel", n=20)
        g = side(s * .992, s); f = lambda y, z, o=0.0, g=g, s=s: g(s * y, z, o)
        b.shape([(p[0] * s, p[1]) for p in ((-1.80, 1.40), (-1.34, 2.02), (-1.02, 2.02), (-1.02, 1.40))][::s], "ink", side(s * .994, s)); b.plain((s * .996, -1.90, .80), (.012, .014, .70), "charcoal"); b.block((s * 1.0, -1.12, 1.20), (.03, .18, .04), "charcoal", .010)
        h = side(s * 1.093, s); q = lambda y0, z0, y1, z1, c, o=0.0, h=h, s=s: b.shape([(s * y0, z0), (s * y1, z0), (s * y1, z1), (s * y0, z1)][::s], c, raise_by(h, o))
        q(-.82, .92, 2.76, 1.30, "teal")
        for i in range(12): q(-.80 + i * .298, 1.31 if i % 2 else 1.42, -.80 + (i + 1) * .298, 1.42 if i % 2 else 1.53, "mustard")
        b.text("AMBULANCE", .52, "teal", lambda x, z, o=0.0, h=h, s=s: h(s * .55 + x, 1.95 + z, .003 + o), 1)
        _plaster(b, lambda x, z, o=0.0, h=h, s=s: h(s * 2.42 + x, 1.98 + z, o + .003), .30)
        b.text("JELLY BELLY? CALL 112", .19, "cream", lambda x, z, o=0.0, h=h, s=s: h(s * .97 + x, 1.105 + z, .004 + o), 1)
        b.block((s * .72, -2.80, .84), (.36, .10, .24), GLOW, .04); b.block((s * .72, -2.80, .64), (.36, .08, .09), "orange", .025); b.block((s * .98, 2.84, 1.10), (.14, .06, .62), "red", .02); b.block((s * .98, 2.85, 1.52), (.14, .06, .16), "orange", .02)
        b.tube([(s * .97, -1.70, 1.42), (s * 1.16, -1.74, 1.46)], .018, "ink", W, 6, level=0); b.block((s * 1.18, -1.74, 1.58), (.10, .12, .34), "ink", .03)
        # lights on the corners of the roof
        for y in (-.70, 2.62): b.block((s * .90, y, 2.79), (.30, .20, .13), "iris_blue", .04)
        b.block((s * .50, 2.86, 1.62), (.86, .03, 1.86), "white", .012); b.block((s * .50, 2.875, 2.00), (.60, .02, .62), "ink", .008); b.block((s * .10, 2.89, 1.36), (.05, .05, .26), "charcoal", .014)
        _quad(b, -.40, .90, .40, 1.26, "teal", back(2.876, s * .50, 0))
    b.block((0, -1.16, 2.30), (1.60, .30, .10), "ink", .03)
    for x, c in ((-.52, "iris_blue"), (0, "white"), (.52, "iris_blue")): b.block((x, -1.16, 2.41), (.50, .26, .17), c, .05)
    for x in (-.52, .52): b.plain((x, -1.292, 2.41), (.30, .012, .06), GLOW)
    b.block((0, -2.84, .50), (2.0, .18, .26), "charcoal", .06); b.block((0, 2.90, .46), (2.0, .26, .14), "charcoal", .04); b.block((0, -2.845, .88), (.84, .05, .26), "ink", .02)
    for k in range(3): b.plain((0, -2.874, .80 + k * .08), (.78, .012, .022), "steel")
    b.block((0, -2.938, .50), (.50, .014, .13), "cream", .004); b.text("OUCH 1", .10, "ink", front(-2.946, 0, .50), 1)
    f = lambda x, y, o=0.0: (x, -2.36 + y * .974 - .0 * o, 1.262 + y * .226 + .010 + o); b.text("HELP", .30, "teal", f, 1); b.block((0, .9, 2.80), (.8, 1.0, .12), "steel", .04)


def hosp_bed(b):
    """Hospital bed, 1.04 x 2.2 m, back raised. The head is at +Y."""
    for sx in (1, -1):
        for y in (-.82, .82): b.turned([(.055, -.025), (.075, -.018), (.075, .018), (.055, .025)], "ink", 14, (sx * .40, y, .075), AX); b.tube([(sx * .40, y, .10), (sx * .40, y, .34)], .022, "steel", W, 7, level=0)
        b.block((sx * .42, 0, .36), (.06, 1.90, .07), "steel", .02)
        for y0, y1, z in ((-.60, .10, .60), (.24, .74, .72)):
            b.tube([(sx * .53, y0, z - .06), (sx * .53, y0, z + .24), (sx * .53, y0 + .06, z + .30), (sx * .53, y1 - .06, z + .30), (sx * .53, y1, z + .24), (sx * .53, y1, z - .06)], .016, "steel", W, 6, level=0)
            for k in (1, 2): y = y0 + (y1 - y0) * k / 3; b.tube([(sx * .53, y, z - .04), (sx * .53, y, z + .30)], .010, "steel", W, 5, level=0)
    b.block((0, -.35, .46), (.96, 1.32, .10), "charcoal", .025); b.block((0, -.36, .575), (.94, 1.36, .16), "white", .06)
    m = RX(38); b.block((0, .62, .735), (.94, .86, .10), "charcoal", .025, m); b.block(Vector((0, .60, .755)) + m @ Vector((0, 0, .10)), (.92, .86, .15), "white", .06, m); b.block(Vector((0, .60, .755)) + m @ Vector((0, .20, .235)), (.66, .38, .14), "cream", .06, m)
    b.block((0, -.40, .625), (1.00, 1.20, .12), "glass", .05); b.block((0, .15, .66), (.99, .20, .10), "white", .04)
    b.block((0, -1.06, .60), (1.02, .06, .52), "teal", .025); b.block((0, 1.05, .82), (1.02, .06, .74), "teal", .025)
    b.block((0, -1.10, .64), (.30, .02, .36), "wood", .008); _quad(b, -.12, -.14, .12, .13, "white", front(-1.112, 0, .64)); b.block((0, -1.115, .80), (.12, .02, .04), "steel", .006)
    p = [(-.10, .06), (-.05, -.02), (-.01, .02), (.04, -.09), (.10, .08)]        # the temperature goes the wrong way
    for (x0, z0), (x1, z1) in zip(p, p[1:]): b.tube([(x0, -1.115, .63 + z0), (x1, -1.115, .63 + z1)], .005, "red", W, 4, level=0)


def hosp_curtain(b):
    """A curtain on a rail between two posts, 2.3 m wide and 2.15 m tall."""
    for s in (1, -1): b.turned([(.17, 0), (.17, .02), (.05, .045), (.022, .07), (.022, 2.16), (.035, 2.17), (.02, 2.21)], "steel", 14, (s * 1.12, 0, 0))
    b.tube([(-1.12, 0, 2.12), (1.12, 0, 2.12)], .018, "steel", W, 8, level=0); n = 66; rs = []
    for i in range(n + 1):
        t = i / n; x = -1.05 + 1.86 * t; y = .065 * math.sin(t * 58) * (1 + .3 * math.sin(t * 11)); rs.append([(x, y * .55 - .010, 2.05), (x, y * .55 + .010, 2.05), (x + .02 * math.sin(t * 9), y * 1.3 + .010, .34), (x + .02 * math.sin(t * 9), y * 1.3 - .010, .34)])
    b.rings(rs, lambda i, k: "teal" if i // 6 % 2 else "white", W, level=0)
    for i in range(10): ring(b, .032, .006, "steel", (-1.03 + i * .202, 0, 2.10), AX, 12, 5)


def wheelchair(b):
    """A racing wheelchair with a number on its back, 0.75 x 1.1 m."""
    for s in (1, -1):
        ring(b, .30, .022, "ink", (s * .31, .10, .325), AX, 30, 7); ring(b, .255, .010, "steel", (s * .345, .10, .325), AX, 26, 5); b.turned([(.04, -.035), (.04, .035)], "red", 12, (s * .31, .10, .325), AX)
        for k in range(6): a = k * math.pi / 3; b.tube([(s * .31, .10 + .03 * math.cos(a), .325 + .03 * math.sin(a)), (s * .31, .10 + .285 * math.cos(a), .325 + .285 * math.sin(a))], .007, "steel", W, 4, level=0)
        b.turned([(.05, -.02), (.075, -.014), (.075, .014), (.05, .02)], "charcoal", 14, (s * .25, -.40, .076), AX); b.tube([(s * .25, -.40, .08), (s * .25, -.36, .22), (s * .25, -.30, .44)], .016, "red", W, 7, level=0)
        b.tube([(s * .25, .32, .28), (s * .25, .30, .92), (s * .25, .36, .98), (s * .25, .47, .98)], .016, "red", W, 7, level=0); b.tube([(s * .25, .38, .98), (s * .25, .49, .98)], .024, "ink", W, 8, level=0); b.tube([(s * .25, -.32, .46), (s * .25, .30, .46)], .016, "red", W, 7, level=0)
        b.block((s * .26, .0, .70), (.07, .42, .04), "ink", .015); b.tube([(s * .26, -.17, .47), (s * .26, -.17, .69)], .013, "red", W, 6, level=0)
        b.tube([(s * .22, -.32, .45), (s * .17, -.48, .30), (s * .15, -.54, .13)], .014, "red", W, 6, level=0); b.block((s * .14, -.58, .12), (.18, .20, .022), "ink", .008)
    b.block((0, -.01, .50), (.46, .56, .06), "teal", .025); b.block((0, .285, .74), (.46, .05, .44), "teal", .02)
    b.block((0, .325, .72), (.30, .02, .26), "white", .006); b.text("7", .26, "red", back(.337, 0, .72), 1); b.tube([(-.31, .10, .325), (.31, .10, .325)], .014, "steel", W, 6, level=0)


def hosp_xray(b):
    """Table with the camera on an arm over it, and behind it the picture: a rib cage with a donut inside. 2.5 x 1.5 m, 2.35 m tall."""
    b.block((0, -.18, .80), (2.2, .72, .10), "white", .04); b.block((0, -.18, .88), (2.06, .62, .08), "teal", .03); b.block((-.82, -.18, .92), (.34, .46, .10), "cream", .04)
    b.block((.15, -.18, .42), (.80, .44, .70), "white", .06); b.block((.15, -.18, .05), (1.20, .62, .10), "charcoal", .03)
    b.block((.98, .46, 1.12), (.26, .24, 2.24), "white", .06); b.block((.98, .44, .06), (.52, .52, .12), "charcoal", .03); b.block((.98, .12, 1.98), (.22, .60, .20), "steel", .05)
    b.block((.74, -.18, 1.98), (.66, .22, .20), "steel", .05); b.turned([(.20, 0), (.22, .03), (.22, .26), (.13, .34)], "white", 22, (.42, -.18, 1.74)); b.turned([(.10, -.14), (.15, 0), (.12, .01)], "ink", 20, (.42, -.18, 1.74)); b.turned([(.055, 0), (.055, .012)], GLOW, 14, (.42, -.18, 1.594))
    b.block((-.34, .52, 1.62), (1.56, .10, 1.42), "charcoal", .04); f = front(.468, -.34, 1.62); _quad(b, -.70, -.63, .70, .63, "navy_dark", f)
    for s in (1, -1): b.block((-.34 + s * .55, .52, .47), (.08, .08, .92), "charcoal", .02); b.block((-.34 + s * .55, .50, .03), (.10, .46, .06), "charcoal", .02)
    g = raise_by(f, .004)
    b.shape(circle(.13, 18, 0, .40, .15), "white", g); b.shape([(-.07, .27), (-.05, .21), (.05, .21), (.07, .27)], "white", g)
    for s in (1, -1): b.shape(circle(.034, 10, s * .05, .41), "navy_dark", raise_by(f, .007))
    for k in range(6): _quad(b, -.022, .125 - k * .095, .022, .190 - k * .095, "white", g)
    for s in (1, -1):
        for k in range(4):
            z = .15 - k * .10; w = .25 + .035 * min(k, 2); pts = [(.03 + w * t, z + .035 * math.sin(math.pi * t) - .06 * t * t) for t in (0, .33, .66, 1)]
            o = [(x, y + .014) for x, y in pts] + [(x, y - .014) for x, y in pts[::-1]]; b.shape([(s * x, y) for x, y in o], "white", g)
        _quad(b, min(s * .06, s * .33), .185, max(s * .06, s * .33), .212, "white", g); b.shape([(s * x, z) for x, z in ((.32, .20), (.40, -.10), (.44, -.38), (.41, -.38), (.36, -.10), (.29, .18))], "white", g)
    b.shape([(-.17, -.50), (-.05, -.56), (.05, -.56), (.17, -.50), (.20, -.41), (.08, -.44), (-.08, -.44), (-.20, -.41)], "white", g)
    b.shape(circle(.115, 20, .09, -.27), "mustard", raise_by(f, .008)); b.shape(circle(.095, 20, .09, -.26), "red", raise_by(f, .011)); b.shape(circle(.036, 12, .09, -.27), "navy_dark", raise_by(f, .014))
    b.text("SAY AAH", .10, "leaf", raise_by(front(.468, .10, 2.16), .004), 1)


def giant_jelly(b):
    """Dessert of the day, for two hundred people, on a serving trolley. 1.7 m across, 2.1 m tall."""
    for x in (-.55, .55):
        for y in (-.55, .55): b.turned([(.06, -.03), (.09, -.02), (.09, .02), (.06, .03)], "ink", 14, (x, y, .09), AX); b.tube([(x, y, .12), (x, y, .62)], .025, "steel", W, 7, level=0)
    b.block((0, 0, .30), (1.24, 1.24, .05), "steel", .015); b.block((0, 0, .64), (1.34, 1.34, .06), "steel", .02); b.tube([(-.55, .66, .64), (-.55, .82, .92), (.55, .82, .92), (.55, .66, .64)], .022, "steel", W, 7, level=0)
    b.turned([(.55, .67), (.78, .70), (.84, .755), (.82, .765), (.60, .725)], "white", 36)
    n = 48; prof = ((.70, .735), (.735, .80), (.70, 1.04), (.655, 1.10), (.645, 1.16), (.60, 1.40), (.545, 1.46), (.53, 1.52), (.47, 1.72), (.40, 1.80), (.22, 1.845), (.05, 1.84))
    b.rings([[(r * (1 + .055 * math.cos(12 * t) * min(1, r * 2)) * math.cos(t) + .05 * (z - .73) ** 2, r * (1 + .055 * math.cos(12 * t) * min(1, r * 2)) * math.sin(t), z) for t in [2 * math.pi * k / n for k in range(n)]] for r, z in prof], lambda i, k: "red" if i < 3 else "orange" if i < 6 else "mustard", W, level=0)
    for k in range(9): a = k * 2 * math.pi / 9; blob(b, (.755 * math.cos(a), .755 * math.sin(a), .80), .085, "cream", k, .1, 9, 5)
    blob(b, (.06, 0, 1.87), .17, "cream", 3, .12, 12, 6); b.ball((.06, 0, 2.03), .085, "red_dark", W, 14, 9); b.tube([(.06, 0, 2.10), (.08, .01, 2.17), (.13, .02, 2.22)], .007, "leaf_dark", W, 5, level=0)
    b.ball((-.30, -.555, 1.52), (.035, .02, .05), "white", W, 8, 6); b.ball((-.44, -.60, 1.22), (.04, .02, .07), "white", W, 8, 6)
    b.block((.36, -.70, .47), (.42, .02, .20), "cream", .006); b.text("DO NOT WOBBLE", .058, "red_dark", front(-.712, .36, .47), 1); b.tube([(.20, -.69, .55), (.20, -.68, .63)], .005, "ink", W, 4, level=0); b.tube([(.52, -.69, .55), (.52, -.68, .63)], .005, "ink", W, 4, level=0)


def sign_hospital(b):
    shop_sign(b, "SAINT BISCUIT HOSPITAL", "teal", "cream", 9.0)


# ------------------------------------------------------------------ the subway
def metro_train(b):
    """The front car of a subway train: 11 m along Y, nose at -Y, 2.9 m wide. Its floor is at z = 0; the wheels are in the pit."""
    secs = [(5.45, 1.38, 1.40, 1.56), (5.35, 1.38, 1.45, 1.62), (-4.55, 1.38, 1.45, 1.62), (-5.05, 1.34, 1.42, 1.56), (-5.35, 1.26, 1.34, 1.44), (-5.52, 1.18, 1.18, 1.30), (-5.58, 1.16, 1.02, 1.16)]
    n = 40
    def paint(i, k):
        t = 360 * (k + 1) / n; return "steel" if 42 < t < 140 else "red" if i > 1 else "cream" if 0 <= t < 42 or t > 140 and t <= 196 or t > 352 else "red"
    _hull(b, secs, paint, n, 5.5); b.block((0, 0, -.42), (2.3, 10.3, .42), "ink", .05)
    for y in (-3.9, -2.9, 2.9, 3.9):
        for s in (1, -1): b.turned([(.31, -.07), (.31, .07)], "steel", 16, (s * .72, y, -.52), AX)
    for y in (-3.4, 3.4): b.plain((0, y, -.50), (1.24, 1.7, .22), "charcoal")
    for s in (1, -1):
        for y in (-2.7, 0.4, 3.5):        # double doors
            b.block((s * 1.452, y, 1.06), (.05, 1.44, 2.12), "red_dark", .015)
            for e in (1, -1): b.block((s * 1.475, y + e * .345, 1.06), (.03, .64, 2.04), "red", .010); b.plain((s * 1.492, y + e * .345, 1.42), (.010, .40, .84), "ink")
            b.plain((s * 1.492, y, 1.06), (.012, .012, 2.02), "ink"); b.block((s * 1.46, y, 2.24), (.05, .16, .08), "orange", .015); b.plain((s * 1.45, y, -.03), (.12, 1.40, .05), "mustard")
        for y, l in ((-4.35, 1.1), (-1.15, 1.3), (1.95, 1.3), (4.75, .85)):
            b.block((s * 1.455, y, 1.48), (.04, l, .92), "steel", .015); b.plain((s * 1.477, y, 1.48), (.012, l - .12, .80), "ink"); b.plain((s * 1.479, y, 1.72), (.014, l - .10, .03), "steel")
        b.text("CRUMB LINE", .26, "red", lambda x, z, s=s: (s * 1.462, -1.15 + s * x, .62 + z), 1); b.text("CRUMB LINE", .26, "red", lambda x, z, s=s: (s * 1.462, 1.95 + s * x, .62 + z), 1)
        b.block((s * .78, -5.555, .52), (.34, .06, .22), "ink", .02); b.turned([(.085, 0), (.085, .03), (.06, .04)], GLOW, 16, (s * .86, -5.58, .52), RX(90)); b.turned([(.05, 0), (.05, .03)], "red_dark", 12, (s * .70, -5.58, .52), RX(90)); b.block((s * .90, 5.47, .55), (.22, .04, .16), "red_dark", .015)
    b.block((0, -5.555, 1.62), (1.96, .10, .92), "charcoal", .04); b.block((0, -5.602, 1.62), (1.84, .03, .80), "ink", .012); b.plain((0, -5.615, 1.62), (.05, .02, .80), "charcoal")
    b.block((0, -5.51, 2.26), (1.30, .14, .26), "ink", .03); b.text("LAST TRAIN", .20, "mustard", front(-5.584, 0, 2.26), 1); b.text("9", .42, "cream", front(-5.592, 0, .82), 1)
    for s in (1, -1): b.tube([(s * .40, -5.615, 1.24), (s * .18, -5.625, 1.66)], .010, "steel", W, 5, level=0)
    b.block((0, -5.45, -.12), (1.9, .30, .34), "charcoal", .05); b.block((0, -5.66, -.10), (.34, .22, .18), "steel", .04); b.block((0, 5.47, 1.10), (.84, .04, 2.0), "charcoal", .015); b.block((0, 5.49, 1.45), (.50, .03, .70), "ink", .01)
    for y in (-3.4, 0, 3.4): b.block((0, y, 3.06), (1.3, 1.7, .16), "steel", .05); [b.plain((0, y - .6 + k * .3, 3.145), (1.0, .10, .016), "charcoal") for k in range(5)]


def metro_gate(b):
    """One cabinet of the ticket gates, 0.3 m wide, 1.6 m along Y. Its little doors are open."""
    b.block((0, 0, .50), (.26, 1.60, 1.00), "steel", .06); b.block((0, 0, .035), (.30, 1.66, .07), "charcoal", .02); b.block((0, 0, 1.015), (.30, 1.64, .05), "teal", .02)
    b.block((0, -.62, 1.06), (.20, .24, .07), "ink", .025, RX(14)); b.shape(circle(.065, 16), "mustard", lambda x, y, o=0.0: (x, -.62 + y * .97, 1.098 + y * .242 + o)); b.ball((0, .60, 1.06), (.05, .05, .045), "leaf", W, 10, 7)
    _quad(b, -.09, .74, .09, .92, "ink", front(-.803)); b.shape([(-.05, .81), (0, .81), (0, .77), (.065, .83), (0, .89), (0, .85), (-.05, .85)], "leaf", front(-.807)); b.block((0, -.795, .52), (.10, .03, .05), "ink", .01)
    for s in (1, -1): b.block((s * .155, .22, .66), (.035, .50, .52), "red", .014); b.block((s * .178, .44, .66), (.012, .04, .40), "white", .004); b.plain((s * .131, -.35, .55), (.006, .50, .34), "charcoal")


def metro_tickets(b):
    """A pair of ticket machines, 2.0 m wide and 2.2 m tall, for against a wall."""
    b.block((0, .02, 2.03), (2.04, .62, .34), "navy", .05); b.text("TICKETS", .28, "mustard", front(-.296, 0, 2.03), 1)
    for i, x in enumerate((-.5, .5)):
        c = ("red", "teal")[i]; b.block((x, .04, .95), (.96, .54, 1.84), c, .04); b.plain((x, .04, .03), (.90, .50, .06), "ink")
        b.block((x - .12, -.235, 1.42), (.60, .04, .50), "charcoal", .015); f = front(-.257, x - .12, 1.42); _quad(b, -.26, -.20, .26, .20, "navy_dark", f)
        if i == 0:
            for k in range(6): _quad(b, -.23 + k % 3 * .16, -.15 + k // 3 * .17, -.10 + k % 3 * .16, -.03 + k // 3 * .17, ("mustard", "leaf", "shirt_blue", "orange", "cream", "red")[k], f, .003)
        else: b.text("OUT OF", .11, "mustard", raise_by(lambda u, v, o=0.0, f=f: f(u, v + .07, o), .003), 1); b.text("ORDER", .11, "mustard", raise_by(lambda u, v, o=0.0, f=f: f(u, v - .07, o), .003), 1)
        b.block((x + .32, -.240, 1.52), (.16, .04, .22), "steel", .012); b.plain((x + .32, -.262, 1.54), (.014, .008, .09), "ink"); b.block((x + .32, -.240, 1.24), (.18, .04, .12), "ink", .012); b.plain((x + .32, -.264, 1.24), (.13, .010, .02), "leaf")
        b.block((x, -.225, .62), (.52, .06, .26), "steel", .02); b.block((x, -.250, .62), (.42, .03, .17), "ink", .01); _quad(b, -.40, .22, .40, .34, "cream", front(-.233, x, 0)); b.text(("EXACT CRUMBS ONLY", "SORRY")[i], (.075, .10)[i], "ink", front(-.236, x, .28), 1)
    b.tube([(.60, -.26, .60), (.62, -.34, .50), (.66, -.36, .30), (.60, -.38, .06), (.72, -.52, .012), (.90, -.50, .010)], .022, "cream", W, 5, flat=.12, level=0)


def metro_sign(b, words="CRUMB STREET"):
    """The station's name on a bitten biscuit, 2.9 m wide. Hangs on a wall: the back is y = 0."""
    n = 80; rim = []
    for k in range(n):
        a = 2 * math.pi * k / n; r = .84 + .028 * math.cos(16 * a); x, z = r * math.cos(a), r * math.sin(a); d = math.hypot(x - .66, z - .72)
        if d < .30: x, z = .66 + (x - .66) / d * .30, .72 + (z - .72) / d * .30
        rim.append((x, z))
    b.rings([[(x * s, y, z * s) for x, z in rim] for y, s in ((0, .99), (-.05, 1), (-.09, .96), (-.10, .90))], "tan", W, level=0)
    for x, z, r in ((-.42, .50, .10), (.10, .62, .08), (-.10, .36, .06), (-.40, -.50, .09), (.12, -.44, .10), (.48, -.46, .07), (-.06, -.66, .07), (.36, .34, .06)): b.ball((x, -.095, z), (r, .04, r * .9), "brown", W, 10, 7)
    b.block((0, -.10, 0), (2.90, .12, .44), "navy", .04); b.block((0, -.10, 0), (2.98, .08, .52), "cream", .03); b.text(words, 2.6 / (len(words) * .58), "cream", front(-.166), 1)


def metro_busker(b):
    """Everything a busker needs, except the busker: guitar, little amplifier, stool, microphone and an open case with some money."""
    v = len(b.verts)
    out = [(.0, .21), (.11, .21), (.18, .12), (.165, .02), (.125, -.06), (.15, -.16), (.14, -.27), (.05, -.33), (-.05, -.33), (-.14, -.27), (-.15, -.16), (-.125, -.06), (-.165, .02), (-.18, .12), (-.11, .21)]
    out = [(x, -z) for x, z in out]        # the wide half is at the bottom
    b.rings([[(x * s, y, z * s) for x, z in out] for y, s in ((-.05, .97), (-.04, 1), (.04, 1), (.05, .97))], lambda i, k: "wood_dark" if i == 1 else "orange", W, level=0)
    b.shape(circle(.055, 16, 0, .02), "ink", front(-.052)); b.block((0, -.055, -.10), (.13, .02, .025), "ink", .006); b.block((0, -.045, .52), (.045, .035, .66), "wood_dark", .010); b.block((0, -.045, .90), (.075, .030, .16), "ink", .010)
    for k in range(4): b.tube([(-.015 + k * .01, -.068, -.10), (-.015 + k * .01, -.068, .84)], .0022, "steel", W, 3, level=0)
    _moved(b, v, Matrix.Translation((-.62, .10, .47)) @ RX(-14))
    for s in (1, -1): b.tube([(-.62, .34, .52), (-.62 + s * .16, .02, .03)], .014, "ink", W, 6, level=0); b.tube([(-.62 + s * .12, .10, .18), (-.62 + s * .12, -.05, .17), (-.62 + s * .12, -.06, .21)], .012, "ink", W, 5, level=0)
    b.tube([(-.62, .34, .52), (-.62, .46, .03)], .014, "ink", W, 6, level=0)
    b.block((.72, .16, .26), (.50, .30, .50), "charcoal", .04); b.block((.72, .005, .22), (.42, .02, .34), "tan", .008); b.block((.72, .005, .45), (.42, .02, .07), "gold", .008)
    for k in range(4): b.turned([(.016, 0), (.014, .025)], "ink", 9, (.58 + k * .09, -.005, .45), RX(90))
    b.tube([(.62, .16, .50), (.64, .16, .55), (.80, .16, .55), (.82, .16, .50)], .014, "ink", W, 6, level=0); b.text("LOUD", .07, "cream", front(-.0055, .72, .10), 1)
    b.turned([(.19, .60), (.21, .62), (.21, .67), (.18, .69)], "red", 20, (.05, .24, 0)); [b.tube([(.05 + .07 * math.cos(a), .24 + .07 * math.sin(a), .61), (.05 + .19 * math.cos(a), .24 + .19 * math.sin(a), .01)], .014, "wood_dark", W, 6, level=0) for a in (.7, 2.27, 3.84, 5.41)]
    b.turned([(.15, 0), (.15, .02), (.03, .04), (.013, .06), (.013, 1.30)], "ink", 14, (.10, -.16, 0)); b.tube([(.10, -.16, 1.29), (.10, -.06, 1.42)], .014, "ink", W, 6, level=0); b.ball((.10, -.03, 1.46), (.042, .042, .055), "steel", W, 10, 8, RX(-35))
    # the case, lying open in front
    v = len(b.verts); case = [(-.62, -.10), (.02, -.09), (.12, -.19), (.52, -.20), (.60, -.10), (.60, .10), (.52, .20), (.12, .19), (.02, .09), (-.62, .10)]
    b.rings([[(x * s, y * s, z) for x, y in case] for z, s in ((0, .98), (.02, 1), (.11, 1), (.11, .94), (.035, .92))], lambda i, k: "ink" if i < 3 else "red_dark", W, level=0)
    b.rings([[(x * s, .225 + .04 * q, .10 + (y + .2) * s * .98) for x, y in case] for q, s in ((0, .97), (.4, 1), (2, 1), (2.4, .97))], "ink", W, level=0); b.shape([(x * .9, y * .9) for x, y in case], "red_dark", front(.2235, 0, .30))
    for x, y, c in ((-.2, .02, "gold"), (.1, -.05, "brass"), (.25, .08, "gold"), (.36, -.08, "steel"), (.0, .04, "steel"), (.44, .05, "gold"), (-.42, -.02, "brass")): b.turned([(.030, .036), (.030, .046)], c, 12, (x, y, 0))
    b.block((.22, -.04, .045), (.15, .07, .008), "leaf", .003, RZ(24)); b.block((-.34, .02, .10), (.24, .012, .13), "cream", .004, RX(-12)); _moved(b, v, Matrix.Translation((.02, -.62, 0)) @ RZ(4))


def metro_kiosk(b):
    """Station kiosk, 3.2 x 1.7 m, 2.75 m tall. The front ledge is at 0.95 and runs from y = -0.85 to -0.30."""
    b.block((0, .06, .05), (3.10, 1.60, .10), "charcoal", .03); b.block((0, -.40, .49), (3.0, .56, .80), "teal", .03); b.block((0, -.55, .92), (3.2, .62, .06), "wood", .02)
    b.plain((0, .84, 1.24), (3.0, .06, 2.30), "teal")
    for s in (1, -1):
        b.plain((s * 1.47, .40, 1.24), (.06, .86, 2.30), "teal"); b.block((s * 1.47, -.62, 1.66), (.07, .07, 1.46), "cream", .02)
        for k in range(3): b.block((s * 1.53, .38, .62 + k * .52), (.05, .66, .40), ("mustard", "cream", "red")[(k + (s > 0)) % 3], .012); b.shape(circle(.11, 14), ("red", "navy", "cream")[(k + (s > 0)) % 3], side(s * 1.558, s, .38, .62 + k * .52))
    for k in range(5): b.block((-1.2 + k * .6, -.685, .49), (.50, .03, .60), ("cream", "wall")[k % 2], .010); b.block((-1.2 + k * .6, -.708, .42), (.34, .02, .40), ("red", "navy", "mustard", "leaf_dark", "maroon")[k], .006); b.text(("NEWS", "CRISP", "CHEF", "NAP", "CATS")[k], .10, "cream", front(-.720, -1.2 + k * .6, .53), 1)
    for z in (1.42, 1.84): b.block((0, .70, z), (2.86, .22, .04), "wood", .010)
    for j, z in enumerate((1.44, 1.86)):
        for k in range(13): b.turned([(.055, 0), (.06, .02), (.06, .17), (.04, .20)], ("red", "mustard", "leaf", "cream", "orange", "iris_blue")[(k * 5 + j * 2) % 6], 9, (-1.26 + k * .21, .70, z))
    b.block((0, .0, 2.40), (3.26, 1.76, .10), "cream", .03); n = 8
    for k in range(n): x = -1.6 + (k + .5) * 3.2 / n; b.rings([[(x + u * .195, y, z) for u in (-1, 1)] + [(x + u * .195, y - .012, z - .03) for u in (1, -1)] for y, z in ((-.84, 2.42), (-1.16, 2.24), (-1.18, 2.08))], "red" if k % 2 else "cream", W, level=0)
    b.block((0, -.55, 2.61), (2.6, .12, .34), "navy", .03); b.text("NIBBLES & NEWS", .25, "mustard", front(-.612, 0, 2.61), 1); b.block((0, .30, 2.335), (1.4, .16, .04), GLOW, .01)


def metro_map(b):
    """The map of the network, 3.2 x 1.6 m. It is no help. The back is y = 0."""
    b.block((0, -.03, 0), (3.2, .06, 1.60), "steel", .02); f = front(-.0615); _quad(b, -1.52, -.72, 1.52, .72, "white", f); _quad(b, -1.52, .50, 1.52, .72, "navy", f, .003); b.text("YOU ARE PROBABLY HERE", .17, "cream", lambda x, z: f(x, .61 + z, .006), 1)
    for k, (c, p) in enumerate((("red", [(-1.35, .05), (-.7, .05), (-.35, -.25), (.5, -.25), (.9, .12), (1.38, .12)]), ("leaf", [(-1.2, -.55), (-.8, -.15), (-.2, .32), (.6, .32), (1.3, -.40)]), ("mustard", [(-1.3, .36), (-.9, .36), (-.2, -.52), (1.1, -.52)]), ("iris_blue", [(.10, .42), (.10, -.08), (.42, -.42), (.42, -.64)]))):
        o = .003 + k * .003
        for (x0, z0), (x1, z1) in zip(p, p[1:]):
            d = Vector((x1 - x0, z1 - z0, 0)).normalized(); u, w = -d.y * .026, d.x * .026; b.shape([(x0 + u, z0 + w), (x0 - u, z0 - w), (x1 - u, z1 - w), (x1 + u, z1 + w)], c, raise_by(f, o))
        for i, (x, z) in enumerate(p): b.shape(circle(.045, 12, x, z), "ink", raise_by(f, .015)); b.shape(circle(.028, 10, x, z), "white", raise_by(f, .018))
        for (x0, z0), (x1, z1) in zip(p, p[1:]): b.shape(circle(.030, 10, (x0 + x1) / 2, (z0 + z1) / 2), "ink", raise_by(f, .015))
    b.shape(burst(.13, 10, .6), "red", lambda x, z, o=0.0: f(-.02 + x, -.25 + z, .021 + o)); b.shape(burst(.13, 10, .6), "orange", lambda x, z, o=0.0: f(1.0 + x, .26 + z, .021 + o))
    for x, z in ((-1.05, -.40), (.80, -.05), (-.55, .20)): b.text("SNACK", .06, "grey", lambda u, v, x=x, z=z: f(x + u, z + v, .004), 1)


# ------------------------------------------------------------------ the TV station
def news_chopper(b):
    """The news helicopter: 7.6 m long, nose at -Y, 2.9 m tall, rotor 7 m across."""
    n = 30; secs = [(-2.72, 1.12, .12, .10), (-2.60, 1.14, .42, .34), (-2.25, 1.22, .74, .62), (-1.65, 1.34, .94, .82), (-.8, 1.42, 1.02, .92), (.3, 1.44, 1.00, .92), (1.0, 1.50, .82, .78), (1.6, 1.62, .48, .50), (2.1, 1.72, .30, .32), (4.4, 1.98, .16, .16), (4.7, 2.02, .06, .06)]
    def paint(i, k):
        t = 360 * (k + 1) / n
        if i in (1, 2, 3) and 12 < t < 170: return "ink"
        return "white" if i > 7 else "mustard" if 186 < t < 200 or 344 < t < 358 else "navy" if 200 <= t <= 344 else "white" if i < 1 else "red"
    _hull(b, secs, paint, n, 2.3)
    for s in (1, -1):
        b.tube([(s * 1.02, -2.05, .34), (s * 1.02, -1.90, .14), (s * 1.02, -1.60, .055), (s * 1.02, 1.45, .055)], .055, "charcoal", W, 8, level=0)
        for y in (-1.0, .75): b.tube([(s * .55, y, .72), (s * .90, y, .42), (s * 1.02, y, .08)], .040, "steel", W, 8, level=0)
        g = lambda y, z, o=0.0, s=s: (s * (1.012 * (1 - max(0, abs(z - 1.42) / .92) ** 2.3) ** (1 / 2.3) + .012 + o), s * y, z)
        b.sheet([[(g(s * (-.62 + i * .24), 1.42 + j * .11), (s, 0, .2)) for i in range(5)] for j in range(5)], "ink", .003); b.sheet([[(g(s * (.46 + i * .10), 1.50 + j * .09), (s, 0, .2)) for i in range(4)] for j in range(5)], "ink", .003)
        b.tube([(s * 1.035, -.70, .85), (s * 1.055, -.70, 1.38)], .010, "charcoal", W, 5, level=0); b.block((s * 1.04, .22, 1.26), (.04, .18, .04), "steel", .012); b.block((s * .55, 3.55, 1.92), (.78, .34, .05), "red", .02); b.block((s * .95, 3.55, 2.00), (.04, .40, .44), "white", .015)
        b.text("NEWS 9", .32, "red", lambda x, z, s=s: (lambda y, w: (s * (w * (1 - min(.96, abs(z) / w) ** 2.3) ** (1 / 2.3) + .010), y, 1.72 + .113 * (y - 2.1) + z))(2.95 + s * x, .30 - .061 * (.85 + s * x)), 1)
    b.rings([[(t, y0 + (y - y0) * k, z) for y0 in (4.3,) for y, z in ((4.0, 2.02), (4.35, 2.05), (4.95, 2.95), (4.60, 3.0))] for t, k in ((-.045, .95), (-.03, 1), (.03, 1), (.045, .95))], "red", W, level=0); b.block((0, 4.30, 1.66), (.06, .30, .52), "red", .02)
    b.turned([(.08, .05), (.08, .14), (.03, .16)], "steel", 12, (0, 4.60, 2.42), AX); b.block((.17, 4.60, 2.42), (.02, .10, 1.20), "ink", .006, RX(25)); b.block((.185, 4.60, 2.42), (.02, .10, 1.20), "ink", .006, RX(115))
    b.block((0, .15, 2.36), (.84, 1.70, .34), "navy", .12); b.block((0, -.72, 2.34), (.50, .06, .16), "ink", .02); b.turned([(.12, 2.50), (.075, 2.58), (.06, 2.86), (.14, 2.88), (.16, 2.94), (.05, 3.0)], "steel", 16)
    for k in range(4): v = len(b.verts); b.block((1.80, 0, 0), (3.30, .20, .024), "ink", .008, RX(5)); b.block((3.38, 0, 0), (.24, .205, .030), "mustard", .008, RX(5)); b.block((.22, 0, 0), (.40, .09, .05), "steel", .015); _moved(b, v, Matrix.Translation((0, 0, 2.905)) @ RZ(28 + k * 90) @ RY(1.5))
    b.ball((0, -2.30, .52), (.20, .20, .20), "charcoal", W, 16, 10); b.turned([(.09, .10), (.10, .27), (.08, .27)], "ink", 14, (0, -2.30, .52), RX(90)); b.shape(circle(.078, 14), "glass", front(-2.568, 0, .52)); b.tube([(0, -2.24, .66), (0, -2.10, .84)], .05, "steel", W, 7, level=0)
    b.turned([(.12, 0), (.13, .05), (.10, .06)], "charcoal", 14, (0, -2.665, .98), RX(90)); b.shape(circle(.10, 14), GLOW, front(-2.727, 0, .98)); b.ball((0, .6, .50), (.06, .06, .05), "red", W, 9, 6)


def news_desk(b):
    """The curved news desk, 4.4 m wide. The top is at 0.80."""
    n = 16; ys = lambda x: -.68 + .11 * x * x; xs = [-2.15 + 4.3 * i / n for i in range(n + 1)]
    def slab(z0, z1, a, d, grow, color):
        out = [(x * grow, ys(x) + a) for x in xs] + [(x * (grow - .02), ys(x) + d) for x in xs[::-1]]; e = .014
        cy = sum(p[1] for p in out) / len(out); k = lambda s, z: [(x * s, cy + (y - cy) * s, z) for x, y in out]
        b.rings([k(.992, z0), k(1, z0 + e), k(1, z1 - e), k(.992, z1)], color, W, level=0)
    slab(0, .10, .10, .60, .95, "ink"); slab(.10, .74, .06, .52, .97, "navy"); slab(.74, .80, 0, .98, 1.0, "white")
    for z, c, h in ((.17, "red", .05), (.66, GLOW, .035)): b.sheet([[((x * .972, ys(x) + .048, z + j * h), (0, -1, 0)) for x in xs] for j in (0, 1)], c, .006)
    for s in (1, -1):
        b.block((s * 1.92, .14, .40), (.10, .84, .70), "navy", .03)
        for k in range(3): x = s * (.95 + k * .34); b.block((x, ys(x) + .040, .42), (.05, .05, .36), "mustard", .012)
    b.turned([(.27, 0), (.29, .03), (.29, .05), (.27, .07)], "red", 30, (0, -.56, .42), RX(90)); b.shape(circle(.245, 28), "cream", front(-.6335, 0, .42)); b.text("9", .46, "red", front(-.637, 0, .42), 2)
    for x in (-.62, .72): b.block((x, .16, .806), (.30, .21, .008), "cream", .003, RZ(8 if x < 0 else -6)); b.plain((x, .12, .812), (.20, .008, .002), "grey"); b.plain((x, .16, .812), (.20, .008, .002), "grey")
    b.tube([(0.05, .14, .80), (.05, .10, .98), (.05, .02, 1.06)], .008, "ink", W, 6, level=0); b.ball((.05, .0, 1.07), (.022, .035, .022), "ink", W, 8, 6)
    b.turned([(.036, .80), (.042, .81), (.042, .89), (.036, .89), (.034, .82)], "teal", 14, (1.62, .02, 0))


def weather_wall(b):
    """The weather map, 4.8 m wide and 3.0 m tall, standing on its own feet."""
    for s in (1, -1): b.block((s * 1.9, .22, .05), (.14, .90, .10), "charcoal", .03); b.block((s * 1.9, .12, 1.4), (.12, .12, 2.7), "charcoal", .03); b.tube([(s * 1.9, .60, .08), (s * 1.9, .18, 1.7)], .03, "charcoal", W, 7, level=0)
    b.block((0, 0, 1.66), (4.8, .14, 2.72), "ink", .05); f = front(-.0715, 0, 1.66); _quad(b, -2.30, -1.26, 2.30, 1.26, "iris_blue", f)
    land = [(-1.7, -.35), (-1.45, -.80), (-.95, -.72), (-.6, -1.02), (.05, -.90), (.45, -1.05), (1.0, -.70), (1.55, -.75), (1.8, -.25), (1.5, .10), (1.62, .48), (1.1, .66), (.75, 1.0), (.2, .82), (-.2, 1.02), (-.75, .70), (-1.2, .78), (-1.35, .30)]
    b.shape([(x * 1.05, z * 1.06) for x, z in land], "glass", raise_by(f, .003)); b.shape(land, "leaf", raise_by(f, .006))
    b.shape([(-.9, .1), (-.5, -.35), (.1, -.42), (.3, -.05), (-.1, .30), (-.6, .38)], "grass", raise_by(f, .009)); b.shape(circle(.16, 14, .95, -.35, .10), "iris_blue", raise_by(f, .009))
    def bit(x, z): return lambda u, v, o=0.0: f(x + u, z + v, .012 + o)
    def sun(x, z, r): b.shape(burst(r, 11, .74), "orange", bit(x, z)); b.shape(circle(r * .66, 22), "mustard", raise_by(bit(x, z), .004))
    def cloud(x, z, c, r=.17):
        for u, v, k in ((-1.0, 0, .85), (0, .35, 1.15), (1.05, .02, .8)): b.turned([(r * k, 0), (r * k, .03), (r * k * .85, .045)], c, 16, bit(x + u * r, z + v * r)(0, 0), RX(90))
        b.block(bit(x, z - r * .42)(0, 0, .02), (r * 3.1, .04, r * .9), c, .014)
    sun(-1.15, .35, .30); sun(1.25, .30, .25); cloud(-.15, .52, "white"); cloud(.55, -.42, "steel", .19); cloud(-.95, -.42, "white", .13)
    for k in range(4): b.block(bit(.25 + k * .19, -.74 - k % 2 * .07)(0, 0, .012), (.035, .02, .13), "iris_blue", .008, RY(18))
    b.shape([(.0, .14), (.10, .14), (.05, .02), (.12, .02), (-.04, -.20), (.01, -.04), (-.06, -.04)], "mustard", bit(1.18, -.52))
    for x, z, t in ((-1.15, -.10, "31"), (.35, .30, "18"), (1.45, -.12, "24"), (-.55, -.72, "PIE")): b.block(bit(x, z)(0, 0, .010), (.13 * len(t) + .10, .02, .24), "navy", .02); b.text(t, .20, "white", raise_by(bit(x, z), .022), 1)
    _quad(b, -2.30, 1.04, .30, 1.26, "red", f, .020); b.text("CRUMBS LIKELY LATER", .17, "cream", lambda x, z: f(-1.0 + x, 1.15 + z, .024), 1)


def quiz_podium(b, color="red", score="300", name="GRAN"):
    """A contestant's stand with a buzzer, 1.15 m wide and 1.2 m tall."""
    b.block((0, 0, .06), (1.10, .80, .12), "ink", .03)
    b.rings([[(x * w, y * d - .02, z) for x, y in ((-.5, -.34), (-.42, -.42), (.42, -.42), (.5, -.34), (.5, .34), (-.5, .34))] for z, w, d in ((.12, .82, .72), (.60, .86, .78), (1.02, 1.02, .98))], color, W, level=0)
    b.block((0, -.02, 1.06), (1.15, .92, .09), "white", .035); b.block((0, -.40, .74), (.72, .05, .34), "ink", .015, RX(12)); f = lambda x, z, o=0.0: tuple(Vector((0, -.40, .74)) + RX(12) @ Vector((x, -.027 - o, z))); b.text(score, .30, "mustard", f, 1)
    b.block((0, -.30, .36), (.60, .04, .16), "cream", .012); b.text(name, .13, "ink", front(-.3215, 0, .36), 1)
    b.turned([(.15, 1.10), (.16, 1.12), (.15, 1.15), (.12, 1.16)], "steel", 22, (0, -.16, 0)); b.turned([(.115, 1.15), (.115, 1.18), (.09, 1.215), (.02, 1.225)], "red" if color != "red" else "mustard", 22, (0, -.16, 0))
    for s in (1, -1):
        b.tube([(s * .40, .12, 1.10), (s * .40, .10, 1.24), (s * .34, .0, 1.33)], .010, "ink", W, 5, level=0) if s > 0 else None
        for k in range(5): b.ball((s * (.385 + k * .020), -.300 - k * .0205, .22 + k * .18), .024, GLOW, W, 9, 6)
    b.ball((.335, -.01, 1.34), (.028, .028, .036), "ink", W, 9, 6)


def quiz_wheel(b):
    """The wheel of snacks, 2.7 m across on a stand, 3.2 m tall."""
    for s in (1, -1): b.block((s * .78, .34, .07), (.16, 1.2, .14), "navy", .04); b.tube([(s * .78, .40, .12), (s * .12, .22, 1.80)], .07, "navy", W, 9, level=0)
    b.block((0, .34, .10), (1.6, .14, .10), "navy", .03); b.turned([(.12, -.10), (.12, .34)], "steel", 16, (0, .02, 1.80), AY); at = (0, 0, 1.80); n = 12
    ring(b, 1.30, .065, "gold", (0, -.08, 1.80), RX(90), 48, 8); b.turned([(1.28, .04), (1.28, .09)], "ink", 48, at, RX(90)); f = front(-.096, 0, 1.80)
    cs = ("red", "cream", "teal", "mustard"); words = ("PIE", "NAP", "CAKE", "NOPE", "TACO", "SOCK", "PIZZA", "ZERO", "JAM", "CHEESE", "SOUP", "ALL!")
    for k in range(n):
        a0, a1 = 2 * math.pi * k / n, 2 * math.pi * (k + 1) / n; mid = (a0 + a1) / 2; b.shape([(0, 0)] + [(1.255 * math.cos(a0 + (a1 - a0) * j / 4), 1.255 * math.sin(a0 + (a1 - a0) * j / 4)) for j in range(5)], cs[k % 4], f)
        b.text(words[k], .17, "ink" if cs[k % 4] in ("cream", "mustard") else "cream", lambda x, z, m=mid: f((.80 + x) * math.cos(m) - z * math.sin(m), (.80 + x) * math.sin(m) + z * math.cos(m), .004), 1)
        b.tube([(1.30 * math.cos(a0), -.13, 1.80 + 1.30 * math.sin(a0)), (1.30 * math.cos(a0), -.22, 1.80 + 1.30 * math.sin(a0))], .018, "steel", W, 6, level=0); b.ball((1.30 * math.cos(mid), -.155, 1.80 + 1.30 * math.sin(mid)), .032, GLOW, W, 8, 6)
    b.turned([(.20, .09), (.20, .14), (.12, .20), (.02, .21)], "gold", 22, at, RX(90)); b.rings([[(x, y, z) for x, z in ((-.10, 3.22), (.10, 3.22), (.02, 2.92), (-.02, 2.92))] for y in (-.26, -.20)], "red_dark", W, level=0); b.block((0, .02, 3.20), (.10, .54, .10), "navy", .03); b.block((0, .26, 2.50), (.12, .08, 1.45), "navy", .03)


def monitor_wall(b):
    """Twelve screens in a frame, 4.6 x 2.6 m. The show goes on in all of them."""
    b.block((0, .16, 1.30), (4.6, .22, 2.60), "charcoal", .04); b.block((0, .10, .22), (4.7, .50, .44), "ink", .04)
    for k in range(16): b.ball((-2.1 + k * .28, -.153, .30), .018, ("leaf", "red", "mustard", "leaf")[k * 7 % 4], W, 7, 5)
    for k in range(12):
        x, z = -1.68 + k % 4 * 1.12, .80 + k // 4 * .70; b.block((x, .035, z), (1.06, .07, .64), "ink", .02); f = front(-.0015, x, z); q = lambda x0, z0, x1, z1, c, o: _quad(b, x0, z0, x1, z1, c, f, o); w, h = .47, .26
        c = ("iris_blue", "navy", "red_dark", "teal", "mustard", "charcoal")[(k * 5 + k // 4) % 6]; q(-w, -h, w, h, c, 0)
        if k % 6 == 0:        # a newsreader
            b.shape([(-.20, -h), (.20, -h), (.15, -.06), (-.15, -.06)], "navy_dark", raise_by(f, .003)); b.shape(circle(.10, 16, 0, .05, .12), "skin2", raise_by(f, .006)); b.shape([(-.11, .08), (.11, .08), (.08, .19), (-.08, .19)], "hair_dark", raise_by(f, .009)); q(-w, -h, w, -h + .08, "red", .012)
        elif k % 6 == 1: b.shape(burst(.18, 11, .7), "mustard", raise_by(f, .003)); b.shape(circle(.11, 16), "orange", raise_by(f, .006))
        elif k % 6 == 2: [q(-w + .02 + j * .15, -h, -w + .13 + j * .15, -h + .10 + .32 * noise(j, k), "cream" if j % 2 else "mustard", .003) for j in range(6)]
        elif k % 6 == 3: b.shape(circle(.20, 22), "tan", raise_by(f, .003)); b.shape(circle(.17, 22), "lip1", raise_by(f, .006)); b.shape(circle(.06, 14), c, raise_by(f, .009))
        elif k % 6 == 4: [q(-w + j * .94 / 7, -h, -w + (j + 1) * .94 / 7, h, ("white", "mustard", "teal", "leaf", "maroon", "red", "navy")[j], .003) for j in range(7)]; b.text("OOPS", .17, "ink", raise_by(f, .008), 1)
        else: b.text("LIVE", .24, "cream", lambda u, v, f=f: f(u + .06, v, .003), 1); b.shape(circle(.05, 12, -.34, 0), "red", raise_by(f, .003))


def news_van(b):
    """The outside broadcast van with its dish up, 5 m long and 4 m tall. Nose at -Y."""
    van(b, False, "shirt_blue", "CHANNEL 9 NEWS"); b.block((0, .9, 2.36), (1.5, 2.6, .10), "steel", .03); b.turned([(.22, 2.40), (.20, 2.52), (.07, 2.58), (.07, 3.05)], "steel", 16, (0, 1.3, 0)); b.ball((0, 1.3, 3.08), .11, "charcoal", W, 12, 8)
    m = RX(52); at = Vector((0, 1.3, 3.08)); b.rings([[at + m @ Vector((r * math.cos(t), r * math.sin(t), z)) for t in [2 * math.pi * k / 30 for k in range(30)]] for r, z in ((.08, .06), (.40, .12), (.74, .28), (.90, .42), (.92, .43), (.88, .43), (.72, .31), (.40, .16), (.03, .12))], lambda i, k: "white" if i > 3 else "steel", W, level=0)
    for k in range(3): a = 2 * math.pi * k / 3 + .5; b.tube([at + m @ Vector((.84 * math.cos(a), .84 * math.sin(a), .42)), at + m @ Vector((0, 0, .92))], .012, "steel", W, 5, level=0)
    b.turned([(.05, .86), (.09, .90), (.09, 1.02), (.04, 1.05)], "red", 14, at, m); b.tube([(.6, 2.0, 2.4), (.6, 2.0, 4.1)], .014, "ink", W, 5, level=0); b.ball((.6, 2.0, 4.12), .04, "red", W, 8, 6)


def big_nine(b):
    """The channel's 9, 3.6 m tall, on a plinth. Its bulbs are lit."""
    b.block((0, 0, .15), (2.4, 1.2, .30), "charcoal", .05); b.block((0, 0, .36), (2.1, .95, .14), "gold", .04)
    c, R, t = (0, 2.70), .72, .30; path = [(c[0] + R * math.cos(math.radians(a)), c[1] + R * math.sin(math.radians(a))) for a in range(-20, 341, 15)]; tail = [(.72, 2.70), (.70, 2.20), (.60, 1.72), (.38, 1.22), (.04, .80), (-.42, .56)]
    def bar(p, closed):
        rs = []
        for i, (x, z) in enumerate(p):
            q0, q1 = (p[(i - 1) % len(p)], p[(i + 1) % len(p)]) if closed else (p[max(0, i - 1)], p[min(len(p) - 1, i + 1)]); d = Vector((q1[0] - q0[0], 0, q1[1] - q0[1])).normalized(); u = Vector((-d.z, 0, d.x)); o = Vector((x, 0, z))
            rs.append([o + u * a * t + Vector((0, y, 0)) for a, y in ((-1, -.20), (-.86, -.28), (.86, -.28), (1, -.20), (1, .20), (.86, .28), (-.86, .28), (-1, .20))])
        b.rings(rs + ([rs[0]] if closed else []), lambda i, k: "red" if k in (1, 5) else "red_dark", W, (not closed, not closed), level=0)
    bar([(R * math.cos(2 * math.pi * k / 28), c[1] + R * math.sin(2 * math.pi * k / 28)) for k in range(28)], True); bar(tail, False)
    for k in range(16): a = 2 * math.pi * k / 16; [b.ball((R * math.cos(a), s * .285, c[1] + R * math.sin(a)), .060, GLOW, W, 9, 6) for s in (-1, 1)]
    for x, z in ((.665, 1.98), (.52, 1.50), (.24, 1.02), (-.18, .69)): [b.ball((x, s * .285, z), .060, GLOW, W, 9, 6) for s in (-1, 1)]


def sign_channel9(b):
    shop_sign(b, "CHANNEL 9 STUDIOS", "navy", "mustard", 8.0)


for _n, _f in (("ambulance", ambulance), ("hosp_bed", hosp_bed), ("hosp_curtain", hosp_curtain), ("wheelchair", wheelchair), ("hosp_xray", hosp_xray), ("giant_jelly", giant_jelly), ("sign_hospital", sign_hospital),
               ("metro_train", metro_train), ("metro_gate", metro_gate), ("metro_tickets", metro_tickets), ("metro_sign", metro_sign), ("metro_busker", metro_busker), ("metro_kiosk", metro_kiosk), ("metro_map", metro_map),
               ("news_chopper", news_chopper), ("news_desk", news_desk), ("weather_wall", weather_wall), ("quiz_wheel", quiz_wheel), ("monitor_wall", monitor_wall), ("news_van", news_van), ("big_nine", big_nine), ("sign_channel9", sign_channel9)):
    PROPS[_n] = (_f, ())
for _n, _a in (("quiz_podium_red", ("red", "300", "GRAN")), ("quiz_podium_teal", ("teal", "-50", "BOB")), ("quiz_podium_mustard", ("mustard", "9000", "DOG"))):
    PROPS[_n] = (lambda b, a=_a: quiz_podium(b, *a), ())
