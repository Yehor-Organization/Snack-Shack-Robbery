"""Models for the pier, the lighthouse, the pirate cove, the cruise ship and the aquarium. Loaded by props.py. Metres; the front faces -Y."""
XF = Matrix.Rotation(math.radians(90), 4, "X")       # turned shapes point towards -Y


def rx(a): return Matrix.Rotation(math.radians(a), 4, "X")
def ry(a): return Matrix.Rotation(math.radians(a), 4, "Y")
def rz(a): return Matrix.Rotation(math.radians(a), 4, "Z")


def hull(b, length, wide, high, colors, floor=.25, lift=.5, stern=.8, rake=.4, n=17, thick=.07):
    """An open boat along Y with its bow at -Y. colors: bottom, side, stripe, inside."""
    rs = []
    for i in range(n):
        t = i / (n - 1); back_ = max(0, (t - .6) / .4)
        w = wide / 2 * math.sin(math.pi / 2 * min(1, .035 + t * 1.7)) ** .8 * (1 - (1 - stern) * back_ ** 2)
        k = lift * .7 * max(0, 1 - t * 3.2) ** 2; h = high + lift * (1 - t) ** 2.4 + lift * .2 * back_ ** 2; wi = max(w - thick, w * .35); f = min(h - .06, max(floor, k + .06))
        p = [(w, h), (w * 1.0, h - .13), (w * .97, k + (h - k) * .55), (w * .74, k + (h - k) * .20), (w * .22, k), (-w * .22, k), (-w * .74, k + (h - k) * .20), (-w * .97, k + (h - k) * .55), (-w, h - .13), (-w, h), (-wi, h), (-wi * .92, f), (0, f), (wi * .92, f), (wi, h)]
        rs.append([(x, -length / 2 + length * t - rake * (1 - t) ** 2 * (z / high), z) for x, z in p])
    bottom, body, stripe, inside = colors
    b.rings(rs, lambda i, j: stripe if j in (9, 14) else body if j in (0, 1, 7, 8) else bottom if j in (2, 3, 4, 5, 6) else inside, W, level=0)
    for e in (0, 9): b.tube([tuple(q[e]) for q in rs], .038, stripe, W, 6, level=0)
    return rs


def floater(b, at, r, color, n=14):
    b.ball(at, (r, r, r * 1.15), color, W, n, 9); b.turned([(r * .35, 0), (r * .30, r * .35)], "cream", 10, (at[0], at[1], at[2] + r * 1.05))


def life_ring(b, at, r, rot):
    """A red and white ring."""
    m = rot; n = 32
    b.rings([[Vector(at) + m @ Vector(((r + r * .26 * math.cos(t)) * math.cos(a), (r + r * .26 * math.cos(t)) * math.sin(a), r * .22 * math.sin(t))) for t in [2 * math.pi * k / 10 for k in range(10)]] for a in [2 * math.pi * i / n for i in range(n + 1)]], lambda i, _: "red" if i % 8 < 3 else "white", W, level=0)


def net(b, corners, nx, ny, r, color, sag=.0):
    """Rope mesh between four corners a b (top) and d c (bottom)."""
    a, c, d, e = (Vector(p) for p in corners)
    at = lambda u, v: a.lerp(c, u).lerp(d.lerp(e, u), v) + Vector((0, 0, -sag * 4 * u * (1 - u) * (1 - v * .3)))
    for i in range(nx + 1): b.tube([at(i / nx, v / 4) for v in range(5)], r, color, W, 4, level=0)
    for j in range(ny + 1): b.tube([at(u / 6, j / ny) for u in range(7)], r, color, W, 4, level=0)


# ------------------------------------------------------------------ the pier
def small_fish(b, at, rot, k=1.0, color="steel", belly="cream", n=10):
    """A fish lying on its side, 0.34 m long."""
    m = Matrix.Translation(Vector(at)) @ rot
    prof = ((-.165, .008, .010), (-.13, .016, .032), (-.05, .024, .050), (.05, .020, .040), (.11, .010, .018), (.125, .006, .014))
    b.rings([[m @ Vector((x * k, h * k * math.cos(2 * math.pi * i / n), w * k * (1 + math.sin(2 * math.pi * i / n)))) for i in range(n)] for x, w, h in prof], lambda i, j: belly if n * .55 < j else color, W, level=0)
    b.rings([[m @ Vector((x * k, y * k, z * k)) for y, z in ((-h, .004), (h, .004), (h, .014), (-h, .014))] for x, h in ((.115, .010), (.175, .048))], color, W, level=0)
    b.ball(m @ Vector((-.130 * k, -.008 * k, .030 * k)), .006 * k, "ink", W, 6, 4)


def pier_boat(b):
    """A little trawler, 6.2 m long and 3.9 m tall."""
    hull(b, 5.8, 2.3, 1.0, ("maroon", "teal", "cream", "wood"), .42, .62, .82, .45, 19, .09)
    b.block((0, .25, 1.35), (1.45, 1.75, 1.90), "cream", .07); b.block((0, .20, 2.36), (1.80, 2.25, .12), "orange", .05); b.block((0, .20, 2.44), (1.45, 1.85, .06), "orange", .02)
    b.block((0, -.62, 1.86), (1.22, .05, .52), "white", .015); b.block((0, -.640, 1.86), (1.08, .04, .40), "navy", .01); b.block((0, -.66, 1.86), (.05, .03, .42), "white", .01)
    for s in (1, -1):
        b.block((s * .72, .00, 1.86), (.05, .62, .52), "white", .015); b.block((s * .735, .00, 1.86), (.04, .50, .40), "navy", .01); life_ring(b, (s * .76, .72, 1.72), .19, ry(90))
        for y, c in ((-.7, "orange"), (.5, "red"), (1.6, "orange")): b.tube([(s * 1.10, y, 1.02), (s * 1.20, y, .85)], .012, "tan", W, 5, level=0); b.ball((s * 1.24, y, .68), (.12, .12, .17), c, W, 12, 8)
        b.text("OLD SALT", .20, "cream", side(s * 1.158, s, 1.05, .74), 1) if False else None
    b.block((0, 1.135, 1.30), (.62, .04, 1.55), "teal", .015); b.ball((.22, 1.17, 1.30), .025, "brass", W, 8, 6)
    b.tube([(0, .55, 2.42), (0, .55, 3.90)], [.045, .032], "wood_dark", W, 10, level=0); b.ball((0, .55, 3.55), .06, GLOW, W, 10, 7); b.shape([(0, 3.62), (-.42, 3.75), (0, 3.88)], "red", lambda x, z, o=0: (.004 + o, .58 - x, z)); b.shape([(0, 3.62), (.42, 3.75), (0, 3.88)], "red", lambda x, z, o=0: (-.004 - o, .58 + x, z))
    b.tube([(0, .62, 2.62), (0, 2.55, 3.15)], [.040, .030], "wood_dark", W, 9, level=0); b.tube([(0, .55, 3.72), (0, 2.45, 3.14)], .009, "ink", W, 5, level=0); b.tube([(0, 2.45, 3.12), (0, 2.45, 2.25)], .010, "ink", W, 5, level=0)
    blob(b, (0, 2.45, 1.95), .30, "leaf_dark", 5, .16, 14, 9, 1.15); b.turned([(.10, 2.20), (.07, 2.28), (.10, 2.34)], "tan", 10, (0, 2.45, 0))
    b.block((.48, 1.75, .60), (.62, .46, .34), "wood", .02); b.block((.48, 1.75, .775), (.54, .38, .02), "white", .005); b.block((-.52, 1.85, .57), (.55, .50, .30), "red", .04)
    for i in range(4): small_fish(b, (.40 + i * .055, 1.66 + (i % 2) * .16, .78 + i * .012), rz(20 + i * 47), 1.0, ("steel", "teal", "shirt_blue", "steel")[i])
    b.turned([(.16, 0), (.20, .03), (.09, .08), (.09, .18), (.18, .22), (.18, .25)], "charcoal", 16, (0, -1.75, .90)); b.tube([(0, -2.2, 1.28), (0, -2.75, 1.50)], .05, "charcoal", W, 9, level=0); b.block((0, -1.75, .84), (.9, 1.1, .10), "wood", .02)
    ring(b, .20, .020, "wood_dark", (0, 2.42, .98), rx(70), 20, 7)


def fish_slab(b):
    """Market stall: a bed of ice at 0.90 with fish along the back and a striped roof. 2.6 m wide."""
    b.block((0, 0, .44), (2.50, .92, .70), "teal", .03); b.block((0, 0, .06), (2.4, .82, .12), "charcoal", .01); b.block((0, 0, .83), (2.62, 1.04, .10), "steel", .02); b.block((0, .02, .885), (2.50, .92, .03), "white", .008)
    b.text("FRESH TODAY", .26, "cream", front(-.468, 0, .46), 2)
    for i in range(20): a = noise(i), noise(i, 3); b.block((-1.18 + 2.36 * a[0], .02 + .40 * a[1], .905 + .02 * noise(i, 5)), (.11, .09, .06), "white" if i % 3 else "glass", .012, rz(360 * noise(i, 7)))
    for i in range(6): small_fish(b, (-1.02 + i * .40, .30 + .04 * (i % 2), .915), rz(62 + 8 * (i % 3)), 1.45, ("steel", "orange", "teal", "steel", "shirt_blue", "orange")[i])
    for s in (1, -1):
        b.tube([(s * 1.24, .44, .85), (s * 1.24, .44, 2.62)], .030, "wood", W, 9, level=0); b.tube([(s * 1.24, -.44, .85), (s * 1.24, -.44, 2.26)], .030, "wood", W, 9, level=0)
    for i in range(10):
        x = -1.215 + i * .27; c = "red" if i % 2 else "cream"; b.block((x, 0, 2.47), (.268, 1.36, .035), c, .010, rx(-18)); b.turned([(.134, -.02), (.134, .02)], c, 12, (x, -.655, 2.25), XF)
    b.tube([(-1.0, .40, 2.45), (-1.0, .40, 2.05)], .008, "ink", W, 5, level=0); b.turned([(.17, 0), (.15, .03), (.03, .05)][::-1], "brass", 16, (-1.0, .40, 1.98)); b.block((.62, .46, 2.02), (.92, .03, .40), "ink", .01); b.text("NO CATS", .17, "cream", front(.442, .62, 2.02), 1)


