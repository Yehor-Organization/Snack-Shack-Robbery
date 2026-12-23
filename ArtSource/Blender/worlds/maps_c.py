"""Models for the garden centre, the piazza, the lantern street, the frontier town and the bazaar. Loaded by props.py.
Metres; the front faces -Y."""


def moved(b, first, turn=0.0, at=(0, 0, 0), size=1.0):
    """Moves everything made since vertex number `first`."""
    m = Matrix.Rotation(turn, 4, "Z")
    b.verts[first:] = [tuple(Vector(at) + m @ (Vector(v) * size)) for v in b.verts[first:]]


def spoked(b, x, y, z, r, thick, color="wood_dark", hub="ink", spokes=10):
    """A wagon wheel in the YZ plane."""
    ring(b, r - thick, thick, color, (x, y, z), AX, 30, 6)
    b.turned([(r * .10, -thick * 1.9), (r * .15, -thick * 1.4), (r * .15, thick * 1.4), (r * .10, thick * 1.9)], hub, 12, (x, y, z), AX)
    for i in range(spokes):
        a = 2 * math.pi * i / spokes
        b.tube([(x, y + r * .12 * math.cos(a), z + r * .12 * math.sin(a)), (x, y + (r - thick) * math.cos(a), z + (r - thick) * math.sin(a))], thick * .55, color, W, 5, level=0)


def wedge(points, y0, y1):
    """An outline (x, z) as two rings along Y."""
    return [[(x, y, z) for x, z in points] for y in (y0, y1)]


# ================================================================== the garden centre
def garden_mower(b):
    """Ride-on lawnmower along Y, nose at -Y."""
    for s in (1, -1):
        wheel(b, s * .43, .42, .31, .24, "mustard", n=24); wheel(b, s * .38, -.66, .20, .16, "mustard", n=20)
        for i in range(10):
            a = 2 * math.pi * (i + .5) / 10; b.block((s * .43 + (.05 if i % 2 else -.05), .42 + .295 * math.cos(a), .31 + .295 * math.sin(a)), (.13, .045, .04), "ink", .01, Matrix.Rotation(a, 4, "X"))
        extrude(b, [(.42 + .40 * math.cos(math.radians(a)), .31 + .40 * math.sin(math.radians(a))) for a in range(20, 161, 14)] + [(.42 + .36 * math.cos(math.radians(a)), .31 + .36 * math.sin(math.radians(a))) for a in range(160, 19, -14)], s * .43 - .15, s * .43 + .15, "red", .01)
        b.turned([(.05, 0), (.055, .015), (.04, .035)], GLOW, 14, (s * .16, -1.005, .60), Matrix.Rotation(math.radians(90), 4, "X"))
    extrude(b, [(-1.0, .36), (-1.02, .66), (-.90, .78), (-.22, .84), (-.20, .34)], -.26, .26, "red", .05)
    for i in range(5): b.block((0, -1.018, .40 + i * .034), (.36, .02, .016), "ink", .004)
    for s in (1, -1):
        for i in range(4): b.block((s * .262, -.72 + i * .09, .60), (.02, .035, .16), "ink", .006, Matrix.Rotation(-.25, 4, "X"))
        b.text("GNASHER", .115, "cream", side(s * .265, s, -.40 + .02, .45), 1)
    b.block((0, .06, .32), (.62, .78, .08), "charcoal", .025); b.block((0, .46, .50), (.58, .52, .30), "red", .06)
    b.block((0, .36, .70), (.42, .40, .10), "ink", .04); b.block((0, .57, .90), (.42, .09, .36), "ink", .04, Matrix.Rotation(math.radians(-10), 4, "X"))
    b.tube([(0, -.24, .82), (0, -.08, .98)], .022, "charcoal", W, 8, level=0); ring(b, .155, .016, "ink", (0, -.07, 1.0), Matrix.Rotation(math.radians(48), 4, "X"), 22, 7)
    for a in (0, 2.09, 4.19): b.tube([(0, -.07, 1.0), Vector((0, -.07, 1.0)) + Matrix.Rotation(math.radians(48), 4, "X") @ Vector((.15 * math.cos(a), .15 * math.sin(a), 0))], .009, "steel", W, 5, level=0)
    # The cutting deck, and grass that got away
    b.block((0, -.13, .165), (1.12, .56, .13), "leaf_dark", .05); b.block((.60, -.13, .17), (.20, .30, .09), "ink", .03); b.block((0, -.13, .24), (.70, .40, .06), "mustard", .02)
    for i in range(9): leaf(b, [(.70 + .05 * noise(i), -.25 + .24 * noise(i, 1), .02), (.78 + .08 * noise(i, 2), -.25 + .24 * noise(i, 1), .06 + .05 * noise(i, 3)), (.86 + .10 * noise(i), -.28 + .3 * noise(i, 4), .015)], .014, "grass" if i % 2 else "leaf")
    # Grass box
    b.block((0, 1.02, .50), (.78, .52, .60), "leaf_dark", .07); b.block((0, 1.02, .82), (.82, .56, .06), "charcoal", .02); b.text("MOW MONEY", .125, "cream", back(1.285, 0, .52), 1)
    b.tube([(-.30, 1.30, .74), (-.30, 1.36, .74), (.30, 1.36, .74), (.30, 1.30, .74)], .013, "steel", W, 7, level=0)


def gnome(b, kind="wave", coat="iris_blue", hat="red"):
    """0.95 m tall, which is far too tall for a gnome."""
    for s in (1, -1): b.ball((s * .09, -.05, .055), (.075, .12, .055), "leather", W, 14, 8); b.ball((s * .20, -.01, .40), (.075, .085, .085), coat, W, 12, 8)
    b.turned([(.13, .07), (.185, .13), (.205, .24), (.185, .36), (.13, .46), (.08, .50)], coat, 24); b.turned([(.207, .225), (.212, .23), (.210, .275), (.203, .28)], "ink", 24)
    b.block((0, -.212, .252), (.075, .02, .062), "gold", .008); b.block((0, -.220, .252), (.040, .012, .030), "ink", .004)
    b.ball((0, 0, .565), .125, "skin1", W, 20, 12)
    b.rings([[(w * math.cos(t), -.055 + d * math.sin(t), z) for t in [2 * math.pi * i / 18 for i in range(18)]] for w, d, z in ((.012, .02, .29), (.06, .075, .35), (.105, .105, .44), (.125, .095, .53), (.118, .080, .56))], "white", W, level=0)
    for s in (1, -1):
        b.ball((s * .040, -.142, .525), (.045, .025, .020), "white", W, 10, 7, Matrix.Rotation(s * .35, 4, "Y")); b.ball((s * .046, -.116, .598), (.015, .009, .018), "ink", W, 9, 6); b.ball((s * .085, -.098, .555), (.022, .015, .018), "lip1", W, 9, 6)
    b.ball((0, -.145, .560), .032, "lip1", W, 12, 8)
    b.rings([[(ox + r * math.cos(t), oy + r * math.sin(t), z) for t in [2 * math.pi * i / 22 for i in range(22)]] for r, z, ox, oy in ((.142, .625, 0, 0), (.150, .635, 0, 0), (.142, .665, 0, 0), (.105, .75, .004, .008), (.060, .85, .02, .022), (.022, .93, .048, .035), (.004, .955, .058, .038))], hat, W, level=0)
    if kind == "thief":
        b.turned([(.129, .575), (.134, .58), (.134, .620), (.129, .625)], "ink", 24)
        for s in (1, -1): b.ball((s * .046, -.131, .600), (.020, .008, .015), "white", W, 10, 7); b.ball((s * .046, -.138, .600), (.008, .005, .010), "ink", W, 7, 5)
        blob(b, (-.27, -.05, .34), .13, "tan", 5, .10, 14, 9, 1.0); b.turned([(.03, .45), (.045, .47), (.06, .50)], "tan", 12, (-.27, -.05, 0)); b.turned([(.035, .452), (.042, .458), (.038, .468)], "red_dark", 12, (-.27, -.05, 0)); b.text("SWAG", .075, "ink", front(-.190, -.27, .33), 1)
        for s, e in ((1, (.17, -.19, .26)), (-1, (-.24, -.07, .46))): b.tube([(s * .19, 0, .41), (s * .27, -.08, .36), e], .045, coat, W, 9, level=0); b.ball(e, .045, "leather", W, 10, 7)
    elif kind == "fish":
        for s, e in ((1, (.12, -.24, .33)), (-1, (-.03, -.25, .30))): b.tube([(s * .19, 0, .41), (s * .25, -.10, .32), e], .045, coat, W, 9, level=0); b.ball(e, .042, "skin1", W, 10, 7)
        rod = [(-.06, -.22, .25), (.12, -.25, .34), (.32, -.42, .52), (.44, -.58, .68)]; b.tube(rod, [.014, .012, .010, .007], "wood_dark", W, 7, level=0); b.tube([rod[-1], (.442, -.585, .10)], .004, "cream", W, 4, level=0); b.turned([(.004, .10), (.018, .08), (.016, .04), (.004, .02)], "red", 10, (.442, -.585, 0))
    else:
        b.tube([(-.19, 0, .41), (-.27, -.08, .34), (-.17, -.18, .28)], .045, coat, W, 9, level=0); b.ball((-.16, -.19, .275), .042, "skin1", W, 10, 7)
        b.tube([(.18, 0, .41), (.30, -.03, .46), (.31, -.06, .62)], .045, coat, W, 9, level=0); b.ball((.312, -.065, .665), .045, "skin1", W, 10, 7); b.tube([(.29, -.10, .67), (.27, -.12, .68)], .016, "skin1", W, 6, level=0)


