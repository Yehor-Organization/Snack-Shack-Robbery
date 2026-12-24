"""Models for the scrapyard, the vineyard and the circus. Loaded by props.py. Metres; the front faces -Y."""


def _rx(a): return Matrix.Rotation(math.radians(a), 4, "X")
def _ry(a): return Matrix.Rotation(math.radians(a), 4, "Y")
def _rz(a): return Matrix.Rotation(math.radians(a), 4, "Z")


def _place(b, first, at=(0, 0, 0), rot=None):
    """Turns and moves everything made since vertex number `first`."""
    m = rot or Matrix()
    b.verts[first:] = [tuple(Vector(at) + m @ Vector(v)) for v in b.verts[first:]]


def _slat(b, c, s, color, rot=None):
    """A plain box that may be tilted: for boards, straps and scrap, of which there are many."""
    x, y, z = (k / 2 for k in s); m = rot or Matrix()
    b.rings([[Vector(c) + m @ Vector(p) for p in ((x, -y, zz), (x, y, zz), (-x, y, zz), (-x, -y, zz))] for zz in (-z, z)], color, W, level=0)


def _spoked(b, x, y, z, r, thick, color="wood_dark", hub="ink", spokes=10, n=26):
    """A wagon wheel in the YZ plane."""
    ring(b, r - thick, thick, color, (x, y, z), AX, n, 6)
    b.turned([(r * .11, -thick * 1.7), (r * .18, -thick * 1.2), (r * .18, thick * 1.2), (r * .11, thick * 1.7)], hub, 12, (x, y, z), AX)
    for i in range(spokes):
        a = 2 * math.pi * i / spokes
        b.tube([(x, y + r * .14 * math.cos(a), z + r * .14 * math.sin(a)), (x, y + (r - thick) * math.cos(a), z + (r - thick) * math.sin(a))], thick * .5, color, W, 5, level=0)


def _star(b, r, color, place): b.shape([(-p[1], p[0]) for p in burst(r, 5, .45)], color, place)


# ================================================================== the scrapyard
def _crushed(b, paint, seed, light=False):
    """A car after a very bad day: 1.8 wide, 4.1 long, 0.74 tall, standing on z = 0."""
    prof = [(-2.0, .06), (-2.04, .28), (-1.90, .42), (-1.45, .46), (-.95, .49), (-.42, .69), (.30, .73), (1.05, .69), (1.55, .50), (1.92, .46), (2.02, .30), (1.98, .06), (.7, .03), (-.7, .03)]
    xs = (-.86, -.80, 0, .80, .86) if light else (-.88, -.82, -.56, -.28, 0, .28, .56, .82, .88)
    rs = []
    for i, x in enumerate(xs):
        k = .93 if i in (0, len(xs) - 1) else 1
        rs.append([(x + .03 * (noise(seed + i, j) - .5), y * k + .10 * (noise(seed + i * 3, j + 5) - .5), .37 + (z - .37) * k + (.09 if z > .4 else .03) * (noise(seed + i * 7, j + 9) - .5)) for j, (y, z) in enumerate(prof)])
    b.rings(rs, lambda r, k: "ink" if k in (4, 7) else "brown" if (r * 5 + k * 3 + seed) % 11 == 0 else paint, W, level=0)
    for s in (1, -1):
        _slat(b, (s * .885, .30, .585), (.05, 1.15, .11), "ink", _rx(seed % 5 - 2)); _slat(b, (s * .90, .28, .585), (.05, .07, .15), paint)
        _slat(b, (s * .58, -2.0, .29), (.30, .08, .12), "steel" if (seed + s) % 3 else "cream", _ry(s * 6)); _slat(b, (s * .62, 1.99, .32), (.22, .08, .12), "red")
        for y in (-1.28, 1.30):
            if noise(seed, y) > .25 and not light: b.turned([(.17, -.07), (.27, -.07), (.28, -.03), (.28, .03), (.27, .07), (.17, .07)], "ink", 10 if light else 16, (s * .86, y, .285), AX); b.turned([(.16, -.075), (.16, .075)], "steel", 8 if light else 12, (s * .86, y, .285), AX)
    if not light:
        _slat(b, (.3, -1.5, .47), (.45, .30, .05), "brown", _ry(8)); _slat(b, (-.35, .5, .735), (.40, .5, .03), "brown", _ry(-5))
        b.tube([(-.75, -2.03, .13), (-.2, -2.13, .20), (.3, -2.05, .15), (.78, -2.10, .22)], .045, "charcoal", W, 7, level=0)


def scrap_stack(b, light=False, paints=("teal", "red_dark", "mustard"), seed=0):
    """Three squashed cars on top of each other. 2 x 4.4 x 2.3 m."""
    for i, c in enumerate(paints):
        v = len(b.verts); _crushed(b, c, seed + i * 13, light)
        _place(b, v, (.07 * (1 if (i + seed) % 2 else -1), .09 * (i - 1), .76 * i), _rz((180 if i == 1 else 0) + (4, -5, 3)[(i + seed) % 3]))
    if not light:
        b.block((.2, -.3, 2.27), (.8, .55, .05), "card_dark", .012, _ry(4)); b.turned([(.17, 0), (.28, .0), (.30, .04), (.30, .14), (.28, .18), (.17, .18)], "ink", 18, (-.35, .85, 2.17))


def scrap_cubes(b, light=False):
    """Cars pressed into cubes: a wall of 3.1 x 1.1 m, 2.9 m tall."""
    paint = ("red_dark", "iris_blue", "mustard", "steel", "teal", "tan", "orange", "olive")
    for i, (x, z, t) in enumerate(((-1.02, 0, 2), (0, 0, -3), (1.02, 0, 4), (-.98, .96, -4), (.04, .96, 3), (1.0, .96, -2), (-.50, 1.92, 5), (.55, 1.92, -5))):
        c = paint[i]; v = len(b.verts); b.block((0, 0, .475), (.93, .93, .94), c, .07)
        for f in range(4):
            if f == 1 and light: continue
            w = len(b.verts)
            for k in range(3 if light else 6):
                n = i * 31 + f * 7 + k; l = .28 + .42 * noise(n, 1)
                _slat(b, ((noise(n, 2) - .5) * (.80 - l), -.462, .14 + k * (.24 if light else .13)), (l, .05, .055 + .07 * noise(n, 3)), ("brown", paint[(i + k + 1) % 8], "charcoal", "steel", c)[int(noise(n, 4) * 5)], _ry((noise(n, 5) - .5) * 24))
            _place(b, w, (0, 0, 0), _rz(90 * f))
        for s in (-.22, .22):
            for q in (1, -1): b.plain((s, q * .492, .475), (.045, .012, .93), "ink")
            b.plain((s, 0, .950), (.045, .98, .012), "ink")
        _place(b, v, (x, .03 * (noise(i) - .5), z), _rz(t))


def car_crusher(b):
    """The press: 5 m along X, 3 m deep, 4.5 m tall, with somebody's estate car inside."""
    b.block((0, 0, .20), (5.0, 3.0, .40), "charcoal", .05); b.block((0, 0, .46), (4.6, 2.3, .14), "steel", .03)
    for i in range(10):
        b.shape([(-.12, -.13), (.10, -.13), (.22, .13), (0, .13)], "mustard", front(-1.503, -2.2 + i * .47, .20)); b.shape([(-.12, -.13), (.10, -.13), (.22, .13), (0, .13)], "mustard", back(1.503, -2.2 + i * .47, .20))
    for x in (-2.15, 2.15):
        for y in (-1.25, 1.25): b.block((x, y, 2.10), (.34, .34, 3.4), "mustard", .04); b.block((x, y, .52), (.52, .46, .22), "charcoal", .03)
        b.block((x, 0, 3.95), (.40, 2.9, .44), "mustard", .05)
    b.block((0, 0, 3.98), (4.7, 1.3, .50), "mustard", .06); b.block((0, -.68, 3.98), (2.7, .06, .40), "ink", .015); b.text("BIG SQUEEZE", .34, "mustard", front(-.715, 0, 3.98), 1)
    # The plate hangs on two rams
    b.block((0, 0, 1.82), (4.3, 2.1, .30), "red_dark", .05); b.block((0, 0, 2.03), (3.4, 1.2, .16), "charcoal", .03)
    for x in (-1.2, 1.2):
        b.turned([(.13, 2.05), (.13, 3.2)], "white", 18, (x, 0, 0)); b.turned([(.24, 2.9), (.27, 2.94), (.27, 3.74), (.24, 3.76)], "steel", 20, (x, 0, 0)); b.turned([(.27, 4.18), (.27, 4.42), (.22, 4.48), (.02, 4.49)], "steel", 20, (x, 0, 0))
        b.tube([(x + .28, 0, 3.15), (x + .55, -.2, 3.1), (x + .6, -.3, 3.5), (x + .4, -.3, 3.82)], .035, "ink", W, 7, level=0)
    v = len(b.verts); _crushed(b, "shirt_blue", 5); b.verts[v:] = [(x, y, z * 1.48) for x, y, z in b.verts[v:]]; _place(b, v, (0, 0, .53), _rz(90))
    # Controls and a lamp
    b.block((2.85, -1.1, .62), (.12, .12, 1.24), "charcoal", .02); b.block((2.85, -1.16, 1.36), (.46, .26, .56), "steel", .04)
    b.turned([(.09, 0), (.10, .02), (.09, .05), (.02, .06)], "red", 16, (2.76, -1.29, 1.46), _rx(90)); b.turned([(.05, 0), (.05, .03)], "leaf", 12, (2.98, -1.29, 1.46), _rx(90)); b.plain((2.85, -1.295, 1.23), (.30, .01, .10), "cream")
    b.turned([(.10, 4.17), (.10, 4.24)], "charcoal", 14, (2.15, -1.25, 0)); b.ball((2.15, -1.25, 4.30), (.10, .10, .12), "orange", W, 14, 9)


