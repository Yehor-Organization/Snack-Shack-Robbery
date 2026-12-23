"""Models for the apartment and the ten later locations. Loaded by props.py after places.py. Metres; the front faces -Y."""


def legs(b, x, y, h, r=.03, color="wood_dark"):
    for sx in (1, -1):
        for sy in (1, -1):
            b.turned([(r * .7, 0), (r, h)], color, 10, (sx * x, sy * y, 0))


def ring(b, r, thick, color, at, rot=None, n=28, sides=10, squash=1.0):
    m = rot or Matrix()
    b.rings([[Vector(at) + m @ Vector(((r + thick * math.cos(t)) * math.cos(a), (r + thick * math.cos(t)) * math.sin(a), thick * squash * math.sin(t))) for t in [2 * math.pi * k / sides for k in range(sides)]] for a in [2 * math.pi * i / n for i in range(n + 1)]], color, W, level=0)


# ------------------------------------------------------------------ loot
def marshmallows(b, light=False):
    b.rings([[(a * math.copysign(abs(math.cos(t)) ** .6, math.cos(t)), d * math.sin(t), z) for t in [2 * math.pi * i / 16 for i in range(16)]] for a, d, z in ((.10, .02, 0), (.115, .055, .04), (.115, .06, .15), (.10, .04, .22), (.10, .006, .25), (.105, .005, .28))], lambda i, _: "iris_blue" if i > 2 else "white", W, level=0)
    f = front(-.0615, 0, .10); b.shape(burst(.07, 12, .85), "red", f); b.text("PUFFS", .042, "white", raise_by(f, .002), 1)


def icecream(b, light=False):
    n = 10 if light else 20
    b.turned([(.006, 0), (.045, .15), (.050, .152), (.050, .165)], "tan", n)
    for i, (z, r, c) in enumerate(((.185, .058, "maroon"), (.250, .050, "cream"), (.305, .040, "red"))):
        blob(b, (0, 0, z), r, c, i * 5, .06, n, 8, .95)
    b.ball((0, 0, .350), .016, "red_dark", W, 8, 6)


def burger(b, light=False):
    n = 14 if light else 28
    for prof, c in (([(.060, 0), (.078, .010), (.080, .030), (.070, .034)], "tan"), ([(.080, .034), (.086, .042), (.082, .058)], "brown"), ([(.092, .056), (.096, .060), (.090, .064)], "leaf"), ([(.078, .064), (.084, .070), (.078, .078)], "red"), ([(.082, .078), (.086, .090), (.072, .125), (.040, .145), (.004, .150)], "tan")):
        b.turned(prof, c, n)
    b.block((0, 0, .061), (.155, .155, .006), "mustard", .002, Matrix.Rotation(.6, 4, "Z"))
    for i in range(18):
        a, r = i * 2.4, .062 * math.sqrt(i / 18)
        b.ball((r * math.cos(a), r * math.sin(a), .151 - r * r * 4.6), .0045, "cream", W, 5, 4)


def popcorn(b, light=False):
    n = 14
    b.rings([[(s * x, s * y, z) for x, y in ((1, -1), (1, 1), (-1, 1), (-1, -1))] for s, z in ((.062, 0), (.092, .22))], "white", W, level=0)
    for i in range(3):
        for g in (front, back):
            f = g(-.0775 if g is front else .0775, 0, .11)
            b.shape([(-.052 + i * .042 - .006, -.108), (-.052 + i * .042 + .010, -.108), (-.060 + i * .050 + .018, .108), (-.060 + i * .050 - .008, .108)], "red", lambda x, z, o=0, g=g: (x if g is front else -x, (-1 if g is front else 1) * (.062 + (z + .11) * .137 + .0012 + o), .11 + z))
    for i in range(10 if light else 34):
        a, r = i * 2.4, .078 * math.sqrt(i / 34)
        blob(b, (r * math.cos(a), r * math.sin(a), .232 + .035 * (1 - r / .08) + .008 * noise(i)), .021, "cream" if i % 3 else "mustard", i, .3, 6, 4)


def laptop(b, light=False):
    b.block((0, 0, .010), (.34, .24, .018), "steel", .006); m = Matrix.Rotation(math.radians(-14), 4, "X")
    b.block((0, .135, .125), (.34, .012, .23), "charcoal", .006, m)
    f = lambda x, z, o=0: tuple(Vector((0, .135, .125)) + m @ Vector((x, -.0065 - o, z)))
    b.shape([(-.155, -.098), (.155, -.098), (.155, .100), (-.155, .100)], "teal", f); b.text("SNACK OS", .038, "cream", raise_by(f, .001), 1)
    for j in range(4):
        for i in range(10):
            b.plain((-.135 + i * .030, -.055 + j * .030, .0205), (.024, .023, .003), "charcoal")
    b.plain((0, -.090, .0195), (.09, .045, .002), "grey")


def golden_donut(b, light=False):
    ring(b, .115, .062, "brass", (0, 0, .175), Matrix.Rotation(math.radians(90), 4, "X"), 40, 16)
    ring(b, .115, .064, "gold", (0, -.014, .175), Matrix.Rotation(math.radians(90), 4, "X"), 40, 16, .86)
    for i in range(20):
        a, r = i * 2.4, .115 + .035 * math.sin(i * 1.9)
        b.block((r * math.cos(a), -.066 + abs(r - .115) * .5, .175 + r * math.sin(a)), (.020, .010, .007), ("red", "cream", "teal", "white")[i % 4], .003, Matrix.Rotation(a * 1.7, 4, "Y"))
    b.block((0, 0, .012), (.20, .14, .024), "ink", .006)


def cake(b, light=False):
    n = 18 if light else 36
    b.turned([(.17, 0), (.18, .008), (.165, .014)], "steel", n)
    for r, z, h, c in ((.145, .014, .10, "cream"), (.095, .114, .085, "red"), (.055, .199, .065, "cream")):
        b.turned([(r, z), (r + .003, z + .01), (r + .003, z + h - .015), (r - .01, z + h), (.002, z + h)], c, n)
        for i in range(int(r * 110)):
            a = 2 * math.pi * i / int(r * 110)
            b.ball((r * math.cos(a), r * math.sin(a), z + .012), .012, "white", W, 7, 5)
    b.ball((0, 0, .275), .020, "red_dark", W, 10, 7)


def candy(b, light=False):
    n = 12 if light else 26
    b.turned([(.065, 0), (.075, .008), (.078, .10), (.070, .16), (.052, .175)], "glass", n); b.turned([(.058, .175), (.062, .178), (.062, .205), (.055, .210)], "red", n)
    for i in range(12 if light else 40):
        a, z = i * 2.4, .018 + .135 * (i / 40)
        b.ball((.070 * math.cos(a), .070 * math.sin(a), z), .015, ("red", "mustard", "leaf", "orange", "iris_blue")[i % 5], W, 7, 5)
    f = front(-.0815, 0, .09); b.shape(circle(.034, 18), "cream", f); b.text("YUM", .028, "red_dark", raise_by(f, .002), 1)


def cheese(b, light=False):
    prof = [(0, 0), (.20 * math.cos(-.4), .20 * math.sin(-.4)), (.20, 0), (.20 * math.cos(.4), .20 * math.sin(.4))]
    b.rings([[(x - .1, y, z) for x, y in prof] for z in (0, .004, .12, .125)], lambda i, _: "orange" if i in (0, 2) else "mustard", W, level=0)
    for x, z, r in ((.03, .07, .017), (-.02, .045, .011), (.06, .035, .010), (.065, .092, .009)):
        y = -(x + .1) * math.tan(.4) - .001
        b.shape(circle(r, 12), "brass", lambda u, v, o=0, x=x, y=y, z=z: (x + u * math.cos(.4), y - u * math.sin(.4) - o, z + v))


# ------------------------------------------------------------------ the apartment
def sofa(b):
    b.block((0, .05, .24), (2.10, .90, .26), "maroon", .06); legs(b, .92, .34, .12)
    b.block((0, .42, .62), (2.10, .26, .72), "maroon", .10, Matrix.Rotation(math.radians(-8), 4, "X"))
    for s in (1, -1):
        b.block((s * .98, 0, .42), (.24, .96, .52), "maroon", .10); b.block((s * .43, -.05, .45), (.84, .76, .20), "red_dark", .07); b.block((s * .43, .28, .72), (.82, .20, .48), "red_dark", .08, Matrix.Rotation(math.radians(-12), 4, "X"))
    b.block((.66, .08, .70), (.40, .14, .38), "mustard", .06, Matrix.Rotation(math.radians(-22), 4, "X") @ Matrix.Rotation(.3, 4, "Y"))
    b.block((-.98, -.02, .69), (.27, .62, .018), "teal", .006); b.block((-1.105, -.02, .52), (.018, .62, .34), "teal", .006)


def bed(b):
    b.block((0, 0, .22), (1.50, 2.10, .22), "wood", .03); b.block((0, 1.05, .62), (1.56, .08, .95), "wood_dark", .03); legs(b, .66, .95, .12, .04)
    b.block((0, 0, .42), (1.42, 2.0, .24), "white", .07); b.block((0, -.25, .53), (1.54, 1.52, .12), "navy", .055)
    b.block((0, .46, .585), (1.54, .24, .06), "shirt_blue", .028)
    for s in (1, -1):
        b.block((s * .35, .78, .60), (.60, .36, .14), "cream", .065, Matrix.Rotation(math.radians(8 * s), 4, "Z"))
    for i in range(5):
        b.tube([(-.6 + i * .3, -.98, .592), (-.5 + i * .27, -.3, .596), (-.62 + i * .31, .3, .592)], .012, "navy_dark", W, 5, level=0)