def pier_gull(b):
    """A gull that has seen better chips. 0.42 m tall."""
    prof = ((-.185, .272, .030), (-.15, .268, .066), (-.06, .250, .092), (.06, .240, .085), (.16, .250, .045), (.27, .262, .014))
    b.rings([[(r * .92 * math.cos(t), y, z + r * math.sin(t)) for t in [2 * math.pi * i / 16 for i in range(16)]] for y, z, r in prof], "white", W, level=0)
    for s in (1, -1):
        b.ball((s * .078, .05, .265), (.024, .165, .062), "steel", W, 14, 9, rx(-6)); b.ball((s * .070, .235, .272), (.012, .09, .020), "ink", W, 9, 6)
        b.tube([(s * .035, .0, .17), (s * .038, .01, .02)], .009, "orange", W, 6, level=0)
        for a in (-28, 0, 28): m = rz(a); b.tube([Vector((s * .038, .01, .010)), Vector((s * .038, .01, .010)) + m @ Vector((0, -.065, 0))], .0075, "orange", W, 5, level=0)
        b.ball((s * .047, -.216, .394), .011, "ink", W, 8, 6)
    b.tube([(0, -.13, .27), (0, -.175, .335), (0, -.195, .375)], [.062, .050, .046], "white", W, 14, level=0); b.ball((0, -.200, .385), (.050, .058, .047), "white", W, 14, 10)
    b.tube([(0, -.245, .382), (0, -.300, .372), (0, -.322, .352)], [.019, .014, .005], "mustard", W, 8, level=0); b.tube([(-.055, -.292, .365), (.045, -.302, .372)], [.008, .006], "tan", W, 6, level=0)


def lobster_pots(b):
    """Three wicker pots and their floats, 1.5 m wide."""
    def pot(c, turn):
        m = Matrix.Translation(Vector(c)) @ rz(turn); arch = [(-.24, 0), (-.24, .16), (-.17, .29), (0, .35), (.17, .29), (.24, .16), (.24, 0)]
        b.block(m @ Vector((0, 0, .02)), (.74, .50, .04), "wood", .01, rz(turn))
        for x in (-.34, -.17, 0, .17, .34): b.tube([m @ Vector((x, y, .03 + z)) for y, z in arch], .013, "wood_dark", W, 6, level=0)
        for y, z in ((-.24, .08), (-.24, .16), (-.17, .29), (0, .35), (.17, .29), (.24, .16), (.24, .08)): b.tube([m @ Vector((-.35, y, .03 + z)), m @ Vector((.35, y, .03 + z))], .010, "card", W, 5, level=0)
        for s in (1, -1): net(b, [m @ Vector((s * .345, -.23, .20)), m @ Vector((s * .345, .23, .20)), m @ Vector((s * .345, -.23, .04)), m @ Vector((s * .345, .23, .04))], 5, 2, .006, "olive")
        ring(b, .085, .014, "tan", m @ Vector((0, -.215, .23)), rz(turn) @ rx(58), 16, 6)
    pot((-.36, .02, 0), 4); pot((.42, -.02, 0), -7); pot((.02, .02, .385), 12)
    floater(b, (-.78, -.18, .15), .125, "red"); floater(b, (.86, -.24, .15), .125, "mustard"); floater(b, (.60, .10, .52), .11, "orange")
    b.tube([(-.78, -.18, .32), (-.62, -.30, .10), (-.30, -.34, .03), (.20, -.36, .03), (.62, -.38, .04), (.84, -.30, .20)], .012, "tan", W, 6, level=0)


def net_rack(b):
    """Fishing nets hung up to dry, 3 m wide and 2.1 m tall."""
    for s in (1, -1):
        for y in (-.42, .42): b.tube([(s * 1.38, y, 0), (s * 1.38, 0, 2.05)], [.045, .035], "wood", W, 9, level=0)
    b.tube([(-1.55, 0, 2.0), (1.55, 0, 2.0)], .040, "wood_dark", W, 10, level=0)
    net(b, [(-1.25, -.05, 1.98), (1.25, -.05, 1.98), (-1.10, -.42, .30), (1.05, -.40, .42)], 15, 11, .007, "leaf_dark", .10); net(b, [(-1.20, .05, 1.98), (1.0, .05, 1.98), (-1.0, .36, .62), (.90, .38, .30)], 13, 9, .007, "tan", .12)
    for i in range(8): u = -1.05 + i * .30; b.ball((u, -.42 + .02 * (i % 2), .33 + .05 * math.sin(i * 1.7)), (.055, .045, .045), "orange" if i % 3 else "cream", W, 9, 7)
    for i in range(5): u = -.85 + i * .42; b.ball((u, .37, .54 - i * .055), .05, "red" if i % 2 else "mustard", W, 9, 7)


# ------------------------------------------------------------------ the lighthouse
def lighthouse_tower(b):
    """17 m tall, 5.6 m across at the foot. The lamp is at 14.2 m."""
    n = 32; R = lambda z: 2.55 - .98 * min(1, z / 12.0) ** .8; b.turned([(2.80, 0), (2.80, .5), (2.62, .70), (2.56, .70)], "grey", n)
    zs = [.6 + i * 1.9 for i in range(7)]
    for i in range(6): b.turned([(R(zs[i] + (zs[i + 1] - zs[i]) * k / 3), zs[i] + (zs[i + 1] - zs[i]) * k / 3) for k in range(4)], "white" if i % 2 else "red", n)
    b.turned([(1.55, 11.9), (2.25, 12.45), (2.30, 12.62), (2.20, 12.70), (1.40, 12.70)], "charcoal", n); b.turned([(1.42, 12.70), (1.42, 13.25), (1.30, 13.30)], "white", n)
    for z in (13.10, 13.45): ring(b, 2.12, .025, "ink", (0, 0, z), None, n, 6)
    for i in range(16): a = i * math.pi / 8; b.tube([(2.12 * math.cos(a), 2.12 * math.sin(a), 12.65), (2.12 * math.cos(a), 2.12 * math.sin(a), 13.46)], .022, "ink", W, 6, level=0)
    for i in range(8): a = i * math.pi / 4 + .2; b.tube([(1.28 * math.cos(a), 1.28 * math.sin(a), 13.25), (1.28 * math.cos(a), 1.28 * math.sin(a), 15.05)], .045, "ink", W, 6, level=0)
    b.turned([(.45, 13.25), (.35, 13.55), (.62, 13.80), (.72, 14.25), (.62, 14.70), (.30, 14.95)], GLOW, 20); ring(b, 1.27, .03, "ink", (0, 0, 14.15), None, n, 6)
    b.turned([(1.50, 15.0), (1.58, 15.06), (1.30, 15.55), (.60, 16.05), (.14, 16.25), (.12, 16.55)], "red_dark", n); b.ball((0, 0, 16.62), .17, "brass", W, 12, 8); b.tube([(0, 0, 16.7), (0, 0, 17.35)], .02, "ink", W, 6, level=0)
    for z, a in ((3.4, -90), (6.6, -40), (9.4, -100), (5.2, 60), (8.2, 130)):
        d = math.radians(a); r = R(z); p = Vector((math.cos(d) * r, math.sin(d) * r, z)); m = rz(a + 90); b.block(p, (.74, .30, 1.10), "cream", .05, m); b.block(p + m @ Vector((0, -.10, 0)), (.50, .16, .84), GLOW, .03, m); b.block(p + m @ Vector((0, -.17, 0)), (.05, .06, .86), "cream", .01, m); b.block(p + m @ Vector((0, -.17, 0)), (.52, .06, .05), "cream", .01, m)


def zip_seat(b):
    """A bucket seat on a pulley. The wire runs through z = 3.0, along Y."""
    for y in (-.16, .16): b.turned([(.085, -.035), (.060, -.012), (.060, .012), (.085, .035)], "brass", 18, (0, y, 3.075), AX)
    for s in (1, -1): b.block((s * .055, 0, 3.02), (.022, .56, .20), "red", .008); b.tube([(s * .055, 0, 2.95), (s * .10, 0, 2.80), (s * .36, .02, 2.25), (s * .40, .04, .98)], .018, "tan", W, 7, level=0)
    b.tube([(-.10, 0, 2.80), (.10, 0, 2.80)], .022, "steel", W, 8, level=0); b.tube([(-.38, 0, 2.05), (.38, 0, 2.05)], .028, "wood", W, 9, level=0)
    b.turned([(.30, .28), (.36, .30), (.44, .62), (.46, .98), (.42, .98), (.40, .66), (.33, .40)], "wood", 24, (0, .04, 0))
    for z, r in ((.40, .375), (.86, .460)): ring(b, r, .018, "charcoal", (0, .04, z), None, 24, 6)
    b.turned([(.38, .58), (.36, .66), (.02, .68)], "red", 20, (0, .04, 0)); b.text("ONE WAY", .13, "cream", lambda x, z, o=0: (.455 * math.sin(x / .455), .04 - (.452 + o) * math.cos(x / .455), .70 + z), 1)
    b.tube([(.02, -.36, 2.05), (.03, -.40, 1.6), (.02, -.38, 1.25)], .012, "tan", W, 5, level=0) if False else None
    b.tube([(0, .34, 2.95), (0, .47, 2.70), (0, .50, 2.52)], .020, "charcoal", W, 7, level=0); b.ball((0, .50, 2.48), .045, "red", W, 9, 7)


