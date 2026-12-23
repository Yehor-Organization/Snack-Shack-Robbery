"""Models for the castle, the haunted house, the theatre, the film studio and the police station.
Loaded after worlds.py, with a copy of its helpers. Metres; the front faces -Y, vehicles have their nose there."""

RX, RY, RZ = (lambda d: Matrix.Rotation(math.radians(d), 4, "X")), (lambda d: Matrix.Rotation(math.radians(d), 4, "Y")), (lambda d: Matrix.Rotation(math.radians(d), 4, "Z"))


def at(x, y, z, rot=None):
    m = Matrix.Translation((x, y, z))
    return m @ rot if rot else m


def pipe(b, pts, r, color, n=10):
    """A tube that follows a strongly bent line without twisting."""
    pts = [Vector(p) for p in pts]; u, rs = None, []
    for i, p in enumerate(pts):
        d = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized()
        if u is None: u = d.cross(Vector((0, 1, 0)) if abs(d.y) < .8 else Vector((1, 0, 0)))
        u = (u - d * u.dot(d)).normalized(); v = d.cross(u); k = r[i] if isinstance(r, (list, tuple)) else r
        rs.append([p + u * (k * math.cos(2 * math.pi * j / n)) + v * (k * math.sin(2 * math.pi * j / n)) for j in range(n)])
    b.rings(rs, color, W, level=0)


def arc(b, r0, r1, a0, a1, z0, z1, color, seg=3):
    """A piece of a ring: a merlon, a curved plinth."""
    b.rings([[(r * math.cos(a), r * math.sin(a), z) for r, z in ((r0, z0), (r1, z0), (r1, z1), (r0, z1))] for a in [a0 + (a1 - a0) * i / seg for i in range(seg + 1)]], color, W, level=0)


def curved(b, r, a, w, z0, z1, color, lift=.012, cols=3, tip=0.0):
    """A thin patch lying on a round wall. tip makes its top a pointed arch."""
    rows = [[((r * math.cos(t), r * math.sin(t), z), (math.cos(t), math.sin(t), 0)) for t in [a + (i / cols - .5) * w * k / r for i in range(cols + 1)]] for z, k in ([(z0, 1), (z1, 1)] + ([(z1 + tip * .6, .62), (z1 + tip, .04)] if tip else []))]
    b.sheet(rows, color, lift)


def spokes(b, x, y, r, w=.07, n=10, color="wood", hub="gold", sides=24):
    """An open wooden wheel that stands on the floor, axle along X."""
    ring(b, r - .045, .045, color, (x, y, r), AX, sides, 6); ring(b, r - .008, .016, "charcoal", (x, y, r), AX, sides, 5, 2.2)
    b.turned([(.05, -w), (.085, -w * .6), (.085, w * .6), (.05, w)], hub, 14, (x, y, r), AX)
    for i in range(n):
        a = 2 * math.pi * i / n
        b.tube([(x, y + .05 * math.cos(a), r + .05 * math.sin(a)), (x, y + (r - .05) * math.cos(a), r + (r - .05) * math.sin(a))], .017, color, W, 6, level=0)


def oval(z, a, front_, back_, n=16, p=2.2):
    """A horizontal ring with its own depth at the front and back."""
    return [(a * math.copysign(abs(math.cos(t)) ** (2 / p), math.cos(t)), (front_ if math.sin(t) < 0 else back_) * math.copysign(abs(math.sin(t)) ** (2 / p), math.sin(t)), z) for t in [2 * math.pi * (k + .5) / n for k in range(n)]]


def candle(b, x, y, z, h=.16, r=.022):
    b.turned([(r, 0), (r, h), (r * .7, h + .005)], "cream", 10, (x, y, z)); b.turned([(.004, 0), (.012, .015), (.009, .035), (.002, .06)], GLOW, 8, (x, y, z + h + .006))


# ------------------------------------------------------------------ castle
def castle_tower(b, light=False):
    """A round corner tower with a pointed roof, 5.8 m wide and 13.6 m tall."""
    n = 16 if light else 36
    b.turned([(2.78, 0), (2.78, .45), (2.55, .70), (2.46, 6.5), (2.90, 7.15), (2.90, 7.75)], lambda r, k: "card" if r < 2 else "tile_b" if r == 2 else "tile_a", n)
    for i in range(10):
        a = 2 * math.pi * i / 10; arc(b, 2.55, 2.90, a, a + .37, 7.74, 8.42, "tile_a", 1 if light else 3)
    b.turned([(2.05, 7.7), (2.05, 9.3), (2.42, 9.25), (2.44, 9.34), (1.45, 11.1), (.62, 12.5), (.04, 13.1)], lambda r, k: "tile_b" if r < 1 else "navy_dark" if r < 3 else "navy", n)
    b.tube([(0, 0, 13.0), (0, 0, 14.4)], .035, "gold", W, 8, level=0); b.ball((0, 0, 14.42), .08, "gold", W, 10, 7)
    for q in (1, -1): b.shape([(.03, 13.75), (.03, 14.3), (1.15, 14.16), (.72, 14.0), (1.15, 13.86)][::q], "red", lambda x, z, o=0.0, q=q: (x, -q * (.004 + o), z))
    for i in range(6):
        a = 2 * math.pi * (i + .25) / 6
        for z in (2.6, 5.1):
            r = 2.56 - .1 * (z - .7) / 5.8; curved(b, r, a, .56, z, z + .95, "tile_a", .02, 2, .34); curved(b, r, a, .26, z + .12, z + .95, "ink", .035, 2, .22)
        curved(b, 2.05, a, .7, 8.55, 9.0, "mustard", .02, 2)
    if light: return
    for i in range(54):
        z = .95 + .42 * int(noise(i, 3) * 13); a = 2 * math.pi * ((i * .618) % 1); r = 2.555 - .1 * (z - .7) / 5.8
        curved(b, r, a, .42 + .2 * noise(i), z, z + .24, ("card", "tile_a", "tan")[i % 3] if i % 5 else "steel", .012, 2)
    for i in range(20):
        a = 2 * math.pi * i / 20; p = (2.62 * math.cos(a), 2.62 * math.sin(a), 6.72); b.block(p, (.36, .20, .34), "card", .04, RZ(math.degrees(a)))
    ring(b, 1.46, .045, "gold", (0, 0, 11.1), None, 30, 6); ring(b, 2.43, .05, "gold", (0, 0, 9.3), None, 36, 6)


def catapult(b):
    """Throws towards -Y. The arm rests on the ground behind, at y = 2.45; castle_tub sits on its plate."""
    for s in (1, -1):
        b.block((s * .85, .2, .52), (.20, 3.7, .24), "wood", .04)
        b.tube([(s * .85, .75, .60), (s * .85, -.42, 2.25)], .085, "wood_dark", W, 10, level=0); b.tube([(s * .85, -1.45, .60), (s * .85, -.50, 2.25)], .085, "wood_dark", W, 10, level=0)
        b.block((s * .85, -.46, 2.28), (.26, .46, .22), "wood", .04); b.block((s * .85, -.35, .80), (.30, .42, .40), "charcoal", .05)
        for y in (-1.25, 1.55):
            b.turned([(.40, -.07), (.43, -.05), (.43, .05), (.40, .07)], "wood", 26, (s * 1.06, y, .43), AX); b.turned([(.11, -.10), (.13, -.06), (.13, .06), (.11, .10)], "charcoal", 14, (s * 1.07, y, .43), AX)
            for k in (-.18, .18): b.block((s * 1.06, y + k, .43), (.17, .06, .66), "wood_dark", .012)
        ring(b, .15, .05, "straw", (s * .62, -.35, .82), AX, 16, 6)
    for y in (-1.5, .75, 1.9): b.block((0, y, .52), (1.6, .18, .18), "wood_dark", .03)
    b.tube([(-.95, -.46, 2.28), (.95, -.46, 2.28)], .11, "red", W, 14, level=0)
    for x in (-.55, 0, .55): ring(b, .115, .022, "gold", (x, -.46, 2.28), AX, 16, 6)
    b.tube([(-.80, -.35, .82), (.80, -.35, .82)], .14, "straw", W, 14, level=0)
    b.tube([(0, -.40, .95), (0, .6, .82), (0, 1.75, .44), (0, 2.2, .27)], [.12, .11, .10, .08], "wood", W, 12, level=0)
    for y, z in ((.3, .86), (.95, .70), (1.5, .52)): ring(b, .115, .022, "charcoal", (0, y, z), AY @ RX(0), 14, 6)
    b.turned([(.62, .20), (.66, .22), (.66, .30), (.62, .32)], "wood_dark", 28, (0, 2.45, 0)); b.turned([(.20, 0), (.24, .20)], "charcoal", 14, (0, 2.45, 0))
    b.tube([(-.72, 1.35, .74), (.72, 1.35, .74)], .06, "wood", W, 10, level=0); ring(b, .08, .03, "straw", (.25, 1.35, .74), AX, 14, 6)
    for a in (0, 90): b.block((.98, 1.35, .74), (.05, .62, .06), "wood_dark", .012, RX(a))
    b.text("RETURN TO SENDER", .10, "red_dark", side(.952, 1, .2, .52), 1)


def castle_tub(b):
    """The catapult's basket for one brave passenger. Floats at the height of the plate it stands on."""
    n = 26
    b.turned([(.52, .33), (.56, .35), (.74, 1.08), (.76, 1.12), (.70, 1.12), (.51, .44)], lambda r, k: "wood_dark" if k % 2 else "wood", n)
    for r, z in ((.60, .50), (.735, .98)): ring(b, r, .022, "gold", (0, 0, z), None, 28, 6)
    b.turned([(.40, .44), (.50, .47), (.50, .56), (.40, .60)], "maroon", 22)
    for a in range(20, 341, 40): b.ball((.66 * math.sin(math.radians(a)), .66 * math.cos(math.radians(a)), 1.10), (.12, .12, .07), "red", W, 10, 6)
    b.shape(burst(.13, 5, .45), "gold", lambda x, z, o=0.0: (x, -.692 - .22 * (z) - o, .78 + z))
    b.tube([(.45, .45, 1.1), (.45, .45, 1.95)], .018, "gold", W, 7, level=0)
    for q in (1, -1): b.shape([(0, 1.60), (0, 1.92), (.52, 1.84), (.34, 1.76), (.52, 1.68)][::q], "navy", lambda x, z, o=0.0, q=q: (.46 + x, .45 - q * (.004 + o), z))