def magnet_crane(b):
    """On tracks, the arm reaching 6.8 m towards -Y and 9.4 m up, with a car stuck to the magnet. The base is 3 x 3.8 m."""
    for s in (1, -1):
        extrude(b, [(-1.55, .02), (-1.90, .30), (-1.90, .52), (-1.60, .82), (1.60, .82), (1.90, .52), (1.90, .30), (1.55, .02)], s * 1.15 - .30, s * 1.15 + .30, "ink", .05)
        for y in (-1.45, -.72, 0, .72, 1.45): b.turned([(.27, -.33), (.27, .33)], "steel", 16, (s * 1.15, y, .42), AX); b.turned([(.09, -.35), (.09, .35)], "charcoal", 10, (s * 1.15, y, .42), AX)
        for i in range(9): b.plain((s * 1.15, -1.5 + i * .375, .835), (.62, .16, .05), "charcoal")
    b.block((0, 0, .72), (1.9, 2.0, .40), "charcoal", .05); b.turned([(.80, .90), (.80, 1.12)], "steel", 24)
    b.block((0, .55, 1.72), (2.3, 2.6, 1.22), "orange", .12); b.block((0, 1.92, 1.66), (2.36, .36, 1.05), "charcoal", .10)
    for i in range(5): b.plain((0, 2.105, 1.36 + i * .14), (1.4, .02, .05), "ink")
    b.block((.66, .35, 2.38), (.75, .9, .14), "steel", .03); b.tube([(.70, .9, 2.3), (.70, .9, 2.95), (.70, 1.02, 3.05)], .07, "charcoal", W, 10, level=0); b.block((1.165, .55, 1.9), (.02, 1.7, .10), "cream", .005); b.block((1.165, .55, 1.68), (.02, 1.7, .10), "brown", .005)
    # Cab
    b.block((-.78, -1.05, 1.75), (.92, .90, 1.20), "orange", .07); b.block((-.78, -1.07, 2.62), (.86, .84, .66), "ink", .05); b.block((-.78, -1.05, 3.00), (1.0, 1.0, .10), "orange", .03)
    for x in (-1.20, -.36):
        for y in (-1.48, -.64): b.block((x, y, 2.62), (.07, .07, .72), "orange", .012)
    # The arm: four bars that come together at both ends
    a, e = Vector((.25, -.75, 1.75)), Vector((.25, -6.8, 9.3)); d = (e - a).normalized(); up = Vector((0, d.z, -d.y))
    bar = lambda t: .10 + .24 * min(1, t * 4, (1 - t) * 3.2)
    at = lambda t, sx, su: tuple(a + (e - a) * t + Vector((sx * bar(t), 0, 0)) + up * (su * bar(t)))
    ts = [i / 9 for i in range(10)]
    for sx in (1, -1):
        for su in (1, -1): b.tube([at(t, sx, su) for t in ts], .05, "orange", W, 6, level=0)
    for i in range(9):
        k = 1 if i % 2 else -1
        for su in (1, -1): b.tube([at(ts[i], k, su), at(ts[i + 1], -k, su)], .028, "orange", W, 5, level=0)
        for sx in (1, -1): b.tube([at(ts[i], sx, k), at(ts[i + 1], sx, -k)], .028, "orange", W, 5, level=0)
    b.turned([(.30, -.09), (.34, -.08), (.28, 0), (.34, .08), (.30, .09)], "charcoal", 22, (.25, -6.8, 9.3), AX)
    b.tube([(.25, 1.2, 2.3), (.25, 1.0, 4.2)], .07, "charcoal", W, 8, level=0)
    for s in (1, -1): b.tube([(.25 + s * .1, 1.0, 4.2), (.25 + s * .1, -6.5, 9.45)], .020, "ink", W, 5, level=0); b.tube([(.25 + s * .1, 1.0, 4.2), (.25 + s * .3, 1.7, 2.3)], .025, "ink", W, 5, level=0)
    # Magnet and its catch
    y = -7.12
    b.tube([(.25, y, 9.3), (.25, y, 7.5)], .025, "ink", W, 5, level=0)
    for i in range(3): t = i * 2.094; b.tube([(.25, y, 7.5), (.25 + .55 * math.cos(t), y + .55 * math.sin(t), 6.98)], .022, "ink", W, 5, level=0)
    b.turned([(.70, 6.60), (.78, 6.64), (.78, 6.84), (.60, 6.96), (.20, 7.02), (.02, 7.03)], "red", 30, (.25, y, 0)); b.turned([(.785, 6.70), (.80, 6.71), (.80, 6.77), (.785, 6.78)], "cream", 30, (.25, y, 0))
    v = len(b.verts); car(b, True, "leaf"); _place(b, v, (.25, y - .15, 5.10), _rz(24) @ _rx(7))
    for i, (dx, dy, dz) in enumerate(((.55, .2, 6.50), (-.45, -.35, 6.52), (.1, .62, 6.48))): b.block((.25 + dx, y + dy, dz), (.30, .10, .12), ("steel", "brown", "charcoal")[i], .02, _ry(i * 25))