def fog_horn(b):
    """A brass horn as tall as a man, with its air tank. The mouth is at -Y."""
    b.block((0, .35, .10), (1.10, 1.90, .20), "charcoal", .04); b.turned([(.02, -.72), (.26, -.66), (.36, -.52), (.36, .52), (.26, .66), (.02, .72)], "teal", 26, (0, .72, .62), AX)
    for x in (-.40, .40): ring(b, .365, .022, "brass", (x, .72, .62), AX, 26, 7); b.block((x, .72, .28), (.10, .56, .22), "charcoal", .03)
    b.block((0, -.10, .48), (.34, .34, .60), "charcoal", .05)
    pts = [(.95, .070), (.60, .075), (.25, .10), (-.05, .16), (-.32, .27), (-.52, .44), (-.62, .62), (-.66, .66), (-.62, .60), (-.48, .40), (-.28, .23), (.0, .12), (.30, .05)]
    b.rings([[(r * math.cos(2 * math.pi * k / 30), y, 1.32 + r * math.sin(2 * math.pi * k / 30)) for k in range(30)] for y, r in pts], lambda i, _: "gold" if i < 8 else "maroon", W, level=0)
    b.tube([(0, .72, .95), (0, .85, 1.08), (0, .97, 1.22), (0, .93, 1.32)], .055, "brass", W, 10, level=0); b.block((0, -.10, .95), (.10, .24, .50), "charcoal", .03)
    b.tube([(.30, .55, .95), (.30, .50, 1.12)], .02, "steel", W, 7, level=0); b.turned([(.11, -.03), (.12, 0), (.11, .03)], "brass", 18, (.30, .46, 1.20), XF); b.shape(circle(.095, 16), "white", front(.428, .30, 1.20)); b.block((.32, .425, 1.22), (.012, .008, .08), "red", .002, ry(35))
    b.block((-.30, .52, 1.02), (.16, .20, .12), "red", .03); b.tube([(-.30, .52, 1.08), (-.30, .46, 1.36)], .018, "steel", W, 7, level=0); b.ball((-.30, .45, 1.39), .045, "ink", W, 9, 7)


def keeper_hive(b):
    """A straw-roofed beehive on legs, 1.3 m tall."""
    legs(b, .24, .22, .32, .03, "wood"); b.block((0, 0, .34), (.66, .60, .06), "wood", .015)
    for i, z in enumerate((.50, .73, .94)): s = .54 - i * .03; b.block((0, 0, z), (s, s - .04, .20 if i else .24), ("cream", "shirt_blue", "cream")[i], .02); b.block((0, 0, z + .115), (s + .05, s + .01, .03), "white", .01)
    b.block((0, -.27, .42), (.34, .10, .02), "wood", .006); b.block((0, -.252, .445), (.24, .012, .035), "ink", .004)
    b.turned([(.40, 1.05), (.41, 1.09), (.34, 1.19), (.22, 1.30), (.08, 1.36), (.02, 1.37)], "straw", 22)
    for r, z in ((.385, 1.12), (.30, 1.23), (.18, 1.325)): ring(b, r, .016, "card", (0, 0, z), None, 22, 6)
    for i in range(7):
        a = i * 2.4; p = Vector((.10 * math.sin(a * 1.3) + (.22 if i % 2 else -.20) * (i > 3), -.285 - .012 * (i % 3), .44 + i * .085)); b.ball(p, (.016, .024, .015), "mustard", W, 8, 6); b.ball(p + Vector((0, .006, .001)), (.0165, .006, .0155), "ink", W, 8, 5); b.ball(p + Vector((0, .002, .018)), (.030, .010, .005), "white", W, 8, 4)


def bell_buoy(b):
    """A washed-up buoy, 2.6 m tall."""
    b.turned([(.18, 0), (.55, .06), (.86, .34), (.90, .52), (.84, .70), (.40, .80), (.02, .82)], "red", 28); ring(b, .885, .05, "ink", (0, 0, .52), None, 30, 8)
    for i in range(4): a = i * math.pi / 2 + .785; b.tube([(.52 * math.cos(a), .52 * math.sin(a), .76), (.22 * math.cos(a), .22 * math.sin(a), 2.05)], .032, "red_dark", W, 8, level=0)
    for z, r in ((1.18, .425), (2.02, .23)): ring(b, r, .024, "red_dark", (0, 0, z), None, 24, 6)
    b.turned([(.22, 1.42), (.20, 1.50), (.13, 1.62), (.11, 1.78), (.03, 1.84)], "brass", 20); b.tube([(0, 0, 1.82), (0, 0, 2.06)], .02, "ink", W, 6, level=0); b.ball((0, 0, 1.42), .05, "charcoal", W, 9, 7)
    b.turned([(.16, 2.03), (.17, 2.08), (.12, 2.12)], "charcoal", 18); b.turned([(.10, 2.12), (.11, 2.28), (.08, 2.36)], GLOW, 16); b.turned([(.13, 2.36), (.10, 2.43), (.02, 2.46)], "charcoal", 16); b.text("7", .42, "cream", lambda x, z, o=0: (x, -.895 - o + abs(z) * .25, .37 + z * .55), 2) if False else None
    for i in range(9): a = i * 2.4; b.ball((.80 * math.cos(a), .80 * math.sin(a), .22 + .05 * (i % 3)), (.06, .06, .035), "grey" if i % 2 else "leaf_dark", W, 7, 5)


# ------------------------------------------------------------------ the pirate cove
def cove_rock(b, light=False):
    """A boulder of 3.2 x 2.6 x 3.3 m, flat enough at the sides to line up."""
    n, m = (9, 6) if light else (18, 11)
    for c, r, s, f in (((-.35, .05, 1.45), 1.35, 3, 1.18), ((.75, -.10, 1.05), 1.05, 11, 1.12), ((-.75, -.35, .75), .90, 23, 1.0), ((.25, .30, 2.35), .85, 31, .95)): blob(b, c, r, "grey" if s % 2 else "steel", s, .13, n, m, f)
    if not light:
        for i in range(5): a = i * 1.9; blob(b, (1.25 * math.cos(a), -.2 + 1.0 * math.sin(a), .16), .24 + .1 * noise(i), "grey", 40 + i, .2, 8, 5, .7)
        for i in range(4): blob(b, (-.9 + i * .55, -.35 - .2 * (i % 2), 2.35 + .35 * math.sin(i * 1.6)), .26, "leaf_dark", 60 + i, .2, 8, 5, .35)


def skull_cave(b):
    """A cave mouth in a skull-shaped rock: 7.4 m wide, 6.6 m tall, opening 2.9 m wide and 2.7 m high."""
    blob(b, (0, .55, 4.55), 2.35, "grey", 3, .05, 30, 17, .84)
    for s in (1, -1):
        blob(b, (s * 2.35, .55, 1.15), 1.10, "grey", 9 + s, .09, 18, 11, 1.30); blob(b, (s * 2.05, .30, 3.05), .85, "grey", 15 + s, .08, 16, 10, .95); blob(b, (s * 3.10, .85, .70), .85, "steel", 21 + s, .12, 14, 9, 1.0)
        b.ball((s * .92, -1.18, 4.30), (.60, .36, .56), "ink", W, 20, 12, ry(s * 12)); ring(b, .60, .15, "grey", (s * .92, -1.32, 4.32), rx(90 - 8), 24, 9, .9); b.ball((s * .90, -1.46, 4.22), (.17, .14, .20), GLOW, W, 12, 8)
        b.tube([(s * .40, -1.55, 4.95), (s * 1.0, -1.58, 5.05), (s * 1.55, -1.28, 4.80)], [.10, .17, .10], "steel", W, 9, level=0)
    b.rings([[(x * k, -1.66 + .10 * abs(z - 3.55), z) for x, z in ((-.24, 3.32), (0, 3.45), (.24, 3.32), (0, 3.86))] if d else [(x * k, -1.20, z) for x, z in ((-.24, 3.32), (0, 3.45), (.24, 3.32), (0, 3.86))] for d, k in ((0, 1), (1, 1))], "ink", W, level=0)
    b.rings([[(x, y, z) for y, z in ((-1.25, 3.20), (-1.32, 2.90), (-1.15, 2.72), (.9, 2.72), (.9, 3.20))] for x in (-1.75, -.9, 0, .9, 1.75)], "grey", W, level=0)
    for i in range(7): x = -1.26 + i * .42; b.block((x, -1.20, 2.76 - .03 * (i % 2)), (.34, .26, .56 + .08 * (i % 3 == 1)), "cream", .07, ry((i * 37 % 9) - 4))
    for i, x in enumerate((-1.62, 1.62, -2.2, 2.25)): b.block((x, -.62 - .1 * (i % 2), .22), (.34, .30, .50), "cream", .08, rz(x * 20))


def galleon_side(b, light=False):
    """3 m of ship's side. The outside is at -Y, the inside is flat at y = .12. 1.45 m tall."""
    prof = [(-.62, 0), (-.50, .45), (-.34, .85), (-.24, 1.25), (-.24, 1.36), (.12, 1.36), (.12, 0)]
    extrude(b, prof, -1.5, 1.5, "brown", .004); b.block((0, -.06, 1.41), (3.02, .50, .10), "wood", .02)
    for y, z, c in ((-.585, .20, "wood_dark"), (-.455, .62, "wood_dark"), (-.295, 1.06, "gold")): b.block((0, y, z), (2.99, .08, .10 if c == "gold" else .16), c, .02, rx(-15))
    if light: return
    for x in (-1.2, 1.2): b.block((x, .15, .68), (.14, .08, 1.36), "wood_dark", .02)
    b.block((0, -.47, .64), (.66, .16, .54), "gold", .03, rx(-17)); b.block((0, -.51, .64), (.54, .12, .42), "ink", .02, rx(-17)); b.turned([(.12, -.12), (.13, .28), (.16, .34), (.15, .40), (.085, .40), (.08, .20)], "charcoal", 16, (0, -.44, .62), XF)
    b.block((0, -.62, 1.03), (.62, .46, .05), "red_dark", .015, rx(28)); b.block((0, .18, .70), (.60, .03, .50), "wood_dark", .01); b.tube([(-.24, .20, .80), (-.10, .235, .66), (.10, .235, .66), (.24, .20, .80)], .018, "tan", W, 6, level=0)