def castle_armour(b, light=False):
    """An empty suit of armour with a halberd, on a plinth."""
    n = 10 if light else 18
    T = lambda pts, r, c="steel": b.tube(pts, r, c, W, n // 2 + 1, level=0)
    b.block((0, 0, .06), (.78, .62, .12), "maroon", .02); b.block((0, 0, .13), (.70, .54, .03), "gold", .008)
    for s in (1, -1):
        b.block((s * .13, -.06, .185), (.13, .30, .09), "grey", .035); T([(s * .13, .02, .22), (s * .13, .01, .58)], [.060, .078]); b.ball((s * .13, -.02, .61), (.078, .082, .075), "gold", W, n, 7); T([(s * .13, .01, .64), (s * .11, .01, 1.0)], [.080, .105])
        b.ball((s * .31, 0, 1.50), (.125, .125, .11), "grey", W, n, 8); ring(b, .118, .014, "gold", (s * .31, 0, 1.46), RY(s * 14), n, 5)
    T([(-.33, 0, 1.42), (-.43, -.06, 1.18)], [.066, .056]); b.ball((-.43, -.06, 1.17), .062, "gold", W, n, 6); T([(-.43, -.06, 1.14), (-.42, -.30, 1.10)], [.054, .046]); b.ball((-.42, -.34, 1.10), .062, "grey", W, n, 6)
    T([(.33, 0, 1.42), (.40, .02, 1.16)], [.066, .056]); b.ball((.40, .02, 1.15), .062, "gold", W, n, 6); T([(.40, .02, 1.12), (.36, -.10, .90)], [.054, .046]); b.ball((.355, -.12, .87), .060, "grey", W, n, 6)
    b.rings([oval(z, a, d, d * .9, n=16) for z, a, d in ((.92, .235, .17), (1.02, .20, .145), (1.12, .185, .14), (1.32, .245, .185), (1.48, .235, .16), (1.56, .12, .10))], lambda r, k: "grey" if r == 0 else "steel", W, level=0)
    b.rings([oval(z, a, d, d * .9, n=16) for z, a, d in ((1.02, .213, .157), (1.07, .205, .154))], "leather", W, level=0); b.block((0, -.165, 1.045), (.09, .02, .07), "gold", .008)
    b.shape(burst(.085, 5, .45), "gold", lambda x, z, o=0.0: (x, -.186 - .02 * z - o, 1.33 + z))
    b.rings([oval(z, a, d, d, n=16) for z, a, d in ((1.55, .10, .10), (1.62, .125, .135), (1.72, .13, .145), (1.82, .115, .125), (1.89, .06, .065))], "steel", W, level=0)
    b.block((0, -.137, 1.735), (.20, .02, .022), "ink", .006); b.rings([oval(z, a, d, .0, n=16) for z, a, d in ((1.61, .10, .165), (1.665, .11, .19), (1.71, .125, .160))], "grey", W, level=0)
    for i in range(4): b.plain((-.045 + i * .03, -.176, 1.655), (.010, .022, .04), "ink")
    pipe(b, [(0, .0, 1.88), (0, .06, 2.0), (0, .18, 2.02), (0, .28, 1.90), (0, .32, 1.72)], [.03, .055, .06, .05, .015], "red", n // 2 + 1)
    b.tube([(-.42, -.37, .14), (-.42, -.37, 2.25)], .018, "wood_dark", W, 8, level=0); b.turned([(.028, 0), (.028, .10), (.002, .34)], "steel", 8, (-.42, -.37, 2.22))
    b.rings([[(-.42 + x, y, z) for x, z in ((.0, 1.95), (-.12, 1.90), (-.24, 1.80), (-.30, 1.98), (-.30, 2.10), (-.24, 2.28), (-.12, 2.16), (.0, 2.12))] for y in (-.382, -.358)], "grey", W, level=0)
    b.rings([[(-.42 + x, y, z) for x, z in ((.0, 1.99), (.0, 2.08), (.17, 1.97))] for y in (-.382, -.358)], "grey", W, level=0)


def castle_throne(b):
    b.block((0, 0, .09), (1.7, 1.5, .18), "maroon", .03); b.block((0, .05, .52), (1.10, .95, .20), "gold", .04); b.block((0, .0, .66), (.92, .84, .14), "red", .06)
    for s in (1, -1):
        for y in (-.36, .44): b.turned([(.08, 0), (.05, .04), (.085, .14), (.05, .26)], "gold", 14, (s * .46, y, .17))
        b.block((s * .52, -.02, .98), (.13, .92, .11), "red", .04); b.tube([(s * .52, -.38, .62), (s * .52, -.42, .95)], .045, "gold", W, 10, level=0); b.ball((s * .52, -.47, .99), .085, "gold", W, 14, 9)
        b.block((s * .50, .47, 1.42), (.14, .14, 1.75), "gold", .035); b.turned([(.05, 0), (.10, .08), (.10, .15), (.03, .24), (.05, .29), (.002, .38)], "gold", 14, (s * .50, .47, 2.28))
    b.block((0, .49, 1.48), (.92, .10, 1.62), "wood_dark", .02); b.block((0, .43, 1.44), (.78, .07, 1.36), "red", .03)
    for i in range(3):
        for j in range(4): b.ball((-.24 + i * .24, .392, 1.0 + j * .30), (.022, .012, .022), "gold", W, 8, 5)
    pts = [(-.44, 2.22), (-.44, 2.42), (-.24, 2.36), (-.16, 2.62), (0, 2.46), (.16, 2.62), (.24, 2.36), (.44, 2.42), (.44, 2.22)]
    b.rings([[(x, y, z) for x, z in pts] for y in (.42, .54)], "gold", W, level=0)
    for x, z, c in ((-.24, 2.30, "teal"), (0, 2.32, "red"), (.24, 2.30, "teal"), (-.16, 2.62, "gold"), (.16, 2.62, "gold")): b.ball((x, .41 if z < 2.5 else .48, z), .045, c, W, 10, 7)
    b.turned([(.13, .735), (.13, .75), (.05, .76), (.03, .86), (.08, .92), (.085, 1.0), (.07, 1.0)], "brass", 16, (.18, -.12, 0))


def castle_horse(b):
    """A wooden jousting horse on wheels, nose at -Y."""
    b.block((0, .1, .32), (.50, 1.9, .10), "wood", .03)
    for s in (1, -1):
        for y in (-.62, .82):
            b.turned([(.19, -.04), (.21, -.025), (.21, .025), (.19, .04)], "red", 22, (s * .34, y, .21), AX); b.turned([(.05, -.055), (.05, .055)], "gold", 12, (s * .34, y, .21), AX); b.tube([(s * .16, y * .92 - .01, .36), (s * .15, y * .80, .92)], [.055, .075], "wood", W, 9, level=0)
    b.ball((0, .1, 1.05), (.30, .78, .32), "wood", W, 20, 12)
    for s in (1, -1):
        for i in range(5):
            for j in range(3):
                y0, a0 = -.42 + i * .20, math.radians(62 - j * 34); P = lambda y, a: ((s * .335 * math.cos(a) * (1 - .16 * (y / .6) ** 2), .1 + y, 1.05 + .355 * math.sin(a) * (1 - .16 * (y / .6) ** 2)) if a > math.radians(-20) else (s * .335, .1 + y, 1.05 + .355 * math.sin(a) - .16))
                b.sheet([[(P(y, a), (s * math.cos(a), 0, math.sin(a))) for y in (y0, y0 + .20)] for a in (a0, a0 - math.radians(17), a0 - math.radians(34))], "red" if (i + j) % 2 else "gold", .012)
    b.tube([(0, -.42, 1.16), (0, -.72, 1.42), (0, -.88, 1.72), (0, -.92, 1.86)], [.21, .165, .13, .12], "wood", W, 14, level=0)
    b.tube([(0, -.86, 1.92), (0, -1.05, 1.84), (0, -1.28, 1.68), (0, -1.36, 1.62)], [.125, .135, .10, .075], "wood", W, 14, level=0)
    for s in (1, -1):
        b.turned([(.05, 0), (.045, .08), (.004, .17)], "wood", 8, (s * .07, -.84, 2.0)); b.ball((s * .118, -1.02, 1.90), (.02, .032, .032), "ink", W, 10, 7); b.ball((s * .055, -1.40, 1.64), (.014, .012, .018), "ink", W, 7, 5)
        b.tube([(s * .12, -1.22, 1.66), (s * .16, -.80, 1.52), (s * .17, -.35, 1.44)], .012, "red_dark", W, 6, level=0)
    for i in range(8):
        t = i / 7; b.ball((0, -.80 + .42 * t + .03, 2.02 - .62 * t), (.045, .11, .10), "cream", W, 9, 6)
    b.tube([(0, .84, 1.16), (0, 1.02, 1.12), (0, 1.12, .85), (0, 1.14, .56)], [.05, .08, .085, .02], "cream", W, 9, level=0); ring(b, .125, .018, "red_dark", (0, -1.22, 1.70), RX(66), 16, 6)
    b.block((0, .12, 1.42), (.34, .46, .10), "leather", .04); b.block((0, .36, 1.52), (.32, .08, .22), "leather", .03)
    b.turned([(.03, 0), (.045, .5), (.05, .55), (.11, .58), (.045, .62), (.03, 2.5), (.006, 2.75)], lambda r, k: "cream" if (r % 2) else "red", 12, (-.46, 1.0, .86), RX(82)); b.block((-.40, .30, .98), (.16, .10, .06), "leather", .015)


def castle_brazier(b):
    for i in range(3):
        a = i * 2.094 + .5; b.tube([(.30 * math.cos(a), .30 * math.sin(a), 0), (.10 * math.cos(a), .10 * math.sin(a), .62), (.24 * math.cos(a), .24 * math.sin(a), 1.02)], .022, "ink", W, 7, level=0)
    b.turned([(.10, .84), (.26, .94), (.32, 1.14), (.34, 1.16), (.29, 1.14), (.20, 1.02)], "charcoal", 20); ring(b, .33, .02, "ink", (0, 0, 1.15), None, 20, 6); ring(b, .14, .014, "ink", (0, 0, .62), None, 14, 5)
    for i in range(7):
        a = i * 2.4; r = .15 * (i > 0); b.turned([(.06, 0), (.095, .10), (.06, .24 + .1 * noise(i)), (.004, .40 + .26 * noise(i, 2))], "orange" if i % 2 else GLOW, 8, (r * math.cos(a), r * math.sin(a), 1.06))
    for i in range(6): blob(b, (.21 * math.cos(i * 1.05), .21 * math.sin(i * 1.05), 1.13), .075, "ink", i, .2, 8, 5)


# ------------------------------------------------------------------ haunted house
def coffin_car(b):
    """A coffin with an engine. Nose (the foot end) at -Y, 4 m long. The driver sits at y = .55."""
    out = [(.40, -1.9), (.76, .85), (.50, 1.75), (-.50, 1.75), (-.76, .85), (-.40, -1.9)]
    o = lambda i, z: [(x * (1 - i / .7), y * (1 - i / 1.9), z) for x, y in out]
    b.rings([o(.05, .42), o(0, .47), o(0, .98), o(-.03, 1.0), o(-.03, 1.06), o(.09, 1.06), o(.10, .60)], lambda r, k: "wood_dark" if r < 2 else "gold" if r < 4 else "maroon", W, level=0)
    b.rings([o(-.012, .66), o(-.012, .70)], "gold", W, (False, False), 0)
    b.rings([[(x, y, z) for x, y in ((.41, -1.93), (.60, -.55), (-.60, -.55), (-.41, -1.93))] for z in (1.05, 1.11)], "wood", W, level=0)
    b.rings([[(x, y, z) for x, y in ((.27, -1.72), (.42, -.75), (-.42, -.75), (-.27, -1.72))] for z in (1.10, 1.14)], "wood_dark", W, level=0)
    b.rings([[(x, -1.18 + y, z) for x, y in burst(.21, 8, .72)] for z in (1.13, 1.165)], "gold", W, level=0); b.rings([[(x, y, z) for x, y in circle(.10, 18, 0, -1.18)] for z in (1.16, 1.18)], "red_dark", W, level=0)
    b.block((0, .62, .72), (.86, .62, .22), "red_dark", .08); b.block((0, 1.02, 1.12), (.80, .18, .78), "red_dark", .08, RX(-12))
    for x in (-.2, .2):
        for z in (1.05, 1.32): b.ball((x, .905 + (z - 1.12) * .21, z), (.024, .014, .024), "gold", W, 8, 5)
    b.tube([(0, -.50, .85), (0, -.05, 1.20)], .024, "charcoal", W, 8, level=0); ring(b, .19, .020, "ink", (0, -.04, 1.21), RX(52), 24, 7); b.ball((0, -.045, 1.215), (.05, .05, .04), "cream", W, 12, 8)
    b.plain((0, 0, .36), (.5, 2.9, .10), "ink")
    for y, x, r in ((-1.35, .74, .34), (1.08, 1.0, .46)):
        b.tube([(-x, y, r), (x, y, r)], .035, "charcoal", W, 8, level=0)
        for s in (1, -1): spokes(b, s * x, y, r, .09, 10, "red_dark", "gold")
    for s in (1, -1):
        for i in range(3):
            y = -.62 + i * .17; x = .69 + i * .02; b.tube([(s * (x - .10), y, .80), (s * (x + .08), y, .80), (s * (x + .12), y + .10, .62), (s * (x + .12), y + .50, .60)], .035, "steel", W, 8, level=0)
        b.tube([(s * .30, -1.86, .98), (s * .44, -2.02, 1.02), (s * .46, -2.04, 1.12)], .018, "ink", W, 7, level=0)
        b.turned([(.10, 0), (.11, .02), (.09, .04)], "ink", 8, (s * .46, -2.04, 1.10)); b.turned([(.080, 0), (.092, .20)], GLOW, 8, (s * .46, -2.04, 1.14)); b.turned([(.115, 0), (.09, .06), (.02, .13), (.03, .17)], "ink", 8, (s * .46, -2.04, 1.33))
        for i in range(2): b.tube([(s * (.70 - .52 * i * .5), .0 - i * 1.1, .74), (s * (.78 - .52 * i * .5), .0 - i * 1.1 + .02, .70), (s * (.80 - .52 * i * .5), .28 - i * 1.1 + .02, .70), (s * (.72 - .52 * i * .5), .30 - i * 1.1, .74)], .016, "gold", W, 6, level=0)
    m = at(0, 1.98, 1.35, RX(-16)); lid = [(.36, -.85), (.60, .35), (.40, .80), (-.40, .80), (-.60, .35), (-.36, -.85)]
    b.rings([[m @ Vector((x, y, z)) for x, z in lid] for y in (-.05, .04)], "wood_dark", W, level=0); b.rings([[m @ Vector((x * .82, y, z * .85)) for x, z in lid] for y in (-.075, -.045)], "maroon", W, level=0)
    b.shape([(-.30, .52), (.30, .52), (.30, .70), (-.30, .70)], "cream", lambda x, z, o=0.0: tuple(m @ Vector((-x, .045 + o, z - .3)))); b.text("BOO 13", .15, "ink", lambda x, z, o=0.0: tuple(m @ Vector((-x, .048 + o, z + .31))), 1)
    b.tube([(0, 1.78, .70), (0, 1.90, .74)], .06, "ink", W, 8, level=0)


def pipe_organ(b):
    """3.4 m wide, 3.9 m tall. The keys are at the front."""
    b.block((0, .35, .55), (3.3, .80, 1.10), "wood_dark", .03); b.block((0, .35, 1.12), (3.42, .92, .08), "wood", .02); b.block((0, -.20, .42), (1.7, .40, .84), "wood", .02); b.block((0, .20, 1.42), (1.8, .34, .56), "wood_dark", .02)
    for k in range(2):
        z, y = .90 + k * .12, -.40 + k * .17
        b.block((0, y + .05, z - .045), (1.62, .30, .07), "wood_dark", .012); b.block((0, y, z), (1.42, .20, .035), "cream", .008)
        for i in range(23): b.plain((-.70 + i * .0638, y - .001, z + .018), (.004, .20, .004), "ink")
        for i in range(22):
            if i % 7 not in (2, 6): b.plain((-.668 + i * .0638, y + .035, z + .028), (.030, .13, .03), "ink")
        for s in (1, -1):
            for j in range(3): b.turned([(.020, 0), (.026, .03)], ("cream", "red", "cream")[j], 10, (s * (.76 + k * .06), .03, 1.16 + j * .10), RX(90))
    b.block((0, .00, 1.38), (.62, .03, .40), "wood", .01, RX(-12)); b.block((0, -.03, 1.37), (.46, .012, .30), "white", .004, RX(-12)); b.text("DOH! IN D MINOR", .042, "ink", lambda x, z, o=0.0: (x, -.040 - .21 * -z - o - .006, 1.45 + z), 1)
    for i in range(23):
        d = abs(i - 11); h = 1.05 + (.95 * (1 - d / 5) if d <= 5 else 1.15 * (d - 5) / 6 + .1); r = .062 if d < 6 else .070; x = (i - 11) * .142
        z = 1.72 if d < 7 else 1.16; y = .12 if d % 2 else .24
        if d >= 7: h += .56
        b.turned([(.022, 0), (r, .16), (r, .16 + h), (r * .82, .16 + h)], "brass" if d % 2 else "gold", 12, (x, y, z)); b.shape([(-.034, .24), (.034, .24), (.0, .36)], "ink", lambda u, v, o=0.0, x=x, y=y, z=z, r=r: (x + u, y - math.sqrt(max(0, r * r - u * u)) - .003 - o, z + v))
    b.block((0, .58, 2.3), (3.3, .10, 2.3), "maroon", .02)
    for s in (1, -1):
        b.block((s * 1.72, .35, 2.0), (.16, .62, 3.6), "wood_dark", .03); b.turned([(.05, 0), (.13, .10), (.13, .20), (.04, .30), (.002, .52)], "gold", 14, (s * 1.72, .35, 3.78))
        b.tube([(s * 1.05, .02, 1.14), (s * 1.05, .02, 1.40)], .018, "brass", W, 7, level=0); b.tube([(s * 1.05 - .16, .02, 1.46), (s * 1.05 - .09, .02, 1.38), (s * 1.05, .02, 1.36), (s * 1.05 + .09, .02, 1.38), (s * 1.05 + .16, .02, 1.46)], .013, "brass", W, 6, level=0); b.turned([(.08, 0), (.085, .015), (.02, .03)], "brass", 12, (s * 1.05, .02, 1.16))
        for dx, z in ((-.16, 1.46), (0, 1.40), (.16, 1.46)): candle(b, s * 1.05 + dx, .02, z)
        b.block((s * .26, -.52, .10), (.16, .30, .05), "brass", .015)
    b.block((0, -1.0, .58), (1.15, .40, .09), "red_dark", .035)
    for s in (1, -1):
        for y in (-1.14, -.86): b.tube([(s * .50, y, 0), (s * .47, y, .55)], .03, "wood_dark", W, 8, level=0)


def grave(b, kind=0):
    """Gravestones for snacks that did not make it."""
    b.block((0, .0, .06), (1.0, .42, .12), "grey", .03)
    if kind == 1:
        b.block((0, .02, .22), (.62, .32, .24), "grey", .04); b.block((0, .02, .80), (.20, .18, 1.10), "steel", .035); b.block((0, .02, 1.0), (.66, .17, .20), "steel", .035); ring(b, .23, .045, "steel", (0, .02, 1.0), AY, 22, 7)
        b.text("PIE", .16, "ink", front(-.142, 0, .22), 1)
    else:
        lean = RX(-5) @ RY(4 if kind == 2 else -2); w = .40 if kind else .36
        pts = [(-w, 0), (w, 0), (w, .66)] + [(w * math.cos(a), .66 + (.36 if not kind else .24) * math.sin(a)) for a in [math.pi * i / 12 for i in range(1, 12)]] + [(-w, .66)]
        m = at(0, .02, .08, lean)
        b.rings([[m @ Vector((x * k, y, z * (1 if k == 1 else .985))) for x, z in pts] for y, k in ((-.09, .95), (-.075, 1), (.075, 1), (.09, .95))], "steel", W, level=0)
        lines = (("RIP", .20, .74), ("CRISPS", .13, .53), ("CRUSHED", .09, .37)) if not kind else (("HERE LIES", .10, .68), ("LUNCH", .17, .50), ("TOO SHORT", .09, .33))
        for words, size, z in lines: b.text(words, size, "ink", lambda x, y, o=0.0, z=z: tuple(m @ Vector((x, -.093 - o, z + y))), 1)
    rs = []
    for r, z in ((1.0, .0), (.86, .10), (.5, .15), (.05, .16)): rs.append([(.44 * r * math.cos(t), -.95 + .72 * r * math.sin(t), z * (1 + .15 * noise(k))) for k, t in enumerate([2 * math.pi * i / 16 for i in range(16)])])
    b.rings(rs, "soil", W, level=0)
    for i in range(3): blob(b, (-.42 + .4 * i + .1 * noise(i), -.30 + .1 * noise(i, 2), .06), .07 + .05 * noise(i, 4), "leaf_dark", i, .2, 8, 5)


def spooky_books(b, light=False):
    """A library case full of old books, 1.6 m wide and 2.6 m tall."""
    b.block((0, .17, 1.3), (1.6, .04, 2.6), "wood_dark", .01)
    for s in (1, -1): b.block((s * .77, 0, 1.3), (.07, .38, 2.6), "leather", .015)
    for i in range(6): b.block((0, 0, .06 + i * .48), (1.5, .36, .05 if i else .12), "leather", .010)
    b.block((0, -.01, 2.60), (1.72, .44, .10), "leather", .03); b.block((0, -.20, 2.50), (1.5, .03, .12), "brown", .01)
    for r in range(5):
        x, z, k = -.72, .085 + r * .48 + (.035 if not r else 0), 0
        while x < .66:
            f = noise(r * 31 + k, 5); w = .035 + .045 * f; h = .26 + .12 * noise(k, r + 9); c = ("maroon", "navy", "olive", "brown", "teal", "red_dark", "charcoal", "tan")[int(noise(k * 3 + r, 7) * 8)]
            if r == 2 and .02 < x < .34: x += .30; continue
            if r == 4 and -.42 < x < -.12: x += .28; continue
            lean = RY(9) if f > .86 else None
            b.plain((x + w / 2, .0, z + h / 2), (w * .94, .24, h), c) if light else b.box((x + w / 2, .0, z + h / 2), (w * .94, .24, h), c, W, .16, lean, 0)
            if not light and f < .5: b.plain((x + w / 2, -.121, z + h * .75), (w * .80, .004, .02), "gold")
            x += w + (.05 if lean else .003); k += 1
    z = .085 + .96; b.ball((.17, -.01, z + .125), (.13, .12, .12), "cream", W, 16, 10); b.block((.17, -.07, z + .035), (.13, .10, .07), "cream", .02)       # a cookie-jar skull with a grin
    for s in (1, -1): b.ball((.17 + s * .045, -.105, z + .125), (.032, .03, .036), "ink", W, 10, 7)
    for i in range(4): b.plain((.13 + i * .027, -.1215, z + .035), (.005, .004, .04), "ink")
    z = .085 + 1.92; b.turned([(.06, 0), (.065, .012), (.015, .02), (.015, .06), (.03, .07)], "brass", 12, (-.27, -.02, z)); candle(b, -.27, -.02, z + .07, .13)


def dead_tree(b, light=False):
    n = 6 if light else 9
    def grow(p, d, l, r, depth, seed):
        pts, rs, q = [p], [r], Vector(p)
        for i in range(1, 4):
            d = (d + Vector((noise(seed, i) - .5, noise(seed + 3, i) - .5, .18 * (noise(seed + 5, i) - .25))) * .62).normalized(); q = q + d * (l / 3); pts.append(tuple(q)); rs.append(max(.012, r * (1 - .20 * i)))
        pipe(b, pts, rs, "leather" if depth > 1 else "brown", max(4, n - depth * 2))
        if depth >= (2 if light else 3): return
        for k in range(3 if depth else 4):
            a = seed + k * 2.2; way = (d * .55 + Vector((math.cos(a), math.sin(a), .30 + .3 * noise(seed, k)))).normalized(); grow(pts[3 if k < 2 else 2], way, l * (.62 + .16 * noise(seed + k, 2)), rs[3] * (.92 if not k else .72), depth + 1, seed * 3 + k * 7 + 1)
    grow((0, 0, -.05), Vector((.12, .05, 1)).normalized(), 2.5, .27, 0, 4)
    for i in range(6):
        a = i * 1.05 + .3; b.tube([(.10 * math.cos(a), .10 * math.sin(a), .42), (.32 * math.cos(a), .32 * math.sin(a), .10), (.62 * math.cos(a), .62 * math.sin(a), -.04)], [.13, .09, .03], "leather", W, 6, level=0)
    b.ball((.02, -.262, 1.32), (.10, .05, .16), "ink", W, 12, 8)


def jack_lantern(b, light=False):
    """A carved pumpkin, .9 m wide, with a grin that glows."""
    n = 32 if light else 48; R = lambda a: .43 + .035 * abs(math.cos(a * 4)) ** .7
    S = lambda a, t, o=0.0: ((R(a) * math.sin(t) + o) * math.cos(a), (R(a) * math.sin(t) + o) * math.sin(a), .36 - (.36 + o) * math.cos(t) - (.05 if t > 2.7 else 0))
    b.rings([[S(2 * math.pi * i / n, t) for i in range(n)] for t in (.35, .7, 1.1, 1.5, 1.9, 2.3, 2.65, 2.95)], lambda r, k: "orange", W, level=0)
    pipe(b, [(0, 0, .60), (.02, 0, .74), (.10, .02, .87)], [.080, .052, .046], "olive", 8)
    face = lambda x, z, o=0.0: S(-math.pi / 2 + x / .45, math.acos(max(-1, min(1, (.36 - z) / .36))), .012 + o)
    def patch_(pts, cols=6):       # follows the curve of the pumpkin
        lo, hi = min(p[0] for p in pts[0] + pts[1]), max(p[0] for p in pts[0] + pts[1])
        f = lambda line, x: next(a[1] + (c[1] - a[1]) * (x - a[0]) / (c[0] - a[0]) for a, c in zip(line, line[1:]) if a[0] - 1e-6 <= x <= c[0] + 1e-6)
        rows = [[(face(x, f(pts[0], x) * (1 - v) + f(pts[1], x) * v), (0, -1, 0)) for x in [lo + (hi - lo) * i / cols for i in range(cols + 1)]] for v in (0, .5, 1)]
        b.sheet(rows, GLOW, .004)
    for s in (1, -1): patch_(([(-.24, .40), (-.06, .40)], [(-.24, .41), (-.15, .56), (-.06, .41)]) if s < 0 else ([(.06, .40), (.24, .40)], [(.06, .41), (.15, .56), (.24, .41)]))
    patch_(([(-.045, .32), (.045, .32)], [(-.045, .325), (0, .39), (.045, .325)]), 4)
    patch_(([(-.30, .28), (-.20, .17), (-.13, .15), (-.13001 + .00002, .21), (-.05, .21), (-.04999, .12), (.05, .12), (.05001, .21), (.13, .21), (.13001, .15), (.20, .17), (.30, .28)], [(-.30, .29), (-.15, .245), (0, .235), (.15, .245), (.30, .29)]), 24)
    b.tube([(.08, .05, .78), (.24, .02, .82), (.30, -.10, .74), (.40, -.12, .70)], .012, "leaf_dark", W, 5, level=0)


# ------------------------------------------------------------------ theatre
def swan_boat(b):
    """The swan from act two, on a trolley. Beak at -Y, 3.4 m long; the seat is at y = .55."""
    b.block((0, .1, .30), (1.3, 2.6, .12), "wood", .03)
    for s in (1, -1):
        for y in (-.85, 1.05): wheel(b, s * .60, y, .20, .12, "gold", "ink", 18)
    rs = []
    for t in [i / 14 for i in range(15)]:
        y = -1.35 + 3.0 * t; w = .78 * math.sin(math.pi * (.06 + .86 * t)) ** .55; up = .30 * max(0, t - .7) ** 1.2 * 3 + .10 * (1 - t) ** 3; h = .92 + up
        rs.append([(w, y, h), (w * 1.02, y, h - .22), (w * .80, y, .48), (w * .4, y, .37), (-w * .4, y, .37), (-w * .80, y, .48), (-w * 1.02, y, h - .22), (-w, y, h), (-w * .84, y, h + .01), (-w * .74, y, .60 + up * .6), (w * .74, y, .60 + up * .6), (w * .84, y, h + .01)])
    b.rings(rs, lambda r, k: "gold" if k in (7, 11) else "wood" if k in (8, 9, 10) else "white", W, level=0)
    pipe(b, [(0, -1.05, .72), (0, -1.28, .98), (0, -1.38, 1.22), (0, -1.34, 1.50), (0, -1.18, 1.76), (0, -1.05, 2.00), (0, -1.04, 2.22), (0, -1.14, 2.39), (0, -1.34, 2.44)], [.34, .27, .20, .155, .135, .125, .125, .135, .15], "white", 18)
    b.ball((0, -1.38, 2.44), (.155, .20, .15), "white", W, 18, 12); b.rings([[(w * math.cos(t), y, z + h * math.sin(t)) for t in [2 * math.pi * i / 12 for i in range(12)]] for y, z, w, h in ((-1.50, 2.43, .10, .085), (-1.64, 2.39, .085, .055), (-1.80, 2.35, .05, .025))], "orange", W, level=0)
    b.ball((0, -1.56, 2.47), (.055, .05, .045), "ink", W, 10, 7)
    for s in (1, -1):
        b.ball((s * .125, -1.47, 2.50), (.03, .05, .04), "ink", W, 10, 7); b.ball((s * .148, -1.485, 2.51), (.008, .012, .012), "white", W, 6, 5)
        for i in range(6):                  # wings: long feathers in two layers
            y, z = -.55 + i * .27, .86 + .05 * i
            b.rings([[(s * (.80 + dx + .10 * k), y + k * .62 + dy * f, z + k * .34 + .21 * dz * f) for dx, dy, dz in ((.045, 0, 1), (.055, .02, 0), (.045, 0, -1), (0, 0, -1), (0, 0, 1))][::s] for k, f in ((0, .9), (.35, 1.1), (.75, .8), (1, .15))], "white" if i % 2 else "cream", W, level=0)
    pts = [(0, 1.45, 1.05), (0, 1.75, 1.35), (0, 1.90, 1.72)]
    for x in (-.24, 0, .24): pipe(b, [(x + p[0], p[1], p[2]) for p in pts], [.17, .12, .02], "white", 9)
    b.block((0, .55, .72), (1.05, .62, .22), "red", .08); b.block((0, .92, 1.08), (1.08, .20, .72), "red", .09, RX(-10)); b.tube([(-.55, 1.02, 1.42), (-.3, 1.05, 1.56), (0, 1.06, 1.60), (.3, 1.05, 1.56), (.55, 1.02, 1.42)], .045, "gold", W, 9, level=0)
    ring(b, .115, .026, "gold", (0, -1.33, 2.575), None, 18, 7)
    for i in range(6):
        a = i * 1.047; b.turned([(.024, 0), (.032, .07), (.002, .14)], "gold", 7, (.115 * math.cos(a), -1.33 + .115 * math.sin(a), 2.58))
    b.tube([(-.40, -.45, 1.02), (.40, -.45, 1.02)], .03, "gold", W, 8, level=0); b.tube([(0, 1.45, .32), (0, 1.75, .30), (0, 1.95, .55)], .025, "charcoal", W, 7, level=0)


def stage_flat(b, kind="forest"):
    """Painted scenery on a wooden frame, 3 m wide. Only the front is painted."""
    for x in (-1.2, 1.2):
        b.block((x, .06, 1.35), (.09, .06, 2.7), "wood", .012); b.tube([(x, .10, 1.9), (x, 1.0, .06)], .035, "wood_dark", W, 7, level=0); b.block((x, .55, .05), (.10, 1.05, .08), "wood", .015); b.block((x, .85, .15), (.30, .28, .14), "ink", .05)
    for z in (.35, 1.5, 2.6): b.block((0, .06, z), (2.5, .05, .09), "wood", .012)
    def board(pts, c, y=0.0, t=.03): b.rings([[(x, yy, z) for x, z in pts] for yy in (y + t / 2, y - t / 2)], c, W, level=0)
    f = lambda y: front(y - .017)
    if kind == "forest":
        for x, h, w, c, y in ((-1.0, 3.5, .62, "leaf_dark", 0), (.95, 3.3, .66, "leaf_dark", 0), (0, 3.75, .74, "leaf", -.035)):
            pts = [(x - .10, .0), (x + .10, .0), (x + .10, .55), (x + w, .55), (x + w * .55, h * .42), (x + w * .80, h * .42), (x + w * .36, h * .70), (x + w * .52, h * .70), (x, h), (x - w * .52, h * .70), (x - w * .36, h * .70), (x - w * .80, h * .42), (x - w * .55, h * .42), (x - w, .55), (x - .10, .55)]
            board(pts, c, y); b.shape([(x - .10, .02), (x + .10, .02), (x + .10, .56), (x - .10, .56)], "brown", f(y - .002))
            for i in range(3): b.shape([(x - w * (.62 - i * .16), .75 + i * h * .25), (x + w * (.5 - i * .14), .75 + i * h * .25), (x + w * (.3 - i * .1), .86 + i * h * .25), (x - w * (.4 - i * .1), .86 + i * h * .25)], "leaf_dark" if c == "leaf" else "leaf", f(y - .002))
        board([(-1.5, 0), (1.5, 0), (1.5, .26), (1.2, .42), (.9, .24), (.55, .46), (.2, .26), (-.2, .44), (-.6, .24), (-.95, .46), (-1.25, .26), (-1.5, .38)], "leaf", -.075); b.ball((.62, -.10, .55), (.14, .02, .14), "red", W, 14, 7); b.block((.62, -.095, .36), (.10, .02, .22), "cream", .006)
    else:
        top_ = []
        for i in range(6): top_ += [(1.5 - i * .5, 2.55), (1.5 - i * .5, 2.85), (1.25 - i * .5, 2.85), (1.25 - i * .5, 2.55)]
        board([(-1.5, 0), (1.5, 0)] + top_[:-1] + [(-1.5, 2.55)], "steel", 0)
        for x in (-1.0, 1.0):
            board([(x - .36, 0), (x + .36, 0), (x + .36, 3.1), (x + .44, 3.1), (x, 4.0), (x - .44, 3.1), (x - .36, 3.1)], "grey", -.035); b.shape([(x - .43, 3.12), (x + .43, 3.12), (x, 3.97)], "maroon", f(-.037)); b.shape([(x - .12, 2.1), (x + .12, 2.1), (x + .12, 2.5), (x, 2.68), (x - .12, 2.5)], "mustard", f(-.037))
        b.shape([(-.45, .02), (.45, .02), (.45, 1.3)] + [(.45 * math.cos(a), 1.3 + .5 * math.sin(a)) for a in [math.pi * i / 10 for i in range(1, 10)]] + [(-.45, 1.3)], "wood_dark", f(-.002)); b.shape(circle(.05, 10, .30, .95), "gold", f(-.004))
        for i in range(12): x = (-1.3 + .52 * i) % 2.6 - 1.3; z = .35 + .42 * (i % 6); (abs(x) > .5 or z > 1.95) and b.shape([(x - .14, z), (x + .14, z), (x + .14, z + .14), (x - .14, z + .14)], "tile_b", f(-.002 if abs(abs(x) - 1) > .5 else -.037))


def stage_curtain(b, light=False):
    """Heavy red folds, 2.4 m wide and 5 m tall, with a gold hem."""
    n = 24 if light else 60; f = lambda u, z: .13 * math.sin(u * 2 * math.pi * 6) * (1 - .35 * z / 5) + .04 * math.sin(u * 17 + z)
    cols = lambda z, o: [(-1.2 + 2.4 * i / n, f(i / n, z) + o, z) for i in range(n + 1)]
    for z0, z1, c in ((.02, .10, "gold"), (.10, .34, "red_dark"), (.34, .42, "gold"), (.42, 5.0, "red")):
        zs = [z0, z1] if z1 < 1 else [z0, 1.6, 3.3, z1]
        b.rings([cols(z, -.02) + cols(z, .02)[::-1] for z in zs], c, W, (False, False), 0)
    b.tube([(-1.25, 0, 5.02), (1.25, 0, 5.02)], .05, "gold", W, 10, level=0)
    for i in range(7): ring(b, .07, .014, "brass", (-1.1 + i * .366, 0, 5.02), AX, 12, 5)


def dressing_table(b):
    """A star's mirror with bulbs all round. Leaves room for lipstick."""
    b.block((0, 0, .74), (1.4, .52, .06), "white", .02); b.block((-.48, .02, .37), (.40, .46, .70), "teal", .02); b.block((.48, .02, .37), (.40, .46, .70), "teal", .02)
    for s in (1, -1):
        for z in (.18, .40, .60): b.block((s * .48, -.215, z), (.35, .02, .18), "cream", .008); b.ball((s * .48, -.235, z), .016, "gold", W, 8, 6)
    b.block((0, .20, 1.36), (1.24, .07, 1.10), "white", .03); b.block((0, .162, 1.36), (.92, .012, .80), "glass", .004); b.shape([(-.40, 1.02), (-.18, 1.02), (.30, 1.72), (.08, 1.72)], "white", front(.1535))
    for i in range(5):
        for z in (.89, 1.83): b.ball((-.52 + i * .26, .14, z), .040, GLOW, W, 10, 7)
    for i in range(3):
        for s in (1, -1): b.ball((s * .54, .14, 1.12 + i * .24), .040, GLOW, W, 10, 7)
    for i, c in enumerate(("red", "maroon", "orange")): b.turned([(.016, 0), (.016, .05), (.012, .05), (.012, .08), (.004, .09)], c, 9, (.28 + i * .06, -.10 + .03 * (i % 2), .77))
    b.turned([(.07, 0), (.075, .02), (.075, .07), (.06, .09), (.015, .10), (.015, .12)], "maroon", 16, (-.36, -.06, .77)); b.shape(circle(.06, 14, .22, 1.56), "red", front(.150)); b.shape([(-.14, 0), (.14, 0), (.14, .17), (-.14, .17)], "cream", lambda x, z, o=0.0: (-.28 + x, .149 - o, 1.50 + z)); b.text("BREAK A LEG", .038, "red_dark", front(.147, -.28, 1.585), 1)
    b.turned([(.17, .44), (.19, .46), (.19, .52), (.16, .54)], "red", 20, (0, -.62, 0)); b.turned([(.15, 0), (.03, .03), (.03, .45)], "gold", 14, (0, -.62, 0))


def grand_piano(b):
    """Keys at -Y, 1.5 m wide, 2.0 m deep, lid open."""
    top_ = [(-.74, -.62), (.74, -.62), (.74, .05), (.62, .42), (.30, .72), (.12, 1.10), (-.22, 1.32), (-.58, 1.26), (-.74, 1.0)]
    o = lambda i, z: [(x * (1 - i), .2 + (y - .2) * (1 - i), z) for x, y in top_]
    b.rings([o(.03, .62), o(0, .65), o(0, .96), o(.015, .98), o(.05, .98), o(.055, .90)], lambda r, k: "ink" if r < 4 else "gold", W, level=0)
    for i in range(14): b.tube([(-.60 + i * .085, -.20, .912), (-.62 + i * .066, .95 - max(0, i - 4) * .085, .912)], .003, "brass", W, 3, level=0)
    b.block((0, -.76, .72), (1.48, .36, .10), "ink", .02); b.block((0, -.80, .785), (1.24, .20, .03), "white", .006); b.block((0, -.66, .84), (1.30, .04, .13), "ink", .012)
    for s in (1, -1): b.block((s * .69, -.76, .80), (.10, .36, .12), "ink", .03)
    for i in range(35): b.plain((-.60 + i * .0355, -.80, .8005), (.003, .20, .002), "charcoal")
    for i in range(35):
        if i % 7 not in (2, 6): b.plain((-.582 + i * .0355, -.765, .806), (.018, .12, .016), "ink")
    m = at(-.74, 0, .99, RY(-38)); b.rings([[m @ Vector((x + .74, y, z)) for x, y in top_ if y > -.3 or True] for z in (0, .03)], "ink", W, level=0); b.tube([(.52, .0, .97), (.30, .0, 1.80)], .014, "gold", W, 7, level=0)
    for x, y in ((-.60, -.50), (.60, -.50), (-.38, 1.05)): b.turned([(.045, 0), (.05, .06), (.035, .08), (.06, .50), (.08, .64)], "ink", 12, (x, y, 0)); b.turned([(.05, 0), (.05, .04)], "brass", 12, (x, y, 0))
    b.tube([(0, -.30, .64), (0, -.42, .14)], .025, "ink", W, 7, level=0)
    for x in (-.07, .07): b.block((x, -.48, .10), (.05, .18, .025), "brass", .008)
    b.block((0, -.52, 1.10), (.62, .02, .26), "ink", .008, RX(-14)); b.block((0, -.542, 1.10), (.46, .008, .22), "white", .003, RX(-14)); b.block((0, -1.35, .50), (.76, .36, .10), "red_dark", .035)
    for x in (-.32, .32):
        for y in (-1.48, -1.22): b.tube([(x, y, 0), (x, y, .47)], .022, "ink", W, 7, level=0)


def stage_chandelier(b, light=False):
    """Hangs from its own chain: z = 0 is the bottom, the chain ends at 3.4 m."""
    n = 14 if light else 28
    b.tube([(0, 0, 1.6), (0, 0, 3.4)], .025, "gold", W, 7, level=0); b.turned([(.004, 0), (.10, .12), (.16, .30), (.08, .46), (.05, .8), (.14, 1.0), (.05, 1.2), (.04, 1.65)], "gold", 16)
    for r, z, k in ((1.45, .62, 14), (.85, 1.18, 8)):
        ring(b, r, .035, "gold", (0, 0, z), None, n, 7)
        for i in range(k):
            a = 2 * math.pi * i / k; x, y = r * math.cos(a), r * math.sin(a); b.turned([(.02, .03), (.06, .05), (.065, .08), (.02, .08)], "brass", 5 if light else 8, (x, y, z)); b.turned([(.022, .08), (.022, .22), (.030, .25), (.022, .33), (.002, .38)], lambda q, j: "cream" if q < 1 else GLOW, 5 if light else 8, (x, y, z)); light or b.turned([(.002, -.24), (.030, -.14), (.004, -.03)], "glass", 6, (x, y, z))
        for i in range(6):
            a = math.pi * i / 3; b.tube([(.05 * math.cos(a), .05 * math.sin(a), z + .42), (r * .5 * math.cos(a), r * .5 * math.sin(a), z + .20), (r * math.cos(a), r * math.sin(a), z)], .012, "brass", W, 5, level=0)


# ------------------------------------------------------------------ film studio
def film_crane_car(b):
    """An open pick-up with a camera on a long arm. Nose at -Y, 4.9 m long."""
    ar = lambda y: [(y + .46 * math.cos(math.radians(a)), .34 + .46 * math.sin(math.radians(a))) for a in range(10, 171, 20)]
    extrude(b, [(-2.35, .38), (-2.40, .72), (-2.25, .98), (-1.2, 1.10), (2.30, 1.10), (2.36, 1.0), (2.36, .40)] + ar(1.45) + ar(-1.45), -.92, .92, "mustard", .06); b.plain((0, 0, .42), (1.55, 4.3, .22), "ink")
    b.block((0, -.25, 1.125), (1.60, 1.5, .02), "ink", .006); b.block((0, 1.35, 1.12), (1.74, 1.9, .04), "charcoal", .01)
    b.block((0, -1.06, 1.38), (1.56, .05, .52), "glass", .02, RX(-24)); b.tube([(-.80, -1.0, 1.10), (-.80, -1.16, 1.60), (.80, -1.16, 1.60), (.80, -1.0, 1.10)], .028, "ink", W, 8, level=0)
    for s in (1, -1):
        for y in (-1.45, 1.45): wheel(b, s * .84, y, .37, .24, "steel")
        b.block((s * .42, -.12, 1.16), (.56, .52, .14), "red_dark", .05); b.block((s * .42, .18, 1.42), (.56, .12, .52), "red_dark", .05, RX(-8)); b.block((s * .62, -2.36, .78), (.32, .10, .18), GLOW, .04); b.block((s * .80, 2.36, .84), (.18, .06, .26), "red", .02)
        b.tube([(s * .86, .42, 1.12), (s * .86, .42, 1.95), (s * .55, .42, 2.05), (0, .42, 2.05)], .035, "ink", W, 8, level=0); b.block((s * .86, 1.40, 1.26), (.05, 1.8, .05), "ink", .015)
        for y in (.6, 2.2): b.block((s * .86, y, 1.19), (.05, .05, .16), "ink", .01)
        b.text("STUNT UNIT", .20, "ink", side(s * .925, s, 0, .86), 1)
    ring(b, .18, .018, "ink", (-.42, -.62, 1.36), RX(62), 20, 6); b.tube([(-.42, -.63, 1.36), (-.42, -.90, 1.18)], .02, "ink", W, 6, level=0)
    b.block((0, -2.40, .50), (1.8, .14, .20), "charcoal", .05); b.block((0, 2.38, .50), (1.8, .12, .20), "charcoal", .05); b.block((0, -2.385, .78), (.62, .04, .16), "ink", .02)
    b.turned([(.34, 1.13), (.34, 1.20), (.16, 1.24), (.13, 1.90), (.18, 1.94), (.18, 2.06)], "charcoal", 20, (0, 1.30, 0)); b.block((0, 1.30, 2.18), (.34, .34, .28), "red", .05)
    for x in (-.09, .09): b.tube([(x, 2.25, 1.86), (x, 1.3, 2.20), (x, -2.3, 3.45)], .036, "steel", W, 8, level=0)
    for i in range(10):
        t = i / 9; y, z = 1.0 - 3.2 * t, 2.31 + 1.08 * t; b.tube([(-.09, y, z), (.09, y - .15, z + .05)], .013, "steel", W, 5, level=0)
    for y in (2.10, 2.30): b.turned([(.26, -.05), (.28, -.03), (.28, .03), (.26, .05)], "ink", 20, (0, y, 1.84), AY)
    b.tube([(0, -2.28, 3.45), (0, -2.34, 3.05)], .03, "ink", W, 8, level=0); b.block((0, -2.40, 2.94), (.26, .46, .28), "ink", .04)
    b.turned([(.09, 0), (.10, .18), (.13, .20), (.13, .28), (.10, .28)], "charcoal", 18, (0, -2.62, 2.94), RX(90)); b.shape(circle(.095, 18), "glass", front(-2.885, 0, 2.94))
    for y in (-2.32, -2.52): b.turned([(.13, -.035), (.14, -.02), (.14, .02), (.13, .035)], "charcoal", 18, (0, y, 3.20), AX)
    b.ball((.13, -2.22, 3.04), .025, "red", W, 8, 6)


def film_saloon(b):
    """The front of a western saloon, 5 m wide, with nothing but props behind it. Doors are painted on."""
    b.block((0, 0, 1.8), (5.0, .10, 3.6), "wood", .015)
    b.rings([[(x, y, z) for x, z in ((-2.55, 3.4), (2.55, 3.4), (2.55, 4.1), (1.5, 4.1), (1.2, 4.75), (-1.2, 4.75), (-1.5, 4.1), (-2.55, 4.1))] for y in (-.12, .06)], "red_dark", W, level=0)
    b.text("SALOON", .72, "mustard", front(-.125, 0, 4.12), 2); b.block((0, -.10, 3.42), (5.2, .30, .10), "cream", .02)
    for i in range(7): b.plain((0, -.052, .45 + i * .43), (4.98, .006, .018), "wood_dark")
    for s in (1, -1):
        b.block((s * 1.65, -.07, 1.75), (1.05, .06, 1.25), "cream", .015); b.shape([(-.44, -.54), (.44, -.54), (.44, .54), (-.44, .54)], "teal", front(-.102, s * 1.65, 1.75)); b.shape([(-.30, .0), (-.10, .0), (.20, .5), (.0, .5)], "glass", front(-.104, s * 1.65, 1.62)); b.block((s * 1.65, -.105, 1.75), (.05, .03, 1.15), "cream", .008); b.block((s * 1.65, -.105, 1.75), (.95, .03, .05), "cream", .008)
        b.block((s * .36, -.10, 1.10), (.66, .05, 1.05), "maroon", .015)
        for i in range(5): b.block((s * .36, -.13, .74 + i * .17), (.52, .03, .10), "red_dark", .010, RX(20))
        b.block((s * 2.42, -.55, 1.55), (.14, .14, 3.1), "wood_dark", .02); b.block((s * .74, -.07, 1.35), (.10, .08, 2.7), "cream", .015)
        b.tube([(s * 1.9, .07, 3.2), (s * 1.9, 1.35, .10)], .05, "tan", W, 7, level=0); b.block((s * 1.9, .72, .06), (.12, 1.35, .10), "tan", .015); b.block((s * 1.9, 1.15, .20), (.42, .34, .20), "charcoal", .07)
    b.shape([(-.68, .10), (.68, .10), (.68, 2.6), (-.68, 2.6)], "ink", front(-.052)); b.block((0, -.07, 2.66), (1.6, .08, .12), "cream", .015)
    b.block((0, -.32, 3.12), (5.2, .74, .07), "wood_dark", .02, RX(8)); b.block((0, -.42, .06), (5.0, .75, .12), "wood_dark", .02)
    for x in (-1.65, 1.65): b.block((x, .09, 1.8), (.12, .08, 3.4), "tan", .012)
    b.block((0, .09, 2.3), (4.8, .07, .12), "tan", .012); b.shape([(-.75, -.2), (.75, -.2), (.75, .2), (-.75, .2)], "cream", back(.062, 0, 1.5)); b.text("THIS SIDE BACK", .16, "ink", back(.065, 0, 1.5), 1)


def film_pod(b):
    """A moon lander made of plywood and kitchen foil. 4 m wide, 4.6 m tall."""
    n = 8
    b.turned([(1.15, 1.0), (1.45, 1.15), (1.45, 1.85), (1.15, 2.0)], lambda r, k: "gold" if k % 2 else "brass", n, (0, 0, 0), RZ(22.5)); b.turned([(.95, 2.0), (1.22, 2.35), (1.22, 3.1), (.80, 3.65), (.45, 3.72)], lambda r, k: "steel" if k % 2 else "white", n, (0, 0, 0), RZ(22.5))
    b.turned([(.30, 1.02), (.55, .55), (.50, .55), (.26, 1.0)], "charcoal", 20)
    for i in range(4):
        a = math.pi / 4 + i * math.pi / 2; c, s = math.cos(a), math.sin(a)
        b.tube([(1.25 * c, 1.25 * s, 1.75), (1.95 * c, 1.95 * s, .10)], .055, "gold", W, 8, level=0); b.tube([(1.2 * c, 1.2 * s, 1.15), (1.80 * c, 1.80 * s, .48)], .035, "brass", W, 7, level=0); b.turned([(.32, 0), (.34, .03), (.12, .10)], "gold", 18, (1.95 * c, 1.95 * s, 0))
    y = -1.13
    b.block((0, y - .02, 2.70), (.78, .10, .80), "charcoal", .04); b.block((0, y - .05, 2.70), (.66, .08, .68), "white", .06); b.shape(circle(.17, 18, 0, 2.78), "ink", front(y - .094)); ring(b, .18, .025, "gold", (0, y - .095, 2.78), AY, 20, 6)
    for s in (1, -1):
        b.block((s * 1.36, 0, 2.6), (.26, .60, .50), "grey", .05)
        for z in (2.45, 2.75): b.turned([(.04, 0), (.09, .14), (.07, .14)], "charcoal", 10, (s * 1.48, 0, z), RY(s * 90))
        b.tube([(s * .24, -1.38, 1.95), (s * .24, -1.75, .05)], .025, "steel", W, 7, level=0)
    for i in range(6): b.tube([(-.24, -1.43 - i * .062, 1.65 - i * .30), (.24, -1.43 - i * .062, 1.65 - i * .30)], .020, "steel", W, 6, level=0)
    b.tube([(.3, .2, 3.68), (.3, .2, 4.3)], .02, "steel", W, 6, level=0); b.turned([(.05, 0), (.30, .10), (.42, .24), (.40, .24), (.28, .12), (.04, .03)], "white", 20, (.3, .2, 4.25), RX(35)); b.tube([(-.4, .1, 3.68), (-.4, .1, 4.6)], .012, "ink", W, 5, level=0); b.ball((-.4, .1, 4.6), .04, "red", W, 8, 6)
    b.block((0, -1.345, 1.48), (.96, .03, .40), "cream", .01); b.text("SPACE", .20, "navy", front(-1.363, 0, 1.56), 1); b.text("(PLYWOOD)", .10, "red_dark", front(-1.363, 0, 1.38), 1)


def film_light(b):
    """A big soft lamp on a stand, shining towards -Y."""
    for i in range(3):
        a = i * 2.094 + .52; b.tube([(0, 0, .55), (.48 * math.cos(a), .48 * math.sin(a), .03)], .018, "ink", W, 6, level=0); b.ball((.48 * math.cos(a), .48 * math.sin(a), .03), .03, "charcoal", W, 8, 5)
    b.tube([(0, 0, .30), (0, 0, 1.3)], .024, "charcoal", W, 8, level=0); b.tube([(0, 0, 1.2), (0, 0, 2.05)], .017, "steel", W, 8, level=0); b.ball((.03, 0, 1.28), .035, "red", W, 8, 6)
    m = at(0, 0, 2.15, RX(14)); T = lambda p: m @ Vector(p)
    b.tube([T((-.36, .02, .0)), T((-.36, .02, -.24)), (0, 0, 2.02), T((.36, .02, -.24)), T((.36, .02, .0))], .016, "ink", W, 6, level=0)
    sq = lambda w, h, y: [T((x * w, y, z * h)) for x, z in ((1, -1), (1, 1), (-1, 1), (-1, -1))]
    b.rings([sq(.14, .14, .30), sq(.16, .16, .18), sq(.33, .27, .02), sq(.35, .29, -.20), sq(.32, .26, -.20), sq(.32, .26, -.17)], lambda r, k: "ink", W, level=0); b.shape([(-.32, -.26), (.32, -.26), (.32, .26), (-.32, .26)], GLOW, lambda x, z, o=0.0: tuple(T((x, -.175 - o, z))))
    for s in (1, -1):
        b.block(T((s * .47, -.29, 0)), (.26, .015, .50), "charcoal", .005, RX(14) @ RZ(s * 42)); b.block(T((0, -.29, s * .40)), (.62, .015, .24), "charcoal", .005, RX(14) @ RX(s * -42))
    b.tube([(0, .12, 2.05), (.10, .20, 1.2), (.18, .22, .10), (.42, .30, .02)], .012, "ink", W, 5, level=0)


def film_camera(b):
    """A studio film camera on a dolly, looking at -Y."""
    b.block((0, .1, .24), (.70, 1.20, .08), "charcoal", .025)
    for s in (1, -1):
        for y in (-.36, .56): b.turned([(.10, -.035), (.12, -.02), (.12, .02), (.10, .035)], "ink", 18, (s * .36, y, .12), AX)
    b.turned([(.16, .27), (.12, .34), (.09, .9), (.09, 1.15), (.14, 1.2)], "steel", 16); b.block((0, 0, 1.25), (.26, .34, .10), "charcoal", .025)
    b.block((0, .02, 1.48), (.30, .62, .36), "teal", .04); b.block((.156, .02, 1.48), (.02, .46, .24), "ink", .008)
    b.turned([(.08, 0), (.085, .16), (.12, .20), (.12, .30), (.09, .30)], "ink", 18, (0, -.28, 1.48), RX(90)); b.shape(circle(.088, 18), "glass", front(-.582, 0, 1.48)); b.block((0, -.66, 1.60), (.36, .20, .02), "ink", .006, RX(-10))
    for y in (-.17, .20): b.turned([(.19, -.05), (.21, -.035), (.21, .035), (.19, .05)], "charcoal", 26, (0, y, 1.86), AX); b.turned([(.05, -.055), (.05, .055)], "steel", 12, (0, y, 1.86), AX)
    b.tube([(-.10, .30, 1.56), (-.17, .46, 1.58), (-.17, .60, 1.58)], .035, "ink", W, 9, level=0); b.tube([(.08, .28, 1.30), (.16, .60, 1.12), (.18, .80, 1.06)], .014, "steel", W, 7, level=0); b.tube([(.18, .72, 1.085), (.18, .86, 1.04)], .024, "ink", W, 8, level=0)
    b.block((0, .62, .62), (.36, .34, .07), "red_dark", .03); b.tube([(0, .62, .27), (0, .62, .60)], .035, "steel", W, 8, level=0); b.ball((-.10, -.20, 1.70), .022, "red", W, 8, 6)
    b.block((-.157, .10, 1.44), (.012, .34, .16), "mustard", .004); b.text("TAKE 47", .085, "ink", side(-.165, -1, -.10 * -1, 1.44), 1)


def film_chair(b):
    """The director's folding chair. The name is on the back."""
    for y in (-.24, .24):
        for s in (1, -1): b.tube([(s * .27, y, .03), (-s * .27, y, .62)], .018, "wood", W, 7, level=0)
        b.block((0, y, .03), (.60, .05, .04), "wood", .012)
    for s in (1, -1):
        b.block((s * .28, 0, .63), (.05, .56, .04), "wood", .012); b.block((s * .28, .24, .92), (.04, .04, .62), "wood", .010); b.block((s * .28, -.22, .76), (.04, .04, .26), "wood", .010); b.block((s * .28, .0, .90), (.07, .56, .03), "wood", .012)
    b.block((0, 0, .62), (.52, .50, .025), "ink", .008); b.block((0, .24, 1.10), (.62, .03, .26), "ink", .010); b.text("DIRECTOR", .10, "white", back(.257, 0, 1.10), 1); b.text("SNACKS!", .11, "mustard", front(.223, 0, 1.10), 1)


def film_letters(b):
    """The famous sign on the hill, 30 m wide. Stand it on a slope, facing the town."""
    word = "SNACKWOOD"
    for i, c in enumerate(word):
        x, z, t = -13.2 + i * 3.3, 3.2 + .5 * (noise(i, 2) - .5), RY(6 * (noise(i) - .5))
        for o, ink in ((0, "white"), (.25, "steel")): b.text(c, 5.2, ink, lambda u, v, x=x, z=z, t=t, o=o: tuple(Vector((x, o, z)) + t @ Vector((u, 0, v))), 1)
        for s in (1, -1): b.tube([(x + s * .7, .30, -3), (x + s * .7, .30, z + .8)], .09, "wood_dark", W, 6, level=0); b.tube([(x + s * .7, .30, z), (x + s * .7, 2.6, -3)], .07, "wood_dark", W, 6, level=0)
    b.plain((0, .32, 2.4), (28.5, .10, .16), "wood_dark")


def film_trailer(b, light=False):
    """A star's silver trailer, 6 m along X, door on the front."""
    pr = [(-1.10, .55), (-1.18, .75), (-1.18, 2.1), (-1.0, 2.6), (-.6, 2.85), (.6, 2.85), (1.0, 2.6), (1.18, 2.1), (1.18, .75), (1.10, .55)]
    rs = []
    for x, k in ((-3.0, .72), (-2.92, .88), (-2.7, 1.0), (2.7, 1.0), (2.92, .88), (3.0, .72)): rs.append([(x, y * (.6 + .4 * k), 1.70 + (z - 1.70) * k) for y, z in pr])
    b.rings(rs, lambda r, k: "steel", W, level=0); b.plain((0, 0, .50), (5.2, 1.9, .16), "charcoal")
    f = front(-1.182)
    for s in (1, -1):
        b.shape([(-2.7, .95), (2.7, .95), (2.7, 1.12), (-2.7, 1.12)], "red", f if s > 0 else back(1.182))
        for x in (-.42, .42): b.turned([(.20, -.09), (.31, -.09), (.33, -.05), (.33, .05), (.31, .09), (.20, .09)], "ink", 20, (x + .9, s * 1.02, .33), AY)
    b.block((-1.35, -1.19, 1.62), (.86, .05, 1.86), "white", .02); b.block((-1.35, -1.215, 1.62), (.74, .03, 1.72), "steel", .015); b.shape(burst(.22, 5, .42), "gold", lambda x, y, o=0.0: (-1.35 + (x * math.cos(.314) - y * math.sin(.314)), -1.234 - o, 2.02 + (x * math.sin(.314) + y * math.cos(.314)))); b.ball((-1.06, -1.25, 1.5), .03, "gold", W, 9, 6); b.text("MR CRUMB", .12, "ink", front(-1.234, -1.35, 1.68), 1)
    for x in (.35, 1.75): b.block((x, -1.19, 1.85), (.96, .05, .66), "white", .02); b.block((x, -1.205, 1.85), (.84, .04, .54), "ink", .015); b.shape([(-.38, .0), (-.14, .0), (.02, .24), (-.38, .24)], "red", front(-1.227, x, 1.86)); b.shape([(.38, .0), (.14, .0), (-.02, .24), (.38, .24)][::-1], "red", front(-1.227, x, 1.86))
    b.block((-1.35, -1.40, .30), (.90, .42, .08), "charcoal", .02); b.block((-1.35, -1.32, .52), (.80, .24, .07), "charcoal", .02)
    for x in (-1.72, -.98): b.block((x, -1.42, .14), (.05, .34, .28), "charcoal", .01)
    if not light:
        for i in range(13): x = 1.0 * 0 - .2 + i * .24; b.sheet([[((x + dx, -1.18 - .9 * t, 2.62 - .42 * t), (0, -.4, .9)) for dx in (0, .24)] for t in (0, .5, 1)], "red" if i % 2 else "cream", .006); b.sheet([[((x + dx, -1.18 - .9 * t, 2.60 - .42 * t), (0, .4, -.9)) for dx in (0, .24)] for t in (0, .5, 1)], "red" if i % 2 else "cream", .006)
        for x in (-.2, 2.92): b.tube([(x, -1.18, 2.0), (x, -2.06, 2.2)], .016, "white", W, 6, level=0)
        b.block((1.6, .2, 2.95), (.80, .60, .22), "white", .05); b.tube([(-1.4, .4, 2.8), (-1.4, .4, 3.4)], .014, "ink", W, 5, level=0); b.tube([(3.0, 0, .55), (3.45, 0, .50)], .05, "charcoal", W, 8, level=0); b.tube([(3.35, 0, .0), (3.35, 0, .55)], .035, "steel", W, 8, level=0)


# ------------------------------------------------------------------ police station
def police_car(b, light=False):
    """The hatchback in uniform."""
    car(b, light, "navy")
    for s in (1, -1):
        g = side(s * .8615, s); b.shape([(s * y, z) for y, z in ((-.70, .40), (.82, .40), (.82, .92), (-.70, .92))][::s], "white", g)
        b.text("POLICE", .28, "navy", lambda x, z, g=g, s=s: g(x + s * .06, .66 + z, .003), 1)
        if not light: b.shape(burst(.13, 7, .7), "gold", lambda x, z, o=0.0, s=s, g=g: g(x + s * 1.12, .70 + z, .003))
        b.block((s * .34, .20, 1.60), (.56, .24, .15), "red" if s > 0 else "iris_blue", .04); b.block((s * .34, .20, 1.60), (.30, .27, .07), GLOW, .02)
    b.block((0, .20, 1.525), (1.34, .30, .05), "ink", .015); b.block((0, .20, 1.61), (.13, .26, .17), "steel", .03)
    b.shape([(-.50, -1.60), (.50, -1.60), (.50, -1.24), (-.50, -1.24)], "white", lambda x, y, o=0.0: (x, y, .9405 + (y + 1.0) * .1413 * 1.0 + .012 + o)); b.text("BUN 12", .24, "navy", lambda x, y, o=0.0: (x, -1.42 + y, .9405 + (-.42 + y) * .1413 + .016 + o), 1)
    if not light:
        b.tube([(-.55, -2.10, .34), (-.55, -2.16, .70), (.55, -2.16, .70), (.55, -2.10, .34)], .030, "ink", W, 8, level=0); b.tube([(.55, 1.5, 1.2), (.60, 1.75, 1.95)], .008, "ink", W, 4, level=0)


def cell_bars(b, door=False):
    """A 2 m piece of cell front, 3.2 m tall. The door version has its door pushed wide open."""
    for z in (.06, 3.14): b.block((0, 0, z), (2.0, .14, .12), "charcoal", .02)
    xs = (-.94, -.82, .82, .94) if door else [-.94 + i * .1567 for i in range(13)]
    for x in xs: b.tube([(x, 0, .10), (x, 0, 3.10)], .024, "steel", W, 8, level=0)
    if not door:
        for z in (1.0, 2.3): b.block((0, 0, z), (2.0, .06, .07), "grey", .012)
        return
    b.block((0, 0, 2.42), (1.76, .08, .09), "grey", .015)
    for i in range(9): b.tube([(-.64 + i * .16, 0, 2.44), (-.64 + i * .16, 0, 3.10)], .024, "steel", W, 8, level=0)
    m = at(-.78, 0, 0, RZ(-98))         # hinged at the left, swung out
    for z in (.14, 1.05, 2.32): b.block(m @ Vector((.76, 0, z)), (1.50, .06, .08), "grey", .012, RZ(-98))
    for i in range(10): p = m @ Vector((.03 + i * .162, 0, 0)); b.tube([(p.x, p.y, .14), (p.x, p.y, 2.32)], .022, "steel", W, 8, level=0)
    b.block(m @ Vector((1.36, 0, 1.15)), (.20, .12, .28), "brass", .02, RZ(-98)); b.turned([(.022, -.07), (.022, .07)], "ink", 10, m @ Vector((1.36, 0, 1.17)), RZ(-98) @ AY)


def clue_board(b):
    """The donut case. Red string everywhere. Hangs with its middle at z = 0."""
    b.block((0, .02, 0), (3.0, .06, 1.7), "wood_dark", .015); b.block((0, -.008, 0), (2.86, .02, 1.56), "card", .004)
    f = lambda o=0.0: front(-.020 - o)
    spots = [(-1.15, .45), (-.45, .55), (.35, .48), (1.12, .42), (-1.10, -.38), (-.38, -.42), (.48, -.45), (1.15, -.35), (0, .03)]
    def card(x, z, w, h, c, a, o): b.shape([(x + u * math.cos(a) - v * math.sin(a), z + u * math.sin(a) + v * math.cos(a)) for u, v in ((-w, -h), (w, -h), (w, h), (-w, h))], c, f(o))
    for i, (x, z) in enumerate(spots[:-1]):
        a = .16 * (noise(i) - .5) * 2; card(x, z, .21, .24, "white", a, 0)
        if i in (1, 6): b.shape(circle(.13, 18, x, z + .03), "tan", f(.003)); b.shape(circle(.13, 18, x, z + .045, .115), "red", f(.005)); b.shape(circle(.042, 12, x, z + .04), "white", f(.007))
        elif i in (0, 3, 5):
            card(x, z + .02, .17, .17, "teal", a, .003); b.shape(circle(.08, 16, x, z + .06, .09), ("skin2", "skin3", "skin1")[i % 3], f(.005)); b.shape([(x - .13, z - .145), (x + .13, z - .145), (x + .08, z - .03), (x - .08, z - .03)], "ink", f(.005)); b.shape([(x - .085, z + .05), (x + .085, z + .05), (x + .085, z + .085), (x - .085, z + .085)], "ink", f(.007))
        else:
            for k in range(5): card(x - .02 * (k % 2), z + .15 - k * .07, .15 - .03 * (k % 2), .010, "ink" if k else "red_dark", a, .003)
    card(0, .03, .36, .22, "mustard", -.04, .002); b.text("WHO ATE", .13, "ink", front(-.026, 0, .10), 1); b.text("IT ALL?", .13, "red_dark", front(-.026, 0, -.04), 1)
    for i, j in ((0, 1), (1, 2), (2, 3), (4, 5), (5, 6), (6, 7), (1, 8), (5, 8), (3, 8), (4, 8), (7, 2)):
        a, c = spots[i], spots[j]; b.tube([(a[0], -.040, a[1] + .20), (c[0], -.040, c[1] + .20)], .0065, "red", W, 4, level=0)
    for x, z in spots: b.ball((x, -.035, z + .20), .022, "red", W, 9, 6)


def police_desk(b):
    """The sergeant's front desk, 4 m along X and 1.15 m tall. The public stands at -Y."""
    b.block((0, .05, .55), (3.9, .70, 1.06), "navy", .03); b.block((0, 0, .06), (3.96, .84, .12), "charcoal", .02); b.block((0, -.02, 1.11), (4.1, .92, .08), "wood", .025)
    for i in range(5): b.block((-1.54 + i * .77, -.31, .58), (.66, .03, .76), "navy_dark", .012)
    b.shape(circle(.30, 26), "gold", front(-.331, 0, .60)); pts = burst(.40, 7, .74); b.rings([[(x, y, .60 + z) for x, z in pts] for y in (-.31, -.345)], "gold", W, level=0); b.shape(circle(.22, 24), "navy", front(-.348, 0, .60)); b.text("12", .26, "gold", front(-.351, 0, .60), 1)
    for s in (1, -1): b.text("PRECINCT" if s < 0 else "TO SERVE", .20, "gold", front(-.329, s * 1.17, .60), 1)
    b.turned([(.06, 0), (.062, .012), (.05, .045), (.012, .065), (.012, .08)], "gold", 16, (.62, -.22, 1.15)); b.block((-1.25, .02, 1.21), (.44, .30, .10), "charcoal", .03); b.tube([(-1.47, .02, 1.30), (-1.36, .0, 1.33), (-1.14, .0, 1.33), (-1.03, .02, 1.30)], .035, "ink", W, 9, level=0)
    b.block((1.28, .06, 1.19), (.50, .36, .08), "white", .01, RZ(8)); b.block((1.28, .06, 1.24), (.46, .33, .02), "cream", .004, RZ(3)); b.block((-.45, .16, 1.17), (.62, .40, .03), "leather", .01); b.block((-.45, .16, 1.19), (.54, .34, .015), "white", .004)
    b.turned([(.035, 0), (.045, .02), (.05, .11), (.042, .11), (.036, .03)], "white", 14, (.20, .10, 1.15)); b.tube([(1.75, .22, 1.15), (1.75, .22, 1.55), (1.75, .05, 1.70)], .014, "brass", W, 7, level=0); b.turned([(.13, 0), (.08, .10), (.03, .13)], "leaf_dark", 16, (1.75, .0, 1.64)); b.ball((1.75, .0, 1.64), .04, GLOW, W, 9, 6)


def police_lockers(b, light=False):
    """Four grey lockers, 1.6 m along X, 2 m tall. One of them hides a snack habit."""
    b.block((0, .02, 1.02), (1.6, .48, 1.92), "steel", .015); b.plain((0, .02, .04), (1.5, .42, .08), "ink")
    for i in range(4):
        x = -.6 + i * .4
        if i == 2:
            b.plain((x, -.222, 1.02), (.36, .012, 1.82), "ink"); b.block((x, -.10, .92), (.35, .27, .02), "grey", .004); m = at(x + .18, -.23, 1.02, RZ(68)); b.block(m @ Vector((-.18, 0, 0)), (.36, .02, 1.82), "grey", .008, RZ(68))
            for k in range(3): b.turned([(.035, 0), (.075, .012), (.085, .03), (.075, .05), (.035, .06), (.03, .03)], "tan" if k % 2 else "maroon", 14, (x - .04 + .02 * k, -.24, .935 + k * .062))
            b.block((x, -.235, .30), (.28, .02, .30), "navy", .006); continue
        b.block((x, -.235, 1.02), (.375, .03, 1.84), "grey", .010); b.block((x + .13, -.26, 1.02), (.03, .03, .16), "ink", .008)
        for k in range(4): b.block((x, -.253, 1.62 + k * .05), (.22, .008, .018), "ink", .003)
        b.shape([(-.07, -.03), (.07, -.03), (.07, .03), (-.07, .03)], "cream", front(-.2515, x, 1.50))
    b.shape(circle(.085, 16, -.60, 1.25), "red", front(-.2515)); b.shape(circle(.028, 10, -.60, 1.25), "grey", front(-.2525)); b.shape(burst(.09, 6, .6), "mustard", front(-.2515, -.24, .62)); b.block((-.5, .02, 2.06), (.50, .36, .16), "card", .01); b.text("LOST SOCKS", .06, "ink", front(-.162, -.5, 2.06), 1)


for _n, _f, _l in (("castle_tower", castle_tower, 1), ("catapult", catapult, 0), ("castle_tub", castle_tub, 0), ("castle_armour", castle_armour, 1), ("castle_throne", castle_throne, 0), ("castle_horse", castle_horse, 0), ("castle_brazier", castle_brazier, 0),
                   ("coffin_car", coffin_car, 0), ("pipe_organ", pipe_organ, 0), ("spooky_books", spooky_books, 1), ("dead_tree", dead_tree, 1), ("jack_lantern", jack_lantern, 1),
                   ("swan_boat", swan_boat, 0), ("stage_curtain", stage_curtain, 1), ("dressing_table", dressing_table, 0), ("grand_piano", grand_piano, 0), ("stage_chandelier", stage_chandelier, 1),
                   ("film_crane_car", film_crane_car, 0), ("film_saloon", film_saloon, 0), ("film_pod", film_pod, 0), ("film_light", film_light, 0), ("film_camera", film_camera, 0), ("film_chair", film_chair, 0), ("film_letters", film_letters, 0), ("film_trailer", film_trailer, 1),
                   ("police_car", police_car, 1), ("clue_board", clue_board, 0), ("police_desk", police_desk, 0), ("police_lockers", police_lockers, 1)):
    PROPS[_n] = (_f, (1, 1) if _l else ())
for _k, _n in enumerate(("grave_crisps", "grave_cross", "grave_lunch")): PROPS[_n] = (lambda b, k=_k: grave(b, k), ())
for _k in ("forest", "castle"): PROPS["stage_flat_" + _k] = (lambda b, k=_k: stage_flat(b, k), ())
PROPS["cell_bars"] = (cell_bars, ()); PROPS["cell_door"] = (lambda b: cell_bars(b, True), ())
PROPS["sign_castle"] = (lambda b: signpost(b, ("CASTLE CRUMPET", "ROYAL FEAST TODAY", "WIPE YOUR HOOVES"), "navy", "mustard"), ())
PROPS["sign_haunted"] = (lambda b: signpost(b, ("GRIMSBY HOUSE", "NOBODY HOME", "HONESTLY"), "ink", "mustard"), ())
for _n, _w, _c, _i, _s in (("theatre", "GRAND VELVET", "maroon", "mustard", 8.0), ("studio", "BIGSHOT STUDIOS", "ink", "mustard", 9.0), ("precinct", "PRECINCT 12", "navy", "cream", 7.0)):
    PROPS["sign_" + _n] = (lambda b, a=(_w, _c, _i, _s): shop_sign(b, *a), ())