def bus_office(b):
    """An old bus to walk into: 9 m along X and a 1.2 m bonnet at +X, 3.3 m wide. Doors: x 1.9 to 3.5 in the front (-Y) side, and the whole end at -X (y -0.8 to 0.8)."""
    c, r = "mustard", "brown"
    b.plain((0, 0, .015), (8.9, 3.1, .045), "wood_dark")
    for i in range(6): b.plain((0, -1.25 + i * .5, .040), (8.7, .46, .008), "wood" if i % 2 else "card_dark")
    # Long sides: low panel, posts, top panel. The front one has the door.
    for s, spans in ((-1, ((-4.45, 1.9), (3.5, 4.45))), (1, ((-4.45, 4.45),))):
        for x0, x1 in spans:
            m, l = (x0 + x1) / 2, x1 - x0
            b.block((m, s * 1.57, .52), (l, .12, 1.0), c, .025); b.plain((m, s * 1.500, .52), (l - .05, .03, .94), "olive"); b.plain((m, s * 1.635, .82), (l, .02, .07), "ink"); b.plain((m, s * 1.635, .34), (l, .02, .05), "ink")
        b.block((0, s * 1.57, 2.32), (8.9, .12, .52), c, .025); b.plain((0, s * 1.500, 2.32), (8.8, .03, .46), "cream")
        for x in (-4.38, -2.9, -1.42, .06, 1.84, 3.56, 4.38): b.block((x, s * 1.57, 1.54), (.13, .13, 1.06), c, .02)
        for i, (x, z, w, h) in enumerate(((-3.6, .62, .7, .34), (-.9, .30, .5, .22), (.9, .70, .42, .3), (-2.2, 2.38, .6, .22))): b.block((x + s * .3, s * 1.634, z), (w, .012, h), (r, "orange", "steel", r)[i], .004)
    b.block((-1.6, -1.66, 2.32), (2.5, .06, .40), "cream", .015); b.text("OFFICE", .34, "red_dark", front(-1.695, -1.6, 2.32), 1)
    # Ends
    for y in (-1.20, 1.20): b.block((-4.44, y, 1.30), (.12, .80, 2.56), c, .025)
    b.block((-4.44, 0, 2.40), (.12, 1.62, .36), c, .025)
    b.block((4.44, 0, .60), (.12, 3.1, 1.18), c, .025); b.block((4.44, 0, 2.42), (.12, 3.1, .34), c, .025)
    for y in (-1.5, 0, 1.5): b.block((4.44, y, 1.72), (.12, .12, 1.10), c, .02)
    extrude(b, [(-1.66, 2.56), (-1.42, 2.80), (-.80, 2.96), (.80, 2.96), (1.42, 2.80), (1.66, 2.56)], -4.55, 4.60, "tan", .05); b.plain((0, 0, 2.545), (8.8, 3.0, .02), "cream")
    # Bonnet
    b.block((5.05, 0, .62), (1.20, 1.9, 1.10), c, .14); b.block((5.655, 0, .62), (.05, 1.0, .74), "ink", .015)
    for i in range(6): b.plain((5.69, 0, .34 + i * .11), (.03, .9, .035), "steel")
    b.block((5.70, 0, .12), (.14, 2.6, .20), "steel", .04)
    for s in (1, -1):
        b.block((5.05, s * 1.12, .42), (1.0, .46, .30), "ink", .08); b.turned([(.13, 0), (.15, .02), (.14, .07), (.02, .09)], "white" if s > 0 else "ink", 18, (5.64, s * .72, .74), AX)
        for x in (-2.9,): b.turned([(.30, -.03), (.46, -.03), (.48, 0), (.46, .03), (.30, .03)], "ink", 20, (x, s * 1.66, .02), AY)
    # Lived in: chimney, flowers on the bonnet, a rack on the roof, a step and a curtain
    b.tube([(-3.4, .7, 2.8), (-3.4, .7, 3.5)], .08, "charcoal", W, 12, level=0); b.turned([(.17, 3.54), (.05, 3.68), (.01, 3.69)], "charcoal", 14, (-3.4, .7, 0)); b.tube([(-3.4, .7, 3.4), (-3.4, .7, 3.6)], .03, "steel", W, 6, level=0)
    b.turned([(.17, 1.16), (.24, 1.40), (.20, 1.40), (.18, 1.36)], "orange", 16, (5.05, .35, 0))
    for i in range(7): t = i * 2.4; b.tube([(5.05 + .06 * math.cos(t), .35 + .06 * math.sin(t), 1.36), (5.05 + .16 * math.cos(t), .35 + .16 * math.sin(t), 1.58 + .05 * (i % 3))], .012, "leaf", W, 5, level=0); b.ball((5.05 + .17 * math.cos(t), .35 + .17 * math.sin(t), 1.61 + .05 * (i % 3)), .055, ("red", "cream")[i % 2], W, 8, 6)
    b.block((-.9, 0, 3.02), (1.9, 1.7, .06), "wood", .015); b.block((-1.3, -.3, 3.24), (.7, .6, .38), "leather", .05); b.block((-.45, .2, 3.18), (.6, .8, .26), "teal", .05); b.block((2.2, .3, 2.99), (.8, .7, .12), "steel", .03)
    ring(b, .30, .09, "ink", (1.0, -.2, 3.05), None, 20, 8)


def dog_kennel(b):
    """The kennel and, fast asleep in front of it, the guard dog. 1.7 x 3 m."""
    b.block((0, .75, .06), (1.40, 1.45, .12), "wood_dark", .02)
    for s in (1, -1): b.block((s * .62, .75, .56), (.08, 1.35, .92), "red_dark", .02)
    b.block((0, 1.40, .56), (1.26, .08, .92), "red_dark", .02)
    for s in (1, -1): b.block((s * .50, .10, .56), (.28, .08, .92), "red_dark", .02)
    for y in (.10, 1.40): b.rings([[(x, y + d, z) for x, z in ((-.66, 1.0), (.66, 1.0), (.08, 1.52), (-.08, 1.52))] for d in (-.04, .04)], "red_dark", W, level=0)
    b.block((0, .72, 1.66), (.20, 1.70, .07), "charcoal", .02)
    b.shape([(-.36, 0), (.36, 0), (.36, .55), (.22, .80), (0, .90), (-.22, .80), (-.36, .55)], "ink", front(.115, 0, .12))
    for s in (1, -1): b.block((s * .43, .72, 1.30), (1.02, 1.66, .07), "steel", .02, _ry(s * 42)); b.block((s * .30, .58, 1.46), (.40, .5, .03), "brown", .008, _ry(s * 42))
    b.block((0, -.02, 1.17), (.78, .05, .20), "cream", .015); b.text("FLUFFY", .16, "ink", front(-.049, 0, 1.17), 1)
    # Bed, dog, bowl, bone and chain
    b.turned([(.70, 0), (.76, .03), (.74, .07), (.55, .06), (.02, .06)], "teal", 26, (.05, -.85, 0))
    c = "tan"
    b.ball((.12, -.78, .27), (.50, .32, .23), c, W, 20, 12, _rz(12)); b.ball((.42, -.66, .24), (.25, .26, .20), c, W, 16, 10); b.ball((-.18, -.88, .30), (.27, .26, .20), c, W, 16, 10)
    b.ball((.10, -.80, .385), (.30, .24, .13), "brown", W, 16, 9)
    b.ball((-.46, -1.04, .27), (.20, .18, .165), c, W, 18, 11); b.ball((-.61, -1.14, .205), (.15, .12, .09), "cream", W, 16, 9, _rz(35)); b.ball((-.735, -1.225, .235), (.045, .05, .036), "ink", W, 10, 7)
    for s in (1, -1): q = Vector((-.47, -1.04, .30)) + _rz(35) @ Vector((.02, s * .17, .02)); b.ball(tuple(q), (.115, .045, .13), "brown", W, 12, 8, _rz(35) @ _rx(-s * 28)); p = Vector((-.47, -1.04, .30)) + _rz(35) @ Vector((-.150, s * .080, .055)); b.tube([tuple(p + _rz(35) @ Vector((.02, -s * .04, 0))), tuple(p + Vector((0, 0, -.012))), tuple(p + _rz(35) @ Vector((.045, s * .035, 0)))], .010, "ink", W, 5, level=0)
    for x, y in ((-.52, -.80), (-.34, -1.24)): b.tube([(x + .20, y + .06, .12), (x - .05, y - .04, .10), (x - .20, y - .10, .10)], [.075, .065, .070], c, W, 10, level=0); b.ball((x - .22, y - .11, .10), (.085, .075, .060), "cream", W, 10, 7)
    b.tube([(.62, -.60, .20), (.74, -.80, .13), (.66, -1.05, .11), (.48, -1.16, .11)], [.06, .055, .045, .025], c, W, 9, level=0); ring(b, .185, .026, "red", (-.32, -.96, .29), _rz(35) @ _ry(78), 20, 7)
    b.turned([(.15, 0), (.19, .02), (.16, .11), (.14, .11), (.13, .04), (.02, .04)], "red", 20, (.58, -1.36, 0)); b.turned([(.125, .07), (.08, .10), (.01, .11)], "brown", 14, (.58, -1.36, 0))
    b.tube([(-.74, -.55, .035), (-.70, -.33, .035)], .028, "cream", W, 8, level=0)
    for y in (-.56, -.32): [b.ball((-.72 + k * .035, y, .04), .038, "cream", W, 8, 6) for k in (1, -1)]
    for i in range(9): t = i / 8; ring(b, .036, .010, "steel", (.60 + .16 * math.sin(t * 3), .0 - .52 * t, .035), _rz(80 + 90 * (i % 2)) @ _rx(25 if i % 2 else -25), 9, 5)


