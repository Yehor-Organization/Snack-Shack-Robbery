"""Train station, airport, space centre, volcano lair and moon base. Loaded by props.py. Metres; the front faces -Y."""


def _shift(b, first, m):
    """Moves everything made since vertex `first`."""
    b.verts[first:] = [tuple(m @ Vector(v)) for v in b.verts[first:]]


def _at(x, y, z=0.0, turn=0.0):
    return Matrix.Translation((x, y, z)) @ Matrix.Rotation(math.radians(turn), 4, "Z")


def _loft(b, sections, color, n=24, power=2.0, axis="y"):
    """A smooth body. sections are (position, centre height, half width, half height)."""
    rs = []
    for p, z, w, h in sections:
        r = []
        for k in range(n):
            t = 2 * math.pi * (k + .5) / n; c, s = math.cos(t), math.sin(t)
            u, v = w * math.copysign(abs(c) ** (2 / power), c), z + h * math.copysign(abs(s) ** (2 / power), s)
            r.append((u, p, v) if axis == "y" else (p, u, v))
        rs.append(r)
    b.rings(rs, color, W, level=0)


def _wing(b, stations, color, up=False):
    """stations are (offset, leading edge y, trailing edge y, height, thickness). up makes it a tail fin."""
    rs = []
    for o, y0, y1, z, t in stations:
        c = y1 - y0
        prof = ((0, 0), (.10, .40), (.35, .50), (.70, .30), (1, .03), (1, -.03), (.70, -.18), (.35, -.30), (.10, -.28))
        rs.append([(o, y0 + c * u, z + t * v) if not up else (t * v, y0 + c * u, o) for u, v in prof])
    b.rings(rs, color, W, level=0)


def _disc(b, r, color, at, m, n=20, lift=0.0):
    """A flat round patch that looks along the turned Z axis of m."""
    b.shape(circle(r, n), color, lambda x, y, o=0.0: tuple(Vector(at) + m @ Vector((x, y, lift + o))))


# ------------------------------------------------------------------ luggage, for the station and the airport
def _case(b, w, d, h, color, trim="tan"):
    b.block((0, 0, h / 2 + .02), (w, d, h), color, .035)
    for s in (1, -1):
        b.plain((s * w * .28, 0, h / 2 + .02), (.045, d + .012, h + .012), trim); b.plain((s * (w / 2 - .06), 0, .012), (.05, d * .8, .024), "ink")
    b.tube([(-.10, 0, h + .02), (-.08, 0, h + .07), (.08, 0, h + .07), (.10, 0, h + .02)], .012, "ink", W, 5, level=0)


def luggage_pile(b, light=False):
    """Suitcases somebody will miss. 1.7 x 0.9 m, 1.3 m tall."""
    for x, y, z, t, w, d, h, c, tr in ((-.42, .08, 0, 4, .78, .30, .62, "maroon", "tan"), (.44, .12, 0, -6, .70, .34, .84, "teal", "cream"), (-.36, -.27, 0, 9, .60, .24, .46, "tan", "leather"), (.40, -.25, 0, -14, .52, .24, .42, "navy", "gold")):
        v = len(b.verts); _case(b, w, d, h, c, tr); _shift(b, v, _at(x, y, z, t))
    v = len(b.verts); _case(b, .66, .24, .40, "leather", "gold"); _shift(b, v, _at(-.42, .10, .785, 6) @ Matrix.Rotation(math.radians(90), 4, "X") @ Matrix.Translation((0, 0, -.2)))
    v = len(b.verts); b.block((0, 0, .11), (.46, .30, .22), "red", .05); b.tube([(-.12, 0, .2), (-.08, 0, .30), (.08, 0, .30), (.12, 0, .2)], .014, "ink", W, 6, level=0); _shift(b, v, _at(.44, .12, .85, 12))
    b.shape(circle(.055, 14), "mustard", front(-.402, -.33, .22)); b.shape(circle(.05, 12), "red", front(-.255, .60, .62))


# ------------------------------------------------------------------ the station
def station_clock(b):
    """The meeting point: an eight-sided information booth with a golden four-faced clock on top. 4.1 m."""
    n = 8; b.turned([(1.52, 0), (1.52, .14), (1.44, .16)], "charcoal", n); b.turned([(1.42, .14), (1.42, .96)], "wood_dark", n); b.turned([(1.58, .96), (1.60, 1.00), (1.58, 1.06), (.9, 1.06)], "tan", n)
    for i in range(8):
        a = math.radians(i * 45 + 22.5); m = Matrix.Rotation(a + math.pi / 2, 4, "Z"); c, s = math.cos(a), math.sin(a)
        b.block((1.325 * c, 1.325 * s, .55), (.78, .035, .56), "wood", .012, m); b.block((1.345 * c, 1.345 * s, .55), (.20, .04, .20), "gold", .015, m @ Matrix.Rotation(math.pi / 4, 4, "Y"))
        q = math.radians(i * 45); b.tube([(1.28 * math.cos(q), 1.28 * math.sin(q), 1.05), (1.28 * math.cos(q), 1.28 * math.sin(q), 2.22)], .035, "brass", W, 8, level=0)
    b.turned([(1.50, 2.20), (1.56, 2.26), (1.56, 2.46), (1.46, 2.50), (.70, 2.66), (.30, 2.74)], "teal", n); b.turned([(1.575, 2.28), (1.59, 2.30), (1.575, 2.32)], "gold", n)
    for i in range(4):
        m = Matrix.Rotation(math.pi / 2 * i + math.pi / 8, 4, "Z"); f = lambda x, z, o=0, m=m: tuple(m @ Vector((x, -1.452 - o, 2.37 + z))); b.text("INFO", .16, "cream", f, 1)
    b.turned([(.30, 2.70), (.20, 2.80), (.11, 2.90), (.09, 3.02), (.16, 3.08), (.20, 3.10)], "brass", 20); b.ball((0, 0, 3.48), (.44, .44, .44), "gold", W, 26, 16)
    for i in range(4):
        m = Matrix.Rotation(math.pi / 2 * i, 4, "Z") @ AY @ Matrix.Rotation(math.pi, 4, "X"); at = (0, 0, 3.48)
        b.turned([(.30, .32), (.375, .34), (.375, .43), (.345, .435)], "brass", 26, at, m); _disc(b, .345, GLOW, at, m, 26, .438)
        for k in range(12): t = k * math.pi / 6; b.shape([(.29 * math.cos(t) + dx, .29 * math.sin(t) + dy) for dx, dy in ((-.014, -.014), (.014, -.014), (.014, .014), (-.014, .014))], "ink", lambda x, y, o=0, m=m, at=at: tuple(Vector(at) + m @ Vector((x, y, .442 + o))))
        for t, l, w in ((.9, .17, .018), (-.55, .25, .012)): b.shape([(w * math.cos(t), -w * math.sin(t)), (l * math.sin(t), l * math.cos(t)), (-w * math.cos(t), w * math.sin(t))], "ink", lambda x, y, o=0, m=m, at=at: tuple(Vector(at) + m @ Vector((x, y, .446 + o))))
    b.turned([(.10, 3.90), (.13, 3.94), (.06, 4.0), (.075, 4.05), (.004, 4.16)], "brass", 16)


def departure_board(b):
    """Hangs from the ceiling, 5 x 2.2 m, centred."""
    b.block((0, 0, 0), (5.0, .30, 2.10), "ink", .05); b.block((0, 0, 1.10), (5.2, .40, .16), "gold", .04); b.block((0, 0, -1.08), (5.2, .40, .12), "gold", .03)
    for s in (1, -1): b.tube([(s * 1.9, 0, 1.15), (s * 1.9, 0, 2.6)], .03, "brass", W, 8, level=0)
    f = front(-.152); b.text("DEPARTURES", .34, "mustard", lambda x, y: f(x, .82 + y, .002), 1)
    for i, (t, town, p) in enumerate((("9.05", "PICKLEBURY", "1"), ("9.12", "GRAVY SANDS", "2"), ("9.20", "NOWHERE", "3"), ("9.41", "CRUMBLETON", "LATE"), ("9.58", "HOME", "LATER"))):
        z = .42 - i * .33; b.shape([(-2.38, z - .14), (2.38, z - .14), (2.38, z + .14), (-2.38, z + .14)], "charcoal", f)
        for x, words, c in ((-1.95, t, "cream"), (-.15, town, "cream"), (1.90, p, "red" if i > 2 else "leaf")): b.text(words, .23, c, lambda u, v, x=x, z=z: f(x + u, z + v, .004), 1)