def galleon_bow(b):
    """The front of the ship: 7 m wide where it joins the sides (y = 0), stem at y = -5.4, bowsprit to y = -10.6."""
    n = 13
    def half(t): return 3.5 * math.cos(math.pi / 2 * t ** 1.5) ** .75 if t < 1 else .0
    def shell(zs, color, out=0.0):
        rs = []
        for z, k in zs:
            row = [(max(.10, half(i / n) * k) + out, -(5.0 + z * .30) * i / n) for i in range(n + 1)]
            rs.append([(x, y - (out if i == n else 0), z) for i, (x, y) in enumerate(row)] + [(-x, y - (out if i == n else 0), z) for i, (x, y) in reversed(list(enumerate(row)))])
        b.rings(rs, color, W, level=0)
    shell(((0, .84), (.6, .90), (1.2, .98), (1.95, 1.02)), lambda r, k: "brown"); shell(((.18, .872), (.34, .886)), "wood_dark", .05); shell(((.66, .915), (.82, .935)), "wood_dark", .05); shell(((1.12, .975), (1.24, .985)), "gold", .06); shell(((1.93, 1.0), (2.05, 1.0)), "wood", .10)
    for i in range(1, 8): y = -.55 * i; b.block((0, y, 2.06), (2 * half(-y / 5.55) - .05, .50, .05), "wood" if i % 2 else "card", .01)
    b.block((0, -.05, 1.02), (6.9, .12, 2.0), "wood_dark", .02)
    for s in (1, -1): b.block((s * 1.7, -.13 + .24, 1.0), (1.0, .06, 1.6), "wood", .02); b.block((s * 1.7, .15, 1.05), (.10, .05, .10), "gold", .02)
    b.tube([(0, -2.6, 2.10), (0, -5.6, 3.10), (0, -10.6, 5.0)], [.24, .20, .09], "wood", W, 12, level=0); ring(b, .23, .03, "gold", (0, -5.6, 3.10), rx(70), 18, 7); ring(b, .17, .03, "gold", (0, -8.0, 4.0), rx(70), 18, 7)
    # A golden donut leads the way
    ring(b, .52, .22, "gold", (0, -6.05, 2.05), rx(78), 30, 12); ring(b, .52, .225, "red_dark", (0, -6.13, 2.06), rx(78), 30, 12, .84)
    for i in range(14): a = i * 2.4; p = Vector((0, -6.15, 2.06)) + rx(78) @ Vector(((.52 + .09 * math.sin(i)) * math.cos(a), (.52 + .09 * math.sin(i)) * math.sin(a), .195)); b.block(p, (.10, .035, .035), ("cream", "mustard", "teal")[i % 3], .010, rx(78) @ rz(i * 50))
    b.block((0, -5.45, 1.72), (.24, .95, .30), "wood_dark", .06, rx(-24))
    for s in (1, -1):
        b.turned([(.20, 0), (.22, .05), (.20, .10)], "gold", 16, (s * 1.62, -4.12, 1.45), rz(s * 52) @ XF); b.tube([(s * 1.72, -4.30, 1.45), (s * 1.80, -4.45, 1.0), (s * 1.80, -4.45, .55)], .04, "charcoal", W, 7, level=0); b.tube([(s * 1.42, -4.45, .60), (s * 1.62, -4.45, .30), (s * 1.80, -4.45, .22), (s * 1.98, -4.45, .30), (s * 2.18, -4.45, .60)], [.02, .055, .065, .055, .02], "charcoal", W, 8, level=0)
        b.tube([(s * 3.0, -.3, 2.08), (s * 3.0, -.3, 2.75)], .05, "wood", W, 8, level=0); b.tube([(s * 2.4, -2.6, 2.08), (s * 2.4, -2.6, 2.75)], .05, "wood", W, 8, level=0); b.tube([(s * 1.2, -4.35, 2.08), (s * 1.2, -4.35, 2.75)], .05, "wood", W, 8, level=0); b.tube([(s * 3.0, -.3, 2.75), (s * 2.4, -2.6, 2.75), (s * 1.2, -4.35, 2.75), (0, -5.1, 2.95)], .045, "wood_dark", W, 8, level=0)


def galleon_stern(b):
    """The back of the ship: 9.4 m wide, 8 m tall. Goes against the cabin wall at y = 0."""
    for z0, z1, w, y, c in ((0, 1.05, 8.6, .55, "brown"), (1.05, 3.05, 9.0, .75, "wood_dark"), (3.05, 3.55, 9.2, .95, "brown"), (3.55, 5.15, 8.4, .80, "maroon"), (5.15, 5.55, 8.0, .90, "brown")): b.block((0, -y / 2, (z0 + z1) / 2), (w, y, z1 - z0), c, .05)
    for z, w, y in ((1.05, 9.2, .92), (3.05, 9.3, 1.08), (3.55, 9.0, 1.06), (5.15, 8.5, 1.0)): b.block((0, -y / 2, z), (w, y, .12), "gold", .03)
    for i in range(7):
        x = -3.72 + i * 1.24; b.block((x, -.76, 2.05), (.98, .12, 1.50), "gold", .03); b.block((x, -.80, 2.05), (.80, .10, 1.32), GLOW if i not in (2, 5) else "navy", .02)
        for u in (-.13, .13): b.plain((x + u, -.84, 2.05), (.035, .05, 1.32), "wood_dark")
        for v in (-.33, 0, .33): b.plain((x, -.838, 2.05 + v), (.80, .05, .035), "wood_dark")
    for i in range(8): x = -4.34 + i * 1.24; b.turned([(.10, 1.15), (.13, 1.25), (.08, 1.45), (.10, 2.4), (.14, 2.85), (.12, 2.95)], "gold", 12, (x, -.80, 0))
    for x in (-3.1, -2.1, 2.1, 3.1): b.block((x, -.80, 4.35), (.72, .12, 1.02), "gold", .03); b.block((x, -.84, 4.35), (.56, .10, .86), GLOW if x > 0 else "navy", .02); b.plain((x, -.88, 4.35), (.04, .05, .86), "wood_dark"); b.plain((x, -.878, 4.35), (.56, .05, .04), "wood_dark")
    # The name board and the skull above it
    b.block((0, -.88, 4.35), (3.0, .16, 1.0), "navy_dark", .05); b.text("SALTY BISCUIT", .40, "gold", front(-.963, 0, 4.36), 2)
    arch = [(-4.0, 5.5), (4.0, 5.5), (4.0, 5.9), (3.0, 6.25), (2.2, 6.9), (1.2, 7.4), (0, 7.55), (-1.2, 7.4), (-2.2, 6.9), (-3.0, 6.25), (-4.0, 5.9)]
    b.rings([[(x, y, z) for x, z in arch] for y in (-.62, -.12)], "maroon", W, level=0); b.tube([(x, -.40, z + .04) for x, z in arch[2:]], .10, "gold", W, 9, level=0)
    b.ball((0, -.66, 6.55), (.46, .24, .42), "cream", W, 20, 12); b.block((0, -.70, 6.12), (.46, .26, .28), "cream", .06)
    for s in (1, -1):
        b.ball((s * .17, -.86, 6.52), (.115, .07, .12), "ink", W, 12, 8); m = ry(s * 32); b.block((0, -.66, 6.35), (2.3, .10, .15), "cream", .04, m)
        for e in (1, -1): b.ball(Vector((0, -.66, 6.35)) + m @ Vector((e * 1.17, 0, .07)), .12, "cream", W, 10, 7); b.ball(Vector((0, -.66, 6.35)) + m @ Vector((e * 1.17, 0, -.07)), .12, "cream", W, 10, 7)
    for i in range(4): b.block((-.15 + i * .10, -.835, 6.10), (.018, .02, .18), "ink", .004)
    for x, z in ((-3.4, 6.1), (0, 7.55), (3.4, 6.1)):
        b.tube([(x, -.40, z), (x, -.62, z + .28), (x, -.62, z + .42)], .04, "ink", W, 8, level=0); b.turned([(.14, 0), (.20, .05), (.12, .08)], "gold", 14, (x, -.62, z + .40)); b.turned([(.14, .08), (.19, .30), (.16, .46)], GLOW, 12, (x, -.62, z + .40)); b.turned([(.21, .46), (.12, .58), (.03, .68)], "gold", 14, (x, -.62, z + .40))
    b.block((0, -.62, .55), (.34, .30, 1.1), "wood_dark", .04)


def galleon_mast(b, light=False):
    """13.5 m mast with two patched sails. The sails hang along X and belly out towards -Y, no lower than 3.3 m."""
    n = 8 if light else 14; b.tube([(0, 0, 0), (0, 0, 5), (0, 0, 13.4)], [.27, .23, .11], "wood", W, n, level=0); b.turned([(.46, 0), (.46, .10), (.34, .22), (.28, .24)], "wood_dark", n)
    for z, w, h in ((6.6, 3.9, 3.0), (10.6, 2.9, 3.2)):
        b.tube([(-w, -.26, z), (0, -.30, z + .03), (w, -.26, z)], [.07, .12, .07], "wood_dark", W, n, level=0)
        c, r = (5, 4) if light else (13, 8)
        def at(u, v, z=z, w=w, h=h): return (w * .93 * (2 * u - 1) * (1 + .06 * v), -.34 - .85 * math.sin(math.pi * (.10 + .80 * v)) * (1 - (2 * u - 1) ** 4 * .75), z - .04 - h * v - .16 * math.sin(math.pi * u) * v * -1)
        for q in (-1, 1): b.sheet([[(at(i / (c - 1), j / (r - 1)), (0, q, 0)) for i in range(c)] for j in range(r)], "cream", .02)
        if light: continue
        for i in range(1, 6): u = i / 6; b.tube([Vector(at(u, j / 6)) + Vector((0, -.022, 0)) for j in range(7)], .010, "tan", W, 4, level=0)
        b.tube([at(0, j / 6) for j in range(7)], .025, "tan", W, 6, level=0); b.tube([at(1, j / 6) for j in range(7)], .025, "tan", W, 6, level=0); b.tube([at(i / 10, 1) for i in range(11)], .025, "tan", W, 6, level=0)
        for u, v, c in ((.24, .62, "red"), (.71, .35, "teal")) if z < 8 else (): b.sheet([[(Vector(at(u + i * .035, v + j * .06)) + Vector((0, -.012, 0)), (0, -1, 0)) for i in range(4)] for j in range(4)], c, .024)
        for s in (1, -1): b.tube([(s * w * .93, -.30, z), (s * w * .4, -.05, z + 1.1), (0, 0, z + 2.0)], .014, "ink", W, 4, level=0)
    if not light:      # skull and spoons on the big sail
        g = lambda x, y, o=0: (x, -1.175 - o - .02 * abs(y), 5.0 + y); b.ball((0, -1.16, 5.12), (.52, .07, .46), "ink", W, 18, 8); b.block((0, -1.17, 4.66), (.50, .08, .30), "ink", .03)
        for s in (1, -1): b.ball((s * .19, -1.225, 5.10), (.13, .03, .14), "cream", W, 12, 6)
    b.turned([(.30, 8.72), (.62, 8.80), (.72, 9.45), (.76, 9.50), (.68, 9.50), (.58, 8.90)], "wood", n + 6)
    if not light:
        for z, r in ((8.95, .655), (9.35, .72)): ring(b, r, .02, "charcoal", (0, 0, z), None, 20, 5)
    for q in (1, -1): b.sheet([[((.05 + 1.35 * i / 6, .10 * math.sin(i * 1.1), 13.25 - .80 * j / 3), (0, q, 0)) for i in range(7)] for j in range(4)], "ink", .008)
    if not light: b.ball((.62, .03, 12.88), (.17, .06, .16), "cream", W, 12, 7); b.tube([(.36, .06, 12.68), (.86, .06, 13.08)], .03, "cream", W, 6, level=0)