def scrap_buggy(b):
    """The way out: a bathtub on odd wheels. Along Y, nose at -Y, 3.5 m long, 1.9 m wide."""
    for s in (1, -1):
        b.tube([(s * .48, -1.55, .42), (s * .50, 0, .40), (s * .50, 1.45, .46)], .05, "red_dark", W, 9, level=0)
        # Roll cage out of old pipes
        b.tube([(s * .60, -.42, .46), (s * .62, -.30, 1.10), (s * .50, .12, 1.78), (s * .50, .70, 1.80), (s * .60, 1.18, 1.15), (s * .62, 1.30, .46)], .038, "steel" if s > 0 else "orange", W, 9, level=0)
        for z in (.46, 1.10): b.ball((s * .61, -.36 if z < 1 else -.30, z), .06, "charcoal", W, 9, 6)
    for y, z in ((.12, 1.78), (.70, 1.80)): b.tube([(-.52, y, z), (.52, y, z)], .038, "steel", W, 9, level=0)
    for y in (-1.45, 0, 1.35): b.block((0, y, .42), (1.0, .10, .08), "charcoal", .015)
    # No two wheels are the same
    wheel(b, .78, -1.18, .33, .24, "mustard"); _spoked(b, -.80, -1.18, .36, .36, .045, "wood_dark", "ink", 9); wheel(b, .82, 1.05, .50, .34, "red"); wheel(b, -.82, 1.05, .47, .30, "steel")
    b.tube([(-.80, -1.18, .35), (.78, -1.18, .34)], .04, "steel", W, 8, level=0); b.tube([(-.82, 1.05, .48), (.82, 1.05, .49)], .05, "steel", W, 8, level=0)
    # The bathtub
    n = 26
    def tub(k, z, gy=0.0): return [(.52 * k * (abs(math.cos(t)) ** .75) * (1 if math.cos(t) > 0 else -1), .10 + gy + .92 * k * (abs(math.sin(t)) ** .75) * (1 if math.sin(t) > 0 else -1), z) for t in [2 * math.pi * i / n for i in range(n)]]
    b.rings([tub(.70, .46), tub(.88, .56), tub(.98, .92), tub(1.0, 1.02), tub(1.07, 1.03), tub(1.07, 1.075), tub(.96, 1.08), tub(.92, .90), tub(.78, .60)], lambda r, k: "white" if r > 2 else "cream", W, level=0)
    b.block((0, .52, .70), (.62, .44, .16), "red", .05); b.block((0, .80, 1.10), (.62, .14, .62), "red", .05, _rx(-10)); b.block((0, .70, 1.12), (.40, .03, .30), "tan", .008, _rx(-10))
    ring(b, .18, .022, "ink", (0, -.10, 1.20), _rx(62), 22, 7); b.tube([(0, -.42, 1.00), (0, -.10, 1.20)], .022, "steel", W, 8, level=0); b.block((0, -.10, 1.20), (.32, .03, .03), "ink", .008, _rx(-28))
    # Bonnet from a road sign, washing machine doors for lamps
    b.block((0, -1.28, .74), (.84, .86, .42), "teal", .08); b.block((0, -1.24, .96), (.62, .56, .04), "cream", .012, _rx(4)); b.text("OOPS", .20, "red_dark", lambda x, y, o=0: (x, -1.24 + y, .986 - .07 * y), 1)
    for i in range(5): b.plain((0, -1.715, .60 + i * .065), (.34, .02, .03), "ink")
    b.turned([(.19, 0), (.21, .02), (.21, .07), (.18, .09)], "white", 22, (.32, -1.70, .84), _rx(90)); b.turned([(.15, 0), (.15, .095), (.09, .13), (.01, .14)], GLOW, 20, (.32, -1.70, .84), _rx(90)); b.turned([(.13, 0), (.15, .02), (.15, .07), (.13, .09)], "orange", 20, (-.34, -1.70, .80), _rx(90)); b.turned([(.10, 0), (.10, .095), (.06, .12), (.01, .13)], GLOW, 18, (-.34, -1.70, .80), _rx(90))
    b.tube([(-.86, -1.86, .40), (-.45, -1.90, .42), (.10, -1.88, .38), (.86, -1.86, .44)], .055, "steel", W, 9, level=0)
    for s in (1, -1): b.tube([(s * .48, -1.50, .42), (s * .48, -1.88, .41)], .035, "charcoal", W, 7, level=0)
    # Engine in the back with a kettle on top
    b.block((0, 1.42, .82), (.72, .56, .62), "charcoal", .05)
    for s in (1, -1):
        for i in range(3): b.block((s * .37, 1.24 + i * .17, .92), (.10, .10, .34), "steel", .02); b.tube([(s * .40, 1.24 + i * .17, .84), (s * .56, 1.36 + i * .14, .80), (s * .58, 1.66, .74 - i * .01)], .030, "orange", W, 7, level=0)
        b.tube([(s * .58, 1.58, .72), (s * .58, 1.78, .84), (s * .56, 1.86, 1.42)], .055, "steel", W, 10, level=0)
    b.turned([(.16, 1.13), (.19, 1.18), (.15, 1.36), (.05, 1.42), (.03, 1.47), (.01, 1.47)], "red", 20, (0, 1.42, 0)); b.tube([(.15, 1.42, 1.24), (.27, 1.42, 1.36)], [.045, .025], "red", W, 8, level=0); b.tube([(-.13, 1.42, 1.34), (-.10, 1.42, 1.54), (.10, 1.42, 1.54), (.13, 1.42, 1.34)], .014, "ink", W, 6, level=0)
    b.block((.545, -.18, .78), (.03, .34, .26), "orange", .008, _rx(8)); b.block((-.548, .42, .76), (.03, .30, .24), "steel", .008, _rx(-9)); b.tube([(-.62, 1.24, .60), (-.70, 1.32, 1.9)], .012, "steel", W, 6, level=0)
    for q in (1, -1): b.shape([(0, 1.62), (0, 1.88), (.40, 1.72)][::q], "red", lambda y, z, o=0.0, q=q: (-.694 + q * (.006 + o), 1.32 + y, z))


# ================================================================== the vineyard
def _bunch(b, x, y, z, c, light=False):
    if light: b.turned([(.01, -.24), (.055, -.14), (.085, -.02), (.03, .04)], c, 6, (x, y, z)); return
    for i, (dx, dy, dz) in enumerate(((0, 0, -.20), (.035, .01, -.135), (-.035, -.01, -.13), (.058, -.02, -.06), (-.055, .025, -.06), (0, -.045, -.07), (0, .03, -.015))): b.ball((x + dx, y + dy, z + dz), .050, "red_dark" if c == "maroon" and i % 3 == 0 else c, W, 6, 3)


def vine_row(b, light=False, grape="maroon"):
    """Three metres of vines along X, 1.9 m tall and 0.8 m deep. Pieces fit end to end."""
    for x in (-1.46, 0): b.block((x, 0, .95), (.075, .075, 1.9), "wood", .012)
    for z in (.72, 1.18, 1.62): b.plain((0, 0, z), (3.0, .012, .012), "steel")
    for i, x in enumerate((-1.05, -.42, .52, 1.12)): b.tube([(x, .02, 0), (x + .05, -.03, .28), (x - .04, .03, .58), (x + .06, 0, .92)], [.050, .040, .036, .030], "brown", W, 5 if light else 7, level=0)
    n, m = (8, 9) if light else (16, 21)
    rs = []
    for i in range(m):
        x = -1.5 + 3.0 * i / (m - 1); e = .72 if i in (0, m - 1) else 1
        rs.append([(x, e * (.27 + .085 * math.sin(x * 7 + 2 * math.sin(3 * t)) + .06 * (noise(i, j) - .5)) * math.cos(t), 1.30 + e * (.50 + .07 * math.sin(x * 5 + j) + .05 * (noise(i, j + 40) - .5)) * math.sin(t)) for j, t in enumerate([2 * math.pi * k / n for k in range(n)])])
    b.rings(rs, "leaf", W, level=0)
    if not light:
        for i in range(46):
            s = 1 if i % 2 else -1; x, z = -1.40 + 2.8 * noise(i, 1), .86 + .92 * noise(i, 2); a = noise(i, 3) * 6.28; w = .315 - .15 * abs((z - 1.30) / .5) ** 2.4
            p = Vector((x, s * w, z)); d = Vector((math.cos(a) * .10, s * .075, math.sin(a) * .07 + .01)); leaf(b, [tuple(p), tuple(p + d), tuple(p + d * 1.8 + Vector((0, s * .01, -.05)))], .075, ("leaf", "leaf_dark", "olive", "leaf", "mustard")[i % 5 if i % 3 == 0 else i % 2])
    for i in range(6 if light else 8): s = 1 if i % 2 else -1; _bunch(b, -1.28 + i * (.51 if light else .365), s * .345, 1.02 + .34 * noise(i, 9), grape, light)


def cask_big(b, light=False, words="1893"):
    """A great wine cask on its side, the head towards -Y. 1.9 m wide, 2 m deep, 2.05 m tall."""
    z, n = 1.10, 20 if light else 36
    b.turned([(.70, -.80), (.70, -.93), (.74, -.95), (.77, -.92), (.90, -.35), (.92, 0), (.90, .35), (.77, .92), (.74, .95), (.70, .93)], lambda r, k: "wood_dark" if k % 3 == 0 else "wood", n, (0, 0, z), AY)
    b.turned([(.69, -.92), (.69, -.940), (.02, -.941)], "card", n, (0, 0, z), AY)
    for y, r in ((-.84, .795), (-.58, .858), (-.24, .912), (.24, .912), (.58, .858), (.84, .795)): b.turned([(r - .03, -.045), (r + .012, -.045), (r + .012, .045), (r - .03, .045)], "charcoal", n, (0, y, z), AY)
    for x in (-.42, .42): b.plain((x, -.941, z), (.02, .024, 1.08), "wood_dark")
    b.plain((0, -.952, z - .02), (1.24, .022, .15), "wood_dark"); b.text(words, .34, "cream", front(-.957, 0, z + .28), 1)
    if light:
        for y in (-.55, .55): b.plain((0, y, .20), (1.7, .22, .40), "wood_dark")
        return
    b.tube([(0, -.90, z - .42), (0, -1.06, z - .42)], .035, "brass", W, 10, level=0); b.tube([(0, -1.04, z - .40), (0, -1.05, z - .54)], .026, "brass", W, 9, level=0); b.tube([(0, -1.0, z - .38), (0, -1.0, z - .28)], .015, "brass", W, 7, level=0); b.block((0, -1.0, z - .27), (.13, .03, .03), "brass", .008)
    for y in (-.55, .55):
        b.block((0, y, .10), (1.7, .22, .20), "wood_dark", .025)
        for s in (1, -1): b.block((s * .62, y, .33), (.30, .20, .34), "wood_dark", .03, _ry(s * -28))