def garden_bench(b, light=False):
    """Potting table along X, 2.4 x 0.9 m, top at 0.80 m. Seedlings at the back, the front is free."""
    if light:
        b.plain((0, 0, .775), (2.4, .88, .045), "wood"); b.plain((0, 0, .20), (2.3, .70, .035), "wood_dark")
        for x in (-1.1, 0, 1.1): b.plain((x, 0, .38), (.07, .78, .76), "wood_dark")
        for i in range(8): x = -1.02 + i * .29; b.turned([(.06, .80), (.09, .96)], "orange" if i % 3 else "red_dark", 6, (x, .24, 0)); b.turned([(.03, .95), (.12, 1.08), (.02, 1.20)], ("leaf", "grass", "leaf_dark")[i % 3], 5, (x, .24, 0))
        for i in range(5): b.turned([(.10, .22), (.14, .42)], "orange" if i % 2 else "teal", 6, (-.95 + i * .46, -.02, 0))
        return
    for x in (-1.1, 0, 1.1):
        for y in (-.36, .36): b.block((x, y, .37), (.07, .07, .74), "wood", .012)
        b.block((x, 0, .70), (.06, .76, .08), "wood_dark", .010)
    for i in range(6): b.block((0, -.375 + i * .15, .775), (2.40, .125, .045), "wood", .010)
    for i in range(4): b.block((0, -.27 + i * .18, .20), (2.30, .13, .035), "wood_dark", .008)
    b.block((0, .43, .85), (2.40, .035, .12), "wood_dark", .010)
    for i in range(8):
        x, r = -1.02 + i * .29, .075 + .015 * noise(i)
        b.turned([(r * .72, .798), (r, .94), (r * 1.12, .94), (r * 1.12, .97), (r * .9, .97)], "orange" if i % 3 else "red_dark", 14, (x, .24, 0)); b.turned([(r * .92, .955), (.004, .965)], "soil", 14, (x, .24, 0))
        c = ("leaf", "grass", "leaf_dark")[i % 3]
        for k in range(6):
            a = k * 1.047 + i; h = .16 + .14 * noise(i, 5); leaf(b, [(x, .24, .96), (x + .06 * math.cos(a), .24 + .06 * math.sin(a), .96 + h * .8), (x + .14 * math.cos(a), .24 + .13 * math.sin(a), .96 + h * (.6 + .5 * noise(k, i)))], .030, c)
        if i % 2: b.ball((x, .24, 1.15 + .06 * noise(i)), .042, ("red", "mustard", "cream", "lip1")[i // 2 % 4], W, 9, 6); b.tube([(x, .24, .96), (x, .24, 1.14)], .007, "leaf_dark", W, 5, level=0)
    for i in range(5):
        x = -.95 + i * .46
        for k in range(3 if i % 2 else 1): b.turned([(.10, .218 + k * .05), (.135, .40 + k * .05), (.150, .40 + k * .05), (.150, .44 + k * .05), (.125, .44 + k * .05)], "orange" if i % 2 else "teal", 16, (x, -.02, 0))
    b.block((1.0, -.10, .30), (.26, .40, .14), "mustard", .05); b.text("GROW", .09, "red_dark", front(-.3015, 1.0, .30), 1)


def garden_barrow(b):
    """Wheelbarrow full of soil and flowers, along Y, wheel at -Y."""
    wheel(b, 0, -.72, .20, .10, "red", n=20)
    top_, low = [(-.36, -.62), (.36, -.62), (.32, .42), (-.32, .42)], [(-.20, -.34), (.20, -.34), (.20, .26), (-.20, .26)]
    b.rings([[(x, y, .34) for x, y in low], [(x, y, .66) for x, y in top_], [(x * 1.05, y * 1.04, .67) for x, y in top_], [(x * .93, y * .94, .64) for x, y in top_], [(x * .9, y * .9, .58) for x, y in top_]], "leaf_dark", W, level=0)
    blob(b, (0, -.12, .60), .31, "soil", 4, .12, 16, 9, .45); blob(b, (.02, -.30, .60), .24, "soil", 9, .12, 14, 8, .5); blob(b, (0, .12, .59), .26, "soil", 2, .12, 14, 8, .45)
    for s in (1, -1):
        b.tube([(s * .06, -.72, .20), (s * .20, -.34, .32), (s * .24, .30, .40), (s * .27, .95, .62)], .020, "wood", W, 8, level=0); b.tube([(s * .27, .80, .565), (s * .272, .97, .625)], .027, "ink", W, 9, level=0)
        b.tube([(s * .24, .28, .40), (s * .25, .36, .20), (s * .25, .34, .01)], .016, "charcoal", W, 7, level=0)
    for i in range(9):
        x, y = -.22 + .44 * noise(i), -.42 + .62 * noise(i, 1); h = .84 + .14 * noise(i, 2); b.tube([(x * .8, y, .64), (x, y, h)], .007, "leaf", W, 5, level=0)
        for q in range(5): b.ball((x + .034 * math.cos(q * 1.257), y + .034 * math.sin(q * 1.257), h), .024, ("red", "mustard", "cream")[i % 3], W, 7, 5)
        b.ball((x, y - .004, h + .012), .019, "orange" if i % 3 != 1 else "brown", W, 7, 5)
        for k in (0, 1): leaf(b, [(x * .8, y, .66), (x + .07 * (1 if k else -1), y + .03, .75), (x + .12 * (1 if k else -1), y + .05, .72)], .026, "leaf")
    b.tube([(.18, .22, .62), (.24, .34, 1.12)], .015, "wood", W, 7, level=0); b.block((.245, .35, 1.14), (.14, .035, .035), "wood_dark", .012)


def banana_plant(b, light=False):
    """Jungle plant, 3.2 m tall, for the tropical house."""
    n = 6 if light else 10
    for x, y, h, t in ((0, 0, 1.55, 0), (.34, .18, 1.15, 2), (-.28, .24, .95, 4)):
        b.tube([(x, y, 0), (x * 1.05, y * 1.05, h * .5), (x * 1.15, y * 1.1, h)], [.13, .10, .06] if h > 1.2 else [.09, .07, .04], "leaf", W, n, level=0)
        for i in range(6 if h > 1.2 else 4):
            a = t + i * 2.4; l = (1.25 + .35 * noise(i, t)) * (h / 1.55) ** .6; c, s = math.cos(a), math.sin(a); up = 1.35 - .10 * i
            pts = [Vector((x * 1.15 + c * l * q, y * 1.1 + s * l * q, h - .04 + up * l * .9 * math.sin(q * 2.2) - .55 * q * q * l)) for q in ((0, .18, .5, .8, 1) if light else (0, .1, .22, .36, .5, .64, .78, .9, 1))]
            leaf(b, pts, .25 * l, ("leaf", "leaf_dark", "grass")[i % 3])
            if not light: b.tube([p + Vector((0, 0, .012)) for p in pts[:-1]], .013, "straw", W, 5, level=0)
    b.tube([(.05, -.03, 1.5), (.16, -.34, 1.72), (.18, -.50, 1.42), (.18, -.52, 1.10)], .024, "leaf_dark", W, 6, level=0)
    for j in range(3):
        for i in range(4 if light else 8):
            a = i * 2 * math.pi / (4 if light else 8) + j * .4; c, s = math.cos(a), math.sin(a); z = 1.44 - j * .13
            b.tube([(.18 + .03 * c, -.50 + .03 * s, z), (.18 + .10 * c, -.50 + .10 * s, z + .02), (.18 + .12 * c, -.50 + .12 * s, z + .11)], [.012, .024, .010], "mustard", W, 6, level=0)
    b.turned([(.004, .98), (.045, 1.04), (.05, 1.09), (.02, 1.15)], "maroon", 12, (.18, -.52, 0))


def garden_can(b):
    """A giant watering can on a plinth: you can see the shop from the motorway."""
    b.block((0, 0, .20), (3.6, 1.9, .40), "tile_b", .05); b.block((0, 0, .44), (3.3, 1.6, .10), "soil", .03)
    b.turned([(.72, .48), (.76, .52), (.74, .60), (.70, 1.30), (.73, 1.55), (.66, 1.66), (.62, 1.62)], "teal", 36, (.35, 0, 0)); b.turned([(.79, .70), (.79, .76)], "mustard", 36, (.35, 0, 0)); b.turned([(.735, 1.36), (.755, 1.38), (.755, 1.44), (.735, 1.46)], "mustard", 36, (.35, 0, 0))
    b.tube([(-.25, 0, .74), (-.70, 0, 1.05), (-1.15, 0, 1.62), (-1.42, 0, 2.02)], [.17, .13, .10, .09], "teal", W, 16, level=0)
    m = Matrix.Rotation(math.radians(-38), 4, "Y"); b.turned([(.10, -.10), (.27, .10), (.29, .13), (.27, .16), (.02, .19)], "mustard", 24, (-1.45, 0, 2.06), m)
    for i in range(16):
        a, r = i * 2.4, .23 * math.sqrt(i / 16); p = Vector((-1.45, 0, 2.06)) + m @ Vector((r * math.cos(a), r * math.sin(a), .178)); b.ball(p, .016, "ink", W, 6, 4)
    b.tube([(.35 + .60 * math.cos(t), 0, 1.62 + .62 * math.sin(t)) for t in [math.pi * i / 12 for i in range(13)]], .055, "mustard", W, 10, level=0)
    b.tube([(1.02, 0, 1.45), (1.40, 0, 1.40), (1.55, 0, 1.10), (1.40, 0, .80), (1.06, 0, .72)], .055, "mustard", W, 10, level=0)
    wrap = lambda sg: lambda x, z, o=0.0: (.35 + sg * (.728 + o) * math.sin(x / .728), -sg * (.728 + o) * math.cos(x / .728), 1.03 + z)
    for sg in (1, -1): b.text("GROW", .36, "cream", raise_by(wrap(sg), .012), 2)
    for i in range(14):
        x, y = -1.45 + 2.9 * noise(i), (-.66 if i % 2 else .66) + .12 * noise(i, 1)
        for q in range(5): b.ball((x + .06 * math.cos(q * 1.257), y + .06 * math.sin(q * 1.257), .66), .042, ("red", "cream", "mustard", "orange")[i % 4], W, 7, 5)
        b.ball((x, y, .685), .034, "brown", W, 7, 5); b.tube([(x, y, .45), (x, y, .65)], .012, "leaf_dark", W, 5, level=0); leaf(b, [(x, y, .48), (x + .10, y, .60), (x + .18, y, .55)], .035, "leaf")


def pineapple_bush(b):
    """A pineapple growing in a pot, 1.0 m tall. Very expensive."""
    b.turned([(.17, 0), (.24, .30), (.27, .30), (.27, .37), (.22, .37)], "iris_blue", 24); b.turned([(.23, .335), (.004, .35)], "soil", 24)
    for i in range(16):
        a = i * 2.4; l = .36 + .12 * noise(i); c, s = math.cos(a), math.sin(a); leaf(b, [(.03 * c, .03 * s, .34), (l * .5 * c, l * .5 * s, .60 + .10 * noise(i, 1)), (l * c, l * s, .58 + .14 * noise(i, 2)), (l * 1.35 * c, l * 1.35 * s, .44 + .1 * noise(i, 1))], .035, "leaf_dark" if i % 2 else "leaf")
    b.tube([(0, 0, .34), (0, 0, .58)], .03, "leaf_dark", W, 8, level=0)
    b.turned([(.05, .55), (.10, .59), (.115, .68), (.10, .78), (.06, .83)], "brass", 18)
    for j in range(6):
        z = .585 + j * .042; r = (.098, .113, .118, .115, .105, .085)[j]
        for i in range(9): a = 2 * math.pi * (i + j % 2 * .5) / 9; b.ball((r * math.cos(a), r * math.sin(a), z), (.032, .032, .023), "mustard", W, 6, 4)
    for i in range(12): a = i * 2.4; r = .09 + .05 * noise(i); leaf(b, [(0, 0, .82), (r * .6 * math.cos(a), r * .6 * math.sin(a), .92), (r * 1.3 * math.cos(a), r * 1.3 * math.sin(a), .96 + .08 * noise(i, 3))], .018, "leaf")


# ================================================================== the piazza
def pizza_ape(b):
    """Three-wheeled delivery van along Y, nose at -Y: 1.4 wide, 3.0 long, 2.4 tall with its slice."""
    wheel(b, 0, -.98, .24, .14, "steel", n=22)
    for s in (1, -1):
        wheel(b, s * .60, .88, .26, .16, "steel", n=22)
        b.turned([(.085, 0), (.095, .025), (.075, .05)], GLOW, 18, (s * .36, -1.375, .74), Matrix.Rotation(math.radians(90), 4, "X")); b.turned([(.105, -.02), (.110, .0), (.100, .02)], "steel", 18, (s * .36, -1.37, .74), Matrix.Rotation(math.radians(90), 4, "X"))
        b.shape([(s * y, z) for y, z in ((-.98, 1.10), (-.86, 1.56), (-.40, 1.58), (-.40, 1.10))][::s], "ink", side(s * .632, s)); b.block((s * .635, -.36, .98), (.02, .10, .03), "steel", .006); b.plain((s * .634, -.33, .80), (.006, .012, .90), "ink")
        b.tube([(s * .60, -1.02, 1.12), (s * .76, -1.10, 1.22)], .010, "steel", W, 5, level=0); b.ball((s * .80, -1.11, 1.25), (.07, .02, .05), "ink", W, 12, 7)
        b.block((s * .50, 1.42, .62), (.18, .04, .12), "red", .015); b.block((s * .66, .88, .58), (.22, .74, .05), "ink", .02)
    extrude(b, [(-1.24, .30), (-1.40, .50), (-1.36, .84), (-1.12, 1.04), (-.95, 1.62), (-.84, 1.70), (-.32, 1.72), (-.22, 1.62), (-.22, .28)], -.63, .63, "leaf", .06)
    extrude(b, [(-.98 + .34 * math.cos(math.radians(a)), .24 + .34 * math.sin(math.radians(a))) for a in range(15, 166, 15)] + [(-.98 + .29 * math.cos(math.radians(a)), .24 + .29 * math.sin(math.radians(a))) for a in range(165, 14, -15)], -.13, .13, "cream", .01)
    wind = lambda x, z, o=0.0: (x, -1.035 + z * .293 - (.012 + o) * .96, 1.33 + z)
    b.shape([(-.50, -.20), (.50, -.20), (.47, .21), (-.47, .21)], "ink", wind); b.tube([wind(-.04, -.19, .012), wind(.26, .06, .012)], .009, "steel", W, 5, level=0)
    b.block((0, -1.40, .46), (1.02, .06, .09), "cream", .025); b.block((0, -1.375, .60), (.30, .02, .08), "white", .006); b.text("CIAO 1", .062, "ink", front(-1.387, 0, .60), 1)
    # Cargo box in the national colours
    b.block((0, .62, .42), (1.10, 1.62, .12), "ink", .03); b.block((0, .62, .96), (1.36, 1.60, .98), "cream", .05)
    for s in (1, -1):
        g = side(s * .683, s, .62, 0)
        b.shape([(-.78, .50), (.78, .50), (.78, .60), (-.78, .60)], "red", g); b.shape([(-.78, .62), (.78, .62), (.78, .66), (-.78, .66)], "leaf", g); b.text("PIZZA", .46, "red", lambda x, z, g=g: g(x, 1.10 + z, .002), 1); b.text("IN A HURRY", .17, "leaf_dark", lambda x, z, g=g: g(x, .78 + z, .002), 1)
    b.plain((0, 1.424, .96), (.012, .008, .86), "ink"); b.block((.10, 1.435, .96), (.03, .03, .16), "steel", .008); b.block((-.10, 1.435, .96), (.03, .03, .16), "steel", .008)
    # The slice on the roof
    b.tube([(0, .62, 1.44), (0, .62, 1.62)], .05, "charcoal", W, 10, level=0)
    extrude(b, [(-.52, 1.98), (.86, 1.58), (.86, 2.38)], -.07, .07, "mustard", .03); extrude(b, [(.84, 1.52), (1.00, 1.56), (1.03, 1.98), (1.00, 2.40), (.84, 2.44)], -.12, .12, "tan", .05)
    for s in (1, -1):
        for y, z, r in ((.60, 2.12, .13), (.62, 1.80, .11), (.18, 1.96, .10)): b.turned([(r, -.012), (r * .9, .012), (.004, .014)], "red", 16, (s * .072, y, z), Matrix.Rotation(math.radians(90 * s), 4, "Y"))
        for y, z in ((.40, 2.03), (.42, 1.82), (.70, 1.96)): b.ball((s * .078, y, z), (.010, .035, .022), "leaf_dark", W, 8, 5)


def pizza_oven(b):
    """Wood oven, 2.1 m square and 2.9 m tall. The mouth faces -Y."""
    b.block((0, .05, .44), (2.1, 1.9, .88), "tan", .05)
    for j in range(5):
        for i in range(7):
            x = -.96 + (i + (.5 if j % 2 else 0)) * .30
            if abs(x) < .93 and not (abs(x) < .56 and j < 4): b.block((x, -.905, .10 + j * .165), (.27, .03, .14), "red_dark" if (i * 3 + j) % 4 else "orange", .012)
    b.shape([(-.46, .06), (.46, .06), (.46, .44)] + [(.46 * math.cos(a), .44 + .24 * math.sin(a)) for a in [math.pi * k / 10 for k in range(1, 10)]] + [(-.46, .44)], "ink", front(-.906))
    for i in range(9):
        x, z = ((-.30, .16), (-.10, .16), (.10, .16), (.30, .16), (-.20, .33), (0, .33), (.20, .33), (-.10, .50), (.10, .50))[i]; b.turned([(.085, -.92), (.092, -.90), (.092, -.70), (.085, -.68)], "brown", 12, (x, 0, z), AY @ Matrix.Rotation(math.pi, 4, "X")); b.shape(circle(.070, 12), "tan", front(-.9215, x, z)); b.shape(circle(.030, 10), "card_dark", front(-.9225, x, z))
    b.block((0, -.10, .92), (2.24, 2.24, .09), "grey", .03)
    b.turned([(1.0, .955), (1.02, 1.0), (.98, 1.30), (.82, 1.62), (.55, 1.84), (.25, 1.94), (.004, 1.96)], "cream", 40, (0, .08, 0)); b.turned([(1.03, .96), (1.05, .98), (1.05, 1.05), (1.02, 1.07)], "red_dark", 40, (0, .08, 0))
    # The mouth: a short brick tunnel
    arch = lambda r, h: [(r, .96), (r, h)] + [(r * math.cos(a), h + r * math.sin(a)) for a in [math.pi * k / 14 for k in range(1, 14)]] + [(-r, h), (-r, .96)]
    b.rings(wedge(arch(.56, 1.10), -1.06, -.40), "red_dark", W, level=0)
    for k in range(15):
        a = math.pi * k / 14; b.block((.49 * math.cos(a), -1.075, 1.10 + .49 * math.sin(a)), (.15, .06, .088), "orange" if k % 2 else "tan", .015, Matrix.Rotation(-a, 4, "Y"))
    b.shape(arch(.41, 1.10), "ink", front(-1.064))
    for x, h, c, y in ((-.22, .30, "orange", -1.067), (-.08, .40, "red", -1.067), (.10, .34, "orange", -1.067), (.24, .24, "red", -1.067), (-.16, .20, GLOW, -1.071), (.0, .27, GLOW, -1.071), (.15, .22, GLOW, -1.071)): b.shape([(x - .10, 0), (x + .10, 0), (x + .085, h * .4), (x + .02, h), (x - .075, h * .45)], c, front(y, 0, .97))
    b.block((0, .42, 2.28), (.46, .46, .95), "tan", .03); b.block((0, .42, 2.78), (.58, .58, .09), "red_dark", .025); b.block((0, .42, 2.86), (.36, .36, .10), "ink", .02)
    # A pizza on its way in, and the peel
    b.block((.72, -1.10, .975), (.34, .34, .02), "wood", .006); b.tube([(.72, -.94, .985), (.98, .70, 1.0)], .016, "wood", W, 7, level=0); b.turned([(.15, .985), (.155, 1.0), (.14, 1.008)], "tan", 22, (.72, -1.10, 0)); b.shape(circle(.135, 22, .72, -1.10), "mustard", top(1.0095))
    for i in range(6): b.shape(circle(.024, 10, .72 + .08 * math.cos(i * 1.05), -1.10 + .08 * math.sin(i * 1.05)), "red", top(1.0110))
    b.turned([(.06, .965), (.075, 1.0), (.075, 1.12), (.03, 1.18), (.03, 1.24)], "leaf_dark", 16, (-.86, -.98, 0)); b.turned([(.05, .965), (.06, 1.05), (.055, 1.10)], "red", 16, (-.70, -1.04, 0))


def cafe_table(b, cloth="red"):
    """Small round table with a chair at each end, 2.1 m along X."""
    b.turned([(.26, 0), (.26, .025), (.05, .05), (.035, .10), (.035, .70)], "charcoal", 18)
    b.turned([(.475, .50), (.455, .62), (.450, .735), (.435, .752), (.29, .755), (.15, .756), (.004, .757)], lambda r, k: cloth if (r + k // 2) % 2 else "cream", 32)
    b.turned([(.15, .757), (.165, .768), (.150, .772)], "tan", 22, (.12, -.06, 0)); b.shape(circle(.145, 22, .12, -.06), "mustard", top(.7735))
    for i in range(6): b.shape(circle(.024, 9, .12 + .09 * math.cos(i * 1.05), -.06 + .09 * math.sin(i * 1.05)), "red", top(.7745))
    b.turned([(.045, .757), (.05, .77), (.05, .90), (.018, .97), (.018, 1.03)], "leaf_dark", 14, (-.16, .10, 0)); b.turned([(.013, 1.03), (.013, 1.12)], "cream", 9, (-.16, .10, 0)); b.ball((-.16, .10, 1.145), (.011, .011, .026), GLOW, W, 7, 6)
    for x, y in ((-.20, -.16), (.26, .20)): b.turned([(.032, .758), (.004, .762), (.004, .82), (.034, .86), (.036, .92), (.030, .92)], "maroon", 12, (x, y, 0))
    for s in (1, -1): v = len(b.verts); chair(b, "leaf_dark" if cloth == "red" else "red_dark"); moved(b, v, -s * math.pi / 2, (s * .78, 0, 0))


def pizza_tower(b):
    """The leaning tower of pizza, 17 m tall. It leans towards +X."""
    b.block((0, 0, .20), (6.4, 6.4, .40), "tile_b", .08)
    lean = Matrix.Rotation(math.radians(5.5), 4, "Y"); b.post = lambda v: tuple(lean @ Vector(v))
    b.turned([(2.5, .1), (2.5, .7), (2.35, .8), (2.35, 3.3), (2.6, 3.45), (2.6, 3.65), (2.3, 3.7)], "white", 36)
    for i in range(12):
        a = 2 * math.pi * i / 12; m = Matrix.Rotation(a, 4, "Z"); f = lambda x, z, o=0.0, m=m: tuple(m @ Vector((x, -2.365 - o, z)))
        b.shape([(-.36, .85), (.36, .85), (.36, 2.3)] + [(.36 * math.cos(q), 2.3 + .36 * math.sin(q)) for q in [math.pi * k / 6 for k in range(1, 6)]] + [(-.36, 2.3)], "wood_dark" if i == 0 else "tile_b", f)
    for j in range(5):
        z = 3.65 + j * 2.15
        b.turned([(1.75, z), (1.75, z + 1.85), (2.45, z + 1.95), (2.5, z + 2.02), (2.5, z + 2.12), (1.75, z + 2.16)], "cream" if j % 2 else "white", 32)
        for i in range(14):
            a = 2 * math.pi * (i + .5 * (j % 2)) / 14; x, y = 2.2 * math.cos(a), 2.2 * math.sin(a); b.tube([(x, y, z), (x, y, z + 1.72)], .095, "white", W, 7, level=0); b.turned([(.13, z + 1.70), (.21, z + 1.75), (.21, z + 1.87)], "tile_b", 4, (x, y, 0))
        for i in range(7): a = 2 * math.pi * i / 7; m = Matrix.Rotation(a, 4, "Z"); b.shape([(-.24, .1), (.24, .1), (.24, 1.2), (0, 1.5), (-.24, 1.2)], "charcoal", lambda x, h, o=0.0, m=m, z=z: tuple(m @ Vector((x, -1.765 - o, z + h))))
    z = 14.4; b.turned([(1.55, z), (1.55, z + 1.7), (1.7, z + 1.8)], "white", 30)
    for i in range(6): a = 2 * math.pi * i / 6; m = Matrix.Rotation(a, 4, "Z"); b.shape([(-.30, .2), (.30, .2), (.30, 1.2), (0, 1.5), (-.30, 1.2)], "ink", lambda x, h, o=0.0, m=m: tuple(m @ Vector((x, -1.565 - o, z + h))))
    # The roof is a pizza, of course
    b.turned([(2.1, z + 1.8), (2.35, z + 1.88), (2.4, z + 2.02), (2.25, z + 2.12), (2.1, z + 2.08)], "tan", 36); b.turned([(2.12, z + 2.02), (2.05, z + 2.12), (.004, z + 2.2)], "mustard", 36)
    for i in range(11): a = 2 * math.pi * i / 11; l = .25 + .5 * noise(i); b.tube([(2.2 * math.cos(a), 2.2 * math.sin(a), z + 2.10), (2.42 * math.cos(a), 2.42 * math.sin(a), z + 2.02), (2.45 * math.cos(a), 2.45 * math.sin(a), z + 1.9 - l)], [.16, .14, .07], "mustard", W, 8, level=0)
    for i in range(9): a, r = i * 2.4, 1.7 * math.sqrt((i + .5) / 9); b.turned([(.32, 0), (.30, .07), (.004, .08)], "red", 14, (r * math.cos(a), r * math.sin(a), z + 2.14))
    b.tube([(0, 0, z + 2.1), (0, 0, z + 3.6)], .05, "charcoal", W, 7, level=0); b.block((.42, 0, z + 3.25), (.8, .03, .5), "leaf", .01); b.block((.55, 0, z + 3.25), (.28, .036, .5), "white", .01); b.block((.82, 0, z + 3.25), (.27, .036, .5), "red", .01)
    b.post = None


def cypress(b, light=False):
    """A slim tree, 6.4 m tall."""
    b.tube([(0, 0, 0), (0, 0, .8)], .12, "brown", W, 7, level=0); n, m = (8, 7) if light else (20, 17)
    rs = []
    for j in range(m):
        t = j / (m - 1); r = .78 * (math.sin(math.pi * (.06 + .94 * t)) ** .55) * (1 - .55 * t) + .02
        rs.append([(r * (1 + .26 * (noise(i * 3 + j * 17) - .5)) * math.cos(2 * math.pi * (i + j % 2 * .5) / n), r * (1 + .26 * (noise(i * 3 + j * 17) - .5)) * math.sin(2 * math.pi * (i + j % 2 * .5) / n), .45 + 5.95 * t) for i in range(n)])
    b.rings(rs, lambda r, k: "leaf" if (k * 5 + r * 3) % 7 == 0 else "leaf_dark", W, level=0)


def washing_line(b):
    """6 m of laundry along X, hung at 4 m between two houses."""
    at = lambda x: 4.0 - .28 * (1 - (x / 3) ** 2); b.tube([(-3 + i * .375, 0, at(-3 + i * .375)) for i in range(17)], .010, "cream", W, 5, level=0)
    shirt = [(-.14, 0), (.14, 0), (.36, -.20), (.27, -.33), (.18, -.25), (.18, -.72), (-.18, -.72), (-.18, -.25), (-.27, -.33), (-.36, -.20)]
    pants = [(-.20, 0), (.20, 0), (.25, -.85), (.05, -.85), (0, -.30), (-.05, -.85), (-.25, -.85)]; sheet_ = [(-.55, 0), (.55, 0), (.53, -1.05), (.18, -1.02), (-.20, -1.08), (-.54, -1.04)]; boxers = [(-.22, 0), (.22, 0), (.27, -.38), (.03, -.38), (0, -.22), (-.03, -.38), (-.27, -.38)]
    for x, s, c in ((-2.45, shirt, "white"), (-1.75, pants, "denim"), (-.85, sheet_, "cream"), (.12, boxers, "red"), (.78, shirt, "teal"), (1.62, sheet_, "mustard"), (2.50, pants, "maroon")):
        z = at(x) + .01
        for g in (front(-.012, x, z), back(.012, x, z)): b.shape(s, c, g)
        b.raw([(x + (px if q < 0 else px), q * .012, z + pz) for px, pz in s for q in (-1, 1)], [(2 * i, 2 * i + 1, (2 * i + 3) % (2 * len(s)), (2 * i + 2) % (2 * len(s)))[::-1] for i in range(len(s))], [c] * len(s), W)
        for px in (-.12, .12): b.block((x + px, 0, z + .02), (.022, .05, .09), "wood", .006)
    for i in range(3):
        for g in (front(-.0135, .12, at(.12)), back(.0135, .12, at(.12))): b.shape(circle(.030, 9, -.13 + i * .13, -.12), "cream", g)


# ================================================================== the lantern street
def rickshaw(b):
    """Pedal rickshaw along Y, front wheel at -Y, 2.7 m long."""
    ring(b, .32, .022, "ink", (0, -1.10, .345), AX, 30, 7); ring(b, .296, .012, "steel", (0, -1.10, .345), AX, 30, 5)
    for i in range(12): a = 2 * math.pi * i / 12; b.tube([(0, -1.10, .345), (0, -1.10 + .29 * math.cos(a), .345 + .29 * math.sin(a))], .004, "steel", W, 4, level=0)
    b.turned([(.025, -.07), (.025, .07)], "steel", 10, (0, -1.10, .345), AX)
    for s in (1, -1):
        spoked(b, s * .60, .55, .40, .40, .030, "red_dark", "gold", 12)
        b.tube([(s * .04, -.98, .82), (s * .06, -1.05, .58), (s * .06, -1.10, .345)], .016, "teal", W, 7, level=0); b.tube([(0, -.90, 1.02), (s * .20, -.90, 1.06), (s * .33, -.72, 1.03)], .013, "steel", W, 7, level=0); b.tube([(s * .30, -.76, 1.035), (s * .335, -.62, 1.02)], .021, "ink", W, 8, level=0)
        b.tube([(s * .03, -.30, .34), (s * .30, .10, .42), (s * .46, .60, .46)], .022, "teal", W, 8, level=0); b.tube([(s * .06, -.32, .34), (s * .09, -.32 - s * .12, .34 - s * .13)], .012, "steel", W, 6, level=0); b.block((s * .15, -.32 - s * .12, .34 - s * .13), (.11, .07, .025), "ink", .007)
        # Mudguards and arm rests
        extrude(b, [(.55 + .50 * math.cos(math.radians(a)), .40 + .50 * math.sin(math.radians(a))) for a in range(20, 161, 14)] + [(.55 + .47 * math.cos(math.radians(a)), .40 + .47 * math.sin(math.radians(a))) for a in range(160, 19, -14)], s * .60 - .07, s * .60 + .07, "red", .008)
        b.block((s * .47, .55, .98), (.07, .58, .30), "red", .03); b.block((s * .47, .53, 1.15), (.10, .62, .05), "gold", .02)
        b.tube([(s * .50, .26, 1.12), (s * .62, .20, 1.30), (s * .62, .20, 1.42)], .010, "ink", W, 6, level=0); b.turned([(.03, -.24), (.085, -.20), (.10, -.11), (.085, -.02), (.03, .02)], GLOW, 14, (s * .62, .20, 1.40)); b.turned([(.035, -.255), (.04, -.23)], "ink", 12, (s * .62, .20, 1.40)); b.turned([(.04, .01), (.035, .035)], "ink", 12, (s * .62, .20, 1.40))
    b.turned([(.11, -.006), (.11, .006)], "charcoal", 20, (.055, -.32, .34), AX)
    for p, q in (((0, -.92, .86), (0, -.32, .34)), ((0, -.93, .92), (0, -.22, .74)), ((0, -.32, .34), (0, -.20, .90))): b.tube([p, q], .022, "teal", W, 8, level=0)
    b.tube([(0, -.90, 1.03), (0, -.98, .80)], .026, "teal", W, 9, level=0); b.block((0, -.18, .93), (.20, .30, .07), "leather", .03)
    b.tube([(0, -.98, .90), (0, -1.12, .92)], .012, "steel", W, 6, level=0); b.turned([(.055, 0), (.06, .03), (.04, .07)], GLOW, 14, (0, -1.13, .92), Matrix.Rotation(math.radians(90), 4, "X"))
    # The seat for two, and its hood
    b.block((0, .56, .62), (1.02, .72, .26), "red", .05); b.block((0, .50, .80), (.86, .56, .13), "mustard", .05); b.block((0, .86, 1.10), (.88, .13, .56), "mustard", .05, Matrix.Rotation(math.radians(-10), 4, "X")); b.block((0, .12, .44), (.90, .34, .05), "wood", .015)
    pts = [(.42 + .66 * math.cos(math.radians(a)), 1.20 + .74 * math.sin(math.radians(a))) for a in range(-18, 129, 12)]
    extrude(b, pts + [(.42 + .62 * math.cos(math.radians(a)), 1.20 + .70 * math.sin(math.radians(a))) for a in range(126, -19, -12)], -.55, .55, "maroon", .006)
    for i in (0, 4, 8, 12): b.tube([(-.555, pts[i][0], pts[i][1] + .008), (.555, pts[i][0], pts[i][1] + .008)], .018, "gold", W, 6, level=0)
    for s in (1, -1): b.shape([(s * y, z) for y, z in [(.42, 1.20)] + pts][::s], "red_dark", side(s * .545, s)); b.shape([(s * y, z) for y, z in [(.42, 1.20)] + pts][::-s], "red_dark", lambda y, z, o=0.0, s=s: (s * (.538 - o), s * y, z))
    b.text("NO HURRY", .17, "gold", lambda x, z, o=0: (-x, 1.093 + o + .02 - abs(z) * .02, 1.28 + z), 1)


def lantern_row(b, light=False):
    """6 m of paper lanterns along X, hung at 3.7 m between two walls."""
    pts = [(-3 + 6 * t, 0, 3.7 - .40 * (1 - (2 * t - 1) ** 2)) for t in [i / 14 for i in range(15)]]; b.tube(pts, .010, "ink", W, 4, level=0); n = 8 if light else 16
    for i, p in enumerate(pts[1::2]):
        c, k = ("red", GLOW, "orange")[i % 3], 1.15 if i % 2 else .92; o = (p[0], 0, p[2])
        prof = [(.05, -.44), (.13, -.40), (.18, -.32), (.19, -.25), (.18, -.18), (.13, -.10), (.05, -.06)]
        if not light: prof = [q for i_, (r, z) in enumerate(prof) for q in ((r, z), (r * .94, z + .022))][:-1]
        b.turned([(r * k, z * k) for r, z in prof], c, n, o); b.turned([(.055 * k, -.47 * k), (.055 * k, -.43 * k)], "ink", n, o); b.turned([(.055 * k, -.07 * k), (.055 * k, -.03 * k)], "ink", n, o)
        if not light: b.tube([(p[0], 0, p[2] - .47 * k), (p[0], 0, p[2] - .62 * k)], .010, "gold", W, 5, level=0); b.tube([(p[0], 0, p[2]), (p[0], 0, p[2] - .05)], .006, "ink", W, 4, level=0)


def big_lantern(b, words="SUSHI"):
    """A shop's own lantern, 0.8 m wide. It hangs from y = 0 down to -1.25."""
    b.tube([(0, 0, 0), (0, 0, -.14)], .012, "ink", W, 6, level=0); b.turned([(.17, -.22), (.18, -.20), (.18, -.13), (.16, -.12)], "ink", 24)
    prof = [(.17, -1.10), (.30, -1.04), (.38, -.92), (.41, -.78), (.41, -.60), (.38, -.44), (.30, -.30), (.17, -.22)]
    b.turned([q for (r, z) in prof for q in ((r, z), (r * .965, z + .035))][:-1], "red", 28); b.turned([(.16, -1.19), (.18, -1.18), (.18, -1.10), (.17, -1.08)], "ink", 24); b.turned([(.12, -1.195), (.13, -1.19)], GLOW, 18); b.tube([(0, 0, -1.19), (0, 0, -1.36)], .022, "gold", W, 8, level=0)
    for sg in (1, -1):
        for i, ch in enumerate(words): b.text(ch, .165, "cream", lambda x, z, o=0, sg=sg, i=i: (sg * .42 * math.sin(x / .42), -sg * ((.418, .420, .420, .419, .408)[i] + o) * math.cos(x / .42), -.45 - i * .118 + z), 1)


def sushi_belt(b):
    """A piece of the running belt, 3.6 m along X. Guests at -Y put their elbows at 0.95 m; the belt is behind."""
    b.block((0, .04, .45), (3.56, .80, .90), "wood_dark", .02); b.block((0, -.02, .92), (3.62, .98, .06), "wood", .015); b.plain((0, -.365, .06), (3.50, .02, .12), "ink")
    for i in range(9): b.block((-1.6 + i * .4, -.372, .50), (.33, .025, .66), "maroon" if i % 2 else "red_dark", .010)
    b.block((0, .26, .98), (3.60, .36, .07), "steel", .015); b.plain((0, .26, 1.017), (3.58, .28, .006), "ink")
    for i in range(24): b.plain((-1.72 + i * .15, .26, 1.021), (.008, .27, .004), "charcoal")
    b.tube([(-1.76, .44, 1.02), (-1.76, .44, 1.42), (1.76, .44, 1.42), (1.76, .44, 1.02)], .016, "steel", W, 7, level=0); b.block((0, .40, 1.43), (3.56, .26, .02), "glass", .006)
    for i in range(8):
        x = -1.54 + i * .44; c = ("red", "white", "teal", "mustard")[i % 4]; b.turned([(.055, 1.022), (.06, 1.03), (.115, 1.05), (.12, 1.058), (.105, 1.054), (.004, 1.045)], c, 16, (x, .26, 0))
        if i % 4 == 3: b.turned([(.04, 1.05), (.055, 1.06), (.06, 1.11), (.052, 1.11), (.004, 1.10)], "leaf_dark", 14, (x, .26, 0)); continue
        for s in (1, -1):
            if i % 2: b.turned([(.036, 1.05), (.038, 1.056), (.038, 1.095), (.034, 1.10)], "ink", 12, (x + s * .042, .26, 0)); b.turned([(.028, 1.0995), (.004, 1.1035)], "white", 12, (x + s * .042, .26, 0)); b.ball((x + s * .042, .26, 1.103), (.012, .012, .006), "orange" if i % 3 else "leaf", W, 7, 4)
            else: b.block((x + s * .036, .26, 1.070), (.046, .12, .038), "white", .015); b.block((x + s * .036, .26, 1.095), (.050, .135, .018), ("orange", "red", "lip1")[i // 2 % 3], .008)
    for x in (-.88, .88): b.turned([(.026, .95), (.03, .96), (.03, 1.03), (.012, 1.05)], "ink", 12, (x, .02, 0)); b.turned([(.035, .95), (.04, 1.02), (.036, 1.02)], "red", 12, (x + .10, .03, 0)); [b.tube([(x + .10 + .008 * k, .03, .96), (x + .10 + .022 * k, .03 + .01 * k, 1.13)], .004, "wood", W, 4, level=0) for k in (-1, 0, 1)]


def torii(b):
    """Shrine gate, 5 m wide and 4 m tall. You walk through along Y."""
    for s in (1, -1):
        b.tube([(s * 1.72, 0, 0), (s * 1.58, 0, 3.45)], [.19, .16], "red", W, 18, level=0); b.turned([(.27, 0), (.27, .30), (.22, .38)], "ink", 20, (s * 1.71, 0, 0)); b.block((s * 1.61, 0, 2.62), (.52, .16, .10), "ink", .03)
    b.block((0, 0, 2.80), (4.25, .20, .26), "red", .04)
    n = 13
    for z, h, d, w, c in ((3.46, .20, .34, 2.30, "red"), (3.67, .20, .48, 2.55, "ink")):
        rs = []
        for i in range(n):
            t = -1 + 2 * i / (n - 1); x, up = t * w, .26 * t * t; rs.append([(x, -d / 2, z + up), (x + .06 * t, -d / 2, z + h + up), (x + .06 * t, d / 2, z + h + up), (x, d / 2, z + up)])
        b.rings(rs, c, W, level=0)
    b.block((0, 0, 3.18), (.62, .26, .52), "gold", .04); b.block((0, 0, 3.18), (.50, .30, .40), "ink", .02)
    for g in (front(-.153, 0, 3.18), back(.153, 0, 3.18)): b.text("YUM", .20, "gold", g, 1)
    b.tube([(-1.45 + 2.9 * t, 0, 2.55 - .30 * 4 * t * (1 - t)) for t in [i / 16 for i in range(17)]], [.05 + .045 * math.sin(math.pi * i / 16) for i in range(17)], "straw", W, 10, level=0)
    for x, z in ((-.80, 2.27), (0, 2.13), (.80, 2.27)):
        for g in (front(-.10, x, z), back(.10, x, z)): b.shape([(-.09, .10), (.03, .10), (.03, -.04), (.11, -.04), (.11, -.20), (.19, -.20), (.13, -.40), (.01, -.24), (.03, -.24), (-.07, -.08), (-.09, -.08)], "white", g)


def stone_lantern(b):
    """1.7 m tall."""
    q = Matrix.Rotation(math.pi / 6, 4, "Z")
    b.turned([(.36, 0), (.36, .12), (.28, .20), (.15, .26), (.13, .34), (.13, .78), (.16, .84), (.30, .92), (.32, .98), (.32, 1.04)], "grey", 24); b.turned([(.20, 1.04), (.20, 1.32)], "grey", 6, (0, 0, 0), q); b.turned([(.17, 1.05), (.17, 1.31)], GLOW, 6, (0, 0, 0), q)
    for i in range(6): a = i * math.pi / 3; m = Matrix.Rotation(a, 4, "Z"); b.shape([(-.055, -.09), (.055, -.09), (.055, .09), (-.055, .09)], GLOW, lambda x, z, o=0.0, m=m: tuple(m @ Vector((x, -.1745 - .004 - o, 1.18 + z))))
    b.turned([(.42, 1.32), (.46, 1.36), (.26, 1.48), (.12, 1.56), (.05, 1.57), (.09, 1.62), (.08, 1.69), (.01, 1.76)], "steel", 6, (0, 0, 0), q)
    for i in range(4): blob(b, (.24 * math.cos(i * 1.9), .24 * math.sin(i * 1.9), .16 + .02 * i), .07, "leaf", i, .2, 8, 5, .5)


def lucky_cat(b):
    """A waving cat as big as a person, 2.3 m tall."""
    b.turned([(.86, 0), (.90, .04), (.90, .22), (.84, .27)], "red", 36); b.turned([(.905, .09), (.91, .10), (.91, .15), (.905, .16)], "gold", 36)
    b.turned([(.50, .27), (.66, .36), (.70, .62), (.62, .98), (.46, 1.28), (.40, 1.36)], "white", 32); b.ball((0, -.05, 1.68), (.56, .50, .46), "white", W, 30, 18)
    b.turned([(.43, 1.24), (.475, 1.26), (.475, 1.34), (.43, 1.36)], "red", 32); b.ball((0, -.47, 1.24), .10, "gold", W, 16, 10); b.block((0, -.565, 1.22), (.11, .02, .018), "ink", .005)
    for s in (1, -1):
        for k, c, o in ((1, "white", 0), (.62, "lip1", -.035)): b.rings([[(s * (.33 + dx * .19 * k * q), -.05 + o + dy * .10 * k * q, z) for dx, dy in ((1, 0), (0, 1), (-1, 0), (0, -1))][::s] for z, q in ((1.93, 1), (2.10 + .07 * k, .55), (2.14 + .15 * k, .04))], c, W, level=0)
        b.tube([(s * (.10 + .20 * t), -.548 + .055 * t * t, 1.74 + .05 * math.sin(math.pi * t)) for t in (0, .25, .5, .75, 1)], .016, "ink", W, 6, level=0); b.ball((s * .33, -.44, 1.60), (.075, .05, .045), "lip1", W, 12, 7)
        for k in (0, 1): b.tube([(s * .30, -.475, 1.62 - k * .06), (s * .66, -.47, 1.66 - k * .10)], .007, "ink", W, 4, level=0)
        b.ball((s * .34, -.50, .36), (.20, .26, .12), "white", W, 16, 9); [b.tube([(s * .34 + k * .06, -.735, .32), (s * .34 + k * .06, -.748, .38)], .008, "ink", W, 4, level=0) for k in (-1, 1)]
        b.tube([(s * .02, -.558, 1.565), (s * .07, -.552, 1.535), (s * .12, -.538, 1.560)], .010, "ink", W, 5, level=0)
    b.ball((0, -.560, 1.61), (.035, .022, .024), "red", W, 10, 7)
    b.tube([(.50, -.08, 1.02), (.76, -.14, 1.22), (.80, -.18, 1.62), (.78, -.22, 1.92)], [.16, .15, .13, .13], "white", W, 14, level=0); b.ball((.78, -.24, 2.02), (.17, .15, .17), "white", W, 16, 10); b.ball((.78, -.375, 2.02), (.06, .02, .05), "lip1", W, 10, 6); [b.ball((.78 + .085 * math.cos(q), -.355, 2.03 + .10 * math.sin(q)), .028, "lip1", W, 8, 5) for q in (.6, 1.57, 2.54)]
    b.tube([(-.52, -.10, 1.0), (-.60, -.38, .92), (-.34, -.60, .86)], [.15, .14, .12], "white", W, 14, level=0); b.ball((-.28, -.63, .86), .13, "white", W, 14, 9)
    m = Matrix.Rotation(math.radians(90), 4, "X"); b.turned([(.29, -.03), (.31, 0), (.29, .03)], "gold", 28, (0, -.74, .80), m); b.shape(circle(.245, 26), "brass", front(-.7715, 0, .80)); b.text("LUCK", .17, "gold", front(-.7735, 0, .80), 1)
    b.tube([(.35, .52, .45), (.55, .74, .60), (.52, .72, .92)], [.10, .10, .08], "orange", W, 12, level=0)


def cherry_tree(b, light=False):
    """Blossom tree, 4.6 m tall and wide."""
    n, m = (8, 6) if light else (17, 11)
    b.tube([(0, 0, 0), (.14, .03, .8), (-.04, .0, 1.6), (.10, .04, 2.4)], [.20, .15, .13, .10], "hair_dark", W, 6 if light else 11, level=0)
    for x, y, z in ((1.25, .2, 2.75), (-1.35, .35, 2.7), (.1, -1.2, 2.85), (-.2, 1.2, 2.9)): b.tube([(.0, .02, 1.5), (x * .45, y * .45, 2.05), (x, y, z)], [.09, .07, .04], "hair_dark", W, 5 if light else 8, level=0)
    for i, (x, y, z, r) in enumerate(((.05, 0, 3.45, 1.10), (1.35, .2, 2.95, .85), (-1.45, .35, 2.9, .88), (.1, -1.25, 3.0, .85), (-.2, 1.25, 3.1, .85), (.75, -.8, 3.45, .70), (-.8, -.7, 3.45, .75))): crown(b, (x, y, z), r, ("lip1", "skin1", "lip1")[i % 3], i * 11, .13, n, m, .72)
    if not light:
        for i in range(34): a, r = i * 2.4, .4 + 1.9 * noise(i); b.shape(circle(.045, 5, r * math.cos(a), r * math.sin(a)), "skin1" if i % 2 else "lip1", top(.034))


def noodle_stall(b):
    """A cook's cart along X, 2.5 x 1.3 m with a roof. Counter at 0.98 m, guests at -Y."""
    b.block((0, 0, .60), (2.4, .96, .70), "wood_dark", .03); b.block((0, -.03, .95), (2.5, 1.12, .06), "wood", .015)
    for i in range(8): b.plain((-1.05 + i * .30, -.485, .60), (.24, .012, .58), "wood" if i % 2 else "tan")
    for s in (1, -1):
        spoked(b, s * 1.26, .10, .36, .36, .030, "wood", "ink", 10); b.block((s * .95, -.36, .13), (.08, .08, .26), "ink", .015)
        for y in (-.50, .50): b.block((s * 1.16, y, 1.62), (.07, .07, 1.34), "red_dark", .012)
    for sg in (1, -1): b.rings([[(x, sg * -.02, 2.72), (x, sg * .82, 2.24), (x, sg * .82, 2.18), (x, sg * -.02, 2.65)] for x in (-1.42, 1.42)], "navy", W, level=0); [b.tube([(x, sg * .0, 2.735), (x, sg * .80, 2.265)], .022, "navy_dark", W, 5, level=0) for x in [-1.4 + .35 * k for k in range(9)]]
    b.tube([(-1.46, 0, 2.74), (1.46, 0, 2.74)], .05, "ink", W, 9, level=0)
    b.tube([(-1.16, -.52, 2.14), (1.16, -.52, 2.14)], .018, "wood", W, 7, level=0)
    for i in range(5):
        x = -.92 + i * .46
        for g in (front(-.532, x), back(-.508, x)): b.shape([(-.215, 1.72 + .02 * (i % 2)), (.215, 1.73), (.215, 2.15), (-.215, 2.15)], "red", g)
    b.text("NOODLES", .34, "cream", front(-.536, 0, 1.93), 1)
    for x, c in ((-.70, "steel"), (-.12, "steel")): b.turned([(.20, .98), (.22, 1.0), (.22, 1.24), (.235, 1.25), (.205, 1.25), (.20, 1.20)], c, 24, (x, .22, 0)); b.shape(circle(.205, 24, x, .22), "orange" if x < -.5 else "tan", top(1.215)); [b.tube([(x + q * .22, .22, 1.17), (x + q * .30, .22, 1.19), (x + q * .30, .22, 1.13), (x + q * .22, .22, 1.12)], .010, "ink", W, 5, level=0) for q in (1, -1)]
    for i in range(4): b.tube([(-.12 + .10 * math.cos(i * 1.6), .22 + .10 * math.sin(i * 1.6), 1.215), (-.12 + .02 * math.cos(i), .22, 1.23), (-.12 - .10 * math.cos(i * 1.9), .22 + .09 * math.sin(i), 1.215)], .012, "straw", W, 5, level=0)
    b.tube([(-.60, .20, 1.20), (-.46, .12, 1.52)], .010, "steel", W, 5, level=0)
    for i in range(5): b.turned([(.05, .98 + i * .035), (.09, 1.03 + i * .035), (.095, 1.03 + i * .035), (.085, 1.028 + i * .035)], "white" if i % 2 else "iris_blue", 16, (.45, .26, 0)); b.turned([(.04, .98), (.05, 1.0), (.05, 1.10 + .02 * i), (.02, 1.16 + .02 * i)], ("red", "ink", "mustard", "leaf_dark", "maroon")[i], 12, (.70 + i * .10, .34 - .05 * (i % 2), 0))
    b.block((0, .46, 1.30), (2.26, .03, .10), "wood", .01)


# ================================================================== the frontier town
def handcar(b):
    """Hand-pumped rail cart along Y, 2.4 m long. It stands on rails, so the wheels start at 0.36 m."""
    z0 = .36
    for y in (-.72, .72):
        b.tube([(-.80, y, z0 + .25), (.80, y, z0 + .25)], .035, "charcoal", W, 9, level=0)
        for s in (1, -1): b.turned([(.12, -.05), (.24, -.05), (.25, .035), (.29, .040), (.29, .065), (.12, .065)], "steel", 26, (s * .74, y, z0 + .25), Matrix.Rotation(math.radians(-90 * s), 4, "Y")); b.turned([(.12, -.03), (.12, .03)], "red_dark", 20, (s * .74, y, z0 + .25), AX); b.turned([(.05, -.09), (.05, .09)], "charcoal", 12, (s * .74, y, z0 + .25), AX)
    for s in (1, -1): b.block((s * .50, 0, z0 + .32), (.12, 2.3, .14), "wood_dark", .02)
    for i in range(8): b.block((0, -1.05 + i * .30, z0 + .42), (1.24, .28, .06), "wood" if i % 3 else "card", .012)
    for y in (-1.18, 1.18): b.block((0, y, z0 + .35), (1.10, .08, .18), "red", .02)
    # A-frame, rocking beam and two handles
    for s in (1, -1):
        for y in (-.36, .36): b.tube([(s * .16, y, z0 + .44), (s * .13, 0, z0 + 1.22)], .028, "red", W, 8, level=0)
    b.tube([(-.22, 0, z0 + 1.20), (.22, 0, z0 + 1.20)], .035, "steel", W, 10, level=0)
    tilt = lambda y: z0 + 1.22 + y * .22
    b.rings([[(-.05, y, tilt(y) - .06 + abs(y) * .02), (.05, y, tilt(y) - .06 + abs(y) * .02), (.05, y, tilt(y) + .07 - abs(y) * .03), (-.05, y, tilt(y) + .07 - abs(y) * .03)] for y in (-1.0, 0, 1.0)], "wood", W, level=0)
    for y in (-.98, .98): b.tube([(-.42, y, tilt(y)), (.42, y, tilt(y))], .024, "charcoal", W, 8, level=0); [b.tube([(s * .24, y, tilt(y)), (s * .43, y, tilt(y))], .032, "leather", W, 9, level=0) for s in (1, -1)]
    b.tube([(0, .40, tilt(.40)), (0, .52, z0 + .30)], .020, "steel", W, 7, level=0)
    b.block((.40, .60, z0 + .60), (.40, .42, .30), "leaf_dark", .02); b.text("TNT?", .14, "cream", front(.60 - .213, .40, z0 + .60), 1); b.block((.40, .60, z0 + .76), (.42, .44, .03), "leaf", .008)
    b.tube([(-.50, -.92, z0 + .45), (-.50, -.92, z0 + .60)], .012, "ink", W, 5, level=0); b.turned([(.09, .45), (.09, .47), (.07, .48), (.075, .62), (.05, .68)], "red_dark", 14, (-.50, -.92, z0)); b.turned([(.072, .50), (.079, .60)], GLOW, 14, (-.50, -.92, z0))


def water_tower_west(b):
    """Wooden water tower, 8.5 m tall."""
    for sx in (1, -1):
        for sy in (1, -1): b.tube([(sx * 1.55, sy * 1.55, 0), (sx * 1.15, sy * 1.15, 4.3)], .13, "wood_dark", W, 8, level=0); b.block((sx * 1.55, sy * 1.55, .08), (.45, .45, .16), "grey", .04)
    for z0, z1 in ((.3, 2.2), (2.3, 4.1)):
        a, c = 1.55 - .093 * z0, 1.55 - .093 * z1
        for s in (1, -1):
            b.tube([(-a, s * a, z0), (c, s * c, z1)], .045, "wood", W, 6, level=0); b.tube([(a, s * a, z0), (-c, s * c, z1)], .045, "wood", W, 6, level=0); b.tube([(s * a, -a, z0), (s * c, c, z1)], .045, "wood", W, 6, level=0); b.tube([(s * a, a, z0), (s * c, -c, z1)], .045, "wood", W, 6, level=0)
    b.block((0, 0, 4.38), (3.6, 3.6, .20), "wood_dark", .03); n = 28
    b.rings([[(r * math.cos(2 * math.pi * (i + e) / n), r * math.sin(2 * math.pi * (i + e) / n), z) for i in range(n) for e in (.04, .96)] for r, z in ((1.62, 4.48), (1.72, 5.6), (1.62, 6.9))], lambda r, k: "wood_dark" if k % 2 else ("wood", "card", "wood", "tan")[k // 2 * 7 % 4], W, level=0)
    for z, r in ((4.75, 1.665), (5.6, 1.735), (6.55, 1.665)): ring(b, r, .035, "charcoal", (0, 0, z), None, 32, 6)
    b.turned([(2.0, 6.86), (2.0, 6.94), (1.0, 7.62), (.10, 8.15), (.10, 8.35), (.02, 8.5)], "red_dark", 28)
    for sg in (1, -1): b.text("DUSTY GULCH", .46, "cream", lambda x, z, o=0, sg=sg: (sg * 1.755 * math.sin(x / 1.755), -sg * 1.755 * math.cos(x / 1.755), 6.08 + z), 1)
    b.tube([(0, -1.62, 4.75), (0, -2.15, 4.7), (0, -2.75, 4.0)], [.13, .13, .11], "charcoal", W, 12, level=0); b.tube([(0, -2.70, 4.0), (0, -2.76, 3.0)], .012, "ink", W, 5, level=0); ring(b, .06, .012, "ink", (0, -2.76, 2.94), AX, 12, 5)
    for s in (1, -1): b.tube([(1.62 , s * .2, .1), (1.72, s * .2, 6.8)], .028, "wood_dark", W, 6, level=0)
    for i in range(15): b.tube([(1.66 + i * .006, -.2, .5 + i * .42), (1.66 + i * .006, .2, .5 + i * .42)], .018, "wood", W, 5, level=0)


def cactus(b, light=False):
    """Saguaro, 3.1 m tall."""
    n = 8 if light else 20; rib = lambda r, i: r * (1.0 if i % 2 == 0 or light else .84)
    b.rings([[(rib(r, i) * math.cos(2 * math.pi * i / n), rib(r, i) * math.sin(2 * math.pi * i / n), z) for i in range(n)] for r, z in ((.20, 0), (.25, .3), (.27, 1.4), (.25, 2.6), (.18, 2.95), (.07, 3.09), (.01, 3.12))], "leaf_dark", W, level=0)
    for pts in ([(.18, 0, 1.15), (.60, 0, 1.22), (.74, 0, 1.55), (.74, 0, 2.25), (.74, 0, 2.38)], [(-.18, .03, 1.60), (-.52, .05, 1.66), (-.64, .05, 1.92), (-.64, .05, 2.42), (-.64, .05, 2.54)], [(0, -.18, .75), (.02, -.48, .80), (.02, -.58, 1.02), (.02, -.58, 1.35), (.02, -.58, 1.44)]):
        b.tube(pts, [.13, .15, .15, .14, .05], "leaf_dark" if light else "leaf", W, 6 if light else 12, level=0)
    if light: return
    for x, y, z in ((0, 0, 3.12), (.10, .05, 3.05), (.74, 0, 2.42), (-.64, .05, 2.58)): [b.ball((x + .035 * math.cos(q * 1.257), y + .035 * math.sin(q * 1.257), z), .028, "red" if z > 3 else "mustard", W, 6, 4) for q in range(5)]
    for j in range(11):
        for i in range(0, n, 4): a = 2 * math.pi * (i + 2 * (j % 2)) / n; z = .35 + j * .22; b.tube([(.255 * math.cos(a), .255 * math.sin(a), z), (.315 * math.cos(a), .315 * math.sin(a), z + .02)], .005, "cream", W, 3, level=0)


def horse(b, coat="brown", mane_="hair_dark"):
    """A patient horse along Y, nose at -Y, 2.3 m long, saddled."""
    el = lambda y, z, w, h, n=18: [(w * math.cos(t), y, z + h * math.sin(t)) for t in [2 * math.pi * i / n for i in range(n)]][::-1]
    b.rings([el(y, z, w, h) for y, z, w, h in ((-.72, 1.20, .08, .14), (-.64, 1.17, .22, .28), (-.40, 1.14, .28, .33), (0, 1.12, .30, .32), (.40, 1.16, .30, .33), (.62, 1.19, .24, .29), (.74, 1.20, .10, .15))], coat, W, level=0)
    b.tube([(0, -.55, 1.28), (0, -.80, 1.58), (0, -.94, 1.84)], [.21, .165, .13], coat, W, 14, level=0)
    b.tube([(0, -.88, 1.92), (0, -1.05, 1.84), (0, -1.30, 1.66), (0, -1.38, 1.60)], [.115, .125, .085, .070], coat, W, 14, level=0); b.ball((0, -1.36, 1.615), (.082, .09, .078), "cream" if coat == "brown" else "grey", W, 14, 9)
    b.rings([[(w * math.cos(t), -1.065 - .30 * k + .02 * math.sin(t), 1.955 - .235 * k + .02 * math.cos(t) * 0 + .012 * math.sin(t)) for t in [2 * math.pi * i / 8 for i in range(8)]] for k, w in ((0, .012), (.3, .034), (.8, .028), (1, .01))], "cream", W, level=0)
    for s in (1, -1):
        b.turned([(.045, 0), (.050, .05), (.028, .13), (.004, .17)], coat, 10, (s * .075, -.90, 2.00), Matrix.Rotation(s * .22, 4, "Y")); b.ball((s * .108, -1.03, 1.875), (.018, .028, .028), "ink", W, 9, 6); b.ball((s * .045, -1.435, 1.63), (.012, .010, .016), "ink", W, 7, 5)
        for y, by in ((-.50, -.03), (.52, .10)): b.tube([(s * .17, y, 1.05), (s * .17, y + by * .4, .62), (s * .17, y + by, .34), (s * .17, y + by * .2, .10)], [.13, .078, .060, .055], coat, W, 11, level=0); b.turned([(.085, 0), (.080, .03), (.062, .12)], mane_, 14, (s * .17, y + by * .2 - .01, 0))
        b.tube([(s * .128, -1.05, 1.78), (s * .14, -.70, 1.52), (s * .10, -.30, 1.62)], .012, "leather", W, 6, level=0); b.tube([(s * .30, .02, 1.26), (s * .335, -.02, .98), (s * .335, -.02, .82)], .014, "leather", W, 6, level=0); ring(b, .065, .012, "steel", (s * .335, -.02, .75), Matrix.Rotation(math.radians(90), 4, "X"), 14, 5)
    for i in range(9): t = i / 8; y, z = -.92 + .42 * t, 2.06 - .56 * t; b.ball((.03 * (1 if i % 2 else -1), y + .10, z - .02), (.055, .085, .11), mane_, W, 9, 6)
    b.ball((0, -.97, 2.03), (.05, .09, .05), mane_, W, 9, 6)
    b.tube([(0, .70, 1.30), (0, .90, 1.24), (0, .98, .92), (0, .94, .58)], [.05, .085, .085, .015], mane_, W, 10, level=0)
    b.rings([el(y, 1.125, w, .335 + .01 * k) for k, (y, w) in enumerate(((-.27, .300), (-.25, .315), (.33, .323), (.35, .306)))], "red", W, level=0); b.rings([el(y, 1.125, w, .352) for y, w in ((-.22, .322), (-.20, .328), (-.17, .328), (-.15, .322))], "mustard", W, level=0)
    b.block((0, .03, 1.485), (.34, .46, .09), "leather", .04); b.block((0, .25, 1.56), (.32, .08, .16), "leather", .03, Matrix.Rotation(-.3, 4, "X")); b.tube([(0, -.17, 1.50), (0, -.20, 1.64)], .025, "leather", W, 8, level=0); b.ball((0, -.205, 1.655), (.05, .05, .022), "tan", W, 10, 6)
    ring(b, .125, .016, "leather", (0, -1.17, 1.755), Matrix.Rotation(math.radians(54), 4, "X"), 18, 5)


def covered_wagon(b):
    """Along Y, 3.8 m long, 2.9 m tall."""
    b.block((0, 0, .98), (1.36, 3.4, .10), "wood_dark", .02)
    for s in (1, -1):
        for i in range(3): b.block((s * .70, 0, 1.10 + i * .20), (.05, 3.5, .185), "wood" if i % 2 else "card", .012)
        for y in (-1.45, 0, 1.45): b.block((s * .74, y, 1.28), (.05, .10, .66), "wood_dark", .012)
        spoked(b, s * .92, -1.10, .52, .52, .045, "wood_dark", "charcoal", 10); spoked(b, s * .92, 1.05, .64, .64, .050, "wood_dark", "charcoal", 12)
    for y, r in ((-1.10, .52), (1.05, .64)): b.tube([(-.95, y, r), (.95, y, r)], .05, "wood_dark", W, 8, level=0); b.block((0, y, r + .18), (.9, .14, .34 if r < .6 else .16), "wood_dark", .02)
    for y in (-1.74, 1.74): b.block((0, y, 1.29), (1.42, .05, .58), "wood", .012)
    arc = lambda y, r, k: [(r * math.cos(a), y, 1.42 + k * math.sin(a)) for a in [math.pi * i / 14 for i in range(15)]]
    rs = []
    for i in range(13): y = -1.95 + 3.9 * i / 12; sag = .05 * abs(math.sin(math.pi * i / 3)); rs.append(arc(y, .82 - sag * .5, 1.42 - sag) + arc(y, .78 - sag * .5, 1.37 - sag)[::-1])
    b.rings(rs, "cream", W, level=0)
    for i in (0, 3, 6, 9, 12): y = -1.95 + 3.9 * i / 12; b.tube([(x * .985, y, 1.42 + (z - 1.42) * .985) for x, y, z in arc(y, .80, 1.40)], .025, "wood", W, 6, level=0)
    for sg in (1, -1): b.text("CAKE OR BUST", .34, "red_dark", lambda x, z, o=0, sg=sg: (sg * (.80 * math.cos(.42 + z / 1.2) + .035), sg * x, 1.42 + 1.42 * math.sin(.42 + z / 1.2)), 1)
    b.block((0, -1.45, 1.62), (1.20, .36, .06), "wood", .015); b.block((0, -1.95, 1.18), (1.2, .30, .05), "wood_dark", .012, Matrix.Rotation(-.4, 4, "X"))
    for s in (1, -1): b.tube([(s * .26, -1.4, .62), (s * .22, -2.3, .56), (s * .20, -2.9, .50)], .035, "wood", W, 7, level=0)
    b.block((0, -2.86, .52), (1.0, .07, .07), "wood_dark", .015); b.turned([(.17, 0), (.20, .10), (.20, .26), (.17, .36)], "wood", 16, (.88, .02, 1.02)); b.turned([(.203, .08), (.206, .09), (.206, .12), (.203, .13)], "charcoal", 16, (.88, .02, 1.02)); b.turned([(.203, .24), (.206, .25), (.206, .28), (.203, .29)], "charcoal", 16, (.88, .02, 1.02))
    for i in range(3): b.block((-.32 + i * .32, .9 - i * .7, 1.20), (.42, .5, .34), "card" if i % 2 else "tan", .03)


def mine_cart(b):
    """Ore cart on rails along Y. The wheels start at 0.36 m."""
    z0 = .36
    for y in (-.36, .36):
        b.tube([(-.78, y, z0 + .16), (.78, y, z0 + .16)], .03, "charcoal", W, 8, level=0)
        for s in (1, -1): b.turned([(.05, -.05), (.15, -.045), (.16, .035), (.20, .04), (.20, .06), (.05, .06)], "grey", 20, (s * .74, y, z0 + .16), Matrix.Rotation(math.radians(-90 * s), 4, "Y"))
    sq = lambda k, w, l, z: [(w * x * k, l * y * k, z) for x, y in ((1, -1), (1, 1), (-1, 1), (-1, -1))]
    b.rings([sq(1, .44, .56, z0 + .26), sq(1, .64, .78, z0 + .92), sq(1, .68, .82, z0 + .92), sq(1, .68, .82, z0 + .99), sq(1, .61, .75, z0 + .99), sq(1, .56, .70, z0 + .80)], "steel", W, level=0)
    for y in (-.45, 0, .45):
        for s in (1, -1): b.tube([(s * .47, y * .8, z0 + .30), (s * .645, y, z0 + .90)], .022, "charcoal", W, 5, level=0)
    for i in range(20):
        a, r = i * 2.4, math.sqrt(i / 20); blob(b, (.50 * r * math.cos(a), .62 * r * math.sin(a), z0 + 1.02 - .10 * r + .04 * noise(i)), .15 + .05 * noise(i, 1), "gold" if i % 3 == 0 else "brass" if i % 3 == 1 else "grey", i * 5, .35, 8, 5, .9)
    b.shape([(-.30, .42), (.30, .42), (.33, .68), (-.33, .68)], "red_dark", lambda x, z, o=0: (x, -.668 - (z - .55) * .333 - o - .008, z0 + z)); b.text("CRUNCH CO", .115, "cream", lambda x, z, o=0: (x, -.668 - z * .333 - .012, z0 + .55 + z), 1)


def saloon_piano(b):
    """Upright piano, 1.5 m wide. The keys face -Y."""
    b.block((0, .16, .62), (1.50, .40, 1.24), "wood_dark", .02); b.block((0, .14, 1.27), (1.58, .50, .06), "brown", .02); b.block((0, -.14, .68), (1.50, .34, .10), "brown", .02); b.plain((0, -.17, .737), (1.36, .20, .02), "white")
    for i in range(28): b.plain((-.655 + i * .0485, -.17, .7475), (.004, .20, .002), "ink")
    for i in range(27):
        if i % 7 not in (2, 6): b.block((-.630 + i * .0485, -.13, .757), (.028, .12, .022), "ink", .004)
    for s in (1, -1): b.turned([(.05, 0), (.06, .04), (.035, .12), (.05, .40), (.055, .62)], "brown", 14, (s * .66, -.24, 0)); b.block((s * .73, -.13, .72), (.05, .36, .16), "wood_dark", .015); b.turned([(.012, 0), (.05, .02), (.05, .03), (.014, .04), (.014, .13)], "gold", 12, (s * .52, -.11, .99)); b.turned([(.014, .13), (.014, .24)], "cream", 9, (s * .52, -.11, .99)); b.ball((s * .52, -.11, 1.258), (.010, .010, .026), GLOW, W, 7, 6); b.block((s * .52, -.08, .985), (.10, .12, .02), "gold", .006); b.block((s * .10, -.09, .06), (.09, .14, .025), "gold", .008)
    b.block((0, -.045, .98), (1.30, .02, .40), "maroon", .008); b.block((0, -.075, .98), (.50, .02, .30), "cream", .006, Matrix.Rotation(-.12, 4, "X"))
    for i in range(4): b.plain((0, -.090 + i * .006, .90 + i * .05), (.42, .003, .006), "ink")
    b.turned([(.05, 1.30), (.055, 1.32), (.05, 1.46), (.045, 1.46)], "glass", 14, (.52, .12, 0)); b.turned([(.046, 1.305), (.046, 1.41)], "mustard", 14, (.52, .12, 0))


def wood_sign(b, words, color="cream", ink="red_dark", width=4.0):
    """A painted plank board for the wall, centred; the wall is y = 0."""
    n = 4
    for i in range(n): b.block((.02 * (noise(i) - .5), -.07 - .008 * (i % 2), -.42 + i * .28), (width + .08 * noise(i, 2), .07, .265), color, .012)
    for s in (1, -1): b.block((s * (width / 2 - .30), -.02, 0), (.12, .05, 1.10), "wood_dark", .012); [b.ball((s * (width / 2 - .30), -.118, -.42 + i * .28), (.022, .012, .022), "ink", W, 8, 5) for i in range(n)]
    b.text(words, min(.80, (width - .9) / (len(words) * .56)), ink, front(-.121, 0, 0), 2)


# ================================================================== the bazaar
def carpet_z(x, y): return .46 + .055 * math.sin(y * 3.4 + .4) + .035 * math.sin(x * 2.6 + y * 1.3) + .16 * max(0, -y - .95) ** 1.4 + .10 * max(0, y - 1.05) ** 1.4


def magic_carpet(b):
    """A flying carpet along Y, front at -Y: 1.9 x 3 m, hovering at 0.45 m."""
    xs, ys = [-.95 + 1.9 * i / 12 for i in range(13)], [-1.5 + 3.0 * j / 24 for j in range(25)]
    b.rings([[(x, y, carpet_z(x, y)) for x in xs] + [(x, y, carpet_z(x, y) - .035) for x in xs[::-1]] for y in ys], lambda r, k: ("gold" if r in (0, 23) or k in (0, 11, 12, 25, 13, 24) else "navy" if r in (1, 2, 21, 22) or k in (1, 10) else "red_dark" if k < 13 else "maroon"), W, level=0)
    S = lambda cx, cy, o=.004: lambda x, y, k=0.0: (cx + x, cy + y, carpet_z(cx + x, cy + y) + o + k)
    def patch(points, color, cx, cy, o=.004):
        c = S(cx, cy, o); rows = [[(c(x * t, y * t), (0, 0, 1)) for x, y in points + points[:1]] for t in (.02, .5, 1)]; b.sheet(rows, color, .001)
    for cy in (-.82, 0, .82):
        big = cy == 0; r = .56 if big else .34; patch([(math.cos(a) * r, math.sin(a) * r * (1.05 if big else .8)) for a in [2 * math.pi * i / 8 for i in range(8)]], "gold", 0, cy); patch([(math.cos(a) * r * .84, math.sin(a) * r * (.88 if big else .66)) for a in [2 * math.pi * i / 8 for i in range(8)]], "teal", 0, cy, .008)
        patch(burst(r * .62, 8, .55), "cream", 0, cy, .012); patch(circle(r * .24, 10), "red", 0, cy, .016)
    for s in (1, -1):
        for i in range(9): patch([(-.055, 0), (0, -.075), (.055, 0), (0, .075)], "gold" if i % 2 else "cream", s * .715, -1.04 + i * .26)
        for i in range(17):
            x = -.92 + i * .115; y = s * 1.5; z = carpet_z(x, y) - .018; b.tube([(x, y - s * .02, z), (x + .008, y + s * .09, z - .02), (x + .012 * noise(i), y + s * .19, z - .07 - .03 * noise(i, 1))], [.012, .016, .022], "cream" if i % 2 else "gold", W, 6, level=0)
    # Everything a long journey needs
    for x, y, c, t in ((-.42, .98, "teal", .3), (.40, 1.02, "mustard", -.4), (.02, .72, "red", .1)): z = carpet_z(x, y); b.block((x, y, z + .11), (.48, .44, .20), c, .085, Matrix.Rotation(t, 4, "Z")); [b.ball((x + .25 * math.cos(t + q), y + .24 * math.sin(t + q), z + .11), .028, "gold", W, 8, 5) for q in (.74, 2.40, 3.88, 5.54)]
    z = carpet_z(.55, -.98); b.turned([(.06, 0), (.065, .015), (.03, .035), (.09, .07), (.115, .11), (.08, .15), (.03, .165), (.012, .20)], "gold", 20, (.55, -.98, z)); b.tube([(.55, -1.08, z + .10), (.55, -1.20, z + .13), (.55, -1.27, z + .18)], [.035, .022, .016], "gold", W, 8, level=0); b.tube([(.55, -.88, z + .13), (.55, -.80, z + .17), (.55, -.79, z + .10), (.55, -.87, z + .08)], .010, "gold", W, 6, level=0); b.ball((.55, -1.285, z + .20), (.015, .015, .032), GLOW, W, 7, 6)


def camel(b):
    """A kneeling camel along Y, nose at -Y, 2.9 m long and 2.1 m to its ears."""
    el = lambda y, z, w, h, n=20: [(w * math.cos(t), y, max(.02, z + h * math.sin(t))) for t in [2 * math.pi * i / n for i in range(n)]][::-1]
    b.rings([el(*q) for q in ((-.92, .62, .06, .12), (-.82, .58, .25, .32), (-.55, .56, .37, .43), (0, .55, .42, .48), (.50, .53, .38, .44), (.78, .50, .25, .32), (.90, .48, .08, .14))], "tan", W, level=0)
    b.rings([[(w * math.cos(t), .02 + d * math.sin(t), z) for t in [2 * math.pi * i / 18 for i in range(18)]] for w, d, z in ((.34, .50, .86), (.29, .42, 1.08), (.20, .30, 1.28), (.09, .14, 1.42), (.01, .02, 1.45))], "tan", W, level=0); blob(b, (0, .04, 1.40), .13, "brown", 3, .25, 12, 7, .8)
    b.tube([(0, -.72, .60), (0, -1.10, .62), (0, -1.36, .90), (0, -1.40, 1.35), (0, -1.38, 1.72)], [.24, .20, .16, .125, .115], "tan", W, 14, level=0)
    b.tube([(0, -1.24, 1.80), (0, -1.45, 1.82), (0, -1.70, 1.74), (0, -1.84, 1.70)], [.10, .135, .10, .085], "tan", W, 14, level=0); b.ball((0, -1.82, 1.70), (.088, .085, .070), "cream", W, 14, 9); b.tube([(-.07, -1.86, 1.665), (0, -1.905, 1.655), (.07, -1.86, 1.665)], .007, "brown", W, 5, level=0)
    for s in (1, -1):
        b.turned([(.03, 0), (.045, .04), (.03, .10), (.004, .13)], "tan", 9, (s * .10, -1.34, 1.88), Matrix.Rotation(s * .5, 4, "Y")); b.ball((s * .105, -1.52, 1.855), (.030, .040, .038), "tan", W, 9, 6); b.ball((s * .122, -1.535, 1.855), (.016, .022, .022), "ink", W, 8, 6); b.tube([(s * .125, -1.505, 1.888), (s * .137, -1.535, 1.893), (s * .125, -1.57, 1.880)], .009, "brown", W, 5, level=0); b.ball((s * .032, -1.895, 1.725), (.010, .008, .014), "ink", W, 6, 4)
        b.tube([(s * .30, -.55, .45), (s * .40, -.92, .24), (s * .40, -1.06, .13)], [.17, .11, .085], "tan", W, 11, level=0); b.tube([(s * .40, -1.05, .10), (s * .42, -.70, .085), (s * .42, -.42, .08)], [.085, .065, .06], "tan", W, 10, level=0); b.ball((s * .42, -.40, .06), (.09, .12, .06), "brown", W, 11, 7)
        b.tube([(s * .30, .50, .46), (s * .44, .22, .30), (s * .46, .02, .15)], [.22, .15, .10], "tan", W, 11, level=0); b.tube([(s * .46, .02, .11), (s * .48, .45, .09), (s * .48, .76, .08)], [.095, .07, .06], "tan", W, 10, level=0); b.ball((s * .48, .80, .06), (.09, .12, .06), "brown", W, 11, 7)
        b.tube([(s * .115, -1.74, 1.73), (s * .20, -1.20, 1.10), (s * .24, -.46, 1.20)], .012, "red", W, 6, level=0)
        for i in range(5): x, y = s * .452, -.42 + i * .20; b.tube([(x, y, .46), (x + s * .012, y, .32)], [.012, .026], "gold", W, 6, level=0)
    b.tube([(0, .86, .58), (0, 1.02, .50), (0, 1.06, .26)], [.035, .03, .025], "tan", W, 8, level=0); b.ball((0, 1.065, .21), (.05, .05, .08), "brown", W, 9, 6)
    # Blanket and saddle
    for y0, y1, w, h, c in ((-.50, .44, .435, .505, "red"), (-.46, -.38, .441, .511, "gold"), (.32, .40, .441, .511, "gold"), (-.10, .04, .441, .511, "teal")): b.rings([[(w * k * math.cos(t), y, .55 + h * k * math.sin(t)) for t in [math.pi * (-.06 + 1.12 * i / 18) for i in range(19)]][::-1] for y, k in ((y0, .97), (y0 + .015, 1), (y1 - .015, 1), (y1, .97))], c, W, level=0)
    for y, z, t in ((-.38, 1.22, .35), (.46, 1.20, -.35)): b.block((0, y, z), (.42, .13, .34), "maroon", .05, Matrix.Rotation(t, 4, "X")); b.ball((0, y + (.0 if y > 0 else -.05), z + .22), .05, "gold", W, 10, 7)
    ring(b, .128, .016, "red", (0, -1.66, 1.755), Matrix.Rotation(math.radians(72), 4, "X"), 16, 5)
    for i in range(3): b.tube([(-.05 + i * .05, -1.36, 1.92), (-.06 + i * .06, -1.40, 2.02)], [.02, .032], ("red", "gold", "teal")[i], W, 7, level=0)


def spice_sacks(b):
    """Five open sacks along X, 2.4 x 1.0 m."""
    for i, (x, y, r, h, c) in enumerate(((-.90, .12, .30, .50, "orange"), (-.32, .20, .32, .60, "red"), (.30, .18, .30, .52, "mustard"), (.88, .14, .29, .46, "leaf"), (-.62, -.28, .25, .36, "maroon"), (.02, -.26, .27, .38, "gold"), (.62, -.27, .24, .34, "brown"))):
        n = 20; f = lambda k, a: 1 + k * math.sin(a * 5 + i) + k * .6 * math.sin(a * 9 + i * 2)
        b.rings([[(x + r * q * f(k, a) * math.cos(a), y + r * q * f(k, a) * math.sin(a), z * h) for a in [2 * math.pi * j / n for j in range(n)]] for q, z, k in ((.70, 0, .02), (.95, .08, .03), (1.0, .40, .03), (.92, .80, .02), (.98, .90, .02), (1.04, .97, .02), (.98, 1.02, .02), (.86, .98, .01), (.82, .90, .0))], "tan" if i % 2 else "card", W, level=0)
        b.turned([(r * .84, h * .92), (r * .50, h + r * .34), (r * .20, h + r * .62), (.006, h + r * .74)], c, 20, (x, y, 0))
        if i % 2 == 0: m = Matrix.Rotation(.5, 4, "X"); p = Vector((x + r * .25, y - r * .35, h + r * .45)); b.turned([(.035, 0), (.05, .03), (.05, .035), (.03, .012)], "brass", 12, p, m); b.tube([p + Vector((.03, 0, .02)), p + Vector((.13, .02, .12))], .009, "brass", W, 6, level=0)
        else: b.tube([(x - .05, y + .02, h + r * .45), (x - .05, y + .02, h + r * .74 + .16)], .006, "wood", W, 4, level=0); b.block((x - .05, y + .015, h + r * .74 + .20), (.20, .012, .12), "cream", .004); b.text(("", "HOT", "", "MINT", "", "GOLD")[i], .062, "red_dark", front(y + .0085, x - .05, h + r * .74 + .20), 1)


def onion_dome(b, one="teal", two="cream"):
    """A palace dome, 4 m wide and 5.4 m tall with its drum and spike."""
    n = 48; b.turned([(1.72, 0), (1.80, .06), (1.80, .20), (1.62, .28), (1.62, .95), (1.78, 1.02), (1.78, 1.14), (1.60, 1.18)], "cream", n)
    for i in range(12):
        a = 2 * math.pi * i / 12; m = Matrix.Rotation(a, 4, "Z"); f = lambda x, z, o=0.0, m=m: tuple(m @ Vector((x, -1.632 - o, z))); b.shape([(-.19, .36), (.19, .36), (.19, .66), (0, .88), (-.19, .66)], "navy", f)
    b.turned([(1.50, 1.16), (1.86, 1.50), (2.0, 1.95), (1.95, 2.40), (1.66, 2.95), (1.18, 3.45), (.66, 3.92), (.30, 4.30), (.14, 4.62), (.08, 4.72)], lambda r, k: one if (k // 3) % 2 else two, n)
    b.turned([(.08, 4.70), (.20, 4.78), (.20, 4.88), (.06, 4.96), (.13, 5.06), (.13, 5.12), (.04, 5.20), (.03, 5.36)], "gold", 20)
    b.turned([(.03, 5.30), (.12, 5.42), (.13, 5.50), (.05, 5.66), (.004, 5.95)], "gold", 16)


def star_lamp(b, color="brass"):
    """Pierced hanging lamp, 0.6 m wide, hanging from y = 0 down to -1.4."""
    b.tube([(0, 0, 0), (0, 0, -.52)], .010, "ink", W, 6, level=0); b.turned([(.02, -.56), (.09, -.54), (.05, -.46), (.015, -.42)], color, 16); n = 8
    prof = [(.06, -1.22), (.24, -1.02), (.30, -.88), (.24, -.74), (.08, -.56)]
    b.turned(prof, GLOW, n)
    for i in range(n): a = 2 * math.pi * i / n; b.tube([(r * 1.01 * math.cos(a), r * 1.01 * math.sin(a), z) for r, z in prof], .013, color, W, 6, level=0)
    for r, z in prof[1:4]: b.tube([(r * 1.01 * math.cos(2 * math.pi * i / n), r * 1.01 * math.sin(2 * math.pi * i / n), z) for i in range(n + 1)], .013, color, W, 6, level=0)
    for i in range(n):
        a = 2 * math.pi * (i + .5) / n; c, s = math.cos(a), math.sin(a); k = math.cos(math.pi / n)
        for z0, r0, sl in ((-.81, .27, -1), (-.95, .27, 1)): p = Vector((r0 * k * c, r0 * k * s, z0)); out = Vector((c, s, .42 * -sl)).normalized(); u = Vector((-s, c, 0)); v = out.cross(u); b.raw([p + out * .006 + u * (.045 * math.cos(q)) + v * (.045 * math.sin(q)) for q in [2 * math.pi * j / 8 for j in range(8)]], [tuple(range(8))], [("red", "teal", "orange", "iris_blue")[i % 4]], W)
    b.turned([(.012, -1.40), (.035, -1.36), (.05, -1.27), (.065, -1.22)], color, 14); b.tube([(0, 0, -1.38), (0, 0, -1.55)], [.008, .022], "red", W, 7, level=0)


def rug_rack(b):
    """Rugs hung over two poles along X: 2.6 m wide, 2.2 m tall, with rugs on both sides."""
    for s in (1, -1):
        for y in (-.32, .32): b.tube([(s * 1.30, y, 0), (s * 1.30, 0, 2.15)], .035, "wood_dark", W, 7, level=0)
        b.tube([(s * 1.30, -.22, .72), (s * 1.30, .22, .72)], .025, "wood_dark", W, 6, level=0)
    b.tube([(-1.40, 0, 2.12), (1.40, 0, 2.12)], .035, "wood", W, 8, level=0)
    for i, (x, w, l, c, d, e) in enumerate(((-.80, .74, 1.62, "red_dark", "gold", "teal"), (.02, .80, 1.78, "navy", "cream", "red"), (.82, .72, 1.55, "teal", "mustard", "maroon"))):
        z0 = 2.17
        b.rings([[(x - w / 2, y, z), (x + w / 2, y, z), (x + w / 2, y2, z2), (x - w / 2, y2, z2)] for y, z, y2, z2 in ((-.20, z0 - l, -.175, z0 - l), (-.055, z0 - .04, -.03, z0 - .06), (0, z0, 0, z0 - .025), (.055, z0 - .04, .03, z0 - .06), (.20, z0 - l, .175, z0 - l))], c, W, level=0)
        for sg in (1, -1):
            P = lambda u, v, o=0.0, sg=sg, x=x, l=l: (x + (u if sg < 0 else -u), sg * (.055 + (.145 * (1 - v)) + .006 + o), z0 - .04 - (l - .04) * (1 - v))
            for a0, a1, col, o in ((.05, .95, d, 0), (.09, .91, c, .002)): b.shape([(-w * .5 + w * a0, a0 * .92), (w * .5 - w * a0, a0 * .92), (w * .5 - w * a0, a1), (-w * .5 + w * a0, a1)], col, raise_by(P, o))
            for v in (.26, .50, .74): b.shape([(-w * .30, v), (0, v - .10), (w * .30, v), (0, v + .10)], e, raise_by(P, .004)); b.shape([(-w * .15, v), (0, v - .05), (w * .15, v), (0, v + .05)], d, raise_by(P, .006))
            for k in range(7): u = -w * .44 + k * w * .88 / 6; b.tube([(x + u, sg * .188, z0 - l + .01), (x + u, sg * .194, z0 - l - .08)], .010, "cream", W, 4, level=0)


def rug_rolls(b):
    """Rolled-up rugs stacked along X, 2 m long, 1 m tall."""
    k = 0
    for z, ys in ((.17, (-.34, 0, .34)), (.465, (-.17, .17)), (.76, (0,))):
        for y in ys:
            k += 1; c, d = (("red", "gold"), ("teal", "cream"), ("maroon", "mustard"), ("navy", "red"), ("orange", "teal"), ("red_dark", "cream"))[k - 1]; l, o = .92 + .10 * noise(k), .08 * (noise(k, 1) - .5)
            b.turned([(.15, -l), (.17, -l + .02), (.17, l - .02), (.15, l)], c, 18, (o, y, z), AX)
            for q in (-.62, .62, 0): b.turned([(.1705, q - .05), (.174, q - .04), (.174, q + .04), (.1705, q + .05)], d, 18, (o, y, z), AX)
            for s in (1, -1): b.tube([(o + s * (l + .003), y + (.135 - .115 * i / 22) * math.cos(i * .62), z + (.135 - .115 * i / 22) * math.sin(i * .62)) for i in range(23)], .010, d, W, 4, level=0)


def big_jar(b, color="orange", band="cream"):
    """A jar with room for one thief, 1.55 m tall."""
    b.turned([(.24, 0), (.27, .03), (.42, .35), (.50, .72), (.47, 1.02), (.33, 1.27), (.25, 1.36), (.25, 1.44), (.32, 1.50), (.32, 1.55), (.24, 1.55), (.20, 1.46)], color, 32); b.shape(circle(.205, 22), "ink", top(1.50))
    b.turned([(.489, .64), (.505, .66), (.508, .76), (.499, .82)], band, 32); b.turned([(.482, .90), (.497, .905), (.488, .955), (.478, .96)], band, 32)
    for i in range(16): a = 2 * math.pi * i / 16; b.ball((.508 * math.cos(a), .508 * math.sin(a), .735), (.022, .022, .030), "teal" if band == "cream" else "red_dark", W, 8, 5)
    for s in (1, -1): b.tube([(s * .24, 0, 1.40), (s * .46, 0, 1.40), (s * .55, 0, 1.22), (s * .42, 0, 1.08)], .035, color, W, 9, level=0)


L_c = (1, 1)
for _n, _f in (("banana_plant", banana_plant), ("cypress", cypress), ("lantern_row", lantern_row), ("cherry_tree", cherry_tree), ("cactus", cactus), ("garden_bench", garden_bench)):
    PROPS[_n] = (_f, L_c)
for _n, _f in (("garden_mower", garden_mower), ("garden_barrow", garden_barrow), ("garden_can", garden_can), ("pineapple_bush", pineapple_bush),
               ("pizza_ape", pizza_ape), ("pizza_oven", pizza_oven), ("cafe_table", cafe_table), ("pizza_tower", pizza_tower), ("washing_line", washing_line),
               ("rickshaw", rickshaw), ("big_lantern", big_lantern), ("sushi_belt", sushi_belt), ("torii", torii), ("stone_lantern", stone_lantern), ("lucky_cat", lucky_cat), ("noodle_stall", noodle_stall),
               ("handcar", handcar), ("water_tower_west", water_tower_west), ("horse", horse), ("covered_wagon", covered_wagon), ("mine_cart_old", mine_cart), ("saloon_piano", saloon_piano),
               ("magic_carpet", magic_carpet), ("camel", camel), ("spice_sacks", spice_sacks), ("onion_dome", onion_dome), ("star_lamp", star_lamp), ("rug_rack", rug_rack), ("rug_rolls", rug_rolls), ("big_jar", big_jar)):
    PROPS[_n] = (_f, ())
PROPS["gnome_wave"] = (gnome, ()); PROPS["gnome_fish"] = (lambda b: gnome(b, "fish", "leaf_dark", "mustard"), ()); PROPS["gnome_thief"] = (lambda b: gnome(b, "thief", "charcoal", "red_dark"), ())
PROPS["cafe_table_teal"] = (lambda b: cafe_table(b, "teal"), ()); PROPS["horse_grey"] = (lambda b: horse(b, "steel", "charcoal"), ()); PROPS["onion_dome_gold"] = (lambda b: onion_dome(b, "gold", "brass"), ()); PROPS["big_jar_teal"] = (lambda b: big_jar(b, "teal", "mustard"), ())
for _n, _w, _c, _i, _s in (("saloon", "SALOON", "red_dark", "cream", 4.6), ("general", "GENERAL STORE", "cream", "leaf_dark", 5.2), ("jail", "JAIL", "tan", "ink", 2.6), ("mine", "MINE  KEEP OUT", "wood", "cream", 4.4)):
    PROPS["sign_" + _n] = (lambda b, a=(_w, _c, _i, _s): wood_sign(b, *a), ())
PROPS["sign_garden"] = (lambda b: shop_sign(b, "GREEN THUMB", "leaf_dark", "cream", 6.0), ()); PROPS["sign_pizzeria"] = (lambda b: shop_sign(b, "MAMMA MOZZA", "leaf_dark", "cream", 6.0), ()); PROPS["sign_sushi"] = (lambda b: shop_sign(b, "ROUND AND ROUND SUSHI", "ink", "red", 6.0), ())
