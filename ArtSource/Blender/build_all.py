"""Builds models without opening Blender's window: one .blend and one .fbx per object.

    blender --background --python ArtSource/Blender/build_all.py -- guard worker can fridge
    blender --background --python ArtSource/Blender/build_all.py            (everything)

Add --pictures to only refresh the preview pictures. Every model has one next to its .blend file.
Blender files go to ArtSource/Blender/Characters and ArtSource/Blender/Props, models to Assets/Models.
"""
import bpy, math, os, sys, traceback
from mathutils import Matrix, Vector

HERE = os.path.dirname(os.path.abspath(__file__))


def say(*words):
    line = " ".join(str(w) for w in words)
    print(line)
    if os.environ.get("BUILD_LOG"):      # the Microsoft Store launcher shows no output
        with open(os.environ["BUILD_LOG"], "a", encoding="utf-8") as f:
            f.write(line + "\n")


def load(name):
    path = os.path.join(HERE, name + ".py")
    g = {"__file__": path, "__name__": name}
    exec(compile(open(path, encoding="utf-8").read(), path, "exec"), g)
    return g


def fresh(scene_name):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.context.preferences.filepaths.save_version = 0
    bpy.context.scene.name = scene_name


def save(folder, name):
    os.makedirs(os.path.join(HERE, folder), exist_ok=True)
    path = os.path.join(HERE, folder, name + ".blend")
    for sc in list(bpy.data.scenes):
        if sc is not bpy.context.scene and not sc.objects:
            bpy.data.scenes.remove(sc)
    bpy.data.orphans_purge(do_recursive=True)
    bpy.ops.wm.save_as_mainfile(filepath=path, relative_remap=True)


def picture(folder, name, obs, turn=-32, tilt=16):
    """Saves a 640 px preview next to the .blend file. Runs after saving, so the camera is not in the file."""
    sc = bpy.context.scene
    bpy.context.view_layer.update()
    deps, points = bpy.context.evaluated_depsgraph_get(), []
    for ob in bpy.context.scene.objects:
        ob.hide_render = ob not in obs
    for ob in obs:
        points += [ob.matrix_world @ v.co for v in ob.evaluated_get(deps).data.vertices]
    view = Matrix.Rotation(math.radians(turn), 3, "Z") @ Matrix.Rotation(math.radians(90 - tilt), 3, "X")
    seen = [view.transposed() @ p for p in points]
    lo, hi = [min(p[k] for p in seen) for k in range(3)], [max(p[k] for p in seen) for k in range(3)]
    data = bpy.data.cameras.new("Preview")
    cam = bpy.data.objects.new("Preview", data)
    sc.collection.objects.link(cam)
    data.type, data.ortho_scale = "ORTHO", max(hi[0] - lo[0], hi[1] - lo[1]) * 1.12
    away = (hi[2] - lo[2]) + 5
    data.clip_end = away * 3
    cam.matrix_world = Matrix.Translation(view @ Vector(((lo[0] + hi[0]) / 2, (lo[1] + hi[1]) / 2, hi[2] + away * .5))) @ view.to_4x4()
    sc.camera, sc.render.engine = cam, "BLENDER_WORKBENCH"
    shade = sc.display.shading
    shade.light, shade.color_type, shade.show_cavity, shade.show_shadows = "STUDIO", "TEXTURE", True, True
    sc.view_settings.view_transform = "Standard"
    sc.render.film_transparent = False
    sc.world = sc.world or bpy.data.worlds.new("Preview")
    sc.world.color = (.62, .57, .48)
    shade.background_type = "WORLD"
    sc.render.resolution_x = sc.render.resolution_y = 640
    sc.render.dither_intensity, sc.render.image_settings.color_mode, sc.render.image_settings.compression = 0, "RGB", 100
    sc.render.filepath = os.path.join(HERE, folder, name + ".png")
    bpy.ops.render.render(write_still=True)


pictures_only = "--pictures" in sys.argv
wanted = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
wanted = [w for w in wanted if w != "--pictures"]
people, things = load("characters"), load("props")
for name in wanted or list(people["CHARACTERS"]) + list(things["PROPS"]):
    try:
        if name in people["CHARACTERS"]:
            fresh(people["SCENE"])
            people["build"](name)
            report = "picture"
            if not pictures_only:
                report = people["export"](name, os.path.join(people["ROOT"], "Assets", "Models", "Characters"))
                save("Characters", name)
            people["pose"](bpy.data.objects[name + "_Rig"], True)
            picture("Characters", name, [bpy.data.objects[name]], tilt=6)
        else:
            fresh(people["SCENE"])
            if pictures_only:
                picture("Props", name, [things["make"](name, False, things["TURN"].get(name, 0))])
                say("BUILT", name, "picture")
                continue
            report = things["export"](name, keep=True)
            made = [ob for ob in bpy.context.scene.objects if ob.type == "MESH"]
            for ob in made[1:]:
                ob.hide_set(True)      # the lighter copy sits in the same place
            save("Props", name)
            picture("Props", name, made[:1])
        say("BUILT", name, report)
    except Exception:
        say("FAILED", name, traceback.format_exc()[-900:])
say("DONE")
