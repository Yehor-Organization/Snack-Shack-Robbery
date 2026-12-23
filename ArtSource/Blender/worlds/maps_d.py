"""Splash Lagoon, Lucky Strike Lanes, Tick Tock Toys, Pixel Palace and the Big League Stadium.
Loaded by props.py, which provides all the helpers. Metres; the front faces -Y."""

FRONT = Matrix.Rotation(math.radians(90), 4, "X")      # turned shapes point towards -Y


def RZ(a): return Matrix.Rotation(a, 4, "Z")
def RX(a): return Matrix.Rotation(a, 4, "X")
def RY(a): return Matrix.Rotation(a, 4, "Y")


def disc(b, x, y, z, r, h, color, n=24, rot=None):
    """A flat round button or lid."""
    b.turned([(r, 0), (r, h * .6), (r * .88, h)], color, n, (x, y, z), rot)


# ================================================================ Splash Lagoon
def pool_slide(b, light=False):
    """A twisting flume with its ladder tower. The slide ends at -Y. 7.4 x 5.8 m, 6 m tall."""
    ox, path = -1.15, []
    for i in range(4 if light else 7): path.append((3.3 - 3.3 * i / (3 if light else 6), 1.9, 4.35 - .10 * i / (3 if light else 6)))
    n = 26 if light else 54
    for i in range(1, n + 1):
        t = i / n; a = math.radians(90 + 450 * t); path.append((1.9 * math.cos(a), 1.9 * math.sin(a), 4.25 - 3.35 * t))
    path += [(-1.9, -.8, .66), (-1.9, -1.7, .50), (-1.9, -2.7, .44), (-1.9, -3.1, .44)]
    pts = [Vector((x + ox, y, z)) for x, y, z in path]
    k = 6 if light else 11
    rs = []
    for i, p in enumerate(pts):
        d = pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]; s = Vector((d.y, -d.x, 0)).normalized(); u = Vector((0, 0, 1))
        lean = [math.radians(186 + 168 * j / (k - 1)) for j in range(k)]
        rs.append([p + s * (.60 * math.cos(a)) + u * (.60 * math.sin(a) + .2) for a in lean] + [p + s * (.53 * math.cos(a)) + u * (.53 * math.sin(a) + .2) for a in lean[::-1]])
    b.rings(rs, lambda r, j: "mustard" if k <= j < 2 * k - 1 else "orange", W, level=0)
    if not light:
        for q in (0, k - 1): b.tube([tuple(r[q]) for r in rs], .042, "red", W, 7, level=0)
    # Mast with arms that carry the bends
    b.tube([(ox, 0, 0), (ox, 0, 5.0)], .13, "white", W, 12, level=0); b.ball((ox, 0, 5.05), .20, "red", W, 14, 9); b.turned([(.42, 0), (.40, .08), (.16, .14)], "charcoal", 20, (ox, 0, 0))
    for t in (.12, .32, .52, .72, .90):
        a = math.radians(90 + 450 * t); z = 4.25 - 3.35 * t - .42; b.tube([(ox, 0, z - .45), (ox + 1.45 * math.cos(a), 1.45 * math.sin(a), z - .02), (ox + 2.0 * math.cos(a), 2.0 * math.sin(a), z)], .055, "white", W, 8, level=0)
    # Tower
    cx, cy = 4.0 + ox, 1.9
    for sx in (1, -1):
        for sy in (1, -1): b.tube([(cx + sx * .72, cy + sy * .72, 0), (cx + sx * .72, cy + sy * .72, 5.35)], .065, "white", W, 9, level=0); b.block((cx + sx * .72, cy + sy * .72, .05), (.30, .30, .10), "charcoal", .02)
    b.block((cx, cy, 3.90), (1.70, 1.70, .14), "wood", .03)
    for z in (4.35, 4.75):
        for s in (1, -1): b.tube([(cx - .72, cy + s * .72, z), (cx + .72, cy + s * .72, z)], .030, "red", W, 7, level=0)
    for z in (1.3, 2.6):
        for s in (1, -1): b.tube([(cx - .72, cy + s * .72, z - .6), (cx + .72, cy + s * .72, z + .6)], .030, "steel", W, 6, level=0); b.tube([(cx + .72, cy + s * .72, z - .6), (cx - .72, cy + s * .72, z + .6)], .030, "steel", W, 6, level=0)
    for s in (1, -1): b.tube([(cx + 1.30, cy + s * .30, 0), (cx + .84, cy + s * .30, 3.95), (cx + .80, cy + s * .30, 4.85)], .035, "steel", W, 8, level=0)
    for i in range(12): z = .30 + i * .31; x = cx + 1.30 - .46 * z / 3.95; b.block((x, cy, z), (.13, .60, .035), "red", .010)
    m = 8 if light else 16
    b.rings([[(cx + r * math.cos(2 * math.pi * (i + .5) / m), cy + r * math.sin(2 * math.pi * (i + .5) / m), z) for i in range(m)] for r, z in ((1.10, 5.30), (1.30, 5.26), (1.26, 5.36), (.62, 5.82), (.04, 6.02))], lambda i, j: "red" if (j // 2) % 2 else "cream", W, level=0); b.ball((cx, cy, 6.06), .10, "mustard", W, 10, 7)
    b.block((cx, cy - .86, 4.55), (1.30, .05, .34), "teal", .015); b.text("WHEEE!", .26, "cream", front(cy - .887, cx, 4.55), 1)


def pool_duck(b):
    """Giant inflatable duck, 3 m, beak at -Y. It floats with its belly on z = 0."""
    n = 30
    prof = [(1.52, .34, .20, .98), (1.38, .60, .40, .90), (1.05, .86, .56, .74), (.55, 1.02, .66, .66), (0, 1.06, .68, .64), (-.50, .98, .66, .66), (-.92, .74, .58, .70), (-1.16, .42, .38, .74), (-1.24, .16, .16, .76)]
    b.rings([[(w * math.cos(2 * math.pi * i / n), y, max(.02, z + h * math.sin(2 * math.pi * i / n))) for i in range(n)] for y, w, h, z in prof], "mustard", W, level=0)
    b.tube([(0, 1.30, 1.02), (0, 1.52, 1.22), (0, 1.62, 1.46)], [.30, .22, .06], "mustard", W, 14, level=0)
    b.tube([(0, -.62, 1.0), (0, -.80, 1.36), (0, -.86, 1.72)], [.52, .42, .40], "mustard", W, 22, level=0); b.ball((0, -.90, 1.98), (.56, .58, .54), "mustard", W, 26, 17)
    for s in (1, -1):
        b.ball((s * .24, -1.33, 2.12), (.10, .08, .13), "white", W, 14, 9); b.ball((s * .245, -1.392, 2.11), (.055, .035, .080), "ink", W, 12, 8); b.ball((s * .262, -1.424, 2.145), .016, "white", W, 7, 5)
        b.ball((s * .97, .28, .80), (.17, .66, .36), "gold", W, 18, 12, RX(math.radians(12))); b.tube([(s * 1.03, .92, 1.00), (s * .92, 1.18, 1.16)], [.16, .04], "gold", W, 10, level=0)
        b.tube([(s * .43, -.36, 1.22), (s * .47, -.42, 1.44), (s * .47, -.24, 1.50), (s * .47, -.06, 1.44), (s * .45, -.02, 1.26)], .034, "red", W, 8, level=0)
    b.ball((0, -1.55, 1.90), (.27, .30, .070), "orange", W, 20, 9, RX(math.radians(-8))); b.ball((0, -1.50, 1.80), (.21, .24, .050), "red_dark", W, 18, 8, RX(math.radians(8)))
    ring(b, .50, .075, "red", (0, -.70, 1.33), RX(math.radians(16)), 28, 10, .8)      # collar
    b.ball((0, .42, 1.27), (.52, .60, .10), "gold", W, 24, 8); b.block((0, .98, 1.50), (.80, .20, .52), "orange", .09, RX(math.radians(-12)))
    disc(b, .46, .92, 1.10, .055, .05, "white", 14, RY(math.radians(25)))
    # A tuft and a captain's cap
    b.turned([(.30, 0), (.33, .02), (.33, .10), (.31, .11)], "navy", 26, (0, -.92, 2.42), RX(math.radians(-6))); b.turned([(.31, .10), (.43, .18), (.40, .25), (.10, .29), (.01, .29)], "white", 26, (0, -.92, 2.42), RX(math.radians(-6)))
    b.ball((0, -1.25, 2.455), (.22, .13, .025), "ink", W, 16, 6); b.shape(burst(.055, 5, .45), "gold", front(-1.262, 0, 2.505))
    b.block((0, 1.63, .96), (.66, .03, .22), "white", .01, RX(math.radians(0))); b.text("QUACK 1", .15, "red_dark", back(1.647, 0, .96), 1); b.block((0, 1.55, .96), (.10, .14, .06), "gold", .02)


def pool_cabin(b, color="red"):
    """A striped changing cabin, 1.3 x 1.3 m, 2.7 m tall."""
    b.block((0, 0, .05), (1.34, 1.34, .10), "wood_dark", .02)
    for i in range(8):
        o, c = -.5425 + i * .155, color if i % 2 else "cream"
        for s in (1, -1): b.plain((s * .60, o, 1.12), (.05, .152, 2.04), c)
        b.plain((o, .60, 1.12), (.152, .05, 2.04), c)
        if abs(o) > .40: b.plain((o, -.60, 1.12), (.152, .05, 2.04), c)
    b.plain((0, -.60, 2.06), (.78, .05, .16), "cream")
    for sx in (1, -1):
        for sy in (1, -1): b.block((sx * .62, sy * .62, 1.12), (.09, .09, 2.08), "white", .015)
    b.plain((0, -.50, .14), (.90, .10, .06), "wood"); b.plain((0, -.30, 1.0), (.78, .02, 1.8), "ink")
    b.block((0, -.605, 1.13), (.76, .04, 1.52), "white", .012)                    # the door ends above the floor
    for i in range(6): b.plain((0, -.628, .56 + i * .14), (.60, .012, .07), "wall")
    b.shape(circle(.085, 16), "ink", front(-.627, 0, 1.62)); b.shape(circle(.060, 16), color, front(-.629, 0, 1.62)); b.ball((.30, -.645, 1.10), .028, "gold", W, 10, 7)
    for s in (1, -1):      # somebody's flip-flops
        b.block((s * .10, -.70, .115), (.10, .23, .025), "teal", .010, RZ(s * .12)); b.tube([(s * .10 - .04, -.70, .125), (s * .10, -.735, .160), (s * .10 + .04, -.70, .125)], .008, "red", W, 5, level=0)
        b.block((s * .37, 0, 2.42), (.92, 1.56, .06), "teal", .015, RY(s * math.radians(38)))
        b.shape([(-.62, 2.14), (.62, 2.14), (0, 2.62)], "cream", front(-.612) if s > 0 else back(.612))
    b.block((0, 0, 2.70), (.10, 1.58, .08), "white", .02); b.block((.52, -.66, 1.66), (.03, .05, .03), "steel", .008)
    b.sheet([[((.40 + x, -.69 - .012 * math.sin(x * 40 + z * 5), z), (0, -1, 0)) for x in (0, .06, .12, .18, .24)] for z in (1.02, 1.3, 1.64)], "orange", .002); b.sheet([[((.40 + x, -.678 - .012 * math.sin(x * 40 + z * 5), z), (0, 1, 0)) for x in (0, .06, .12, .18, .24)] for z in (1.02, 1.3, 1.64)], "orange", .002)


def pool_mushroom(b, light=False):
    """A mushroom that rains. 3 m wide, 2.9 m tall."""
    n = 20 if light else 40
    b.turned([(.42, 0), (.40, .06), (.24, .40), (.20, 1.3), (.26, 2.0), (.34, 2.12)], "cream", 24)
    b.turned([(.30, 2.02), (1.30, 1.98), (1.46, 2.02), (1.48, 2.12), (1.36, 2.40), (1.05, 2.66), (.60, 2.84), (.02, 2.90)], "red", n)
    for i in range(9):
        a, r = i * 2.4, (.0, .55, .75, .95, 1.10, .62, 1.18, 1.0, 1.22)[i]; z = 2.90 - .52 * (r / 1.36) ** 2.6
        slope = math.atan(.52 * 2.6 / 1.36 * (r / 1.36) ** 1.6); m = RZ(a) @ RY(slope); s = .15 + .05 * (i % 3)
        b.turned([(s, -.03), (s, .012), (s * .8, .028), (.004, .034)], "white", 16, (r * math.cos(a), r * math.sin(a), z), m)
    for i in range(12 if light else 26):
        a = 2 * math.pi * i / (12 if light else 26); r = 1.44; b.tube([(r * math.cos(a), r * math.sin(a), 2.04), (r * 1.05 * math.cos(a), r * 1.05 * math.sin(a), 1.2), (r * 1.06 * math.cos(a), r * 1.06 * math.sin(a), .03)], [.012, .018, .026], "glass", W, 5, level=0)
    ring(b, 1.53, .045, "white", (0, 0, .04), None, n, 6, .7)


def pool_filter(b):
    """Pump and filter tank for the pump room: 2.6 x 1.3 m, 2.2 m tall."""
    b.block((0, 0, .05), (2.60, 1.30, .10), "charcoal", .02)
    b.turned([(.42, .30), (.58, .42), (.62, .60), (.62, 1.42), (.56, 1.66), (.36, 1.82), (.14, 1.88), (.14, 2.0), (.18, 2.0), (.18, 2.06), (.02, 2.07)], "iris_blue", 34, (-.60, .02, 0))
    for z in (.66, 1.36): ring(b, .62, .022, "steel", (-.60, .02, z), None, 34, 6)
    for i in range(4): a = .785 + i * 1.571; b.block((-.60 + .44 * math.cos(a), .02 + .44 * math.sin(a), .24), (.10, .10, .34), "charcoal", .02)
    b.shape(circle(.19, 24), "white", front(-.606, -.60, 1.02)); b.shape(circle(.16, 24), "cream", front(-.608, -.60, 1.02)); b.block((-.575, -.612, 1.05), (.014, .006, .13), "red", .002, RY(.7)); ring(b, .19, .018, "steel", (-.60, -.602, 1.02), FRONT, 24, 6)
    b.turned([(.24, -.36), (.27, -.32), (.27, .22), (.22, .28), (.10, .30)], "red", 24, (.72, .10, .46), AX); b.turned([(.30, .28), (.32, .32), (.32, .46), (.26, .52)], "steel", 26, (.72, .10, .46), AX)
    for i in range(6): b.turned([(.285, -.012), (.285, .012)], "red_dark", 24, (.50 + i * .075, .10, .46), AX)
    for x in (.50, .90): b.block((x, .10, .17), (.10, .44, .20), "charcoal", .02)
    b.tube([(1.14, .10, .74), (1.14, .10, 1.62), (1.06, .10, 1.72), (-.30, .10, 1.72)], .075, "teal", W, 12, level=0); b.tube([(1.12, -.18, .46), (1.12, -.50, .46), (.95, -.56, .46), (-.36, -.56, .46), (-.50, -.48, .46)], .065, "teal", W, 12, level=0)
    ring(b, .13, .018, "mustard", (.55, -.66, .62), None, 20, 6); b.tube([(.55, -.56, .46), (.55, -.66, .62)], .016, "steel", W, 7, level=0); [b.tube([(.55 - .12 * math.cos(a), -.66 - .12 * math.sin(a), .62), (.55 + .12 * math.cos(a), -.66 + .12 * math.sin(a), .62)], .010, "mustard", W, 5, level=0) for a in (0, 1.047, 2.094)]
    b.block((.55, .52, 1.10), (.60, .16, .70), "cream", .03); b.shape([(-.20, -.10), (.20, -.10), (.20, .12), (-.20, .12)], "leaf_dark", front(.439, .55, 1.26)); [b.ball((.40 + i * .15, .435, .95), .028, c, W, 10, 7) for i, c in enumerate(("red", "mustard", "leaf"))]; b.block((.55, .56, .45), (.08, .08, .70), "charcoal", .01)
    b.text("GLUG", .15, "mustard", front(.437, .55, 1.265), 1)


# ================================================================ Lucky Strike Lanes
PIN = ((.026, 0), (.030, .010), (.049, .10), (.0605, .19), (.053, .27), (.030, .355), (.0255, .40), (.0345, .455), (.0375, .490), (.030, .520), (.012, .535))


def pin(b, at, n=14, s=1.0, rot=None, short=False):
    prof = PIN[::2] if short else PIN
    at = Vector(at); m = rot or Matrix()
    b.turned([(r * s, z * s) for r, z in prof], lambda i, j: "white", n, at, m)
    for z in ((.345,) if short else (.345, .395)): b.turned([(.0335 * s, (z - .010) * s), (.0335 * s, (z + .010) * s)] if z < .36 else [(.0300 * s, (z - .010) * s), (.0300 * s, (z + .010) * s)], "red", n, at, m)


def bowl_lane(b, light=False):
    """One lane, 1.7 m wide and 12 m long. People bowl from -Y; the boards are 0.12 m above the floor."""
    b.plain((0, 0, .03), (1.70, 12.0, .06), "charcoal")
    for i in range(7): b.plain((-.45 + i * .15, 0, .09), (.149, 11.98, .06), ("wood", "tan", "card", "tan", "wood", "card", "tan")[i])
    for s in (1, -1):
        b.block((s * .79, 0, .10), (.11, 12.0, .16), "maroon" if s > 0 else "teal", .03)
        b.rings([[(s * .63 + .10 * math.cos(a), y, .115 - .075 * math.sin(a) * k) for k, seq in ((1, (0, .8, 1.57, 2.34, 3.14)), (1.12, (3.14, 2.34, 1.57, .8, 0))) for a in seq] for y in (-5.98, 5.98)], "ink", W, level=0)
    b.plain((0, -5.40, .1215), (1.05, .05, .004), "ink")
    if light: return
    for i in range(7):
        x = -.45 + i * .15; y = -2.6 + abs(i - 3) * -.28; b.shape([(x - .035, y - .13), (x + .035, y - .13), (x, y + .13)], "red_dark", top(.1212))
    for x in (-.30, -.15, 0, .15, .30): b.shape(circle(.018, 10, x, -4.5), "ink", top(.1212)); b.shape(circle(.018, 10, x, -5.75), "ink", top(.1212))


def bowl_pins(b, light=False):
    """Ten pins, ready to fall. Their middle is the origin."""
    for r in range(4):
        for i in range(r + 1): pin(b, ((i - r / 2) * .275, -.36 + r * .24, 0), 7 if light else 14, 1, None, light)


def bowl_pin_big(b, light=False):
    """One pin, 3.75 m tall, for roofs, roadsides and trophy halls."""
    s = 7.0; prof = [(r * s, z * s) for r, z in PIN]
    fine = []
    for i in range(len(prof) - 1):
        a, c, d, e = (prof[max(0, min(len(prof) - 1, i + o))] for o in (-1, 0, 1, 2))
        for q in range(1 if light else 3): t = q / (1 if light else 3); fine.append(tuple(.5 * (2 * c[k] + (d[k] - a[k]) * t + (2 * a[k] - 5 * c[k] + 4 * d[k] - e[k]) * t * t + (3 * c[k] - a[k] - 3 * d[k] + e[k]) * t ** 3) for k in (0, 1)))
    b.turned(fine + [prof[-1]], "white", 16 if light else 36)
    for z, r in ((.345, .0325), (.395, .0262)): b.turned([(r * s, (z - .012) * s), (r * s + .020, (z - .010) * s), (r * s + .020, (z + .010) * s), (r * s, (z + .012) * s)], "red", 16 if light else 36)


def bowl_return(b):
    """Ball return, 2.4 m along Y, balls on top."""
    b.block((0, .75, .42), (.62, .86, .84), "red", .14); b.block((0, .30, .60), (.44, .05, .36), "ink", .015); b.block((0, .75, .86), (.40, .60, .05), "mustard", .02); b.text("LUCKY", .16, "cream", side(.3115, 1, .75, .52), 1); b.text("LUCKY", .16, "cream", side(-.3115, -1, .75, .52), 1)
    b.block((0, -.42, .52), (.60, 1.56, .10), "charcoal", .03); b.block((0, -.42, .575), (.44, 1.40, .03), "ink", .010); b.turned([(.26, 0), (.26, .04), (.10, .08), (.09, .48)], "steel", 22, (0, -.55, 0))
    for s in (1, -1): b.tube([(s * .30, .32, .62), (s * .30, -1.10, .62), (s * .22, -1.20, .62)], .028, "steel", W, 8, level=0)
    b.tube([(-.24, -1.20, .62), (.24, -1.20, .62)], .028, "steel", W, 8, level=0)
    for i, c in enumerate(("teal", "red_dark", "orange", "navy", "leaf", "maroon", "mustard")):
        x, y = (-.115, .115)[i % 2], -1.02 + i * .185; b.ball((x, y, .690), .108, c, W, 20, 13)
        for q in ((-.020, 0), (.020, 0), (0, -.040)): p = Vector((x, y, .690)) + RX(.5) @ Vector((q[0], q[1], .1045)); b.turned([(.0115, 0), (.0115, .004)], "ink", 8, p, RX(.5))


def bowl_pinsetter(b):
    """The machine behind the lanes: 1.6 m wide, 1.5 m deep, 2.3 m tall."""
    for sx in (1, -1):
        b.block((sx * .76, 0, 1.0), (.07, 1.40, 2.0), "teal", .02)
        for y in (-.60, .60): b.block((sx * .70, y, 1.05), (.10, .10, 2.1), "charcoal", .02)
    b.block((0, .10, .25), (1.40, 1.10, .30), "charcoal", .04); b.block((0, .06, .42), (1.20, 1.00, .05), "ink", .015)
    ring(b, .64, .07, "steel", (0, .34, 1.30), FRONT, 34, 9); ring(b, .52, .03, "charcoal", (0, .34, 1.30), FRONT, 30, 7)
    for i in range(7): a = i * .897 + .3; pin(b, (.52 * math.cos(a), .20, 1.30 + .52 * math.sin(a)), 9, .80, RY(math.pi / 2 - a) @ Matrix.Translation(Vector((0, 0, -.30))), True)
    b.turned([(.12, -.10), (.12, .10)], "mustard", 18, (0, .34, 1.30), AY); [b.tube([(0, .34, 1.30), (.62 * math.cos(a), .34, 1.30 + .62 * math.sin(a))], .022, "steel", W, 7, level=0) for a in (0.3, 2.39, 4.49)]
    b.block((0, -.42, 1.02), (1.30, .50, .10), "red", .03)                       # the rack that puts pins down
    for r in range(3):
        for i in range(r + 2): pin(b, ((i - (r + 1) / 2) * .30, -.56 + r * .14, .56), 8, .80, None, True)
    b.block((-.30, .30, 2.16), (.62, .50, .32), "red", .06); b.turned([(.16, -.24), (.18, -.20), (.18, .20), (.16, .24)], "steel", 20, (.34, .30, 2.16), AX); b.turned([(.13, -.03), (.13, .03)], "ink", 18, (.62, .30, 2.16), AX)
    b.tube([(.62, .17, 2.16), (.62, .16, 1.30), (.62, .30, 1.16), (.62, .44, 1.30), (.62, .43, 2.16)], .022, "ink", W, 7, level=0); b.turned([(.12, -.03), (.12, .03)], "steel", 18, (.62, .30, 1.30), AX)
    b.block((-.803, .1, 1.2), (.02, .60, .34), "mustard", .008); b.text("MIND YOUR", .10, "ink", side(-.8155, -1, .1, 1.27), 1); b.text("FINGERS", .12, "ink", side(-.8155, -1, .1, 1.13), 1)
    b.block((0, -.685, 1.80), (1.44, .03, .36), "mustard", .01); [b.shape([(x, -.17), (x + .12, -.17), (x + .24, .17), (x + .12, .17)], "ink", front(-.7015, 0, 1.80)) for x in (-.70, -.46, -.22, .02, .26, .46)]


def bowl_shoes(b):
    """Pigeonholes full of rented shoes, 2.4 m wide, 2.2 m tall."""
    b.block((0, .17, 1.05), (2.40, .04, 2.10), "wood_dark", .01); b.block((0, 0, .05), (2.40, .38, .10), "charcoal", .02)
    for i in range(6): b.block((-1.18 + i * .472, 0, 1.05), (.04, .38, 2.0), "wood", .010)
    for j in range(6): b.block((0, 0, .11 + j * .36), (2.40, .38, .035), "wood", .010)
    for i in range(5):
        for j in range(5):
            if (i * 3 + j * 7) % 11 == 5: continue
            c, e = (("red", "teal"), ("mustard", "navy"), ("cream", "red"), ("teal", "cream"), ("maroon", "mustard"))[(i * 2 + j) % 5]
            for s in (1, -1):
                x, z = -.944 + i * .472 + s * .082, .128 + j * .36; b.plain((x, -.03, z + .012), (.110, .27, .024), "ink"); b.ball((x, -.095, z + .055), (.054, .080, .046), c, W, 9, 5); b.ball((x, .035, z + .075), (.050, .068, .062), e, W, 8, 5)
    b.block((0, -.02, 2.17), (2.44, .42, .16), "red", .03); b.text("RENT-A-SHOE", .15, "cream", front(-.232, 0, 2.17), 1)


def bowl_car(b):
    """The Pinmobile: a bowling pin on wheels, 4.2 m, head at -Y."""
    n, z0 = 32, .86
    prof = [(2.02, .36), (1.96, .44), (1.55, .62), (1.05, .73), (.50, .76), (-.05, .70), (-.55, .55), (-.92, .40), (-1.20, .345), (-1.48, .40), (-1.75, .47), (-1.98, .455), (-2.12, .32), (-2.18, .12)]
    b.rings([[(r * math.cos(2 * math.pi * i / n), y, z0 + r * .92 * math.sin(2 * math.pi * i / n)) for i in range(n)] for y, r in prof], "white", W, level=0)
    for y, r in ((-.98, .392), (-1.20, .358)): b.rings([[(q * math.cos(2 * math.pi * i / n), y + d, z0 + q * .92 * math.sin(2 * math.pi * i / n)) for i in range(n)] for d, q in ((-.055, r + (.012 if y < -1.1 else .002)), (0, r + .020), (.055, r + (.016 if y < -1.1 else .042)))], "red", W, level=0)
    for s in (1, -1):
        for y, r, w in ((-1.18, .31, .20), (1.20, .40, .28)):
            wheel(b, s * .86, y, r, w, "mustard", n=24); b.tube([(s * .30, y, z0 - .36), (s * .80, y, r)], .045, "charcoal", W, 8, level=0)
            extrude(b, [(y + (r + .13) * math.cos(math.radians(a)), r + (r + .13) * math.sin(math.radians(a))) for a in range(10, 171, 16)] + [(y + (r + .08) * math.cos(math.radians(a)), r + (r + .08) * math.sin(math.radians(a))) for a in range(170, 9, -16)], s * .86 - w * .62, s * .86 + w * .62, "red", .01)
        b.ball((s * .22, -2.13, 1.04), (.12, .09, .12), GLOW, W, 16, 10); ring(b, .125, .022, "steel", (s * .22, -2.13, 1.04), RX(math.radians(90)), 20, 7)
        b.tube([(s * .50, .55, .42), (s * .62, 1.2, .34), (s * .62, 2.05, .34)], .055, "steel", W, 10, level=0); b.turned([(.036, 0), (.036, .012)], "ink", 12, (s * .62, 2.052, .34), AY)
        b.block((s * .30, 2.015, .98), (.15, .05, .12), "red", .03)
    # Cockpit on the belly
    b.ball((0, .38, 1.49), (.47, .68, .10), "ink", W, 28, 8); ring(b, 1.0, .10, "red", (0, 0, 0), Matrix.Translation(Vector((0, .38, 1.53))) @ Matrix([[.48, 0, 0, 0], [0, .69, 0, 0], [0, 0, .7, 0], [0, 0, 0, 1]]), 34, 9)
    b.block((0, .92, 1.76), (.74, .15, .54), "maroon", .06, RX(math.radians(-12))); b.block((0, .56, 1.58), (.66, .56, .12), "maroon", .05)
    ring(b, .17, .018, "ink", (0, -.02, 1.80), RX(math.radians(62)), 22, 7); b.tube([(0, -.24, 1.54), (0, -.02, 1.80)], .020, "steel", W, 7, level=0)
    for s in (1, -1): b.tube([(s * .40, -.20, 1.46), (s * .36, -.30, 1.86)], .018, "steel", W, 7, level=0)
    b.tube([(-.36, -.30, 1.86), (.36, -.30, 1.86)], .018, "steel", W, 7, level=0); b.shape([(-.39, 0), (.39, 0), (.35, .34), (-.35, .34)], "glass", lambda x, z, o=0: (x, -.21 - z * .24 - o, 1.50 + z)); b.shape([(-.39, 0), (.39, 0), (.35, .34), (-.35, .34)], "glass", lambda x, z, o=0: (-x, -.20 - z * .24 + o, 1.50 + z))
    # A crown and the number
    b.tube([(0, -1.86, .56), (0, -2.24, .50)], .05, "steel", W, 8, level=0); b.block((0, -2.24, .50), (.98, .09, .13), "steel", .04)
    for s in (1, -1): f = side(s * .775, s, .52, .92); b.shape(circle(.24, 24), "red", f); b.shape(circle(.20, 24), "cream", raise_by(f, .003)); b.text("300", .19, "red_dark", raise_by(f, .006), 1); b.turned([(.235, -.08), (.24, 0)], "red", 24, (s * .77, .52, .92), AX if s > 0 else AX @ RX(math.pi))
    b.block((0, 2.045, .72), (.46, .03, .13), "cream", .008); b.text("STRIKE", .11, "ink", back(2.062, 0, .72), 1)


# ================================================================ Tick Tock Toys
def abc(b, at, s, color, letters, turn=0.0, light=False):
    """A wooden letter block of size s, standing on `at`."""
    m = RZ(turn); at = Vector(at); c = at + Vector((0, 0, s / 2)); b.block(c, (s, s, s), color, s * .05, m)
    if light: return
    for i in range(4):
        q = m @ RZ(i * math.pi / 2); f = lambda x, z, o=0, q=q: tuple(c + q @ Vector((x, -s * .5 - .002 - o, z)))
        b.shape([(-s * .38, -s * .38), (s * .38, -s * .38), (s * .38, s * .38), (-s * .38, s * .38)], "cream", f); b.text(letters[i % len(letters)], s * .72, color, raise_by(f, .004), 1)


def toy_castle(b, light=False):
    """A gate made of letter blocks. 4.2 m wide, 3.9 m tall; you can walk through the middle (1.8 m wide, 2.2 m tall)."""
    cs = ("red", "teal", "mustard", "leaf", "navy")
    for k, s in enumerate((1, -1)):
        x = s * 1.5
        for i in range(3): z = i * 1.0; abc(b, (x, 0, z), 1.0, cs[(i * 2 + k) % 5], (("T", "O", "Y"), ("F", "U", "N"))[k][2 - i], (.06, -.05, .04)[i] * s, light)
        for q in range(4): a = q * math.pi / 2 + .785; b.block((x + .52 * math.cos(a), .52 * math.sin(a), 3.17), (.30, .30, .34), cs[(q + k) % 5], .03)
        b.turned([(.40, 3.0), (.40, 3.10), (.30, 3.16), (.06, 3.66), (.01, 3.70)], "red_dark" if k else "navy", 26, (x, 0, 0)); b.tube([(x, 0, 3.62), (x, 0, 4.10)], .018, "wood", W, 7, level=0)
        for d in (1, -1): b.shape([(0, 3.80), (.42, 3.94), (0, 4.08)], "mustard", (lambda u, v, o=0, x=x: (x + u, -.004 - o, v)) if d > 0 else (lambda u, v, o=0, x=x: (x - u, .004 + o, v)))
    # The arch: a half ring of bricks on top
    for i in range(7): b.block(((i - 3) * .30, 0, 2.42), (.292, .62, .40), cs[i % 5], .03)
    for i in range(3): b.block(((i - 1) * .62, 0, 2.82), (.60, .56, .38), cs[(i + 3) % 5], .03)
    for i in range(2): b.block(((i - .5) * 1.1, 0, 3.12), (.26, .40, .22), "mustard", .03)
    if not light:
        for g in (front(-.284, 0, 2.82), back(.284, 0, 2.82)): b.text("OPEN SESAME", .20, "cream", g, 1)


def toy_train(b):
    """A nursery train along X, 4 m, nose at -X, 1 m tall."""
    def car(x, l, c): b.block((x, 0, .24), (l, .56, .12), "wood", .03); [disc_wheel(x + q * l * .30, s, c) for q in (1, -1) for s in (1, -1)]
    def disc_wheel(x, s, c): b.turned([(.17, -.04), (.18, -.02), (.18, .03), (.15, .05)], c, 22, (x, s * .31, .18), AY if s > 0 else AY @ RX(math.pi)); b.turned([(.055, 0), (.045, .075)], "cream", 12, (x, s * .31, .18), AY if s > 0 else AY @ RX(math.pi))
    car(-1.30, 1.25, "red"); b.turned([(.23, -.46), (.25, -.43), (.25, .40)], "teal", 26, (-1.45, 0, .56), AX); b.turned([(.20, 0), (.20, .03), (.12, .06)], "mustard", 22, (-1.92, 0, .56), RY(math.radians(-90)))
    b.block((-.93, 0, .66), (.44, .56, .72), "red", .04); b.block((-.93, 0, 1.05), (.58, .68, .07), "mustard", .03); [b.block((-.93, s * .275, .82), (.24, .03, .24), "cream", .008) for s in (1, -1)]
    b.turned([(.055, .78), (.055, .98), (.10, 1.10), (.10, 1.14), (.07, 1.14)], "mustard", 16, (-1.68, 0, 0)); b.turned([(.08, .78), (.09, .84), (.05, .92), (.01, .94)], "gold", 14, (-1.36, 0, 0)); b.block((-2.0, 0, .20), (.18, .52, .12), "red", .04)
    for i in range(3): b.ball((-1.62 + i * .10, 0, 1.24 + i * .13), .07 + i * .03, "white", W, 12, 8)
    for q, (x, c) in enumerate(((.10, "leaf"), (1.30, "mustard"))):
        car(x, 1.0, "teal" if q else "red"); b.tube([(x - .72, 0, .24), (x - .48, 0, .24)], .025, "ink", W, 7, level=0)
        for s in (1, -1): b.block((x, s * .25, .42), (.96, .05, .28), c, .02); b.block((x + s * .46, 0, .42), (.05, .54, .28), c, .02)
    abc(b, (-.12, .02, .30), .34, "red", "SNK", .2); abc(b, (.27, -.02, .30), .34, "navy", "TOY", -.15); b.ball((.08, 0, .74), .16, "orange", W, 18, 12)
    for i, c in enumerate(("red", "leaf", "navy")): b.ball((1.04 + i * .26, .03 * (-1) ** i, .50), .15, c, W, 16, 11)


def toy_house(b, wall="lip1", roof="teal"):
    """A dolls' house with an open front, 1.8 m wide, 0.9 m deep, 2.9 m tall."""
    b.block((0, 0, .06), (1.90, 1.0, .12), "leaf", .03); b.block((0, .40, 1.05), (1.70, .05, 1.90), wall, .01)
    for s in (1, -1): b.block((s * .85, 0, 1.05), (.06, .82, 1.90), wall, .01); b.block((s * .52, 0, 2.38), (1.44, 1.0, .07), roof, .02, RY(s * math.radians(42)))
    for z in (.12, 1.05, 1.99): b.block((0, 0, z), (1.72, .82, .05), "wood", .012)
    b.block((.10, .02, 1.05), (.05, .78, 1.86), "cream", .01); b.shape([(-.86, 2.0), (.86, 2.0), (0, 2.79)], wall, front(.36)); b.shape([(-.86, 2.0), (.86, 2.0), (0, 2.79)], wall, back(.42)); b.block((.45, .20, 2.72), (.20, .22, .46), "red_dark", .02)
    # Wallpaper
    for x0, x1, z0, z1, c in ((-.82, .07, .15, 1.02, "tile_a"), (.13, .82, .15, 1.02, "mustard"), (-.82, .07, 1.08, 1.96, "shirt_blue"), (.13, .82, 1.08, 1.96, "leaf")): b.shape([(x0, z0), (x1, z0), (x1, z1), (x0, z1)], c, front(.372))
    # Kitchen, bath, bedroom, nursery
    b.block((-.62, .22, .32), (.34, .26, .36), "cream", .02); b.block((-.62, .085, .30), (.20, .02, .18), "ink", .006); b.block((-.12, .08, .40), (.36, .30, .03), "wood", .01); b.tube([(-.12, .08, .14), (-.12, .08, .40)], .03, "wood", W, 8, level=0); b.turned([(.05, 0), (.06, .05)], "red", 14, (-.12, .06, .415)); b.block((-.40, .335, .72), (.26, .06, .20), "white", .01)
    b.turned([(.14, .14), (.20, .20), (.22, .34), (.20, .34), (.17, .24)], "white", 20, (.48, .08, 0)); [b.ball((.40 + i * .08, .05 + .06 * (i % 2), .35), .055, "white", W, 9, 6) for i in range(3)]; b.shape(circle(.11, 18), "glass", front(.368, .48, .74))
    b.block((-.44, .10, 1.19), (.62, .40, .14), "red", .04); b.block((-.70, .10, 1.28), (.14, .34, .08), "white", .03); b.block((-.76, .10, 1.30), (.04, .42, .38), "wood", .01); b.shape([(-.12, -.12), (.12, -.12), (.12, .12), (-.12, .12)], "cream", front(.368, -.28, 1.60)); b.shape(circle(.07, 12), "orange", front(.366, -.28, 1.60))
    b.block((.46, .12, 1.22), (.36, .24, .20), "teal", .03); b.ball((.68, -.10, 1.17), .085, "red", W, 12, 8); b.shape(burst(.13, 5, .45), "mustard", front(.368, .48, 1.62))
    for x, y, z, c, h in ((-.28, -.18, .145, "navy", "hair_ginger"), (.34, -.16, 1.075, "mustard", "hair_dark"), (-.12, -.20, 1.075, "leaf", "hair_blond")):       # the family
        b.turned([(.085, 0), (.075, .10), (.045, .22), (.03, .24)], c, 14, (x, y, z)); b.ball((x, y, z + .30), .070, "skin1", W, 12, 8); b.ball((x, y + .012, z + .325), (.076, .074, .058), h, W, 12, 8); [b.ball((x + s * .025, y - .066, z + .30), .009, "ink", W, 6, 4) for s in (1, -1)]
    b.shape(circle(.13, 18), "ink", front(.357, 0, 2.36)); b.shape(circle(.10, 18), "mustard", front(.355, 0, 2.36))
    for i in range(5): b.block((-.70 + i * .35, -.445, .16), (.05, .03, .17), "white", .01)
    b.block((0, -.445, .19), (1.72, .02, .03), "white", .006)


def toy_jack(b):
    """Jack-in-the-box, 1.1 m wide, 2.7 m tall."""
    for z, h, c in ((.05, .10, "gold"), (.53, .86, "red"), (.99, .08, "gold")): b.block((0, 0, z), (1.08 if c == "gold" else 1.0, 1.08 if c == "gold" else 1.0, h), c, .025)
    for i in range(4):
        q = RZ(i * math.pi / 2); f = lambda x, z, o=0, q=q: tuple(q @ Vector((x, -.503 - o, .53 + z))); b.shape(burst(.36, 10, .62), "mustard", f); b.shape(circle(.20, 22), "cream", raise_by(f, .003)); b.text("?", .34, "teal", raise_by(f, .006), 2)
    b.block((0, .62, 1.42), (1.0, .06, .86), "red", .02, RX(math.radians(-18))); b.shape(burst(.30, 8, .55), "mustard", lambda x, z, o=0: (x, .585 + z * .32 - o, 1.42 + z))
    b.tube([(.50, 0, .55), (.62, 0, .55), (.62, 0, .75), (.74, 0, .75)], .024, "steel", W, 8, level=0); b.ball((.78, 0, .75), .055, "teal", W, 12, 8)
    b.tube([((.26 - .05 * t / 6) * math.cos(t * 2 * math.pi) + .02 * t, (.26 - .05 * t / 6) * math.sin(t * 2 * math.pi) - .01 * t, .98 + .135 * t) for t in [k / 14 * 1.0 for k in range(14 * 6 + 1)]], .026, "steel", W, 7, level=0)
    x, y = .12, -.06; b.turned([(.10, 1.72), (.34, 1.76), (.36, 1.82), (.16, 1.92)], "teal", 22, (x, y, 0)); [b.ball((x + .36 * math.cos(a), y + .36 * math.sin(a), 1.79), .05, "mustard", W, 10, 7) for a in [k * math.pi / 4 for k in range(8)]]
    b.ball((x, y, 2.12), (.27, .26, .27), "skin1", W, 24, 15); b.ball((x, y - .27, 2.10), .065, "red", W, 14, 9)
    for s in (1, -1):
        b.ball((x + s * .10, y - .222, 2.20), (.040, .025, .055), "ink", W, 12, 8); b.ball((x + s * .17, y - .205, 2.05), (.055, .025, .045), "lip1", W, 12, 7); [b.ball((x + s * (.26 + .04 * k), y + .02, 2.24 - k * .13), .11, "orange", W, 12, 8) for k in range(2)]
        b.tube([(x + s * .16, y, 1.80), (x + s * .42, y - .10, 1.72), (x + s * .56, y - .16, 1.95)], .045, "teal", W, 9, level=0); b.ball((x + s * .57, y - .165, 2.02), .078, "white", W, 12, 8)
    b.tube([(x + .13 * math.cos(a), y - .245 + .03 * abs(math.cos(a)), 2.03 + .075 * math.sin(a)) for a in [math.pi + math.pi * k / 10 for k in range(11)]], .012, "red_dark", W, 6, level=0)
    b.turned([(.25, 0), (.24, .05), (.02, .46)], "red", 24, (x, y, 2.29), RY(math.radians(10))); b.ball((x + .085, y, 2.76), .065, "mustard", W, 12, 8); ring(b, .245, .03, "mustard", (x, y, 2.31), RY(math.radians(10)), 24, 7)


def toy_snowman(b):
    """A proper snowman, 1.9 m tall."""
    for z, r in ((.42, .52), (1.05, .38), (1.52, .25)): b.ball((0, 0, z), (r, r, r * .92), "white", W, 26, 17)
    for s in (1, -1): b.ball((s * .085, -.225, 1.59), .028, "ink", W, 10, 7); b.tube([(s * .32, 0, 1.15), (s * .56, -.05, 1.30), (s * .74, -.06, 1.46)], .020, "brown", W, 7, level=0); b.tube([(s * .62, -.05, 1.35), (s * .74, -.05, 1.34)], .014, "brown", W, 6, level=0)
    for i in range(5): a = -.9 + i * .45; b.ball((.12 * math.sin(a), -.232 + .02 * abs(a), 1.48 - .055 * math.cos(a)), .016, "ink", W, 8, 5)
    b.turned([(.034, 0), (.026, .10), (.004, .26)], "orange", 12, (0, -.22, 1.54), FRONT)
    for i in range(3): b.ball((0, -.365 + .012 * abs(i - 1), 1.20 - i * .14), .026, "ink", W, 10, 7)
    ring(b, .235, .055, "red", (0, 0, 1.33), None, 26, 9, .8); b.block((.14, -.27, 1.17), (.13, .05, .36), "red", .02, RX(math.radians(-10))); [b.plain((.14, -.283 - .012 * i, 1.10 - i * .05), (.132, .05, .02), "cream") for i in range(2)]
    b.turned([(.27, 0), (.28, .015), (.27, .03), (.175, .035), (.165, .28), (.15, .30), (.01, .30)], "ink", 26, (0, 0, 1.70), RY(math.radians(6))); b.turned([(.178, 0), (.176, .06)], "red", 26, (.007, 0, 1.74), RY(math.radians(6)))


def toy_windup(b):
    """Tin wind-up car, 3.4 m, nose at -Y, with a big key in its back."""
    extrude(b, [(-1.45, .30), (-1.52, .56), (-1.40, .80), (-1.05, .94), (-.45, 1.00), (-.30, .98), (.95, 1.00), (1.36, .92), (1.52, .66), (1.46, .32)], -.62, .62, "red", .12)
    b.block((0, 0, .32), (1.02, 2.8, .16), "charcoal", .04)
    for s in (1, -1):
        for y in (-.92, .95):
            wheel(b, s * .72, y, .36, .24, "mustard", n=26); extrude(b, [(y + .47 * math.cos(math.radians(a)), .36 + .47 * math.sin(math.radians(a))) for a in range(5, 176, 17)] + [(y + .41 * math.cos(math.radians(a)), .36 + .41 * math.sin(math.radians(a))) for a in range(175, 4, -17)], s * .72 - .16, s * .72 + .16, "teal", .02)
        b.block((s * .72, .02, .34), (.26, .92, .07), "teal", .02)
        b.turned([(.06, .14), (.16, .08), (.18, 0), (.15, -.03)], "gold", 22, (s * .40, -1.36, .96), FRONT @ RX(math.pi)); b.ball((s * .40, -1.38, .96), (.145, .07, .145), GLOW, W, 18, 11)
        b.shape([(-1.05, .60), (1.15, .60), (1.15, .70), (-1.05, .70)], "cream", side(s * .621, s))
        for i in range(9): b.ball((s * .622, -1.0 + i * .26, .88), .018, "gold", W, 8, 5)
        f = side(s * .622, s, .10, .66); b.shape(burst(.21, 10, .72), "mustard", raise_by(f, .002)); b.text("7", .24, "red_dark", raise_by(f, .005), 2)
        b.block((s * .30, 1.50, .74), (.16, .05, .10), "orange", .025)
    # Grille, bumpers, bonnet
    b.block((0, -1.51, .62), (.56, .06, .40), "gold", .05); [b.block((-.18 + i * .09, -1.545, .62), (.030, .03, .30), "ink", .008) for i in range(5)]
    for y in (-1.62, 1.60): b.tube([(-.70, y * .97, .40), (-.50, y, .40), (.50, y, .40), (.70, y * .97, .40)], .055, "steel", W, 10, level=0)
    b.turned([(.03, 0), (.05, .03), (.02, .09), (.05, .15), (.01, .19)], "gold", 12, (0, -1.18, .92)); b.block((0, -.70, 1.0), (.16, .70, .03), "cream", .01, RX(math.radians(4)))
    # Seat, wheel, windscreen
    b.block((0, .24, 1.00), (.98, .98, .05), "ink", .02); b.block((0, .34, 1.08), (.86, .52, .16), "leather", .06); b.block((0, .66, 1.36), (.88, .15, .62), "leather", .06, RX(math.radians(-10)))
    ring(b, .18, .020, "ink", (.0, -.06, 1.36), RX(math.radians(60)), 22, 7); b.tube([(0, -.30, 1.02), (0, -.06, 1.36)], .022, "gold", W, 7, level=0)
    for s in (1, -1): b.tube([(s * .50, -.32, .98), (s * .46, -.44, 1.42)], .020, "gold", W, 7, level=0)
    b.tube([(-.46, -.44, 1.42), (.46, -.44, 1.42)], .020, "gold", W, 7, level=0); b.shape([(-.49, 0), (.49, 0), (.45, .42), (-.45, .42)], "glass", lambda x, z, o=0: (x, -.33 - z * .27 - o, 1.0 + z)); b.shape([(-.49, 0), (.49, 0), (.45, .42), (-.45, .42)], "glass", lambda x, z, o=0: (-x, -.32 - z * .27 + o, 1.0 + z))
    # The key
    b.tube([(0, 1.05, .98), (0, 1.22, 1.34)], .06, "steel", W, 12, level=0); b.turned([(.10, 0), (.10, .05), (.07, .07)], "gold", 18, (0, 1.05, .97)); m = RX(math.radians(-25)); b.block((0, 1.235, 1.36), (.26, .09, .16), "gold", .03, m)
    for s in (1, -1): ring(b, .20, .055, "gold", (s * .30, 1.31, 1.50), m @ RX(math.radians(90)), 24, 9, .8)


# ================================================================ Pixel Palace
def ghost(b, x, y, z, s, color, f=None):
    """A little pixel ghost, standing proud of a front."""
    for i, row in enumerate(("..xxxx..", ".xxxxxx.", "xooxxoox", "xowxxowx", "xxxxxxxx", "xxxxxxxx", "x.xx.xx.")):
        run = 0
        while run < 8:
            c = row[run]; e = run
            while e < 8 and row[e] == c: e += 1
            if c != ".": b.plain((x + ((run + e) / 2 - 4) * s, y, z + (3 - i) * s), ((e - run) * s, s * .8, s), {"x": color, "o": "white", "w": "ink"}[c])
            run = e


def arcade_claw(b):
    """Claw machine, 1.1 m square, 2.2 m tall, full of prizes. You can look inside."""
    b.block((0, 0, .42), (1.10, 1.10, .84), "maroon", .05); b.block((0, 0, 2.05), (1.10, 1.10, .34), "maroon", .05); b.block((0, 0, .86), (1.04, 1.04, .05), "gold", .015); b.block((0, .505, 1.36), (.98, .03, 1.06), "navy", .008)
    for sx in (1, -1):
        for sy in (1, -1): b.block((sx * .50, sy * .50, 1.38), (.075, .075, 1.06), "gold", .015)
        b.shape(burst(.24, 10, .6), "mustard", side(sx * .552, sx, 0, .46)); b.text("WIN", .17, "red_dark", side(sx * .555, sx, 0, .46), 1)
    b.block((0, -.553, 2.05), (.94, .02, .24), GLOW, .008); b.text("THE CLAW", .20, "red_dark", front(-.565, 0, 2.05), 1)
    for i in range(13):
        a, r = i * 2.4, .40 * math.sqrt((i + .5) / 13); x, y, z, c = r * math.cos(a) + .02, r * math.sin(a), .98 + .09 * noise(i) + (.10 if r < .2 else 0), ("teal", "mustard", "orange", "leaf", "cream", "red")[i % 6]
        b.ball((x, y, z), .115, c, W, 12, 8)
        if i % 2: b.ball((x, y - .05, z + .13), .080, c, W, 12, 8); [b.ball((x + s * .055, y - .05, z + .20), .030, c, W, 8, 6) for s in (1, -1)]; [b.ball((x + s * .028, y - .122, z + .15), .011, "ink", W, 6, 4) for s in (1, -1)]
        elif i % 4 == 0: b.block((x, y, z + .10), (.13, .13, .13), "red" if c != "red" else "teal", .02, RZ(i))
    b.tube([(-.46, .10, 1.82), (.46, .10, 1.82)], .022, "steel", W, 7, level=0); b.block((.08, .10, 1.80), (.16, .16, .08), "charcoal", .02); b.tube([(.08, .10, 1.78), (.08, .10, 1.62)], .012, "steel", W, 6, level=0); b.ball((.08, .10, 1.60), .055, "steel", W, 14, 9)
    for i in range(3): a = i * 2.094 + .5; c, s = math.cos(a), math.sin(a); b.tube([(.08 + .03 * c, .10 + .03 * s, 1.59), (.08 + .13 * c, .10 + .13 * s, 1.52), (.08 + .12 * c, .10 + .12 * s, 1.42), (.08 + .05 * c, .10 + .05 * s, 1.37)], .013, "steel", W, 6, level=0)
    b.block((0, -.62, .80), (.80, .24, .10), "navy", .03); b.tube([(-.20, -.62, .84), (-.20, -.64, .96)], .013, "steel", W, 7, level=0); b.ball((-.20, -.642, .975), .034, "red", W, 12, 8); disc(b, .16, -.62, .85, .055, .035, "mustard", 18)
    b.block((-.28, -.555, .42), (.36, .03, .34), "ink", .015); b.block((-.28, -.57, .36), (.30, .03, .18), "charcoal", .01); b.block((.30, -.555, .50), (.18, .02, .26), "charcoal", .008); b.plain((.30, -.568, .54), (.012, .006, .06), "gold")


def arcade_racer(b):
    """Racing game: a seat in front of a big screen. 1 m wide, 2.3 m deep, 2.1 m tall."""
    b.block((0, .72, .75), (.98, .80, 1.50), "navy", .05); b.block((0, .86, 1.72), (.98, .52, .56), "navy", .05); b.block((0, .56, 1.94), (1.03, .50, .26), "red", .04); b.text("TURBO SNAIL", .15, "mustard", front(.306, 0, 1.94), 1)
    sl = lambda x, z, o=0: (x, .30 + z * .24 - o, 1.44 + z); b.rings([[(x, .30 + z * .24 + d, 1.44 + z) for x, z in ((-.45, -.32), (.45, -.32), (.45, .32), (-.45, .32))] for d in (0, .30)], "ink", W, level=0)
    b.shape([(-.41, -.28), (.41, -.28), (.41, .28), (-.41, .28)], "shirt_blue", raise_by(sl, .003)); b.shape([(-.41, -.28), (.41, -.28), (.41, -.02), (-.41, -.02)], "leaf", raise_by(sl, .006)); b.shape([(-.30, -.28), (.30, -.28), (.05, -.02), (-.01, -.02)], "charcoal", raise_by(sl, .009))
    for i in range(4): t = i / 4; w = .020 * (1 - t); z = -.26 + .24 * t; b.shape([(-w + .02 * t, z), (w + .02 * t, z), (w * .7 + .02 * t, z + .05 * (1 - t) + .008), (-w * .7 + .02 * t, z + .05 * (1 - t) + .008)], "cream", raise_by(sl, .012))
    b.shape(circle(.055, 14, -.24, .14), "mustard", raise_by(sl, .009)); b.shape([(-.07, -.20), (.07, -.20), (.05, -.10), (-.05, -.10)], "red", raise_by(sl, .015))
    ring(b, .175, .024, "ink", (0, .10, 1.00), RX(math.radians(66)), 26, 8); b.tube([(0, .36, .92), (0, .10, 1.00)], .035, "steel", W, 9, level=0); disc(b, 0, .10, 1.00, .055, .03, "red", 18, RX(math.radians(66)))
    b.block((0, -.50, .10), (.86, 1.70, .20), "charcoal", .04); b.block((0, -.55, .30), (.56, .66, .22), "red", .07); b.block((0, -.98, .72), (.56, .20, .90), "red", .08, RX(math.radians(-14))); b.block((0, -1.03, 1.22), (.38, .15, .24), "ink", .06, RX(math.radians(-14)))
    for s in (1, -1): b.block((s * .27, -.60, .42), (.12, .62, .20), "mustard", .05); b.block((s * .27, -.95, .76), (.12, .18, .66), "mustard", .05, RX(math.radians(-14))); b.block((s * .14, .14, .30), (.12, .05, .20), "steel", .012, RX(math.radians(24))); b.shape(burst(.20, 12, .66), "mustard", side(s * .4905, s, .72, .90)); b.text("1", .24, "red_dark", side(s * .4935, s, .72, .90), 1)
    b.block((.34, .06, .66), (.05, .05, .34), "steel", .012); b.ball((.34, .06, .86), .042, "red", W, 12, 8)


def arcade_dance(b):
    """Dance machine: a stage with arrows, 1.9 m wide, 2.1 m deep, 2.4 m tall."""
    b.block((0, -.45, .10), (1.90, 1.50, .20), "charcoal", .03); b.block((0, -.45, .205), (1.84, 1.44, .02), "ink", .008)
    for k, cx in enumerate((-.46, .46)):
        for i in range(9):
            x, y = cx + (i % 3 - 1) * .285, -.45 + (i // 3 - 1) * .43; on = i in (1, 3, 5, 7); b.block((x, y, .222), (.265, .40, .022), (GLOW if (i + k) % 4 == 3 else ("red", "teal")[k]) if on else "navy", .006)
            if on:
                a = {1: math.pi, 3: math.pi / 2, 5: -math.pi / 2, 7: 0}[i]; b.shape([(-.075, -.02), (-.03, -.02), (-.03, -.10), (.03, -.10), (.03, -.02), (.075, -.02), (0, .09)], "mustard" if (i + k) % 4 != 3 else "red_dark", top(.2345, x, y, a))
    b.block((0, .62, .62), (1.70, .52, 1.24), "maroon", .05); b.block((0, .66, 1.68), (1.40, .42, 1.0), "maroon", .05); b.block((0, .50, 2.26), (1.70, .50, .28), "teal", .05); b.text("BOOGIE BITES", .21, "cream", front(.246, 0, 2.26), 1)
    b.block((0, .445, 1.66), (1.20, .04, .80), "ink", .012); b.shape([(-.55, -.36), (.55, -.36), (.55, .36), (-.55, .36)], "navy", front(.4235, 0, 1.66))
    for i in range(8): x, z, c = -.42 + (i % 4) * .28, 1.40 + .52 * noise(i, 3), ("red", "teal", "mustard", "leaf")[i % 4]; a = (0, math.pi / 2, math.pi, -math.pi / 2)[i % 4]; b.shape([(math.cos(a) * u - math.sin(a) * v, math.sin(a) * u + math.cos(a) * v) for u, v in ((-.06, 0), (-.025, 0), (-.025, -.07), (.025, -.07), (.025, 0), (.06, 0), (0, .07))], c, front(.4215, x, z))
    for s in (1, -1):
        b.turned([(.24, 0), (.26, .02), (.26, .05), (.18, .055), (.06, .03), (.004, .05)], "ink", 26, (s * .52, .365, .68), FRONT); ring(b, .25, .022, "mustard", (s * .52, .335, .68), RX(math.radians(90)), 26, 7); b.block((s * .76, .56, 1.70), (.16, .26, 1.0), GLOW, .05)
        b.tube([(s * .46, .22, .20), (s * .46, .22, 1.02), (s * .46, .14, 1.10)], .032, "steel", W, 9, level=0); b.tube([(s * .46 - .26, .14, 1.10), (s * .46 + .26, .14, 1.10)], .036, "red", W, 10, level=0)
    b.block((0, .345, 1.13), (.50, .10, .10), "gold", .03); disc(b, -.12, .335, 1.18, .04, .03, "red", 14); disc(b, .12, .335, 1.18, .04, .03, "leaf", 14)


def arcade_hockey(b):
    """Air hockey, 1.4 m wide and 2.5 m along Y, table at 0.84 m."""
    b.block((0, 0, .70), (1.30, 2.44, .26), "teal", .06)
    for sx in (1, -1):
        for sy in (1, -1): b.block((sx * .46, sy * .92, .30), (.16, .22, .60), "charcoal", .04)
        b.block((sx * .63, 0, .87), (.12, 2.50, .12), "red", .04); b.block((sx * .33, sx * 0 + 1.20, .87), (.56, .10, .12), "red", .035); b.block((sx * .33, -1.20, .87), (.56, .10, .12), "red", .035)
    b.block((0, 0, .835), (1.18, 2.36, .03), "white", .008)
    for r in (.24,): b.shape(circle(r, 32), "red", top(.8508)); b.shape(circle(r - .025, 32), "white", top(.8514)); b.shape(circle(.05, 16), "red", top(.852))
    b.plain((0, 0, .8505), (1.16, .025, .003), "red"); [b.shape([(-.28 * math.cos(a), s * (1.14 - .28 * math.sin(a))) for a in [math.pi * i / 14 for i in range(15)]], "iris_blue", top(.8508)) for s in (1, -1)]
    for i in range(6):
        for j in range(12): b.shape(circle(.008, 5, -.45 + i * .18, -1.0 + j * .18), "steel", top(.8525))
    for x, y, c in ((.10, -.78, "orange"), (-.16, .70, "leaf")): b.turned([(.085, 0), (.09, .01), (.09, .035), (.035, .05), (.032, .10), (.04, .115), (.01, .125)], c, 22, (x, y, .851))
    b.turned([(.055, 0), (.055, .014)], "navy", 20, (.20, .10, .853))
    for s in (1, -1): b.tube([(s * .66, 0, .60), (s * .66, 0, 1.72), (s * .56, 0, 1.86)], .035, "steel", W, 9, level=0)
    b.block((0, 0, 1.92), (1.24, .16, .30), "navy", .04)
    for f in (front(-.082, 0, 1.92), back(.082, 0, 1.92)): b.shape([(-.50, -.10), (-.14, -.10), (-.14, .10), (-.50, .10)], "ink", f); b.shape([(.14, -.10), (.50, -.10), (.50, .10), (.14, .10)], "ink", f); b.text("5", .20, "red", lambda x, z, o=0, f=f: f(x - .32, z, .003), 1); b.text("7", .20, "leaf", lambda x, z, o=0, f=f: f(x + .32, z, .003), 1); b.text(":", .18, "cream", raise_by(f, .003), 1)
    b.plain((0, 0, 1.762), (1.0, .08, .02), GLOW)


def arcade_kart(b):
    """Go-kart, 2.1 m, nose at -Y."""
    for s in (1, -1):
        wheel(b, s * .58, -.68, .17, .16, "mustard", n=20); wheel(b, s * .62, .62, .20, .24, "mustard", n=20)
        b.tube([(s * .24, -.92, .13), (s * .30, -.40, .11), (s * .42, -.10, .11), (s * .42, .45, .11), (s * .30, .88, .14)], .026, "steel", W, 8, level=0); b.block((s * .60, -.02, .20), (.22, .72, .20), "red", .07); b.block((s * .60, -.02, .305), (.14, .50, .012), "cream", .004)
        b.ball((s * .19, -1.075, .285), (.055, .035, .040), GLOW, W, 12, 8)
    b.tube([(-.56, -.68, .17), (.56, -.68, .17)], .022, "charcoal", W, 8, level=0); b.tube([(-.58, .62, .20), (.58, .62, .20)], .026, "charcoal", W, 8, level=0); b.block((0, -.20, .10), (.76, 1.25, .035), "charcoal", .01)
    extrude(b, [(-1.06, .14), (-1.10, .26), (-.92, .36), (-.42, .60), (-.36, .58), (-.44, .30), (-.60, .16)], -.26, .26, "red", .05); b.block((0, -1.06, .16), (1.16, .16, .13), "cream", .05)
    plate = lambda x, z, o=0: (x, -.71 + z * .90 - o * .42, .492 + z * .43 + o * .90); b.shape(circle(.13, 24), "cream", raise_by(plate, .006)); b.text("8", .20, "red_dark", raise_by(plate, .010), 1)
    ring(b, .14, .017, "ink", (0, -.20, .66), RX(math.radians(58)), 22, 7); b.tube([(0, -.46, .44), (0, -.20, .66)], .016, "steel", W, 7, level=0)
    b.block((0, .20, .20), (.46, .46, .12), "ink", .045); b.block((0, .44, .46), (.46, .12, .54), "ink", .05, RX(math.radians(-16))); [b.block((s * .23, .26, .32), (.07, .42, .20), "ink", .03) for s in (1, -1)]
    b.block((.30, .62, .36), (.26, .34, .24), "steel", .04); [b.block((.30, .50 + i * .06, .49), (.24, .022, .06), "charcoal", .006) for i in range(5)]; b.tube([(.42, .72, .36), (.50, .90, .40), (.50, 1.06, .44)], .034, "gold", W, 9, level=0); b.block((-.28, .64, .34), (.24, .28, .20), "teal", .05); disc(b, -.28, .64, .44, .045, .03, "ink", 14)
    b.tube([(-.50, .95, .16), (-.50, 1.0, .30), (.50, 1.0, .30), (.50, .95, .16)], .026, "steel", W, 8, level=0); b.tube([(-.30, .92, .28), (-.34, 1.0, 1.42)], .010, "steel", W, 6, level=0)
    for d in (1, -1): b.sheet([[((-.34 + x, 1.0 + .03 * math.sin(x * 14), z), (0, d, 0)) for x in (0, .10, .20, .30, .40)] for z in (1.14, 1.27, 1.40)], "orange", .003)
    b.ball((-.34, 1.0, 1.43), .022, "gold", W, 9, 6)


# ================================================================ Big League Stadium
def stadium_seats(b, light=False):
    """A block of the stand along X: 6 m wide, 5 rows, 4.3 m deep, looking to -Y."""
    for r in range(5):
        y, z = -1.75 + r * .86, .30 + r * .42; b.plain((0, y + .02, z / 2), (6.0, .88, z), "grey" if r % 2 else "tile_b"); b.plain((0, y - .425, z - .03), (6.0, .02, .05), "mustard")
        for i in range(10):
            x = -2.70 + i * .60; c = "cream" if (i * 3 + r * 5) % 13 == 0 else ("navy", "red")[(r + (1 if i in (4, 5) else 0)) % 2]
            if light: b.plain((x, y + .16, z + .34), (.48, .30, .52), c); continue
            b.plain((x, y + .06, z + .30), (.48, .42, .06), c); b.plain((x, y + .27, z + .56), (.48, .06, .50), c); b.plain((x, y + .16, z + .14), (.08, .24, .28), "charcoal")
    b.tube([(-2.95, 2.12, 1.98), (-2.95, 2.12, 3.0), (2.95, 2.12, 3.0), (2.95, 2.12, 1.98)], .030, "steel", W, 6, level=0); b.tube([(-2.95, 2.12, 2.5), (2.95, 2.12, 2.5)], .022, "steel", W, 6, level=0)


def stadium_lights(b, light=False):
    """Floodlight mast, 15 m tall, shining to -Y."""
    b.block((0, 0, .20), (1.2, 1.2, .40), "grey", .05)
    for sx in (1, -1):
        for sy in (1, -1): b.tube([(sx * .42, sy * .42, .3), (sx * .20, sy * .20, 13.0)], .055, "steel", W, 7, level=0)
    n = 6 if light else 12
    for i in range(n):
        t0, t1 = i / n, (i + 1) / n; h = lambda t: .42 - .22 * t; z = lambda t: .4 + 12.6 * t; s = 1 if i % 2 else -1
        for q in range(2 if light else 4): m = RZ(q * math.pi / (1 if light else 2)); b.tube([tuple(m @ Vector((-s * h(t0), h(t0), z(t0)))), tuple(m @ Vector((s * h(t1), h(t1), z(t1))))], .020, "steel", W, 4, level=0)
    m = Matrix.Translation(Vector((0, -.25, 13.9))) @ RX(math.radians(18)); b.block((0, -.25, 13.9), (4.2, .16, 2.5), "charcoal", .04, RX(math.radians(18)))
    for i in range(5):
        for j in range(3): p = m @ Vector((-1.60 + i * .80, -.08, -.78 + j * .78)); d = RX(math.radians(108)); b.turned([(.12, -.02), (.30, .16), (.33, .22), (.30, .23)], "steel", 8 if light else 18, p, d); b.turned([(.29, .17), (.27, .235), (.01, .25)], GLOW, 8 if light else 18, p, d)
    b.block((0, .55, 12.55), (3.0, .9, .08), "steel", .02); [b.tube([(-1.45, .95, 12.6 + k), (1.45, .95, 12.6 + k)], .022, "mustard", W, 5, level=0) for k in (.5, .95)]; [b.tube([(s * 1.45, .95, 12.6), (s * 1.45, .95, 13.55)], .022, "mustard", W, 5, level=0) for s in (1, -1)]
    [b.tube([(s * .16, .46, .6), (s * .16, .28, 12.6)], .016, "charcoal", W, 5, level=0) for s in (1, -1)]


def stadium_lockers(b):
    """Four open team lockers, 3.2 m wide, 0.75 m deep, 2.2 m tall, with a seat in front."""
    b.block((0, .32, 1.05), (3.20, .05, 2.10), "wood", .01); b.block((0, .05, .05), (3.20, .60, .10), "charcoal", .02); b.block((0, .05, 2.14), (3.24, .64, .14), "navy", .03)
    for i in range(5): b.block((-1.58 + i * .79, .05, 1.07), (.05, .58, 2.05), "wood_dark", .01)
    b.block((0, .05, 1.76), (3.14, .56, .04), "wood_dark", .01); b.block((0, -.02, .46), (3.20, .70, .07), "wood", .02); b.block((0, -.02, .52), (3.10, .62, .06), "red_dark", .025)
    for i, (num, c, t) in enumerate((("7", "red", "cream"), ("12", "cream", "red"), ("99", "red", "cream"), ("3", "cream", "red"))):
        x = -1.185 + i * .79; y = .10
        b.tube([(x - .34, y, 1.62), (x + .34, y, 1.62)], .014, "steel", W, 6, level=0); b.rings([[(x + sx * w, y + sy * d, z) for sx, sy in ((1, -.5), (.7, -1), (-.7, -1), (-1, -.5), (-1, .5), (-.7, 1), (.7, 1), (1, .5))] for w, d, z in ((.215, .055, .84), (.205, .065, 1.10), (.20, .060, 1.34), (.215, .050, 1.47), (.075, .035, 1.55))], c, W, level=0)
        for s in (1, -1): b.tube([(x + s * .17, y, 1.46), (x + s * .275, y, 1.36), (x + s * .295, y - .01, 1.22)], [.060, .058, .062], c, W, 9, level=0); b.block((x + s * .16 - .02, -.20, .16), (.11, .28, .12), "ink" if i % 2 else "white", .04)
        b.text(num, .27, t if t != "cream" else "white", front(y - .067, x, 1.20), 1); b.text(("ROLLO", "MUSTY", "BUNS", "SPUD")[i], .11, "mustard", front(-.273, x, 2.14), 1)
        if i % 2: b.ball((x, .06, 1.90), (.15, .17, .12), "red", W, 16, 10); b.ball((x, -.11, 1.855), (.11, .10, .018), "navy", W, 12, 5)
        else: b.block((x, .08, 1.86), (.42, .30, .16), "teal", .06); b.tube([(x - .10, -.06, 1.93), (x - .06, -.10, 1.99), (x + .06, -.10, 1.99), (x + .10, -.06, 1.93)], .012, "ink", W, 6, level=0)
    b.ball((-.20, -.10, .60), .055, "white", W, 12, 8); b.tube([(.52, -.22, .60), (1.10, -.12, .60)], [.020, .042], "tan", W, 10, level=0); b.block((-.98, -.04, .575), (.30, .26, .05), "cream", .02)


def stadium_score(b):
    """Scoreboard on two legs, 9 m wide and 8.4 m tall. It looks to -Y."""
    for s in (1, -1): b.block((s * 3.2, .30, 2.4), (.40, .40, 4.8), "charcoal", .05); b.block((s * 3.2, .30, .15), (1.0, 1.0, .30), "grey", .05)
    b.block((0, .10, 5.9), (9.0, .50, 4.0), "navy", .10); b.block((0, .10, 8.05), (9.2, .60, .34), "red", .08); b.block((0, .10, 8.42), (6.0, .40, .70), "red", .10)
    b.text("BIG LEAGUE", .74, "cream", front(-.106, 0, 8.44), 2); b.plain((0, -.21, 7.86), (8.8, .04, .06), GLOW)
    for i, (w, n) in enumerate((("DOGS", "7"), ("CATS", "3"))):
        x = -2.70 + i * 5.40; b.text(w, .62, "cream", front(-.154, x, 7.35), 1); b.block((x, -.15, 5.95), (2.1, .06, 1.90), "ink", .03); b.text(n, 1.95, "mustard", front(-.184, x, 5.95), 2); b.shape([(-1.1, 4.30), (1.1, 4.30), (1.1, 4.42), (-1.1, 4.42)], "red", front(-.153, x, 0))
    b.block((0, -.15, 6.45), (2.3, .06, 1.10), "ink", .03); b.text("9:59", .84, "red", front(-.184, 0, 6.45), 1); b.text("INNING", .34, "cream", front(-.154, 0, 7.35), 1)
    for i in range(9): b.block((-1.08 + i * .27, -.16, 5.45), (.20, .05, .26), "leaf" if i < 7 else "charcoal", .02)
    b.text("EAT MORE BUNS", .42, "mustard", front(-.154, 0, 4.72), 1)
    for s in (1, -1): b.tube([(s * 3.2, .30, 1.2), (-s * 3.2, .30, 3.7)], .06, "steel", W, 7, level=0)


def stadium_dogman(b):
    """Frank, the mascot: a hot dog with a bat, on a plinth. 3 m tall."""
    b.block((0, 0, .15), (1.50, 1.30, .30), "white", .04); b.block((0, 0, .34), (1.30, 1.10, .10), "navy", .03); b.text("FRANK", .22, "red_dark", front(-.653, 0, .15), 1)
    for s in (1, -1):
        b.ball((s * .22, -.10, .47), (.15, .24, .10), "red", W, 16, 9); b.tube([(s * .20, 0, .48), (s * .20, 0, .98)], .075, "white", W, 11, level=0); b.turned([(.080, 0), (.084, .025), (.080, .05)], "red", 14, (s * .20, 0, .74))
        b.rings([[(s * .27 + w * math.cos(a), .03 + d * math.sin(a), z) for a in [2 * math.pi * k / 20 for k in range(20)]] for z, w, d in ((.86, .04, .08), (.92, .15, .21), (1.10, .21, .28), (1.70, .23, .30), (2.20, .21, .28), (2.36, .14, .20), (2.42, .04, .08))], "tan", W, level=0)
    b.rings([[(w * math.cos(a), -.10 + w * math.sin(a), z) for a in [2 * math.pi * k / 24 for k in range(24)]] for z, w in ((.72, .04), (.77, .16), (.90, .245), (1.30, .27), (2.20, .27), (2.50, .25), (2.64, .16), (2.70, .04))], "red_dark", W, level=0)
    b.tube([(.13 * math.sin(z * 14), -.385 + .032 * abs(math.sin(z * 14)), z) for z in [.96 + .030 * k for k in range(32)]], .032, "mustard", W, 9, level=0)
    for s in (1, -1): b.ball((s * .095, -.355, 2.24), (.078, .045, .105), "white", W, 14, 9); b.ball((s * .085, -.394, 2.235), (.035, .018, .055), "ink", W, 11, 7)
    b.tube([(.15 * math.cos(a), -.345 - .035 * abs(math.sin(a)), 2.02 + .09 * math.sin(a)) for a in [math.pi + math.pi * k / 12 for k in range(13)]], .016, "ink", W, 7, level=0)
    b.turned([(.285, 0), (.29, .10), (.25, .22), (.12, .29), (.01, .30)], "navy", 26, (0, -.10, 2.42)); b.ball((0, -.42, 2.45), (.20, .19, .028), "red", W, 18, 7); b.ball((0, -.10, 2.73), .035, "red", W, 10, 7); b.shape(burst(.075, 5, .45), "mustard", front(-.385, 0, 2.56))
    b.tube([(.44, -.04, 1.70), (.70, -.16, 1.52), (.72, -.30, 1.78)], .060, "tan", W, 11, level=0); b.ball((.72, -.32, 1.88), .125, "white", W, 16, 10); b.tube([(-.44, -.04, 1.70), (-.72, -.08, 1.62), (-.84, -.14, 1.90)], .060, "tan", W, 11, level=0); b.ball((-.85, -.15, 2.02), .125, "white", W, 16, 10); b.ball((-.93, -.18, 2.15), (.035, .035, .08), "white", W, 9, 6)
    b.tube([(.72, -.33, 1.70), (.74, -.33, 2.10), (.80, -.32, 2.62), (.81, -.32, 2.70)], [.030, .032, .070, .045], "wood", W, 14, level=0)


def stadium_cart(b):
    """The mascot's cart: a baseball cap on wheels that fires hot dogs. 3 m, nose at -Y."""
    for s in (1, -1):
        for y in (-.95, .95): wheel(b, s * .66, y, .28, .20, "red", n=22); extrude(b, [(y + .38 * math.cos(math.radians(a)), .28 + .38 * math.sin(math.radians(a))) for a in range(5, 176, 17)] + [(y + .33 * math.cos(math.radians(a)), .28 + .33 * math.sin(math.radians(a))) for a in range(175, 4, -17)], s * .66 - .13, s * .66 + .13, "mustard", .015)
        b.ball((s * .40, -1.43, .62), (.10, .06, .10), GLOW, W, 16, 10); ring(b, .10, .018, "steel", (s * .40, -1.43, .62), RX(math.radians(90)), 18, 6); b.block((s * .44, 1.47, .60), (.20, .05, .12), "red", .02)
        b.tube([(s * .62, -.72, .80), (s * .58, -.42, 1.95)], .026, "white", W, 8, level=0); b.tube([(s * .62, .62, .70), (s * .58, .52, 1.95)], .026, "white", W, 8, level=0)
    b.block((0, 0, .36), (1.20, 2.86, .16), "charcoal", .04); extrude(b, [(-1.44, .36), (-1.46, .72), (-1.20, .92), (-.72, .96), (-.66, .40)], -.62, .62, "navy", .07); extrude(b, [(.0, .40), (-.02, .62), (.08, .70), (1.40, .74), (1.46, .64), (1.46, .40)], -.62, .62, "navy", .06)
    b.block((0, -1.46, .40), (1.30, .12, .13), "steel", .04); b.block((0, 1.47, .40), (1.30, .12, .13), "steel", .04); f = front(-1.462, 0, .60); b.shape(circle(.15, 22), "cream", f); b.text("D", .22, "red", raise_by(f, .004), 1)
    b.block((0, .26, .76), (1.06, .48, .14), "red", .05); b.block((0, .55, 1.06), (1.06, .13, .46), "red", .05, RX(math.radians(-8))); ring(b, .16, .016, "ink", (.26, -.42, 1.10), RX(math.radians(56)), 20, 7); b.tube([(.26, -.70, .92), (.26, -.42, 1.10)], .016, "steel", W, 7, level=0)
    # The roof is a cap
    n = 30; b.rings([[(r * math.cos(2 * math.pi * i / n), .06 + r * 1.12 * math.sin(2 * math.pi * i / n), z) for i in range(n)] for r, z in ((.70, 1.92), (.78, 1.92), (.79, 2.06), (.72, 2.26), (.52, 2.44), (.24, 2.53), (.02, 2.55))], lambda i, j: "red" if (j // 5) % 2 else "cream", W, level=0); b.ball((0, .06, 2.56), .055, "navy", W, 12, 8)
    b.rings([[(w * math.cos(math.radians(a)) * k, -.60 - d * math.sin(math.radians(a)) * k, z) for a in range(0, 181, 15)] for z, k, w, d in ((1.93, .97, .70, .70), (1.95, 1.0, .72, .72), (1.98, .97, .70, .70))], "navy", W, level=0); g = lambda x, z, o=0: (x, -.835 - o + z * .30, 2.13 + z); b.shape(burst(.13, 5, .5), "navy", raise_by(g, .012))
    # Cannon and its hot dogs
    b.block((0, 1.10, .84), (.62, .60, .20), "steel", .05); m = RX(math.radians(-38)); p = Vector((0, 1.06, 1.18)); b.turned([(.17, -.34), (.20, -.30), (.20, .34), (.24, .38), (.24, .46), (.17, .46), (.16, .20)], "leaf", 26, p, RX(math.radians(-32))); ring(b, .205, .022, "mustard", (0, 1.06, 1.18), RX(math.radians(-32)), 24, 6)
    q = RX(math.radians(-32)); at = lambda v: tuple(p + q @ Vector(v)); b.tube([at((0, 0, .30)), at((0, 0, .60))], .085, "tan", W, 14, level=0); b.ball(at((0, 0, .60)), .085, "tan", W, 14, 9, q); b.tube([at((0, 0, .5)), at((0, 0, .70))], .050, "red_dark", W, 12, level=0); b.ball(at((0, 0, .70)), .050, "red_dark", W, 12, 8)
    for s in (1, -1): b.block((s * .26, 1.08, 1.05), (.06, .20, .34), "charcoal", .02); b.tube([(s * .30 - .10, 1.30, .98), (s * .30 + .10, 1.32, .98)], .042, "red_dark", W, 10, level=0)
    for s in (1, -1): f = side(s * .6215, s, .72, .57); b.text("GO DOGS!", .17, "mustard", f, 1)


L3 = (1, 1)
for _n, _f in (("pool_slide", pool_slide), ("pool_mushroom", pool_mushroom), ("bowl_lane", bowl_lane), ("bowl_pins", bowl_pins), ("bowl_pin_big", bowl_pin_big), ("toy_castle", toy_castle), ("stadium_seats", stadium_seats), ("stadium_lights", stadium_lights)):
    PROPS[_n] = (_f, L3)
for _n, _f in (("pool_duck", pool_duck), ("pool_cabin_red", pool_cabin), ("pool_filter", pool_filter), ("bowl_return", bowl_return), ("bowl_pinsetter", bowl_pinsetter), ("bowl_shoes", bowl_shoes), ("bowl_car", bowl_car),
               ("toy_train", toy_train), ("toy_house_pink", toy_house), ("toy_jack", toy_jack), ("toy_snowman", toy_snowman), ("toy_windup", toy_windup), ("arcade_claw", arcade_claw), ("arcade_racer", arcade_racer), ("arcade_dance", arcade_dance), ("arcade_hockey", arcade_hockey), ("arcade_kart", arcade_kart),
               ("stadium_lockers", stadium_lockers), ("stadium_score", stadium_score), ("stadium_dogman", stadium_dogman), ("stadium_cart", stadium_cart)):
    PROPS[_n] = (_f, ())
PROPS["pool_cabin_teal"] = (lambda b: pool_cabin(b, "teal"), ()); PROPS["toy_house_blue"] = (lambda b: toy_house(b, "shirt_blue", "red"), ()); PROPS["toy_house_cream"] = (lambda b: toy_house(b, "cream", "maroon"), ())
for _n, _w, _c, _i, _s in (("pool", "SPLASH LAGOON", "teal", "cream", 8.0), ("bowling", "LUCKY PINS", "red", "cream", 8.0), ("toyshop", "TICK TOCK TOYS", "leaf_dark", "mustard", 8.0), ("arcade", "PIXEL PALACE", "navy", "mustard", 8.0), ("stadium", "BIG LEAGUE STADIUM", "navy", "cream", 11.0)):
    PROPS["sign_" + _n] = (lambda b, a=(_w, _c, _i, _s): shop_sign(b, *a), ())