def tv(b):
    b.block((0, 0, .25), (1.70, .44, .36), "wood", .02); legs(b, .75, .16, .09)
    for x in (-.42, .42):
        b.block((x, -.222, .25), (.78, .02, .29), "wood_dark", .010); b.ball((x * .25, -.24, .25), .016, "gold", W, 8, 6)
    b.block((0, .02, .455), (.36, .20, .03), "ink", .01); b.block((0, .04, .50), (.08, .05, .10), "ink", .01)
    b.block((0, .02, .86), (1.25, .07, .72), "ink", .02)
    b.block((-.62, -.02, .50), (.32, .20, .09), "charcoal", .02); b.tube([(-.62, -.12, .49), (-.5, -.35, .30), (-.3, -.55, .012), (.1, -.75, .012)], .006, "ink", W, 5, level=0)


def cork_board(b):
    """2.6 x 1.5 m, centred; the wall is y = 0."""
    b.block((0, -.02, 0), (2.50, .03, 1.40), "tan", .004)
    for s in (1, -1):
        b.block((s * 1.27, -.03, 0), (.08, .07, 1.56), "wood_dark", .015); b.block((0, -.03, s * .74), (2.60, .07, .08), "wood_dark", .015)
    for i in range(60):
        b.shape(circle(.006 + .008 * noise(i), 6, noise(i, 1) * 2.4 - 1.2, noise(i, 2) * 1.3 - .65), "card_dark", front(-.0360, 0, 0))


def desk_home(b):
    b.block((0, 0, .73), (1.50, .70, .05), "wood", .015); legs(b, .68, .28, .71, .032)
    b.block((.48, .02, .58), (.42, .60, .24), "wood_dark", .02); b.block((.48, -.285, .58), (.36, .02, .18), "wood", .01); b.ball((.48, -.31, .58), .016, "gold", W, 8, 6)
    v0 = len(b.verts); laptop(b); b.verts[v0:] = [(x * 1.15 - .12, y * 1.15 - .02, z * 1.15 + .755) for x, y, z in b.verts[v0:]]
    b.turned([(.06, .755), (.065, .77), (.010, .775), (.010, 1.05)], "mustard", 16, (-.60, .20, 0)); b.turned([(.11, 1.03), (.05, 1.16), (.03, 1.17)], "mustard", 18, (-.56, .15, 0))
    b.turned([(.032, .755), (.036, .85), (.030, .85)], "red", 14, (.32, .05, 0)); b.block((.55, .10, .765), (.22, .30, .02), "cream", .004, Matrix.Rotation(.2, 4, "Z")); b.block((.56, .09, .785), (.20, .28, .02), "teal", .004, Matrix.Rotation(-.1, 4, "Z"))


def chair(b, color="teal"):
    b.block((0, 0, .46), (.44, .44, .06), color, .025); legs(b, .18, .18, .44, .022)
    for s in (1, -1):
        b.tube([(s * .19, .20, .44), (s * .19, .25, .92)], .018, "wood_dark", W, 8, level=0)
    b.block((0, .245, .80), (.42, .035, .24), color, .016, Matrix.Rotation(math.radians(-6), 4, "X"))


def wardrobe(b):
    b.block((0, .02, 1.05), (1.30, .56, 2.02), "teal", .02); b.block((0, 0, 2.09), (1.38, .64, .08), "wood_dark", .02); b.block((0, 0, .05), (1.34, .60, .10), "wood_dark", .02)
    b.block((-.32, -.27, 1.06), (.60, .035, 1.86), "teal", .012); b.block((-.32, -.29, 1.42), (.46, .02, .96), "cream", .01); b.block((-.32, -.29, .46), (.46, .02, .50), "cream", .01); b.ball((-.06, -.31, 1.05), .022, "gold", W, 10, 7)
    m = Matrix.Translation((.64, -.27, 1.06)) @ Matrix.Rotation(math.radians(62), 4, "Z")
    b.block((.64 - .14, -.27 - .26, 1.06), (.60, .035, 1.86), "teal", .012, Matrix.Rotation(math.radians(62), 4, "Z"))
    b.plain((.32, -.262, 1.06), (.60, .010, 1.86), "ink"); b.tube([(.03, -.29, 1.80), (.61, -.29, 1.80)], .012, "steel", W, 6, level=0)
    for i, c in enumerate(("red", "navy", "charcoal", "mustard", "olive")):
        x = .10 + i * .105
        b.rings([[(x + dx * .034, -.275 + dy * w, z) for dx, dy in ((1, -1), (1, 1), (-1, 1), (-1, -1))] for z, w in ((.80 + .1 * noise(i), .10), (1.55, .09), (1.72, .05), (1.77, .015))], c, W, level=0)


def kitchen(b):
    """3 m run of units with sink and stove, and cupboards above."""
    b.block((0, .04, .46), (3.0, .58, .80), "cream", .015); b.block((0, 0, .89), (3.04, .66, .06), "wood", .012); b.plain((0, .02, .04), (2.9, .5, .08), "ink"); b.block((0, .31, 1.16), (3.0, .03, .50), "white", .006)
    for i in range(5):
        x = -1.2 + i * .6
        if i != 3:
            b.block((x, -.255, .46), (.56, .025, .72), "teal", .012); b.tube([(x - .12, -.29, .74), (x + .12, -.29, .74)], .009, "steel", W, 6, level=0)
        b.block((x, .16, 1.86), (.58, .34, .70), "teal", .015) if i != 3 else b.block((x, .14, 1.70), (.60, .40, .22), "steel", .02)
        b.ball((x + .2, -.02, 1.58), .014, "steel", W, 8, 6)
    b.block((.6, -.26, .44), (.58, .03, .76), "white", .015); b.block((.6, -.28, .40), (.44, .015, .36), "ink", .01); b.tube([(.40, -.31, .66), (.80, -.31, .66)], .012, "steel", W, 6, level=0)
    for x in (.46, .74):
        for y in (-.12, .14):
            b.turned([(.085, .921), (.085, .930), (.060, .932)], "ink", 18, (x, y, 0))
    for i in range(4):
        b.turned([(.020, 0), (.018, .025)], "red", 12, (.42 + i * .12, -.275, .795), AY @ Matrix.Rotation(math.pi, 4, "X"))
    b.block((-.6, -.02, .925), (.58, .42, .012), "steel", .004); b.block((-.6, -.02, .930), (.48, .32, .012), "grey", .004); b.tube([(-.6, .22, .92), (-.6, .22, 1.16), (-.6, .15, 1.24), (-.6, .04, 1.18)], .014, "steel", W, 8, level=0)
    b.turned([(.11, .935), (.12, .99), (.12, 1.05), (.115, 1.05)], "red", 22, (.46, .14, 0)); b.tube([(.46, .02, 1.02), (.46, -.18, 1.03)], .013, "ink", W, 7, level=0)
    for i in range(3):
        b.turned([(.055, .92), (.055, 1.02 + i * .03), (.04, 1.03 + i * .03)], ("mustard", "red", "leaf")[i], 16, (-1.32 + i * .13, .18, 0))
    b.block((1.24, .05, 1.03), (.34, .26, .20), "steel", .04); b.block((1.24, .05, 1.135), (.22, .03, .012), "ink", .003); b.block((1.18, .02, 1.16), (.10, .02, .06), "tan", .008)


def fridge_home(b):
    b.block((0, 0, .92), (.76, .70, 1.80), "mustard", .06); b.plain((0, -.352, 1.24), (.72, .006, .012), "ink")
    for z, h in ((1.02, .34), (1.42, .22)):
        b.tube([(-.30, -.36, z - h / 2), (-.30, -.40, z - h / 2 + .02), (-.30, -.40, z + h / 2 - .02), (-.30, -.36, z + h / 2)], .013, "steel", W, 7, level=0)
    f = front(-.353, 0, 0)
    b.shape([(.0, .70), (.24, .72), (.22, 1.04), (-.02, 1.02)], "white", f); b.text("BUY MILK", .045, "red", lambda x, z, o=0: f(.11 + x, .92 + z, .003), 1); b.text("(LOL)", .045, "ink", lambda x, z, o=0: f(.11 + x, .83 + z, .003), 1)
    for i, c in enumerate(("red", "teal", "leaf", "orange")):
        b.shape(burst(.030, 6, .6), c, front(-.355, -.12 + i * .11, 1.36 + .06 * (i % 2)))
    b.block((.12, .02, 1.88), (.44, .34, .13), "card", .01); b.text("PIZZA", .07, "red_dark", front(-.152, .12, 1.88), 1)


def rug(b):
    b.turned([(1.35, 0), (1.37, .012), (1.33, .018)], "red_dark", 48)
    for r, c, z in ((1.18, "cream", .0190), (1.05, "teal", .0200), (.66, "mustard", .0210), (.50, "red_dark", .0220)):
        b.shape(circle(r, 48), c, top(z))


def coffee_table(b):
    b.block((0, 0, .40), (1.10, .60, .05), "wood", .02); legs(b, .46, .22, .38, .028); b.block((0, 0, .16), (.92, .44, .025), "wood_dark", .01)
    b.block((-.22, .02, .44), (.42, .42, .035), "card", .006, Matrix.Rotation(.25, 4, "Z")); b.block((-.17, .235, .60), (.42, .02, .36), "card", .006, Matrix.Rotation(.25, 4, "Z") @ Matrix.Rotation(math.radians(-14), 4, "X"))
    b.turned([(.17, .458), (.165, .470), (.15, .466)], "tan", 24, (-.22, .02, 0)); b.shape(circle(.150, 24, -.22, .02), "mustard", top(.4675))
    for i in range(7):
        b.shape(circle(.022, 10, -.22 + .10 * math.cos(i * 2.4), .02 + .09 * math.sin(i * 1.7)), "red", top(.4685))
    b.turned([(.033, .425), (.036, .44), (.036, .53), (.030, .545)], "red", 16, (.24, .12, 0)); b.turned([(.033, .0), (.036, .015), (.036, .105), (.030, .12)], "teal", 16, (.38, -.10, .462), AY)
    b.block((.16, -.16, .435), (.15, .05, .022), "ink", .008, Matrix.Rotation(.5, 4, "Z"))


