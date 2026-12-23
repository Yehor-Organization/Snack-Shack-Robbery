"""Turns motion-capture walks (.bvh) into one clean, looping step cycle each, for PeopleAnimations.cs.

    python -I extract_cycles.py <folder with bvh files> <output folder>

The recordings are from the CMU Graphics Lab Motion Capture Database (mocap.cs.cmu.edu), free for any use:
35_01 (walk) and 09_01 (run). One step is taken and mirrored, so both sides match. Output is in Unity's axes: X right, Y up, Z forward.
"""
import json, math, os, sys

SRC, OUT = sys.argv[1], sys.argv[2]
PHASES = 32


def mul(a, b): return [[sum(a[i][k] * b[k][j] for k in range(3)) for j in range(3)] for i in range(3)]
def app(m, v): return [sum(m[i][k] * v[k] for k in range(3)) for i in range(3)]
def tr(m): return [[m[j][i] for j in range(3)] for i in range(3)]


def rot(axis, deg):
    c, s = math.cos(math.radians(deg)), math.sin(math.radians(deg))
    return {"X": [[1, 0, 0], [0, c, -s], [0, s, c]], "Y": [[c, 0, s], [0, 1, 0], [-s, 0, c]], "Z": [[c, -s, 0], [s, c, 0], [0, 0, 1]]}[axis]


def read(path):
    words, joints, stack, i = open(path).read().split(), [], [], 0
    while words[i] != "MOTION":
        w = words[i]
        if w in ("ROOT", "JOINT", "End"):
            joints.append(dict(name=words[i + 1] if w != "End" else joints[-1]["name"] + "_End", parent=stack[-1] if stack else None, channels=[]))
            i += 1
        elif w == "{": stack.append(len(joints) - 1)
        elif w == "}": stack.pop()
        elif w == "OFFSET": joints[-1]["offset"] = [float(x) for x in words[i + 1:i + 4]]; i += 3
        elif w == "CHANNELS":
            n = int(words[i + 1]); joints[-1]["channels"] = words[i + 2:i + 2 + n]; i += 1 + n
        i += 1
    count, dt = int(words[i + 2]), float(words[i + 5])
    data = [float(x) for x in words[i + 6:]]
    width, frames = sum(len(j["channels"]) for j in joints), []
    for f in range(1, count):            # frame 0 is the calibration pose
        row, k, pos, ori = data[f * width:(f + 1) * width], 0, {}, {}
        for j in joints:
            local, move = [[1, 0, 0], [0, 1, 0], [0, 0, 1]], list(j["offset"])
            for c in j["channels"]:
                if c.endswith("position"): move["XYZ".index(c[0])] += row[k]
                else: local = mul(local, rot(c[0], row[k]))
                k += 1
            if j["parent"] is None: pos[j["name"]], ori[j["name"]] = move, local
            else:
                p = joints[j["parent"]]["name"]
                pos[j["name"]] = [a + b for a, b in zip(pos[p], app(ori[p], move))]
                ori[j["name"]] = mul(ori[p], local)
        frames.append((pos, ori))
    return frames, dt


def quat(m):
    t = m[0][0] + m[1][1] + m[2][2]
    if t > 0:
        s = math.sqrt(t + 1) * 2
        q = [(m[2][1] - m[1][2]) / s, (m[0][2] - m[2][0]) / s, (m[1][0] - m[0][1]) / s, s / 4]
    else:
        i = max(range(3), key=lambda a: m[a][a]); j, k = (i + 1) % 3, (i + 2) % 3
        s = math.sqrt(m[i][i] - m[j][j] - m[k][k] + 1) * 2
        q = [0, 0, 0, (m[k][j] - m[j][k]) / s]
        q[i], q[j], q[k] = s / 4, (m[j][i] + m[i][j]) / s, (m[k][i] + m[i][k]) / s
    return [q[0], -q[1], -q[2], q[3]]          # mirrored into Unity's left-handed axes


def unit(v):
    n = math.sqrt(sum(x * x for x in v)); return [x / n for x in v]


LIMBS = {"UpperArm": ("Arm", "ForeArm"), "LowerArm": ("ForeArm", "Hand"), "UpperLeg": ("UpLeg", "Leg"), "LowerLeg": ("Leg", "Foot"), "Foot": ("Foot", "ToeBase")}
BODY = {"Hips": "Hips", "Spine": "LowerBack", "Chest": "Spine1", "Neck": "Neck1", "Head": "Head"}