def pirate_cannon(b):
    """A ship's gun on its carriage, muzzle at -Y. 1.9 m long."""
    for s in (1, -1):
        extrude(b, [(-.46, .16), (-.46, .56), (-.20, .56), (-.10, .44), (.22, .40), (.32, .28), (.60, .26), (.60, .12), (-.30, .12)], s * .24 - .05, s * .24 + .05, "red_dark", .012)
        for y in (-.30, .40): b.turned([(.05, -.06), (.17, -.055), (.18, -.04), (.18, .04), (.17, .055), (.05, .06)], "wood", 18, (s * .36, y, .18), AX); b.turned([(.05, -.08), (.05, .08)], "charcoal", 10, (s * .36, y, .18), AX)
    for y in (-.30, .40): b.tube([(-.40, y, .18), (.40, y, .18)], .035, "wood_dark", W, 8, level=0)
    b.block((0, .15, .28), (.44, .80, .06), "wood", .015); b.block((0, .42, .40), (.20, .26, .16), "wood_dark", .02, rx(8))
    m = rx(84); b.turned([(.02, -.86), (.05, -.84), (.06, -.78), (.04, -.74), (.13, -.70), (.21, -.66), (.21, -.58), (.19, -.56), (.185, -.10), (.205, -.08), (.205, -.02), (.17, 0), (.145, .62), (.17, .70), (.18, .78), (.17, .84), (.10, .84), (.09, .50)], "charcoal", 24, (0, -.10, .64), m)
    b.tube([(-.30, -.10, .60), (.30, -.10, .60)], .055, "charcoal", W, 10, level=0); b.tube([(0, .46, .78), (.01, .48, .92), (.05, .47, .98)], .012, "cream", W, 6, level=0)
    for i, (x, y, z) in enumerate(((.62, .0, .10), (.62, .21, .10), (.80, .10, .10), (.68, .10, .26))): b.ball((x, y, z), .10, "ink", W, 14, 9)


def treasure_chest(b):
    """An open chest that is far too full, 1.9 m wide with its spill of coins."""
    b.block((0, .12, .30), (1.20, .72, .52), "wood", .03); b.block((0, .12, .03), (1.24, .76, .06), "wood_dark", .015)
    for x in (-.50, 0, .50): b.block((x, .12, .30), (.10, .76, .56), "brass", .02)
    b.block((0, -.255, .44), (.20, .05, .22), "gold", .02); b.ball((0, -.285, .43), (.025, .012, .035), "ink", W, 8, 6)
    prof = [(.10, .0), (.10, .10), (.03, .24), (-.12, .34), (-.30, .37), (-.48, .34), (-.62, .24), (-.70, .10), (-.70, .0)]; m = Matrix.Translation(Vector((0, .50, .57))) @ rx(-108) @ Matrix.Translation(Vector((0, -.02, 0)))
    b.rings([[m @ Vector((x, y, z)) for y, z in prof] for x in (-.60, .60)], "wood", W, level=0)
    for x in (-.50, 0, .50): b.rings([[m @ Vector((x + e, y * 1.03, z * 1.05 + (.004 if z else -.01))) for y, z in prof] for e in (-.05, .05)], "brass", W, level=0)
    for x, q in ((-.26, 7), (.26, 9), (0, 5)): blob(b, (x, .10, .52), .31, "gold", q, .06, 18, 9, .55)
    blob(b, (-.62, -.42, .0), .42, "gold", 12, .10, 16, 7, .38); blob(b, (.55, -.50, .0), .36, "gold", 19, .10, 16, 7, .36)
    for i in range(44):
        a, r = i * 2.4, .46 * math.sqrt((i % 22 + .5) / 22); c = ((0, .10, .62), (-.55, -.42, .10))[i > 25] if i < 36 else (.55, -.50, .08); k = .95 if i < 26 else .75
        x, y = c[0] + r * k * math.cos(a), c[1] + r * k * .60 * math.sin(a); z = c[2] + .10 * (1 - (r / .46) ** 2) * (1 if i < 26 else .4); b.turned([(.045, 0), (.048, .006), (.045, .012)], "mustard" if i % 3 else "gold", 12, (x, y, z), rx(28 * math.sin(i * 1.7)) @ ry(28 * math.cos(i * 2.3)))
    b.turned([(.07, 0), (.075, .015), (.02, .04), (.02, .12), (.08, .16), (.095, .26), (.08, .26), (.06, .18)], "gold", 16, (-.26, .10, .70), rx(18)); ring(b, .11, .045, "tan", (.24, .02, .76), rx(62), 22, 9); ring(b, .11, .047, "red", (.24, .005, .772), rx(62), 22, 9, .8)
    for i, c in enumerate(("red", "teal", "leaf", "iris_blue")): b.ball((-.05 + i * .09, -.12 + .05 * (i % 2), .72), .032, c, W, 6, 4)


def pirate_boat(b):
    """A longboat with one patched sail, 5.4 m long and 5 m tall."""
    hull(b, 5.0, 1.9, .72, ("wood_dark", "brown", "gold", "wood"), .22, .62, .72, .5, 19, .07)
    for y in (-1.0, .30, 1.45): b.block((0, y, .56), (1.66 if y < 1 else 1.45, .28, .05), "wood", .012)
    b.tube([(0, -.65, .2), (0, -.65, 4.9)], [.075, .045], "wood", W, 10, level=0); b.tube([(-1.35, -.72, 4.25), (1.35, -.72, 4.25)], .045, "wood_dark", W, 8, level=0); b.tube([(-1.25, -.72, 1.85), (1.25, -.72, 1.85)], .035, "wood_dark", W, 8, level=0)
    at = lambda u, v: (1.22 * (2 * u - 1), -.76 - .45 * math.sin(math.pi * v) * (1 - (2 * u - 1) ** 4 * .7), 4.22 - 2.34 * v)
    for j in range(5):
        for q in (-1, 1): b.sheet([[(at(i / 10, (j + k / 3) / 5), (0, q, 0)) for i in range(11)] for k in range(4)], "cream" if j % 2 == 0 else "red", .012)
    b.ball((0, -1.215, 3.12), (.34, .05, .30), "ink", W, 16, 7); b.block((0, -1.22, 2.80), (.32, .06, .18), "ink", .02)
    for s in (1, -1):
        b.ball((s * .125, -1.262, 3.10), (.08, .02, .09), "cream", W, 10, 6); b.tube([(s * .82, 1.05, .82), (s * 1.42, .25, .70), (s * 1.95, -.45, .45)], .025, "tan", W, 7, level=0); b.block((s * 2.05, -.58, .41), (.16, .44, .03), "tan", .01, rz(s * 38) @ rx(-14)); b.tube([(s * .80, -.10, .80), (0, -.65, 4.7)], .011, "ink", W, 5, level=0)
    for q in (1, -1): b.shape([(0, 4.55), (q * .55, 4.68), (0, 4.88)], "ink", lambda x, z, o=0, q=q: (q * (.006 + o), -.62 + abs(x), z) if True else None)
    b.block((-.32, .82, .36), (.50, .36, .28), "wood_dark", .03); b.block((-.32, .82, .46), (.54, .40, .05), "gold", .015); b.turned([(.17, 0), (.21, .10), (.21, .26), (.17, .36)], "wood", 14, (.38, .82, .22)); ring(b, .205, .012, "charcoal", (.38, .82, .32), None, 16, 5); ring(b, .205, .012, "charcoal", (.38, .82, .48), None, 16, 5)
    b.block((0, 2.42, .80), (.06, .36, .86), "wood_dark", .02); b.tube([(0, 2.42, 1.18), (0, 1.75, 1.10)], .025, "wood", W, 7, level=0); b.turned([(.06, 0), (.09, .03), (.08, .18), (.05, .22)], GLOW, 12, (0, -2.72, 1.42)); b.tube([(0, -2.62, 1.05), (0, -2.72, 1.42)], .03, "ink", W, 7, level=0)


# ------------------------------------------------------------------ the cruise ship
def lifeboat(b):
    """A closed orange lifeboat, 6 m long, hanging in its davits. Bow at -Y; the davits stand on the +X side."""
    n = 20; rs = []
    for i in range(n + 1):
        t = i / n; e = min(1, math.sin(math.pi * (.03 + .94 * t)) ** .42); w = 1.12 * e; lo = .30 + .42 * (1 - e) * 1.6; hi = 2.42 - .75 * (1 - e) * 1.5; y = -2.95 + 5.9 * t; r = 1.38
        rs.append([(w * .30, y, lo), (w * .82, y, lo + .22), (w, y, r - .14), (w * 1.05, y, r - .10), (w * 1.05, y, r + .06), (w * .98, y, r + .10), (w * .86, y, r + (hi - r) * .72), (w * .55, y, hi - .02), (0, y, hi + .03), (-w * .55, y, hi - .02), (-w * .86, y, r + (hi - r) * .72), (-w * .98, y, r + .10), (-w * 1.05, y, r + .06), (-w * 1.05, y, r - .10), (-w, y, r - .14), (-w * .82, y, lo + .22), (-w * .30, y, lo)])
    b.rings(rs, lambda i, j: "red" if j in (2, 3, 4, 11, 12, 13) else "orange" if 4 < j < 11 else "red_dark" if j == 16 else "white", W, level=0)
    b.block((0, .95, 2.52), (1.05, 1.20, .40), "orange", .10); b.block((0, .345, 2.56), (.84, .04, .22), "navy", .01)
    for s in (1, -1):
        for y in (-1.75, -1.05, -.35, .35, 1.75): b.block((s * 1.005, y, 1.78), (.06, .44, .26), "white", .02, ry(-s * 10)); b.block((s * 1.025, y, 1.78), (.05, .34, .17), "navy", .015, ry(-s * 10))
        b.block((s * .525, .95, 2.56), (.04, .84, .20), "navy", .01); b.block((s * 1.00, 1.06, 1.88), (.07, .66, .72), "white", .02, ry(-s * 10)); b.text("MS BUFFET 1", .26, "navy", lambda x, z, s=s: (s * (1.075 + (z - .10) * .17), s * x, 1.02 + z), 1)
        b.tube([(s * 1.17, -2.0 + i * .5, 1.36 - .09 * (i % 2)) for i in range(9)], .016, "cream", W, 5, level=0)
    for y in (-2.05, 2.05): b.tube([(0, y, 2.2), (0, y, 3.52)], .022, "ink", W, 6, level=0); b.block((0, y, 2.32), (.12, .22, .26), "steel", .03); b.block((0, y, 3.45), (.16, .16, .26), "red", .03)
    b.turned([(.05, 0), (.07, .02), (.07, .10), (.03, .14)], GLOW, 10, (0, .95, 2.72)); b.turned([(.05, 0), (.20, .04), (.05, .08)], "brass", 12, (0, 2.94, .95), AY)