def coach_car(b):
    """Passenger coach, 14 m along X. You walk in at platform height (z = 0); the wheels are in the pit. Doors at x = 4.4 to 6.0 on both sides and ends."""
    b.block((0, 0, -.04), (14.0, 3.2, .13), "wood_dark", .02); b.plain((0, -.52, .030), (13.2, .95, .008), "red_dark"); b.block((0, 0, -.24), (13.6, 2.7, .30), "ink", .05)
    for x in (-5.6, -4.3, 4.3, 5.6):
        for s in (1, -1): b.turned([(.29, -.07), (.29, .07)], "steel", 16, (x, s * .72, -.50), AY)
    for s in (1, -1):
        b.plain((s * 4.95, 0, -.48), (2.2, 1.25, .22), "charcoal"); b.plain((s * 7.15, 0, -.16), (.4, .24, .22), "ink")
        b.block((s * 6.94, 0, 1.34), (.12, 3.2, 2.66), "maroon", .03); b.plain((s * 6.86, 0, 1.3), (.05, 3.0, 2.5), "cream")
        for u in (1, -1): b.plain((s * 7.01, u * .9, 1.7), (.03, .75, .75), "ink")
    for s in (1, -1):
        for x, l in ((0, 8.8), (6.44, .90), (-6.44, .90)):
            b.block((x, s * 1.55, .47), (l, .10, .95), "maroon", .02); b.plain((x, s * 1.55, 2.33), (l, .10, .56), "cream"); b.plain((x, s * 1.49, .47), (l - .04, .03, .90), "wood")
        for x in (-4.32, -2.2, 0, 2.2, 4.32): b.plain((x, s * 1.55, 1.5), (.17, .11, 1.18), "cream")
        for x in (-6.86, -6.08, 6.08, 6.86): b.plain((x, s * 1.55, 1.5), (.12, .11, 1.18), "cream")
        for x in (-5.2, 5.2):
            b.plain((x, s * 1.55, 2.44), (1.62, .10, .34), "cream"); b.plain((x, s * 1.52, .034), (1.6, .14, .012), "mustard")
            for q in (-.80, .80): b.tube([(x + q, s * 1.63, .35), (x + q, s * 1.66, .45), (x + q, s * 1.66, 1.75), (x + q, s * 1.63, 1.85)], .018, "gold", W, 5, level=0)
        for z, l in ((.93, 8.8), (2.06, 8.8)): b.plain((0, s * 1.605, z), (l, .02, .05), "gold")
        b.text("SNACK LINE EXPRESS", .36, "maroon", front(-1.606, 0, 2.33) if s < 0 else back(1.606, 0, 2.33), 1)
    extrude(b, [(-1.66, 2.60), (-1.40, 2.90), (-.70, 3.12), (.70, 3.12), (1.40, 2.90), (1.66, 2.60)], -7.05, 7.05, "charcoal", .04); b.plain((0, 0, 2.585), (13.7, 3.0, .03), "cream")
    for x in (-4.6, 0, 4.6): b.block((x, 0, 3.18), (1.2, .7, .16), "steel", .05); b.turned([(.03, 2.45), (.17, 2.50), (.19, 2.56), (.10, 2.575)], GLOW, 14, (x, -.35, 0))
    for c in (-2.3, 2.3):        # seats in fours, with room for a table in the middle
        for s in (1, -1):
            b.plain((c + s * .76, 1.0, .24), (.56, .88, .40), "wood_dark"); b.block((c + s * .76, 1.0, .50), (.60, .92, .16), "teal", .06); b.block((c + s * 1.08, 1.0, .86), (.14, .92, .90), "teal", .06); b.block((c + s * 1.08, 1.0, 1.33), (.16, .70, .12), "cream", .05)
        b.tube([(c - 1.25, .72, 1.98), (c + 1.25, .72, 1.98)], .018, "gold", W, 6, level=0)
        for q in range(6): b.tube([(c - 1.2 + q * .48, .72, 1.98), (c - 1.2 + q * .48, 1.50, 1.92)], .010, "gold", W, 4, level=0)
    for x, c, w in ((-2.7, "tan", .6), (-1.9, "navy", .5), (2.1, "red_dark", .7)):
        v = len(b.verts); _case(b, w, .36, .28, c, "cream"); _shift(b, v, _at(x, 1.12, 1.955))


def express_engine(b):
    """Streamlined express engine, 9 m along X, nose at -X. Its floor line is at z = 0, like the coach."""
    secs = [(4.40, 1.46, 1.50, 1.62), (4.30, 1.46, 1.58, 1.68)] + [(x, 1.46, 1.60, 1.70) for x in (1.5, -1.6)] + [(-2.35, 1.42, 1.59, 1.66), (-3.05, 1.30, 1.54, 1.54), (-3.70, 1.10, 1.42, 1.32), (-4.25, .90, 1.18, 1.06), (-4.62, .76, .84, .80), (-4.82, .68, .44, .48), (-4.90, .64, .10, .14)]
    n = 32
    def paint(i, j):
        t = 360 * (j + 1) / n
        if i == 4 and 38 < t < 142 or i == 5 and 48 < t < 132: return "ink"
        return "gold" if t % 180 < 9 or t % 180 > 175 else "cream" if 180 < t < 360 and i < 9 and (t < 202 or t > 342) else "maroon"
    _loft(b, secs, paint, n, 3.0, "x"); b.block((.3, 0, -.24), (7.6, 2.5, .34), "ink", .05)
    for x in (-2.6, -1.4, 1.6, 2.9):
        for s in (1, -1): b.turned([(.29, -.07), (.29, .07)], "steel", 18, (x, s * .72, -.50), AY)
    b.turned([(.10, 0), (.26, .02), (.28, .10), (.22, .14)], "gold", 24, (-4.66, 0, 1.16), AX @ Matrix.Rotation(math.pi, 4, "Y")); b.ball((-4.79, 0, 1.16), (.07, .20, .20), GLOW, W, 16, 9)
    for s in (1, -1):
        b.block((-1.3, s * 1.585, 1.95), (.95, .05, .62), "ink", .02); b.text("NO. 11", .5, "gold", front(-1.612, 1.4, 2.02) if s < 0 else back(1.612, 1.4, 2.02), 1)
        for k in range(3): b.block((2.9, s * 1.60, .75 + k * .14), (2.0, .04, .05), "steel", .012)
    for x in (.4, 1.7, 3.0): b.turned([(.34, 3.10), (.36, 3.20), (.28, 3.28)], "charcoal", 20, (x, 0, 0))
    b.tube([(-4.4, -.9, .02), (-4.95, -.45, -.10), (-5.02, 0, -.12), (-4.95, .45, -.10), (-4.4, .9, .02)], .07, "steel", W, 8, level=0)


def luggage_train(b):
    """Electric tug with two trolleys, 7.2 m along Y, nose at -Y."""
    b.block((0, -2.55, .42), (1.24, 2.05, .34), "mustard", .08); b.block((0, -3.12, .72), (1.10, .80, .36), "mustard", .09); b.block((0, -3.60, .40), (1.30, .14, .22), "ink", .05); b.block((0, -2.05, .68), (.95, .52, .20), "ink", .06); b.block((0, -1.76, .98), (.95, .14, .50), "ink", .06)
    ring(b, .17, .018, "ink", (0, -2.55, 1.05), Matrix.Rotation(math.radians(55), 4, "X"), 20, 6); b.tube([(0, -2.55, 1.05), (0, -2.76, .85)], .02, "steel", W, 6, level=0)
    for s in (1, -1): b.ball((s * .38, -3.535, .74), (.09, .05, .09), GLOW, W, 12, 7); b.plain((s * .56, -2.45, .605), (.10, .60, .012), "ink")
    b.tube([(.52, -1.68, .55), (.52, -1.68, 1.75)], .018, "steel", W, 6, level=0); b.turned([(.06, 1.75), (.075, 1.78), (.07, 1.88), (.02, 1.92)], "orange", 14, (.52, -1.68, 0))
    for y in (-3.15, -1.95):
        for s in (1, -1): wheel(b, s * .60, y, .26, .18, "cream", n=12)
    b.tube([(0, -1.55, .36), (0, -.95, .36)], .035, "ink", W, 7, level=0); b.tube([(0, .95, .36), (0, 1.55, .36)], .035, "ink", W, 7, level=0)
    for c in (0, 2.5):
        b.block((0, c, .46), (1.30, 1.95, .12), "steel", .03); b.block((0, c, .36), (.9, 1.8, .10), "ink", .03)
        for y in (-.62, .62):
            for s in (1, -1): wheel(b, s * .48, c + y, .17, .12, "steel", n=9)
        for y in (-.93, .93):
            b.tube([(-.58, c + y, .5), (-.58, c + y, 1.35), (.58, c + y, 1.35), (.58, c + y, .5)], .025, "mustard", W, 7, level=0); b.tube([(-.58, c + y, .95), (.58, c + y, .95)], .018, "mustard", W, 6, level=0)
    for x, y, z, t, w, d, h, c, tr in ((-.02, -.50, .52, 2, 1.0, .36, .66, "teal", "cream"), (0, -.02, .52, -2, .90, .40, .56, "maroon", "gold"), (.05, .48, .52, 3, 1.02, .38, .74, "tan", "leather"), (-.1, .0, 1.09, 8, .66, .30, .40, "navy", "tan"), (0, 2.02, .52, -3, 1.0, .40, .70, "red_dark", "tan"), (-.05, 2.52, .52, 4, .84, .36, .82, "olive", "cream"), (.02, 2.98, .52, 0, 1.04, .38, .58, "leather", "gold")):
        v = len(b.verts); _case(b, w, d, h, c, tr); _shift(b, v, _at(x, y, z, t))
    v = len(b.verts); b.block((0, 0, .13), (.62, .32, .26), "orange", .06); _shift(b, v, _at(0, 2.98, 1.12, 10))