def arcade(b):
    extrude(b, [(-.36, 0), (.36, 0), (.36, 1.80), (-.20, 1.80), (-.26, 1.55), (.02, 1.45), (-.06, 1.02), (-.42, .92), (-.42, .82), (-.30, .74)], -.34, .34, "navy", .015)
    for s in (1, -1):
        extrude(b, [(-.40, 0), (.38, 0), (.38, 1.84), (-.24, 1.84), (-.30, 1.52), (-.10, 1.42), (-.16, 1.05), (-.47, .94), (-.47, .80), (-.34, .72)], s * .35 - .02, s * .35 + .02, "red", .010)
        b.shape(burst(.16, 12, .7), "mustard", side(s * .3715, s, 0, 1.2) if s > 0 else side(s * .3715, s, 0, 1.2))
    b.text("SNACK ATTACK", .105, "mustard", lambda x, z, o=0: (x, -.236 - z * -.22 - o - .012, 1.675 + z), 1)
    sl = lambda x, z, o=0: (x, -.028 + z * .186 - .012 - o, 1.235 + z)
    b.shape([(-.28, -.19), (.28, -.19), (.28, .19), (-.28, .19)], "ink", sl); b.shape([(-.24, -.165), (.24, -.165), (.24, .165), (-.24, .165)], "leaf_dark", raise_by(sl, .002))
    for i in range(7):
        b.shape(circle(.018, 8, -.18 + i * .06, .10 - .20 * noise(i)), ("mustard", "red", "cream")[i % 3], raise_by(sl, .004))
    b.tube([(-.14, -.26, .97), (-.14, -.28, 1.06)], .010, "steel", W, 7, level=0); b.ball((-.14, -.282, 1.075), .026, "red", W, 12, 8)
    for i in range(3):
        b.turned([(.022, 0), (.018, .016)], ("mustard", "leaf", "orange")[i], 14, (.06 + i * .075, -.27 + .02 * (i % 2), .967))
    b.block((0, -.335, .45), (.30, .02, .34), "ink", .01); b.plain((-.05, -.348, .50), (.014, .006, .06), "gold"); b.plain((.05, -.348, .50), (.014, .006, .06), "gold")


def cat(b):
    """Asleep-ish loaf cat, facing -Y."""
    b.rings([[(r * 1.0 * math.cos(t), y, max(.004, z + r * 1.05 * math.sin(t))) for t in [2 * math.pi * i / 18 for i in range(18)]][::-1] for y, z, r in ((-.17, .10, .05), (-.14, .115, .098), (-.04, .125, .122), (.08, .125, .130), (.16, .11, .105), (.20, .10, .045))], "orange", W, level=0)
    b.ball((0, -.19, .225), (.074, .066, .064), "orange", W, 18, 12); b.ball((0, -.243, .205), (.034, .022, .022), "cream", W, 12, 8); b.ball((0, -.263, .214), .0075, "lip1", W, 7, 5)
    for s in (1, -1):
        b.rings([[(s * (.045 + dx), -.185 + dy, .270) for dx, dy in ((.024, 0), (0, .016), (-.024, 0), (0, -.016))][::s], [(s * (.052 + dx * .1), -.183 + dy * .1, .325) for dx, dy in ((.024, 0), (0, .016), (-.024, 0), (0, -.016))][::s]], "orange", W, level=0)
        b.ball((s * .030, -.247, .235), (.011, .006, .012), "iris_green", W, 9, 6); b.ball((s * .030, -.2525, .235), (.0035, .003, .010), "ink", W, 6, 4); b.ball((s * .055, -.18, .022), (.030, .055, .022), "cream", W, 10, 7)
        for k in (-1, 0, 1):
            b.tube([(s * .03, -.255, .206 + k * .004), (s * .11, -.25, .206 + k * .016)], .0011, "white", W, 3, level=0)
    b.tube([(.03, .19, .06), (.13, .17, .04), (.17, .04, .035), (.14, -.08, .035), (.09, -.13, .035)], .026, "orange", W, 9, level=0); b.ball((.088, -.135, .035), .025, "cream", W, 9, 7)
    for i in range(5):
        y = -.09 + i * .045
        b.tube([(.1235 * math.cos(a), y, .125 + .1300 * math.sin(a)) for a in (.5, .8, 1.15, 1.57, 1.99, 2.34, 2.64)], .008, "brown", W, 5, level=0)


def lamp_floor(b):
    b.turned([(.15, 0), (.16, .015), (.02, .03), (.014, .05), (.014, 1.45)], "ink", 20); b.turned([(.24, 1.36), (.15, 1.70), (.145, 1.70), (.232, 1.36)], "mustard", 26); b.ball((0, 0, 1.50), .06, GLOW, W, 12, 8)


def bookshelf(b):
    """Open trophy shelf, 1.6 m wide, 2 m tall. Boards at 0.10, 0.56, 1.02, 1.48."""
    b.block((0, .15, 1.0), (1.60, .03, 2.0), "wood_dark", .006)
    for s in (1, -1):
        b.block((s * .79, 0, 1.0), (.04, .34, 2.0), "wood", .010)
    for z in (.08, .54, 1.00, 1.46, 1.98):
        b.block((0, 0, z), (1.56, .33, .04), "wood", .008)
    b.shape([(-.42, -.06), (.42, -.06), (.42, .06), (-.42, .06)], "mustard", front(-.168, 0, 1.98)); b.text("HALL OF SNACKS", .085, "ink", front(-.170, 0, 1.98), 1)


def moving_boxes(b):
    for x, y, z, s, t in ((0, 0, 0, .5, .1), (.52, .06, 0, .42, -.2), (.06, .02, .5, .38, .4)):
        m = Matrix.Rotation(t, 4, "Z"); b.block((x, y, z + s / 2), (s, s, s), "card", .008, m); b.block((x, y, z + s + .001), (s * .16, s, .004), "cream", .001, m)


# ------------------------------------------------------------------ campsite and beach
def tent_camp(b, c="orange", c2="red_dark"):
    for s in (1, -1):
        b.rings([[(s * 1.15, y, .02), (s * .62, y, .95), (0, y * .96, 1.45), (0, y * .96, 1.41), (s * .58, y, .91), (s * 1.10, y, .02)][::s] for y in (-1.25, -.4, .4, 1.25)], c, W, level=0)
    b.shape([(-1.10, .02), (1.10, .02), (.60, .93), (0, 1.41), (-.60, .93)], c2, back(1.22, 0, 0)); b.shape([(-1.10, .02), (-.35, .02), (-.05, 1.35), (-.60, .93)], c, front(-1.22)); b.shape([(.35, .02), (1.10, .02), (.60, .93), (.05, 1.35)], c, front(-1.22))
    b.shape([(-.36, .02), (.36, .02), (0, 1.40)], "ink", front(-1.18)); b.block((0, 0, .03), (2.2, 2.4, .04), "navy", .01); b.block((.45, -.1, .10), (.62, 1.8, .12), "teal", .05)
    for s in (1, -1):
        for y in (-1.25, 1.25):
            b.tube([(s * .65, y, .95), (s * 1.75, y * 1.35, .02)], .006, "cream", W, 4, level=0)


def campfire(b):
    for i in range(11):
        a = 2 * math.pi * i / 11; blob(b, (.46 * math.cos(a), .46 * math.sin(a), .07), .12, "grey" if i % 2 else "steel", i * 3, .2, 9, 6)
    for i in range(5):
        a = i * 1.257; b.tube([(.36 * math.cos(a), .36 * math.sin(a), .05), (.02 * math.cos(a), .02 * math.sin(a), .34)], .05, "brown", W, 8, level=0)
    for i in range(6):
        a, r = i * 1.05, .10; b.turned([(.07, .12), (.09, .22), (.05, .40 + .1 * noise(i)), (.004, .56 + .16 * noise(i))], GLOW if i % 2 else "orange", 8, (r * math.cos(a), r * math.sin(a), 0))


def log_seat(b):
    m = AX; b.turned([(.20, -.8), (.21, -.78), (.21, .78), (.20, .8)], "brown", 16, (0, 0, .21), m)
    for s in (1, -1): b.shape(circle(.18, 16), "tan", side(s * .803, s, 0, .21)); b.shape(circle(.09, 14), "card_dark", side(s * .805, s, 0, .21))


def cooler(b, c="red"):
    b.block((0, 0, .20), (.66, .40, .38), c, .04); b.block((0, 0, .42), (.68, .42, .08), "white", .03); b.tube([(-.35, 0, .34), (-.37, 0, .50), (.37, 0, .50), (.35, 0, .34)], .014, "white", W, 7, level=0); b.text("COOL", .12, "white", front(-.202, 0, .20), 1)


def canoe(b):
    """Along Y, bow at -Y, 4 m."""
    rs = []
    for i in range(15):
        t = i / 14; y, w = -2.0 + 4.0 * t, .42 * math.sin(math.pi * (.03 + .94 * t)) ** .6; up = .16 * abs(2 * t - 1) ** 4
        rs.append([(w, y, .42 + up), (w * .92, y, .20 + up * .5), (w * .5, y, .05), (0, y, .02), (-w * .5, y, .05), (-w * .92, y, .20 + up * .5), (-w, y, .42 + up), (-w * .92, y, .42 + up), (-w * .8, y, .21 + up * .5), (0, y, .08), (w * .8, y, .21 + up * .5), (w * .92, y, .42 + up)][::-1])
    b.rings(rs, "leaf_dark", W, level=0)
    for y in (-.9, .75): b.block((0, y, .36), (.70, .24, .03), "wood", .01)
    b.tube([(-.2, -.6, .44), (.3, 1.0, .46)], .018, "wood", W, 7, level=0); b.block((-.24, -.75, .44), (.16, .40, .02), "red", .008, Matrix.Rotation(.3, 4, "Z"))


