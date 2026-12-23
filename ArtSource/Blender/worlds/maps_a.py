"""Models for Maple Lane, the Treehouse Club, Crumbly School, Bubbles Laundromat and the City Library.
Loaded by props.py after worlds.py. Metres; the front faces -Y."""


def _rot(axis, deg):
    return Matrix.Rotation(math.radians(deg), 4, axis)


def _easy(b, move, make, *more):
    """Builds something and then moves all of it."""
    v0 = len(b.verts); make(b, *more); b.verts[v0:] = [tuple(move @ Vector(v)) for v in b.verts[v0:]]


# ------------------------------------------------------------------ Maple Lane
def lemonade_stand(b):
    """The kids' stall, 2.4 m wide. The counter is at 0.90."""
    for i in range(10):
        b.block((-1.035 + i * .23, -.30, .45), (.222, .035, .84 - .03 * (i % 3 == 1)), ("mustard", "cream")[i % 2], .010, _rot("Y", (noise(i) - .5) * 1.6))
    for s in (1, -1):
        b.block((s * 1.13, 0, .45), (.035, .60, .84), "wood", .010); b.block((s * 1.15, .30, 1.10), (.08, .08, 2.20), "wood", .015); b.block((s * 1.15, -.36, 1.04), (.08, .08, 2.08), "wood", .015)
    b.block((0, .0, .875), (2.36, .78, .05), "wood", .015); b.block((0, .10, .30), (2.24, .40, .04), "wood_dark", .01)
    for i in range(10):         # striped cloth with a scalloped edge
        x, c = -1.215 + i * .27, ("mustard", "white")[i % 2]
        arc = [(.42, 2.20), (.10, 2.215), (-.25, 2.17), (-.55, 2.08), (-.70, 1.99)]
        b.rings([[(x + sx * .134, y, z + dz) for sx, dz in ((1, 0), (1, .025), (-1, .025), (-1, 0))] for y, z in arc], c, W, level=0)
        b.shape([(-.134, .10)] + [(.134 * math.cos(a), -.03 + .10 * math.sin(a)) for a in [math.pi + math.pi * k / 8 for k in range(9)]] + [(.134, .10)], c, front(-.705, x, 1.93)); b.shape([(-.134, .10)] + [(.134 * math.cos(a), -.03 + .10 * math.sin(a)) for a in [math.pi + math.pi * k / 8 for k in range(9)]] + [(.134, .10)], c, back(-.697, x, 1.93))
    m = _rot("Y", 3)
    b.block((0, -.42, 2.46), (2.05, .05, .50), "wood", .015, m); b.block((0, -.45, 2.46), (1.93, .02, .40), "cream", .008, m)
    for s in (1, -1): b.block((s * .82, -.37, 2.28), (.06, .04, .50), "wood_dark", .01)
    b.text("LEMONADE", .33, "red_dark", lambda x, z, o=0: tuple(Vector((0, -.462 - o, 2.46)) + m @ Vector((x, 0, z))), 1)
    for x, z in ((-1.02, 2.62), (1.0, 2.30)): b.ball((x, -.45, z), (.115, .08, .09), "mustard", W, 14, 9); b.ball((x + .11, -.45, z + .01), (.03, .025, .025), "mustard", W, 8, 6); leaf(b, [(x - .06, -.50, z + .07), (x - .12, -.52, z + .14), (x - .20, -.52, z + .15)], .04, "leaf")
    b.block((.42, -.335, .55), (.62, .02, .34), "white", .006, _rot("Y", -5)); b.text("50c", .24, "red", front(-.347, .42, .55), 1)
    b.turned([(.10, .90), (.115, .92), (.105, 1.10), (.095, 1.19), (.105, 1.21)], "glass", 20, (.86, .16, 0)); b.turned([(.118, .93), (.112, 1.08), (.004, 1.085)], "mustard", 20, (.86, .16, 0)); b.tube([(.96, .16, 1.17), (1.03, .16, 1.13), (1.02, .16, 1.00), (.965, .16, .97)], .012, "glass", W, 7, level=0)
    for i in range(6): b.turned([(.030, 0), (.042, .10)], ("red", "white")[i % 2], 12, (.60, .20, .90 + i * .022))
    b.turned([(.06, .90), (.065, .92), (.065, 1.05), (.05, 1.07), (.05, 1.09)], "glass", 16, (-.92, .18, 0)); b.turned([(.055, .91), (.055, .96)], "gold", 14, (-.92, .18, 0)); b.block((-.92, .112, .985), (.08, .008, .05), "cream", .002)
    for i in range(5): b.ball((-.62 + (i % 3) * .10, .20 + .08 * (i // 3), .94), (.055, .045, .045), "mustard", W, 10, 7)


def pedal_car(b):
    """A child's racing car, along Y, nose at -Y, 1.4 m long."""
    extrude(b, [(-.70, .17), (-.74, .27), (-.68, .37), (-.50, .43), (-.16, .47), (-.10, .45), (-.08, .22), (.30, .22), (.34, .52), (.42, .55), (.60, .46), (.70, .32), (.68, .17)], -.21, .21, "red", .035)
    for s in (1, -1):
        extrude(b, [(-.20, .17), (-.20, .44), (-.12, .43), (.0, .37), (.22, .37), (.34, .48), (.44, .48), (.44, .17)], s * .225 - .03, s * .225 + .03, "red", .012)
        b.shape(circle(.095, 22), "white", side(s * .2565, s, .32, .31)); b.text("7", .16, "ink", lambda y, z, o=0, s=s: (s * .2585, .32 + s * y, .31 + z), 1)
        b.shape([(-.62, .255), (-.24, .255), (-.24, .285), (-.62, .285)][::1], "cream", lambda y, z, o=0, s=s: (s * (.2115 + o), y if s > 0 else y, z))
        wheel(b, s * .33, -.46, .135, .075, "cream", n=20); wheel(b, s * .34, .42, .155, .085, "cream", n=20)
        b.tube([(0, -.46, .135), (s * .32, -.46, .135)], .018, "steel", W, 8, level=0); b.tube([(0, .42, .155), (s * .33, .42, .155)], .018, "steel", W, 8, level=0)
        b.ball((s * .145, -.66, .385), .050, "steel", W, 14, 9); b.ball((s * .145, -.690, .385), (.038, .030, .038), GLOW, W, 12, 8)
        for i in range(3): b.tube([(s * .19, -.50 + i * .08, .36), (s * .275, -.48 + i * .08, .33), (s * .285, -.40 + i * .08, .24)], .013, "steel", W, 7, level=0)
        b.tube([(s * .285, -.42, .24), (s * .29, .22, .20)], .020, "steel", W, 8, level=0)
    b.block((0, -.725, .275), (.20, .03, .13), "steel", .012)
    for i in range(4): b.plain((-.06 + i * .04, -.743, .275), (.012, .008, .10), "ink")
    b.block((0, .12, .27), (.34, .30, .07), "leather", .03); b.block((0, .29, .42), (.34, .07, .26), "leather", .03, _rot("X", -10))
    ring(b, .095, .013, "ink", (0, -.045, .53), _rot("X", 58), 20, 7); b.tube([(0, -.14, .44), (0, -.045, .53)], .012, "steel", W, 7, level=0); b.ball((0, -.045, .53), .022, "gold", W, 9, 6)
    b.block((0, -.175, .525), (.32, .012, .10), "glass", .005, _rot("X", -24))
    b.tube([(.16, .60, .40), (.16, .66, .95)], .008, "steel", W, 6, level=0); b.rings([[(.16, .655 + dy, z) for dy, z in ((0, .92), (.012, .92), (.012, .80), (0, .80))], [(.162, .90, .87), (.162, .91, .87), (.162, .91, .85), (.162, .90, .85)]], "mustard", W, level=0)


def paddling_pool(b):
    """2.2 m across, with a duck in it."""
    for z, c in ((.12, "teal"), (.33, "white"), (.54, "orange")): ring(b, .98, .125, c, (0, 0, z), None, 32, 12, .92)
    b.shape(circle(.90, 32), "iris_blue", top(.40)); b.shape(circle(.95, 32), "teal", top(.02))
    for r, x, y in ((.22, -.3, .2), (.16, .4, -.3), (.12, .1, .5)): b.shape(circle(r, 18, x, y), "shirt_blue", top(.404)); b.shape(circle(r * .8, 18, x, y), "iris_blue", top(.408))
    m = Matrix.Translation((-.30, .20, .40)) @ _rot("Z", 35)
    b.rings([[m @ Vector((w * math.cos(t), y, z + h * math.sin(t))) for t in [2 * math.pi * i / 14 for i in range(14)]] for y, w, h, z in ((-.15, .04, .03, .07), (-.10, .09, .07, .065), (0, .115, .085, .07), (.10, .08, .06, .09), (.17, .015, .015, .15))], "mustard", W, level=0)
    b.ball(m @ Vector((0, -.09, .19)), .070, "mustard", W, 14, 10); b.ball(m @ Vector((0, -.165, .18)), (.035, .035, .014), "orange", W, 10, 6)
    for s in (1, -1): b.ball(m @ Vector((s * .032, -.145, .21)), .011, "ink", W, 8, 5)
    b.block((.42, -.28, .44), (.13, .26, .07), "red", .03, _rot("Z", 50)); b.block((.42, -.28, .50), (.08, .12, .06), "white", .015, _rot("Z", 50)); b.tube([(.42, -.28, .52), (.42, -.28, .60)], .018, "ink", W, 8, level=0)
    b.ball((.30, .35, .47), .11, "red", W, 18, 12)
    for i in range(6): a = i * 1.047; b.tube([(.30 + .112 * math.sin(p) * math.cos(a), .35 + .112 * math.sin(p) * math.sin(a), .47 + .112 * math.cos(p)) for p in (.1, .5, .9, 1.3, 1.57)], .009, "white", W, 5, level=0)


def trampoline(b):
    """3.4 m across, with a net."""
    ring(b, 1.62, .035, "steel", (0, 0, .74), None, 32, 8); b.turned([(1.30, .765), (1.30, .800), (1.64, .800), (1.66, .770)], "navy", 32); b.shape(circle(1.305, 32), "ink", top(.804)); b.shape(circle(.26, 24), "cream", top(.807)); b.shape(circle(.20, 24), "ink", top(.810))
    for i in range(6):
        a = i * math.pi / 3; c, s = math.cos(a), math.sin(a)
        b.tube([(1.62 * c, 1.62 * s, .74), (1.70 * c, 1.70 * s, .03)], .028, "steel", W, 8, level=0); b.tube([(1.66 * c, 1.66 * s, .70), (1.68 * c, 1.68 * s, 2.45)], .022, "steel", W, 8, level=0); b.tube([(1.665 * c, 1.665 * s, .84), (1.68 * c, 1.68 * s, 2.42)], .045, "mustard" if i % 2 else "red", W, 9, level=0); b.ball((1.68 * c, 1.68 * s, 2.47), .055, "navy", W, 10, 7)
        q = a + math.pi / 3
        b.tube([(1.70 * c, 1.70 * s, .035), (1.70 * math.cos(q), 1.70 * math.sin(q), .035)], .025, "steel", W, 7, level=0)
        for z in (.95, 1.45, 1.95, 2.40): b.tube([(1.68 * c, 1.68 * s, z), (1.68 * math.cos(q), 1.68 * math.sin(q), z)], .007, "ink", W, 4, level=0)
        for k in range(1, 9):
            t = k / 9; x, y = 1.67 * (c + (math.cos(q) - c) * t), 1.67 * (s + (math.sin(q) - s) * t)
            b.tube([(x, y, .80), (x, y, 2.40)], .006, "ink", W, 3, level=0)


def bbq_grill(b):
    """Kettle grill with the lid hung on its side."""
    for i in range(3):
        a = -1.57 + i * 2.094; b.tube([(.12 * math.cos(a), .12 * math.sin(a), .56), (.34 * math.cos(a), .34 * math.sin(a), .02)], .016, "steel", W, 8, level=0)
    b.turned([(.05, .52), (.17, .55), (.27, .64), (.30, .76), (.31, .80), (.285, .80), (.26, .74), (.004, .72)], "red_dark", 30); ring(b, .305, .016, "steel", (0, 0, .80), None, 30, 7)
    for i in range(26): a, r = i * 2.4, .25 * math.sqrt((i + .5) / 26); blob(b, (r * math.cos(a), r * math.sin(a), .745), .045, GLOW if i % 4 == 0 else "charcoal", i, .3, 7, 5)
    for i in range(9): x = -.24 + i * .06; l = math.sqrt(.285 ** 2 - x * x); b.tube([(x, -l, .815), (x, l, .815)], .006, "steel", W, 5, level=0)
    for i, x in enumerate((-.15, -.05)): b.tube([(x, -.13, .842), (x + .008, 0, .848), (x, .13, .842)], .024, "red_dark", W, 9, level=0); [b.ball((x, y, .842), .024, "red_dark", W, 9, 6) for y in (-.13, .13)]
    b.turned([(.062, .822), (.070, .835), (.060, .852), (.004, .856)], "brown", 16, (.11, -.08, 0)); b.turned([(.062, .822), (.070, .835), (.060, .852), (.004, .856)], "brown", 16, (.11, .10, 0))
    m = Matrix.Translation((-.42, .02, .72)) @ _rot("Y", -78)
    b.turned([(.30, 0), (.305, .03), (.26, .14), (.14, .21), (.004, .225)], "red", 28, (0, 0, 0), m); b.tube([m @ Vector(p) for p in ((-.07, 0, .21), (-.06, 0, .275), (.06, 0, .275), (.07, 0, .21))], .013, "wood", W, 8, level=0); b.tube([(-.30, 0, .79), (-.42, 0, .93), (-.43, 0, 1.0)], .010, "steel", W, 6, level=0)
    b.block((.53, 0, .78), (.40, .36, .03), "wood", .01); b.tube([(.30, 0, .77), (.70, 0, .77)], .012, "steel", W, 6, level=0)
    b.turned([(.03, .795), (.035, .81), (.030, .92), (.010, .97)], "red", 12, (.45, .08, 0)); b.turned([(.03, .795), (.035, .81), (.030, .92), (.010, .97)], "mustard", 12, (.56, .10, 0)); b.turned([(.09, .795), (.10, .808)], "white", 20, (.60, -.06, 0))
    b.tube([(.68, .16, .76), (.72, .17, .50)], .008, "steel", W, 6, level=0); b.block((.722, .172, .46), (.02, .07, .10), "steel", .005)
    [wheel(b, s * .325, .185, .075, .04, "steel", n=14) for s in (1, -1)]; b.tube([(-.32, .185, .075), (.32, .185, .075)], .010, "steel", W, 6, level=0)


# ------------------------------------------------------------------ the Treehouse Club
def tree_giant(b):
    """The club's tree, 14 m tall, with a door between its roots (at -Y), a lookout deck at 4.6 m and a hut nobody can reach."""
    n = 42
    def r(a, z, base):
        root = max(0.0, 1 - z / 2.2) ** 2
        return base * (1 + .05 * math.sin(a * 9 + z * .5) + .55 * root * max(0, math.cos(3.5 * (a + math.pi / 2) + math.pi)) ** 1.2 * 1.0 + .10 * math.sin(3 * a + z))
    prof = [(0, 1.72), (.25, 1.60), (.7, 1.52), (1.4, 1.46), (2.4, 1.36), (3.6, 1.26), (5.0, 1.16), (6.4, 1.05), (7.8, .85), (9.4, .45)]
    b.rings([[(r(a, z, q) * math.cos(a) + .10 * math.sin(z * .6), r(a, z, q) * math.sin(a), z) for a in [2 * math.pi * i / n for i in range(n)]] for z, q in prof], "brown", W, level=0)
    for i, (a, l, z0, z1) in enumerate(((.3, 4.0, 5.6, 8.0), (1.5, 3.6, 6.2, 8.8), (2.7, 4.2, 5.4, 7.6), (3.8, 3.8, 6.4, 8.6), (5.2, 4.0, 5.8, 8.2))):
        c, s = math.cos(a), math.sin(a); b.tube([(c * .5, s * .5, z0 - .6), (c * 1.6, s * 1.6, z0 + .3), (c * l * .75, s * l * .75, (z0 + z1) / 2 + .2), (c * l, s * l, z1)], [.42, .34, .24, .14], "brown", W, 10, level=0)
    for i, (x, y, z, q) in enumerate(((0, 0, 11.4, 3.1), (3.4, .9, 9.2, 2.3), (-3.5, 1.4, 9.0, 2.4), (1.2, 3.6, 9.6, 2.3), (-2.7, -2.3, 9.7, 2.2), (2.6, -2.8, 9.9, 2.2), (-.8, 3.0, 11.0, 2.1), (.2, -1.6, 12.2, 2.0))):
        crown(b, (x, y, z), q, "leaf" if i % 2 == 0 else "leaf_dark", i * 13, .14, 18, 11, .78)
    # The round door
    b.turned([(.78, -.20), (.82, -.16), (.82, .60)], "wood_dark", 30, (0, -1.50, .92), AY @ _rot("X", 180)); b.turned([(.70, .55), (.70, .635), (.68, .65)], "red", 30, (0, -1.50, .92), AY @ _rot("X", 180))
    for x in (-.35, 0, .35): b.plain((x, -2.152, .92), (.016, .012, 1.22 if x == 0 else 1.0), "red_dark")
    b.block((0, -2.18, 1.28), (.52, .03, .17), "cream", .006); b.text("KNOCK TWICE", .066, "ink", front(-2.197, 0, 1.28), 1); b.ball((.50, -2.18, .90), .045, "gold", W, 12, 8)
    b.tube([(.92, -1.55, 1.70), (.95, -2.05, 1.90), (.95, -2.15, 1.86)], .025, "ink", W, 7, level=0); b.block((.95, -2.15, 1.70), (.15, .15, .22), GLOW, .03); b.turned([(.12, 1.80), (.03, 1.88)], "ink", 12, (.95, -2.15, 0))
    # The deck, its railing and the hut
    b.turned([(1.0, 4.55), (2.85, 4.55), (2.90, 4.60), (2.90, 4.68), (2.85, 4.72), (1.0, 4.72)], "wood", 24)
    for i in range(12):
        a = i * math.pi / 6; c, s = math.cos(a), math.sin(a)
        if i % 2 == 0: b.tube([(1.15 * c, 1.15 * s, 3.4), (2.55 * c, 2.55 * s, 4.56)], .085, "wood_dark", W, 7, level=0)
        b.tube([(2.75 * c, 2.75 * s, 4.70), (2.75 * c, 2.75 * s, 5.65)], .050, "wood_dark", W, 7, level=0)
    for z in (5.15, 5.58): b.tube([(2.75 * math.cos(a), 2.75 * math.sin(a), z - .06 * abs(math.sin(a * 6))) for a in [2 * math.pi * i / 48 for i in range(49)]], .030, "tan", W, 5, level=0)
    h = Matrix.Translation((-1.35, -1.55, 0)) @ _rot("Z", -40)
    for i in range(6): b.block(h @ Vector((-.75 + i * .30, 0, 5.55)), (.29, 1.35, 1.70 - .06 * (i % 2)), ("wood", "tan", "wood")[i % 3], .02, _rot("Z", -40))
    for s in (1, -1): b.block(h @ Vector((s * .52, 0, 6.68)), (1.30, 1.80, .08), "red_dark", .02, _rot("Z", -40) @ _rot("Y", s * 34))
    b.rings([[h @ Vector((x, y, z)) for x, z in ((-.86, 6.36), (.86, 6.36), (0, 6.95))] for y in (-.64, .64)], "tan", W, level=0)
    b.block(h @ Vector((0, -.68, 5.62)), (.60, .03, .60), "cream", .01, _rot("Z", -40)); b.block(h @ Vector((0, -.70, 5.62)), (.50, .02, .50), GLOW, .005, _rot("Z", -40)); b.block(h @ Vector((0, -.715, 5.62)), (.03, .02, .52), "cream", .004, _rot("Z", -40)); b.block(h @ Vector((0, -.715, 5.62)), (.52, .02, .03), "cream", .004, _rot("Z", -40))
    p = Vector((.45, -2.72, 5.7)); b.tube([(p.x, p.y, 4.65), (p.x, p.y, p.z + 1.3)], .025, "wood", W, 7, level=0); b.sheet([[((p.x + u * .85, p.y - .06 * math.sin(u * 5), p.z + 1.25 - v * .5), (0, -1, 0)) for u in (0, .25, .5, .75, 1)] for v in (0, .5, 1)], "ink", .010); b.sheet([[((p.x + u * .85, p.y - .06 * math.sin(u * 5), p.z + 1.25 - v * .5), (0, 1, 0)) for u in (0, .25, .5, .75, 1)] for v in (0, .5, 1)], "ink", .010)
    b.shape(circle(.13, 16), "tan", lambda x, z, o=0: (p.x + .42 + x, p.y - .065 - .03 * math.sin(2) - o, p.z + 1.02 + z)); b.shape(circle(.13, 16), "tan", lambda x, z, o=0: (p.x + .42 - x, p.y + .03 + o, p.z + 1.02 + z))
    # Rope ladder and a bucket on a rope
    for s in (1, -1): b.tube([(1.55 + s * .20, -2.55, 5.5), (1.58 + s * .20, -2.82, 4.70), (1.58 + s * .20, -2.86, 2.2), (1.56 + s * .20, -2.80, .45)], .018, "tan", W, 6, level=0)
    for i in range(11): b.tube([(1.34, -2.845, .62 + i * .38), (1.82, -2.845, .62 + i * .38)], .024, "wood", W, 7, level=0)
    b.tube([(2.3, 2.0, 5.6), (2.3, 2.0, 2.25)], .012, "tan", W, 5, level=0); b.turned([(.13, 1.80), (.18, 2.12), (.165, 2.12), (.12, 1.84)], "steel", 16, (2.3, 2.0, 0)); b.tube([(2.13, 2.0, 2.11), (2.18, 2.0, 2.24), (2.3, 2.0, 2.28), (2.42, 2.0, 2.24), (2.47, 2.0, 2.11)], .010, "steel", W, 5, level=0)


def tyre_swing(b):
    """Log frame, 3.4 m along X, with a tyre and a plank on ropes."""
    b.tube([(-1.75, 0, 2.75), (1.75, 0, 2.75)], .085, "brown", W, 12, level=0)
    for s in (1, -1):
        for t in (1, -1): b.tube([(s * 1.45, -t * .10, 2.95), (s * 1.62, t * .85, 0)], .070, "brown", W, 10, level=0)
        ring(b, .11, .022, "tan", (s * 1.48, 0, 2.75), AX, 16, 6); b.tube([(s * 1.55, -.50, 1.12), (s * 1.55, .50, 1.12)], .045, "brown", W, 9, level=0)
        b.shape(circle(.084, 12), "tan", side(s * 1.752, s, 0, 2.75))
    ring(b, .27, .115, "ink", (-.72, 0, .82), _rot("X", 90) , 28, 12); ring(b, .27, .118, "charcoal", (-.72, 0, .82), _rot("X", 90), 28, 12, .35)
    b.tube([(-.72, 0, 1.18), (-.72, 0, 2.72)], .016, "tan", W, 7, level=0); ring(b, .10, .020, "tan", (-.72, 0, 2.75), AX, 16, 6); ring(b, .115, .018, "tan", (-.72, 0, 1.10), AX, 16, 6)
    m = _rot("X", 9)
    for s in (1, -1): b.tube([(.72 + s * .24, 0, 2.70), (.72 + s * .24, .30, .55)], .014, "tan", W, 7, level=0); ring(b, .10, .020, "tan", (.72 + s * .24, 0, 2.75), AX, 16, 6); b.ball((.72 + s * .24, .305, .505), .030, "tan", W, 8, 6)
    b.block((.72, .30, .545), (.64, .24, .045), "red", .012, m)


def pillow_fort(b):
    """A patchwork blanket over a washing line, open at the front, 2.6 m wide and just high enough to crouch in."""
    ys = [-1.05 + 2.1 * i / 10 for i in range(11)]
    def line(y): return 1.52 - .10 * (1 - (y / 1.05) ** 2)
    def out(y, t, off):
        k = abs(t); side_ = 1 if t > 0 else -1
        x = side_ * (1.22 * k ** 1.15 + .05 * math.sin(y * 7 + t * 5) * k); z = line(y) * (1 - k) + .16 * k * (1 - k) * -2 + .02
        return (x * (1 - off * .02) if k else 0, y, max(.012, z - off * .022 * (1 - k)) if k < 1 else .012)
    ts = [-1, -.8, -.6, -.4, -.2, 0, .2, .4, .6, .8, 1]
    cs = ("red", "mustard", "teal", "cream", "maroon", "denim", "orange")
    b.rings([[out(y, t, 0) for t in ts] + [out(y, t, 1) for t in ts[::-1][1:-1]] for y in ys], lambda i, j: cs[((i // 2) * 3 + (j if j < 10 else 19 - j) // 2 * 5) % 7], W, caps=(True, True), level=0)
    for y in (-1.12, 1.12):
        for s in (1, -1): b.tube([(s * 1.05, y, 0), (-s * .07, y, 1.62)], .022, "wood", W, 8, level=0)
    b.tube([(0, -1.16, 1.53), (0, 0, 1.42), (0, 1.16, 1.53)], .013, "tan", W, 6, level=0)
    b.block((0, .05, .07), (1.75, 1.9, .12), "navy", .05)
    for x, y, z, t, c in ((-.45, .80, .22, 8, "cream"), (.42, .78, .22, -12, "red"), (-.95, -1.25, .13, 24, "mustard"), (1.02, -1.28, .13, -18, "teal"), (1.10, -1.24, .33, 14, "cream"), (.02, .86, .40, 3, "teal")):
        b.block((x, y, z), (.62, .44, .19), c, .08, _rot("Z", t) @ _rot("X", 10))
    for i in range(9): p = out(-1.05, -.8 + i * .2, 0); b.ball((p[0] * .97, -1.075, p[2] - .02), .032, GLOW, W, 8, 6)
    b.block((-1.18, -1.42, .42), (.62, .04, .42), "wood", .01, _rot("X", -16)); b.text("KEEP", .15, "red_dark", lambda x, z, o=0: (-1.18 + x, -1.446 + (z + .09) * .287, .51 + z * .96), 1); b.text("OUT!!", .15, "red_dark", lambda x, z, o=0: (-1.18 + x, -1.446 + (z - .09) * .287, .33 + z * .96), 1)
    b.turned([(.05, .14), (.055, .15), (.05, .34)], "red", 14, (.10, -.45, 0)); b.turned([(.052, .34), (.08, .40), (.08, .42)], GLOW, 14, (.10, -.45, 0))


def soapbox_cart(b):
    """Home-made racer, along Y, nose at -Y, 1.9 m long."""
    b.block((0, 0, .32), (.34, 1.90, .05), "wood", .012); b.block((0, -.68, .275), (.95, .10, .06), "wood_dark", .012); b.block((0, .60, .30), (.95, .10, .06), "wood_dark", .012)
    def spokes(x, y, q):
        ring(b, q - .02, .024, "ink", (x, y, q), AX, 24, 8); b.turned([(.035, -.045), (.035, .045)], "steel", 12, (x, y, q), AX)
        for i in range(8): a = i * math.pi / 4; b.tube([(x, y, q), (x, y + (q - .03) * math.cos(a), q + (q - .03) * math.sin(a))], .007, "steel", W, 5, level=0)
    for s in (1, -1): spokes(s * .52, -.68, .21); spokes(s * .52, .60, .27); b.tube([(0, .60, .27), (s * .55, .60, .27)], .014, "steel", W, 7, level=0); b.tube([(0, -.68, .215), (s * .55, -.68, .215)], .014, "steel", W, 7, level=0)
    # Crate for a seat, half a barrel for a bonnet
    for z in (.42, .54, .66):
        for s in (1, -1): b.block((s * .27, .42, z), (.03, .62, .10), "tan", .008)
        b.block((0, .74, z), (.57, .03, .10), "tan", .008)
    b.block((0, .78, .82), (.57, .035, .16), "tan", .008, _rot("X", -8)); b.block((0, .40, .39), (.50, .60, .08), "red", .03)
    for s in (1, -1):
        for y in (.13, .71): b.block((s * .245, y, .55), (.04, .04, .36), "wood_dark", .008)
        b.shape(circle(.13, 22), "cream", side(s * .2865, s, .42, .55)); b.text("1", .20, "red_dark", lambda y, z, o=0, s=s: (s * .2885, .42 + s * y, .55 + z), 1)
    b.rings([[(q * math.cos(t), y, .34 + q * 1.15 * math.sin(t)) for t in [math.pi * i / 12 for i in range(13)]] for y, q in ((-.98, .13), (-.94, .19), (-.60, .25), (-.22, .28), (-.18, .27))], lambda i, j: "teal" if j in (3, 4, 7, 8) else "mustard", W, level=0)
    for y, q in ((-.80, .222), (-.36, .270)): b.tube([((q + .006) * math.cos(t), y, .34 + (q + .006) * 1.15 * math.sin(t)) for t in [math.pi * i / 12 for i in range(13)]], .012, "steel", W, 5, level=0)
    b.turned([(.055, 0), (.06, .02), (.06, .06), (.004, .07)], GLOW, 16, (0, -.965, .43), _rot("X", 90)); b.turned([(.045, -.02), (.065, -.02), (.068, .055), (.058, .055)], "steel", 16, (0, -.965, .43), _rot("X", 90))
    for s in (1, -1): b.tube([(s * .36, -.68, .31), (s * .33, -.40, .52), (s * .12, .02, .70)], .011, "tan", W, 6, level=0)
    b.tube([(-.15, .02, .70), (.15, .02, .70)], .020, "wood", W, 9, level=0); b.tube([(.36, .30, .28), (.38, .20, .74)], .018, "wood_dark", W, 8, level=0); b.ball((.38, .20, .76), .032, "red", W, 10, 7)
    b.tube([(-.24, .78, .50), (-.25, .86, 1.62)], .012, "wood", W, 7, level=0)
    for d in (1, -1): b.sheet([[((-.25 + .03 * math.sin(u * 5), .86 + u * .46, 1.60 - v * .30), (d, 0, 0)) for u in (0, .33, .66, 1)] for v in (0, 1)], "red", .008)
    b.turned([(.12, 0), (.16, .22), (.17, .23), (.16, .23), (.115, .02)], "steel", 18, (.05, .97, .30)); b.block((0, .95, .33), (.34, .20, .03), "wood", .008)


def spool_table(b):
    """A cable drum with the club's treasure map on it. The top is at 0.74."""
    b.turned([(.70, .67), (.72, .68), (.72, .73), (.70, .74)], "wood", 34); b.turned([(.70, 0), (.72, .01), (.72, .06), (.70, .07)], "wood", 34)
    for i in range(14): a = i * 2 * math.pi / 14; b.block((.33 * math.cos(a), .33 * math.sin(a), .37), (.05, .145, .62), "wood_dark" if i % 2 else "tan", .010, Matrix.Rotation(a, 4, "Z"))
    for x in (-.42, -.21, 0, .21, .42): b.plain((x, 0, .7405), (.010, 2 * math.sqrt(.69 ** 2 - x * x), .003), "wood_dark")
    for i in range(6): a = i * 1.047 + .3; b.ball((.58 * math.cos(a), .58 * math.sin(a), .741), (.022, .022, .010), "steel", W, 9, 5)
    m = top(.7445, .02, .27, .25); b.shape([(-.30, -.17), (.28, -.19), (.31, .18), (-.28, .20)], "cream", m)
    for i in range(6): b.shape([(-.22 + i * .07, -.08 + .05 * math.sin(i * 1.4)), (-.185 + i * .07, -.085 + .05 * math.sin(i * 1.4)), (-.185 + i * .07, -.070 + .05 * math.sin(i * 1.4)), (-.22 + i * .07, -.065 + .05 * math.sin(i * 1.4))], "brown", raise_by(m, .002))
    for t in (.785, -.785): b.shape([(.20 + math.cos(t) * u - math.sin(t) * v, .06 + math.sin(t) * u + math.cos(t) * v) for u, v in ((-.05, -.012), (.05, -.012), (.05, .012), (-.05, .012))], "red", raise_by(m, .003 if t > 0 else .004))
    b.turned([(.045, .74), (.050, .75), (.045, .84), (.004, .845)], "cream", 14, (-.48, .20, 0)); b.turned([(.014, .845), (.016, .87), (.002, .905)], GLOW, 8, (-.48, .20, 0))


PROPS["tree_giant"] = (tree_giant, ())
for _n, _f in (("lemonade_stand", lemonade_stand), ("pedal_car", pedal_car), ("paddling_pool", paddling_pool), ("trampoline", trampoline), ("bbq_grill", bbq_grill),
               ("tyre_swing", tyre_swing), ("pillow_fort", pillow_fort), ("soapbox_cart", soapbox_cart), ("spool_table", spool_table)):
    PROPS[_n] = (_f, ())
PROPS["sign_lane"] = (lambda b: signpost(b, ("MAPLE LANE", "SLOW DOWN", "KIDS AT WORK"), "mustard", "ink"), ()); PROPS["sign_club"] = (lambda b: signpost(b, ("SECRET CLUB", "NO GROWN-UPS", "GO AWAY MUM"), "red", "cream"), ())


# ------------------------------------------------------------------ Crumbly School
def school_bus(b):
    """7.6 m along Y, nose at -Y, 2.9 m tall."""
    extrude(b, [(-2.42, .62), (-2.42, 1.42), (-2.30, 2.62), (-2.12, 2.80), (3.62, 2.80), (3.78, 2.62), (3.80, .62)], -1.14, 1.14, "mustard", .09)
    extrude(b, [(-3.62, .62), (-3.72, 1.05), (-3.60, 1.34), (-2.35, 1.52), (-2.35, .62)], -.88, .88, "mustard", .08); b.plain((0, .1, .58), (1.9, 7.2, .22), "ink")
    for s in (1, -1):
        extrude(b, [(-3.52, .62), (-3.46, .92), (-3.16, 1.10), (-2.66, 1.10), (-2.38, .92), (-2.34, .62)], s * .98 - .17, s * .98 + .17, "ink", .05)
        for y in (-2.92, 1.95): wheel(b, s * .97, y, .47, .28, "steel", n=26)
        g = lambda y, z, o=0, s=s: (s * (1.1405 + o), y, z)
        b.shape([(1.95 + .60 * math.cos(a), .62 + .56 * math.sin(a)) for a in [math.pi * i / 14 for i in range(15)]], "ink", raise_by(g, .001))
        for z in (.94, 1.36): b.plain((s * 1.145, .70, z), (.03, 6.1, .05), "ink")
        b.plain((s * 1.145, .70, 1.15), (.02, 6.1, .02), "ink")
        for i in range(6):
            y = -1.20 + i * .86
            b.plain((s * 1.143, y, 1.94), (.03, .74, .70), "ink"); b.plain((s * 1.150, y, 1.95), (.024, .64, .60), "iris_blue"); b.plain((s * 1.158, y, 1.97), (.012, .66, .03), "ink")
        b.text("SCHOOL BUS", .32, "ink", lambda y, z, s=s: (s * 1.149, .95 + s * y, 2.52 + z), 1)
        b.block((s * .60, -3.72, 1.00), (.34, .08, .24), "ink", .03); b.ball((s * .60, -3.745, 1.00), (.10, .035, .10), GLOW, W, 16, 9); b.block((s * .85, -3.66, 1.18), (.10, .06, .09), "orange", .02)
        b.block((s * .88, 3.79, 1.10), (.20, .05, .30), "red", .02); b.block((s * .88, 3.79, 1.42), (.20, .05, .14), "orange", .02)
        for x, c in ((.62, "red"), (.90, "orange")): b.ball((s * x, -2.26, 2.66), (.085, .06, .085), c, W, 12, 8); b.ball((s * x, 3.75, 2.66), (.085, .06, .085), c, W, 12, 8)
        b.tube([(s * .80, -3.30, 1.25), (s * 1.06, -3.38, 1.62)], .014, "ink", W, 6, level=0); b.turned([(.10, -.02), (.115, 0), (.10, .02)], "ink", 16, (s * 1.07, -3.38, 1.68), AY)
        b.tube([(s * 1.05, -2.36, 2.30), (s * 1.32, -2.56, 2.24), (s * 1.32, -2.56, 1.70)], .014, "ink", W, 6, level=0); b.block((s * 1.32, -2.56, 1.88), (.20, .05, .38), "ink", .02)
        # Windscreen halves lie on the slope
        b.shape([(s * .05, 1.52), (s * .98, 1.52), (s * .94, 2.40), (s * .05, 2.40)], "ink", lambda x, z, o=0: (x, -2.42 + (z - 1.42) * .10 - .012 - o, z)); b.shape([(s * .11, 1.58), (s * .91, 1.58), (s * .88, 2.34), (s * .11, 2.34)], "iris_blue", lambda x, z, o=0: (x, -2.42 + (z - 1.42) * .10 - .016 - o, z))
    b.text("SCHOOL BUS", .20, "ink", lambda x, z, o=0: (x, -2.42 + (1.09 + z) * .10 - .016 - o, 2.51 + z), 1); b.text("SCHOOL BUS", .26, "ink", back(3.795, 0, 2.42), 1)
    b.block((0, -3.70, 1.02), (.70, .06, .30), "charcoal", .02)
    for i in range(5): b.plain((0, -3.735, .91 + i * .055), (.62, .012, .022), "steel")
    b.block((0, -3.80, .60), (2.06, .16, .26), "ink", .05); b.block((0, 3.86, .60), (2.20, .16, .26), "ink", .05); b.block((0, -3.885, .62), (.42, .012, .13), "cream", .004); b.text("LATE 1", .09, "ink", front(-3.893, 0, .62), 1)
    # Back door, front door on its right, stop sign on its left
    b.block((0, 3.795, 1.45), (.86, .03, 1.50), "mustard", .012); b.block((0, 3.812, 1.78), (.66, .02, .60), "iris_blue", .008); b.block((-.33, 3.83, 1.30), (.05, .05, .20), "ink", .012); b.plain((0, 3.812, 1.05), (.66, .010, .03), "ink")
    b.block((-1.143, -1.93, 1.50), (.04, .66, 1.72), "ink", .012)
    for y in (-2.085, -1.775): b.block((-1.158, y, 1.52), (.03, .26, 1.54), "iris_blue", .010)
    b.block((-1.10, -1.93, .50), (.30, .66, .10), "ink", .02)
    b.tube([(1.14, -1.86, 1.62), (1.42, -1.98, 1.62)], .020, "ink", W, 7, level=0)
    p = [(.26 * math.cos(math.pi / 8 + i * math.pi / 4), .26 * math.sin(math.pi / 8 + i * math.pi / 4)) for i in range(8)]
    b.rings([[(1.62 + x, -1.985 + d, 1.62 + z) for x, z in p] for d in (-.012, .012)], "red", W, level=0); b.text("STOP", .17, "white", front(-1.999, 1.62, 1.62), 1); b.text("STOP", .17, "white", back(-1.971, 1.62, 1.62), 1)
    for y in (-.9, 1.2): b.block((0, y, 2.82), (.70, .62, .07), "cream", .025)


def lockers(b):
    """Four school lockers, 1.6 m wide. One does not close any more."""
    b.block((0, .02, .05), (1.58, .40, .10), "charcoal", .01); b.block((0, .015, 1.02), (1.62, .45, 1.86), "steel", .012); b.block((0, .0, 1.975), (1.66, .50, .05), "charcoal", .012)
    for i, c in enumerate(("red", "teal", "mustard", "teal")):
        x = -.60 + i * .40
        if i == 2:          # ajar
            b.block((x, -.213, 1.02), (.36, .012, 1.78), "ink", .004); m = Matrix.Translation((x - .18, -.215, 1.02)) @ _rot("Z", -68)
            b.block(m @ Vector((.18, -.008, 0)), (.36, .020, 1.78), c, .006, _rot("Z", -68)); b.block((x + .02, -.228, .30), (.26, .05, .10), "denim", .02); b.block((x + .02, -.232, .42), (.22, .05, .12), "red", .02, _rot("Y", 8)); b.block((x, -.222, 1.36), (.35, .03, .02), "steel", .004)
            for k, q in enumerate(("teal", "red", "cream", "maroon")): b.block((x - .10 + k * .055, -.225, 1.48 - .01 * k), (.045, .04, .22 - .02 * k), q, .006)
            f = lambda u, v, o=0, m=m: tuple(m @ Vector((.18 - u, .003 + o, v))); b.shape(circle(.085, 20, 0, .30), "tan", f); b.shape(circle(.030, 14, 0, .30), "mustard", raise_by(f, .002)); b.shape([(-.10, -.10), (.10, -.10), (.10, .12), (-.10, .12)], "cream", f); b.text("YUM", .08, "red", raise_by(f, .002), 1)
            continue
        b.block((x, -.218, 1.02), (.375, .024, 1.80), c, .008)
        for z in (1.62, 1.68, 1.74, .22, .28): b.plain((x, -.2315, z), (.20, .006, .022), "ink")
        b.block((x + .13, -.238, 1.05), (.035, .025, .14), "steel", .008); b.block((x, -.232, 1.46), (.10, .008, .06), "cream", .002); b.text(str(14 + i), .05, "ink", front(-.238, x, 1.46), 1)
        if i != 1: b.turned([(.032, -.014), (.032, .014)], "gold", 14, (x + .13, -.262, .95), AY); b.tube([(x + .112, -.262, .97), (x + .112, -.262, 1.005), (x + .148, -.262, 1.005), (x + .148, -.262, .97)], .006, "steel", W, 5, level=0)
    b.shape(burst(.07, 5, .45), "mustard", front(-.2315, -.60, 1.25)); b.shape(circle(.06, 16), "cream", front(-.2315, -.22, .75)); b.text("NO!", .055, "red_dark", front(-.2335, -.22, .75), 1)
    b.block((.52, 0, 2.09), (.40, .32, .18), "card", .01); b.ball((-.42, .02, 2.12), .12, "orange", W, 18, 12); ring(b, .121, .004, "ink", (-.42, .02, 2.12), _rot("X", 30), 22, 5)


def school_desk(b):
    """Desk with its chair. The pupil sits behind it and looks towards -Y."""
    b.block((0, -.18, .72), (.68, .48, .04), "wood", .014); b.block((0, -.18, .63), (.58, .40, .13), "steel", .02)
    for s in (1, -1):
        b.tube([(s * .29, -.40, .018), (s * .29, .02, .018)], .018, "teal", W, 8, level=0); b.tube([(s * .29, -.18, .018), (s * .27, -.18, .60)], .018, "teal", W, 8, level=0); b.tube([(s * .28, -.18, .30), (s * .20, .34, .32)], .015, "teal", W, 8, level=0); b.tube([(s * .21, .12, .018), (s * .21, .58, .018)], .018, "teal", W, 8, level=0); b.tube([(s * .21, .34, .018), (s * .18, .36, .44)], .018, "teal", W, 8, level=0); b.tube([(s * .16, .48, .44), (s * .16, .55, .82)], .015, "teal", W, 8, level=0)
    b.block((0, .36, .455), (.42, .38, .035), "orange", .014); b.block((0, .535, .72), (.40, .03, .22), "orange", .012, _rot("X", -8))
    b.block((-.12, -.20, .752), (.17, .24, .022), "red", .005, _rot("Z", 12)); b.block((-.11, -.20, .770), (.15, .20, .014), "cream", .004, _rot("Z", -6)); b.ball((.22, -.28, .775), (.040, .040, .037), "red", W, 14, 9); b.tube([(.22, -.28, .805), (.23, -.28, .835)], .005, "brown", W, 5, level=0)
    b.tube([(.04, -.10, .747), (.24, -.13, .747)], .007, "mustard", W, 6, level=0); b.ball((.02, .30, .487), (.05, .05, .012), "lip1", W, 10, 5)


def hoop_stand(b):
    """Basketball hoop on a weighted base, rim at 2.6 m, towards -Y."""
    b.block((0, .55, .16), (.95, .75, .28), "navy", .07); b.block((0, .30, .06), (.70, .50, .10), "charcoal", .03)
    for s in (1, -1): b.turned([(.08, -.03), (.08, .03)], "ink", 16, (s * .40, .92, .08), AX)
    b.tube([(0, .60, .25), (0, .50, 1.6), (0, .34, 2.62)], .055, "steel", W, 12, level=0); b.tube([(0, .34, 2.60), (0, .04, 2.92)], .035, "steel", W, 8, level=0); b.tube([(0, .42, 2.10), (0, .04, 2.70)], .025, "steel", W, 8, level=0)
    b.block((0, 0, 2.98), (1.50, .05, 1.0), "white", .012); b.block((0, -.02, 2.98), (1.42, .04, .92), "cream", .006)
    for x, z, w, h in ((0, 3.42, 1.36, .05), (0, 2.54, 1.36, .05), (.66, 2.98, .05, .92), (-.66, 2.98, .05, .92), (0, 3.10, .54, .04), (0, 2.74, .54, .04), (.25, 2.92, .04, .40), (-.25, 2.92, .04, .40)): b.plain((x, -.0425, z), (w, .008, h), "red" if abs(z - 2.98) > .3 or abs(x) > .5 else "ink")
    b.block((0, -.08, 2.62), (.18, .12, .10), "orange", .02); ring(b, .23, .014, "orange", (0, -.36, 2.62), None, 28, 8)
    for i in range(12):
        a = i * math.pi / 6
        for d in (1, -1): b.tube([(.228 * math.cos(a), -.36 + .228 * math.sin(a), 2.61), (.18 * math.cos(a + d * .26), -.36 + .18 * math.sin(a + d * .26), 2.40), (.13 * math.cos(a + d * .52), -.36 + .13 * math.sin(a + d * .52), 2.18)], .0055, "white", W, 4, level=0)


def blackboard(b):
    """3.4 x 1.5 m, centred; the wall is y = 0."""
    b.block((0, -.025, 0), (3.26, .04, 1.36), "leaf_dark", .006); b.block((0, -.08, -.76), (3.0, .12, .035), "wood_dark", .01)
    for s in (1, -1): b.block((s * 1.66, -.035, 0), (.08, .07, 1.52), "wood", .015); b.block((0, -.035, s * .72), (3.40, .07, .08), "wood", .015)
    f = front(-.0465)
    b.text("2 + 2", .36, "white", front(-.0465, -.98, .32), 1); [b.plain((-.42, -.048, .32 + q), (.17, .004, .04), "white") for q in (.05, -.05)]; b.text("PIE", .36, "white", front(-.0465, .02, .32), 1); b.text("LUNCH: CUPCAKES", .17, "mustard", front(-.0465, -.52, -.06), 1); b.text("I WILL NOT STEAL SNACKS", .095, "cream", front(-.0465, -.52, -.32), 1); b.text("I WILL NOT STEAL SN", .095, "cream", front(-.0465, -.62, -.48), 1)
    b.tube([f(1.08 + .33 * math.cos(a), .20 + .33 * math.sin(a), .003) for a in [2 * math.pi * i / 30 for i in range(31)]], .009, "white", W, 5, level=0); b.tube([f(1.08 + .12 * math.cos(a), .20 + .12 * math.sin(a), .003) for a in [2 * math.pi * i / 18 for i in range(19)]], .008, "white", W, 5, level=0)
    for i in range(10): a = i * .628; x, z, d = 1.08 + .22 * math.cos(a), .20 + .22 * math.sin(a), a * 2.7; b.tube([f(x - .025 * math.cos(d), z - .025 * math.sin(d), .003), f(x + .025 * math.cos(d), z + .025 * math.sin(d), .003)], .008, ("red", "mustard", "shirt_blue")[i % 3], W, 5, level=0)
    b.text("100% OF 1 DONUT", .10, "white", front(-.0465, 1.05, -.30), 1); b.block((-.9, -.09, -.715), (.20, .07, .055), "tan", .015); b.block((-.9, -.09, -.735), (.20, .07, .02), "ink", .006)
    for i, c in enumerate(("white", "mustard", "red", "shirt_blue")): b.tube([(.3 + i * .14, -.09, -.732), (.38 + i * .14, -.10 + .01 * i, -.732)], .010, c, W, 7, level=0)


def play_slide(b):
    """Climbing tower with a slide towards -Y; 4 m long in all."""
    for sx in (1, -1):
        for sy in (.30, 1.50): b.block((sx * .58, sy, 1.42), (.10, .10, 2.84), "wood", .02)
        b.block((sx * .58, .90, 1.80), (.05, 1.12, .55), "teal", .015); b.block((sx * .58, .90, 1.82), (.06, .50, .22), "mustard", .015)
        b.block((sx * .40, .90, 3.05), (1.05, 1.62, .06), "red", .015, _rot("Y", sx * 38)); b.tube([(sx * .35, 1.62, 0), (sx * .35, 1.58, 2.15)], .025, "red", W, 9, level=0)
    b.block((0, .90, 1.44), (1.24, 1.34, .08), "wood", .015)
    for i in range(5): b.tube([(-.35, 1.61, .28 + i * .28), (.35, 1.61, .28 + i * .28)], .022, "mustard", W, 8, level=0)
    path = [(.30, 1.47), (.05, 1.42), (-.35, 1.10), (-.90, .66), (-1.45, .32), (-1.90, .20), (-2.25, .20)]
    b.rings([[(x, y, z + h) for x, h in ((-.30, 0), (.30, 0), (.33, .22), (.29, .22), (.26, .03), (-.26, .03), (-.29, .22), (-.33, .22))] for y, z in path], "mustard", W, level=0)
    for s in (1, -1): b.tube([(s * .31, y, z + .22) for y, z in path], .025, "orange", W, 8, level=0); b.block((s * .24, -1.95, .10), (.06, .06, .20), "steel", .01); b.block((s * .24, -.90, .33), (.06, .06, .66), "steel", .01)
    b.turned([(.16, 0), (.16, .03)], "red", 18, (0, 1.535, 2.0), AY); b.block((0, 1.55, 2.36), (1.16, .05, .16), "teal", .012)


# ------------------------------------------------------------------ Bubbles Laundromat
def washers(b):
    """Three front loaders in a row, 2.16 m wide, 1.2 m tall."""
    for i in range(3):
        x = -.72 + i * .72
        b.block((x, .02, .52), (.70, .68, .92), "white", .030); b.plain((x, .02, .035), (.62, .60, .07), "ink"); b.block((x, .02, 1.08), (.70, .66, .20), "teal", .025); b.block((x, .02, 1.19), (.71, .68, .025), "steel", .008)
        ring(b, .225, .032, "steel", (x, -.330, .50), _rot("X", 90), 30, 9); b.turned([(.205, 0), (.150, .055), (.06, .075), (.004, .078)], "iris_blue" if i != 1 else "ink", 24, (x, -.325, .50), _rot("X", 90))
        for k in range(5 if i != 1 else 2): a = k * 1.9 + i; b.ball((x + .10 * math.cos(a), -.362, .46 + .07 * math.sin(a)), (.075, .042, .055), ("red", "mustard", "cream", "maroon", "shirt_blue")[(k + i) % 5], W, 9, 6, Matrix.Rotation(a, 4, "Y"))
        b.block((x + .245, -.352, .50), (.035, .035, .11), "charcoal", .010); b.block((x - .19, -.320, .885), (.24, .012, .075), "cream", .005); b.block((x - .19, -.328, .885), (.08, .012, .018), "steel", .004)
        b.turned([(.045, 0), (.040, .035), (.004, .038)], "cream", 18, (x - .20, -.312, 1.08), _rot("X", 90)); b.block((x + .04, -.315, 1.085), (.20, .012, .07), "ink", .004); b.text(("24", "OOPS", "7")[i], .055, "mustard", front(-.3225, x + .04, 1.085), 1)
        b.block((x + .25, -.325, 1.08), (.10, .04, .13), "steel", .010); b.plain((x + .25, -.347, 1.10), (.010, .006, .05), "ink"); b.text(str(i + 1), .11, "red", front(-.3205, x + .24, .885), 1)
    b.turned([(.055, 1.20), (.06, 1.21), (.06, 1.40), (.045, 1.43)], "orange", 14, (-.90, .10, 0)); b.turned([(.035, 1.43), (.035, 1.47)], "white", 12, (-.90, .10, 0)); b.block((.45, .12, 1.30), (.22, .11, .20), "red", .012); b.text("SUDS", .075, "white", front(.0635, .45, 1.30), 1)


DRYER_OPEN = ((0, 1), (1, 0), (2, 1))          # column, level: these doors hang open


def dryer_bank(b):
    """Six dryers, 2.46 m wide and 2.2 m tall. The open drums have their middle at 0.72 and 1.60; things in them stand at 0.445 and 1.325."""
    b.plain((0, .02, .145), (2.38, .72, .29), "ink"); b.block((0, .02, 2.13), (2.46, .84, .12), "maroon", .02); b.text("DRYERS", .11, "cream", front(-.402, -.72, 2.13), 1); b.text("NO SWEETS INSIDE", .075, "mustard", front(-.402, .45, 2.13), 1)
    for s in (1, -1): b.block((s * 1.215, .02, 1.09), (.03, .80, 1.96), "maroon", .008)
    for i in range(3):
        for j in range(2):
            x, z, n = -.80 + i * .80, .72 + j * .88, 32; hole = (i, j) in DRYER_OPEN
            edge = lambda k, w=.395, h=.435: (lambda c, s: (c * min(w / max(abs(c), 1e-6), h / max(abs(s), 1e-6)), s * min(w / max(abs(c), 1e-6), h / max(abs(s), 1e-6))))(math.cos(2 * math.pi * k / n + .001), math.sin(2 * math.pi * k / n + .001))
            sq, ci = [(math.copysign(.395, edge(k)[0]), math.copysign(.435, edge(k)[1])) if k % 8 == 4 else edge(k) for k in range(n)], [(.285 * math.cos(2 * math.pi * k / n + .001), .285 * math.sin(2 * math.pi * k / n + .001)) for k in range(n)]
            b.rings([[(x + u, .40, z + v) for u, v in sq], [(x + u, -.36, z + v) for u, v in sq], [(x + u, -.36, z + v) for u, v in ci], [(x + u, .20, z + v) for u, v in ci]], lambda r, _: "white" if r < 2 else "steel", W, level=0)
            ring(b, .295, .020, "steel", (x, -.362, z), _rot("X", 90), 26, 6)
            for k in range(3 if hole else 0): a = .5 + k * 2.094; b.block((x + .265 * math.cos(a), -.06, z + .265 * math.sin(a)), (.05, .46, .025), "grey", .008, Matrix.Rotation(-a + math.pi / 2, 4, "Y"))
            m = Matrix.Translation((x - .30, -.375, z)) @ (_rot("Z", -104) if hole else Matrix()) @ Matrix.Translation((.30, 0, 0))
            b.turned([(.200, 0), (.285, 0), (.290, .012), (.285, .035), (.200, .035)], "charcoal", 22, m @ Vector((0, 0, 0)), m.__class__.Rotation(math.radians(-104 if hole else 0), 4, "Z") @ _rot("X", 90)); b.turned([(.205, .010), (.205, .022)], "glass" if hole else "ink", 22, m @ Vector((0, 0, 0)), Matrix.Rotation(math.radians(-104 if hole else 0), 4, "Z") @ _rot("X", 90))
            if not hole:
                for k in range(4): a = k * 1.7 + i + j; b.ball((x + .09 * math.cos(a), -.400, z - .05 + .08 * math.sin(a)), (.065, .016, .045), ("denim", "red", "cream", "teal", "mustard")[(k + i * 2 + j) % 5], W, 9, 6, Matrix.Rotation(a, 4, "Y"))
            b.plain((x + .34, -.372, z + .33), (.07, .03, .13), "steel"); b.plain((x + .34, -.389, z + .35), (.010, .006, .045), "ink"); b.ball((x + .34, -.387, z + .285), .012, GLOW if not hole else "red_dark", W, 8, 5)


def laundry_cart(b):
    """Canvas hamper on wheels, along Y, 1.5 m long. The push bar is at the back (+Y)."""
    def loop(z, w, l, k=5): return [(math.copysign(abs(math.cos(t)) ** (2 / k), math.cos(t)) * w, math.copysign(abs(math.sin(t)) ** (2 / k), math.sin(t)) * l, z) for t in [2 * math.pi * i / 32 for i in range(32)]]
    b.rings([loop(.24, .30, .55), loop(.27, .33, .60), loop(.60, .37, .66), loop(.93, .41, .72), loop(.93, .385, .695), loop(.62, .35, .64), loop(.60, .20, .40)], lambda i, _: "cream" if i < 4 else "tan", W, level=0)
    p = loop(.935, .41, .72); b.tube(p + [p[0], p[1]], .022, "steel", W, 8, level=0); p = loop(.24, .33, .60); b.tube(p + [p[0], p[1]], .018, "steel", W, 7, level=0)
    for s in (1, -1):
        for y in (-.48, .48): b.tube([(s * .39, y * 1.32, .93), (s * .33, y * 1.10, .20)], .016, "steel", W, 7, level=0); b.block((s * .30, y, .19), (.05, .09, .09), "charcoal", .012); b.turned([(.055, -.02), (.075, -.018), (.075, .018), (.055, .02)], "ink", 16, (s * .30, y, .075), AX); b.turned([(.03, -.026), (.03, .026)], "steel", 10, (s * .30, y, .075), AX)
        b.shape(circle(.17, 22), "teal", side(s * .3735, s, 0, .60)); b.text("BUBBLES", .085, "cream", lambda y, z, o=0, s=s: (s * .3760, s * y, .60 + z), 1); b.tube([(s * .34, .70, .90), (s * .34, .88, 1.08)], .018, "steel", W, 8, level=0)
    b.tube([(-.36, .88, 1.08), (.36, .88, 1.08)], .024, "red", W, 10, level=0)
    for i, (x, y, z, q, c) in enumerate(((0, 0, .84, .30, "shirt_blue"), (-.12, -.42, .86, .22, "red"), (.14, -.30, .88, .20, "mustard"), (.10, .40, .85, .24, "white"), (-.16, .32, .88, .20, "teal"), (0, -.55, .82, .14, "maroon"), (.18, .06, .92, .15, "cream"), (-.12, .02, .97, .16, "denim"))): blob(b, (x, y, z), q, c, i * 5, .22, 14, 8, .62)
    b.rings([[(.36 + dx, -.20 + w * u, z) for u, dx in ((-1, .06), (1, .06), (1, .09), (-1, .09))] for z, w in ((.98, .06), (.70, .06), (.60, .07))], "red", W, level=0); b.block((.435, -.26, .60), (.03, .20, .07), "red", .012)
    b.rings([[(-.10 + .10 * u, -.78 - d, z) for u, d in ((-1, 0), (1, 0), (1, .025), (-1, .025))] for z in (.98, .80, .66)], "denim", W, level=0)


def clothes_line(b):
    """4.4 m along X: two posts with the washing out. The sheets hide a crouching thief."""
    at = lambda x: 2.12 - .10 * (1 - (x / 2.1) ** 2)
    for s in (1, -1):
        b.block((s * 2.15, 0, 1.10), (.10, .10, 2.20), "wood", .02); b.block((s * 2.15, 0, 2.12), (.10, .90, .09), "wood", .02); b.turned([(.22, 0), (.20, .08), (.07, .12)], "grey", 16, (s * 2.15, 0, 0))
    for y in (-.32, .32): b.tube([(x, y, at(x)) for x in [-2.15 + 4.3 * i / 12 for i in range(13)]], .008, "cream", W, 5, level=0)
    def cloth(x0, x1, y, low, colors, n=10):
        pts = [(x0 + (x1 - x0) * i / n, y + .035 * math.sin(i * 1.9 + x0 * 3)) for i in range(n + 1)]
        b.rings([[(x, y + (q - y) * k + d * .009, (at(x) if j == 0 else z)) for (x, q), d in [(p, -1) for p in pts] + [(p, 1) for p in pts[::-1]]] for j, (z, k) in enumerate(((2.1, .1), (1.7, .7), (1.1, 1.1), (low, 1.4)))], lambda r, k: colors[(min(k, 2 * n - k) if k <= 2 * n else 0) // 2 % len(colors)], W, level=0)
        for x in (x0 + .05, x1 - .05): b.block((x, y, at(x) - .01), (.022, .035, .09), "tan", .005)
    cloth(-1.95, -.55, -.32, .32, ("white",)); cloth(-.05, 1.20, .32, .36, ("teal", "cream")); cloth(-1.60, -.50, .32, .50, ("mustard",)); cloth(1.35, 1.95, .32, 1.15, ("red",), 6)
    def outline(x0, y, pts, color):
        b.rings([[(x0 + x, y + d, at(x0) + z) for x, z in pts] for d in (-.018, .018)], color, W, level=0)
        for x in (-.14, .14): b.block((x0 + x, y, at(x0) - .02), (.022, .05, .09), "tan", .005)
    outline(-.12, -.32, [(-.20, 0), (.20, 0), (.44, -.24), (.32, -.36), (.21, -.27), (.21, -.74), (-.21, -.74), (-.21, -.27), (-.32, -.36), (-.44, -.24)], "red"); b.shape(burst(.10, 8, .7), "mustard", front(-.340, -.12, at(-.12) - .40))
    outline(.78, -.32, [(-.18, 0), (.18, 0), (.21, -.92), (.05, -.92), (0, -.30), (-.05, -.92), (-.21, -.92)], "denim")
    for i, c in enumerate(("mustard", "teal", "red")): outline(1.28 + i * .24, -.32, [(-.045, 0), (.045, 0), (.045, -.24), (.13, -.30), (.12, -.37), (-.03, -.36), (-.05, -.28)], c) if i != 1 else outline(1.28 + i * .24, -.32, [(-.045, 0), (.045, 0), (.05, -.30), (.14, -.34), (.13, -.41), (-.03, -.40), (-.05, -.32)], c)


def laundry_basket(b, c="orange"):
    """Full basket, 0.62 m wide."""
    n = 28; b.turned([(.20, 0), (.215, .01), (.265, .30), (.295, .31), (.295, .335), (.255, .33), (.205, .03)], c, n)
    for z in (.09, .15, .21):
        for i in range(14): a = i * 2 * math.pi / 14; q = .2135 + .1724 * z; b.shape([(-.028, -.014), (.028, -.014), (.028, .014), (-.028, .014)], "ink", lambda u, v, o=0, a=a, q=q, z=z: ((q + v * .165 + .003 + o) * math.cos(a) - u * math.sin(a), (q + v * .165 + .003 + o) * math.sin(a) + u * math.cos(a), z + v))
    for i, (x, y, z, q, k) in enumerate(((0, 0, .30, .20, "white"), (.10, -.09, .36, .13, "red"), (-.10, .04, .37, .14, "shirt_blue"), (.06, .11, .36, .12, "mustard"))): blob(b, (x, y, z), q, k, i * 9 + 4, .24, 13, 8, .6)
    b.block((.0, -.285, .24), (.09, .02, .20), "teal", .009, _rot("X", -8)); b.block((.03, -.302, .15), (.15, .025, .06), "teal", .01)


def sign_bubbles(b):
    """Neon laundromat sign, 6.4 m wide, centred; the wall is y = 0."""
    b.block((0, -.10, 0), (6.4, .20, 1.10), "navy", .08); b.tube([(-3.05, -.215, -.42), (3.05, -.215, -.42)], .022, GLOW, W, 7, level=0); b.tube([(-3.05, -.215, .42), (3.05, -.215, .42)], .022, GLOW, W, 7, level=0)
    b.text("BUBBLES", .86, "cream", front(-.206, -.55, .02), 2); b.text("OPEN 24 H", .24, "mustard", front(-.206, 2.18, -.02), 1)
    for x, z, q in ((-2.65, .42, .26), (-2.28, .72, .17), (-2.95, .86, .20), (2.55, .52, .22), (2.92, .28, .15), (2.86, .80, .13), (1.35, .30, .10)): ring(b, q, .022, GLOW if q > .16 else "shirt_blue", (x, -.24, z), _rot("X", 90), 26, 7); b.ball((x - q * .4, -.245, z + q * .4), q * .13, "white", W, 8, 5)
    b.block((-2.9, -.10, .72), (.06, .06, .60), "charcoal", .01); b.block((2.9, -.10, .66), (.06, .06, .40), "charcoal", .01)


# ------------------------------------------------------------------ the City Library
BOOKS = ("red", "teal", "navy", "mustard", "maroon", "leaf_dark", "cream", "brown", "denim", "orange", "olive")


def library_shelf(b, light=False, wood="wood"):
    """Double-sided bookcase, 2 m wide, 0.6 deep and 2.3 m tall, full of books."""
    for s in (1, -1): b.block((s * .975, 0, 1.12), (.05, .60, 2.24), wood, .012) if not light else b.plain((s * .975, 0, 1.12), (.05, .60, 2.24), wood)
    b.plain((0, 0, .06), (1.90, .56, .12), "wood_dark"); b.block((0, 0, 2.28), (2.08, .68, .07), "wood_dark", .018) if not light else b.plain((0, 0, 2.28), (2.08, .68, .07), "wood_dark"); b.plain((0, 0, 1.15), (1.90, .03, 2.1), "wood_dark")
    for j in range(4):
        z = .14 + j * .53; b.plain((0, 0, z), (1.90, .56, .035), wood)
        for s in (1, -1):
            if light:
                for i in range(4): b.plain((-.70 + i * .46, s * .16, z + .19), (.44, .20, .34 - .03 * (i % 2)), BOOKS[(i * 3 + j * 5 + s) % 11])
                continue
            x, i = -.93, 0
            while x < .86:
                k = i + j * 31 + (s + 1) * 77; w, h, c = .045 + .045 * noise(k), .30 + .12 * noise(k, 1), BOOKS[int(noise(k, 2) * 11)]; gap = noise(k, 3) > .93
                if gap: x += .10; b.ball((x - .02, s * .17, z + .08), .055, "gold", W, 9, 6); x += .06
                else: b.plain((x + w / 2, s * (.165 + .02 * noise(k, 4)), z + .018 + h / 2), (w - .004, .19, h), c); x += w
                if not gap and noise(k, 5) > .55: b.plain((x - w / 2, s * (.262 + .02 * noise(k, 4)), z + .018 + h * .72), (w * .8, .006, .025), "gold")
                i += 1
    if not light: b.block((0, -.345, 2.28), (.60, .02, .17), "cream", .005); b.block((0, .345, 2.28), (.60, .02, .17), "cream", .005); b.text("SHHH!", .13, "red_dark", front(-.357, 0, 2.28), 1); b.text("SNACKS A-Z", .10, "red_dark", back(.357, 0, 2.28), 1)


def reading_table(b):
    """Oak table for eight, 2.8 m along X, top at 0.77, with green lamps down the middle."""
    b.block((0, 0, .745), (2.80, 1.15, .05), "wood", .018); b.block((0, 0, .66), (2.56, .92, .12), "wood_dark", .012); b.block((0, 0, .771), (2.50, .20, .008), "leaf_dark", .003)
    for sx in (1, -1):
        for sy in (1, -1): b.turned([(.055, 0), (.06, .03), (.035, .08), (.05, .30), (.035, .52), (.06, .62)], "wood_dark", 14, (sx * 1.18, sy * .40, 0))
    b.block((0, 0, .16), (2.30, .07, .06), "wood_dark", .012)
    for x in (-.75, .75):
        b.turned([(.09, .775), (.095, .785), (.03, .80), (.014, .83), (.014, 1.08), (.03, 1.10)], "gold", 18, (x, 0, 0)); b.rings([[(x + u, .085 * math.cos(t) * q, 1.10 + .075 * math.sin(t) * q) for t in [math.pi * i / 10 for i in range(11)]] for u, q in ((-.20, .85), (-.18, 1), (.18, 1), (.20, .85))], "leaf", W, level=0); b.tube([(x - .15, 0, 1.105), (x + .15, 0, 1.105)], .020, GLOW, W, 8, level=0)
    def open_book(x, y, t, c):
        m = Matrix.Translation((x, y, .772)) @ _rot("Z", t); b.block(m @ Vector((0, 0, .006)), (.40, .28, .010), c, .003, _rot("Z", t))
        for s in (1, -1): b.rings([[m @ Vector((s * u, v, z)) for v, z in ((-.13, .011), (.13, .011), (.13, .011 + h), (-.13, .011 + h))] for u, h in ((.004, .012), (.05, .032), (.12, .028), (.19, .010))], "white", W, level=0)
    open_book(0, .30, 184, "maroon"); open_book(1.05, -.30, 12, "teal"); b.block((-.02, .02, .80), (.26, .19, .045), "red", .006, _rot("Z", 20)); b.block((-.02, .02, .842), (.24, .17, .04), "navy", .006, _rot("Z", -8))


def card_catalog(b):
    """Drawer cabinet, 1.5 m wide. The top is at 1.12."""
    b.block((0, 0, .66), (1.46, .50, .86), "wood", .02); b.block((0, 0, 1.095), (1.54, .58, .05), "wood_dark", .015); b.block((0, 0, .22), (1.50, .54, .05), "wood_dark", .012); legs(b, .66, .18, .20, .035)
    for i in range(5):
        for j in range(4):
            x, z = -.56 + i * .28, .34 + j * .205; out = (i, j) in ((1, 2), (3, 1)); y = -.255 - (.20 if out else 0)
            b.block((x, y, z), (.255, .025, .180), "tan", .008); b.plain((x, y - .016, z + .035), (.13, .010, .055), "gold"); b.plain((x, y - .022, z + .035), (.105, .004, .035), "cream"); b.ball((x, y - .030, z - .04), .016, "gold", W, 9, 6)
            if out: b.plain((x, -.35, z - .01), (.22, .20, .13), "wood_dark"); b.plain((x, -.35, z + .045), (.18, .18, .05), "cream")


def globe_floor(b):
    """Floor globe, 1.25 m tall."""
    b.turned([(.30, 0), (.32, .03), (.10, .08), (.045, .14), (.055, .30), (.04, .36)], "wood_dark", 24); c = Vector((0, 0, .80)); m = Matrix.Translation(c) @ _rot("Y", 23)
    b.ball(c, .40, "teal", W, 32, 20, _rot("Y", 23)); ring(b, .43, .016, "gold", c, _rot("X", 90), 40, 8); ring(b, .455, .022, "wood", c, None, 40, 8, .8)
    b.tube([(-.31, 0, .52), (-.18, 0, .40), (0, 0, .35), (.18, 0, .40), (.31, 0, .52)], .022, "gold", W, 8, level=0)
    for k in range(3): a = k * 2.094 + .5; b.tube([(.05 * math.cos(a), .05 * math.sin(a), .26), (.34 * math.cos(a), .34 * math.sin(a), .52), (.455 * math.cos(a), .455 * math.sin(a), .78)], .020, "wood_dark", W, 8, level=0)
    for i, (lat, lon, w, h) in enumerate(((35, -95, .45, .34), (-12, -65, .26, .40), (5, 20, .32, .42), (48, 60, .62, .32), (-25, 130, .26, .18), (62, 10, .28, .16), (15, 175, .30, .22))):
        rows = []
        for q in range(7):
            v = -1 + q / 3; row = []
            for p in range(9):
                u = -1 + p / 4; k = math.sqrt(max(.02, 1 - v * v)) * (1 + .25 * (noise(i * 40 + q, 1) - .5)); la, lo = math.radians(lat) + v * h, math.radians(lon) + (u * k * w + .10 * math.sin(v * 4 + i)) / max(.4, math.cos(math.radians(lat)))
                d = Vector((math.cos(la) * math.cos(lo), math.cos(la) * math.sin(lo), math.sin(la))); g = m @ (d * .400); row.append((g, (g - c).normalized()))
            rows.append(row)
        b.sheet(rows, ("leaf", "mustard", "leaf", "tan", "orange", "white", "leaf_dark")[i], .007)
    b.ball(m @ Vector((0, 0, .435)), .022, "gold", W, 10, 7)


def book_fort(b):
    """Two giant picture books that make a tent, 2.4 m wide, with a stack beside it. Crouch in the middle."""
    def book(m, w, d, t, c, page="cream"):
        r = Matrix([[m.r[i][j] if hasattr(m, "r") else m[i][j] for j in range(3)] + [0] for i in range(3)] + [[0, 0, 0, 1]])
        for s in (1, -1): b.block(m @ Vector((0, 0, s * (t / 2 - .02))), (w, d, .04), c, .012, r)
        b.block(m @ Vector((-w / 2 + .02, 0, 0)), (.04, d, t), c, .012, r); b.block(m @ Vector((.0, 0, 0)), (w - .08, d - .08, t - .08), page, .006, r)
    a = 56
    left = Matrix.Translation((-.47, 0, .74)) @ _rot("Y", -a); right = Matrix.Translation((.47, 0, .74)) @ _rot("Y", 180 + a)
    book(left, 1.62, 1.70, .20, "red"); book(right, 1.62, 1.70, .20, "teal")
    for m, words, ink, s in ((left, "ABC", "mustard", 1), (right, "YUM", "cream", 1)):
        up = 1 if m is left else 1
        n = m @ Vector((0, 0, up)) - m @ Vector((0, 0, 0)); outer = 1 if n.z > 0 else -1
        ex = Vector((0, -1 if m is left else 1, 0)); ez = (m @ Vector((1, 0, 0)) - m @ Vector((0, 0, 0))); ez = ez if ez.z > 0 else -ez; o0 = m @ Vector((0, 0, outer * .1015)); nn = n * outer
        f = lambda x, z, o=0, o0=o0, ex=ex, ez=ez, nn=nn: tuple(o0 + ex * x + ez * z + nn * o)
        b.shape([(-.66, -.56), (.66, -.56), (.66, .56), (-.66, .56)], "cream" if m is left else "navy", f); b.text(words, .52, "red_dark" if m is left else ink, raise_by(f, .003), 1)
    for i, (w, c) in enumerate(((.95, "mustard"), (.82, "maroon"), (.74, "leaf_dark"), (.60, "orange"))): book(Matrix.Translation((1.62 + .03 * (i % 2), .20, .10 + i * .19)) @ _rot("Z", (8, -10, 20, -4)[i]), w, w * .74, .18, c)
    b.block((0, .1, .05), (.95, 1.5, .10), "orange", .045); b.block((-.12, .55, .16), (.55, .40, .18), "mustard", .08, _rot("X", 12))


def book_van(b):
    """Mobile library, 5.6 m along Y, nose at -Y. The hatch on its left side (+X) is open."""
    arch = lambda y: [(y + .46 * math.cos(math.radians(a)), .34 + .46 * math.sin(math.radians(a))) for a in range(10, 171, 20)]
    extrude(b, [(-2.75, .36), (-2.80, 1.00), (-2.66, 1.22), (-2.10, 1.34), (-1.62, 2.30), (-1.40, 2.50), (2.66, 2.56), (2.78, 2.40), (2.78, .36)] + arch(1.75) + arch(-1.85), -1.0, 1.0, "leaf_dark", .08); b.plain((0, 0, .47), (1.7, 4.9, .25), "ink")
    sl = lambda x, z, o=0: (x, -2.105 + (z - 1.34) * .5 - .015 - o, z); b.shape([(-.84, 1.42), (.84, 1.42), (.78, 2.24), (-.78, 2.24)], "ink", sl); b.shape([(-.78, 1.47), (-.03, 1.47), (-.03, 2.19), (-.73, 2.19)], "iris_blue", raise_by(sl, .004)); b.shape([(.03, 1.47), (.78, 1.47), (.73, 2.19), (.03, 2.19)], "iris_blue", raise_by(sl, .004))
    for s in (1, -1):
        for y in (-1.85, 1.75): wheel(b, s * .90, y, .38, .22, "cream", n=22)
        g = lambda y, z, o=0, s=s: (s * (1.001 + o), y, z)
        b.shape([(-2.6, .84), (2.70, .84), (2.70, 1.02), (-2.6, 1.02)], "cream", g); b.shape([(-1.92, 1.40), (-1.10, 1.40), (-1.10, 2.16), (-1.54, 2.16)], "ink", g); b.tube([(s * 1.01, -1.02, 1.10), (s * 1.01, -.86, 1.10)], .014, "steel", W, 6, level=0)
        b.block((s * .72, -2.76, .92), (.32, .10, .22), GLOW, .04); b.block((s * .90, 2.78, 1.05), (.12, .05, .46), "red", .02); b.block((s * 1.10, -1.80, 1.52), (.14, .10, .28), "ink", .03)
    b.text("THE BOOK BUS", .40, "cream", lambda y, z: (-1.003, .92 - y, 1.62 + z), 1); b.text("SHHH! LIBRARY ON WHEELS", .15, "mustard", lambda y, z: (-1.003, .92 - y, 1.24 + z), 1)
    # Open hatch with shelves of books
    b.block((1.005, 1.0, 1.70), (.03, 2.50, 1.12), "cream", .010); b.block((1.018, 1.0, 1.70), (.02, 2.36, .98), "ink", .006)
    for j in range(2):
        z = 1.24 + j * .50; b.block((1.05, 1.0, z), (.10, 2.36, .03), "wood", .008); y = -.12
        for i in range(26):
            w, h = .06 + .035 * noise(i + j * 40), .28 + .12 * noise(i + j * 40, 1)
            if y + w > 2.14: break
            b.plain((1.052, y + w / 2, z + .015 + h / 2), (.07, w - .005, h), BOOKS[int(noise(i + j * 40, 2) * 11)]); y += w
    for i in range(8): b.block((1.40, -.13 + i * .323, 2.38), (.85, .325, .03), ("cream", "red")[i % 2], .006, _rot("Y", 16))
    for y in (-.22, 2.22): b.tube([(1.02, y, 2.05), (1.72, y, 2.27)], .013, "steel", W, 6, level=0)
    b.block((0, -2.80, .50), (1.94, .14, .24), "charcoal", .05); b.block((0, 2.80, .50), (1.94, .14, .20), "charcoal", .05); b.block((0, -2.78, .92), (.88, .05, .22), "ink", .02); b.plain((0, 2.786, 1.42), (.02, .01, 1.9), "ink"); b.block((0, 2.795, .74), (.42, .012, .12), "cream", .004); b.text("READ 1", .085, "ink", back(2.803, 0, .74), 1)
    # A giant open book on the roof
    for s in (1, -1):
        b.block((s * .56, .6, 2.86), (1.16, 1.50, .05), "red", .015, _rot("Y", -s * 14)); b.rings([[(s * u, y, z) for y, z in ((-.10, zz), (1.30, zz), (1.30, zz + h), (-.10, zz + h))] for u, zz, h in ((.01, 2.76, .06), (.25, 2.82, .15), (.70, 2.92, .13), (1.06, 3.01, .05))], "white", W, level=0)
    b.block((0, .6, 2.68), (.30, 1.0, .26), "charcoal", .03)


for _n, _f in (("school_bus", school_bus), ("lockers", lockers), ("school_desk", school_desk), ("hoop_stand", hoop_stand), ("blackboard", blackboard), ("play_slide", play_slide),
               ("washers", washers), ("dryer_bank", dryer_bank), ("laundry_cart", laundry_cart), ("clothes_line", clothes_line), ("laundry_basket", laundry_basket), ("sign_bubbles", sign_bubbles),
               ("reading_table", reading_table), ("card_catalog", card_catalog), ("globe_floor", globe_floor), ("book_fort", book_fort), ("book_van", book_van)):
    PROPS[_n] = (_f, ())
PROPS["library_shelf"] = (library_shelf, (1, 1)); PROPS["library_shelf_dark"] = (lambda b, light=False: library_shelf(b, light, "maroon"), (1, 1))
PROPS["sign_school"] = (lambda b: shop_sign(b, "CRUMBLY SCHOOL", "maroon", "cream", 7.0), ()); PROPS["sign_library"] = (lambda b: shop_sign(b, "CITY LIBRARY", "leaf_dark", "gold", 7.0), ())