def boat_davit(b):
    """One arm for the lifeboat: stands at the origin and reaches 1.75 m out towards -Y at 3.6 m."""
    b.block((0, .10, .10), (.50, .70, .20), "white", .04); b.tube([(0, .20, .15), (0, .32, 1.4), (0, .22, 2.7), (0, -.25, 3.45), (0, -1.0, 3.66), (0, -1.80, 3.62)], [.15, .14, .13, .12, .10, .085], "white", W, 12, level=0)
    b.block((0, -1.75, 3.56), (.18, .20, .22), "red", .03); b.tube([(0, .30, .9), (0, .42, .9)], .15, "charcoal", W, 14, level=0); b.tube([(-.12, .46, .9), (.24, .46, .9)], .02, "red", W, 7, level=0); b.block((0, -.02, .42), (.16, .16, .56), "white", .03)
    b.tube([(0, .33, 1.05), (0, .30, 2.65), (0, -.28, 3.60), (0, -1.70, 3.72)], .014, "ink", W, 5, level=0)


def ship_funnel(b):
    """The big funnel: 4 m wide, 7 m long, 7 m tall."""
    n = 30; el = lambda a, c, z, y=0: [(a * math.copysign(abs(math.cos(t)) ** .8, math.cos(t)), y + c * math.sin(t), z) for t in [2 * math.pi * i / n for i in range(n)]]
    zs = [(0, 2.05, 3.5, 0, "white"), (1.0, 1.98, 3.35, .05, "red"), (3.0, 1.88, 3.1, .25, "red"), (3.02, 1.90, 3.12, .25, "white"), (3.6, 1.87, 3.05, .30, "white"), (3.62, 1.85, 3.03, .30, "red"), (5.3, 1.75, 2.8, .50, "navy_dark"), (6.3, 1.72, 2.7, .62, "navy_dark"), (6.45, 1.55, 2.5, .62, "ink"), (6.0, 1.45, 2.3, .62, "ink")]
    b.rings([el(a, c, z, y) for z, a, c, y, _ in zs], lambda i, _: zs[i][4], W, level=0)
    for x, y in ((-.55, -.6), (.55, -.6), (-.55, 1.4), (.55, 1.4)): b.turned([(.34, 5.9), (.34, 7.05), (.28, 7.05), (.26, 6.2)], "charcoal", 16, (x, y, 0))
    for s in (1, -1):
        g = lambda y, z, o=0, s=s: (s * (1.955 + o - .045 * z / 2), .2 + s * y, 2.1 + z); ring(b, .78, .13, "cream", (s * 1.90, .2, 2.05), AX, 30, 9); ring(b, .30, .10, "cream", (s * 1.90, .2, 2.05), AX, 22, 8) if False else None
        b.block((s * 1.93, .2, 2.05), (.12, .12, .95), "cream", .03); b.block((s * 1.93, .02, 2.32), (.10, .07, .38), "cream", .02); b.block((s * 1.93, .38, 2.32), (.10, .07, .38), "cream", .02)
        for i in range(7): b.tube([(s * 1.4, 2.9, .5 + i * .7), (s * 1.0, 3.35 - i * .02, .5 + i * .7)], .02, "steel", W, 5, level=0) if False else None
    b.block((0, -3.3, .75), (1.1, .5, 1.5), "white", .05); b.block((0, -3.56, .75), (.70, .05, 1.2), "steel", .02)