# ------------------------------------------------------------------ the airport
def jet_airliner(b):
    """Short passenger jet, 21 m along Y, nose at -Y, 18 m between the wing tips."""
    R, zc, n = 1.55, 2.75, 32
    secs = [(-10.4, 2.42, .06, .06), (-10.2, 2.45, .42, .40), (-9.7, 2.52, .84, .80), (-9.0, 2.62, 1.20, 1.16), (-8.2, 2.70, 1.43, 1.41), (-7.2, zc, R, R), (5.0, zc, R, R), (6.8, 2.95, 1.34, 1.32), (8.6, 3.32, .92, .90), (10.0, 3.64, .46, .46), (10.5, 3.74, .12, .14)]
    def paint(i, j):
        t = 360 * (j + 1) / n
        return "ink" if i == 2 and 30 < t < 150 else "teal" if 206 < t < 334 else "white"
    _loft(b, secs, paint, n)
    skin = lambda s, y, up=0.0: (lambda u, v, o=0.0: (s * (math.sqrt(max(.01, R * R - (up + v) ** 2)) + .012 + o), y + s * u, zc + up + v))
    for s in (1, -1):
        for i in range(17):
            y = -6.2 + i * .66
            if i not in (5, 11): b.shape([(-.11, -.16), (.11, -.16), (.15, 0), (.11, .16), (-.11, .16), (-.15, 0)], "navy", skin(s, y, .28))
        for y in (-7.0, 5.0): [[b.shape([(-w, h * (k / 4 - 1)), (w, h * (k / 4 - 1)), (w, h * ((k + 1) / 4 - 1)), (-w, h * ((k + 1) / 4 - 1))], c, raise_by(skin(s, y, .05), o)) for k in range(8)] for w, h, c, o in ((.44, .82, "steel", 0), (.37, .75, "cream", .008))]
        b.text("SNACKAIR", .95, "teal", skin(s, -2.6, .92), 1)
        _wing(b, [(s * 1.1, -2.2, 2.4, 2.05, .46), (s * 4.6, -.1, 2.7, 2.35, .30), (s * 9.0, 2.5, 3.8, 2.75, .14)], "steel"); _wing(b, [(s * 8.95, 2.5, 3.8, 2.75, .14), (s * 9.12, 3.0, 4.0, 3.35, .08)], "red")
        _wing(b, [(s * .5, 7.6, 9.6, 3.55, .22), (s * 3.6, 9.3, 10.3, 3.85, .10)], "steel")
        b.turned([(.42, -1.55), (.60, -1.50), (.66, -1.2), (.64, .1), (.46, .95), (.30, 1.0)], "white", 26, (s * 3.7, -.35, 1.45), AY); b.turned([(.56, -1.56), (.62, -1.53), (.66, -1.42)], "red", 26, (s * 3.7, -.35, 1.45), AY)
        _disc(b, .55, "ink", (s * 3.7, -.35, 1.45), AY @ Matrix.Rotation(math.pi, 4, "X"), 26, 1.575); b.turned([(.17, 1.56), (.10, 1.68), (.01, 1.76)], "steel", 14, (s * 3.7, -.35, 1.45), AY @ Matrix.Rotation(math.pi, 4, "X")); b.block((s * 3.7, .1, 2.12), (.12, 1.5, .36), "steel", .04)
        b.tube([(s * 1.9, 1.5, .45), (s * 1.8, 1.5, 2.0)], .09, "steel", W, 9, level=0)
        for y in (1.05, 1.95): wheel(b, s * 1.9, y, .42, .34, "steel", n=20)
        b.block((s * 1.9, 1.5, .44), (.14, .9, .14), "charcoal", .03); wheel(b, s * .20, -7.6, .32, .20, "steel", n=18)
    b.tube([(0, -7.6, .32), (0, -7.5, 1.6)], .08, "steel", W, 9, level=0)
    _wing(b, [(3.95, 6.0, 10.0, 0, .34), (5.4, 7.7, 10.4, 0, .24), (7.6, 9.4, 10.9, 0, .12)], "red", True)
    for s in (1, -1): b.shape(circle(.52, 24), "cream", side(s * .165, s, 9.05, 5.35)); b.shape(circle(.20, 18), "red", raise_by(side(s * .165, s, 9.05, 5.35), .006))


def prop_plane(b):
    """Little high-wing plane, 6.4 m along Y, nose at -Y, 8.4 m wide."""
    n = 24
    def paint(i, j):
        t = 360 * (j + 1) / n
        return "ink" if i in (4, 5) and 14 < t < 166 else "cream" if 180 < t < 360 else "red"
    _loft(b, [(-2.75, 1.18, .30, .30), (-2.68, 1.18, .44, .42), (-1.75, 1.20, .52, .48), (-1.35, 1.24, .56, .52), (-1.0, 1.32, .58, .60), (-.55, 1.44, .60, .72), (.55, 1.44, .56, .72), (1.05, 1.36, .46, .56), (2.4, 1.34, .24, .28), (3.4, 1.36, .10, .16)], paint, n, 2.6)
    for s in (1, -1):
        b.block((s * .575, .55, 1.62), (.03, .08, .62), "red", .01)
        _wing(b, [(0, -.95, .62, 2.20, .24), (s * 2.6, -.95, .62, 2.24, .22), (s * 4.0, -.70, .56, 2.30, .12), (s * 4.2, -.4, .45, 2.31, .05)], "red"); _wing(b, [(s * 2.6, -.965, .635, 2.24, .235), (s * 3.0, -.90, .625, 2.255, .20)], "cream")
        b.tube([(s * .50, -.25, .92), (s * 2.3, -.20, 2.16)], .035, "cream", W, 8, level=0); _wing(b, [(0, 2.55, 3.35, 1.44, .10), (s * 1.25, 2.85, 3.40, 1.46, .05)], "red")
        b.tube([(s * .35, .20, .85), (s * .95, .25, .30)], .05, "cream", W, 8, level=0); wheel(b, s * 1.0, .25, .26, .17, "cream", n=18); b.block((s * 1.0, .25, .50), (.24, .52, .14), "red", .06)
    _wing(b, [(1.4, 2.35, 3.30, 0, .12), (2.3, 2.95, 3.55, 0, .06)], "red", True); b.tube([(0, -2.2, .85), (0, -2.28, .22)], .04, "cream", W, 7, level=0); wheel(b, 0, -2.3, .22, .14, "cream", n=16)
    m = AY @ Matrix.Rotation(math.pi, 4, "X"); b.turned([(.17, 2.74), (.17, 2.86), (.10, 3.02), (.01, 3.08)], "steel", 18, (0, 0, 1.18), m); b.turned([(.05, 2.78), (1.02, 2.795), (1.02, 2.80), (.05, 2.815)], "glass", 30, (0, 0, 1.18), m)
    b.block((0, -2.86, 1.18), (.17, .05, 1.96), "ink", .02, Matrix.Rotation(.35, 4, "Y"))
    for s in (1, -1): b.text("SNK 41", .30, "cream", lambda y, z, o=0, s=s: (s * (.485 - (.55 + s * y) * .163 + o), 1.60 + s * y, 1.40 + z), 1); b.ball((s * .24, -2.72, 1.36), (.06, .04, .06), "ink", W, 8, 6)


def scan_arch(b):
    """Walk-through metal detector. Outside 2.1 m, opening 1.5 m."""
    for s in (1, -1):
        b.block((s * .90, 0, 1.15), (.30, .70, 2.3), "white", .06); b.block((s * .90, 0, .05), (.40, .84, .10), "ink", .03); b.plain((s * .745, 0, 1.2), (.012, .10, 1.9), GLOW)
        for i in range(5): b.shape(circle(.035, 10), "leaf" if i < 3 else "red", front(-.352, s * .90, .55 + i * .28))
    b.block((0, 0, 2.38), (2.10, .74, .34), "teal", .08); b.text("BEEP?", .24, "cream", front(-.372, 0, 2.38), 1); b.text("BEEP!", .24, "cream", back(.372, 0, 2.38), 1)
    for s in (1, -1): b.turned([(.08, 2.54), (.09, 2.58), (.07, 2.68), (.02, 2.71)], "orange", 14, (s * .8, 0, 0))


def xray_belt(b):
    """Baggage scanner along X. The belt is at 0.80 and free from x = -0.9 to 0.9; the scanner is at +X."""
    b.block((.35, 0, .72), (3.7, .72, .14), "steel", .03); b.plain((.35, 0, .798), (3.6, .56, .008), "ink"); b.block((.35, 0, .36), (3.3, .60, .58), "charcoal", .04)
    for s in (1, -1): b.block((.35, s * .34, .80), (3.72, .05, .06), "mustard", .015)
    for i in range(6): b.turned([(.035, -.28), (.035, .28)], "steel", 8, (-1.36 + i * .085, 0, .785), AY)
    b.block((1.45, 0, 1.22), (1.05, .92, .96), "white", .10); b.block((1.45, 0, 1.70), (.80, .60, .08), "teal", .03); b.block((1.45, 0, .40), (1.0, .90, .72), "white", .06)
    for s in (1, -1):
        for k in range(5): b.plain((1.45 + s * .53, -.22 + k * .11, .98), (.012, .095, .36), "ink")
    b.shape([(-.36, -.26), (.36, -.26), (.36, .26), (-.36, .26)], "ink", front(-.462, 1.45, 1.26)); f = front(-.465, 1.45, 1.26)
    b.shape([(-.31, -.21), (.31, -.21), (.31, .21), (-.31, .21)], "leaf_dark", f); b.shape(circle(.12, 14, .08, -.02), "leaf", raise_by(f, .002)); b.shape(circle(.05, 12, .08, -.02), "leaf_dark", raise_by(f, .004)); b.shape([(-.24, -.10), (-.10, -.10), (-.10, .06), (-.24, .06)], "mustard", raise_by(f, .002))