for name, style in (("35_01", "Walk"), ("09_01", "Run")):
    path = os.path.join(SRC, name + ".bvh")
    if not os.path.exists(path): continue
    frames, dt = read(path)
    a, z = frames[0][0]["Hips"], frames[-1][0]["Hips"]
    go = unit([z[0] - a[0], 0, z[2] - a[2]])
    face = [[go[2], 0, -go[0]], [0, 1, 0], [go[0], 0, go[2]]]      # turns the walking direction to +Z
    # A step runs from one foot being furthest ahead to the other one
    ahead = [app(face, [l - r for l, r in zip(p["LeftFoot"], p["RightFoot"])])[2] for p, _ in frames]
    gap = int(.2 / dt)
    left = [(i, 1) for i in range(gap, len(ahead) - gap) if ahead[i] == max(ahead[i - gap:i + gap])]
    right = [(i, -1) for i in range(gap, len(ahead) - gap) if ahead[i] == min(ahead[i - gap:i + gap])]
    steps = sorted(left + right)
    if len(steps) < 2:
        print(name, "no full step", steps, len(frames)); continue
    mid = (len(steps) - 1) // 2
    (s, first), (e, _) = steps[mid], steps[mid + 1]
    leg = sum(abs(x) ** 2 for x in [l - h for l, h in zip(frames[0][0]["LeftLeg"], frames[0][0]["LeftUpLeg"])]) ** .5 + sum(abs(x) ** 2 for x in [l - h for l, h in zip(frames[0][0]["LeftFoot"], frames[0][0]["LeftLeg"])]) ** .5
    travel = app(face, [q - p for p, q in zip(frames[s][0]["Hips"], frames[e][0]["Hips"])])[2]

    def at(t):
        i = int(t); f = t - i; j = min(i + 1, len(frames) - 1); out = {}
        for b, src in BODY.items():
            q0, q1 = quat(mul(face, frames[i][1][src])), quat(mul(face, frames[j][1][src]))
            if sum(x * y for x, y in zip(q0, q1)) < 0: q1 = [-x for x in q1]
            out[b] = unit([x + (y - x) * f for x, y in zip(q0, q1)])
        for side in ("Left", "Right"):
            for limb, (p, q) in LIMBS.items():
                v = [0, 0, 0]
                for k, w in ((i, 1 - f), (j, f)):
                    d = app(face, [y - x for x, y in zip(frames[k][0][side + p], frames[k][0][side + q])])
                    v = [x + w * y for x, y in zip(v, unit(d))]
                out[side + limb] = unit([-v[0], v[1], v[2]])
        h = app(face, frames[i][0]["Hips"]); g = app(face, frames[s][0]["Hips"])
        out["HipSide"] = [-(h[0] - g[0]) / leg]
        return out

    def mirror(row):
        out = {}
        for key, v in row.items():
            other = key.replace("Left", "#").replace("Right", "Left").replace("#", "Right")
            out[other] = [-v[0]] if len(v) == 1 else [-v[0], v[1], v[2]] if len(v) == 3 else [v[0], -v[1], -v[2], v[3]]
        return out

    half = PHASES // 2
    rows = [at(s + (e - s) * k / half) for k in range(half + 1)]
    if first < 0: rows = [mirror(r) for r in rows]          # always start with the left foot in front
    goal = mirror(rows[0])
    for key in goal:        # ease the end of the step into the mirrored start
        if len(goal[key]) == 4 and sum(x * y for x, y in zip(goal[key], rows[-1][key])) < 0: goal[key] = [-x for x in goal[key]]
        miss = [g - v for g, v in zip(goal[key], rows[-1][key])]
        for k in range(half + 1):
            v = [x + m * (k / half) for x, m in zip(rows[k][key], miss)]
            rows[k][key] = v if len(v) == 1 else unit(v)
    rows = rows[:-1] + [mirror(r) for r in rows[:-1]] + [rows[0]]
    e = s + 2 * (e - s); travel *= 2
    avg = sum(r["HipSide"][0] for r in rows[:-1]) / PHASES
    for r in rows: r["HipSide"] = [r["HipSide"][0] - avg]
    json.dump(dict(source="CMU mocap " + name, period=round((e - s) * dt, 4), strideInLegs=round(travel / leg, 4), bones=[dict(name=k, values=[round(x, 5) for r in rows[:-1] for x in r[k]]) for k in rows[0]]),
              open(os.path.join(OUT, style + ".json"), "w"))
    arm = [math.degrees(math.atan2(r["LeftUpperArm"][2], -r["LeftUpperArm"][1])) for r in rows]
    elbow = [math.degrees(math.acos(max(-1, min(1, sum(x * y for x, y in zip(r["LeftUpperArm"], r["LeftLowerArm"])))))) for r in rows]
    thigh = [math.degrees(math.atan2(r["LeftUpperLeg"][2], -r["LeftUpperLeg"][1])) for r in rows]
    print(style, name, "period %.2f stride/leg %.2f arm %.0f..%.0f elbow %.0f..%.0f thigh %.0f..%.0f" % ((e - s) * dt, travel / leg, min(arm), max(arm), min(elbow), max(elbow), min(thigh), max(thigh)), "steps", steps)
