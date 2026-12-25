"""Animals and buildings for the farm. Loaded by props.py. Metres; the front faces -Y."""


def _oval(y, z, w, h, n=22): return [(w * math.cos(t), y, z + h * math.sin(t)) for t in [2 * math.pi * i / n for i in range(n)]][::-1]


def _skin(b, q, voxel, tris, light, coat, fields, tint, fine):
    """Melts the parts into one skin and paints the markings into it. Returns a tree to put the face on."""
    skin = Prop()
    tree = skin.fuse(q, voxel, 5, tris // 4 if light else tris, coat, W)
    verts, faces = painted(*skin.fused, fields, fine * (2.5 if light else 1))
    b.big.append((len(b.verts), len(b.verts) + len(verts)))
    b.raw(verts, faces, [tint(sum((verts[k] for k in f), Vector()) / 3) for f in faces], W)
    return tree


def _eye(b, at, r, s, white=None):
    if white: b.ball(at, (r * 1.25, r * .9, r * 1.2), white, W, 14, 9)
    b.ball(at + Vector((s * r * .25, -r * .25, 0)), (r, r * .85, r), "ink", W, 14, 9)
    b.ball(at + Vector((s * r * .55, -r * .95, r * .42)), (r * .24, r * .2, r * .24), "white", W, 6, 5)


def cow(b, light=False):
    """A dairy cow, nose at -Y, 2.3 m long, 1.5 m tall."""
    q, c = Prop(), "white"
    q.rings([_oval(*r) for r in ((-.80, 1.10, .10, .16), (-.70, 1.08, .24, .30), (-.45, 1.03, .32, .36), (-.05, .99, .37, .38), (.35, 1.01, .36, .37), (.62, 1.08, .30, .32), (.78, 1.12, .20, .23), (.85, 1.14, .08, .10))], c, W)
    limb(q, [(-.62, 1.14), (-.86, 1.24), (-1.04, 1.32)], [.25, .20, .16], c, 18)
    q.ball((0, -1.10, 1.34), (.150, .180, .165), c, W, 20, 13)
    limb(q, [(-1.14, 1.32), (-1.28, 1.20), (-1.37, 1.12)], [.130, .112, .108], c, 16)
    q.ball((0, -1.385, 1.105), (.128, .085, .092), c, W, 18, 12)
    q.ball((0, .46, .70), (.17, .20, .13), c, W, 16, 11)
    for s in (1, -1):
        q.ball((s * .20, -.56, .95), (.14, .21, .28), c, W, 16, 11); q.ball((s * .21, .60, 1.00), (.15, .24, .30), c, W, 16, 11)
        limb(q, [(s * .20, -.56, .82), (s * .205, -.57, .50), (s * .205, -.56, .30), (s * .205, -.57, .07)], [.105, .072, .056, .064], c, 14)
        limb(q, [(s * .21, .60, .82), (s * .215, .63, .56), (s * .215, .71, .38), (s * .215, .67, .07)], [.125, .078, .056, .064], c, 14)
        limb(q, [(s * .11, -1.04, 1.42), (s * .23, -1.02, 1.42), (s * .33, -1.02, 1.36)], [.045, .062, .026], c, 12)
    spots = ((.30, -.50, 1.18, .27), (-.34, -.30, 1.04, .24), (.36, .12, .92, .22), (-.18, .34, 1.32, .30), (.28, .62, 1.16, .25), (-.32, .66, .92, .19), (.17, -1.10, 1.40, .13), (-.05, -.78, 1.42, .16), (-.36, .10, .74, .12))
    def patch(p):
        wob = .035 * math.sin(p.y * 15 + p.z * 7) + .03 * math.sin(p.z * 17 - p.x * 9)
        return max(r + wob - (p - Vector((x, y, z))).length for x, y, z, r in spots)
    muzzle = lambda p: min(-1.315 - p.y + .03 * math.cos(p.x * 14), 1.20 - p.z)
    hoof = lambda p: .085 - p.z
    udder = lambda p: .165 - (Vector((p.x, (p.y - .46) * .85, (p.z - .66) * 1.15))).length
    tint = lambda p: "charcoal" if hoof(p) > 0 else "lip1" if muzzle(p) > 0 or udder(p) > 0 else "black" if patch(p) > 0 else c
    tree = _skin(b, q, .020, 5200, light, c, (patch, muzzle, hoof, udder), tint, .06)
    on = lambda x, z: C["hit"](tree, x, z)[0]
    for s in (1, -1):
        _eye(b, on(s * .098, 1.375) + Vector((s * .006, .012, 0)), .026, s)
        b.ball(on(s * .055, 1.135) + Vector((0, .004, 0)), (.020, .012, .015), "lip3", W, 10, 7)
        b.tube([(s * .075, -1.06, 1.47), (s * .125, -1.07, 1.53), (s * .135, -1.09, 1.60)], [.030, .021, .006], "cream", W, 10, level=0)
        b.ball((s * .25, -1.055, 1.405), (.060, .012, .030), "lip1", W, 10, 7)
        for y in (.40, .53): b.tube([(s * .07, y, .60), (s * .075, y, .535)], [.020, .014], "lip1", W, 8, level=0)
    b.tube([on(x, z) + Vector((0, -.001, 0)) for x, z in ((-.075, 1.070), (-.035, 1.055), (.035, 1.055), (.075, 1.070))], .004, "lip3", W, 5, level=0)
    b.tube([(0, .82, 1.24), (0, .92, 1.14), (0, .94, .86), (0, .92, .62)], [.030, .020, .016, .014], c, W, 8, level=0); b.ball((0, .92, .56), (.038, .038, .085), "black", W, 10, 8)
    ring(b, .195, .014, "red", (0, -.88, 1.245), Matrix.Rotation(math.radians(62), 4, "X"), 24, 6)
    b.turned([(.012, .10), (.026, .085), (.034, .03), (.050, 0)], "brass", 12, (0, -1.00, 1.02))


def pig(b, light=False):
    """Nose at -Y, 1.25 m long, 0.75 m tall."""
    q, c = Prop(), "skin1"
    q.rings([_oval(*r) for r in ((-.42, .50, .08, .11), (-.34, .49, .19, .22), (-.15, .46, .25, .26), (.12, .45, .265, .27), (.34, .48, .235, .245), (.47, .50, .15, .16), (.52, .51, .05, .06))], c, W)
    q.ball((0, -.44, .52), (.175, .19, .175), c, W, 20, 13)
    limb(q, [(-.52, .49), (-.62, .455), (-.675, .445)], [.110, .078, .074], c, 16)
    for s in (1, -1):
        q.ball((s * .085, -.52, .435), (.070, .10, .065), c, W, 12, 9)
        q.ball((s * .13, -.24, .36), (.095, .12, .15), c, W, 14, 10); q.ball((s * .14, .32, .38), (.11, .15, .17), c, W, 14, 10)
        limb(q, [(s * .135, -.25, .30), (s * .14, -.25, .16), (s * .14, -.26, .045)], [.072, .052, .050], c, 13)
        limb(q, [(s * .145, .32, .30), (s * .15, .35, .17), (s * .15, .33, .045)], [.082, .054, .050], c, 13)
        q.rings([[(s * (x + w * math.cos(t)), y + d * math.sin(t), z) for t in [2 * math.pi * k / 14 for k in range(14)]][::-s] for x, y, z, w, d in ((.095, -.42, .645, .060, .028), (.110, -.435, .690, .058, .022), (.122, -.465, .730, .040, .018), (.128, -.505, .752, .014, .012))], c, W)
    hoof = lambda p: .055 - p.z
    snout = lambda p: -.690 - p.y
    mud = lambda p: .115 + .025 * math.sin(p.y * 21 + p.x * 13) + .02 * math.sin(p.y * 9) - p.z
    tint = lambda p: "charcoal" if hoof(p) > 0 else "lip1" if snout(p) > 0 else "soil" if mud(p) > 0 else c
    tree = _skin(b, q, .012, 4200, light, c, (hoof, snout, mud), tint, .035)
    on = lambda x, z: C["hit"](tree, x, z)[0]
    b.ball((0, -.738, .447), (.080, .020, .064), "lip1", W, 20, 9)
    for s in (1, -1):
        b.ball((s * .028, -.757, .450), (.012, .006, .019), "lip3", W, 10, 7)
        _eye(b, on(s * .088, .565) + Vector((s * .002, .007, 0)), .0185, s)
        b.tube([on(s * .035, .397) + Vector((0, -.001, 0)), on(s * .070, .400) + Vector((0, -.001, 0)), on(s * .098, .420) + Vector((0, -.001, 0))], .0032, "lip3", W, 5, level=0)
    n = 22
    b.tube([(.032 * math.sin(k * .62) * min(1, k / 5), .505 + .0052 * k, .545 + .032 * math.cos(k * .62) * min(1, k / 5)) for k in range(n)], [.017 - .0006 * k for k in range(n)], c, W, 8, level=0)


def sheep(b, light=False, fleece="white", face="charcoal"):
    """Nose at -Y, 1.15 m long, 0.95 m tall."""
    q, c = Prop(), fleece
    q.ball((0, .06, .60), (.255, .42, .245), c, W, 22, 14)
    for i in range(46):                         # curls of wool all over
        k = (i + .5) / 46; up, turn_ = 1 - 2 * k, i * 2.39996
        flat = (1 - up * up) ** .5
        q.ball((.235 * flat * math.cos(turn_), .06 + .40 * flat * math.sin(turn_), .605 + .215 * up), (.098, .105, .090), c, W, 12, 8)
    for x, y, z in ((0, -.36, .82), (.07, -.34, .79), (-.07, -.34, .79), (0, -.29, .84), (0, -.32, .70), (.09, -.30, .70), (-.09, -.30, .70)): q.ball((x, y, z), (.085, .085, .075), c, W, 12, 8)
    q.ball((0, .50, .62), (.055, .075, .085), c, W, 12, 8)
    _skin(b, q, .017, 5200, light, c, (), lambda p: c, .2)
    h = Prop()
    h.ball((0, -.43, .755), (.082, .100, .090), face, W, 18, 12); limb(h, [(-.46, .740), (-.545, .690), (-.590, .660)], [.076, .060, .052], face, 14)
    for s in (1, -1): limb(h, [(s * .06, -.41, .785), (s * .135, -.405, .775), (s * .185, -.405, .735)], [.026, .034, .014], face, 10)
    tree = _skin(b, h, .009, 1500, light, face, (), lambda p: face, .1)
    on = lambda x, z: C["hit"](tree, x, z)[0]
    for s in (1, -1):
        _eye(b, on(s * .050, .772) + Vector((s * .002, .008, 0)), .0165, s, "cream")
        b.ball(on(s * .020, .668) + Vector((0, .002, 0)), (.0085, .005, .006), "lip3", W, 8, 6)
        for y, by in ((-.17, 0), (.29, .02)):
            limb(b, [(s * .125, y, .45), (s * .125, y + by, .24), (s * .125, y, .05)], [.050, .034, .034], face, 11)
            b.ball((s * .125, y - .012, .028), (.042, .054, .030), "ink", W, 12, 7)


def windmill_tower(b, light=False):
    """A farm wind pump, 7.4 m to the axle. The wheel is a separate model, so it can turn."""
    top, foot, high = .24, 1.15, 7.2
    at = lambda sx, sy, z: Vector((sx * (foot + (top - foot) * z / high), sy * (foot + (top - foot) * z / high), z))
    corners = ((1, 1), (1, -1), (-1, -1), (-1, 1))
    for sx, sy in corners:
        b.tube([at(sx, sy, 0), at(sx, sy, high)], .045, "steel", W, 6 if light else 10, level=0)
        b.block((sx * foot, sy * foot, .06), (.34, .34, .16), "grey", .02)
    levels = (.35, 1.75, 3.05, 4.25, 5.35, 6.35, 7.15)
    for i, z in enumerate(levels):
        for k in range(4):
            p, r = corners[k], corners[(k + 1) % 4]
            b.tube([at(*p, z), at(*r, z)], .024, "steel", W, 5 if light else 7, level=0)
            if i + 1 < len(levels) and not (light and i % 2): b.tube([at(*p, z), at(*r, levels[i + 1])], .015, "grey", W, 5, level=0); b.tube([at(*r, z), at(*p, levels[i + 1])], .015, "grey", W, 5, level=0)
    for k in range(0 if light else 17): b.tube([(-.19, at(1, -1, .5 + k * .37).y - .03, .5 + k * .37), (.19, at(1, -1, .5 + k * .37).y - .03, .5 + k * .37)], .013, "wood_dark", W, 5, level=0)
    b.block((0, 0, 6.42), (1.25, 1.25, .07), "wood", .015)
    b.tube([(0, 0, .2), (0, 0, 7.2)], .022, "charcoal", W, 6, level=0)
    b.block((0, .02, 7.42), (.30, .62, .34), "red", .06)
    b.tube([(0, -.30, 7.42), (0, -.58, 7.42)], .045, "charcoal", W, 10, level=0)
    b.tube([(0, .30, 7.44), (0, 1.62, 7.50)], .030, "steel", W, 8, level=0)
    b.block((0, 2.05, 7.52), (.035, 1.15, .82), "red", .015); b.block((0, 2.05, 7.52), (.042, 1.02, .16), "cream", .006)
    b.block((0, 0, .32), (.42, .42, .56), "teal", .05); b.tube([(0, -.18, .46), (0, -.52, .46), (0, -.58, .34)], .045, "teal", W, 10, level=0)


def windmill_wheel(b, light=False):
    """Eighteen blades round an axle along Y. The middle is at the origin."""
    n = 18
    for i in range(n):
        a = 2 * math.pi * i / n; m = Matrix.Rotation(a, 4, "Y") @ Matrix.Rotation(math.radians(28), 4, "Z")
        def at(x, y, z, m=m): return m @ Vector((x, y, z))
        col = "red" if i % 6 == 0 else "cream" if i % 2 else "steel"
        b.rings([[at(x * w, y + .05 * (1 - x * x), z) for x, y in ((-1, 0), (-.5, 0), (0, 0), (.5, 0), (1, 0), (1, .016), (.5, .016), (0, .016), (-.5, .016), (-1, .016))] for z, w in ((.42, .055), (.80, .100), (1.20, .150), (1.34, .150))], col, W, level=0)
        if i % 3 == 0: b.tube([(0, .05, 0), (1.22 * math.sin(a), .05, 1.22 * math.cos(a))], .016, "charcoal", W, 5, level=0)
    ring(b, .62, .015, "charcoal", (0, .06, 0), Matrix.Rotation(math.pi / 2, 4, "X"), 18 if light else 36, 5)
    ring(b, 1.12, .015, "charcoal", (0, .06, 0), Matrix.Rotation(math.pi / 2, 4, "X"), 18 if light else 36, 5)
    b.ball((0, -.02, 0), (.13, .15, .13), "red", W, 16, 10)


def coop(b):
    """A chicken house on legs: 2.0 wide, 1.5 deep, 2.1 tall, with a ramp in front."""
    for sx in (1, -1):
        for sy in (1, -1): b.block((sx * .86, sy * .60, .30), (.11, .11, .60), "wood_dark", .015)
    b.block((0, 0, .62), (2.0, 1.5, .08), "wood_dark", .015)
    for i in range(10):
        x = -.90 + i * .20
        if abs(x) > .28: b.block((x, -.68, 1.12), (.19, .05, .94), "teal", .012)
        b.block((x, .68, 1.12), (.19, .05, .94), "teal", .012)
    b.block((0, -.68, 1.42), (.62, .05, .34), "teal", .012)
    b.block((0, -.60, .95), (.60, .04, .62), "ink", .005)
    for s in (1, -1):
        for i in range(7): b.block((s * .97, -.60 + i * .20, 1.12), (.05, .19, .94), "teal", .012)
        b.block((s * .97, -.68, 1.12), (.09, .09, .98), "cream", .015); b.block((s * .97, .68, 1.12), (.09, .09, .98), "cream", .015)
        b.shape([(-.72, 0), (.72, 0), (0, .46)], "teal", lambda x, y, s=s: (s * .985, -s * -x, 1.58 + y))
        b.block((s * .62, -.712, 1.18), (.40, .03, .36), "cream", .012); b.block((s * .62, -.730, 1.18), (.31, .02, .27), "ink", .004)
        for k in (-1, 0, 1): b.block((s * .62 + k * .09, -.743, 1.18), (.014, .014, .28), "steel", .003)
        b.block((s * .33, -.712, .98), (.05, .03, .70), "cream", .010)
        m = Matrix.Rotation(s * math.radians(-33), 4, "X")
        for i in range(5): b.block((0, s * (.88 - i * .185), 1.50 + i * .121), (2.36, .215, .045), "red" if i % 2 else "red_dark", .012, m)
    b.block((0, 0, 2.09), (2.40, .13, .07), "red_dark", .02)
    m = Matrix.Rotation(math.radians(31), 4, "X")
    b.block((0, -1.22, .32), (.44, 1.24, .04), "wood", .010, m)
    for i in range(6): b.block((0, -.78 - i * .175, .605 - i * .105), (.42, .035, .035), "wood_dark", .008, m)
    b.block((0, -1.03, 1.60), (.74, .03, .24), "cream", .010, Matrix.Rotation(math.radians(-12), 4, "X"))
    b.text("EGG HQ", .150, "red", front(-1.062, 0, 1.60), 1)
    b.ball((.02, -.62, .67), (.20, .09, .05), "straw", W, 12, 7)


def well(b):
    """A stone well with a little roof and a bucket, 2.5 m tall."""
    for row in range(5):
        n = 13
        for i in range(n):
            a = 2 * math.pi * (i + (row % 2) * .5) / n
            b.block((.74 * math.sin(a), -.74 * math.cos(a), .09 + row * .165), (.335, .24, .150), ("grey", "steel", "tan", "grey", "steel")[(i * 3 + row * 2) % 5], .035, Matrix.Rotation(a, 4, "Z"))
    ring(b, .75, .16, "steel", (0, 0, .90), None, 30, 8, .42)
    b.turned([(.62, .02), (.62, .60), (0, .60)], "teal", 26, (0, 0, 0))
    for s in (1, -1):
        b.block((s * .74, 0, 1.50), (.12, .14, 1.24), "wood_dark", .02)
        m = Matrix.Rotation(s * math.radians(-38), 4, "X")
        for i in range(4): b.block((0, s * (.66 - i * .19), 2.06 + i * .148), (1.92, .245, .045), "red" if i % 2 else "red_dark", .012, m)
        b.shape([(-.56, 0), (.56, 0), (0, .44)], "wood", lambda x, y, s=s: (s * .80, s * x, 2.08 + y))
    b.block((0, 0, 2.60), (1.96, .12, .07), "red_dark", .02)
    b.tube([(-.86, 0, 1.68), (1.00, 0, 1.68)], .060, "wood", W, 12, level=0); b.tube([(1.00, 0, 1.68), (1.02, 0, 1.46), (1.18, 0, 1.46)], .022, "charcoal", W, 8, level=0)
    for i in range(6): ring(b, .068, .013, "straw", (-.10 + i * .030, 0, 1.68), Matrix.Rotation(math.pi / 2, 4, "Y"), 14, 5)
    b.tube([(-.02, -.075, 1.66), (-.02, -.075, 1.36)], .012, "straw", W, 6, level=0)
    b.turned([(0, 0), (.105, 0), (.135, .23), (.120, .23), (.095, .03), (0, .03)], "wood", 18, (-.02, -.075, 1.02)); ring(b, .128, .010, "charcoal", (-.02, -.075, 1.18), None, 18, 5)
    b.tube([(-.145, -.075, 1.24), (-.10, -.075, 1.33), (-.02, -.075, 1.37), (.06, -.075, 1.33), (.105, -.075, 1.24)], .008, "charcoal", W, 6, level=0)


def trough(b):
    """A wooden feeding trough full of corn: 1.9 long, 0.6 tall."""
    for s in (1, -1):
        b.block((0, s * .24, .40), (1.86, .05, .36), "wood", .012, Matrix.Rotation(s * math.radians(-20), 4, "X"))
        b.block((s * .92, 0, .39), (.05, .56, .36), "wood_dark", .012)
        for y in (1, -1): b.block((s * .74, y * .20, .17), (.08, .08, .36), "wood_dark", .012)
    b.block((0, 0, .25), (1.80, .38, .05), "wood_dark", .01)
    b.ball((0, 0, .42), (.86, .21, .07), "straw", W, 22, 8)
    for i in range(7): b.ball((-.66 + i * .22, .07 * (-1) ** i, .475), (.11, .035, .035), "mustard" if i % 2 else "orange", W, 10, 7)


def _pony(b, x, y, z, turn_, coat, light):
    """A wooden pony for the carousel, jumping, 1.1 m long."""
    def part(points, radii, color, n): limb(q, points, radii, color, 5 if light else 8, 1 if light else 3)
    q, m = Prop(), Matrix.Translation((x, y, z)) @ Matrix.Rotation(turn_, 4, "Z")
    part( [(-.30, .03), (-.10, 0), (.14, .01), (.33, .05)], [.125, .145, .140, .120], coat, 14)
    part( [(-.30, .08), (-.43, .26), (-.48, .42)], [.115, .080, .068], coat, 12); part( [(-.45, .44), (-.58, .36), (-.68, .28)], [.072, .058, .046], coat, 12)
    for s in (1, -1):
        part( [(s * .075, -.30, -.04), (s * .08, -.48, -.14), (s * .08, -.40, -.33)], [.058, .040, .032], coat, 10)
        part( [(s * .080, .32, -.02), (s * .085, .42, -.18), (s * .085, .58, -.32)], [.066, .044, .032], coat, 10)
        part( [(s * .035, -.45, .48), (s * .045, -.45, .56)], [.024, .008], coat, 8)
        q.ball((s * .068, -.545, .405), (.012, .018, .018), "ink", W, 5, 4)
        for a, c in ((-.395, -.35), (.59, -.34)): q.ball((s * .083, a, c), (.036, .042, .030), "gold", W, 5 if light else 8, 4 if light else 5)
    for i in range(0, 7, 2 if light else 1): q.ball((0, -.36 + .035 * i, .50 - .062 * i), (.030, .062, .062), "gold", W, 6, 4)
    part( [(.42, .10), (.56, .08), (.60, -.10), (.68, -.22)], [.035, .052, .045, .010], "gold", 10)
    q.block((0, .01, .150), (.23, .32, .05), "red", .022); q.tube([(0, .17, .17), (0, .20, .24)], .035, "red", W, 10, level=0)
    b.raw([tuple(m @ Vector(v)) for v in q.verts], q.faces, list(q.colors), W)


def carousel(b, light=False):
    """7 m wide, 5.6 m tall. Turns round Z."""
    n = 16 if light else 40
    b.turned([(3.45, .10), (3.45, .34), (3.38, .38), (0, .38)], "wood", n); b.turned([(3.50, .12), (3.50, .20)], "gold", n)
    b.turned([(3.47, .22), (3.47, .32)], "red", n)
    b.turned([(.74, .38), (.74, .60), (.66, .66), (.66, 3.30), (.80, 3.44), (.80, 3.62)], "cream", 16)
    for i in range(8):
        a = math.pi / 4 * i; m = Matrix.Rotation(a, 4, "Z")
        b.block(m @ Vector((0, -.66, 1.95)), (.36, .06, 1.9), ("teal", "red")[i % 2], .02, m); b.ball(m @ Vector((0, -.70, 1.95)), (.12, .03, .20), GLOW, W, 12, 8)
    def roof(r0, z0, r1, z1, k, parts=16):
        a, c = 2 * math.pi * k / parts, 2 * math.pi * (k + 1) / parts; at = lambda r, t, z: (r * math.sin(t), -r * math.cos(t), z)
        return [[at(r, a + (c - a) * u, z) for u in (0, .5, 1)] for r, z in ((r0, z0), ((r0 + r1) / 2, z0 + (z1 - z0) * .40), (r1, z1))]
    for k in range(16):
        rows = roof(3.62, 3.74, .10, 5.20, k); vs = [v for row in rows for v in row]
        fs = [(i * 3 + j, i * 3 + j + 1, i * 3 + j + 4, i * 3 + j + 3) for i in range(2) for j in range(2)]
        b.raw(vs, fs, [("red", "cream")[k % 2]] * len(fs), W)
        a = 2 * math.pi * (k + .5) / 16; m = Matrix.Rotation(a, 4, "Z")
        b.block(m @ Vector((0, -3.58, 3.58)), (1.44, .07, .36), ("cream", "red")[k % 2], .03, m); b.ball(m @ Vector((0, -3.64, 3.58)), (.075, .045, .075), GLOW, W, 10, 7)
        if not light: b.ball(m @ Vector((0, -3.56, 3.38)), (.26, .035, .12), "gold", W, 12, 7)
    b.turned([(3.55, 3.40), (0, 3.44)][::-1], "teal", n)
    b.ball((0, 0, 5.30), (.20, .20, .20), "gold", W, 16, 10); b.tube([(0, 0, 5.4), (0, 0, 6.0)], .025, "gold", W, 6, level=0); b.block((.24, 0, 5.86), (.44, .02, .24), "red", .008)
    for i in range(10):
        a = 2 * math.pi * i / 10; r = 2.72 if i % 2 else 1.85; x, y = r * math.sin(a), -r * math.cos(a); z = 1.18 + .22 * math.sin(i * 2.3)
        b.tube([(x, y, .38), (x, y, 3.42)], .026, "gold", W, 6 if light else 10, level=0)
        _pony(b, x, y, z, a + math.pi / 2, ("white", "hair_brown", "cream", "grey", "tan")[i % 5], light)


def helter_skelter(b, light=False):
    """A slide winding down a striped tower: 7.6 m tall. The slide ends in front."""
    n = 16 if light else 32
    for i in range(10):
        r0, r1 = 1.30 - .045 * i, 1.30 - .045 * (i + 1); b.turned([(r0, i * .55), (r1, (i + 1) * .55)], ("red", "cream")[i % 2], n)
    b.turned([(.85, 5.50), (1.30, 5.55), (1.30, 5.66), (0, 5.66)], "wood_dark", n)
    for i in range(12):
        a = 2 * math.pi * i / 12; b.tube([(1.24 * math.sin(a), -1.24 * math.cos(a), 5.66), (1.24 * math.sin(a), -1.24 * math.cos(a), 6.28 if i % 3 else 6.75)], .030, "cream", W, 7, level=0)
    ring(b, 1.24, .032, "gold", (0, 0, 6.26), None, n, 6)
    b.turned([(1.48, 6.72), (1.05, 6.98), (.40, 7.45), (.03, 7.95)], "red", n); b.turned([(0, 6.71), (1.48, 6.71)], "teal", n); b.ball((0, 0, 7.98), (.12, .12, .12), "gold", W, 12, 8)
    steps, spin = 40 if light else 84, 2 * math.pi * 2.25
    def cut(k):
        t = k / steps; a = spin * (1 - t); z = 5.62 * (1 - t) ** 1.02 + .28; base = 1.30 - .082 * z
        return [(r * math.sin(a), -r * math.cos(a), z + up) for r, up in ((base - .06, .26), (base + .02, .02), (base + .40, -.03), (base + .78, .02), (base + .84, .26), (base + .90, .26), (base + .86, -.05), (base + .40, -.11), (base - .06, -.05))]
    b.rings([cut(k) for k in range(steps + 1)], "mustard", W, level=0)
    for k in range(0, steps + 1, 7 if light else 6):
        p = cut(k)[6]
        if p[2] > .5: b.tube([(p[0] * .97, p[1] * .97, 0), (p[0] * .97, p[1] * .97, p[2])], .028, "teal", W, 6, level=0)
        b.ball(cut(k)[5], (.055, .055, .055), GLOW, W, 8, 6)
    b.block((.95, -1.62, .10), (1.6, 1.3, .16), "teal", .05)


for _n, _f in (("carousel", carousel), ("helter_skelter", helter_skelter)): PROPS[_n] = (_f, (1, 1))
for _n, _f in (("cow", cow), ("pig", pig), ("sheep", sheep), ("windmill_tower", windmill_tower), ("windmill_wheel", windmill_wheel)): PROPS[_n] = (_f, (1, 1))
PROPS["sheep_black"] = (lambda b, light=False: sheep(b, light, "black", "ink"), (1, 1))
for _n, _f in (("coop", coop), ("well", well), ("trough", trough)): PROPS[_n] = (_f, ())


# ------------------------------------------------------------------ the petrol station's car wash and forecourt
def wash_brush(b, light=False):
    """One tall spinning brush, 2.5 m. Turns round its own middle."""
    n, rows = 48, 12
    lobes = lambda a, j: .42 + .10 * abs(math.sin(4 * a + j * .55)) ** .7
    b.rings([[(lobes(2 * math.pi * i / n, j) * k * math.cos(2 * math.pi * i / n), lobes(2 * math.pi * i / n, j) * k * math.sin(2 * math.pi * i / n), .16 + 2.2 * j / rows) for i in range(n)] for j, k in [(0, .30)] + [(j, 1) for j in range(rows + 1)] + [(rows, .30)]],
            lambda i, k: ("red", "red", "teal", "teal", "cream", "cream")[k // 2 % 6], W, level=0)
    b.tube([(0, 0, 0), (0, 0, 2.62)], .07, "steel", W, 12, level=0); b.turned([(.17, 0), (.17, .07), (.09, .10)], "charcoal", 18)


def wash_sign(b):
    b.block((0, 0, .42), (3.5, .20, .84), "teal", .05); b.block((0, -.105, .42), (3.32, .02, .68), "cream", .02)
    b.text("CAR WASH", .40, "red", front(-.1185, .16, .42), 2)
    for x, z, r in ((-1.42, .40, .13), (-1.24, .58, .075), (-1.50, .62, .055), (-1.26, .26, .05)): b.ball((x, -.125, z), (r, .05, r), "shirt_blue", W, 18, 10); b.ball((x - r * .35, -.125 - .045, z + r * .35), (r * .2, .012, r * .2), "white", W, 8, 6)


def planter(b):
    """A low brick edge with soil, for a bush. 2.9 x 2.0 m."""
    b.block((0, 0, .09), (2.62, 1.72, .14), "soil", .02)
    for s in (1, -1):
        b.block((0, s * .93, .12), (2.9, .14, .24), "maroon", .02); b.block((s * 1.38, 0, .12), (.14, 1.72, .24), "maroon", .02)
        b.block((0, s * .93, .25), (2.96, .19, .05), "wall", .015); b.block((s * 1.38, 0, .25), (.19, 1.72, .05), "wall", .015)


def air_pump(b):
    b.block((0, 0, .06), (.60, .50, .12), "wall", .02); b.block((0, 0, .72), (.42, .34, 1.22), "red", .05); b.block((0, 0, 1.36), (.46, .38, .10), "cream", .03)
    b.turned([(.15, 0), (.16, .02), (.14, .03), (.001, .031)], "white", 26, (0, -.168, 1.08), Matrix.Rotation(math.radians(90), 4, "X"))
    b.tube([(0, -.202, 1.08), (.07, -.202, 1.16)], .009, "red", W, 6, level=0); b.ball((0, -.202, 1.08), .016, "ink", W, 8, 6)
    b.text("AIR", .13, "cream", front(-.172, 0, .80), 1)
    for k in range(4): b.tube([(.235 + .012 * (k % 2), .15 * math.cos(2 * math.pi * i / 22), .62 + (.15 + .02 * k) * math.sin(2 * math.pi * i / 22)) for i in range(23)], .017, "ink", W, 7, level=0)
    b.tube([(.24, -.13, .52), (.30, -.24, .26), (.24, -.36, .06), (.05, -.46, .03), (-.12, -.42, .03)], .017, "ink", W, 7, level=1); b.tube([(-.12, -.42, .03), (-.20, -.40, .035)], .022, "brass", W, 8, level=0)


PROPS["wash_brush"] = (wash_brush, (1, 1))
for _n, _f in (("wash_sign", wash_sign), ("planter", planter), ("air_pump", air_pump)): PROPS[_n] = (_f, ())