def grape_press(b):
    """A wooden basket press with a big screw, 2.4 m wide and 2.7 m tall."""
    for i in range(4): a = math.pi * (i + .5) / 2; b.block((.72 * math.cos(a), .72 * math.sin(a), .20), (.20, .20, .40), "wood_dark", .025, _rz(math.degrees(a)))
    b.turned([(1.02, .34), (1.08, .37), (1.08, .58), (1.02, .60), (.98, .60), (.96, .48), (.02, .48)], "wood", 34); b.turned([(1.082, .42), (1.095, .425), (1.095, .485), (1.082, .49)], "charcoal", 34); b.turned([(.95, .41), (.95, .53), (.02, .535)], "maroon", 30)
    b.tube([(0, -1.02, .50), (0, -1.36, .44)], .07, "wood", W, 10, level=0); b.turned([(.20, 0), (.25, .26), (.27, .27), (.27, .30), (.23, .30), (.20, .06), (.02, .06)], "steel", 22, (0, -1.42, 0)); b.turned([(.225, .22), (.02, .225)], "maroon", 20, (0, -1.42, 0)); b.tube([(0, -1.36, .42), (0, -1.40, .24)], [.035, .02], "maroon", W, 8, level=0)
    for i in range(24):
        a = 2 * math.pi * i / 24; _slat(b, (.74 * math.cos(a), .74 * math.sin(a), 1.02), (.045, .13, .92), "tan" if i % 2 else "wood", _rz(math.degrees(a)))
    b.turned([(.70, .56), (.70, 1.30), (.60, 1.34), (.02, 1.35)], "maroon", 28)
    for z in (.72, 1.04, 1.36): ring(b, .775, .026, "charcoal", (0, 0, z), None, 34, 6, 1.6)
    for i in range(22): t = i * 2.4; q = .58 * math.sqrt((i + .5) / 22); b.ball((q * math.cos(t), q * math.sin(t), 1.35), .062, "maroon" if i % 3 else "red_dark", W, 8, 5)
    # Plate, blocks, screw and the pole to walk round with
    b.turned([(.56, 1.42), (.60, 1.44), (.60, 1.52), (.56, 1.54)], "wood_dark", 28); b.block((0, 0, 1.62), (.26, 1.0, .16), "wood", .025); b.block((0, 0, 1.78), (1.0, .26, .16), "wood", .025)
    b.turned([(.075, .5), (.075, 2.56), (.05, 2.62), (.02, 2.63)], "steel", 16)
    b.tube([(.083 * math.cos(i * 1.0), .083 * math.sin(i * 1.0), 1.90 + i * .0155) for i in range(42)], .012, "charcoal", W, 5, level=0)
    b.turned([(.17, 1.87), (.20, 1.90), (.20, 2.04), (.17, 2.07)], "charcoal", 18); b.tube([(-1.15, .12, 1.98), (1.18, -.12, 1.98)], .045, "wood", W, 10, level=0); b.ball((1.18, -.12, 1.98), .06, "wood_dark", W, 10, 7); b.ball((-1.15, .12, 1.98), .06, "wood_dark", W, 10, 7)


def grape_tractor(b):
    """An old narrow tractor and a trailer full of grapes. Along Y, nose at -Y, from y = -2.5 to 3.5, 1.6 m wide."""
    c = "leaf_dark"
    extrude(b, [(-2.28, .62), (-2.34, .80), (-2.30, 1.16), (-2.16, 1.28), (-.95, 1.34), (-.90, .62)], -.29, .29, c, .06)
    for i in range(6): b.plain((0, -2.345, .74 + i * .075), (.36, .03, .035), "mustard")
    b.block((0, -1.15, .64), (.36, 2.1, .30), "charcoal", .05); b.block((0, -.20, .66), (.46, .8, .42), "charcoal", .06)
    for s in (1, -1):
        b.turned([(.09, 0), (.115, .03), (.10, .13), (.02, .16)], c, 18, (s * .40, -1.98, 1.16), _rx(-90)); b.turned([(.09, 0), (.095, .012), (.02, .03)], GLOW, 18, (s * .40, -1.98, 1.16), _rx(90)); b.tube([(s * .22, -1.98, 1.08), (s * .40, -1.94, 1.10)], .02, "charcoal", W, 6, level=0)
        wheel(b, s * .52, -1.85, .32, .17, "red"); wheel(b, s * .60, -.15, .62, .30, "red", n=28)
        for i in range(16): a = 2 * math.pi * i / 16; _slat(b, (s * .60 + (.06 if i % 2 else -.06), -.15 + .62 * math.cos(a), .62 + .62 * math.sin(a)), (.16, .06, .06), "ink", _rx(math.degrees(a)))
        extrude(b, [(-.15 + .72 * math.cos(math.radians(a)), .62 + .72 * math.sin(math.radians(a))) for a in range(20, 161, 14)] + [(-.15 + .67 * math.cos(math.radians(a)), .62 + .67 * math.sin(math.radians(a))) for a in range(160, 19, -14)], s * .60 - .19, s * .60 + .19, c, .01)
    b.tube([(-.52, -1.85, .32), (.52, -1.85, .32)], .035, "charcoal", W, 8, level=0); b.tube([(-.6, -.15, .62), (.6, -.15, .62)], .06, "charcoal", W, 8, level=0)
    b.turned([(.24, 0), (.27, .03), (.27, .06), (.22, .035), (.02, .03)], "red", 22, (0, .05, 1.10)); b.block((0, .27, 1.22), (.44, .05, .20), "red", .02, _rx(-12)); b.tube([(0, -.10, .84), (0, .05, 1.10)], .035, "steel", W, 8, level=0)
    ring(b, .20, .020, "ink", (0, -.50, 1.52), _rx(-28), 24, 7); b.tube([(0, -.92, 1.26), (0, -.50, 1.51)], .022, "steel", W, 7, level=0); b.plain((0, -.50, 1.52), (.38, .025, .02), "ink")
    b.tube([(.16, -1.45, 1.30), (.16, -1.45, 1.92), (.16, -1.38, 2.02)], .038, "charcoal", W, 10, level=0); b.tube([(.16, -1.45, 1.50), (.16, -1.45, 1.76)], .06, "steel", W, 10, level=0)
    for s in (1, -1): b.text("CRUMB", .20, "mustard", lambda y, z, o=0, s=s: (s * .2935, -1.62 + s * y, 1.0 + z), 1)
    # Trailer
    b.tube([(0, .28, .50), (0, 1.25, .50)], .04, "charcoal", W, 8, level=0); b.ball((0, .28, .50), .07, "steel", W, 10, 7)
    b.block((0, 2.35, .60), (1.24, 2.30, .10), "wood_dark", .02); b.tube([(-.72, 2.40, .36), (.72, 2.40, .36)], .04, "charcoal", W, 8, level=0); b.block((0, 2.40, .47), (.8, .16, .18), "charcoal", .02)
    for s in (1, -1):
        wheel(b, s * .73, 2.40, .36, .16, "red")
        for i in range(3): _slat(b, (s * .61, 2.35, .74 + i * .17), (.045, 2.30, .15), "wood" if i % 2 else "card"); _slat(b, (0, 2.35 + s * 1.13, .74 + i * .17), (1.18, .045, .15), "wood" if i % 2 else "card")
        for y in (1.40, 2.35, 3.30): _slat(b, (s * .645, y, .88), (.035, .08, .54), "charcoal")
    b.rings([[(x, y, z) for x, y in ((-.57, y0), (.57, y0), (.57, y1), (-.57, y1))] for z, y0, y1 in ((.66, 1.26, 3.44), (1.06, 1.26, 3.44))], "red_dark", W, level=0)
    for i in range(58):
        x, y = -.50 + 1.0 * noise(i, 1), 1.34 + 2.02 * noise(i, 2); h = 1.05 + .24 * (1 - (x / .56) ** 2) * (1 - ((y - 2.35) / 1.12) ** 2); b.ball((x, y, h), .095, ("maroon", "maroon", "red_dark", "navy")[i % 4], W, 7, 4)