def speedboat(b):
    """Along Y, bow at -Y, 4.6 m."""
    rs = []
    for i in range(13):
        t = i / 12; y, w = -2.4 + 4.6 * t, .95 * min(1, math.sin(math.pi / 2 * min(1, .04 + t * 1.5))); up = .35 * (1 - t) ** 2
        rs.append([(w, y, .85 + up), (w * .93, y, .50 + up), (w * .30, y, .10 + up * 1.4), (0, y, .04 + up * 1.4), (-w * .30, y, .10 + up * 1.4), (-w * .93, y, .50 + up), (-w, y, .85 + up)][::-1])
    b.rings(rs, lambda i, j: "white" if j in (1, 2, 3, 4) else "red", W, level=0)
    b.block((0, .85, .60), (1.45, 1.7, .10), "wood", .02); b.block((0, -.35, .95), (1.7, .30, .14), "white", .05); b.block((0, -.42, 1.16), (1.35, .05, .34), "glass", .02, Matrix.Rotation(math.radians(-28), 4, "X"))
    for s in (1, -1): b.block((s * .42, .55, .80), (.52, .50, .14), "red", .05); b.block((s * .42, .80, 1.04), (.52, .12, .42), "red", .05)
    ring(b, .15, .016, "ink", (.42, -.10, 1.02), Matrix.Rotation(math.radians(60), 4, "X"), 20, 6); b.block((0, 2.22, .85), (.42, .34, .62), "ink", .08); b.block((0, 2.30, .30), (.12, .20, .60), "steel", .04)


def palm(b, light=False):
    pts = [(0, 0, 0), (.15, .02, 1.2), (.42, .04, 2.5), (.85, .06, 3.7), (1.25, .08, 4.6)]
    b.tube(pts, [.17, .14, .12, .11, .12], "card_dark", W, 7 if light else 12, level=0)
    if not light:
        for i in range(14):
            t = i / 14 * 3.99; k = int(t); p = Vector(pts[k]).lerp(Vector(pts[k + 1]), t - k); b.turned([(.15 - .02 * t / 4, -.02), (.165 - .025 * t / 4, .03), (.13, .05)], "brown", 10, p)
    for i in range(9):
        a = i * 2 * math.pi / 9; c, s, L_ = math.cos(a), math.sin(a), 1.9 + .3 * noise(i)
        spine = [Vector((1.25 + c * L_ * t, .08 + s * L_ * t, 4.65 + .75 * math.sin(t * 2.3) - 1.55 * t * t)) for t in [k / 8 for k in range(9)]]
        b.tube([tuple(p) for p in spine], .018, "leaf_dark", W, 4, level=0)
        for k in range(1, 9, 2 if light else 1):
            for q in (1, -1):
                p = spine[k]; l = .62 * math.sin(math.pi * (.12 + .8 * k / 9)); leaf(b, [tuple(p), (p.x - s * q * l * .6 + c * .1, p.y + c * q * l * .6 + s * .1, p.z - .02), (p.x - s * q * l + c * .22, p.y + c * q * l + s * .22, p.z - .24)], .15 if light else .10, "leaf" if i % 2 else "leaf_dark")
    for i in range(4): b.ball((1.25 + .16 * math.cos(i * 1.57), .08 + .16 * math.sin(i * 1.57), 4.48), .11, "brown", W, 10, 7)


