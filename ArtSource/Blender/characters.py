"""Builds the Snack Shack Robbery characters: smooth stylised people with a humanoid rig.

Run inside Blender, then call build("guard"). Characters face -Y, stand in a T-pose,
are about 1.8 m tall and use bone names Unity's humanoid import recognises.
"""
import bpy, bmesh, math, os
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SCENE = "SnackShackCharacters"

PALETTE = {
    "ink": "231C1E", "black": "2C2A30", "charcoal": "45434C", "grey": "7C8089", "steel": "AEB4BD", "white": "F2EDE2",
    "shirt_blue": "7FA3C4", "navy": "2B3A57", "navy_dark": "202B42", "gold": "DDA63A", "brass": "B47F2A",
    "red": "C93F33", "mustard": "E5A93A", "leaf": "5E8F4B", "teal": "2F7472", "cream": "EFE0BF", "tan": "B98A5A",
    "brown": "6E4427", "leather": "4A3022", "denim": "46608A", "olive": "6B6B3F", "maroon": "7A2F36", "orange": "D9772F",
    "skin1": "EBB893", "skin2": "CF9268", "skin3": "9A6240", "skin4": "67422D",
    "mouth": "4A2420", "lip1": "D08F7C", "lip2": "B9745A", "lip3": "7C4534", "lip4": "522F27",
    "hair_dark": "2E2320", "hair_brown": "5C3A25", "hair_blond": "C99A4B", "hair_grey": "9A9793", "hair_ginger": "A84F22",
    "leaf_dark": "3F6535", "red_dark": "8F2A25",
    # Shoppers use these; every look gives them other colours, so one model makes many people
    "c_skin": "CF9268", "c_lip": "B9745A", "c_hair": "5C3A25", "c_top": "2F7472", "c_trim": "235A58", "c_legs": "46608A", "c_legs_dark": "374C6E", "c_shoes": "7A2F36", "c_accent": "E5A93A",
    "wall": "E9DDC3", "tile_a": "D8CDB6", "tile_b": "C9BCA1", "card": "BE8F5C", "card_dark": "9A6F42", "glass": "A9CBD0",
    "eye": "F4EFE6", "iris_brown": "50321F", "iris_blue": "4A7590", "iris_green": "56723F",
    "grass": "86A050", "straw": "D8B25A", "wood": "A87849", "wood_dark": "7D5533", "soil": "86623F",
}
LOOK_KEYS = ("c_skin", "c_lip", "c_hair", "c_top", "c_trim", "c_legs", "c_legs_dark", "c_shoes", "c_accent")
LOOKS = {
    "A": "CF9268 B9745A 5C3A25 2F7472 235A58 46608A 374C6E 7A2F36 E5A93A",
    "B": "67422D 522F27 2E2320 D9772F B25C1E 45434C 33323A EFE0BF 2F7472",
    "C": "EBB893 D08F7C A84F22 5E8F4B 456B37 6E4427 553420 2C2A30 C93F33",
    "D": "9A6240 7C4534 2E2320 7A2F36 5C222A C2A878 A38A5E 6E4427 7FA3C4",
    "E": "EBB893 D08F7C 9A9793 2B3A57 202B42 7C8089 62666E 4A3022 D9772F",
    "F": "E0A97F C07C68 C99A4B C93F33 9C2E26 2C2A30 1F1E23 F2EDE2 46608A",
}
NAMES = list(PALETTE)
COLS, ROWS = 8, 8               # palette texture layout