def bottle_rack(b):
    """A cellar rack full of bottles, 2.1 m wide, 0.42 m deep, 2 m tall."""
    for x in (-1.02, 1.02): b.block((x, 0, 1.0), (.07, .42, 2.0), "wood_dark", .012)
    for z in (.10, 1.97): b.block((0, 0, z), (2.10, .42, .07), "wood_dark", .012)
    b.plain((0, .19, 1.03), (1.98, .02, 1.82), "ink")
    for r in range(5):
        z = .42 + r * .335
        if r: b.plain((0, -.02, z - .175), (1.98, .36, .025), "wood")
        for i in range(11):
            x = -.90 + i * .18
            if noise(r * 13 + i) < .12: continue
            c = ("leaf_dark", "olive", "maroon", "ink")[int(noise(r * 7 + i, 3) * 4)]
            for up in ((0, 1) if (i + r) % 4 else (0,)):
                q = z - .115 + up * .115; px = x + up * .06
                b.turned([(.048, .16), (.050, -.10), (.022, -.17), (.019, -.235), (.012, -.24)], lambda k, j, c=c, i=i: ("red", "gold", "cream")[i % 3] if k > 1 else c, 8, (px, 0, q), AY)


def chateau_turret(b, light=False):
    """A slim round turret with a tall slate roof, 4.2 m across, 12.6 m tall."""
    n = 16 if light else 32
    b.turned([(1.90, 0), (1.90, .55), (1.80, .65), (1.80, 4.35), (1.90, 4.42), (1.90, 4.60), (1.80, 4.68), (1.80, 7.3), (2.08, 7.55), (2.08, 7.75)], lambda r, k: "tan" if r < 2 or r in (3, 4, 5) or r > 6 else "cream", n)
    b.turned([(2.14, 7.74), (2.16, 7.82), (1.45, 9.1), (.80, 10.7), (.05, 12.0)], lambda r, k: "navy_dark" if (r + k) % 2 else "navy", n)
    b.tube([(0, 0, 11.9), (0, 0, 12.7)], .035, "gold", W, 8, level=0); b.ball((0, 0, 12.15), .11, "gold", W, 12, 8)
    for q in (1, -1): b.shape([(.03, 12.35), (.03, 12.66), (.62, 12.50)][::q], "maroon", lambda x, z, o=0.0, q=q: (x, -q * (.004 + o), z))
    for i in range(6):
        for z in (2.0, 5.4):
            v = len(b.verts); _slat(b, (0, -1.80, z + .55), (.74, .14, 1.30), "tan"); _slat(b, (0, -1.86, z + .55), (.52, .06, 1.08), "navy"); b.plain((0, -1.895, z + .55), (.04, .02, 1.08), "white"); b.plain((0, -1.895, z + .75), (.52, .02, .04), "white"); _slat(b, (0, -1.92, z - .14), (.90, .26, .09), "tan")
            if not light and z < 3: _slat(b, (0, -1.98, z + .02), (.72, .20, .18), "wood_dark"); [b.ball((-.27 + k * .135, -1.99, z + .18), .085, ("red", "leaf", "lip1")[k % 3], W, 8, 6) for k in range(5)]
            _place(b, v, (0, 0, 0), _rz(60 * i + (30 if z > 3 else 0)))


# ================================================================== the circus
def _chassis(b, paint, trim="gold"):
    """The bottom half of every circus wagon: 4.4 m along X, 2 m deep, floor at 0.95."""
    b.block((0, 0, .86), (4.4, 1.96, .18), "wood_dark", .03)
    for x, r in ((-1.45, .42), (1.45, .42)):
        b.tube([(x, -1.02, r), (x, 1.02, r)], .045, "charcoal", W, 8, level=0); b.block((x, 0, .62), (.24, 1.3, .32), "wood_dark", .03)
        for s in (1, -1):
            v = len(b.verts); _spoked(b, 0, 0, 0, r, .05, "mustard" if paint == "red" else "red", "gold", 9, 22); _place(b, v, (x, s * 1.02, r), _rz(90))
    b.tube([(2.2, 0, .80), (2.62, 0, .62), (3.0, 0, .50)], .045, "wood_dark", W, 8, level=0); ring(b, .09, .025, "charcoal", (3.08, 0, .48), None, 14, 6)
    for s in (1, -1): b.block((0, s * 1.0, .96), (4.5, .08, .10), trim, .02)


def _wagon_roof(b, paint, z=2.72):
    extrude(b, [(-1.22, z), (-1.14, z + .16), (-.70, z + .40), (0, z + .50), (.70, z + .40), (1.14, z + .16), (1.22, z)], -2.42, 2.42, "cream", .04)
    b.block((0, 0, z + .58), (2.6, .5, .20), paint, .04); b.block((0, 0, z + .71), (2.8, .62, .08), "gold", .02)
    for s in (1, -1):
        for i in range(12): b.shape([(-.19, 0), (.19, 0), (.15, -.16), (0, -.25), (-.15, -.16)], (paint, "gold")[i % 2], (front if s < 0 else back)(-1.235 if s < 0 else 1.235, -2.2 + i * .4, z + .05))
        b.block((0, s * 1.215, z + .05), (4.86, .05, .07), "gold", .012)


def circus_wagon(b, paint="red", words="MADAME CRUMB", panel="cream"):
    """A living wagon, the painted side towards -Y. 5.4 m along X with its pole, 2.4 m deep, 3.5 m tall."""
    _chassis(b, paint); b.block((0, 0, 1.84), (4.2, 1.80, 1.78), paint, .05); _wagon_roof(b, "teal" if paint == "red" else "red")
    for s in (1, -1):
        b.block((0, s * .905, 2.31), (3.1, .04, .29), panel, .012); b.text(words, min(.26, 2.9 / (len(words) * .58)), "red_dark", front(-.928, 0, 2.31) if s < 0 else back(.928, 0, 2.31), 1)
        for x in (-1.45, 1.45):
            b.block((x, s * .905, 1.72), (.80, .05, .84), "gold", .02); b.block((x, s * .925, 1.72), (.64, .04, .68), GLOW, .012); b.plain((x, s * .950, 1.72), (.035, .015, .68), "gold"); b.plain((x, s * .950, 1.72), (.64, .015, .035), "gold")
            for q in (1, -1): b.block((x + q * .52, s * .91, 1.72), (.20, .05, .86), "teal" if paint == "red" else "mustard", .015)
        b.block((0, s * .905, 1.60), (1.2, .05, 1.02), panel, .02); _star(b, .46, "gold", (front(-.934, 0, 1.58) if s < 0 else back(.934, 0, 1.58))); _star(b, .28, "red_dark", (front(-.940, 0, 1.58) if s < 0 else back(.940, 0, 1.58)))
        for x in (-2.08, 2.08): b.turned([(.05, .95), (.075, 1.05), (.05, 1.2), (.075, 1.85), (.05, 2.5), (.075, 2.62), (.05, 2.72)], "gold", 12, (x, s * .92, 0))
    # Door and steps at the -X end
    b.block((-2.11, 0, 1.78), (.05, .84, 1.52), "teal" if paint == "red" else "cream", .02); b.block((-2.135, 0, 2.12), (.04, .50, .46), GLOW, .012); b.ball((-2.16, -.32, 1.70), .04, "gold", W, 9, 6)
    for i in range(3): b.block((-2.38 - i * .26, 0, .74 - i * .25), (.30, .86, .06), "wood", .015)
    for s in (1, -1): b.tube([(-2.24, s * .40, .88), (-3.0, s * .40, .10)], .035, "wood_dark", W, 7, level=0)