def ship_helm(b):
    """The bridge console with its wheel, 2.6 m wide. The sailor stands at +Y."""
    extrude(b, [(-.42, 0), (-.42, 1.02), (-.30, 1.10), (.34, .84), (.40, .78), (.34, .10), (.30, 0)], -1.30, 1.30, "white", .03); b.block((0, -.02, .06), (2.54, .70, .12), "charcoal", .02)
    slope = lambda x, y, o=0.0: (x, y - o * .37, .967 - (y - .02) * .406 + o * .93); m = rx(-22)
    for x, c in ((-.92, "leaf_dark"), (.92, "navy")): b.shape([(x - .27, -.20), (x + .27, -.20), (x + .27, .20), (x - .27, .20)], "ink", raise_by(slope, .004)); b.shape(circle(.17, 22, x, 0), c, raise_by(slope, .007))
    b.shape(burst(.05, 5, .4), "mustard", lambda x, y, o=0: slope(.92 + x, .03 + y, .012 + o)); b.shape([(-.92, 0), (-.80, .11), (-.86, .14)], "leaf", raise_by(slope, .010))
    for i in range(12): x = -.50 + (i % 6) * .055; b.ball(slope(x, -.10 + .10 * (i // 6), .006), .017, ("red", "mustard", "leaf", "cream")[i * 7 % 4], W, 8, 5)
    for x in (.32, .46): b.block(slope(x, .02, .01), (.03, .26, .02), "ink", .005, m); b.tube([slope(x, .06 - x * .1, 0), Vector(slope(x, .06 - x * .1, 0)) + Vector((0, .02, .16))], .014, "steel", W, 6, level=0); b.ball(Vector(slope(x, .06 - x * .1, 0)) + Vector((0, .02, .17)), .032, "red" if x < .4 else "ink", W, 10, 7)
    b.text("MS BUFFET", .26, "navy", front(-.432, 0, .60), 2); b.block((0, -.43, .30), (2.3, .03, .05), "red", .01)
    c = Vector((0, .56, .98)); b.tube([(0, .30, .92), (0, .56, .98)], .05, "brass", W, 10, level=0); m = rx(82); ring(b, .33, .028, "wood", c, m, 30, 8); ring(b, .33, .012, "brass", c + Vector((0, .028, .003)), m, 30, 6); b.turned([(.08, -.04), (.09, 0), (.08, .04)], "brass", 16, c, m)
    for i in range(8): a = i * math.pi / 4; d = m @ Vector((math.cos(a), math.sin(a), 0)); b.tube([c + d * .06, c + d * .33, c + d * .40, c + d * .47], [.016, .014, .020, .014], "wood", W, 7, level=0)
    b.block((-.40, -.36, 1.16), (.30, .06, .24), "charcoal", .015); b.text("SNACKS AHEAD", .052, "mustard", front(-.392, -.40, 1.16), 1); b.turned([(.10, 0), (.10, .14), (.115, .16), (.02, .24)], "brass", 16, (.62, -.30, 1.06))


def choc_fountain(b):
    """Four tiers of running chocolate on a round table with strawberries. 1.9 m tall."""
    b.turned([(.80, .02), (.82, .06), (.74, .76), (.86, .77), (.87, .80), (.85, .82), (.02, .82)], lambda r, _: "white" if r < 2 else "cream", 32); ring(b, .87, .025, "gold", (0, 0, .79), None, 36, 7)
    b.turned([(.40, .82), (.44, .90), (.42, .98), (.38, .93)], "steel", 28); b.tube([(0, 0, .85), (0, 0, 1.86)], .05, "steel", W, 12, level=0)
    n = 36
    for z, r in ((1.14, .34), (1.40, .25), (1.63, .17), (1.83, .09)):
        b.turned([(.04, z - .07), (r * .7, z - .02), (r, z + .01), (r * .9, z + .035), (.04, z + .06)], "leather", n); low = .20 if z > 1.2 else .19
        b.rings([[((r + q) * (1 + .035 * math.cos(9 * a)) * math.cos(a), (r + q) * (1 + .035 * math.cos(9 * a)) * math.sin(a), zz) for a in [2 * math.pi * i / n for i in range(n)]] for q, zz in ((-.02, z + .035), (.012, z + .015), (.022, z - .05), (.020, z - low), (.004, z - low), (.0, z - .04))], "brown", W, level=0)
    b.turned([(.40, .925), (.37, .945), (.02, .95)], "brown", 28); b.ball((0, 0, 1.92), (.045, .045, .06), "red", W, 10, 8)
    for i in range(18):
        a = 2 * math.pi * i / 18; p = Vector((.66 * math.cos(a), .66 * math.sin(a), .82))
        if i % 3 == 0: b.block(p + Vector((0, 0, .04)), (.10, .10, .08), "tan", .02, rz(math.degrees(a)))
        else: b.turned([(.012, 0), (.040, .045), (.038, .065), (.015, .080)], "red", 10, p); b.turned([(.030, .072), (.004, .092)], "leaf", 7, p)


def deck_rail(b, light=False):
    """3 m of white ship's rail with a teak top. 1.15 m tall."""
    for x in (-1.5, -.5, .5, 1.5): b.block((x, 0, .55), (.06, .06, 1.10), "white", .012) if not light else b.plain((x, 0, .55), (.06, .06, 1.10), "white")
    for z in (.22, .42, .62, .82): b.tube([(-1.5, 0, z), (1.5, 0, z)], .015, "white", W, 4 if light else 6, level=0)
    b.block((0, 0, 1.12), (3.06, .15, .06), "wood", .02) if not light else b.plain((0, 0, 1.12), (3.06, .15, .06), "wood"); b.plain((0, 0, .04), (3.0, .05, .08), "white")
    if not light: life_ring(b, (0, -.09, .66), .25, rx(90))


# ------------------------------------------------------------------ the aquarium
def fin(b, pts, thick, color):
    """A flat fin: outline of points in space, swollen by thick along its normal."""
    p = [Vector(q) for q in pts]; c = sum(p, Vector()) / len(p); n = (p[1] - p[0]).cross(p[2] - p[0]).normalized(); b.rings([[q + (c - q) * .10 + n * thick for q in p], [q for q in p], [q + (c - q) * .10 - n * thick for q in p]], color, W, level=0)


def aqua_shark(b, light=False):
    """3.4 m from nose to tail, swimming towards -Y."""
    n = 10 if light else 20; prof = ((-1.60, .72, .04, .03), (-1.48, .71, .14, .11), (-1.15, .68, .25, .23), (-.65, .66, .34, .33), (-.05, .66, .36, .37), (.50, .69, .28, .30), (1.0, .74, .16, .19), (1.38, .78, .07, .10), (1.52, .80, .05, .08)); sway = lambda y: .10 * math.sin((y + 1.6) * 1.5) * max(0, y + 1.0) / 2
    b.rings([[(sway(y) + w * math.cos(t), y, z + h * math.sin(t)) for t in [2 * math.pi * (i + .5) / n for i in range(n)]] for y, z, w, h in prof], lambda i, j: "white" if n * .56 < j + .5 < n * .94 else "grey", W, level=0)
    fin(b, [(.0, -.35, .98), (0, .02, 1.42), (0, .10, 1.44), (0, .22, 1.0)], .035, "grey"); fin(b, [(sway(1.4), 1.28, .82), (sway(1.7) + .04, 1.72, 1.34), (sway(1.7) + .04, 1.80, 1.32), (sway(1.5), 1.52, .84)], .025, "grey"); fin(b, [(sway(1.4), 1.34, .76), (sway(1.6), 1.60, .44), (sway(1.6), 1.66, .46), (sway(1.5), 1.52, .80)], .020, "grey")
    for s in (1, -1):
        fin(b, [(s * .28, -.62, .52), (s * .92, -.12, .34), (s * .94, -.02, .34), (s * .26, -.18, .50)], .025, "grey"); fin(b, [(s * .16, .62, .50), (s * .38, .88, .40), (s * .15, .86, .52)], .015, "grey"); b.ball((s * .195, -1.26, .775), .032, "ink", W, 9, 6)
        if light: continue
        b.ball((s * .213, -1.268, .787), .009, "white", W, 5, 4)
        for i in range(4): y = -.86 + i * .075; b.tube([(s * (.300 + i * .010), y, .80), (s * (.325 + i * .008), y + .02, .68), (s * (.300 + i * .008), y + .03, .56)], .009, "charcoal", W, 5, level=0)
    if not light:
        b.tube([(.155 * math.cos(a) * 1.2, -1.36 + .20 * abs(math.cos(a)) ** 2, .602 - .015 * math.sin(a)) for a in [math.pi * i / 10 for i in range(11)]], .014, "mouth", W, 6, level=0)
        for i in range(7): a = math.pi * (i + 1) / 8; b.turned([(.013, 0), (.002, -.035)][::-1], "white", 5, (.155 * math.cos(a) * 1.2, -1.375 + .20 * math.cos(a) ** 2, .602))


def whale_bones(b):
    """A whale skeleton of 9.6 m, skull towards -Y. Hangs by itself: the lowest rib is at z = 0, the wires end at 3.6 m."""
    spine = lambda t: Vector((0, -2.2 + 6.6 * t, 1.75 + .30 * math.sin(t * 2.6) - .55 * t * t))
    for i in range(30):
        t = i / 29; p = spine(t); r = .17 * (1 - t * .72); b.turned([(r * .8, -.07), (r, -.05), (r, .05), (r * .8, .07)], "cream", 10, p, XF); h = .34 * (1 - t * .7); b.plain(p + Vector((0, .03, r + h * .4)), (.05, .10, h), "cream")
        if 13 < i < 27: 
            for s in (1, -1): b.plain(p + Vector((s * (r + .10 * (1 - t) + .05), .02, 0)), (.24 * (1.3 - t), .08, .045), "cream")
    b.tube([spine(k / 10) for k in range(11)], .055, "tan", W, 7, level=0)
    for i in range(11):
        t = .03 + i * .040; p = spine(t); k = math.sin(math.pi * (.22 + .66 * i / 10)); w, d = .98 * k, 1.72 * k
        for s in (1, -1): b.tube([p + Vector((s * .10, 0, .02)), p + Vector((s * w * .75, .05, -.10 * k)), p + Vector((s * w, .14, -d * .42)), p + Vector((s * w * .82, .26, -d * .78)), p + Vector((s * w * .40, .34, -d))], [.045, .055, .050, .042, .022], "cream", W, 6, level=0)
    # Skull: a long beak, the brain case and two jaw bones
    b.rings([[(x * w, y, z + h * q) for x, q in ((-1, -.3), (-.8, .5), (0, 1), (.8, .5), (1, -.3), (.6, -1), (-.6, -1))] for y, z, w, h in ((-2.15, 1.80, .34, .30), (-2.55, 1.84, .82, .42), (-3.0, 1.74, .86, .32), (-3.5, 1.56, .55, .20), (-4.3, 1.28, .34, .13), (-5.0, 1.00, .12, .06))], "cream", W, level=0)
    for s in (1, -1):
        b.ball((s * .72, -2.86, 1.72), (.18, .24, .15), "ink", W, 12, 8); b.tube([(s * .74, -2.45, 1.48), (s * .98, -3.0, 1.08), (s * .92, -3.7, .78), (s * .55, -4.5, .62), (s * .10, -4.98, .64)], [.09, .13, .12, .10, .06], "cream", W, 10, level=0)
        b.tube([(s * .70, -1.55, 1.30), (s * 1.02, -1.35, .95), (s * 1.30, -1.05, .72)], [.10, .08, .07], "cream", W, 8, level=0)
        for f in range(4): b.tube([(s * 1.30, -1.05, .72), (s * (1.52 + f * .02), -.86 + f * .13, .58 - f * .02), (s * (1.76 - f * .05), -.62 + f * .20, .46 - f * .03)], [.045, .040, .018], "cream", W, 6, level=0)
    for y, z in ((-3.1, 2.0), (-1.0, 2.1), (1.4, 2.2), (3.6, 1.7)): b.tube([(0, y, z - .1), (0, y, 3.6)], .012, "steel", W, 5, level=0)


def jelly(b, c, r, dome, k=0, light=False):
    n = 10 if light else 20; x, y, z = c; b.turned([(r * .72, -.02 * r), (r, .0), (r * 1.02, r * .18), (r * .88, r * .52), (r * .52, r * .80), (.01, r * .90)], dome, n, c); b.turned([(r * .30, -.10 * r), (r * .62, 0), (r * .50, r * .06)], GLOW, n, (x, y, z - .015))
    for i in range(6 if light else 11): a = 2 * math.pi * i / (6 if light else 11) + k; b.tube([(x + r * (.86 + .10 * math.sin(q * 1.4 + i + k)) * math.cos(a + q * .10) * (1 - q * .09), y + r * (.86 + .10 * math.sin(q * 1.4 + i + k)) * math.sin(a + q * .10) * (1 - q * .09), z - r * q * .52) for q in range(6)], [r * .045] * 5 + [r * .015], dome, W, 5, level=0)
    for i in range(4): a = i * math.pi / 2 + k; b.tube([(x + r * .20 * math.cos(a) * (1 + .4 * math.sin(q * 1.9 + i)), y + r * .20 * math.sin(a) * (1 + .4 * math.cos(q * 1.7 + i)), z - r * q * .34) for q in range(6)], [r * .10, r * .13, r * .11, r * .10, r * .07, r * .03], "cream", W, 6, level=0)


def jelly_tank(b, light=False):
    """The inside of a round tank: foot, lid and three glowing jellyfish. The map puts glass around it. 2 m across, 2.9 m tall."""
    n = 20 if light else 36; b.turned([(1.02, 0), (1.02, .10), (.95, .14), (.95, .52), (1.02, .56), (1.02, .64), (.90, .64)], "navy_dark", n); b.shape(circle(.90, n), GLOW, top(.645)); b.turned([(.93, 2.62), (1.02, 2.62), (1.02, 2.80), (.90, 2.90), (.02, 2.90)], "navy_dark", n); ring(b, 1.02, .02, "teal", (0, 0, .60), None, n, 6)
    for i in range(6): a = i * math.pi / 3 + .3; b.tube([(.97 * math.cos(a), .97 * math.sin(a), .60), (.97 * math.cos(a), .97 * math.sin(a), 2.66)], .022, "steel", W, 6, level=0)
    jelly(b, (-.30, -.22, 2.02), .34, "red", 0, light); jelly(b, (.36, .16, 1.62), .29, "iris_blue", 1, light); jelly(b, (.02, .42, 2.24), .20, "orange", 2, light); jelly(b, (.16, -.52, 1.20), .17, "red", 3, light)


def reef(b, light=False):
    """A lump of coral reef, 2.6 m wide and 1.5 m tall."""
    n = 8 if light else 14
    for i, (x, y, r) in enumerate(((-.55, .10, .62), (.45, .15, .70), (0, -.25, .50), (1.0, -.10, .36))): blob(b, (x, y, r * .45), r, "tan" if i % 2 else "grey", i * 9, .14, n, 7, .75)
    def branch(p, d, l, r, c, deep):
        q = p + d * l; b.tube([p, p.lerp(q, .5) + Vector((.02, .01, 0)), q], [r, r * .85, r * .7], c, W, 5 if light else 7, level=0); b.ball(q, r * .85, c, W, 6, 5)
        if deep:
            for s in (1, -1): branch(q, (d + Vector((s * .75, .35 * math.sin(p.x * 9 + s), 0))).normalized(), l * .68, r * .72, c, deep - 1)
    branch(Vector((-.62, .05, .75)), Vector((-.10, 0, 1)), .34, .055, "red", 2); branch(Vector((.62, .18, .85)), Vector((.15, .1, 1)).normalized(), .30, .050, "orange", 2); branch(Vector((-.05, -.35, .55)), Vector((0, -.2, 1)).normalized(), .22, .040, "mustard", 1 if light else 2)
    for i in range(5): a = -.9 + i * .10; b.turned([(.030, 0), (.055, .20), (.075, .34), (.055, .35), (.035, .20)], "maroon" if i % 2 else "iris_blue", 10, (.95 + .16 * math.cos(i * 2.4), -.10 + .16 * math.sin(i * 2.4), .38 - .02 * i))
    for i in range(7):
        x, y = -1.12 + .10 * math.cos(i * 2.4), -.05 + .12 * math.sin(i * 2.4); b.tube([(x + .06 * math.sin(q * 1.3 + i), y + .04 * math.cos(q * 1.1 + i), .05 + q * (.20 + .03 * (i % 3))) for q in range(6)], [.030, .034, .032, .028, .020, .006], "leaf" if i % 2 else "leaf_dark", W, 5, .4, level=0)
    ring(b, .10, .07, "maroon", (.30, -.62, .10), rx(20), 14, 8) if False else None
    for i in range(5): a = 2 * math.pi * i / 5; b.tube([(.35, -.72, .06), (.35 + .17 * math.cos(a), -.72 + .17 * math.sin(a), .035)], [.05, .015], "orange", W, 6, level=0)


def pump_unit(b):
    """A big water pump with its filter tank, 2.4 m wide and 2.2 m tall."""
    b.block((0, 0, .08), (2.40, 1.05, .16), "charcoal", .03)
    b.turned([(.36, .16), (.46, .22), (.48, .40), (.48, 1.42), (.44, 1.58), (.26, 1.74), (.10, 1.78)], "iris_blue", 26, (-.68, .02, 0)); ring(b, .485, .025, "steel", (-.68, .02, .42), None, 26, 7); ring(b, .485, .025, "steel", (-.68, .02, 1.38), None, 26, 7)
    b.turned([(.30, -.12), (.34, -.10), (.34, .10), (.30, .12)], "red", 24, (.18, 0, .52), XF); b.turned([(.12, -.26), (.12, -.10)], "red", 16, (.18, .30, .52), XF); b.turned([(.23, -.36), (.26, -.32), (.26, .34), (.20, .42)], "mustard", 22, (.88, 0, .52), AX); b.block((.88, 0, .24), (.62, .36, .18), "charcoal", .03)
    for i in range(9): b.block((.62 + i * .062, 0, .52), (.018, .55, .55), "mustard", .006)
    b.tube([(.18, 0, .80), (.18, 0, 1.75), (.12, 0, 2.02), (-.10, 0, 2.12), (-.42, 0, 2.12), (-.62, .01, 2.02), (-.68, .02, 1.74)], .09, "teal", W, 12, level=0); b.tube([(.18, -.10, .52), (.18, -.40, .52), (.18, -.48, .44), (.18, -.50, .14)], .09, "teal", W, 12, level=0)
    for z in (1.0, 1.62): ring(b, .10, .03, "steel", (.18, 0, z), None, 18, 6)
    ring(b, .17, .020, "red", (.18, -.20, 1.30), XF, 22, 7); b.tube([(.18, 0, 1.30), (.18, -.20, 1.30)], .022, "steel", W, 7, level=0)
    for i in range(3): m = ry(i * 60); b.tube([Vector((.18, -.20, 1.30)) + m @ Vector((-.17, 0, 0)), Vector((.18, -.20, 1.30)) + m @ Vector((.17, 0, 0))], .011, "red", W, 6, level=0)
    for x, z, a in ((-.82, 1.05, 40), (-.54, 1.05, -30)): b.turned([(.10, -.03), (.11, 0), (.10, .03)], "brass", 18, (x, -.475, z), XF); b.shape(circle(.088, 16), "white", front(-.507, x, z)); b.block((x, -.510, z + .02), (.010, .006, .075), "red", .002, ry(a))
    b.block((-.68, -.475, .72), (.46, .03, .22), "cream", .01); b.text("SEA IN", .11, "navy", front(-.492, -.68, .72), 1); b.block((.98, -.34, 1.02), (.42, .10, .50), "steel", .02); b.tube([(.98, -.30, .24), (.98, -.30, .80)], .03, "steel", W, 7, level=0)
    for i, c in enumerate(("leaf", "red", "mustard")): b.ball((.86 + i * .12, -.395, 1.14), .028, c if c != "leaf" else GLOW, W, 9, 6)
    b.text("HUMMM", .10, "ink", front(-.3925, .98, .96), 1)


def mini_sub(b):
    """A yellow submarine for one and a half people: 4.4 m long, 2.7 m tall. Bow at -Y."""
    n = 30; prof = ((-1.72, .55), (-1.66, .66), (-1.45, .80), (-1.05, .90), (-.4, .94), (.4, .94), (1.0, .84), (1.5, .60), (1.85, .32), (1.98, .18))
    b.rings([[(r * math.cos(t), y, 1.05 + r * math.sin(t)) for t in [2 * math.pi * i / n for i in range(n)]] for y, r in prof], lambda i, j: "mustard" if i not in (4,) else "mustard", W, level=0)
    # Big window in the nose
    ring(b, .62, .075, "brass", (0, -1.70, 1.05), rx(90), 34, 9); b.rings([[(r * math.cos(t), y, 1.05 + r * math.sin(t)) for t in [2 * math.pi * i / 28 for i in range(28)]] for y, r in ((-1.60, .58), (-1.85, .54), (-2.05, .40), (-2.16, .20), (-2.18, .02))], "glass", W, level=0)
    for i in range(10): a = 2 * math.pi * i / 10; b.ball((.625 * math.cos(a), -1.775, 1.05 + .625 * math.sin(a)), .030, "brown", W, 7, 5)
    for y in (-.95, .95): r = .905 if y < 0 else .86; ring(b, r, .030, "orange", (0, y, 1.05), rx(90), 34, 7)
    b.rings([[(.42 * k * math.cos(t), .05 + .60 * k * math.sin(t), z) for t in [2 * math.pi * i / 24 for i in range(24)]] for z, k in ((1.80, 1.10), (2.05, 1.0), (2.42, .94), (2.46, 1.02), (2.52, .98))], lambda i, _: "orange" if i > 2 else "mustard", W, level=0); b.turned([(.26, 2.51), (.28, 2.56), (.20, 2.61), (.02, 2.63)], "brass", 20, (0, .05, 0))
    b.tube([(.18, .42, 2.45), (.18, .42, 3.05), (.18, .36, 3.14), (.18, .22, 3.15)], .045, "steel", W, 9, level=0); b.turned([(.060, 0), (.065, .05), (.050, .06)], "charcoal", 12, (.18, .22, 3.15), XF)
    for s in (1, -1):
        for y in (-.45, .35): b.turned([(.20, -.04), (.21, .0), (.20, .04)], "brass", 22, (s * .925, y, 1.22), AX); b.turned([(.150, -.05), (.150, .052), (.02, .066)] if s > 0 else [(.02, -.066), (.150, -.052), (.150, .05)], "navy", 20, (s * .925, y, 1.22), AX)
        b.block((s * 1.06, -.70, .82), (.50, .42, .05), "orange", .02, rx(8)); b.block((s * .50, 1.72, 1.05), (.75, .42, .06), "orange", .02); b.block((s * .52, 0, .13), (.14, 2.6, .14), "charcoal", .04); b.block((s * .50, -.75, .27), (.08, .10, .22), "charcoal", .02); b.block((s * .50, .75, .27), (.08, .10, .22), "charcoal", .02)
        b.turned([(.10, 0), (.15, .10), (.15, .16), (.13, .17)], "charcoal", 16, (s * .66, -1.44, .46), XF); b.shape(circle(.125, 16), GLOW, front(-1.613, s * .66, .46)); b.tube([(s * .64, -1.35, .46), (s * .56, -1.20, .60)], .035, "charcoal", W, 7, level=0)
        b.text("DEEP FRY", .22, "red_dark", lambda x, z, s=s: (s * math.sqrt(max(.01, .952 ** 2 - (z - .27) ** 2)), s * x, .78 + z), 1)
    b.block((0, 1.72, 1.50), (.06, .42, .75), "orange", .02); b.block((0, 1.72, .60), (.06, .42, .62), "orange", .02); b.turned([(.05, 0), (.07, .05), (.06, .20), (.02, .24)], "brass", 12, (0, 1.96, 1.05), AY)
    for i in range(4): m = Matrix.Translation(Vector((0, 2.12, 1.05))) @ ry(i * 90); b.block(m @ Vector((0, 0, .22)), (.16, .03, .34), "brass", .010, ry(i * 90) @ rz(28))


for _n, _f in (("pier_boat", pier_boat), ("fish_slab", fish_slab), ("pier_gull", pier_gull), ("lobster_pots", lobster_pots), ("net_rack", net_rack), ("lighthouse_tower", lighthouse_tower), ("zip_seat", zip_seat), ("fog_horn", fog_horn), ("keeper_hive", keeper_hive), ("bell_buoy", bell_buoy), ("skull_cave", skull_cave), ("galleon_bow", galleon_bow), ("galleon_stern", galleon_stern), ("pirate_cannon", pirate_cannon), ("treasure_chest", treasure_chest), ("pirate_boat", pirate_boat),
               ("lifeboat", lifeboat), ("boat_davit", boat_davit), ("ship_funnel", ship_funnel), ("ship_helm", ship_helm), ("choc_fountain", choc_fountain), ("whale_bones", whale_bones), ("pump_unit", pump_unit), ("mini_sub", mini_sub)):
    PROPS[_n] = (_f, ())
for _n, _f in (("cove_rock", cove_rock), ("galleon_side", galleon_side), ("galleon_mast", galleon_mast), ("deck_rail", deck_rail), ("aqua_shark", aqua_shark), ("jelly_tank", jelly_tank), ("reef", reef)):
    PROPS[_n] = (_f, (1, 1))
PROPS["sign_pier"] = (lambda b: shop_sign(b, "HOOK LINE & SNACKER", "navy", "cream", 7.0), ()); PROPS["sign_buffet"] = (lambda b: shop_sign(b, "MIDNIGHT BUFFET", "maroon", "gold", 5.5), ()); PROPS["sign_aqua"] = (lambda b: shop_sign(b, "DEEP BLUE", "navy", "cream", 6.0), ()); PROPS["sign_plank"] = (lambda b: signpost(b, ("KEEP OUT", "OR WALK", "THE PLANK"), "wood_dark", "cream"), ())