def swatch_uv(color):
    i = NAMES.index(color)
    return ((i % COLS + 0.5) / COLS, (i // COLS + 0.5) / ROWS)


def palette_material():
    size, cell = COLS * 8, 8
    img = bpy.data.images.get("CharacterPalette")
    if img is None or tuple(img.size) != (size, size):
        if img:
            bpy.data.images.remove(img)
        img = bpy.data.images.new("CharacterPalette", size, size)
    folder = os.path.join(ROOT, "Assets", "Models", "Characters")
    os.makedirs(folder, exist_ok=True)
    img.file_format = "PNG"
    for look in ("F", "E", "D", "C", "B", "A"):
        colors = dict(PALETTE, **dict(zip(LOOK_KEYS, LOOKS[look].split())))
        px = [1.0] * (size * size * 4)
        for y in range(size):
            for x in range(size):
                i = (y // cell) * COLS + x // cell
                h = colors[NAMES[i]] if i < len(NAMES) else "808080"
                for k in range(3):
                    px[(y * size + x) * 4 + k] = int(h[k * 2:k * 2 + 2], 16) / 255
        img.pixels = px
        img.filepath_raw = os.path.join(folder, "CharacterPalette%s.png" % ("" if look == "A" else look))
        img.save()

    mat = bpy.data.materials.get("CharacterPalette") or bpy.data.materials.new("CharacterPalette")
    mat.use_nodes = True
    nodes = mat.node_tree.nodes
    bsdf = next(n for n in nodes if n.type == "BSDF_PRINCIPLED")
    tex = next((n for n in nodes if n.type == "TEX_IMAGE"), None) or nodes.new("ShaderNodeTexImage")
    tex.image = img
    tex.interpolation = "Closest"
    mat.node_tree.links.new(tex.outputs["Color"], bsdf.inputs["Base Color"])
    bsdf.inputs["Roughness"].default_value = 0.8
    return mat


# ------------------------------------------------------------------ skeleton
ARM_Z = 1.405


ARM_DROP = math.radians(50)     # arms are modelled hanging, so armpits do not fold when they move


def lower(s, wide=0.0):
    """Moves arm parts, which are laid out straight along x, into the hanging rest pose."""
    j, m = Vector((s * .175, 0, ARM_Z)), Matrix.Rotation(s * ARM_DROP, 3, "Y")
    return lambda v: j + Vector((s * wide, 0, 0)) + m @ (Vector(v) - j)


def raised(s, wide=0.0):
    j, m = Vector((s * .175, 0, ARM_Z)), Matrix.Rotation(-s * ARM_DROP, 3, "Y")
    return lambda v: j + m @ (Vector(v) - j - Vector((s * wide, 0, 0)))


def skeleton(wide=0.0):
    b = {
        "Hips": ((0, 0, .93), (0, 0, 1.03), None),
        "Spine": ((0, 0, 1.03), (0, 0, 1.18), "Hips"),
        "Chest": ((0, 0, 1.18), (0, 0, 1.44), "Spine"),
        "Neck": ((0, .012, 1.44), (0, .005, 1.52), "Chest"),
        "Head": ((0, .005, 1.52), (0, .005, 1.80), "Neck"),
    }
    left = {
        "Shoulder": ((.04, 0, ARM_Z), (.175, 0, ARM_Z), "Chest"),
        "UpperArm": ((.175, 0, ARM_Z), (.445, 0, ARM_Z), "Shoulder"),
        "LowerArm": ((.445, 0, ARM_Z), (.685, 0, ARM_Z), "UpperArm"),
        "Hand": ((.685, 0, ARM_Z), (.85, 0, ARM_Z), "LowerArm"),
        "UpperLeg": ((.092, 0, .90), (.092, -.008, .50), "Hips"),
        "LowerLeg": ((.092, -.008, .50), (.092, .012, .10), "UpperLeg"),
        "Foot": ((.092, .012, .10), (.092, -.11, .03), "LowerLeg"),
        "Toes": ((.092, -.11, .03), (.092, -.19, .03), "Foot"),
    }
    for n, (h, t, p) in left.items():
        for side, s in (("Left", 1), ("Right", -1)):
            h2, t2 = (h[0] * s, h[1], h[2]), (t[0] * s, t[1], t[2])
            if n in ("UpperArm", "LowerArm", "Hand"):
                h2 = lower(s, wide)(h2)
            if n in ("Shoulder", "UpperArm", "LowerArm", "Hand"):
                t2 = lower(s, wide)(t2)
            b[side + n] = (h2, t2, side + p if p in left else p)
    return b


def smooth(v, at, w):
    t = max(0.0, min(1.0, (v - at + w) / (2 * w)))
    return t * t * (3 - 2 * t)


def chain(axis, joints, w=.04):
    """Weights along a chain of (bone, start), blended over 2w at each joint."""
    def f(v):
        d = abs(v[0]) if axis == "x" else (v[2] if axis == "z" else -v[2])
        out, left = {}, 1.0
        for i, (bone, _) in enumerate(joints):
            nxt = smooth(d, joints[i + 1][1], w) if i + 1 < len(joints) else 0.0
            out[bone] = left * (1 - nxt)
            left *= nxt
        return {k: x for k, x in out.items() if x > .001}
    return f


TORSO = chain("z", [("Hips", 0), ("Spine", 1.03), ("Chest", 1.18)], .06)


def arm_w(side):
    return chain("x", [("Chest", 0), (side + "UpperArm", .175), (side + "LowerArm", .445), (side + "Hand", .685)], .035)


def leg_w(side):
    return chain("-z", [("Hips", -9), (side + "UpperLeg", -.89), (side + "LowerLeg", -.50), (side + "Foot", -.09)], .035)


# ------------------------------------------------------------------ mesh building
def catmull(verts, faces, tags):
    """One round of Catmull-Clark smoothing. tags follow their faces."""
    V = [Vector(v) for v in verts]
    fp = [sum((V[i] for i in f), Vector()) / len(f) for f in faces]
    edges, vf, ve = {}, [[] for _ in V], [[] for _ in V]
    for fi, f in enumerate(faces):
        for a, c in zip(f, f[1:] + f[:1]):
            edges.setdefault((min(a, c), max(a, c)), []).append(fi)
        for i in f:
            vf[i].append(fi)
    ep, eid = [], {}
    for k, (e, fs) in enumerate(edges.items()):
        eid[e] = k
        mid = (V[e[0]] + V[e[1]]) / 2
        ep.append((V[e[0]] + V[e[1]] + fp[fs[0]] + fp[fs[1]]) / 4 if len(fs) == 2 else mid)
        for i in e:
            ve[i].append((mid, len(fs) != 2))
    out = []
    for i, v in enumerate(V):
        rim = [m for m, open_ in ve[i] if open_]
        n = len(vf[i])
        if rim:
            out.append(v * .5 + sum(rim, Vector()) / len(rim) * .5)
        elif n:
            out.append((sum((fp[f] for f in vf[i]), Vector()) / n + 2 * sum((m for m, _ in ve[i]), Vector()) / len(ve[i]) + (n - 3) * v) / n)
        else:
            out.append(v)
    nv, ne = len(V), len(ep)
    nf, nt = [], []
    for fi, f in enumerate(faces):
        for j, i in enumerate(f):
            a, c = f[j - 1], f[(j + 1) % len(f)]
            nf.append((i, nv + eid[(min(i, c), max(i, c))], nv + ne + fi, nv + eid[(min(i, a), max(i, a))]))
            nt.append(tags[fi])
    return out + ep + fp, nf, nt


def outward(verts, faces):
    bm = bmesh.new()
    vs = [bm.verts.new(v) for v in verts]
    made = []
    for f in faces:
        made.append(bm.faces.new([vs[i] for i in f]))
    bm.verts.index_update()
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    out = [tuple(v.index for v in f.verts) for f in made]
    bm.free()
    return out


class Builder:
    def __init__(self, level=1):
        self.verts, self.faces, self.colors, self.weights = [], [], [], []
        self.level, self.xf = level, None
        self.big = []                       # vertex ranges of large smooth skins, the only parts lighter versions simplify hard
        self.post, self.wide = None, 0.0    # post moves finished parts after their weights are known

    def raw(self, verts, faces, colors, weight):
        base = len(self.verts)
        for v in verts:
            self.verts.append(tuple(self.post(v) if self.post else v))
            self.weights.append(weight(v) if callable(weight) else {weight: 1.0})
        self.faces += [tuple(base + k for k in f) for f in faces]
        self.colors += colors

    def add(self, verts, faces, color, weight, level=None):
        """A closed shape. It is rounded off by smoothing it `level` times."""
        verts = [Vector(self.xf(v)) if self.xf else Vector(v) for v in verts]
        tags = [color(i) if callable(color) else color for i in range(len(faces))]
        faces = outward(verts, faces)
        for _ in range(self.level if level is None else level):
            verts, faces, tags = catmull(verts, faces, tags)
        self.raw(verts, faces, tags, weight)

    def rings(self, rings, color, weight, caps=(True, True), level=None):
        n = len(rings[0])
        if level is None and n >= 16:
            level = 0       # already round
        faces, cols = [], []
        for r in range(len(rings) - 1):
            for k in range(n):
                q = (k + 1) % n
                faces.append((r * n + k, r * n + q, (r + 1) * n + q, (r + 1) * n + k))
                cols.append(color(r, k) if callable(color) else color)
        for on, r in ((caps[0], 0), (caps[1], len(rings) - 1)):
            if on:
                faces.append(tuple(r * n + k for k in range(n)))
                cols.append(color(min(r, len(rings) - 2), 0) if callable(color) else color)
        self.add([p for ring in rings for p in ring], faces, lambda i: cols[i], weight, level)

    def tube(self, pts, radius, color, weight, n=8, flat=1.0, level=None):
        pts = [Vector(p) for p in pts]
        out = []
        for i, p in enumerate(pts):
            d = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized()
            u = d.cross(Vector((0, 0, 1)) if abs(d.z) < .9 else Vector((0, 1, 0))).normalized()
            v = d.cross(u)
            r = radius[i] if isinstance(radius, (list, tuple)) else radius
            out.append([p + u * (r * math.cos(2 * math.pi * k / n)) + v * (r * flat * math.sin(2 * math.pi * k / n)) for k in range(n)])
        self.rings(out, color, weight, level=level)

    def ball(self, c, r, color, weight, n=14, m=9, rot=None):
        rs = []
        for j in range(m):
            t = math.pi * (j + .5) / m
            rs.append([Vector(c) + (rot or Matrix()) @ Vector((r[0] * math.sin(t) * math.cos(2 * math.pi * k / n), r[1] * math.sin(t) * math.sin(2 * math.pi * k / n), r[2] * math.cos(t))) for k in range(n)])
        self.rings(rs, color, weight, level=0)

    def box(self, c, s, color, weight, bevel=.22, rot=None, level=None):
        e = min(s) * bevel
        x, y, z = (k / 2 for k in s)
        m = rot or Matrix()
        def ring(zz, i):
            a, b = x - i, y - i
            return [(a, -b + e, zz), (a, b - e, zz), (a - e, b, zz), (-a + e, b, zz), (-a, b - e, zz), (-a, -b + e, zz), (-a + e, -b, zz), (a - e, -b, zz)]
        rs = [ring(-z, e * .8), ring(-z + e, 0), ring(z - e, 0), ring(z, e * .8)]
        self.rings([[Vector(c) + m @ Vector(p) for p in r] for r in rs], color, weight, level=level)

    def relax_weights(self, first, faces, rounds):
        """Evens out weights between neighbours so cloth bends in soft folds."""
        near = {}
        for f in faces:
            for a, c in zip(f, f[1:] + f[:1]):
                near.setdefault(a, set()).add(c)
                near.setdefault(c, set()).add(a)
        for _ in range(rounds):
            old = self.weights[first:]
            for i, around in near.items():
                out = {k: x * .5 for k, x in old[i].items()}
                for j in around:
                    for k, x in old[j].items():
                        out[k] = out.get(k, 0) + x * .5 / len(around)
                self.weights[first + i] = out

    def fuse(self, part, voxel, iterations, tris, color, weight, cuts=()):
        """Melts overlapping shapes into one smooth skin. Returns a tree for draping details on it."""
        me = bpy.data.meshes.new("Fuse")
        me.from_pydata(part.verts, [], part.faces)
        ob = bpy.data.objects.new("Fuse", me)
        scene().collection.objects.link(ob)
        m = ob.modifiers.new("Remesh", "REMESH")
        m.mode, m.voxel_size, m.adaptivity = "VOXEL", voxel, 0
        m = ob.modifiers.new("Smooth", "SMOOTH")
        m.factor, m.iterations = .5, iterations
        def bake():
            bpy.context.view_layer.update()
            got = ob.evaluated_get(bpy.context.evaluated_depsgraph_get()).to_mesh()
            return [v.co.copy() for v in got.vertices], [tuple(p.vertices) for p in got.polygons]
        verts, faces = bake()
        count = sum(len(f) - 2 for f in faces)
        if count > tris:
            m = ob.modifiers.new("Decimate", "DECIMATE")
            m.ratio = tris / count
            verts, faces = bake()
        bpy.data.objects.remove(ob, do_unlink=True)
        bpy.data.meshes.remove(me)
        self.big.append((len(self.verts), len(self.verts) + len(verts)))
        if cuts:
            bm = bmesh.new()
            vs = [bm.verts.new(v) for v in verts]
            for f in faces:
                bm.faces.new([vs[i] for i in f])
            for point, normal in cuts:      # straight seams for colour changes
                bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=point, plane_no=normal, dist=.0004)
            bm.verts.index_update()
            verts, faces = [v.co.copy() for v in bm.verts], [tuple(v.index for v in f.verts) for f in bm.faces]
            bm.free()
        tags = [color(sum((verts[i] for i in f), Vector()) / len(f)) for f in faces] if callable(color) else [color] * len(faces)
        self.raw(verts, faces, tags, weight)
        self.fused = verts, faces
        return BVHTree.FromPolygons(verts, faces)


CAST = {"front": ((1, 0), (0, -2, 0), (0, 1, 0)), "back": ((1, 0), (0, 2, 0), (0, -1, 0)), "top": ((1, 0), (0, 0, 4), (0, 0, -1)),
        "left": ((0, 1), (2, 0, 0), (-1, 0, 0)), "right": ((0, 1), (-2, 0, 0), (1, 0, 0))}


def hit(tree, a, c, side="front"):
    """Surface point and outward normal. a, c are the two coordinates seen from that side."""
    _, off, d = CAST[side]
    p = Vector((a, 0, c)) if side in ("front", "back") else Vector((a, c, 0)) if side == "top" else Vector((0, a, c))
    loc, nor, _, _ = tree.ray_cast(p + Vector(off), Vector(d))
    if loc is None:
        loc, nor, _, _ = tree.find_nearest(p)
    return loc, (-nor if nor.dot(Vector(d)) > 0 else nor)


def spread(n):
    return [(1 - math.cos(math.pi * i / n)) / 2 for i in range(n + 1)]


def drape(b, tree, point, color, weight, lift, side="front", cols=8, rows=6):
    """Cloth lying on a surface: point(u, v) gives its flat position, edges tuck in, the middle is padded."""
    vs, d = [], Vector(CAST[side][2])
    for v in spread(rows):
        for u in spread(cols):
            loc, nor = hit(tree, *point(u, v), side)
            f = (1 - abs(2 * u - 1) ** 8) * (1 - abs(2 * v - 1) ** 8)
            vs.append(loc + nor * (lift * f - .0015 * (1 - f)))
    w = cols + 1
    fs = [(r * w + c, r * w + c + 1, (r + 1) * w + c + 1, (r + 1) * w + c) for r in range(rows) for c in range(cols)]
    m = fs[len(fs) // 2 + cols // 2]
    if (vs[m[1]] - vs[m[0]]).cross(vs[m[2]] - vs[m[0]]).dot(d) > 0:
        fs = [tuple(reversed(f)) for f in fs]
    b.raw(vs, fs, [color] * len(fs), weight)


def patch(b, tree, outline, color, weight, lift=.004, side="front", cols=8, rows=8):
    zs = [p[1] for p in outline]
    lo, hi = min(zs), max(zs)
    def point(u, v):
        z = lo + (hi - lo) * (.002 + .996 * v)
        xs = [a[0] + (c[0] - a[0]) * (z - a[1]) / (c[1] - a[1]) for a, c in zip(outline, outline[1:] + outline[:1]) if (a[1] - z) * (c[1] - z) <= 0 and a[1] != c[1]]
        return min(xs) + (max(xs) - min(xs)) * u, z
    drape(b, tree, point, color, weight, lift, side, cols, rows)


def oval(z, a, front, back, ox=0.0, oy=0.0, n=16, p=2.2):
    """Horizontal ring with its own depth at the front and back."""
    out = []
    for k in range(n):
        t = 2 * math.pi * (k + .5) / n
        c, s = math.cos(t), math.sin(t)
        out.append((ox + a * math.copysign(abs(c) ** (2 / p), c), oy + (front if s < 0 else back) * math.copysign(abs(s) ** (2 / p), s), z))
    return out


# ------------------------------------------------------------------ head
# Half outlines from the middle of the face round to the back of the skull.
HEAD = [
    (1.505, [(0, -.050), (.022, -.048), (.040, -.034), (.052, -.006), (.056, .020), (.050, .046), (.030, .060), (0, .066)]),
    (1.511, [(0, -.094), (.019, -.089), (.034, -.068), (.051, -.022), (.064, .012), (.058, .048), (.036, .065), (0, .072)]),
    (1.528, [(0, -.108), (.022, -.103), (.041, -.080), (.061, -.027), (.074, .012), (.067, .053), (.041, .075), (0, .083)]),
    (1.550, [(0, -.101), (.024, -.097), (.048, -.079), (.071, -.030), (.081, .012), (.076, .057), (.047, .086), (0, .094)]),
    (1.572, [(0, -.105), (.022, -.101), (.051, -.081), (.080, -.034), (.084, .012), (.081, .060), (.050, .092), (0, .101)]),
    (1.594, [(0, -.105), (.022, -.101), (.055, -.083), (.083, -.036), (.086, .012), (.085, .062), (.053, .098), (0, .106)]),
    (1.616, [(0, -.102), (.022, -.097), (.057, -.085), (.086, -.042), (.087, .012), (.089, .064), (.056, .103), (0, .111)]),
    (1.640, [(0, -.096), (.017, -.080), (.049, -.068), (.081, -.041), (.086, .012), (.091, .064), (.058, .105), (0, .114)]),
    (1.664, [(0, -.107), (.022, -.105), (.054, -.090), (.082, -.046), (.087, .012), (.092, .062), (.058, .105), (0, .114)]),
    (1.694, [(0, -.105), (.025, -.102), (.055, -.086), (.081, -.045), (.087, .012), (.090, .059), (.056, .100), (0, .109)]),
    (1.732, [(0, -.084), (.022, -.081), (.047, -.068), (.070, -.034), (.076, .012), (.075, .051), (.047, .082), (0, .090)]),
    (1.758, [(0, -.032), (.012, -.031), (.026, -.024), (.037, -.010), (.041, .012), (.039, .031), (.025, .046), (0, .051)]),
]


def full(half, z):
    return [(x, y, z) for x, y in half] + [(-x, y, z) for x, y in reversed(half[1:-1])]


def head(b, o):
    skin, lip = o["skin"], o["skin"].replace("skin", "lip")
    k, jaw, narrow = o.get("head_scale", 1.10), o.get("jaw", 1.0), o.get("head_width", .95)
    xf = lambda v: (v[0] * k * narrow, v[1] * k + .004, 1.507 + (v[2] - 1.507) * k)
    p = Builder(2)
    lean, anger, neck = o.get("lean", 0.0), o.get("anger", 0.0), o.get("neck", 1.0)
    p.rings([oval(z, a * neck, f * neck, bk * neck, n=12) for z, a, f, bk in ((1.40, .085, .062, .080), (1.45, .068, .054, .070), (1.49, .063, .050, .067), (1.55, .063, .048, .067))], skin, "Neck")
    p.xf = xf
    hollow = lambda x, z, i: x * (1 - lean * math.exp(-((z - 1.572) / .024) ** 2)) if 2 <= i <= 4 else x
    p.rings([full([(hollow(x, z, i) * (1 + (jaw - 1) * max(0, min(1, (1.615 - z) / .055))), y) for i, (x, y) in enumerate(half)], z) for z, half in HEAD], skin, "Head")
    # Nose, nostril wings, brow ridge, chin and ears melt into the skull
    nw, nl = o.get("nose_w", 1.0), o.get("nose_l", 1.0)
    p.rings([oval(z, a * nw, f * nl, .02, 0, -.092, n=10) for z, a, f in ((1.668, .009, .013), (1.650, .0095, .013), (1.632, .0110, .021), (1.616, .0140, .031), (1.606, .0165, .036), (1.598, .0155, .032), (1.592, .0110, .018))], skin, "Head")
    for s in (1, -1):
        p.ball((s * .0130 * nw, -.106, 1.6010), (.0072, .0115, .0070), skin, "Head")
        p.ball((s * .034, -.084 - .003 * anger, 1.6700 - .003 * anger), (.026, .017, .0080 + .002 * anger), skin, "Head", rot=Matrix.Rotation(s * (-.10 - .22 * anger), 4, "Y") @ Matrix.Rotation(s * .40, 4, "Z"))
        if lean:
            p.ball((s * .0635, -.0590, 1.611), (.028, .0105, .010), skin, "Head", rot=Matrix.Rotation(s * .95, 4, "Z") @ Matrix.Rotation(s * -.25, 4, "Y"))
        if anger:
            p.ball((s * .0085, -.101, 1.6620), (.0050, .0085, .0110), skin, "Head", rot=Matrix.Rotation(s * .25, 4, "Y"))
        p.ball((s * .091, .014, 1.633), (.0065, .017, .026), skin, "Head", rot=Matrix.Rotation(-.18, 4, "X") @ Matrix.Rotation(s * -.25, 4, "Z"))
        rim = [(s * (.096 + .005 * math.sin(math.pi * i / 8)), .012 + .020 * math.sin(-.9 + 4.1 * i / 8), 1.640 + .027 * math.cos(-.9 + 4.1 * i / 8)) for i in range(9)]
        p.tube(rim, [.0038, .0046, .005, .005, .005, .0048, .0045, .0045, .005], skin, "Head", level=1)
    p.ball((0, -.090, 1.523), (.022, .021, .0135), skin, "Head")
    tree = b.fuse(p, .0036, 5, o.get("head_tris", 8500), skin, lambda v: {"Head": smooth(v[2], 1.505, .03), "Neck": 1 - smooth(v[2], 1.505, .03)} if v[1] > -.055 or v[2] < 1.49 else {"Head": 1.0})

    flat = lambda x, z: (x * k * narrow, 1.507 + (z - 1.507) * k)
    b.xf = xf
    for s in (1, -1):
        c, r = Vector((s * .0335, -.0625, 1.6385)), .0235
        def at(az, el, rad):
            az, el = math.radians(az), math.radians(el)
            return c + Vector((math.cos(el) * math.sin(az), -math.cos(el) * math.cos(az), math.sin(el))) * rad
        b.ball(c, (r, r, r), "eye", "Head", 16, 12)
        look = Vector((s * .25, -1, -.03)).normalized()
        side_ = look.cross(Vector((0, 0, 1))).normalized()
        up = side_.cross(look)
        def disc(angle, rad, color, center=look):
            rows = [[c + (center * math.cos(math.radians(a)) + (side_ * math.cos(2 * math.pi * i / 18) + up * math.sin(2 * math.pi * i / 18)) * math.sin(math.radians(a))) * rad for i in range(18)] for a in (angle, angle * .6, angle * .25)]
            b.rings(rows + [[c + center * (rad * .5)] * 18][:0], color, "Head", (False, True), 0)
        disc(26, r * 1.004, "ink"); disc(23.5, r * 1.008, o.get("iris", "iris_brown")); disc(11.5, r * 1.012, "ink")
        disc(4.5, r * 1.018, "white", (look + side_ * .20 + up * .20).normalized())
        # Lids wrap the eyeball and leave an almond opening
        hi, lo = o.get("lid_up", 23), o.get("lid_low", 19)
        for top in (True, False):
            rows = []
            for j in range(6):
                row = []
                for i in range(15):
                    az = -84 + 12 * i
                    bow = max(0, math.cos(math.radians(az))) ** .75
                    edge = (hi * bow if top else -lo * bow) + s * az * (.045 + .13 * anger * top)
                    el = edge + (88 - edge) * j / 5 if top else edge + (-88 - edge) * j / 5
                    row.append(xf(at(az, el, r * (1.075 if j else 1.055))))
                rows.append(row)
            vs = [Vector(v) for row in rows for v in row]
            fs = [(j * 15 + i, j * 15 + i + 1, j * 15 + i + 16, j * 15 + i + 15) for j in range(5) for i in range(14)]
            b.raw(vs, fs if top else [tuple(reversed(f)) for f in fs], [skin] * len(fs), "Head")
            if top:
                b.tube([at(-72 + 12 * i, hi * max(0, math.cos(math.radians(-72 + 12 * i))) ** .75 + s * (-72 + 12 * i) * (.045 + .13 * anger) - 1, r * 1.078) for i in range(13)], [.0007] + [.0014] * 11 + [.0007], "ink", "Head", 6, level=0)
        # Brow
        t, th = o.get("brow_tilt", .001), o.get("brow_thick", 1.0)
        def brow(u, v):
            x = .0125 + .0455 * u
            mid = 1.6695 - t * (1 - u) + .0062 * (1 - .6 * anger) * math.sin(math.pi * min(1, u * .85 + .05)) - .0035 * u ** 3
            return flat(s * x, mid + (v - .5) * .0105 * th * (1 - .62 * u ** 2))
        drape(b, tree, brow, o.get("brow", o["hair"]), "Head", .0042, cols=12, rows=4)

    # Mouth
    b.xf = None
    c, mw = o.get("smile", .002), o.get("mouth_w", .0265)
    line = lambda x: 1.5715 + c * (abs(x) / mw) ** 2
    bow = lambda x: max(0, 1 - (abs(x) / mw) ** 2.2)
    X = lambda u: mw * (2 * u - 1)
    drape(b, tree, lambda u, v: flat(X(u), line(X(u)) + v * o.get("lips", 1.0) * (.0062 - .0012 * math.exp(-(X(u) / .004) ** 2)) * bow(X(u))), lip, "Head", .0022, cols=14, rows=4)
    drape(b, tree, lambda u, v: flat(X(u), line(X(u)) - (1 - v) * o.get("lips", 1.0) * .0082 * bow(X(u)) ** .8), lip, "Head", .0030, cols=14, rows=4)
    drape(b, tree, lambda u, v: flat(X(u) * 1.06, line(X(u)) + (v - .5) * .0016), "mouth", "Head", .0026, cols=14, rows=2)
    if "stache" in o:
        def stache(u, v):
            a = 2 * u - 1
            q = abs(a)
            top = 1.5945 - .0025 * math.exp(-(a / .10) ** 2) - .017 * q ** 1.8
            low = 1.5745 + .0020 * math.exp(-(a / .12) ** 2) - .022 * q ** 2.2
            return flat(.041 * a, low + (top - low) * v)
        drape(b, tree, stache, o["stache"], "Head", .0105, cols=22, rows=8)
    return xf, tree


def hair_shell(b, o, xf, hairline, thick=.008, bald=9):
    """Hair over the skull. hairline gives, per half-outline point, the lowest height that has hair."""
    b.xf = xf
    rings = []
    for z, half in HEAD[2:]:
        row = []
        for i, (x, y) in enumerate(half):
            d = Vector((x, y - .01, 0)).normalized()
            t = -.024 + (thick + .024) * smooth(z, hairline[i], .012) * (1 - smooth(z, bald, .012))
            row.append((x + d.x * t if 0 < i < 7 else 0, y + d.y * t))
        rings.append(full(row, z + (-.012 if z > bald else thick if z > 1.72 else 0)))
    b.rings(rings, o["hair"], "Head", level=2)
    b.xf = None


# ------------------------------------------------------------------ body
def arm(b, o, side, s, start):
    """Bare arm from `start` outwards, with a full hand."""
    z, p = ARM_Z, Builder(1)
    def ring(x, t, d, oy=0, n=10):
        return [(s * x, oy + d * math.cos(2 * math.pi * k / n), z + t * math.sin(2 * math.pi * k / n)) for k in range(n)]
    prof = ((.30, .050, .052, 0), (.36, .049, .052, 0), (.41, .044, .046, 0), (.445, .041, .043, .001), (.49, .046, .048, 0), (.54, .044, .046, 0), (.60, .035, .038, 0), (.65, .027, .032, 0), (.685, .024, .031, 0), (.71, .022, .036, -.002))
    m = o.get("muscle", 0.0)
    prof = [(x, t * g, d * g, oy) for x, t, d, oy in prof for g in [1 + .27 * m * (1 - smooth(x, .60, .07))]]
    p.rings([ring(*q) for q in prof if q[0] >= start] , "white", "Hand")
    def palm(x, y0, y1, t):
        m, h = (y0 + y1) / 2, (y1 - y0) / 2
        return [(s * x, m + h * math.copysign(abs(math.cos(a)) ** .8, math.cos(a)), z + t * math.copysign(abs(math.sin(a)) ** .8, math.sin(a))) for a in [2 * math.pi * k / 10 for k in range(10)]]
    p.rings([palm(.680, -.030, .028, .020), palm(.710, -.040, .036, .021), (palm(.745, -.047, .042, .020)), palm(.778, -.047, .042, .016), palm(.792, -.043, .038, .012)], "white", "Hand")
    # Relaxed fingers: each joint bends a little, more towards the little finger
    for y, l, sp, curl in ((-.0335, .078, -.03, 13), (-.0112, .089, -.008, 18), (.0112, .084, .012, 23), (.0320, .067, .035, 28)):
        x, dz, a, pts = .765, 0.0, curl * .6, [(s * .765, y, z)]
        for part, bend in ((.24, 0), (.22, 0), (.17, curl + 8), (.15, 0), (.12, curl * .7), (.10, 0)):
            a += bend
            x += (l + .012) * part * math.cos(math.radians(a))
            dz += (l + .012) * part * math.sin(math.radians(a))
            pts.append((s * x, y + sp * (x - .765), z - dz))
        p.tube(pts, [.0112, .0112, .0110, .0106, .0102, .0094, .0066], "white", "Hand")
    p.tube([(s * .690, -.018, z - .004), (s * .715, -.043, z - .012), (s * .743, -.058, z - .022), (s * .768, -.062, z - .031), (s * .782, -.060, z - .037)], [.018, .0165, .0132, .0115, .0070], "white", "Hand")
    return b.fuse(p, .0032, 3, o.get("arm_tris", 1500), o["skin"], arm_w(side))


def boots(b, o, side, s):
    cx = s * .092
    shoe, sole = o["shoes"], o.get("sole", "ink")
    w = lambda v: {side + "Toes": smooth(-v[1], .105, .03), side + "Foot": 1 - smooth(-v[1], .105, .03)}
    prof = ((.084, .024, .028, .020, .085), (.070, .036, .042, .034, .125), (.030, .037, .045, .040, .150), (-.010, .036, .044, .037, .140), (-.050, .040, .047, .033, .102),
            (-.095, .046, .052, .035, .080), (-.140, .047, .052, .034, .072), (-.175, .040, .044, .027, .062), (-.193, .024, .027, .015, .046))
    b.rings([[(cx - a, y, .020), (cx, y, .018), (cx + a, y, .020), (cx + m, y, .044), (cx + t, y, h - .012), (cx, y, h), (cx - t, y, h - .012), (cx - m, y, .044)] for y, a, m, t, h in prof], shoe, w, level=2)
    outline = [(y - (.005 if y < -.18 else -.005 if y > .08 else 0), m + .004) for y, _, m, _, _ in prof]
    for lo, hi, ends in ((.004, .026, outline), (0, .020, outline[:4])):
        pts = [(cx + a, y) for y, a in ends] + [(cx - a, y) for y, a in reversed(ends)]
        mid = sum(y for _, y in pts) / len(pts)
        shrink = lambda q: [(cx + (x - cx) * q, mid + (y - mid) * (q + .01)) for x, y in pts]
        b.rings([[(x, y, z) for x, y in shrink(q)] for z, q in ((lo, .93), (lo + .003, 1), (hi - .004, 1), (hi, .95))], sole, w)
    for i in range(5):
        y, z = -.080 + i * .0165, .098 + i * .0115
        b.tube([(cx - .025, y + .004, z - .009), (cx - .012, y, z + .001), (cx + .012, y, z + .001), (cx + .025, y + .004, z - .009)], .0030, o.get("laces", "charcoal"), w, n=6)
    b.rings([oval(z, a, f, bk, cx, .014, n=10) for z, a, f, bk in ((.120, .044, .048, .050), (.150, .048, .052, .054), (.172, .046, .050, .052), (.176, .040, .044, .046))], shoe, side + "Foot")


def trousers(b, o):
    c, wide, p = o["legs"], o.get("wide", 1.0), Builder(1)
    p.rings([oval(z, a * wide, f, bk) for z, a, f, bk in ((.835, .095, .070, .085), (.862, .150, .102, .122), (.910, .170, .116, .134), (.960, .168, .118, .124), (1.005, .160, .118, .112))], c, "Hips")
    prof = ((.950, .070, .090, .100, 0), (.860, .080, .097, .112, 0), (.770, .077, .093, .098, .002), (.660, .073, .084, .086, 0), (.570, .069, .078, .074, -.002), (.520, .067, .078, .070, -.002), (.470, .064, .072, .074, .003),
            (.380, .064, .067, .082, .008), (.270, .060, .063, .072, .010), (.195, .060, .064, .066, .010), (.165, .064, .071, .068, .009), (.140, .061, .069, .066, .009), (.108, .065, .080, .070, .007), (.092, .062, .076, .068, .008))
    for s in (1, -1):
        g = lambda z: 1 + .10 * o.get("muscle", 0.0) * smooth(z, .58, .14) * (1 - smooth(z, .90, .05))
        p.rings([oval(z, a * g(z) ** .4, f * g(z) ** 1.5, bk * g(z), s * .095, oy, n=12) for z, a, f, bk, oy in prof], c, "Hips")
    left, right = leg_w("Left"), leg_w("Right")
    def w(v):
        t, out = smooth(v[0], 0, .018), {}
        for src, q in ((left(v), t), (right(v), 1 - t)):
            for bone, x in src.items():
                out[bone] = out.get(bone, 0) + x * q
        return out
    tree = b.fuse(p, .0075, 4, o.get("leg_tris", 3000), c, w)
    dark = o.get("legs_dark", c)
    for s, side in ((1, "left"), (-1, "right")):
        if "stripe" in o:
            drape(b, tree, lambda u, v: (.004 + (u - .5) * .018, .112 + v * .845), o["stripe"], leg_w(side.title()), .0022, side, 3, 30)
        patch(b, tree, [(s * .042, .952), (s * .112, .952), (s * .112, .928), (s * .077, .914), (s * .042, .928)], dark, w, .0030, "back")
    return tree


def belt(b, o):
    w = o.get("wide", 1.0)
    b.rings([oval(z, a * w, f, bk, n=24) for z, a, f, bk in ((.974, .168, .121, .124), (.978, .174, .126, .129), (1.012, .172, .127, .125), (1.016, .166, .122, .120))], o.get("belt", "leather"), "Hips")
    b.box((0, -.127, .995), (.050, .010, .038), "brass", "Hips", .3)
    b.box((0, -.132, .995), (.030, .006, .020), "gold", "Hips", .3)


def shirt(b, o):
    """Shirt with sleeves as one piece of cloth. Returns (tree, weight, sleeve trees laid out straight)."""
    c, w, belly, m = o["top"], o.get("wide", 1.0), o.get("belly", 0.0), o.get("muscle", 0.0)
    wide = b.wide = .030 * m
    p = Builder(1)
    sewn = Builder(1) if "sleeves" in o else p      # a waistcoat is its own piece over the shirt sleeves
    # Half widths and depths follow an anatomical figure: chest about .19, waist about .16, sloping shoulders
    rows = ((.985, .158, .114, .110, 0), (1.010, .164, .119, .115, .5), (1.045, .165, .122, .116, 1), (1.100, .160, .120, .110, 1), (1.170, .163, .122, .112, .7), (1.250, .177, .127, .122, .3),
            (1.320, .189, .128, .129, 0), (1.380, .188, .118, .125, 0), (1.428, .160, .098, .110, 0), (1.465, .112, .076, .092, 0), (1.490, .076, .060, .076, 0))
    def size(z):
        k = max(0, min(len(rows) - 2, sum(q[0] <= z for q in rows) - 1))
        q = [rows[max(0, min(len(rows) - 1, k + d))] for d in (-1, 0, 1, 2)]
        t = max(0, min(1, (z - q[1][0]) / (q[2][0] - q[1][0])))
        out = []
        for n in range(1, 5):
            h = q[2][0] - q[1][0]
            d1 = (q[2][n] - q[0][n]) / max(.001, q[2][0] - q[0][0]) * h
            d2 = (q[3][n] - q[1][n]) / max(.001, q[3][0] - q[1][0]) * h
            out.append(q[1][n] * (2 * t ** 3 - 3 * t * t + 1) + d1 * (t ** 3 - 2 * t * t + t) + q[2][n] * (3 * t * t - 2 * t ** 3) + d2 * (t ** 3 - t * t))
        a, f, bk, g = out
        big = math.exp(-((z - 1.335) / .085) ** 2) * m
        return a * (w if z < 1.38 else 1) + .017 * big, f + belly * g, bk + .006 * big
    rings = []
    for i in range(34):
        z = .985 + (1.490 - .985) * i / 33
        a, f, bk = size(z)
        ring = []
        for x, y, _ in oval(z, a, f, bk, n=48, p=2.35):
            q = abs(x)
            if y < 0:
                # Pecs: one broad flat plate each side, highest near the collarbone; the cloth falls straight from them
                plate = smooth(q, .014, .022) * (1 - smooth(q, .175, .050))
                edge = 1.262 + .034 * smooth(q, .125, .055)        # lower border rises towards the armpit
                fall = smooth(z, edge, .038) * (1 - smooth(z, 1.420, .050))
                y -= .021 * max(0, m) * plate * fall
                y -= .020 * o.get("bust", 0.0) * math.exp(-((z - 1.315) / .060) ** 2) * (1 - smooth(q, .125, .055))
            else:
                y -= .009 * m * (1 - smooth(q, .028, .030)) * smooth(z, 1.14, .06) * (1 - smooth(z, 1.42, .05))
            ring.append((x, y, z))
        rings.append(ring)
    p.rings(rings, c, "Chest", level=0)
    short = o.get("short_sleeves", False)
    sleeve = [(.140, .018, .022), (.160, .036, .044), (.182, .050, .060), (.206, .060, .069), (.230, .064, .072), (.270, .065, .069), (.320, .063, .066), (.362, .064, .067)]
    long = [(.400, .057, .059), (.445, .055, .056), (.500, .053, .054), (.560, .049, .050), (.620, .046, .046), (.655, .044, .043)]
    big = 1 + .20 * m
    for s in (1, -1):
        sewn.post = lower(s, wide)
        sewn.rings([[(s * x, d * big * math.cos(2 * math.pi * k / 12), ARM_Z + t * big * math.sin(2 * math.pi * k / 12)) for k in range(12)] for x, t, d in (sleeve if short else sleeve[:-1] + long)], c, "Chest", level=2)
        sewn.ball((s * .188, 0, ARM_Z - .002), (.060, .070 + .008 * m, .060 + .006 * m), c, "Chest", 20, 14)
        sewn.post = None
        # Collarbone and trapezius: one slope from the neck down onto the shoulder
        x1 = .175 + wide
        n, line = 14, ((.020, 1.452, .046, .064), (.070, 1.450, .047, .070), (.115, 1.440, .048, .074), (.155, 1.426, .049, .075), (x1, 1.411, .052, .074), (x1 + .022, 1.400, .046, .062))
        p.rings([[(s * x, .004 + d * math.cos(2 * math.pi * k / n), z + t * math.sin(2 * math.pi * k / n)) for k in range(n)] for x, z, t, d in line], c, "Chest", level=1)
    arms, up = {1: arm_w("Left"), -1: arm_w("Right")}, {1: raised(1, wide), -1: raised(-1, wide)}
    def weight(v):
        s = 1 if v[0] > 0 else -1
        u = up[s](v)
        high = smooth(v[2], 1.345, .045)
        t = smooth(abs(u[0]), .190, .065) * (high + (1 - high) * smooth(abs(v[0]) - size(max(.985, min(1.49, v[2])))[0], .014 + .026 * (1 - smooth(v[2], 1.190, .070)), .024))
        limb = arms[s]((s * max(abs(u[0]), .215), u[1], u[2]))      # which part of the arm, once it is arm
        out = {}
        for src, q in ((limb, t), (TORSO(v), 1 - t)):
            for bone, x in src.items():
                out[bone] = out.get(bone, 0) + x * q
        return out
    first = len(b.verts)
    if sewn is p:
        tree = b.fuse(p, .0070, 16, o.get("shirt_tris", 7000), c, weight)
        b.relax_weights(first, b.fused[1], 10)
    else:
        tree = b.fuse(p, .0070, 14, 5200, c, weight)
        b.relax_weights(first, b.fused[1], 10)
        first = len(b.verts)
        b.fuse(sewn, .0070, 10, 3600, o["sleeves"], weight)
        b.relax_weights(first, b.fused[1], 10)
        for s in (1, -1):       # stitched armhole
            b.post = lower(s, wide)
            b.rings([[(s * (x + .010 * math.sin(2 * math.pi * k / 28)), .001 + d * math.cos(2 * math.pi * k / 28), ARM_Z + t * math.sin(2 * math.pi * k / 28)) for k in range(28)] for x, t, d in ((.186, .060, .070), (.188, .0665, .0775), (.198, .0670, .0780), (.200, .060, .070))], o.get("armhole", o["top"]), weight, level=0)
            b.post = None
    cloth, sleeves = b.fused, {}
    for s, side in ((1, "Left"), (-1, "Right")):
        sleeves[s] = BVHTree.FromPolygons([up[s](v) for v in cloth[0]], cloth[1])
        hem = ((.344, .056, .059), (.347, .0655, .0685), (.350, .0672, .0702), (.369, .0680, .0710), (.372, .0660, .0690), (.374, .058, .061)) if short else ((.634, .044, .043), (.637, .050, .049), (.672, .048, .047), (.676, .038, .038))
        k2 = 1 + .21 * m if short else 1
        b.post = lower(s, wide)
        b.rings([[(s * x, d * k2 * math.cos(2 * math.pi * k / 32), ARM_Z + t * k2 * math.sin(2 * math.pi * k / 32)) for k in range(32)] for x, t, d in hem], o.get("trim", c), arm_w(side))
        arm(b, o, side, s, .30 if short else .60)
        b.post = None
    return tree, weight, sleeves


def collar(b, color):
    b.rings([oval(z, a, f, bk, oy=.004, n=16) for z, a, f, bk in ((1.425, .070, .052, .064), (1.476, .083, .067, .080), (1.500, .076, .061, .075), (1.503, .070, .055, .069), (1.470, .066, .052, .066))], color, "Chest", (False, False))
    for s in (1, -1):
        flap = [(s * .005, -.066, 1.497), (s * .045, -.052, 1.506), (s * .080, -.012, 1.505), (s * .094, -.022, 1.474), (s * .086, -.066, 1.446), (s * .058, -.100, 1.428), (s * .030, -.094, 1.456)]
        n = len(flap)
        back = [(x * .95, y + .007, z - .004) for x, y, z in flap]
        mid = [tuple((a + c) / 2 + (d * .0 if i else 0) for i, (a, c, d) in enumerate(zip(p, q, p))) for p, q in zip(flap, back)]
        inner = lambda r, q: [tuple(m + (v - m) * q for v, m in zip(p, [sum(t[i] for t in r) / n for i in range(3)])) for p in r]
        b.rings([inner(flap, .55), inner(flap, .94), flap, back, inner(back, .9)], color, "Chest")


# ------------------------------------------------------------------ characters
def guard(b):
    o = dict(skin="skin2", hair="hair_dark", top="shirt_blue", trim="navy", legs="navy", legs_dark="navy_dark", stripe="gold", shoes="black", sole="ink",
             belt="black", iris="iris_green", jaw=1.13, nose_w=1.08, brow_tilt=.0105, brow_thick=1.55, smile=-.0050, lips=.75, short_sleeves=True,
             stache="hair_dark", anger=1.0, lean=.13, muscle=1.0, neck=1.16, head_scale=.99, head_width=.93, lid_up=17, lid_low=15)
    pants = trousers(b, o)
    cloth, w, sleeves = shirt(b, o)
    belt(b, o)
    b.xf = lambda v: (v[0] * 1.13, v[1] * 1.13, v[2])
    collar(b, "shirt_blue")
    b.xf = None
    for s, side in ((1, "Left"), (-1, "Right")):
        boots(b, o, side, s)
    xf, face = head(b, o)
    hair_shell(b, o, xf, [9, 9, 9, 1.700, 1.622, 1.580, 1.560, 1.555], .005)

    # Peaked cap: band, braid, raised crown, piping, curved visor
    b.xf = lambda v: xf((v[0] * 1.02, v[1] * 1.02, v[2] + .011))
    def cap(z, a, f, bk, tilt=0.0, n=40):
        return [(x, y, zz - y * tilt) for x, y, zz in oval(z, a, f, bk, oy=.004, n=n, p=2.05)]
    b.rings([cap(1.688, .098, .114, .118), cap(1.692, .103, .119, .123), cap(1.722, .104, .121, .123), cap(1.728, .100, .117, .119)], "navy_dark", "Head")
    b.rings([cap(1.692, .1035, .1205, .1240), cap(1.696, .1062, .1232, .1266), cap(1.704, .1062, .1232, .1266), cap(1.708, .1038, .1210, .1242)], "gold", "Head", (False, False))
    b.rings([cap(1.718, .101, .118, .120), cap(1.728, .1045, .1215, .1235, .04), cap(1.744, .113, .131, .129, .12), cap(1.758, .120, .138, .133, .16), cap(1.768, .119, .137, .132, .17), cap(1.778, .102, .116, .113, .17), cap(1.782, .055, .062, .060, .15), cap(1.781, .012, .013, .013, .13)], "navy", "Head")
    b.rings([cap(1.7585, .1200, .1380, .1330, .16), cap(1.7605, .1222, .1402, .1352, .16), cap(1.7645, .1222, .1402, .1352, .16), cap(1.7665, .1200, .1380, .1330, .16)], "gold", "Head", (False, False))
    rows, m = [], 21
    for zoff in (0, 1):
        for q in (spread(5) if not zoff else reversed(spread(5))):
            row = []
            for i in range(m):
                t = i / (m - 1)
                a = math.radians(-160 + 140 * t)
                out = .050 * math.sin(math.pi * t) ** .65 * q
                row.append((.102 * math.cos(a) * (1 + out * 1.2), .004 + (.119 + out) * math.sin(a), 1.6945 - .38 * out - 3.2 * out * out - zoff * .0035))
            rows.append(row)
    n = len(rows)
    b.add([p for r in rows for p in r], [(j * m + i, j * m + i + 1, ((j + 1) % n) * m + i + 1, ((j + 1) % n) * m + i) for j in range(n) for i in range(m - 1)] + [tuple(j * m for j in range(n)), tuple(j * m + m - 1 for j in range(n))], "black", "Head", 0)
    def shield(cz, y, r):
        half = [(0, 1.15), (.40, .98), (.92, 1.12), (1.04, 1.02), (1.02, .30), (.86, -.35), (.48, -.95), (0, -1.38)]
        return [(x * r, y, cz + z * r) for x, z in half + [(-x, z) for x, z in reversed(half[1:-1])]]
    b.rings([shield(1.741, -.118, .017), shield(1.741, -.134, .017), shield(1.741, -.137, .0145)], "gold", "Head")
    b.rings([shield(1.741, -.132, .0105), shield(1.741, -.1385, .0105), shield(1.741, -.1395, .008)], "navy_dark", "Head")
    b.xf = None

    # Placket, buttons, tie, knot and clip
    drape(b, cloth, lambda u, v: ((u - .5) * .034, 1.02 + v * .43), "shirt_blue", w, .0022, cols=4, rows=20)
    def tie(u, v):
        z = 1.128 + v * .335
        half = .0285 - .0165 * v if v > .10 else .0285 * (v / .10) ** .8 + .001
        return (u - .5) * 2 * half, z
    drape(b, cloth, tie, "navy_dark", w, .0085, cols=6, rows=24)
    b.rings([oval(z, a, .011, .012, 0, y, n=10) for z, a, y in ((1.440, .010, -.098), (1.452, .0135, -.095), (1.475, .0185, -.086), (1.488, .0170, -.078))], "navy_dark", "Chest")
    p, _ = hit(cloth, 0, 1.262)
    b.box(p + Vector((0, -.0105, 0)), (.044, .005, .007), "gold", "Chest", .3)
    for z in (1.098, 1.058):
        p, d = hit(cloth, 0, z)
        b.ball(p + d * .003, (.0055, .0030, .0055), "white", w, 10, 6)
    # Pockets, badge, name plate, pen
    for s in (1, -1):
        patch(b, cloth, [(s * .052, 1.330), (s * .124, 1.330), (s * .122, 1.250), (s * .088, 1.240), (s * .054, 1.250)], "shirt_blue", w, .0035)
        patch(b, cloth, [(s * .049, 1.338), (s * .127, 1.338), (s * .127, 1.314), (s * .088, 1.298), (s * .049, 1.314)], "navy", w, .0065)
        p, d = hit(cloth, s * .088, 1.311)
        b.ball(p + d * .007, (.0052, .0030, .0052), "gold", w, 10, 6)
    p, d = hit(cloth, .088, 1.372)
    turn = Vector((0, -1, 0)).rotation_difference(d).to_matrix().to_4x4()
    def badge(r, y, wob=0.0):
        return [p + turn @ Vector((r * (1 + wob * math.cos(6 * a)) * math.sin(a), y, r * (1 + wob * math.cos(6 * a)) * math.cos(a))) for a in [2 * math.pi * i / 36 for i in range(36)]]
    b.rings([badge(.022, .004, .16), badge(.022, -.005, .16), badge(.019, -.0075, .14)], "gold", "Chest", level=0)
    b.rings([badge(.0115, -.004), badge(.0115, -.0085), badge(.009, -.0100)], "navy", "Chest", level=0)
    patch(b, cloth, [(-.116, 1.364), (-.060, 1.364), (-.060, 1.350), (-.116, 1.350)], "gold", w, .0045)
    p, d = hit(cloth, -.112, 1.330)
    b.tube([p + d * .008 + Vector((0, 0, -.02)), p + d * .008 + Vector((0, 0, .018))], .0036, "steel", "Chest")

    # Shoulder straps and sleeve badges
    for s, side in ((1, "Left"), (-1, "Right")):
        drape(b, cloth, lambda u, v: (s * (.094 + .092 * u), .006 + (v - .5) * (.040 + .012 * u)), "navy", w, .0050, "top", 12, 6)
        drape(b, cloth, lambda u, v: (s * (.160 + .010 * u), .006 + (v - .5) * .050), "gold", w, .0072, "top", 4, 6)
        p, d = hit(cloth, s * .105, .006, "top")
        b.ball(p + d * .006, (.0058, .0058, .0034), "gold", w, 10, 6)
        b.post = lower(s, b.wide)
        for color, q, lift in (("gold", 1.0, .0030), ("navy", .80, .0045)):
            drape(b, sleeves[s], lambda u, v: (s * (.268 + (u - .5) * .060 * q), (v - .5) * .052 * q * (1 - .55 * max(0, u - .45) ** 1.2 / .52)), color, arm_w(side), lift, "top", 8, 8)
        b.post = None

    # Shoulder mic and coiled lead
    p, d = hit(cloth, -.128, 1.400)
    c = p + d * .014
    b.box(c, (.032, .024, .050), "black", "Chest", .3)
    for i in range(3):
        b.box(c + Vector((0, -.0125, -.012 + i * .010)), (.020, .003, .004), "charcoal", "Chest")
    b.tube([c + Vector((0, .004, .022)), c + Vector((0, .005, .036))], [.0045, .003], "black", "Chest", 8)
    lead = [c + Vector((0, 0, -.022))]
    for i in range(41):
        t = i / 40
        q, d = hit(cloth, -.130 - .022 * t, 1.374 - .352 * t)
        lead.append(q + d * .008 + Vector((.005 * math.cos(i * 1.6), 0, .003 * math.sin(i * 1.6))))
    lead += [Vector((-.172, -.070, 1.026)), Vector((-.184, -.030, 1.030))]
    b.tube(lead, .0028, "ink", TORSO, 5, level=0)

    # Belt kit: radio, pouch, torch, keys
    b.box((-.186, -.020, .985), (.032, .052, .096), "black", "Hips", .25)
    b.box((-.203, -.020, 1.005), (.004, .032, .024), "teal", "Hips")
    b.tube([(-.186, -.004, 1.030), (-.186, -.002, 1.090)], [.006, .004], "ink", "Hips")
    turn = Matrix.Rotation(math.radians(-34), 4, "Z")
    b.box((-.122, -.117, .986), (.054, .034, .056), "leather", "Hips", .28, turn)
    b.box((-.127, -.125, 1.002), (.058, .032, .024), "leather", "Hips", .3, turn)
    b.tube([(.190, -.010, z) for z in (1.040, 1.034, 1.012, 1.004, .866, .860)], [.019, .0205, .0205, .0145, .0145, .012], "charcoal", "Hips", 12)
    b.tube([(.190, -.010, 1.037), (.190, -.010, 1.0415)], .016, "cream", "Hips", 12)
    b.tube([(.190, -.010, .986), (.190, -.010, .966)], .0175, "leather", "Hips", 12)
    front = min(hit(pants, .118, z)[0].y for z in (.95, .93, .91))
    b.xf = lambda v: (v[0] - .022, v[1] + .112 + front - .007, v[2])      # keys rest against the trousers
    thigh = lambda v: {"Hips": .45, "LeftUpperLeg": .55}
    ring = [(.140 + .015 * math.cos(a), -.112 - .006 * math.cos(a), .952 + .015 * math.sin(a)) for a in [2 * math.pi * i / 14 for i in range(15)]]
    b.tube(ring, .0021, "steel", thigh, 6, level=0)
    for i, (dx, l) in enumerate(((-.009, .034), (0, .040), (.009, .031))):
        col, base = ("steel", "gold", "steel")[i], Vector((.140 + dx, -.113 - i * .003, .934))
        b.box(base - Vector((0, 0, l / 2)), (.0062, .003, l), col, thigh, rot=Matrix.Rotation(dx * 14, 4, "Y"))
        b.ball(base, (.0072, .0022, .0072), col, thigh, 10, 6)

    b.xf = None

    # Watch
    b.post = lower(1, b.wide)
    band = lambda x, t, d: [(x, d * math.cos(2 * math.pi * i / 16), ARM_Z + t * math.sin(2 * math.pi * i / 16)) for i in range(16)]
    b.rings([band(.634, .029, .034), band(.636, .033, .038), band(.654, .031, .036), band(.656, .026, .031)], "leather", "LeftLowerArm", (False, False))
    for r, z0, z1, col in ((.0155, .026, .038, "steel"), (.0125, .034, .0392, "white")):
        b.rings([[(.645 + q * math.cos(2 * math.pi * i / 18), q * math.sin(2 * math.pi * i / 18), ARM_Z + z) for i in range(18)] for q, z in ((r, z0), (r, z1 - .001), (r * .92, z1))], col, "LeftLowerArm", level=0)

    b.post = None


# ------------------------------------------------------------------ clothes and hair for everyone else
def panel(b, rows, start, end, color, weight, thick=.005, cols=16, cy=0.0):
    """A sheet of cloth curving round the body. rows are (z, half width, depth); angles in degrees, 270 is the front."""
    vs = []
    for extra in (thick, 0.0):
        for z, a, d in (rows if extra else reversed(rows)):
            for i in range(cols + 1):
                t = math.radians(start + (end - start) * i / cols)
                vs.append(((a + extra) * math.cos(t), cy + (d + extra) * math.sin(t), z))
    w, n = cols + 1, len(rows) * 2
    fs = [(j * w + i, j * w + i + 1, ((j + 1) % n) * w + i + 1, ((j + 1) % n) * w + i) for j in range(n) for i in range(cols)]
    fs += [tuple(j * w for j in range(n)), tuple(j * w + cols for j in range(n))]
    b.add(vs, fs, color, weight, 0)


def skirt_w(v):
    k = .75 * (1 - smooth(v[2], .90, .10))
    left = smooth(v[0], 0, .10)
    return {"Hips": 1 - k, "LeftUpperLeg": k * left, "RightUpperLeg": k * (1 - left)}


def hair_w(v):
    k = smooth(v[2], 1.475, .06)
    return {"Head": k, "Chest": 1 - k}


def mane(b, xf, color, rows, thick=.030):
    """Long hair behind the face. rows are (z, half width, depth behind, how far it comes round the front in degrees)."""
    b.xf = xf
    rings = []
    for z, a, back, fwd in rows:
        ring = []
        for r in (1, 0):
            arc = [math.radians(-fwd + (180 + 2 * fwd) * i / 12) for i in range(13)]
            for t in (arc if r else reversed(arc)):
                k = 0 if r else thick
                ring.append(((a - k) * math.cos(t), .012 + (back - k if t > 0 and t < math.pi else a * .9 - k) * math.sin(t), z))
        rings.append(ring)
    b.rings(rings, color, hair_w, level=1)
    b.xf = None


def visor(b, color, z0=1.6945, reach=.050, droop=.38):
    rows, m = [], 17
    for zoff in (0, 1):
        for q in (spread(4) if not zoff else reversed(spread(4))):
            row = []
            for i in range(m):
                t = i / (m - 1)
                a = math.radians(-158 + 136 * t)
                out = reach * math.sin(math.pi * t) ** .6 * q
                row.append((.102 * math.cos(a) * (1 + out), .004 + (.117 + out) * math.sin(a), z0 - droop * out - 2.0 * out * out - zoff * .004))
            rows.append(row)
    n = len(rows)
    b.add([p for r in rows for p in r], [(j * m + i, j * m + i + 1, ((j + 1) % n) * m + i + 1, ((j + 1) % n) * m + i) for j in range(n) for i in range(m - 1)] + [tuple(j * m for j in range(n)), tuple(j * m + m - 1 for j in range(n))], color, "Head", 0)


def dome(b, color, z0=1.688, high=.105, band=None, n=28):
    """Cap or beanie crown."""
    rows = []
    for i in range(8):
        t = math.radians(90 * i / 7.4)
        k = math.cos(t) ** .75
        rows.append([(x, y, z) for x, y, z in oval(z0 + high * math.sin(t), .102 * k + .001, .118 * k + .001, .122 * k + .001, oy=.004, n=n, p=2.05)])
    b.rings([[(x * .96, y * .96, z - .004) for x, y, z in rows[0]]] + rows, color, "Head", level=0)
    if band:
        b.rings([oval(z, a, a * 1.16, a * 1.19, oy=.004, n=n, p=2.05) for z, a in ((z0 - .012, .099), (z0 - .008, .106), (z0 + .024, .1065), (z0 + .028, .100))], band, "Head", level=0)


def glasses(b, xf, color):
    b.xf = xf
    for s in (1, -1):
        c = Vector((s * .0345, -.0985, 1.6385))
        ring = [c + Vector((.0235 * math.cos(a), .006 * abs(math.cos(a)) * (1 if math.cos(a) * s > 0 else .2), .0195 * math.sin(a))) for a in [2 * math.pi * i / 16 for i in range(17)]]
        b.tube(ring, .0024, color, "Head", 6, level=0)
        b.tube([(s * .0575, -.092, 1.642), (s * .082, -.060, 1.645), (s * .0945, -.010, 1.645), (s * .097, .020, 1.640)], .0024, color, "Head", 6, level=0)
    b.tube([(-.0115, -.099, 1.641), (0, -.103, 1.645), (.0115, -.099, 1.641)], .0024, color, "Head", 6, level=0)
    b.xf = None


def beard(b, o, tree, color, low=1.512, wide=.056):
    k, narrow = o.get("head_scale", 1.10), o.get("head_width", .95)
    def at(u, v):
        a = 2 * u - 1
        top = 1.5600 + .040 * abs(a) ** 2.2
        bottom = low + .030 * abs(a) ** 2.5
        z = bottom + (top - bottom) * v
        return a * wide * k * narrow * (1 - .22 * (1 - v)), 1.507 + (z - 1.507) * k
    drape(b, tree, at, color, "Head", .0075, cols=20, rows=8)


def hood(b, color):
    """Hood lying on the back, with drawstrings."""
    ring = [(.092 * math.sin(t), .012 - (.078 if math.cos(t) > 0 else .098) * math.cos(t), 1.468 + .022 * (1 - math.cos(t)) / 2) for t in [2 * math.pi * i / 20 for i in range(21)]]
    b.tube(ring, [.017 + .017 * (1 - math.cos(2 * math.pi * i / 20)) / 2 for i in range(21)], color, "Chest", 10, 1.2, level=0)
    b.rings([oval(z, a, .02, d, oy=.070, n=20) for z, a, d in ((1.330, .012, .030), (1.342, .046, .046), (1.375, .080, .058), (1.420, .100, .062), (1.460, .104, .052), (1.480, .092, .034))], color, "Chest", level=0)


def strings(b, cloth, color):
    for s in (1, -1):
        pts = []
        for i in range(6):
            p, d = hit(cloth, s * (.030 + .004 * i), 1.425 - .020 * i)
            pts.append(p + d * .004)
        b.tube(pts, [.0030] * 5 + [.0048], color, "Chest", 6, level=0)


def buttons(b, cloth, w, color, zs, x=0.0):
    for z in zs:
        p, d = hit(cloth, x, z)
        b.ball(p + d * .003, (.0060, .0032, .0060), color, w, 10, 6)


def dressed(b, o, neck=True):
    """Everything every ordinary person has. Returns what details are draped on."""
    pants = trousers(b, o)
    cloth, w, sleeves = shirt(b, o)
    if o.get("belt"):
        belt(b, o)
    else:
        k = o.get("wide", 1.0)
        b.rings([oval(z, a * k, f, bk, n=32) for z, a, f, bk in ((.962, .165, .119, .121), (.968, .173, .127, .129), (1.010, .172, .127, .125), (1.016, .165, .120, .118))], o.get("hem", o["top"]), "Hips")
    for s, side in ((1, "Left"), (-1, "Right")):
        boots(b, o, side, s)
    xf, face = head(b, o)
    if neck:
        b.rings([oval(z, a, f, bk, oy=.004, n=28) for z, a, f, bk in ((1.440, .070, .054, .066), (1.470, .086, .070, .084), (1.482, .083, .067, .081), (1.486, .074, .058, .072))], o.get("trim", o["top"]), "Chest", (False, False))
    return pants, cloth, w, sleeves, xf, face


def worker(b):
    o = dict(skin="skin1", hair="hair_brown", top="leaf", trim="leaf_dark", legs="charcoal", legs_dark="black", shoes="black", sole="cream", laces="cream", belt="black",
             iris="iris_brown", jaw=.98, nose_w=.95, brow_thick=1.0, smile=.0060, mouth_w=.028, short_sleeves=True, head_scale=1.03, muscle=.10, lid_up=27)
    pants, cloth, w, sleeves, xf, face = dressed(b, o, False)
    collar(b, "leaf_dark")
    hair_shell(b, o, xf, [9, 9, 9, 1.700, 1.640, 1.600, 1.580, 1.575], .007)
    b.xf = lambda v: xf((v[0] * 1.02, v[1] * 1.02, v[2]))
    dome(b, "red", band="red_dark")
    visor(b, "red_dark", 1.686, .062, .30)
    b.ball((0, .004, 1.794), (.009, .009, .005), "red_dark", "Head", 10, 6)
    b.rings([[(.021 * math.cos(a) * k, y, 1.738 + .021 * math.sin(a) * k) for a in [2 * math.pi * i / 20 for i in range(20)]] for y, k in ((-.090, 1), (-.1135, 1), (-.1150, .85))], "cream", "Head", level=0)
    b.xf = None
    # Apron: bib, skirt, straps, pocket, bow and name badge
    patch(b, cloth, [(-.092, 1.330), (.092, 1.330), (.118, 1.150), (.128, 1.020), (-.128, 1.020), (-.118, 1.150)], "red", w, .0060, cols=14, rows=12)
    patch(b, cloth, [(-.094, 1.334), (.094, 1.334), (.096, 1.318), (-.096, 1.318)], "red_dark", w, .0085, cols=14, rows=3)
    for s in (1, -1):
        patch(b, cloth, [(s * .064, 1.460), (s * .078, 1.458), (s * .088, 1.325), (s * .070, 1.325)], "red_dark", w, .0060, cols=3, rows=12)
    panel(b, [(1.030, .176, .132), (.970, .182, .139), (.880, .192, .152), (.780, .198, .160), (.690, .200, .164)], 196, 344, "red", skirt_w, .006, 24)
    panel(b, [(1.034, .180, .137), (1.004, .181, .138)], 180, 360, "red_dark", "Hips", .006, 24)
    panel(b, [(1.034, .180, .137), (1.004, .181, .138)], 0, 180, "red_dark", "Hips", .006, 24)
    panel(b, [(.940, .1885, .1475), (.830, .1980, .1600)], 236, 304, "red_dark", skirt_w, .006, 14)
    for s in (1, -1):
        b.ball((s * .034, .152, 1.020), (.034, .010, .016), "red_dark", "Hips", 14, 8, Matrix.Rotation(s * .35, 4, "Y"))
        b.tube([(s * .008, .152, 1.012), (s * .026, .158, .960), (s * .034, .158, .905)], [.009, .010, .006], "red_dark", "Hips", 8, .45)
    b.ball((0, .156, 1.018), (.012, .010, .012), "red", "Hips", 10, 8)
    patch(b, cloth, [(.030, 1.296), (.082, 1.296), (.082, 1.268), (.030, 1.268)], "cream", w, .0100, cols=8, rows=4)
    patch(b, cloth, [(.036, 1.286), (.076, 1.286), (.076, 1.280), (.036, 1.280)], "charcoal", w, .0108, cols=6, rows=2)
    for x, c in ((-.030, "steel"), (-.018, "teal")):
        b.tube([(x, -.166, .925), (x, -.166, .965)], .0040, c, "Hips", 8)


def farmer(b):
    """Honest Jo: checked shirt, dungarees and a straw hat."""
    o = dict(skin="skin2", hair="hair_grey", top="red", trim="red_dark", legs="denim", legs_dark="navy", shoes="leather", sole="ink", laces="tan", belt="navy",
             iris="iris_blue", jaw=1.02, nose_w=1.08, brow_thick=1.4, smile=-.0030, mouth_w=.028, short_sleeves=False, head_scale=1.02, muscle=.35, lid_up=22)
    pants, cloth, w, sleeves, xf, face = dressed(b, o, False)
    collar(b, "red_dark")
    hair_shell(b, o, xf, [9, 9, 9, 1.700, 1.640, 1.600, 1.580, 1.575], .007)
    b.xf = lambda v: xf((v[0] * 1.03, v[1] * 1.03, v[2]))
    dome(b, "straw", band="red_dark")
    brim = lambda k, z, droop: [(.105 * k * math.cos(a), .004 + .122 * k * math.sin(a), z - droop * abs(math.cos(a)) ** 2 * -.012) for a in [2 * math.pi * i / 36 for i in range(36)]]
    b.rings([brim(1.0, 1.678, 0), brim(1.45, 1.672, .4), brim(1.80, 1.672, 1.6), brim(1.82, 1.678, 1.7), brim(1.45, 1.680, .5), brim(1.0, 1.692, 0)], "straw", "Head", level=0)
    b.xf = None
    patch(b, cloth, [(-.105, 1.320), (.105, 1.320), (.125, 1.150), (.150, 1.000), (-.150, 1.000), (-.125, 1.150)], "denim", w, .0070, cols=16, rows=14)
    patch(b, cloth, [(-.107, 1.324), (.107, 1.324), (.109, 1.306), (-.109, 1.306)], "navy", w, .0092, cols=14, rows=3)
    patch(b, cloth, [(-.055, 1.270), (.055, 1.270), (.055, 1.180), (.0, 1.165), (-.055, 1.180)], "navy", w, .0092, cols=10, rows=8)
    for s in (1, -1):
        patch(b, cloth, [(s * .066, 1.462), (s * .088, 1.458), (s * .098, 1.312), (s * .072, 1.312)], "denim", w, .0070, cols=4, rows=12)
        patch(b, cloth, [(s * .078, 1.322), (s * .092, 1.322), (s * .092, 1.306), (s * .078, 1.306)], "gold", w, .0120, cols=3, rows=3)


CLOTHES = dict(skin="c_skin", hair="c_hair", top="c_top", trim="c_trim", legs="c_legs", legs_dark="c_legs_dark", shoes="c_shoes", sole="cream", laces="cream")


def shopper_long(b):
    """Woman with long hair, jumper and a scarf."""
    o = dict(CLOTHES, muscle=-.55, bust=1.0, jaw=.88, head_scale=1.03, head_width=.93, nose_w=.80, nose_l=.85, lips=1.25, brow_thick=.65, smile=.0050, lid_up=29, lid_low=20, neck=.86, iris="iris_blue", wide=.97)
    pants, cloth, w, sleeves, xf, face = dressed(b, o)
    hair_shell(b, o, xf, [1.712, 1.710, 1.700, 1.680, 1.600, 1.540, 1.520, 1.515], .012)
    mane(b, xf, "c_hair", [(1.735, .086, .104, 8), (1.700, .104, .122, 16), (1.640, .113, .130, 20), (1.570, .108, .130, 18), (1.500, .110, .122, 14), (1.430, .112, .124, 6), (1.370, .100, .128, -4), (1.335, .070, .122, -20)])
    ring = [(.088 * math.sin(t), .004 - .080 * math.cos(t), 1.476 + .010 * math.cos(t * 2)) for t in [2 * math.pi * i / 20 for i in range(21)]]
    b.tube(ring, .021, "c_accent", "Chest", 10, 1.15, level=0)
    drape(b, cloth, lambda u, v: (.030 + (u - .5) * .050 + .012 * (1 - v), 1.235 + v * .230), "c_accent", w, .0150, cols=8, rows=14)
    b.ball((.034, -.092, 1.462), (.026, .020, .022), "c_accent", "Chest", 14, 10)


def shopper_bun(b):
    """Older woman with a bun, glasses and a long cardigan."""
    o = dict(CLOTHES, muscle=-.35, bust=1.0, belly=.018, jaw=.95, head_scale=1.03, nose_w=.95, lips=.95, brow_thick=.60, smile=.0065, lid_up=25, lid_low=20, neck=.90, iris="iris_green", wide=1.05)
    pants, cloth, w, sleeves, xf, face = dressed(b, o)
    hair_shell(b, o, xf, [1.725, 1.722, 1.712, 1.690, 1.630, 1.585, 1.560, 1.550], .013)
    b.xf = xf
    b.ball((0, .108, 1.745), (.045, .040, .042), "c_hair", "Head", 18, 12)
    b.tube([(.040 * math.cos(a), .090 + .010 * math.sin(a), 1.728 + .036 * math.sin(a)) for a in [2 * math.pi * i / 14 for i in range(15)]], .0060, "c_accent", "Head", 8, level=0)
    b.xf = None
    glasses(b, xf, "c_accent")
    panel(b, [(1.170, .152, .108), (1.120, .165, .124), (1.070, .177, .138), (1.020, .186, .146), (.970, .193, .152), (.900, .200, .160), (.800, .206, .166), (.740, .206, .166)], -72, 252, "c_top", skirt_w, .008, 34)
    for s in (1, -1):
        patch(b, cloth, [(s * .020, 1.440), (s * .036, 1.440), (s * .052, 1.030), (s * .034, 1.030)], "c_trim", w, .0055, cols=4, rows=16)
    patch(b, cloth, [(-.026, 1.440), (.026, 1.440), (.036, 1.030), (-.036, 1.030)], "cream", w, .0030, cols=8, rows=16)
    beads = [hit(cloth, .070 * math.sin(t), 1.430 - .052 * math.cos(t)) for t in [-1.35 + 2.7 * i / 14 for i in range(15)]]
    for p, d in beads:
        b.ball(p + d * .007, (.0062, .0062, .0062), "white", "Chest", 8, 6)


def shopper_hoodie(b):
    """Young man in a hoodie and beanie, with a short beard."""
    o = dict(CLOTHES, muscle=.25, jaw=1.03, head_scale=1.02, nose_w=1.10, lips=1.05, brow_thick=1.25, smile=.0015, lid_up=22, lid_low=18, iris="iris_brown", hem="c_trim")
    pants, cloth, w, sleeves, xf, face = dressed(b, o, False)
    hood(b, "c_top"); strings(b, cloth, "cream")
    hair_shell(b, o, xf, [9, 9, 9, 1.700, 1.622, 1.585, 1.565, 1.560], .006)
    b.xf = lambda v: xf((v[0] * 1.02, v[1] * 1.02, v[2]))
    dome(b, "c_accent", 1.690, .120, "c_accent")
    b.xf = None
    beard(b, o, face, "c_hair")
    patch(b, cloth, [(-.070, 1.170), (.070, 1.170), (.110, 1.100), (.112, 1.035), (-.112, 1.035), (-.110, 1.100)], "c_trim", w, .0060, cols=14, rows=8)


def shopper_grandad(b):
    """Round older man: bald on top, moustache, glasses, waistcoat and tie."""
    o = dict(CLOTHES, sleeves="cream", trim="cream", muscle=-.05, belly=.045, wide=1.08, jaw=1.06, head_scale=1.03, nose_w=1.25, nose_l=1.10, lips=.9, brow_thick=1.35, smile=.0040, lid_up=22, lid_low=18, iris="iris_blue", stache="c_hair", belt="leather")
    pants, cloth, w, sleeves, xf, face = dressed(b, o, False)
    collar(b, "cream")
    patch(b, cloth, [(-.052, 1.475), (.052, 1.475), (.030, 1.340), (.003, 1.215), (-.003, 1.215), (-.030, 1.340)], "cream", w, .0030, cols=10, rows=18)
    hair_shell(b, o, xf, [9, 9, 9, 9, 1.622, 1.575, 1.560, 1.555], .009, 1.700)
    glasses(b, xf, "charcoal")
    for s in (1, -1):
        patch(b, cloth, [(s * .066, 1.150), (s * .118, 1.150), (s * .118, 1.136), (s * .066, 1.136)], "c_trim", w, .0090, cols=6, rows=3)
    drape(b, cloth, lambda u, v: ((u - .5) * (.034 - .010 * v), 1.230 + v * .230), "c_accent", w, .0060, cols=6, rows=14)
    b.rings([oval(z, a, .011, .012, 0, y, n=10) for z, a, y in ((1.440, .010, -.083), (1.452, .0135, -.081), (1.475, .0185, -.074), (1.488, .0170, -.067))], "c_accent", "Chest")
    buttons(b, cloth, w, "gold", (1.185, 1.140, 1.095, 1.060), .012)


def shopper_curly(b):
    """Woman with big curly hair, a sleeveless jacket and a crossbody purse."""
    o = dict(CLOTHES, muscle=-.45, bust=1.0, jaw=.92, head_scale=1.03, head_width=.95, nose_w=1.10, nose_l=.90, lips=1.35, brow_thick=.75, smile=.0070, mouth_w=.028, lid_up=29, lid_low=20, neck=.88, iris="iris_brown")
    pants, cloth, w, sleeves, xf, face = dressed(b, o)
    hair_shell(b, o, xf, [1.715, 1.712, 1.700, 1.675, 1.600, 1.560, 1.545, 1.540], .016)
    b.xf = xf
    p, seed = Builder(0), 7
    for i in range(46):
        z = 1 - 1.30 * (i + .5) / 46
        r, a = math.sqrt(max(0, 1 - z * z)), i * 2.39996
        v = Vector((r * math.cos(a), r * math.sin(a), z))
        if v.y < -.42 and v.z < .62:
            continue
        p.ball((v.x * .105, .026 + v.y * .112, 1.668 + v.z * .118), (.036, .036, .034), "white", "Head", 10, 8)
    p.verts = [tuple(xf(v)) for v in p.verts]
    b.xf = None
    b.fuse(p, .0065, 3, 3600, "c_hair", hair_w)
    for s in (1, -1):
        b.xf = xf
        b.tube([(s * .094, .010 + .013 * math.sin(a), 1.592 + .013 * math.cos(a)) for a in [2 * math.pi * i / 12 for i in range(13)]], .0022, "gold", "Head", 6, level=0)
        b.xf = None
        patch(b, cloth, [(s * .030, 1.462), (s * .052, 1.462), (s * .074, 1.330), (s * .070, 1.030), (s * .048, 1.030), (s * .050, 1.330)], "c_trim", w, .0062, cols=5, rows=22)
        patch(b, cloth, [(s * .088, 1.335), (s * .140, 1.335), (s * .140, 1.316), (s * .114, 1.304), (s * .088, 1.316)], "c_trim", w, .0062, cols=8, rows=5)
    patch(b, cloth, [(-.040, 1.462), (.040, 1.462), (.060, 1.330), (.058, 1.030), (-.058, 1.030), (-.060, 1.330)], "cream", w, .0030, cols=12, rows=22)
    strap = []
    for i in range(13):
        q, d = hit(cloth, -.100 + .270 * i / 12, 1.450 - .440 * i / 12)
        strap.append(q + d * .0115)
    b.tube(strap, .0085, "c_accent", TORSO, 8, .45, level=0)
    b.box((.200, -.030, .930), (.050, .160, .120), "c_accent", "Hips", .30)
    b.box((.206, -.030, .955), (.052, .166, .062), "c_accent", "Hips", .30)
    b.box((.235, -.030, .930), (.008, .026, .020), "gold", "Hips", .3)


def thief(b):
    """The player: black hoodie, red beanie and a burglar's eye mask."""
    o = dict(CLOTHES, muscle=.30, jaw=1.0, head_scale=1.02, nose_w=1.05, lips=1.0, brow_thick=1.2, smile=.0030, lid_up=20, lid_low=16, iris="iris_green", hem="charcoal", skin="skin1", hair="hair_ginger", top="ink", trim="charcoal")
    pants, cloth, w, sleeves, xf, face = dressed(b, o, False)
    hood(b, "ink"); strings(b, cloth, "red")
    hair_shell(b, o, xf, [9, 9, 9, 1.700, 1.622, 1.585, 1.565, 1.560], .006)
    b.xf = lambda v: xf((v[0] * 1.02, v[1] * 1.02, v[2]))
    dome(b, "red", 1.690, .120, "red_dark")
    b.xf = None
    k = o["head_scale"]
    for s in (1, -1):          # the mask, with an opening for each eye
        c = Vector((s * .0345, -.0965, 1.6385))
        rs = [[c + Vector((rx * math.cos(a), .010 * abs(math.cos(a)) * (1 if math.cos(a) * s > 0 else .1) - lift, rz * math.sin(a))) for a in [2 * math.pi * i / 20 for i in range(20)]] for rx, rz, lift in ((.021, .0125, .002), (.024, .016, .006), (.034, .024, .004), (.037, .026, -.004))]
        b.rings(rs, "ink", "Head", level=0)
        b.tube([(s * .066, -.080, 1.640), (s * .088, -.045, 1.642), (s * .097, .010, 1.642), (s * .092, .060, 1.642)], .010, "ink", "Head", 7, level=0)
    b.block((0, -.108, 1.640), (.022, .012, .018), "ink", "Head") if False else b.tube([(-.014, -.104, 1.642), (0, -.112, 1.644), (.014, -.104, 1.642)], .009, "ink", "Head", 7, level=0)
    patch(b, cloth, [(-.070, 1.170), (.070, 1.170), (.110, 1.100), (.112, 1.035), (-.112, 1.035), (-.110, 1.100)], "charcoal", w, .0060, cols=14, rows=8)


CHARACTERS = {"thief": thief, "guard": guard, "worker": worker, "farmer": farmer, "shopper_long": shopper_long, "shopper_bun": shopper_bun, "shopper_hoodie": shopper_hoodie, "shopper_grandad": shopper_grandad, "shopper_curly": shopper_curly}


# ------------------------------------------------------------------ scene
def scene():
    sc = bpy.data.scenes.get(SCENE) or bpy.data.scenes.new(SCENE)
    if bpy.context.window:
        bpy.context.window.scene = sc
    return sc


def build(name, location=(0, 0, 0)):
    sc = scene()
    for ob in [ob for ob in sc.objects if ob.name in (name, name + "_Rig") or ob.name.startswith(name + "_LOD")]:
        bpy.data.objects.remove(ob, do_unlink=True)
    b = Builder()
    CHARACTERS[name](b)

    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(b.verts, [], b.faces)
    uv = mesh.uv_layers.new(name="UVMap")
    for poly, color in zip(mesh.polygons, b.colors):
        for li in poly.loop_indices:
            uv.data[li].uv = swatch_uv(color)
    mesh.materials.clear()
    mesh.materials.append(palette_material())
    mesh.shade_smooth()
    ob = bpy.data.objects.new(name, mesh)
    sc.collection.objects.link(ob)

    arm = bpy.data.armatures.new(name + "_Rig")
    rig = bpy.data.objects.new(name + "_Rig", arm)
    sc.collection.objects.link(rig)
    bpy.context.view_layer.objects.active = rig
    bpy.ops.object.mode_set(mode="EDIT")
    bones = skeleton(b.wide)
    for n, (h, t, _) in bones.items():
        e = arm.edit_bones.new(n)
        e.head, e.tail = h, t
    for n, (_, _, p) in bones.items():
        if p:
            arm.edit_bones[n].parent = arm.edit_bones[p]
    bpy.ops.object.mode_set(mode="OBJECT")

    groups = {n: ob.vertex_groups.new(name=n) for n in bones}
    for i, w in enumerate(b.weights):
        for bone, x in w.items():
            if x > .001:
                groups[bone].add([i], x, "REPLACE")
    soft = ob.vertex_groups.new(name="Simplify")
    SKINS[name] = list(b.big)
    for i, z in b.big:
        soft.add(list(range(i, z)), 1.0, "REPLACE")
    ob.parent = rig
    ob.modifiers.new("Rig", "ARMATURE").object = rig
    rig.location = location
    return rig


def pose(rig, on=True):
    """Relaxed standing pose for previews. Off returns to the T-pose."""
    for pb in rig.pose.bones:
        pb.matrix_basis = Matrix()
    bpy.context.view_layer.update()
    if not on:
        return
    def turn(bone, axis, deg):
        pb = rig.pose.bones[bone]
        m = pb.matrix.copy()
        h = m.to_translation()
        pb.matrix = Matrix.Translation(h) @ Matrix.Rotation(math.radians(deg), 4, axis) @ Matrix.Translation(-h) @ m
        bpy.context.view_layer.update()
    turn("LeftUpperArm", "Y", 24); turn("RightUpperArm", "Y", -24)
    turn("LeftLowerArm", "X", -18); turn("RightLowerArm", "X", -30)
    turn("LeftUpperLeg", "X", -9); turn("LeftLowerLeg", "X", 5)
    turn("RightUpperLeg", "X", 7); turn("RightLowerLeg", "X", 8)
    turn("Head", "Z", 8)


def preview(path, rig, shots=((-28, 1.0, 2.05), (150, 1.0, 2.05), (0, 1.67, .50), (-38, 1.67, .50)), size=(620, 900)):
    """Renders the character from several angles into one picture. Each shot is (turn, height, view size)."""
    import numpy as np
    sc = scene()
    for ob in [ob for ob in sc.objects if ob.name.startswith("Preview")]:
        bpy.data.objects.remove(ob, do_unlink=True)
    cam = bpy.data.objects.new("PreviewCam", bpy.data.cameras.new("PreviewCam"))
    cam.data.type = "ORTHO"
    sc.collection.objects.link(cam)
    sc.camera = cam
    for n, loc, e, s, col in (("PreviewKey", (-2.6, -3.6, 4.2), 330, 1.2, (1, .95, .86)), ("PreviewFill", (3.6, -2.6, 2.0), 90, 3, (.80, .90, 1)), ("PreviewRim", (1.8, 3.4, 3.4), 260, 1.5, (1, .90, .75))):
        l = bpy.data.objects.new(n, bpy.data.lights.new(n, "AREA"))
        l.data.energy, l.data.size, l.data.color, l.location = e, s, col, loc
        l.rotation_euler = (Vector((0, 0, 1.1)) - Vector(loc)).to_track_quat("-Z", "Y").to_euler()
        sc.collection.objects.link(l)
    if not sc.world:
        sc.world = bpy.data.worlds.new("PreviewWorld")
    sc.world.use_nodes = True
    bg = next((x for x in sc.world.node_tree.nodes if x.type == "BACKGROUND"), None)
    if bg:
        bg.inputs[0].default_value = (.60, .56, .47, 1)
        bg.inputs[1].default_value = .55
    sc.render.engine = "BLENDER_EEVEE"
    sc.view_settings.view_transform = "Standard"
    sc.render.resolution_x, sc.render.resolution_y = size
    others = [ob for ob in sc.objects if ob.type in ("MESH", "ARMATURE") and ob is not rig and ob.parent is not rig]
    for ob in others:
        ob.hide_render = True
    parts = []
    for i, (turn, height, view) in enumerate(shots):
        rig.rotation_euler = (0, 0, math.radians(turn))
        cam.data.ortho_scale = view
        cam.location = (0, -6, height - .08 + .5)
        cam.rotation_euler = (math.radians(90) - math.atan2(.5, 6), 0, 0)
        cam.location.z = height + .5
        sc.render.filepath = path + ".part%d.png" % i
        bpy.ops.render.render(write_still=True, scene=sc.name)
        img = bpy.data.images.load(sc.render.filepath)
        parts.append(np.array(img.pixels[:], dtype=np.float32).reshape(size[1], size[0], 4))
        bpy.data.images.remove(img)
        os.remove(sc.render.filepath)
    for ob in others:
        ob.hide_render = False
    rig.rotation_euler = (0, 0, 0)
    sheet = np.concatenate(parts, axis=1)
    out = bpy.data.images.new("PreviewSheet", sheet.shape[1], sheet.shape[0])
    out.pixels = sheet.ravel()
    out.filepath_raw, out.file_format = path, "PNG"
    out.save()
    bpy.data.images.remove(out)


SKINS = {}      # vertex ranges of the smooth skin, by character


def export(name, folder, lods=(24000, 8000, 2400)):
    """Writes <name>.fbx with lighter copies for distance. Unity turns the _LOD names into a LOD group."""
    sc, rig, src = scene(), bpy.data.objects[name + "_Rig"], bpy.data.objects[name]
    pose(rig, False)
    bpy.ops.object.select_all(action="DESELECT")
    made, report = [], []
    full_tris = sum(len(p.vertices) - 2 for p in src.data.polygons)
    for i, budget in enumerate(lods):
        ratio = min(1.0, budget / full_tris)
        ob = src.copy()
        ob.data = src.data.copy()
        bm = bmesh.new()
        bm.from_mesh(ob.data)
        bmesh.ops.triangulate(bm, faces=bm.faces, ngon_method="EAR_CLIP")
        bm.to_mesh(ob.data)
        bm.free()
        ob.name = "%s_LOD%d" % (name, i)
        sc.collection.objects.link(ob)
        if ratio < 1:
            m = ob.modifiers.new("Lighter", "DECIMATE")
            m.ratio = ratio
            if i == 0:
                m.vertex_group, m.vertex_group_factor = "Simplify", 1.0
                soft = set(v for i0, i1 in SKINS.get(name, []) for v in range(i0, i1))
                skin_tris = sum(len(p.vertices) - 2 for p in src.data.polygons if p.vertices[0] in soft)
                m.ratio = max(ratio, 1 - .55 * skin_tris / full_tris)
            bpy.context.view_layer.objects.active = ob
            bpy.ops.object.modifier_move_to_index(modifier=m.name, index=0)
            bpy.ops.object.modifier_apply(modifier=m.name)
            m = ob.modifiers.new("Shading", "DATA_TRANSFER")
            m.object, m.use_loop_data, m.data_types_loops, m.loop_mapping = src, True, {"CUSTOM_NORMAL"}, "POLYINTERP_LNORPROJ"
            m.use_max_distance, m.max_distance = True, .012
            bpy.ops.object.modifier_move_to_index(modifier=m.name, index=0)
            bpy.ops.object.modifier_apply(modifier=m.name)
        ob.select_set(True)
        made.append(ob)
        report.append(sum(len(p.vertices) - 2 for p in ob.data.polygons))
    rig.select_set(True)
    bpy.context.view_layer.objects.active = rig
    bpy.ops.export_scene.fbx(filepath=os.path.join(folder, name + ".fbx"), use_selection=True, object_types={"ARMATURE", "MESH"}, apply_scale_options="FBX_SCALE_ALL",
                             add_leaf_bones=False, bake_anim=False, use_mesh_modifiers=False, mesh_smooth_type="OFF")
    for ob in made:
        data = ob.data
        bpy.data.objects.remove(ob, do_unlink=True)
        bpy.data.meshes.remove(data)
    return report