def lion_cage(b):
    """A cage on wheels with a lion that has had its dinner. Same size as the wagons."""
    _chassis(b, "teal"); _wagon_roof(b, "red", 2.62); b.plain((0, 0, .965), (4.1, 1.7, .04), "straw")
    for x in (-2.06, 2.06): b.block((x, 0, 1.80), (.12, 1.84, 1.70), "teal", .03)
    for s in (1, -1):
        b.block((0, s * .90, 1.06), (4.2, .08, .22), "red", .02); b.block((0, s * .90, 2.54), (4.2, .08, .24), "red", .02); b.text("DO NOT TICKLE", .17, "gold", front(-.944, 0, 1.06) if s < 0 else back(.944, 0, 1.06), 1)
        for i in range(17): x = -1.84 + i * .23; b.tube([(x, s * .90, 1.12), (x, s * .90, 2.46)], .020, "gold", W, 6, level=0)
    c = "mustard"
    b.ball((.35, .05, 1.30), (.82, .42, .33), c, W, 22, 13); b.ball((.92, .02, 1.28), (.38, .42, .31), c, W, 16, 10); b.ball((-.25, 0, 1.34), (.42, .40, .34), c, W, 16, 10)
    m = _rz(14); b.ball((-.72, -.12, 1.40), (.30, .46, .42), "brown", W, 20, 12, m)
    for i in range(12): a = 2 * math.pi * i / 12; q = Vector((-.80, -.14, 1.41)) + m @ Vector((-.02, .40 * math.cos(a), .36 * math.sin(a))); b.ball(tuple(q), (.13, .14, .14), "brown" if i % 2 else "hair_ginger", W, 9, 6)
    b.ball((-.97, -.18, 1.38), (.24, .27, .25), c, W, 18, 11, m); b.ball((-1.17, -.23, 1.30), (.12, .17, .11), "cream", W, 14, 9, m); b.ball((-1.275, -.255, 1.355), (.045, .06, .04), "red_dark", W, 9, 6, m)
    for s in (1, -1):
        q = Vector((-.90, -.16, 1.64)) + m @ Vector((0, s * .22, 0)); b.ball(tuple(q), (.05, .08, .08), c, W, 10, 7, m)
        e = Vector((-1.165, -.225, 1.455)) + m @ Vector((0, s * .12, 0)); b.tube([tuple(e + m @ Vector((.012, -.05, .012))), tuple(e + m @ Vector((-.012, 0, -.012))), tuple(e + m @ Vector((.012, .05, .012)))], .011, "ink", W, 5, level=0)
        b.tube([(-.35, s * .28, 1.08), (-.80, s * .32 - .06, 1.06), (-1.20, s * .30 - .10, 1.06)], [.11, .095, .10], c, W, 11, level=0); b.ball((-1.24, s * .30 - .10, 1.06), (.12, .11, .08), "cream", W, 11, 7)
    b.tube([(1.24, .02, 1.22), (1.56, -.18, 1.08), (1.62, -.50, 1.06), (1.30, -.66, 1.06)], [.05, .045, .04, .035], c, W, 9, level=0); b.ball((1.24, -.67, 1.07), (.12, .08, .07), "brown", W, 10, 7)
    b.turned([(.20, .99), (.25, 1.01), (.21, 1.14), (.18, 1.14), (.17, 1.04), (.02, 1.04)], "red", 18, (-1.62, .45, 0)); b.tube([(-1.75, .45, 1.17), (-1.48, .47, 1.20)], .03, "cream", W, 7, level=0)


def circus_stands(b, light=False):
    """Three rows of benches with bunting along the front, looking to -Y. 4.2 m wide, 2.7 m deep, 1.5 m tall."""
    for r in range(3):
        y, z = -.95 + r * .90, .42 + r * .40
        b.plain((0, y + .30, z / 2 - .08), (4.1, .56, z - .16), "red_dark" if r % 2 else "navy"); b.block((0, y + .12, z), (4.2, .42, .09), "wood" if r % 2 else "card", .02)
        if r: b.plain((0, y - .28, z - .36), (4.1, .50, .06), "wood_dark")
        if light: continue
        for x in (-1.9, -.65, .65, 1.9): b.plain((x, y + .005, z - .12), (.08, .08, .16), "wood_dark")
        for i in range(3):
            x = -1.55 + i * 1.45 + .45 * (noise(r * 5 + i) - .5); b.block((x, y + .12, z + .065), (.46, .34, .06), ("mustard", "teal", "red")[(i + r) % 3], .02)
    for i in range(11): b.shape([(-.19, 0), (.19, 0), (0, -.30)], ("red", "cream", "gold")[i % 3], front(-1.058, -1.9 + i * .38, .40))
    for s in (1, -1): b.tube([(s * 2.05, -.95, .30), (s * 2.05, -.95, 1.10), (s * 2.05, 1.0, 2.0), (s * 2.05, 1.28, 2.0), (s * 2.05, 1.28, .05)], .032, "gold", W, 7, level=0)
    b.tube([(-2.05, 1.28, 2.0), (2.05, 1.28, 2.0)], .032, "gold", W, 7, level=0); b.plain((0, 1.28, 1.65), (4.0, .03, .50), "red")
    if not light:
        b.turned([(.075, 0), (.10, .20), (.105, .20), (.09, .20)], "white", 14, (1.2, -.80, .47)); [b.ball((1.2 + .04 * math.cos(i * 2.4), -.80 + .04 * math.sin(i * 2.4), .68), .032, "cream", W, 7, 5) for i in range(6)]