def beach_umbrella(b, c1="red", c2="cream"):
    n = 16; b.tube([(0, 0, 0), (0, 0, 2.3)], .025, "white", W, 8, level=0)
    for i in range(n):
        a0, a1 = 2 * math.pi * i / n, 2 * math.pi * (i + 1) / n; P = lambda a, r, z: (r * math.cos(a), r * math.sin(a), z)
        for q in (0, .015): b.raw([P(a0, .02, 2.32 - q), P(a0, .75, 2.12 - q), P(a0, 1.35, 1.80 - q), P(a1, 1.35, 1.80 - q), P(a1, .75, 2.12 - q), P(a1, .02, 2.32 - q)], [(0, 1, 4, 5), (1, 2, 3, 4)] if not q else [(5, 4, 1, 0), (4, 3, 2, 1)], [c1 if (i // 2) % 2 else c2] * 2, W)
    b.ball((0, 0, 2.34), .04, c1, W, 10, 7)


def lounger(b):
    b.block((0, -.25, .32), (.62, 1.25, .06), "teal", .025); b.block((0, .66, .52), (.62, .75, .06), "teal", .025, Matrix.Rotation(math.radians(38), 4, "X"))
    for y in (-.7, .25):
        for s in (1, -1): b.tube([(s * .28, y, 0), (s * .28, y, .32)], .02, "white", W, 7, level=0)
    b.block((0, -.35, .362), (.50, .95, .02), "mustard", .008); b.block((0, .83, .70), (.40, .22, .08), "cream", .035, Matrix.Rotation(math.radians(38), 4, "X"))


def surfboards(b):
    for i, c in enumerate(("red", "teal", "mustard")):
        x = -.6 + i * .6; b.rings([[(x + w * math.cos(t), .10 - z * .10 + .035 * math.sin(t), z) for t in [2 * math.pi * k / 12 for k in range(12)]] for z, w in ((.02, .06), (.2, .2), (.8, .27), (1.5, .24), (1.95, .12), (2.08, .02))], c, W, level=0); b.plain((x, .06 - .1, 1.0), (.03, .02, 1.5), "cream")
    b.block((0, .02, .85), (1.9, .06, .08), "wood", .02)
    for s in (1, -1): b.tube([(s * .92, .05, 0), (s * .92, .05, 1.1)], .04, "wood", W, 8, level=0)


def lifeguard(b):
    for sx in (1, -1):
        for sy in (1, -1): b.tube([(sx * 1.05, sy * 1.0, 0), (sx * .8, sy * .75, 1.8)], .06, "white", W, 8, level=0)
    b.block((0, 0, 1.85), (2.0, 1.9, .10), "wood", .02); b.block((0, .12, 2.75), (1.5, 1.3, 1.7), "red", .03); b.block((0, -.54, 2.95), (1.0, .04, .70), "glass", .01); b.block((0, 0, 3.68), (2.0, 1.95, .12), "white", .03)
    b.text("LIFEGUARD", .22, "white", front(-.545, 0, 2.35), 1)
    for i in range(6): b.block((0, -1.05 - i * .10, 1.65 - i * .31), (.7, .14, .05), "wood", .01)
    ring(b, .22, .06, "white", (.98, .1, 2.6), AX, 24, 10)


# ------------------------------------------------------------------ diner, cinema, office
def booth(b):
    for s in (1, -1): b.block((0, s * .78, .24), (1.5, .55, .46), "red", .06); b.block((0, s * 1.05, .72), (1.5, .16, .96), "red", .06); b.block((0, s * 1.05, 1.21), (1.54, .20, .06), "steel", .02)
    b.block((0, 0, .75), (1.45, .72, .05), "cream", .015); b.block((0, 0, .745), (1.47, .74, .03), "steel", .01); b.turned([(.24, 0), (.24, .02), (.05, .05), (.05, .74)], "steel", 18)
    b.turned([(.03, .775), (.035, .79), (.030, .88), (.012, .92)], "red", 12, (.55, .1, 0)); b.turned([(.03, .775), (.035, .79), (.030, .88), (.012, .92)], "mustard", 12, (.55, -.02, 0)); b.block((.55, .22, .84), (.12, .08, .13), "steel", .01)


def stool(b):
    b.turned([(.20, 0), (.20, .02), (.035, .05), (.035, .66), (.17, .68)], "steel", 20); b.turned([(.17, .68), (.195, .70), (.195, .75), (.15, .77), (.01, .775)], "red", 24); ring(b, .17, .012, "steel", (0, 0, .25), None, 20, 6)


def jukebox(b):
    pts = [(-.45, 0), (.45, 0), (.45, 1.05)] + [(.45 * math.cos(a), 1.05 + .45 * math.sin(a)) for a in [math.pi * k / 12 for k in range(1, 12)]] + [(-.45, 1.05)]
    for y, s, c in ((0, 1.0, "maroon"), (-.05, .92, "mustard"), (-.08, .80, "red_dark"), (-.10, .62, GLOW)):
        b.rings([[(x * s, yy, .03 + z * s + (1 - s) * .55) for x, z in pts] for yy in (y - .27, y + (.27 if s == 1 else -.20))], c, W, level=0)
    b.block((0, -.40, .30), (.58, .03, .30), "steel", .01)
    for i in range(6): b.plain((-.22 + i * .088, -.42, .30), (.02, .01, .26), "ink")
    b.text("TUNES", .13, "red_dark", front(-.385, 0, 1.18), 1)


def cinema_seats(b):
    """Row of four, 2.4 m."""
    for i in range(4):
        x = -.9 + i * .6; b.block((x, .02, .42), (.50, .46, .14), "red_dark", .05); b.block((x, .27, .78), (.50, .12, .72), "red", .055, Matrix.Rotation(math.radians(-10), 4, "X"))
    for i in range(5): x = -1.2 + i * .6; b.block((x, .02, .34), (.07, .46, .62), "ink", .02); b.block((x, -.02, .66), (.08, .44, .05), "wood_dark", .02)


def popcorn_machine(b):
    b.block((0, 0, .45), (.90, .60, .88), "red", .03); b.block((0, 0, 1.32), (.80, .52, .84), "glass", .01); b.block((0, 0, 1.82), (.92, .62, .18), "red", .04); b.text("POPCORN", .15, "mustard", front(-.313, 0, 1.82), 1)
    for s in (1, -1):
        for t in (1, -1): b.block((s * .40, t * .26, 1.32), (.04, .04, .86), "gold", .01)
        for y in (-.18, .18): wheel(b, s * .47, y, .16, .05, "gold", n=16)
    for i in range(44): blob(b, (noise(i) * .72 - .36, noise(i, 1) * .44 - .22, .95 + .30 * noise(i, 2) * (1 - abs(noise(i) - .5))), .045, "cream" if i % 3 else "mustard", i, .3, 6, 4)
    for i in range(5): b.shape([(-.34 + i * .155, .06), (-.27 + i * .155, .06), (-.27 + i * .155, .80), (-.34 + i * .155, .80)], "cream", front(-.303))


def office_desk(b):
    b.block((0, 0, .73), (1.50, .75, .04), "cream", .01); b.block((.55, .02, .36), (.38, .66, .70), "grey", .02)
    for i in range(3): b.block((.55, -.32, .15 + i * .22), (.34, .02, .19), "steel", .008); b.plain((.55, -.335, .19 + i * .22), (.10, .01, .012), "charcoal")
    for s in (1, -1): b.block((-.70, s * .32, .36), (.05, .05, .72), "charcoal", .01)
    b.block((0, .15, 1.08), (.62, .04, .38), "ink", .012); b.shape([(-.285, -.165), (.285, -.165), (.285, .165), (-.285, .165)], "iris_blue", front(.129, 0, 1.08)); b.block((0, .18, .82), (.06, .04, .18), "ink", .01); b.block((0, .17, .757), (.24, .16, .015), "ink", .005)
    for i in range(4): b.plain((-.16, .128 - .002, 1.18 - i * .055), (.18 + .14 * noise(i), .002, .022), "cream")
    b.block((0, -.14, .765), (.44, .15, .02), "charcoal", .006); b.ball((.32, -.14, .765), (.03, .045, .016), "charcoal", W, 10, 7); b.turned([(.035, .75), (.038, .84), (.032, .84)], "red", 14, (-.48, -.05, 0)); b.block((-.52, .16, .80), (.24, .30, .10), "white", .005, Matrix.Rotation(.15, 4, "Z"))


def office_chair(b):
    for i in range(5): a = i * 1.257; b.tube([(0, 0, .12), (.28 * math.cos(a), .28 * math.sin(a), .07)], .022, "charcoal", W, 7, level=0); b.ball((.28 * math.cos(a), .28 * math.sin(a), .035), .035, "ink", W, 9, 6)
    b.tube([(0, 0, .10), (0, 0, .42)], .028, "steel", W, 9, level=0); b.block((0, 0, .47), (.50, .48, .09), "navy", .04); b.block((0, .25, .84), (.46, .08, .56), "navy", .04, Matrix.Rotation(math.radians(-8), 4, "X"))
    for s in (1, -1): b.tube([(s * .24, .05, .47), (s * .30, .05, .66), (s * .30, -.14, .67)], .018, "ink", W, 7, level=0)


def water_cooler(b):
    b.block((0, 0, .50), (.34, .34, 1.0), "white", .03); b.turned([(.06, 1.0), (.14, 1.08), (.14, 1.36), (.10, 1.42), (.02, 1.43)], "glass", 24); b.block((0, -.17, .72), (.24, .02, .22), "grey", .01)
    for x, c in ((-.06, "iris_blue"), (.06, "red")): b.block((x, -.20, .76), (.04, .06, .05), c, .012)


def copier(b):
    b.block((0, 0, .42), (.90, .62, .84), "cream", .03); b.block((0, 0, .90), (.92, .64, .09), "charcoal", .02); b.block((0, .06, .98), (.80, .46, .07), "cream", .02)
    for i in range(3): b.plain((0, -.313, .20 + i * .19), (.78, .006, .012), "charcoal"); b.block((0, -.32, .27 + i * .19), (.16, .02, .03), "charcoal", .008)
    b.block((-.56, 0, .70), (.26, .42, .03), "grey", .01, Matrix.Rotation(.2, 4, "Y")); b.block((-.55, 0, .73), (.20, .30, .02), "white", .004, Matrix.Rotation(.2, 4, "Y")); b.block((.32, -.24, .965), (.20, .14, .03), "teal", .008)


# ------------------------------------------------------------------ railway, museum, mansion, factory
def boxcar(b, paint="maroon", words="SNACK EXPRESS"):
    """9 m along X. The floor is at 1.1 m and the front door is open."""
    b.block((0, 0, 1.0), (9.0, 2.7, .22), "charcoal", .03); b.block((0, 1.30, 2.35), (9.0, .10, 2.5), paint, .02)
    for s in (1, -1):
        b.block((s * 4.45, 0, 2.35), (.10, 2.7, 2.5), paint, .02); b.block((s * 2.85, -1.30, 2.35), (3.3, .10, 2.5), paint, .02); b.block((s * 2.0, -1.40, 2.25), (1.5, .06, 2.2), "red", .02)
        for x in (s * 3.4, s * 2.5): 
            for y in (.72, -.72): b.turned([(.46, -.06), (.46, .02), (.52, .03), (.52, .06)], "steel", 26, (x, y, .47), AY); b.turned([(.15, -.10), (.15, .10)], "charcoal", 14, (x, y, .47), AY)
        b.block((s * 2.95, 0, .62), (1.7, 1.2, .26), "ink", .04); b.block((s * 4.75, 0, .85), (.5, .22, .20), "ink", .03)
    extrude(b, [(-1.42, 3.58), (-1.0, 3.82), (0, 3.95), (1.0, 3.82), (1.42, 3.58)], -4.6, 4.6, "charcoal", .02)
    for i in range(16):
        x = -4.2 + i * .56
        if abs(x) > 1.3: b.plain((x, -1.36, 2.35), (.05, .03, 2.4), "red_dark")
        b.plain((x, 1.36, 2.35), (.05, .03, 2.4), "red_dark")
    b.text(words, .42, "cream", back(1.385, 0, 2.4), 1)


def locomotive(b):
    """8 m along X, nose at -X."""
    b.block((0, 0, 1.0), (8.2, 2.7, .30), "charcoal", .05); b.block((1.0, 0, 2.15), (5.6, 2.1, 2.0), "teal", .10); b.block((-2.6, 0, 2.45), (2.0, 2.6, 2.6), "teal", .12); b.block((-3.85, 0, 1.75), (.8, 2.0, 1.2), "teal", .12); b.block((-2.6, 0, 3.80), (2.2, 2.8, .14), "cream", .05)
    b.block((0, 0, 1.30), (8.25, 2.72, .16), "mustard", .03); b.block((-3.62, 0, 3.05), (.05, 2.1, .75), "glass", .02)
    for s in (1, -1):
        b.block((-2.6, s * 1.31, 3.05), (1.4, .04, .75), "glass", .02); b.ball((-4.28, s * .6, 1.75), .14, GLOW, W, 14, 9); b.text("BIG 7", .7, "cream", front(-1.065, 1.0, 2.2) if s > 0 else back(1.065, 1.0, 2.2), 1)
        for x in (-3.1, -2.1, -1.1, 1.1, 2.1, 3.1):
            for y in (s * .72,): b.turned([(.48, -.08), (.48, .08)], "steel", 24, (x, y, .49), AY); b.turned([(.16, -.12), (.16, .12)], "charcoal", 12, (x, y, .49), AY)
        b.block((s * 2.1, 0, .72), (3.0, 1.2, .3), "ink", .04)
        b.tube([(-1.5, s * 1.3, 1.2), (-1.5, s * 1.3, 2.1), (3.8, s * 1.3, 2.1), (3.8, s * 1.3, 1.2)], .025, "mustard", W, 7, level=0)
    for x in (.2, 1.4, 2.6): b.turned([(.30, 3.12), (.34, 3.16), (.30, 3.26)], "charcoal", 20, (x, 0, 0))
    b.block((-4.2, 0, .55), (.14, 2.5, .60), "red", .04)


def rails(b):
    """10 m of track along X."""
    b.rings([[(x, y, z) for y, z in ((-1.7, 0), (-1.25, .16), (1.25, .16), (1.7, 0))][::-1] for x in (-5.0, 5.0)], "grey", W, level=0)
    for i in range(16): b.block((-4.68 + i * .625, 0, .19), (.24, 2.3, .12), "wood_dark", .02)
    for s in (1, -1): b.plain((0, s * .72, .29), (10.0, .06, .12), "steel"); b.plain((0, s * .72, .345), (10.0, .09, .03), "steel")


def signal(b):
    b.tube([(0, 0, 0), (0, 0, 3.6)], .06, "charcoal", W, 10, level=0); b.block((0, -.08, 3.4), (.36, .22, .86), "ink", .05)
    for z, c in ((3.62, "red_dark"), (3.20, GLOW)): b.ball((0, -.19, z), (.10, .04, .10), c, W, 14, 8)
    for i in range(8): b.tube([(-.16, .10, .4 + i * .36), (.16, .10, .4 + i * .36)], .012, "steel", W, 5, level=0)


def pedestal(b):
    b.block((0, 0, .08), (.72, .72, .16), "white", .02); b.block((0, 0, .50), (.56, .56, .74), "cream", .02); b.block((0, 0, .90), (.70, .70, .08), "white", .02); b.block((0, 0, .945), (.60, .60, .02), "red_dark", .006); b.block((0, -.285, .62), (.32, .015, .14), "gold", .004)


def rope_post(b):
    """Two brass posts, 1.6 m apart, with a rope."""
    for s in (1, -1): b.turned([(.17, 0), (.17, .02), (.03, .05), (.022, .10), (.022, .92), (.045, .95), (.045, .99), (.01, 1.02)], "gold", 18, (s * .8, 0, 0))
    b.tube([(-.8 + 1.6 * t, 0, .92 - .28 * 4 * t * (1 - t)) for t in [k / 14 for k in range(15)]], .024, "red", W, 9, level=0)


def giant_donut(b):
    ring(b, 1.05, .52, "tan", (0, 0, 1.75), Matrix.Rotation(math.radians(90), 4, "X"), 56, 24); ring(b, 1.05, .54, "red", (0, -.10, 1.75), Matrix.Rotation(math.radians(90), 4, "X"), 56, 24, .92)
    for i in range(60):
        a, r = i * 2.4, 1.05 + .34 * math.sin(i * 1.9); d = (r - 1.05) / .54
        b.block((r * math.cos(a), -.10 - .50 * math.sqrt(max(0, 1 - d * d)), 1.75 + r * math.sin(a)), (.17, .06, .06), ("mustard", "cream", "teal", "white", "leaf")[i % 5], .025, Matrix.Rotation(a * 1.7, 4, "Y"))
    b.block((0, 0, .12), (2.2, 1.5, .24), "white", .04); b.block((0, -.76, .13), (.9, .02, .14), "gold", .004)


def dino(b):
    """A skeleton of the Snackosaurus, 5 m along X."""
    sp = [(-2.5, 0, 2.7), (-2.0, 0, 2.55), (-1.4, 0, 2.1), (-.6, 0, 1.95), (.3, 0, 1.85), (1.2, 0, 1.45), (2.2, 0, .95), (3.0, 0, .75)]
    b.tube(sp, [.09, .10, .11, .12, .12, .10, .07, .03], "cream", W, 10, level=0)
    for i in range(22): t = i / 22 * 6.99; k = int(t); p = Vector(sp[k]).lerp(Vector(sp[k + 1]), t - k); b.block(p + Vector((0, 0, .12)), (.07, .06, .20 - .006 * i), "cream", .02)
    for i in range(8):
        x = -1.2 + i * .22; r = .52 * math.sin(math.pi * (.2 + .7 * i / 8)); 
        for s in (1, -1): b.tube([(x, 0, 1.95), (x, s * r, 1.72), (x - .05, s * r * .9, 1.25), (x - .1, s * r * .25, 1.05)], .030, "cream", W, 7, level=0)
    extrude(b, [(-.20, 2.75), (-.20, 2.95), (.20, 2.95), (.20, 2.75)], -3.15, -2.35, "cream", .06); extrude(b, [(-.15, 2.48), (-.15, 2.58), (.15, 2.58), (.15, 2.48)], -3.0, -2.45, "cream", .03)
    for s in (1, -1):
        b.ball((-2.65, s * .20, 2.88), .07, "ink", W, 10, 7)
        for i in range(6): b.turned([(.022, .0), (.002, -.09)], "white", 6, (-3.08 + i * .10, s * .15, 2.75))
        b.tube([(.45, s * .22, 1.75), (.05, s * .34, 1.0), (.45, s * .34, .45), (.25, s * .34, .16)], .07, "cream", W, 9, level=0); b.block((.12, s * .34, .16), (.42, .20, .07), "cream", .03); b.tube([(-1.2, s * .25, 1.75), (-1.55, s * .3, 1.4), (-1.85, s * .28, 1.5)], .035, "cream", W, 7, level=0)
    b.block((0, 0, .06), (5.6, 1.6, .12), "wood_dark", .02)
    for x in (-1.4, 1.2): b.tube([(x, 0, .1), (x, 0, 1.9 if x < 0 else 1.4)], .025, "ink", W, 7, level=0)


def column(b):
    b.block((0, 0, .10), (.80, .80, .20), "white", .02); b.turned([(.34, .20), (.36, .26), (.30, .34), (.28, .40), (.25, 3.3), (.30, 3.4), (.36, 3.5)], "white", 28); b.block((0, 0, 3.60), (.84, .84, .20), "white", .02)


def fountain(b):
    b.turned([(2.0, 0), (2.05, .05), (2.05, .50), (1.95, .55), (1.80, .52), (1.80, .20)], "cream", 40); b.shape(circle(1.82, 40), "iris_blue", top(.40)); b.turned([(.45, .1), (.22, .5), (.18, 1.0), (.30, 1.1), (1.0, 1.25), (1.02, 1.32), (.90, 1.30)], "cream", 32); b.shape(circle(.92, 32), "iris_blue", top(1.28))
    b.turned([(.16, 1.2), (.12, 1.6), (.40, 1.75), (.42, 1.80), (.35, 1.79)], "cream", 24)
    for i in range(12): a = i * math.pi / 6; b.tube([(.38 * math.cos(a), .38 * math.sin(a), 1.80), (.62 * math.cos(a), .62 * math.sin(a), 1.78), (.80 * math.cos(a), .80 * math.sin(a), 1.30)], .014, "white", W, 5, level=0); b.tube([(1.0 * math.cos(a), 1.0 * math.sin(a), 1.31), (1.30 * math.cos(a), 1.30 * math.sin(a), 1.18), (1.48 * math.cos(a), 1.48 * math.sin(a), .42)], .016, "white", W, 5, level=0)


def hedge(b, light=False):
    """2 m long, 1.4 m tall."""
    n = 6 if light else 11
    for i in range(n): blob(b, (-.85 + 1.7 * i / (n - 1), .08 * math.sin(i * 2.1), .55), .52, "leaf_dark" if i % 2 else "leaf", i * 7, .12, 9 if light else 20, 6 if light else 13, 1.0); blob(b, (-.80 + 1.6 * i / (n - 1), .05 * math.cos(i * 1.7), 1.02), .40, "leaf" if i % 2 else "leaf_dark", i * 13, .12, 9 if light else 20, 6 if light else 13, .95)


def topiary(b):
    b.turned([(.30, 0), (.36, .05), (.40, .50), (.44, .52), (.44, .60), (.36, .60)], "cream", 24); b.tube([(0, 0, .5), (0, 0, 1.2)], .05, "brown", W, 8, level=0)
    for z, r in ((1.20, .42), (1.80, .31), (2.25, .21)): blob(b, (0, 0, z), r, "leaf_dark", int(z * 10), .05, 26, 18, .95)


def banquet(b):
    """3.4 m table with a cloth."""
    b.block((0, 0, .76), (3.4, 1.1, .05), "white", .015); b.rings([[(sx * 1.70 * k, sy * .55 * k, z) for sx, sy in ((1, -1), (1, 1), (-1, 1), (-1, -1))] for z, k in ((.30, 1.015), (.76, 1.0))], "white", W, level=0); b.block((0, 0, .787), (3.42, .34, .006), "red_dark", .002)
    for i in range(4):
        x = -1.35 + i * .9; b.turned([(.05, .79), (.06, .80), (.012, .82), (.012, 1.02), (.03, 1.04)], "gold", 14, (x, 0, 0)); b.turned([(.012, 1.04), (.012, 1.20)], "cream", 10, (x, 0, 0)); b.ball((x, 0, 1.225), (.010, .010, .024), GLOW, W, 7, 6)


def golf_cart(b):
    """Along Y, front at -Y."""
    for s in (1, -1):
        for y in (-.85, .75): wheel(b, s * .52, y, .23, .16, "steel", n=18)
        b.tube([(s * .55, -.75, .75), (s * .52, -.50, 1.80)], .022, "white", W, 7, level=0); b.tube([(s * .55, .85, .70), (s * .52, .80, 1.80)], .022, "white", W, 7, level=0); b.ball((s * .38, -1.19, .56), .075, GLOW, W, 12, 8)
    b.block((0, 0, .32), (1.10, 2.3, .14), "charcoal", .04); extrude(b, [(-1.20, .30), (-1.22, .62), (-.95, .82), (-.72, .84), (-.68, .34)], -.56, .56, "leaf_dark", .06); b.block((0, .55, .52), (1.12, 1.15, .38), "leaf_dark", .08); b.block((0, .20, .78), (1.05, .50, .14), "cream", .05); b.block((0, .48, 1.05), (1.05, .12, .42), "cream", .05); b.block((0, .15, 1.84), (1.25, 1.75, .07), "cream", .03)
    ring(b, .16, .015, "ink", (.26, -.42, .98), Matrix.Rotation(math.radians(55), 4, "X"), 20, 6); b.tube([(.26, -.70, .80), (.26, -.42, .98)], .016, "ink", W, 6, level=0)
    for i in range(3): b.tube([(-.3 + i * .14, .92, .60), (-.32 + i * .14, 1.05, 1.35)], .012, "steel", W, 6, level=0); b.block((-.32 + i * .14, 1.05, 1.36), (.05, .10, .06), "ink", .015)
    b.block((-.16, .98, .72), (.48, .28, .50), "red", .08)


def conveyor(b):
    """4 m along X, belt at 0.9 m."""
    b.block((0, 0, .84), (4.0, .74, .10), "ink", .03)
    for s in (1, -1): b.block((0, s * .42, .84), (4.05, .08, .20), "mustard", .02); b.turned([(.09, -.36), (.09, .36)], "steel", 16, (s * 1.95, 0, .82), AY)
    for i in range(9): b.plain((-1.8 + i * .45, 0, .8925), (.03, .72, .004), "charcoal")
    for x in (-1.6, 0, 1.6):
        for s in (1, -1): b.block((x, s * .38, .38), (.09, .09, .76), "steel", .015)
        b.block((x, 0, .25), (.06, .76, .06), "steel", .01)


def vat(b, c="maroon"):
    b.turned([(.95, .55), (1.10, .62), (1.12, 2.3), (1.18, 2.34), (1.18, 2.44), (1.04, 2.44), (1.04, 2.25)], "steel", 36); b.shape(circle(1.06, 36), c, top(2.28)); b.turned([(.35, .35), (.95, .56)], "steel", 28)
    for i in range(4): a = .785 + i * 1.571; b.tube([(1.0 * math.cos(a), 1.0 * math.sin(a), 0), (1.0 * math.cos(a), 1.0 * math.sin(a), .8)], .06, "charcoal", W, 8, level=0)
    for z in (.95, 1.9): ring(b, 1.115, .022, "charcoal", (0, 0, z), None, 36, 6)
    b.shape(circle(.16, 22), "white", front(-1.13, 0, 1.55)); b.shape(circle(.13, 22), "cream", front(-1.132, 0, 1.55)); b.block((.03, -1.137, 1.58), (.012, .004, .11), "red", .001, Matrix.Rotation(.6, 4, "Y")); b.tube([(0, 0, .40), (0, -.5, .28), (0, -1.1, .28)], .06, "red", W, 10, level=0); ring(b, .12, .016, "red", (0, -.8, .46), None, 16, 6)


def pipes(b):
    """Wall pipes, 4 m along X; the wall is y = 0."""
    for z, c, r in ((3.2, "red", .09), (2.9, "teal", .07), (3.5, "steel", .11)): b.tube([(-2.0, -.2, z), (2.0, -.2, z)], r, c, W, 12, level=0); [b.turned([(r * 1.35, -.03), (r * 1.35, .03)], "charcoal", 14, (x, -.2, z), AX) for x in (-1.2, .4, 1.6)]
    b.tube([(.9, -.2, 2.9), (.9, -.22, 2.4), (.9, -.22, 0)], .07, "teal", W, 12, level=0); ring(b, .13, .018, "red", (.9, -.34, 1.3), Matrix.Rotation(math.radians(90), 4, "X"), 18, 6)


def mixer(b):
    b.block((0, .1, .50), (1.3, 1.0, 1.0), "teal", .06); b.block((0, .42, 1.35), (.5, .34, 1.0), "teal", .08); b.block((0, .0, 1.92), (.46, 1.1, .34), "teal", .10); b.turned([(.22, 1.0), (.42, 1.10), (.46, 1.45), (.49, 1.46), (.49, 1.50)], "steel", 30, (0, -.16, 0)); b.tube([(0, -.28, 1.75), (0, -.24, 1.15)], .035, "steel", W, 9, level=0)
    for i, c in enumerate(("red", "leaf", "mustard")): b.turned([(.04, 0), (.035, .03)], c, 14, (-.2 + i * .2, -.40, .72), AY @ Matrix.Rotation(math.pi, 4, "X"))


def balloon_ride(b):
    """Hot-air balloon, 9 m tall."""
    n = 24; prof = [(.55, 3.0), (1.3, 3.9), (2.2, 5.2), (2.6, 6.5), (2.35, 7.8), (1.5, 8.7), (.5, 9.05), (.02, 9.1)]
    b.rings([[(r * math.cos(2 * math.pi * i / n), r * math.sin(2 * math.pi * i / n), z) for i in range(n)] for r, z in prof], lambda i, j: ("red", "cream", "mustard")[(j // 2) % 3], W, level=0)
    b.block((0, 0, .10), (1.3, 1.3, .10), "wood_dark", .03)
    for s in (1, -1): b.block((s * .62, 0, .55), (.10, 1.34, .90), "tan", .04); b.block((0, s * .62, .55), (1.34, .10, .90), "tan", .04); b.tube([(s * .64, -.64, 1.02), (s * .64, .64, 1.02)], .05, "leather", W, 8, level=0); b.tube([(-.64, s * .64, 1.02), (.64, s * .64, 1.02)], .05, "leather", W, 8, level=0)
    for sx in (1, -1):
        for sy in (1, -1): b.tube([(sx * .62, sy * .62, 1.0), (sx * .40, sy * .40, 3.05)], .014, "cream", W, 5, level=0)
    b.turned([(.12, 2.30), (.16, 2.36), (.10, 2.55)], "steel", 16); b.turned([(.08, 2.55), (.10, 2.7), (.01, 3.1)], GLOW, 10)
    for i in range(6): a = i * 1.047; b.turned([(.06, .30), (.08, .36), (.08, .58), (.03, .64)], "card", 9, (.80 * math.cos(a), .80 * math.sin(a), 0))


L2 = (1, 1)
for _n, _f in (("marshmallows", marshmallows), ("icecream", icecream), ("burger", burger), ("popcorn", popcorn), ("laptop", laptop), ("golden_donut", golden_donut), ("cake", cake), ("candy", candy), ("cheese", cheese), ("palm", palm), ("hedge", hedge)):
    PROPS[_n] = (_f, L2)
for _n, _f in (("sofa", sofa), ("bed", bed), ("tv", tv), ("cork_board", cork_board), ("desk_home", desk_home), ("chair", chair), ("wardrobe", wardrobe), ("kitchen", kitchen), ("fridge_home", fridge_home), ("rug", rug), ("coffee_table", coffee_table), ("arcade", arcade), ("cat", cat), ("lamp_floor", lamp_floor), ("bookshelf", bookshelf), ("moving_boxes", moving_boxes),
               ("tent_camp", tent_camp), ("campfire", campfire), ("log_seat", log_seat), ("cooler", cooler), ("canoe", canoe), ("speedboat", speedboat), ("beach_umbrella", beach_umbrella), ("lounger", lounger), ("surfboards", surfboards), ("lifeguard", lifeguard),
               ("booth", booth), ("stool", stool), ("jukebox", jukebox), ("cinema_seats", cinema_seats), ("popcorn_machine", popcorn_machine), ("office_desk", office_desk), ("office_chair", office_chair), ("water_cooler", water_cooler), ("copier", copier),
               ("boxcar", boxcar), ("locomotive", locomotive), ("rails", rails), ("signal", signal), ("pedestal", pedestal), ("rope_post", rope_post), ("giant_donut", giant_donut), ("dino", dino), ("column", column), ("fountain", fountain), ("topiary", topiary), ("banquet", banquet), ("golf_cart", golf_cart),
               ("conveyor", conveyor), ("vat", vat), ("pipes", pipes), ("mixer", mixer), ("balloon_ride", balloon_ride)):
    PROPS[_n] = (_f, ())
PROPS["tent_camp_teal"] = (lambda b: tent_camp(b, "teal", "navy"), ()); PROPS["chair_red"] = (lambda b: chair(b, "red"), ()); PROPS["umbrella_teal"] = (lambda b: beach_umbrella(b, "teal", "mustard"), ())
PROPS["car_taxi"] = (lambda b, light=False: car(b, light, "mustard"), L2)
for _n, _w, _c, _i, _s in (("bakery", "DAILY BREAD", "maroon", "cream", 6.0), ("diner", "ROUTE 9 DINER", "red", "cream", 8.0), ("cinema", "THE BIG PICTURE", "maroon", "mustard", 9.0), ("museum", "MUSEUM OF SNACKS", "navy", "gold", 10.0), ("beach", "BEACH SHACK", "teal", "cream", 5.0), ("office", "MEGA MUNCH HQ", "charcoal", "mustard", 8.0), ("factory", "SWEET WORKS", "red", "cream", 9.0), ("station", "FREIGHT YARD", "navy", "cream", 6.5)):
    PROPS["sign_" + _n] = (lambda b, a=(_w, _c, _i, _s): shop_sign(b, *a), ())
PROPS["sign_camp"] = (lambda b: signpost(b, ("LAKE CAMP", "NO BEARS", "(PROBABLY)"), "leaf_dark", "cream"), ()); PROPS["sign_mansion"] = (lambda b: signpost(b, ("PRIVATE PARTY", "INVITES ONLY"), "navy", "gold"), ())


def limb(b, points, radii, color, n=14, steps=5, x=0.0):
    """A smooth, round-ended limb bending in the YZ plane only, so it can never twist. points are (y, z) or (x, y, z)."""
    P = [Vector(q if len(q) == 3 else (x, *q)) for q in points]
    line, size = [], []
    for i in range(len(P) - 1):
        a, c = P[max(i - 1, 0)], P[min(i + 2, len(P) - 1)]
        for k in range(steps):
            t = k / steps
            line.append(.5 * ((2 * P[i]) + (P[i + 1] - a) * t + (2 * a - 5 * P[i] + 4 * P[i + 1] - c) * t * t + (3 * P[i] - a - 3 * P[i + 1] + c) * t ** 3)); size.append(radii[i] + (radii[i + 1] - radii[i]) * (t * t * (3 - 2 * t)))
    line.append(P[-1]); size.append(radii[-1])
    first, last = (line[1] - line[0]).normalized(), (line[-1] - line[-2]).normalized()
    line = [line[0] - first * size[0] * k for k in (.96, .7)] + line + [line[-1] + last * size[-1] * k for k in (.7, .96)]
    size = [size[0] * k for k in (.28, .72)] + size + [size[-1] * k for k in (.72, .28)]
    loops = []
    for i, (c, w) in enumerate(zip(line, size)):
        d = (line[min(i + 1, len(line) - 1)] - line[max(i - 1, 0)]).normalized(); side = Vector((1, 0, 0)); side = (side - d * side.dot(d)).normalized(); up = side.cross(d)
        loops.append([c + side * w * math.cos(a) + up * w * math.sin(a) for a in [2 * math.pi * k / n for k in range(n)]])
    b.rings(loops, color, W, level=0)


def painted(verts, faces, fields, longest=.0075):
    """Cuts a skin exactly where each field crosses zero, so markings get clean curved edges."""
    verts, tris = [Vector(v) for v in verts], [(f[0], f[k], f[k + 1]) for f in faces for k in range(1, len(f) - 1)]
    for _ in range(6):                      # even triangles first: long thin ones make ragged edges
        mid, out = {}, []
        def half(a, c):
            if (verts[a] - verts[c]).length <= longest: return None
            key = (min(a, c), max(a, c))
            if key not in mid:
                mid[key] = len(verts); verts.append((verts[a] + verts[c]) / 2)
            return mid[key]
        for t in tris:
            m = [half(t[k], t[(k + 1) % 3]) for k in range(3)]
            n = sum(x is not None for x in m)
            if n == 0: out.append(t)
            elif n == 3: out += [(t[0], m[0], m[2]), (m[0], t[1], m[1]), (m[2], m[1], t[2]), tuple(m)]
            elif n == 1:
                k = next(k for k in range(3) if m[k] is not None)
                out += [(t[k], m[k], t[(k + 2) % 3]), (m[k], t[(k + 1) % 3], t[(k + 2) % 3])]
            else:
                k = next(k for k in range(3) if m[k] is None)      # edge k stays whole, opposite corner is cut off
                a, c, d, p, q = t[k], t[(k + 1) % 3], t[(k + 2) % 3], m[(k + 1) % 3], m[(k + 2) % 3]
                out += [(q, p, d)] + ([(a, c, p), (a, p, q)] if (verts[a] - verts[p]).length < (verts[c] - verts[q]).length else [(a, c, q), (c, p, q)])
        tris = out
        if not mid: break
    for field in fields:
        val, made, out = [field(v) for v in verts], {}, []
        def cross(a, c):
            key = (min(a, c), max(a, c))
            if key not in made:
                t = val[a] / (val[a] - val[c])
                made[key] = len(verts); verts.append(verts[a].lerp(verts[c], min(.96, max(.04, t))))
            return made[key]
        for t in tris:
            up = [val[k] > 0 for k in t]
            if all(up) or not any(up):
                out.append(t); continue
            k = next(k for k in range(3) if up[k] != up[k - 1] and up[k] != up[(k + 1) % 3])
            a, c, d = t[k], t[(k + 1) % 3], t[(k + 2) % 3]
            p, q = cross(a, c), cross(a, d)
            out += [(a, p, q), (p, c, d), (p, d, q)]
        tris = out
    return verts, tris


def kitty(b, light=False, coat="hair_grey", stripe="charcoal", paws="white", iris="iris_green"):
    """A slim cat on its feet, nose at -Y, 0.46 m long without the tail. World.shader makes it walk.
    One skin all over; the markings are painted into it."""
    el = lambda y, z, w, h, n=20: [(w * math.cos(t), y, z + h * math.sin(t)) for t in [2 * math.pi * i / n for i in range(n)]][::-1]
    q = Prop()
    q.rings([el(*r) for r in ((-.152, .238, .024, .034), (-.128, .228, .043, .058), (-.095, .219, .051, .068), (-.045, .217, .051, .062), (.015, .222, .049, .054), (.065, .226, .051, .053), (.112, .225, .051, .055), (.150, .222, .041, .046), (.174, .224, .020, .024))], coat, W)
    limb(q, [(-.100, .232), (-.145, .266), (-.186, .304)], [.054, .043, .037], coat, 18)
    q.ball((0, -.204, .319), (.0440, .0460, .0370), coat, W, 22, 14)
    limb(q, [(-.222, .332), (-.243, .320), (-.258, .309)], [.0190, .0135, .0090], coat, 12)
    q.ball((0, -.247, .2905), (.0125, .0140, .0090), coat, W, 12, 8)
    for s in (1, -1):
        q.ball((s * .0215, -.219, .305), (.0225, .0260, .0215), coat, W, 16, 11)
        q.ball((s * .0090, -.2500, .3005), (.0135, .0150, .0110), coat, W, 14, 9)
        # Ears: wide at the bottom, curved to a soft tip, turned a little outwards
        q.rings([[(s * (x + w * math.cos(t)), y + d * math.sin(t) + .10 * w * math.cos(t), z) for t in [2 * math.pi * k / 16 for k in range(16)]][::-s] for x, y, z, w, d in ((.0245, -.200, .336, .0215, .0110), (.0265, -.199, .349, .0190, .0088), (.0290, -.197, .362, .0140, .0068), (.0318, -.195, .374, .0085, .0052), (.0338, -.194, .383, .0040, .0036))], coat, W)
        q.ball((s * .030, -.100, .200), (.0245, .0430, .0620), coat, W, 18, 13)
        limb(q, [(s * .0335, -.106, .180), (s * .0350, -.117, .115), (s * .0350, -.115, .058), (s * .0350, -.121, .018)], [.0235, .0172, .0140, .0145], coat, 14)
        q.ball((s * .035, -.130, .0135), (.0180, .0240, .0135), coat, W, 14, 9)
        q.ball((s * .030, .108, .190), (.0270, .0560, .0600), coat, W, 18, 13)
        limb(q, [(s * .0350, .092, .158), (s * .0380, .100, .114), (s * .0385, .143, .078), (s * .0385, .139, .046), (s * .0385, .134, .018)], [.0310, .0225, .0155, .0140, .0145], coat, 14)
        q.ball((s * .0385, .124, .0135), (.0180, .0260, .0135), coat, W, 14, 9)
    limb(q, [(.145, .230), (.198, .232), (.246, .252), (.274, .300), (.273, .350), (.252, .392)], [.0205, .0165, .0155, .0150, .0145, .0130], coat, 14)

    skin = Prop()
    tree = skin.fuse(q, .0032, 5, 1100 if light else 5000, coat, W)
    wave = lambda x: math.cos(2 * math.pi * x)
    def marks(p):
        x, y, z = abs(p.x), p.y, p.z
        if y > .186: return wave((z + .5 * (y - .19)) / .040) - .25
        if z > .345: return -1
        if y < -.165: return min(wave(x / .0190) - .30, (z - .331) * 90, (y + .238) * 90)
        side = max(0, (.268 - z) / .075)                    # stripes narrow to points down the flanks
        body = wave((y + .018 * math.sin(z * 46) + .10 * (z - .22)) / .047) - (.30 + .75 * side ** 1.4)
        legs = min(wave((z + .25 * y) / .034) - .55, (x - .036) * 120, (.165 - z) * 60, (z - .055) * 60)
        return max(body, legs) if y > -.135 else -1
    def white(p):
        x, y, z = abs(p.x), p.y, p.z
        socks = .036 + .004 * math.sin(p.y * 70 + p.x * 40) - z
        face = min(.0225 - ((x / 1.05) ** 2 + ((z - .2955) / .82) ** 2) ** .5, -.232 - y)
        bib = min(.034 - ((x / .9) ** 2 + ((z - .232) / 1.55) ** 2) ** .5, -.128 - y) if z < .285 else -1
        return max(socks, face, bib) * 60
    def ear(p):
        u, h = abs(p.x) - (.0245 + (p.z - .336) * .20), p.z - .344
        return min(h, .0125 * (1 - h / .034) - abs(u), -.2005 + .10 * u + h * .10 - p.y) * 200 if h > -.004 else -1
    verts, faces = painted(*skin.fused, (marks, white, ear) if stripe != coat else (white, ear), 1 if stripe == coat else .034 if light else .0135)
    def tint(f):
        c = sum((verts[k] for k in f), Vector()) / 3
        return "lip1" if ear(c) > 0 else paws if white(c) > 0 else stripe if stripe != coat and marks(c) > 0 else coat
    b.big.append((len(b.verts), len(b.verts) + len(verts)))
    b.raw(verts, faces, [tint(f) for f in faces], W)

    on = lambda x, z: C["hit"](tree, x, z)[0]
    b.ball(on(0, .3075) + Vector((0, .0005, 0)), (.0058, .0040, .0038), "lip1", W, 12, 8)
    b.tube([on(0, z) + Vector((0, -.0004, 0)) for z in (.3045, .3015, .2985)], .0007, "ink", W, 4, level=0)
    for s in (1, -1):
        b.tube([on(s * x, z) + Vector((0, -.0003, 0)) for x, z in ((0, .2985), (.004, .2962), (.009, .2962), (.0130, .2985))], .0007, "ink", W, 4, level=0)
        eye = on(s * .0205, .3235) + Vector((-s * .0012, .0042, 0))
        tilt = Matrix.Rotation(s * -.30, 3, "Y")
        b.ball(eye + Vector((0, .0006, 0)), (.0122, .0072, .0098), "ink", W, 16, 10, tilt)
        b.ball(eye, (.0106, .0074, .0082), iris, W, 16, 10, tilt)
        b.ball(eye + Vector((s * .0008, -.0054, 0)), (.0026, .0027, .0068), "ink", W, 10, 8)
        b.ball(eye + Vector((s * .0008 + .0022, -.0074, .0030)), (.0013, .0010, .0013), "white", W, 6, 5)
        for k in (-1, 0, 1):
            root = on(s * .015, .3000 + k * .0032)
            b.tube([root, root + Vector((s * .026, -.004, .002 + k * .005)), root + Vector((s * .050, .004, -.003 + k * .011))], [.0007, .0005, .0002], "white", W, 3, level=0)
        for x, y in ((.035, -.1525), (.0385, .0995)):       # toes
            for k in (-1, 1):
                b.tube([(s * x + k * .0055, y + .0035, .0205), (s * x + k * .0058, y - .0008, .0135), (s * x + k * .0058, y + .0010, .0070)], .0007, "tan", W, 3, level=0)


for _n, _a in (("kitty_grey", ()), ("kitty_ginger", ("orange", "hair_ginger", "white", "mustard")), ("kitty_black", ("black", "black", "white", "mustard"))):
    PROPS[_n] = (lambda b, light=False, a=_a: kitty(b, light, *a), (1, 1))