def bag_carousel(b):
    """Baggage reclaim, 6.6 x 3 m. The belt is a loop at 0.46, 1.1 m from the middle line."""
    def loop(r, z, n=14): return [(1.8 + r * math.cos(a), r * math.sin(a), z) for a in [-math.pi / 2 + math.pi * k / n for k in range(n + 1)]] + [(-1.8 + r * math.cos(a), r * math.sin(a), z) for a in [math.pi / 2 + math.pi * k / n for k in range(n + 1)]]
    b.rings([loop(1.40, 0, 10), loop(1.42, .10, 10)], "ink", W, level=0); b.rings([loop(1.46, .08), loop(1.50, .14), loop(1.50, .40), loop(1.46, .46)], "steel", W, level=0); b.rings([loop(1.44, .44), loop(1.42, .468), loop(.70, .468)], "ink", W, level=0); b.rings([loop(.72, .44), loop(.72, .56), loop(.62, .62), loop(.34, .80)], "teal", W, level=0)
    for i in range(46):
        t = (i / 46) * (4 * 1.8 + 2 * math.pi * 1.08)
        a = 3.6; q = math.pi * 1.08
        if t < a: p, d = (-1.8 + t, -1.08), 0
        elif t < a + q: u = (t - a) / 1.08; p, d = (1.8 + 1.08 * math.sin(u), -1.08 * math.cos(u)), u
        elif t < 2 * a + q: p, d = (1.8 - (t - a - q), 1.08), 0
        else: u = (t - 2 * a - q) / 1.08; p, d = (-1.8 - 1.08 * math.sin(u), 1.08 * math.cos(u)), u
        v = len(b.verts); b.plain((0, 0, .470), (.022, .68, .012), "charcoal"); _shift(b, v, Matrix.Translation((p[0], p[1], 0)) @ Matrix.Rotation(d, 4, "Z"))
    b.block((0, 0, 1.36), (1.5, .66, 1.2), "white", .08); b.block((0, 0, 1.99), (1.6, .76, .10), "teal", .03)
    for g in (front(-.334, 0, 1.45), back(.334, 0, 1.45)): b.shape([(-.62, -.30), (.62, -.30), (.62, .30), (-.62, .30)], "ink", g); b.text("BAGS?", .34, "mustard", lambda x, y, g=g: g(x, y + .06, .003), 1); b.text("SOON", .14, "cream", lambda x, y, g=g: g(x, y - .20, .003), 1)
    for x, y, t, w, d, h, c, tr in ((2.72, .35, 70, .66, .30, .50, "maroon", "tan"), (2.55, -.62, 35, .56, .26, .60, "mustard", "ink"), (-2.75, -.2, 95, .70, .30, .46, "iris_blue", "cream"), (-2.35, .82, 140, .52, .28, .56, "leaf_dark", "tan")):
        v = len(b.verts); _case(b, w, d, h, c, tr); _shift(b, v, _at(x, y, .46, t))