def circus_cannon(b):
    """For shooting people. Muzzle up and towards -Y; 2 m wide, 4.3 m long, 3.3 m tall."""
    for s in (1, -1):
        extrude(b, [(-.70, .42), (-.42, 1.30), (.10, 1.42), (.42, 1.20), (2.05, .22), (2.05, .06), (1.72, .06), (.40, .50)], s * .56 - .07, s * .56 + .07, "teal", .02)
        _spoked(b, s * .84, 0, .70, .70, .075, "red", "gold", 12, 32); _star(b, .20, "gold", side(s * .980, s, 0, .70))
        for i in range(3): b.turned([(.055, 0), (.055, .03)], "gold", 12, (s * .632, .55 + i * .42, .82 - i * .25), AX if s > 0 else AX @ _rx(180))
    b.tube([(-.86, 0, .70), (.86, 0, .70)], .07, "charcoal", W, 10, level=0); b.block((0, 1.85, .16), (1.1, .22, .14), "wood_dark", .02); b.block((0, .75, .62), (1.0, .14, .16), "wood_dark", .02)
    m = _rx(90 - 38); at = (0, .05, 1.36)        # the barrel lies along its own z, which points up and to -Y
    prof = [(.10, -1.05), (.32, -1.0), (.46, -.82), (.52, -.55), (.52, -.30), (.49, -.28), (.47, .55), (.45, .58), (.43, 1.55), (.45, 1.60), (.52, 1.90), (.56, 2.02), (.54, 2.10), (.42, 2.10), (.40, 1.95), (.38, 1.2), (.02, 1.2)]
    n = 32
    b.turned(prof, lambda r, k: "ink" if r > 13 else "gold" if r in (10, 11, 12) else ("red" if (k // 4) % 2 else "cream") if 5 <= r <= 9 else "red" if r > 1 else "navy", n, at, m)
    for r, z in ((.525, -.42), (.482, .56), (.462, 1.58)): ring(b, r, .035, "gold", tuple(Vector(at) + m @ Vector((0, 0, z))), m, 32, 7)
    b.ball(tuple(Vector(at) + m @ Vector((0, 0, -1.12))), .13, "gold", W, 14, 9)
    for s in (1, -1): b.turned([(.15, .40), (.15, .60), (.11, .63)], "gold", 16, at, _ry(90 * s))
    b.tube([tuple(Vector(at) + m @ Vector((0, .30, -.93))), tuple(Vector(at) + m @ Vector((.02, .52, -1.0))), tuple(Vector(at) + m @ Vector((.10, .62, -.86)))], .016, "cream", W, 6, level=0); b.ball(tuple(Vector(at) + m @ Vector((.11, .64, -.84))), .035, GLOW, W, 8, 6)
    # A step for the volunteer, and spare helmets
    b.block((1.32, -.45, .17), (.52, .46, .34), "mustard", .04); _star(b, .15, "red", front(-.683, 1.32, .17)); b.ball((1.32, -.45, .42), (.17, .17, .16), "red", W, 18, 10); b.turned([(.18, .36), (.185, .375), (.17, .40)], "cream", 18, (1.32, -.45, 0))


def clown_car(b):
    """Far too small, seats fourteen. Along Y, nose at -Y, 2.8 m long, 1.6 m wide."""
    n = 28
    def egg(y, w, h, z0=.36): return [(w * (abs(math.cos(t)) ** .8) * (1 if math.cos(t) > 0 else -1), y, z0 + (h - z0) * .5 * (1 + (abs(math.sin(t)) ** .8) * (1 if math.sin(t) > 0 else -1))) for t in [2 * math.pi * i / n for i in range(n)]]
    b.rings([egg(-1.22, .22, .72), egg(-1.14, .44, .84), egg(-.95, .58, .95), egg(-.55, .64, 1.04), egg(-.36, .65, 1.06)], "mustard", W, level=0)
    b.rings([egg(-.38, .655, 1.00), egg(-.30, .66, 1.00), egg(.42, .66, 1.00), egg(.50, .655, 1.00)], "mustard", W, level=0); b.rings([egg(.48, .65, 1.04), egg(.70, .64, 1.04), egg(1.00, .55, .96), egg(1.16, .40, .84), egg(1.22, .20, .70)], "mustard", W, level=0)
    b.block((0, .06, 1.00), (1.02, .74, .03), "ink", .01); b.block((0, .18, 1.02), (.80, .36, .12), "teal", .05); b.block((0, .40, 1.24), (.84, .13, .50), "teal", .05, _rx(-8))
    b.block((0, -.42, 1.22), (.96, .03, .36), "glass", .01, _rx(-18)); b.tube([(-.50, -.36, 1.02), (-.50, -.48, 1.42), (.50, -.48, 1.42), (.50, -.36, 1.02)], .022, "red", W, 8, level=0)
    ring(b, .16, .020, "red", (0, -.18, 1.24), _rx(-30), 20, 7); b.tube([(0, -.34, 1.06), (0, -.18, 1.23)], .02, "ink", W, 7, level=0)
    # The face: nose, eyes, a grin for a bumper
    b.ball((0, -1.28, .74), .17, "red", W, 18, 12)
    for s in (1, -1):
        b.ball((s * .29, -1.06, .98), (.17, .15, .17), "white", W, 16, 10); b.ball((s * .27, -1.19, 1.00), (.075, .04, .085), "ink", W, 10, 7); b.tube([(s * .17, -1.12, 1.22), (s * .30, -1.12, 1.27), (s * .44, -1.06, 1.20)], .022, "ink", W, 6, level=0)
        for y, r, hub in ((-.78, .29, "red"), (.80, .33, "teal")):
            wheel(b, s * .66, y, r, .20, hub, "ink", 22); extrude(b, [(y + (r + .10) * math.cos(math.radians(a)), r + (r + .10) * math.sin(math.radians(a))) for a in range(10, 171, 16)] + [(y + (r + .05) * math.cos(math.radians(a)), r + (r + .05) * math.sin(math.radians(a))) for a in range(170, 9, -16)], s * .67 - .13, s * .67 + .13, "red", .01)
        for i, (y, z, r, c) in enumerate(((-.12, .70, .13, "teal"), (.24, .52, .09, "red"), (.28, .82, .10, "leaf"), (-.36, .50, .07, "red"))): b.turned([(r, 0), (r, .012), (.01, .016)], c, 18, (s * .652, y, z), AX if s > 0 else AX @ _rx(180))
    b.tube([(-.60, -1.02, .48), (-.36, -1.26, .38), (0, -1.36, .34), (.36, -1.26, .38), (.60, -1.02, .48)], .055, "white", W, 10, level=0); b.block((0, 0, .30), (.9, 1.9, .14), "charcoal", .04)
    # Flower, horn, a pair of shoes nobody has claimed, and a wind-up key
    b.tube([(.42, -.72, .96), (.50, -.78, 1.32), (.42, -.86, 1.62)], .018, "leaf", W, 7, level=0); q = Vector((.42, -.90, 1.68)); mf = _rx(70)
    for i in range(7): a = 2 * math.pi * i / 7; b.ball(tuple(q + mf @ Vector((.13 * math.cos(a), .13 * math.sin(a), 0))), (.085, .085, .035), "lip1" if i % 2 else "white", W, 10, 6, mf)
    b.ball(tuple(q), (.075, .075, .06), "mustard", W, 12, 8, mf)
    b.turned([(.02, 0), (.022, .16), (.05, .24), (.11, .30), (.09, .30)], "gold", 18, (-.60, -.42, 1.10), _rx(80)); b.ball((-.60, -.36, 1.10), (.055, .065, .055), "red", W, 10, 7)
    for s in (1, -1): b.tube([(s * .16, .66, 1.02), (s * .20, .74, 1.38)], .055, "white" if s > 0 else "teal", W, 9, level=0); b.ball((s * .21, .68, 1.48), (.10, .24, .085), "red" if s > 0 else "maroon", W, 14, 9, _rz(s * 18) @ _rx(-18))
    b.tube([(0, 1.18, .72), (0, 1.46, .72)], .035, "steel", W, 9, level=0)
    for s in (1, -1): ring(b, .105, .028, "steel", (s * .13, 1.48, .72), _rx(90), 18, 7)
    b.block((0, 1.235, .50), (.44, .03, .13), "white", .008); b.text("HONK", .12, "red_dark", back(1.252, 0, .50), 1)


def circus_podium(b):
    """A star podium with a striped ball balancing on it. 1.3 m wide, 1.6 m tall."""
    n = 32
    b.turned([(.66, 0), (.68, .03), (.68, .08), (.62, .10), (.52, .58), (.56, .60), (.58, .64), (.56, .68), (.02, .69)], lambda r, k: "gold" if r in (0, 1, 2, 5, 6) else "red" if r > 6 else ("navy" if (k // 4) % 2 else "cream"), n)
    for i in range(4):
        a = 2 * math.pi * (i + .5) / 4; v = len(b.verts); b.shape([(-x, y) for y, x in burst(.15, 5, .45)], "gold", lambda x, z, o=0.0: (x, -.598 + .2083 * z - o, .34 + z)); _place(b, v, (0, 0, 0), _rz(math.degrees(a)))
    b.ball((0, 0, 1.12), .44, lambda r, k: "white" if r < 1 or r > 13 else ("red", "cream", "teal", "cream")[(k // 4) % 4], W, 32, 15, _rx(24) @ _ry(12))


def circus_dumbbell(b):
    """The strongman's weights on a rack, with a sign that is not quite true. 2.2 m wide, 1.3 m tall."""
    for s in (1, -1):
        b.block((s * .62, 0, .04), (.12, .80, .08), "wood_dark", .02); b.block((s * .62, 0, .40), (.10, .12, .72), "wood_dark", .02); b.block((s * .62, -.10, .80), (.10, .06, .16), "wood_dark", .015); b.block((s * .62, .10, .80), (.10, .06, .16), "wood_dark", .015)
        b.ball((s * .90, 0, .82), .30, "ink", W, 22, 14); b.shape(circle(.17, 20), "ink", front(-.302, s * .90, .82)); b.text("1000", .11, "cream", front(-.306, s * .90, .82), 1)
    b.tube([(-.75, 0, .82), (.75, 0, .82)], .035, "steel", W, 10, level=0); b.tube([(-.62, 0, .22), (.62, 0, .22)], .03, "wood_dark", W, 8, level=0)
    for i, x in enumerate((-.30, .02, .32)): r = .15 - i * .02; b.ball((x, -.42, r), r, ("red", "teal", "mustard")[i], W, 14, 9); ring(b, r * .5, .018, "steel", (x, -.42, r * 2.1), _rx(90), 14, 6)


for _n, _f in (("scrap_stack", scrap_stack), ("scrap_cubes", scrap_cubes), ("vine_row", vine_row), ("cask_big", cask_big), ("chateau_turret", chateau_turret), ("circus_stands", circus_stands)):
    PROPS[_n] = (_f, (1, 1))
PROPS["scrap_stack_red"] = (lambda b, light=False: scrap_stack(b, light, ("red", "cream", "leaf"), 4), (1, 1))
PROPS["scrap_stack_rust"] = (lambda b, light=False: scrap_stack(b, light, ("card_dark", "steel", "orange"), 9), (1, 1))
PROPS["vine_row_green"] = (lambda b, light=False: vine_row(b, light, "grass"), (1, 1))
for _n, _f in (("car_crusher", car_crusher), ("magnet_crane", magnet_crane), ("bus_office", bus_office), ("dog_kennel", dog_kennel), ("scrap_buggy", scrap_buggy), ("grape_press", grape_press), ("grape_tractor", grape_tractor), ("bottle_rack", bottle_rack),
               ("circus_wagon", circus_wagon), ("lion_cage", lion_cage), ("circus_cannon", circus_cannon), ("clown_car", clown_car), ("circus_podium", circus_podium), ("circus_dumbbell", circus_dumbbell)):
    PROPS[_n] = (_f, ())
PROPS["circus_wagon_blue"] = (lambda b: circus_wagon(b, "iris_blue", "STRONGMAN"), ())
PROPS["circus_wagon_green"] = (lambda b: circus_wagon(b, "leaf_dark", "CLOWNS ONLY"), ())
for _n, _w, _c, _i, _s in (("scrapyard", "RUSTY SCRAP", "orange", "ink", 6.4), ("circus", "CIRCUS FANTASTICO", "red", "gold", 9.0), ("chateau", "CHATEAU CRUMBEAU", "maroon", "cream", 7.0), ("tasting", "TASTING ROOM", "leaf_dark", "cream", 4.0), ("tickets", "TICKETS", "teal", "cream", 2.8)):
    PROPS["sign_" + _n] = (lambda b, a=(_w, _c, _i, _s): shop_sign(b, *a), ())