# ------------------------------------------------------------------ the space centre
def moon_rocket(b):
    """The rocket, 17 m tall and 3 m thick, on four fins."""
    n = 32
    b.turned([(.70, .30), (1.02, .32), (.82, 1.10), (.62, 1.55)], "charcoal", n); b.turned([(.60, .42), (.94, .34)], GLOW, n); b.turned([(1.05, 1.45), (1.38, 1.60), (1.50, 2.0)], "steel", n)
    b.turned([(1.50, 2.0), (1.50, 3.0), (1.50, 4.0), (1.50, 6.6), (1.50, 7.3), (1.50, 9.4), (1.46, 10.3), (1.30, 11.7), (1.05, 13.0), (.74, 14.2), (.42, 15.2), (.12, 15.9), (.02, 16.0)], lambda i, j: ("ink" if (j // 4 + i) % 2 else "white") if i < 2 else "red" if i in (3, 8, 9, 10, 11) else "white", n)
    b.tube([(0, 0, 15.9), (0, 0, 17.0)], .035, "steel", W, 7, level=0); b.ball((0, 0, 17.0), .09, "red", W, 10, 7)
    for z in (4.0, 6.6, 7.3, 11.7): b.turned([(1.0, z - .05), (1.54 if z < 11 else 1.345, z - .05), (1.54 if z < 11 else 1.345, z + .05), (1.0, z + .05)], "steel", n)
    for i in range(4):
        m = Matrix.Rotation(math.pi / 2 * i + math.pi / 4, 4, "Z"); f = lambda r, z, y, m=m: tuple(m @ Vector((r, y, z)))
        prof = [(1.36, 1.7), (1.36, 5.2), (1.75, 4.6), (2.55, 2.4), (2.75, .35), (2.62, .02), (2.42, .02), (2.30, 1.0), (1.9, 1.7)]
        cx, cz = sum(p[0] for p in prof) / 9, sum(p[1] for p in prof) / 9
        b.rings([[f(cx + (r - cx) * k, cz + (z - cz) * k, y) for r, z in prof] for y, k in ((-.10, .94), (-.07, 1), (.07, 1), (.10, .94))], "red", W, level=0)
        b.turned([(.20, 0), (.24, .02), (.24, .10), (.14, .16)], "ink", 16, f(2.52, 0, 0))
    for z, r, rb in ((8.5, 1.5, .34), (10.9, 1.39, .26)):
        for t in (0, math.pi):
            m = Matrix.Rotation(t, 4, "Z") @ AY @ Matrix.Rotation(math.pi, 4, "X"); b.turned([(rb, r - .14), (rb + .10, r - .10), (rb + .10, r + .05), (rb, r + .07)], "gold", 24, (0, 0, z), m); _disc(b, rb, "iris_blue", (0, 0, z), m, 24, r + .073); _disc(b, rb * .3, "white", tuple(Vector((0, 0, z + rb * .35)) + Matrix.Rotation(t, 4, "Z") @ Vector((-rb * .3, 0, 0))), m, 10, r + .078)
    wrap = lambda t: (lambda x, z, o=0.0: (math.sin(t + x / 1.51) * (1.512 + o), -math.cos(t + x / 1.51) * (1.512 + o), 5.35 + z))
    for t in (0, math.pi): b.text("SNACK 1", 1.0, "navy", wrap(t), 1)
    h = wrap(0); b.sheet([[(h(-.42 + i * .14, -2.55 + j * 1.15 / 4 * 1.2), h(i * 0 - .42 + i * .14, 0, 0) and (math.sin((-.42 + i * .14) / 1.51), -math.cos((-.42 + i * .14) / 1.51), 0)) for i in range(7)] for j in range(5)], "orange", .02); b.ball(h(.26, -1.95, .02), .05, "ink", W, 8, 6)


def launch_gantry(b):
    """Red service tower, 2.6 x 2.6 m and 17.5 m tall. Two arms reach 2 m forward."""
    for sx in (1, -1):
        for sy in (1, -1): b.plain((sx * 1.15, sy * 1.15, 8.5), (.22, .22, 17.0), "red"); b.block((sx * 1.15, sy * 1.15, .15), (.5, .5, .30), "grey", .05)
    for i in range(8):
        z = .5 + i * 2.35
        for s in (1, -1):
            b.plain((0, s * 1.15, z), (2.1, .14, .14), "red"); b.plain((s * 1.15, 0, z), (.14, 2.1, .14), "red")
            if i < 7: q = s * (1 if i % 2 else -1); b.tube([(-q * 1.08, s * 1.15, z + .05), (q * 1.08, s * 1.15, z + 2.30)], .045, "red_dark", W, 5, level=0); b.tube([(s * 1.15, -q * 1.08, z + .05), (s * 1.15, q * 1.08, z + 2.30)], .045, "red_dark", W, 5, level=0)
        if i: b.plain((0, 0, z + .09), (2.2, 2.2, .05), "charcoal")
    b.block((0, .35, 8.4), (.95, .95, 16.0), "steel", .05); b.block((0, -.16, 1.35), (.80, .06, 2.0), "mustard", .02); b.plain((0, -.195, 1.35), (.02, .02, 1.96), "ink")
    for z, c in ((7.55, "white"), (12.25, "white")):
        for s in (1, -1): b.plain((s * .50, -2.10, z + .10), (.08, 1.9, .10), "red"); b.plain((s * .50, -2.10, z + 1.05), (.06, 1.9, .06), "red"); [b.plain((s * .50, -1.25 - k * .6, z + .58), (.05, .05, .90), "red") for k in range(4)]
        b.plain((0, -2.10, z + .16), (.95, 1.9, .05), "charcoal"); b.block((0, -3.0, z + .75), (1.2, .30, 1.4), c, .06)
    b.block((0, 0, 17.1), (2.7, 2.7, .20), "red_dark", .05); b.tube([(0, 0, 17.2), (0, 0, 18.6)], .05, "steel", W, 6, level=0); b.ball((0, 0, 18.6), .13, GLOW, W, 10, 7)
    for s in (1, -1): b.block((s * 1.0, -1.0, 17.38), (.36, .26, .30), "ink", .05); b.shape(circle(.11, 12), GLOW, front(-1.132, s * 1.0, 17.38))


def mission_console(b, wood=False):
    """3 m desk of a control room. The top is free at 0.78 from y = -0.5 to 0; keys and screens stand behind it."""
    b.block((0, .10, .36), (2.90, .80, .72), "navy", .04); b.block((0, -.02, .75), (3.0, 1.0, .06), "steel", .02); b.plain((0, .08, .05), (2.8, .70, .10), "ink"); b.plain((0, -.305, .40), (2.7, .012, .06), "orange")
    b.rings([[(x, y, z) for y, z in ((.02, .78), (.48, .78), (.48, 1.06), (.36, 1.06))] for x in (-1.46, 1.46)], "navy_dark", W, level=0)
    sl = lambda x, u, o=0.0: (x, .02 + u * .34 - o * .64, .78 + u * .28 + o * .77)
    for i in range(24):
        x = -1.32 + (i % 12) * .24; u = .26 + .36 * (i // 12); b.shape([(x + dx, u + dy) for dx, dy in ((-.055, -.09), (.055, -.09), (.055, .09), (-.055, .09))], ("red", "mustard", "leaf", "cream", "teal", "orange", "cream")[i * 5 % 7], raise_by(sl, .006))
    for i, (x, w) in enumerate(((-1.0, .84), (0, .92), (1.0, .84))):
        b.block((x, .38, 1.36), (w, .16, .62), "charcoal", .05); f = front(.296, x, 1.36); b.shape([(-w / 2 + .06, -.24), (w / 2 - .06, -.24), (w / 2 - .06, .24), (-w / 2 + .06, .24)], ("leaf_dark", "navy_dark", "teal")[i], f); g = raise_by(f, .003)
        if i == 0: [b.shape([(-.28 + k * .12, -.18), (-.20 + k * .12, -.18), (-.20 + k * .12, -.18 + .10 + .28 * noise(k)), (-.28 + k * .12, -.18 + .10 + .28 * noise(k))], "leaf", g) for k in range(5)]
        if i == 1: b.shape(circle(.15, 20, -.12, 0), "iris_blue", g); b.shape([(-.10, -.02), (.33, .13), (.33, .15), (-.10, .0)], "mustard", raise_by(g, .002)); b.shape(circle(.035, 10, .32, .14), "red", raise_by(g, .004))
        if i == 2: b.text("T-08", .22, "mustard", raise_by(g, .001), 1)


def centrifuge(b):
    """Astronaut spinner: an arm of 7.4 m along X on a round base."""
    b.turned([(1.25, 0), (1.25, .10), (1.05, .16), (.62, .22), (.55, .95), (.72, 1.0), (.72, 1.16), (.40, 1.20)], "steel", 32); b.turned([(1.30, .02), (1.34, .04), (1.30, .06)], "mustard", 32)
    b.block((.2, 0, 1.36), (5.6, .46, .34), "white", .08); b.block((.2, 0, 1.36), (5.62, .20, .36), "orange", .05); b.turned([(.46, 1.20), (.46, 1.60), (.30, 1.72), (.02, 1.76)], "navy", 28)
    for s in (1, -1): b.tube([(-2.3, s * .16, 1.52), (0, s * .10, 2.15), (2.5, s * .16, 1.52)], .03, "steel", W, 7, level=0)
    b.tube([(0, 0, 1.7), (0, 0, 2.2)], .06, "steel", W, 8, level=0)
    _loft(b, [(-.92, 1.30, .30, .34), (-.80, 1.30, .62, .62), (-.4, 1.30, .76, .78), (.4, 1.30, .76, .78), (.80, 1.30, .62, .62), (.92, 1.30, .30, .34)], lambda i, j: "white" if i in (0, 4) or j % 24 > 11 else "white", 24, 2.6)
    b.verts[-6 * 24:] = [(x + 3.1, y, z) for x, y, z in b.verts[-6 * 24:]]
    for s in (1, -1): b.turned([(.30, .73), (.38, .75), (.38, .80), (.30, .82)], "orange", 22, (3.1, 0, 1.42), AX if s > 0 else AX @ Matrix.Rotation(math.pi, 4, "Y")); _disc(b, .31, "ink", (3.1, 0, 1.42), AX if s > 0 else AX @ Matrix.Rotation(math.pi, 4, "Y"), 22, .823)
    b.text("WHEEE", .26, "navy", front(-.90, 3.1, .0) if False else (lambda x, z, o=0: (3.1 + x, -.925 - o, 1.30 + z)), 1)
    b.block((-2.9, 0, 1.30), (1.0, 1.0, .90), "charcoal", .10); b.text("2 T", .40, "mustard", front(-.503, -2.9, 1.30), 1); b.text("2 T", .40, "mustard", back(.503, -2.9, 1.30), 1)


def space_suit(b, light=False):
    """A suit on its stand, 1.95 m tall."""
    n = 12 if light else 20
    b.turned([(.42, 0), (.44, .03), (.40, .07)], "navy", n); b.tube([(0, .16, .05), (0, .16, 1.3)], .03, "steel", W, 7, level=0)
    b.rings([[(w * math.cos(2 * math.pi * k / n), d * math.sin(2 * math.pi * k / n), z) for k in range(n)] for z, w, d in ((.86, .17, .14), (.95, .235, .18), (1.12, .245, .19), (1.34, .27, .20), (1.48, .23, .17), (1.55, .14, .13))], "white", W, level=0)
    b.block((0, .24, 1.22), (.44, .20, .62), "steel", .05); b.block((0, -.20, 1.24), (.26, .08, .20), "charcoal", .02)
    for i, c in enumerate(("red", "leaf", "mustard")): b.ball((-.07 + i * .07, -.245, 1.26), .018, c, W, 7, 5)
    b.turned([(.15, 1.53), (.185, 1.56), (.185, 1.60), (.15, 1.62)], "orange", n); b.ball((0, 0, 1.76), (.205, .205, .20), "white", W, n, 10); b.ball((0, -.06, 1.765), (.165, .165, .135), "gold", W, n, 10)
    for s in (1, -1):
        b.tube([(s * .20, 0, 1.43), (s * .33, .0, 1.30), (s * .37, -.03, 1.08), (s * .36, -.10, .88)], [.085, .095, .085, .075], "white", W, n // 2 + 2, level=0); b.turned([(.085, -.03), (.092, 0), (.085, .03)], "orange", n, (s * .37, -.05, 1.0)); b.ball((s * .355, -.12, .80), (.07, .075, .09), "orange", W, 9, 7)
        b.tube([(s * .11, 0, .95), (s * .13, -.01, .60), (s * .13, .01, .22)], [.115, .115, .10], "white", W, n // 2 + 2, level=0); b.turned([(.11, -.03), (.118, 0), (.11, .03)], "orange", n, (s * .13, 0, .42)); b.block((s * .13, -.05, .145), (.18, .34, .16), "grey", .05)
    b.block((-.33, -.02, 1.36), (.02, .10, .08), "red", .005)


def space_capsule(b):
    """The first snack in orbit came back in this. 3.2 m wide, 2.9 m tall."""
    n = 32; b.turned([(1.0, .02), (1.52, .10), (1.62, .24), (1.56, .36)], "brown", n); b.turned([(1.56, .36), (1.58, .42), (.72, 2.30), (.64, 2.36)], lambda i, j: "steel" if i != 1 else ("grey" if j % 8 < 4 else "steel"), n); b.turned([(.66, 2.34), (.60, 2.42), (.60, 2.72), (.50, 2.84)], "charcoal", n)
    slope = math.atan2(.86, 1.88)
    def wall(t, z): m = Matrix.Rotation(t, 4, "Z"); r = 1.58 - (z - .42) * .86 / 1.88; return lambda x, y, o=0.0: tuple(m @ Vector((x, -(r - y * math.sin(slope)) - (o + .012) * math.cos(slope), z + y * math.cos(slope) + o * math.sin(slope))))
    f = wall(0, 1.2); b.shape([(-.42, -.52), (.42, -.52), (.34, .52), (-.34, .52)], "charcoal", raise_by(f, .02)); b.shape([(-.35, -.45), (.35, -.45), (.28, .45), (-.28, .45)], "grey", raise_by(f, .03)); b.shape(circle(.15, 18, 0, .12), "navy", raise_by(f, .04))
    for t in (-.9, .9): b.shape(circle(.17, 18), "gold", wall(t, 1.45)); b.shape(circle(.125, 18), "navy", raise_by(wall(t, 1.45), .01))
    b.text("CRUMB 7", .28, "red_dark", lambda x, y, o=0: wall(2.2 + x / 1.25, .95)(0, y, o + .012), 1); b.text("USED", .20, "red_dark", lambda x, y, o=0: wall(-2.2 + x / 1.25, .95)(0, y, o + .012), 1)


# ------------------------------------------------------------------ the volcano
def doom_cake(b):
    """Doctor Crunch's doomsday dessert: three tiers, a warhead and a clock that runs. 4.6 m tall, 4.4 m wide."""
    n = 40; b.turned([(2.20, 0), (2.20, .16), (2.05, .22), (1.95, .50), (2.05, .56)], "charcoal", n); b.turned([(2.06, .24), (2.09, .28), (2.06, .32)], "red", n)
    for r, z, h, c in ((1.75, .56, .95, "cream"), (1.22, 1.51, .85, "maroon"), (.76, 2.36, .70, "cream")):
        b.turned([(r, z), (r + .02, z + .04), (r + .02, z + h - .12), (r - .06, z + h), (.02, z + h)], c, n)
        drip = "red" if c == "cream" else "cream"; k = int(r * 11)
        b.rings([[((r + e) * math.cos(a), (r + e) * math.sin(a), zz - (.16 + .16 * noise(int(j / 2), int(r * 10))) * low * (.5 + .5 * math.cos(j * math.pi))) for j, a in [(j, math.pi * 2 * j / (2 * k)) for j in range(2 * k)]] for e, zz, low in ((.030, z + h - .10, 1), (.045, z + h - .05, 0), (-.04, z + h + .035, 0), (-.18, z + h + .035, 0))], drip, W, level=0)
        for i in range(k): a = 2 * math.pi * (i + .25) / k; b.ball(((r + .04) * math.cos(a), (r + .04) * math.sin(a), z + .05), .085, "white" if c == "cream" else "mustard", W, 8, 6)
    b.turned([(.30, 3.06), (.34, 3.12), (.34, 3.75), (.28, 4.10), (.15, 4.42), (.01, 4.60)], lambda i, j: "red" if i > 1 else "steel", 26); b.turned([(.345, 3.40), (.36, 3.43), (.345, 3.46)], "mustard", 26)
    for i in range(4): a = i * math.pi / 2 + .78; b.block((.42 * math.cos(a), .42 * math.sin(a), 3.24), (.26, .05, .36), "red", .015, Matrix.Rotation(a, 4, "Z"))
    for i in range(6):        # candles that are really dynamite
        a = i * math.pi / 3; p = (.95 * math.cos(a), .95 * math.sin(a), 0); b.turned([(.055, 2.38), (.06, 2.40), (.06, 2.78), (.05, 2.80)], "red_dark", 10, p); b.tube([(p[0], p[1], 2.79), (p[0] + .02, p[1], 2.88)], .010, "cream", W, 5, level=0); b.ball((p[0] + .02, p[1], 2.92), (.03, .03, .05), GLOW, W, 7, 5)
    b.block((0, -1.80, 1.10), (1.15, .16, .52), "ink", .05); b.text("0 08 00", .40, "red", front(-1.884, 0, 1.10), 1); b.block((0, -1.78, .72), (.5, .10, .14), "steel", .03)
    for s, c in ((1, "red"), (-1, "mustard")): b.tube([(s * .55, -1.80, 1.0), (s * .95, -1.72, .85), (s * 1.10, -1.78, .55), (s * 1.0, -2.0, .30)], .035, c, W, 8, level=0)
    for s in (1, -1): b.block((s * 1.75, 0, 1.0), (.5, .7, 1.0), "steel", .08, Matrix.Rotation(0, 4, "Z")); b.tube([(s * 1.8, 0, 1.5), (s * 1.7, 0, 1.95), (s * 1.25, 0, 2.05)], .07, "steel", W, 9, level=0)


def laser_cannon(b):
    """Pointed at something expensive. 4.4 m along Y, muzzle at -Y, 2.6 m tall."""
    b.turned([(1.10, 0), (1.10, .12), (.95, .18), (.55, .24), (.50, .70), (.62, .76)], "charcoal", 30); b.turned([(1.115, .04), (1.13, .06), (1.115, .08)], "mustard", 30); b.block((0, .1, 1.0), (.30, .70, .60), "steel", .06)
    for s in (1, -1): b.block((s * .52, .1, 1.35), (.14, .60, 1.25), "steel", .05); b.turned([(.20, 0), (.20, .10), (.12, .13)], "red", 18, (s * .58, .1, 1.70), AX if s > 0 else AX @ Matrix.Rotation(math.pi, 4, "Y"))
    m = AY @ Matrix.Rotation(math.pi, 4, "X"); at = (0, 0, 1.70)
    b.turned([(.20, -1.75), (.40, -1.70), (.46, -1.55), (.46, -.55), (.40, -.40), (.40, .35), (.30, .55), (.20, .60), (.17, 1.95), (.12, 2.0)], lambda i, j: "red" if i in (1, 2) else "white" if i in (3, 4) else "steel", 26, at, m)
    for y, r in ((.85, .40), (1.15, .35), (1.45, .30), (1.72, .25)): b.turned([(.17, y - .04), (r, y - .03), (r, y + .03), (.17, y + .04)], "orange", 24, at, m)
    b.turned([(.10, 1.98), (.17, 2.05), (.13, 2.20), (.01, 2.28)], GLOW, 16, at, m); b.block((0, -.05, 2.26), (.16, .60, .16), "ink", .05); b.block((0, .5, 2.16), (.12, .12, .16), "ink", .03)
    for i in range(3): b.tube([(-.22 + i * .22, 1.55, 1.95 - abs(i - 1) * .1), (-.3 + i * .3, 1.95, 1.5), (-.25 + i * .25, 1.75, .6), (-.4 + i * .4, 1.3, .06)], .04, ("red", "ink", "mustard")[i], W, 8, level=0)
    b.text("DO NOT", .17, "ink", lambda y, z, o=0: (.465 + o, .95 + y, 1.72 + z), 1)


def laser_shark(b):
    """A shark, 3 m along Y, nose at -Y, with a small laser strapped on. Put it 0.45 m into the water."""
    n = 20
    _loft(b, [(-1.50, .62, .05, .05), (-1.38, .62, .20, .15), (-1.05, .60, .34, .28), (-.5, .58, .44, .40), (.1, .60, .40, .42), (.7, .64, .24, .28), (1.15, .68, .11, .14), (1.40, .70, .05, .07)], lambda i, j: "white" if 200 < 360 * (j + 1) / n < 340 else "grey", n)
    _wing(b, [(.92, -.28, .42, 0, .10), (1.20, .10, .52, 0, .07), (1.45, .38, .58, 0, .03)], "grey", True); _wing(b, [(.70, 1.22, 1.52, 0, .06), (1.0, 1.45, 1.72, 0, .05), (1.30, 1.72, 1.86, 0, .02)], "grey", True); _wing(b, [(.72, 1.22, 1.50, 0, .06), (.50, 1.38, 1.60, 0, .04), (.30, 1.55, 1.66, 0, .02)], "grey", True)
    for s in (1, -1):
        _wing(b, [(s * .34, -.55, -.10, .45, .07), (s * .75, -.25, .10, .36, .05), (s * 1.05, .05, .18, .30, .02)], "grey"); b.ball((s * .265, -1.08, .70), .035, "ink", W, 8, 6)
        for k in range(3): b.shape([(-.012, -.10), (.012, -.10), (.012, .10), (-.012, .10)], "charcoal", lambda y, z, o=0, s=s, k=k: (s * (.424 + k * .012 + o), -.62 + k * .09 + s * y, .60 + z))
    for i in range(9): t = -.62 + i * .155; y = -1.30 + .30 * abs(t); b.turned([(.022, .05), (.002, 0)], "white", 5, (.27 * math.sin(t), y, .50), None)
    b.tube([(.385 * math.cos(a), -.90, .595 + .335 * math.sin(a)) for a in [2 * math.pi * k / 20 for k in range(21)]], .022, "red", W, 6, level=0); b.block((0, -.95, .93), (.18, .30, .12), "ink", .04); b.turned([(.055, 0), (.055, .42), (.075, .44), (.075, .50)], "steel", 14, (0, -.98, 1.02), AY @ Matrix.Rotation(math.pi, 4, "X")); b.ball((0, -1.49, 1.02), .05, GLOW, W, 9, 7)


def lava_rock(b, seed=0):
    """Basalt columns, 2.6 x 2 m and up to 3.6 m tall."""
    for i, (x, y, r, h) in enumerate(((0, .15, .62, 3.5), (-.80, .20, .55, 2.5), (.82, .10, .56, 2.9), (-.38, -.52, .50, 1.6), (.48, -.55, .50, 1.1), (-1.10, -.42, .36, .7))):
        t = noise(i, 3 + seed); k = h * (.92 + .16 * noise(i, seed)); lean = .05 * (noise(i, 5) - .5)
        b.rings([[(x + q * r * math.cos(a) + lean * z, y + q * r * math.sin(a), z + (.10 * math.cos(a + t * 6) if j > 1 else 0)) for a in [t + math.pi / 3 * c for c in range(6)]] for j, (z, q) in enumerate(((0, 1.06), (k * .5, 1.0), (k - .10, .97), (k, .84)))], lambda q, c, i=i: ("charcoal", "black", "charcoal", "ink", "charcoal", "black")[i], W, level=0)


def lava_pool(b):
    """Crust floating on lava, 3.6 x 3.6 m, flat. Lay it on an orange floor."""
    b.shape(circle(1.80, 22), "orange", top(.004)); [b.shape(circle(.16 + .12 * noise(i, 4), 9, 1.5 * math.sqrt((i + .3) / 9) * math.cos(i * 2.4 + 1.1), 1.5 * math.sqrt((i + .3) / 9) * math.sin(i * 2.4 + 1.1)), GLOW if i % 2 else "mustard", top(.012 + i * .0008)) for i in range(9)]
    for i in range(12):
        a, r = i * 2.4, 1.62 * math.sqrt((i + .6) / 12); s = .30 + .20 * noise(i); k = 7
        b.rings([[(r * math.cos(a) + q * s * (.75 + .5 * noise(i * 9 + c)) * math.cos(c * 6.2832 / k), r * math.sin(a) + q * s * (.75 + .5 * noise(i * 9 + c)) * math.sin(c * 6.2832 / k), z) for c in range(k)] for q, z in ((1.0, 0), (1.0, .05), (.80, .09))], ("ink", "red_dark", "maroon")[i % 3], W, level=0)


def mono_pod(b):
    """Monorail pod, 5 m along Y, nose at -Y. It rides over a beam 0.5 m wide and 0.6 m high."""
    n = 28
    def paint(i, j):
        t = 360 * (j + 1) / n
        if i in (2, 3, 4) and 24 < t < 156: return "ink"
        if i in (6, 8) and (t < 62 or 118 < t < 182): return "ink" if 8 < t < 62 or 118 < t < 172 else "red"
        return "steel" if 196 < t < 344 else "white" if 62 < t < 118 else "red"
    _loft(b, [(-2.62, 1.25, .10, .10), (-2.50, 1.27, .48, .36), (-2.15, 1.36, .82, .62), (-1.75, 1.46, 1.00, .82), (-1.30, 1.55, 1.08, .94), (-.95, 1.58, 1.10, .98), (-.75, 1.58, 1.10, .98), (.45, 1.58, 1.10, .98), (.65, 1.58, 1.10, .98), (1.9, 1.58, 1.10, .98), (2.25, 1.54, 1.00, .88), (2.50, 1.50, .70, .60), (2.55, 1.50, .40, .34)], paint, n, 2.8)
    for s in (1, -1): b.block((s * .52, 0, .50), (.34, 4.0, .72), "charcoal", .10); b.block((s * .72, 0, .52), (.06, 3.6, .10), "mustard", .02); b.ball((s * .52, -2.44, 1.10), (.12, .07, .08), GLOW, W, 12, 7); b.text("CRUNCH", .34, "white", side(s * 1.106, s, .0, 1.12), 1); b.block((s * .52, 2.52, 1.36), (.22, .06, .12), "red_dark", .02)
    b.turned([(.30, 2.52), (.36, 2.56), (.30, 2.64)], "charcoal", 20, (0, .8, 0)); b.tube([(0, 1.5, 2.5), (0, 1.7, 3.0)], .02, "steel", W, 6, level=0); b.ball((0, 1.7, 3.02), .05, "red", W, 8, 6)


def crunch_sign(b):
    """The villain's mark: a biscuit with a bite, a monocle and a moustache. 2.6 m, centred; the wall is y = 0."""
    ring(b, 1.18, .10, "gold", (0, -.08, 0), AY, 40, 8); b.turned([(1.16, .02), (1.16, .08)], "red_dark", 40, (0, 0, 0), AY @ Matrix.Rotation(math.pi, 4, "X"))
    pts = []
    for i in range(40):
        a = math.radians(62) + math.radians(296) * i / 39; pts.append((.86 * math.cos(a), .86 * math.sin(a)))
    bite = [(.80, -.40), (.58, -.34), (.52, -.12), (.62, .02), (.44, .14), (.42, .40), (.56, .52)]
    face = [(.86 * math.cos(math.radians(d)), .86 * math.sin(math.radians(d))) for d in range(50, 331, 8)] + bite[1:6]
    f = front(-.085); b.shape(face, "tan", f); [b.shape(circle(.075, 12, x, z), "brown", raise_by(f, .003)) for x, z in ((-.52, .40), (-.05, .62), (-.62, -.12), (.10, -.62), (-.30, -.62), (.12, .20))]
    b.ball((-.34, -.10, .16), (.10, .03, .12), "white", W, 14, 8); b.ball((-.33, -.125, .15), (.045, .02, .055), "ink", W, 9, 6); ring(b, .155, .022, "gold", (-.34, -.12, .16), AY, 22, 6); b.tube([(-.50, -.12, .16), (-.62, -.12, -.10), (-.60, -.12, -.40)], .010, "gold", W, 5, level=0)
    b.ball((.16, -.10, .16), (.09, .03, .10), "white", W, 14, 8) if False else None; b.block((-.34, -.115, .36), (.30, .03, .06), "ink", .012, Matrix.Rotation(-.35, 4, "Y"))
    for s in (1, -1): b.tube([(-.10, -.12, -.16), (-.10 + s * .20, -.12, -.24), (-.10 + s * .38, -.12, -.18), (-.10 + s * .46, -.12, -.02)], [.05, .075, .045, .012], "ink", W, 8, .6, level=0)


# ------------------------------------------------------------------ the moon
def moon_saucer(b):
    """Flying saucer, 6 m across, 2.9 m tall, on three legs."""
    n = 40; b.turned([(.60, .92), (1.5, 1.0), (2.75, 1.38), (3.0, 1.52), (3.02, 1.58), (2.8, 1.68), (1.75, 1.98), (1.35, 2.06)], lambda i, j: "steel" if i != 2 else "teal", n); b.turned([(1.40, 2.02), (1.44, 2.08), (1.40, 2.16), (1.24, 2.18)], "gold", n); b.turned([(1.28, 2.16), (1.20, 2.46), (.94, 2.74), (.50, 2.90), (.02, 2.95)], "glass", 30)
    b.turned([(.62, .94), (.50, .80), (.30, .78)], GLOW, 24)
    for i in range(14): a = 2 * math.pi * i / 14; b.ball((2.42 * math.cos(a), 2.42 * math.sin(a), 1.80), (.13, .13, .09), GLOW if i % 2 else "red", W, 10, 7)
    for i in range(3):
        a = 2 * math.pi * i / 3 + math.pi / 6; c, s = math.cos(a), math.sin(a); b.tube([(1.7 * c, 1.7 * s, 1.15), (2.25 * c, 2.25 * s, .12)], .07, "charcoal", W, 9, level=0); b.turned([(.32, 0), (.34, .05), (.16, .13)], "charcoal", 18, (2.28 * c, 2.28 * s, 0))
    m = Matrix.Rotation(math.radians(-28), 4, "X"); b.block((0, -2.05, .52), (.75, 1.9, .06), "charcoal", .02, Matrix.Rotation(math.radians(28), 4, "X"))
    for i in range(5): y = -1.4 - i * .32; b.plain((0, y, .52 - (y + 2.05) * -.532 + .045), (.62, .05, .03), "mustard")
    b.ball((0, -1.02, 2.50), (.05, .05, .05), "white", W, 7, 5); b.tube([(0, 0, 2.92), (0, 0, 3.25)], .02, "steel", W, 6, level=0); b.ball((0, 0, 3.28), .06, "red", W, 9, 7)


def moon_rover(b):
    """Open buggy, 3.3 m along Y, nose at -Y."""
    b.block((0, 0, .62), (1.25, 2.7, .12), "steel", .03); b.block((0, -1.25, .72), (1.1, .50, .16), "orange", .05)
    for s in (1, -1):
        for y in (-1.15, 1.15):
            b.turned([(.30, -.15), (.44, -.14), (.46, -.08), (.46, .08), (.44, .14), (.30, .15)], "grey", 22, (s * .92, y, .46), AX); b.turned([(.28, -.10), (.28, .10)], "gold", 18, (s * .92, y, .46), AX); b.block((s * .92, y, .99), (.36, .90, .05), "orange", .02); b.tube([(s * .5, y, .58), (s * .80, y, .46)], .05, "charcoal", W, 7, level=0); b.tube([(s * .60, y, .66), (s * .85, y, .97)], .025, "steel", W, 6, level=0)
            [b.tube([(s * .92 - .15, y + .455 * math.cos(a), .46 + .455 * math.sin(a)), (s * .92 + .15, y + .455 * math.cos(a), .46 + .455 * math.sin(a))], .025, "charcoal", W, 4, level=0) for a in [k * math.pi / 5 + .15 for k in range(10)]]
        b.block((s * .34, .02, .78), (.50, .50, .10), "white", .04); b.block((s * .34, .28, 1.08), (.50, .09, .54), "white", .04); b.ball((s * .42, -1.52, .74), (.10, .05, .08), GLOW, W, 10, 6)
    b.block((0, -.42, .95), (.10, .10, .62), "charcoal", .02); b.block((0, -.44, 1.28), (.42, .10, .26), "ink", .03); b.block((0, .85, .92), (1.0, .72, .46), "gold", .05); b.block((0, .85, 1.17), (.80, .5, .06), "cream", .02)
    b.tube([(.45, -.95, .7), (.45, -.95, 1.75)], .025, "steel", W, 6, level=0); q = Matrix.Rotation(math.radians(40), 4, "X"); b.turned([(.02, 0), (.20, .03), (.36, .12), (.37, .13), (.20, .05), (.02, .02)], "gold", 22, (.45, -.95, 1.78), q); b.tube([(-.52, 1.15, 1.1), (-.52, 1.15, 2.2)], .012, "steel", W, 5, level=0); b.shape([(0, 0), (.42, .04), (.42, .26), (0, .28)], "red", front(1.148, -.51, 1.88)); b.shape([(0, 0), (-.42, .04), (-.42, .26), (0, .28)][::-1], "red", back(1.152, -.51, 1.88))


def hydro_rack(b, light=False):
    """Salad under lamps, 2.6 m along X, 0.8 m deep, 2.3 m tall."""
    for s in (1, -1):
        for y in (-.34, .34): b.plain((s * 1.26, y, 1.15), (.06, .06, 2.3), "steel")
    for k, z in enumerate((.36, 1.00, 1.64)):
        b.block((0, 0, z), (2.5, .74, .20), "white", .03) if not light else b.plain((0, 0, z), (2.5, .74, .20), "white"); b.plain((0, 0, z + .105), (2.38, .62, .012), "soil"); b.plain((0, 0, z + .555), (2.3, .12, .03), GLOW); b.plain((0, 0, z + .59), (2.5, .30, .04), "steel")
        for i in range(5 if light else 9):
            x = -1.06 + i * (.53 if light else .265); y = .12 * (1 if i % 2 else -1); c = ("leaf", "leaf_dark", "grass")[(i + k) % 3]
            if k == 1: b.tube([(x, y, z + .10), (x + .02, y, z + .42)], .012, "leaf_dark", W, 5, level=0); [b.ball((x + .07 * math.cos(q * 2.1), y + .07 * math.sin(q * 2.1), z + .22 + q * .07), .038, "red", W, 7, 5) for q in range(3)]; blob(b, (x, y, z + .42), .09, c, i, .3, 7, 5)
            else: blob(b, (x, y, z + .20), .125, c, i + k * 5, .45, 8, 5)
    b.tube([(-1.30, .30, .05), (-1.34, .30, 1.2), (-1.30, .30, 2.2)], .03, "iris_blue", W, 7, level=0); b.block((0, 0, 2.30), (2.6, .78, .05), "steel", .015)


def cheese_rock(b, light=False):
    """An outcrop of moon cheese, 2.8 m wide and 1.9 m tall."""
    for (x, y, z, r, s) in ((0, .1, .55, 1.15, 3), (-.80, -.25, .30, .72, 11), (.86, -.15, .38, .78, 23)):
        n, m = (10, 6) if light else (18, 11); blob(b, (x, y, z), r, "mustard", s, .10, n, m, 1.0)
        for i in range(0 if light else 9):
            zz = .85 - 1.15 * (i + .5) / 9; a = i * 2.4 + s; q = math.sqrt(1 - zz * zz); w = Vector((q * math.cos(a), q * math.sin(a), zz)); k = .10 + .09 * noise(i, s); rot = Vector((0, 0, 1)).rotation_difference(w).to_matrix().to_4x4(); p = Vector((x, y, z)) + w * r * .985
            if p.z > .2: b.turned([(k * 1.25, -.05), (k * 1.18, .045), (k * .92, .06), (k * .80, .02), (.004, .0)], "gold", 12, tuple(p), rot); b.shape(circle(k * .80, 12), "brass", lambda u, v, o=0, p=p, rot=rot: tuple(p + rot @ Vector((u, v, .024 + o))))


def mine_cart(b):
    """Cart full of cheese, 1.9 m along X, on 0.8 m rails."""
    b.rings([[(sx * w, sy * d, z) for sx, sy in ((1, -1), (1, 1), (-1, 1), (-1, -1))] for w, d, z in ((.62, .36, .34), (.92, .52, 1.02), (.85, .46, 1.02), (.72, .38, .80))], "steel", W, level=0); b.block((0, 0, .32), (1.35, .60, .10), "ink", .03)
    for s in (1, -1):
        b.tube([(-.95, s * .53, 1.02), (.95, s * .53, 1.02)], .035, "orange", W, 7, level=0); b.tube([(s * .95, -.53, 1.02), (s * .95, .53, 1.02)], .035, "orange", W, 7, level=0)
        for x in (.42, -.42): b.turned([(.20, -.05), (.20, .03), (.25, .04), (.25, .06)], "charcoal", 18, (x, s * .40, .20), AY if s < 0 else AY @ Matrix.Rotation(math.pi, 4, "X"))
    for i, (x, y, z, r) in enumerate(((-.45, .05, 1.02, .30), (.12, -.10, 1.06, .34), (.55, .08, .98, .26), (-.12, .16, 1.22, .24), (.32, .12, 1.26, .20))): blob(b, (x, y, z), r, "mustard" if i % 2 else "gold", i * 5, .22, 9, 6)
    b.text("BRIE", .26, "ink", lambda x, z, o=0: (x, -.44 - (z + .02) * .235 - .006 - o, .70 + z), 1)


def moon_dish(b):
    """Radio dish that phones home, 4 m tall."""
    b.turned([(.75, 0), (.75, .14), (.45, .20)], "charcoal", 24)
    for i in range(3): a = i * 2.094 + .5; b.tube([(.60 * math.cos(a), .60 * math.sin(a), .12), (.10 * math.cos(a), .10 * math.sin(a), 1.75)], .06, "steel", W, 8, level=0)
    b.turned([(.20, 1.6), (.24, 1.66), (.24, 1.95), (.14, 2.05)], "orange", 20); q = Matrix.Rotation(math.radians(48), 4, "X"); at = (0, -.05, 2.10)
    b.turned([(.12, .05), (.80, .22), (1.35, .62), (1.62, 1.02), (1.65, 1.04), (1.60, 1.06), (1.32, .70), (.78, .30), (.02, .14)], lambda i, j: "white" if i > 4 or j % 6 else "steel", 36, at, q)
    for i in range(3): a = i * 2.094; b.tube([tuple(Vector(at) + q @ Vector((1.2 * math.cos(a), 1.2 * math.sin(a), .58))), tuple(Vector(at) + q @ Vector((.05 * math.cos(a), .05 * math.sin(a), 1.55)))], .025, "steel", W, 6, level=0)
    b.ball(tuple(Vector(at) + q @ Vector((0, 0, 1.60))), .13, "red", W, 12, 8)


def earth_globe(b):
    """Home, seen from the moon. A ball of 10 m, centred."""
    n, m = 64, 32
    def paint(i, j):
        la, lo = math.pi * (i + 1) / m - math.pi / 2, 2 * math.pi * j / n
        w = math.sin(lo * 2 + 1.3 + math.sin(la * 3)) * .6 + math.sin(lo * 3 - la * 4 + .6) * .5 + math.sin(la * 5 + lo) * .4
        return "white" if abs(la) > 1.25 else ("leaf" if w < .95 else "olive") if w > .55 else "iris_blue"
    b.ball((0, 0, 0), 5.0, paint, W, n, m)
    for i in range(16):
        z = .8 - 1.6 * (i + .5) / 16; a = i * 2.4; q = math.sqrt(1 - z * z); w = Vector((q * math.cos(a), q * math.sin(a), z)); m2 = Matrix.Rotation(a + math.pi / 2, 4, "Z")
        for dx, dz, s in ((0, 0, .8), (.7, .10, .55), (-.65, -.12, .5)): b.ball(tuple(w * 4.98 + m2 @ Vector((dx, 0, dz))), (s, .16, s * .32), "white", W, 9, 5, m2)


for _n, _f in (("station_clock", station_clock), ("departure_board", departure_board), ("coach_car", coach_car), ("express_engine", express_engine), ("luggage_train", luggage_train), ("luggage_pile", luggage_pile),
               ("jet_airliner", jet_airliner), ("prop_plane", prop_plane), ("scan_arch", scan_arch), ("xray_belt", xray_belt), ("bag_carousel", bag_carousel),
               ("moon_rocket", moon_rocket), ("launch_gantry", launch_gantry), ("mission_console", mission_console), ("centrifuge", centrifuge), ("space_capsule", space_capsule),
               ("doom_cake", doom_cake), ("laser_cannon", laser_cannon), ("laser_shark", laser_shark), ("lava_rock", lava_rock), ("lava_pool", lava_pool), ("mono_pod", mono_pod), ("crunch_sign", crunch_sign),
               ("moon_saucer", moon_saucer), ("moon_rover", moon_rover), ("mine_cart", mine_cart), ("moon_dish", moon_dish), ("earth_globe", earth_globe)):
    PROPS[_n] = (_f, ())
for _n, _f in (("space_suit", space_suit), ("hydro_rack", hydro_rack), ("cheese_rock", cheese_rock)):
    PROPS[_n] = (_f, (1, 1))
for _n, _w, _c, _i, _s in (("grand", "GRAND CENTRAL", "teal", "gold", 9.0), ("lost", "LOST LUGGAGE", "maroon", "cream", 5.0), ("snackport", "SNACKPORT", "iris_blue", "white", 9.0), ("gates", "GATES 1-3", "mustard", "ink", 4.0), ("space", "SNACK SPACE CENTRE", "navy", "white", 10.0), ("brie", "MOON BASE BRIE", "white", "orange", 6.0)):
    PROPS["sign_" + _n] = (lambda b, a=(_w, _c, _i, _s): shop_sign(b, *a), ())
