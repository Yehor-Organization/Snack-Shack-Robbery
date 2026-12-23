using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

/// <summary>
/// Makes every animation the people use, on our own characters. Walking and running are recordings of real people
/// (CMU motion capture, see ArtSource/Mocap), fitted to our proportions. The rest is posed by hand.
/// Angles are in degrees in the body's own directions: X is right, Y up, Z forward.
/// </summary>
public static class PeopleAnimations
{
    private const string Folder = "Assets/Animations/";
    private const string ControllerPath = Folder + "People.controller";
    private static float walkSpeed, runSpeed;

    [MenuItem("Snack Shack/Rebuild Animations")]
    public static void Run()
    {
        var clips = new Dictionary<string, AnimationClip>();
        using (var body = new Body())
        {
            clips["Idle"] = body.Record("Idle", 5f, true, Idle);
            Recording walk = Recording.Load("Walk"), run = Recording.Load("Run");
            clips["Walk"] = body.Record("Walk", walk.period, true, (b, p) => Recorded(b, p, walk, 0.07f, 0f, 20f, 1.25f, -13f, -9f));
            walkSpeed = body.StepSpeed(walk.period, 0.10f, 0.35f);
            clips["Run"] = body.Record("Run", run.period, true, (b, p) => Recorded(b, p, run, 0.10f, 0.05f, 8f, 1.08f, -6f, 22f));
            runSpeed = run.strideInLegs * body.LegLength / run.period;
            Debug.Log($"Walk clip {walkSpeed:F2} m/s, run clip {runSpeed:F2} m/s");
            clips["Reach"] = body.Record("Reach", 1.2f, false, Reach);
            clips["Stocking"] = body.Record("Stocking", 2.8f, true, Stocking);
            clips["Reporting"] = body.Record("Reporting", 1.6f, true, Reporting);
            clips["Searching"] = body.Record("Searching", 4f, true, Searching);
            clips["Grab"] = body.Record("Grab", 0.95f, false, Grab);
            clips["TurnLeft"] = body.Record("TurnLeft", 0.9f, true, (b, p) => StepRound(b, p, -1));
            clips["TurnRight"] = body.Record("TurnRight", 0.9f, true, (b, p) => StepRound(b, p, 1));
            clips["Talking"] = body.Record("Talking", 4.6f, true, Talking);
            clips["Scared"] = body.Record("Scared", 1.4f, true, Scared);
            clips["Point"] = body.Record("Point", 1.7f, false, PointAt);
            clips["Shrug"] = body.Record("Shrug", 1.5f, false, Shrug);
            clips["SitEat"] = body.Record("SitEat", 6f, true, SitEat);
        }
        BuildController(clips);
        AssetDatabase.DeleteAsset(Folder + "Thief.controller");
        AnimatorController.CreateAnimatorControllerAtPathWithClip(Folder + "Thief.controller", clips["SitEat"]);
        AssetDatabase.SaveAssets();
    }

    // ---------------------------------------------------------------- walking and running
    [Serializable] private class Recording
    {
        [Serializable] public class Track { public string name; public float[] values; }
        public string source;
        public float period, strideInLegs;
        public Track[] bones;

        public static Recording Load(string name) => JsonUtility.FromJson<Recording>(System.IO.File.ReadAllText("ArtSource/Mocap/" + name + ".json"));

        public float[] At(string bone, float p)
        {
            Track track = bones.First(b => b.name == bone);
            int size = bone == "HipSide" ? 1 : LimbNames.Any(bone.EndsWith) ? 3 : 4, count = track.values.Length / size;
            float at = Mathf.Repeat(p, 1f) * count;
            int a = Mathf.FloorToInt(at) % count, b2 = (a + 1) % count;
            float f = at - Mathf.Floor(at), sign = 1f;
            if (size == 4)
            {
                float dot = 0f;
                for (int k = 0; k < 4; k++) dot += track.values[a * 4 + k] * track.values[b2 * 4 + k];
                if (dot < 0f) sign = -1f;
            }
            var v = new float[size];
            for (int k = 0; k < size; k++) v[k] = Mathf.Lerp(track.values[a * size + k], sign * track.values[b2 * size + k], f);
            return v;
        }

        public Vector3 Way(string bone, float p) { float[] v = At(bone, p); return new Vector3(v[0], v[1], v[2]).normalized; }
        public Quaternion Turn(string bone, float p) { float[] v = At(bone, p); return new Quaternion(v[0], v[1], v[2], v[3]).normalized; }
    }

    private static readonly string[] LimbNames = { "UpperArm", "LowerArm", "UpperLeg", "LowerLeg", "Foot" };

    /// <summary>Puts one moment of a recorded person on our body. armsOut keeps thick arms clear of the chest.</summary>
    /// The recorded skeletons stand with slightly bent knees and elbows, so that is taken off again:
    /// kneeOff degrees less knee bend (then scaled, to keep the foot clear in the swing), arms moved armShift forward, elbows bent elbowMore.
    private static void Recorded(Body b, float p, Recording r, float armsOut, float flight, float kneeOff, float kneeScale, float armShift, float elbowMore)
    {
        foreach (string n in new[] { "Hips", "Spine", "Chest", "Neck", "Head" }) b.Whole(n, r.Turn(n, p));
        b.HipOffset = new Vector3(r.At("HipSide", p)[0] * 0.8f, 0f, 0f);
        b.Pose();
        foreach (int side in new[] { -1, 1 })
        {
            string n = side < 0 ? "Left" : "Right";
            Vector3 upper = r.Way(n + "UpperArm", p) + Vector3.right * side * armsOut, lower = r.Way(n + "LowerArm", p) + Vector3.right * side * armsOut * 0.6f;
            b.Point(n + "UpperArm", Forward(upper, armShift));
            b.Point(n + "LowerArm", Forward(lower, armShift + elbowMore));
            b.Follow(n + "Hand", n + "LowerArm");
            Vector3 thigh = r.Way(n + "UpperLeg", p), shin = r.Way(n + "LowerLeg", p);
            float knee = Ahead(thigh) - Ahead(shin), straighter = knee - Mathf.Max(3f, (knee - kneeOff) * kneeScale);
            b.Point(n + "UpperLeg", Forward(thigh, -straighter * 0.5f));
            b.Point(n + "LowerLeg", Forward(shin, straighter * 0.5f));
            float flat = Pitch(r.Way(n + "Foot", side < 0 ? 0.20f : 0.70f)), pitch = Pitch(r.Way(n + "Foot", p)) - flat;
            b.FootPitch(n, pitch);
        }
        // Stand on the lower foot; a run leaves the ground for a moment after each push-off.
        float air = flight * Mathf.Pow(Mathf.Max(0f, Mathf.Cos(4f * Mathf.PI * (p - 0.94f))), 2f);
        b.Ground(air);
    }

    /// <summary>How far a hanging limb points forward, in degrees.</summary>
    private static float Ahead(Vector3 way) => Mathf.Atan2(way.z, -way.y) * Mathf.Rad2Deg;
    private static Vector3 Forward(Vector3 way, float degrees) => Quaternion.AngleAxis(-degrees, Vector3.right) * way;

    private static float Pitch(Vector3 way) => Mathf.Atan2(way.y, way.z) * Mathf.Rad2Deg;

    // ---------------------------------------------------------------- everything else
    /// <summary>forward: raises the arm to the front. side is -1 for left, 1 for right.</summary>
    private static void Arm(Body b, int side, float forward, float outward, float elbow, float inward, float wrist, float twist = 0f)
    {
        string name = side < 0 ? "Left" : "Right";
        b.Set(name + "UpperArm", Quaternion.AngleAxis(side * outward, Vector3.forward) * Quaternion.AngleAxis(-forward, Vector3.right) * Quaternion.AngleAxis(-side * twist, Vector3.up));
        b.Set(name + "LowerArm", Quaternion.AngleAxis(-side * inward, Vector3.up) * Quaternion.AngleAxis(-elbow, Vector3.right));
        b.Set(name + "Hand", Quaternion.AngleAxis(-wrist, Vector3.right));
    }

    private static void Stand(Body b, float dip = 0.003f, float shift = 0f)
    {
        b.HipOffset = new Vector3(shift, b.TallHip - dip, 0f);
        b.Pose();
        b.Leg("Left", new Vector2(0.02f, b.AnkleHeight), 0f, true, -0.03f);
        b.Leg("Right", new Vector2(-0.02f, b.AnkleHeight), 0f, true, 0.03f);
    }

    private static float Wave(float p, float times = 1f, float late = 0f) => Mathf.Sin(2f * Mathf.PI * (p * times - late));

    private static void Idle(Body b, float p)
    {
        float breath = Wave(p, 2f), shift = Wave(p), look = Wave(p, 1f, 0.15f);
        b.Turn("Hips", 0f, 1f * shift, 1.5f * shift);
        b.Turn("Spine", 1f + 0.4f * breath, 0f, -1f * shift);
        b.Turn("Chest", 0.8f - 1.1f * breath, -1f * shift, -0.5f * shift);
        b.Turn("Neck", 0f, 3f * look, 0f);
        b.Turn("Head", 1f + 0.5f * breath, 5f * look, 1f * shift);
        Arm(b, -1, 1f + 1f * breath, 7f, 13f + 1f * breath, 8f, 5f);
        Arm(b, 1, 2f - 1f * breath, 7f, 15f - 1f * breath, 8f, 5f);
        Stand(b, 0.003f, 0.014f * shift);
    }

    /// <summary>Takes something off a shelf at chest height, half a metre ahead, and brings it in. The hand is there at 0.5 s.</summary>
    private static void Reach(Body b, float p)
    {
        float t = p * 1.2f;
        float forward = Keys(t, 0f, 2f, 0.22f, 28f, 0.48f, 76f, 0.60f, 74f, 0.86f, 26f, 1.2f, 2f);
        float elbow = Keys(t, 0f, 15f, 0.22f, 78f, 0.48f, 14f, 0.60f, 20f, 0.86f, 88f, 1.2f, 15f);
        float lean = Keys(t, 0f, 0f, 0.22f, 1f, 0.50f, 7f, 0.86f, 2f, 1.2f, 0f);
        b.Turn("Spine", lean, -lean * 0.8f, 0f);
        b.Turn("Chest", lean * 0.5f, -lean * 1.2f, 0f);
        b.Turn("Neck", 2f, lean, 0f);
        b.Turn("Head", Keys(t, 0f, 0f, 0.3f, 4f, 0.6f, 4f, 0.86f, 16f, 1.2f, 0f), lean, 0f);
        Arm(b, 1, forward, 6f, elbow, 10f, Keys(t, 0f, 5f, 0.40f, -14f, 0.55f, 12f, 0.9f, 8f, 1.2f, 5f));
        Arm(b, -1, 1f - lean, 8f, 16f + lean, 8f, 5f);
        Stand(b);
    }

    /// <summary>Holds stock in the left arm, and sets it on the shelf with the right hand.</summary>
    private static void Stocking(Body b, float p)
    {
        float place = Keys(p, 0f, 0f, 0.16f, 0.15f, 0.40f, 1f, 0.52f, 1f, 0.74f, 0.1f, 1f, 0f);
        float down = Keys(p, 0f, 1f, 0.20f, 0.6f, 0.38f, 0f, 0.6f, 0f, 0.85f, 1f, 1f, 1f);
        b.Turn("Spine", 5f + 4f * place, 6f - 14f * place, 0f);
        b.Turn("Chest", 3f, 5f - 11f * place, 0f);
        b.Turn("Neck", 4f + 6f * down, 0f, 0f);
        b.Turn("Head", 2f + 14f * down, -6f * down + 6f * place, 0f);
        Arm(b, -1, 26f + 3f * place, 9f, 84f, 32f, 0f);
        Arm(b, 1, Mathf.Lerp(24f, 82f, place), 8f, Mathf.Lerp(92f, 16f, place), Mathf.Lerp(42f, 6f, place), Mathf.Lerp(6f, -10f, place));
        Stand(b, 0.006f);
    }

    /// <summary>Points at the thief and calls out, other fist on the hip.</summary>
    private static void Reporting(Body b, float p)
    {
        float jab = Mathf.Pow(Mathf.Max(0f, Wave(p, 2f)), 1.5f);
        b.Turn("Spine", 3f + 3f * jab, -8f, 0f);
        b.Turn("Chest", 2f, -8f - 3f * jab, 0f);
        b.Turn("Neck", -2f, 8f, 0f);
        b.Turn("Head", -3f - 5f * jab, 9f + 2f * Wave(p), 2f * Wave(p));
        Arm(b, 1, 72f + 12f * jab, 5f, 34f - 24f * jab, 6f, -4f);
        Arm(b, -1, -22f, 42f, 98f, 62f, -20f);
        Stand(b);
    }

    /// <summary>Looks left and right, right hand on the belt gear.</summary>
    private static void Searching(Body b, float p)
    {
        float look = Keys(p, 0f, 0f, 0.14f, -1f, 0.38f, -0.9f, 0.60f, 1f, 0.86f, 0.9f, 1f, 0f);
        b.Turn("Spine", 5f, 8f * look, 0f);
        b.Turn("Chest", 3f, 10f * look, 0f);
        b.Turn("Neck", -1f, 16f * look, 0f);
        b.Turn("Head", -3f, 30f * look, 3f * look);
        Arm(b, 1, -14f, 28f, 72f, 34f, 0f);
        Arm(b, -1, 8f, 14f, 36f, 14f, 6f);
        Stand(b, 0.005f);
    }

    /// <summary>Lunges with both hands and holds on.</summary>
    private static void Grab(Body b, float p)
    {
        float t = p * 0.95f;
        float back = Keys(t, 0f, 0f, 0.14f, 1f, 0.32f, 0f, 0.95f, 0f);
        float hold = Keys(t, 0f, 0f, 0.14f, 0.1f, 0.32f, 1f, 0.44f, 0.90f, 0.66f, 0.96f, 0.95f, 0.85f);
        b.Turn("Spine", -5f * back + 10f * hold, 0f, 0f);
        b.Turn("Chest", -4f * back + 8f * hold, 0f, 0f);
        b.Turn("Neck", -4f * hold, 0f, 0f);
        b.Turn("Head", -8f * hold, 0f, 3f * hold);
        foreach (int side in new[] { -1, 1 })
            Arm(b, side, -14f * back + 74f * hold, 8f + 12f * back + 3f * hold, 15f + 60f * back + 24f * hold, 8f + 14f * hold, 5f - 26f * hold);
        Stand(b, 0.012f + 0.03f * hold);
    }

    /// <summary>Small steps on the spot, for turning round.</summary>
    private static void StepRound(Body b, float p, int way)
    {
        float sway = Wave(p, 1f, 0.02f);
        b.Turn("Hips", 0f, way * 5f, 1.5f * sway);
        b.Turn("Spine", 2f, way * 3f, -1.5f * sway);
        b.Turn("Chest", 1f, way * 5f, 0f);
        b.Turn("Neck", 0f, way * 7f, 0f);
        b.Turn("Head", 1f, way * 10f, 0f);
        Arm(b, -1, 3f - 5f * sway, 9f, 18f, 8f, 5f);
        Arm(b, 1, 3f + 5f * sway, 9f, 18f, 8f, 5f);
        b.HipOffset = new Vector3(0.018f * sway, b.TallHip - 0.012f - 0.006f * Wave(p, 2f), 0f);
        b.Pose();
        foreach (int side in new[] { -1, 1 })
        {
            float lift = Mathf.Max(0f, Wave(p, 1f, side < 0 ? 0f : 0.5f)), swing = Mathf.Cos(2f * Mathf.PI * (p - (side < 0 ? 0f : 0.5f)));
            b.Leg(side < 0 ? "Left" : "Right", new Vector2(0.01f - 0.045f * side * way * swing, b.AnkleHeight + 0.055f * lift), -14f * lift, false, side * 0.018f);
        }
    }

    /// <summary>Easy, uneven hand movements, with rests in between.</summary>
    private static void Talking(Body b, float p)
    {
        float t = p * 4.6f;
        float r = Keys(t, 0f, 0f, 0.35f, 1f, 0.75f, 0.75f, 1.05f, 1f, 1.5f, 0.35f, 2.2f, 0f, 3.1f, 0.2f, 3.5f, 0.8f, 3.9f, 0.6f, 4.6f, 0f);
        float l = Keys(t, 0f, 0f, 1.5f, 0f, 1.9f, 0.9f, 2.3f, 0.7f, 2.6f, 0.95f, 3.1f, 0.3f, 3.7f, 0f, 4.6f, 0f);
        float open = Keys(t, 0f, 0f, 0.5f, 0.4f, 1f, 1f, 1.6f, 0.2f, 2.2f, 0.9f, 2.7f, 0.3f, 3.6f, 1f, 4.6f, 0f);
        b.Turn("Spine", 2f + 1.5f * r, 3f * (l - r), 0f);
        b.Turn("Chest", 1f, 4f * (l - r), 1f * (r - l));
        b.Turn("Neck", 1f, 0f, 0f);
        b.Turn("Head", 1f + 3f * Mathf.Sin(t * 5.2f) * Mathf.Max(r, l), 4f * Mathf.Sin(t * 1.9f), 3f * (r - l));
        Arm(b, 1, 2f + 22f * r, 7f + 5f * r, 15f + 72f * r, 8f + 16f * r - 24f * open * r, 5f + 12f * open * r, -16f * open * r);
        Arm(b, -1, 2f + 19f * l, 7f + 5f * l, 15f + 66f * l, 8f + 16f * l - 24f * open * l, 5f + 12f * open * l, -16f * open * l);
        Stand(b, 0.002f, 0.010f * Wave(p));
    }

    /// <summary>Ducks with both hands up by the face, trembling.</summary>
    private static void Scared(Body b, float p)
    {
        float shake = Wave(p, 9f), rock = Wave(p);
        b.Turn("Spine", 13f + rock, 0.6f * shake, 0f);
        b.Turn("Chest", 9f, 0f, 0.8f * shake);
        b.Turn("Neck", 2f, 0f, 0f);
        b.Turn("Head", -8f, 5f * rock, 1.2f * shake);
        foreach (int side in new[] { -1, 1 }) Arm(b, side, 52f + 1.5f * shake * side, 9f, 122f + 2f * rock, 24f, -16f);
        Stand(b, 0.085f);
    }

    private static void PointAt(Body b, float p)
    {
        float t = p * 1.7f, up = Keys(t, 0f, 0f, 0.30f, 1f, 0.55f, 0.93f, 0.75f, 1f, 1.15f, 0.95f, 1.7f, 0f), jab = Keys(t, 0f, 0f, 0.45f, 0f, 0.62f, 1f, 0.8f, 0f, 1.7f, 0f);
        b.Turn("Spine", 3f * up, -7f * up, 0f);
        b.Turn("Chest", 1f, -9f * up, 0f);
        b.Turn("Neck", 0f, 7f * up, 0f);
        b.Turn("Head", 2f * jab, 8f * up, 0f);
        Arm(b, 1, 2f + 78f * up, 7f, 15f + 45f * Mathf.Sin(up * Mathf.PI) - 7f * up + 14f * jab, 8f * (1f - up), 5f - 6f * up);
        Arm(b, -1, 2f - 6f * up, 8f, 15f + 8f * up, 8f, 5f);
        Stand(b, 0.003f);
    }

    private static void Shrug(Body b, float p)
    {
        float up = Keys(p * 1.5f, 0f, 0f, 0.35f, 1f, 0.85f, 0.92f, 1.5f, 0f);
        b.Turn("Spine", -1f * up, 0f, 0f);
        b.Turn("Head", 2f * up, 0f, 9f * up);
        foreach (int side in new[] { -1, 1 })
        {
            b.Set(side < 0 ? "LeftShoulder" : "RightShoulder", Quaternion.AngleAxis(side * 11f * up, Vector3.forward));
            Arm(b, side, 2f + 16f * up, 7f + 14f * up, 15f + 74f * up, 8f - 36f * up, 5f + 16f * up, -26f * up);
        }
        Stand(b, 0.003f);
    }

    /// <summary>Sits back on the sofa, bag of crisps in the left hand, and eats one now and then.</summary>
    private static void SitEat(Body b, float p)
    {
        float t = p * 6f, breath = Wave(p, 2f);
        float eat = Keys(t, 0f, 0f, 0.6f, 0f, 1.25f, 1f, 1.7f, 1f, 2.4f, 0f, 3.4f, 0f, 4.0f, 1f, 4.4f, 1f, 5.1f, 0f, 6f, 0f);
        float dig = Keys(t, 0f, 1f, 0.35f, 0.5f, 0.6f, 1f, 1.0f, 0f, 2.3f, 0f, 2.8f, 1f, 3.1f, 0.5f, 3.4f, 1f, 3.8f, 0f, 5f, 0f, 5.6f, 1f, 6f, 1f);
        float chew = Mathf.Sin(t * 11f) * Keys(t, 0f, 0.3f, 1.5f, 0f, 1.9f, 1f, 3.2f, 0.5f, 4f, 0f, 4.6f, 1f, 6f, 0.3f);
        b.Turn("Hips", -16f, 0f, 0f);
        b.Turn("Spine", 3f + 4f * dig - breath * 0.5f, 2f * dig, 0f);
        b.Turn("Chest", 5f, 3f * dig, 0f);
        b.Turn("Neck", 5f, 0f, 0f);
        b.Turn("Head", 3f + 7f * dig + 1.3f * chew - 3f * eat, 5f * Wave(p, 1f, 0.1f), 2f * Wave(p));
        Arm(b, -1, 24f, 6f, 76f, 34f, 0f);
        Arm(b, 1, Mathf.Lerp(26f + 3f * dig, 52f, eat), 7f + 6f * eat, Mathf.Lerp(80f, 131f, eat), Mathf.Lerp(44f, 30f, eat), -8f * eat);
        b.HipOffset = new Vector3(0f, 0.56f - b.StandingHip, 0f);
        b.Pose();
        b.Leg("Left", new Vector2(0.50f, b.AnkleHeight), 0f, true, -0.07f);
        b.Leg("Right", new Vector2(0.60f, b.AnkleHeight), 6f, true, 0.06f);
    }

    private static float Keys(float t, params float[] pairs)
    {
        var curve = new AnimationCurve();
        for (int i = 0; i < pairs.Length; i += 2) curve.AddKey(new Keyframe(pairs[i], pairs[i + 1]));
        for (int i = 0; i < curve.length; i++)
        {
            AnimationUtility.SetKeyLeftTangentMode(curve, i, AnimationUtility.TangentMode.ClampedAuto);
            AnimationUtility.SetKeyRightTangentMode(curve, i, AnimationUtility.TangentMode.ClampedAuto);
        }
        return curve.Evaluate(t);
    }

    // ---------------------------------------------------------------- the posable body
    private class Body : IDisposable
    {
        private static readonly string[] Order =
        {
            "Hips", "Spine", "Chest", "Neck", "Head", "LeftShoulder", "LeftUpperArm", "LeftLowerArm", "LeftHand", "RightShoulder", "RightUpperArm", "RightLowerArm", "RightHand",
            "LeftUpperLeg", "LeftLowerLeg", "LeftFoot", "LeftToes", "RightUpperLeg", "RightLowerLeg", "RightFoot", "RightToes"
        };

        public Vector3 HipOffset;
        public readonly float StandingHip, AnkleHeight;
        /// <summary>How far to lift the hips so the knees are straight, but not locked.</summary>
        public float TallHip => LegLength * 0.9985f + AnkleHeight - StandingHip;

        private readonly GameObject model;
        private readonly HumanPoseHandler handler;
        private readonly Dictionary<string, Transform> bones;
        private readonly Dictionary<string, Quaternion> standing = new Dictionary<string, Quaternion>();
        private readonly Dictionary<string, Quaternion> turns = new Dictionary<string, Quaternion>();
        private readonly Dictionary<string, Quaternion> total = new Dictionary<string, Quaternion>();
        private readonly Vector3 hip;
        private readonly float sole;

        public Body()
        {
            model = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/Characters/guard.fbx"));
            model.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            bones = model.GetComponentsInChildren<Transform>().Where(t => Order.Contains(t.name)).ToDictionary(t => t.name);
            handler = new HumanPoseHandler(model.GetComponent<Animator>().avatar, model.transform);

            foreach (int side in new[] { -1, 1 })
            {
                string n = side < 0 ? "Left" : "Right";
                Straighten(n + "UpperArm", n + "LowerArm", Vector3.down);
                Straighten(n + "LowerArm", n + "Hand", Vector3.down);
            }
            foreach (string n in Order) standing[n] = bones[n].rotation;
            hip = bones["Hips"].position;
            StandingHip = bones["LeftUpperLeg"].position.y;
            AnkleHeight = bones["LeftFoot"].position.y;
            sole = bones["LeftToes"].position.y;
        }

        private void Straighten(string bone, string next, Vector3 direction)
        {
            bones[bone].rotation = Quaternion.FromToRotation(bones[next].position - bones[bone].position, direction) * bones[bone].rotation;
        }

        public void Turn(string bone, float x, float y, float z) => turns[bone] = Quaternion.Euler(x, y, z);
        public void Set(string bone, Quaternion turn) => turns[bone] = turn;

        public void Pose()
        {
            bones["Hips"].position = hip + HipOffset;
            foreach (string n in Order)
            {
                Transform parent = bones[n].parent;
                Quaternion above = total.ContainsKey(parent.name) && n != "Hips" ? total[parent.name] : Quaternion.identity;
                Quaternion own;
                total[n] = turns.TryGetValue(n, out own) ? above * own : above;
                bones[n].rotation = total[n] * standing[n];
            }
        }

        /// <summary>Bends hip and knee so the ankle lands on (forward, height), with the foot pitched toes-up.</summary>
        public void Leg(string side, Vector2 ankle, float pitch, bool grounded, float apart = 0f)
        {
            Transform thigh = bones[side + "UpperLeg"], shin = bones[side + "LowerLeg"], foot = bones[side + "Foot"], toes = bones[side + "Toes"];
            float s = side == "Left" ? -1f : 1f;
            float upper = Vector3.Distance(thigh.position, shin.position), lower = Vector3.Distance(shin.position, foot.position);
            var target = new Vector3(s * 0.085f + apart, ankle.y, ankle.x);
            Vector3 line = target - thigh.position;
            float reach = Mathf.Min(line.magnitude, (upper + lower) * 0.9992f);
            float bend = Mathf.Acos(Mathf.Clamp((upper * upper + reach * reach - lower * lower) / (2f * upper * reach), -1f, 1f)) * Mathf.Rad2Deg;
            Vector3 right = Vector3.right;
            Vector3 thighLine = Quaternion.AngleAxis(-bend, right) * line.normalized;
            thigh.rotation = Aim(thighLine) * Quaternion.Inverse(Aim(Vector3.down)) * standing[side + "UpperLeg"];
            Vector3 shinLine = thigh.position + line.normalized * reach - shin.position;
            shin.rotation = Aim(shinLine) * Quaternion.Inverse(Aim(Vector3.down)) * standing[side + "LowerLeg"];
            foot.rotation = Quaternion.AngleAxis(-pitch, right) * standing[side + "Foot"];
            // Toes stay flat while the heel lifts, then relax.
            float toePitch = pitch < 0f ? pitch * (grounded ? 0.25f : 0.75f) : pitch;
            toes.rotation = Quaternion.AngleAxis(-toePitch, right) * standing[side + "Toes"];
        }

        private static Quaternion Aim(Vector3 down) => Quaternion.LookRotation(Vector3.Cross(Vector3.right, -down.normalized), -down.normalized);

        public AnimationClip Record(string name, float length, bool loop, Action<Body, float> pose)
        {
            int frames = Mathf.Max(8, Mathf.RoundToInt(length * 30f));
            var muscles = new AnimationCurve[HumanTrait.MuscleCount].Select(_ => new AnimationCurve()).ToArray();
            var root = new AnimationCurve[7].Select(_ => new AnimationCurve()).ToArray();
            var human = new HumanPose();
            footTrack = new AnimationCurve();
            Quaternion last = Quaternion.identity;
            for (int i = 0; i <= frames; i++)
            {
                float p = i / (float)frames;
                turns.Clear();
                whole.Clear();
                HipOffset = Vector3.zero;
                pose(this, loop && i == frames ? 0f : p);
                footTrack.AddKey(p, bones["LeftFoot"].position.z);
                handler.GetHumanPose(ref human);
                float t = p * length;
                for (int m = 0; m < muscles.Length; m++) muscles[m].AddKey(t, human.muscles[m]);
                Quaternion q = human.bodyRotation;
                if (Quaternion.Dot(q, last) < 0f) q = new Quaternion(-q.x, -q.y, -q.z, -q.w);
                last = q;
                float[] v = { human.bodyPosition.x, human.bodyPosition.y, human.bodyPosition.z, q.x, q.y, q.z, q.w };
                for (int k = 0; k < 7; k++) root[k].AddKey(t, v[k]);
            }

            string path = Folder + name + ".anim";
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (clip == null)
            {
                clip = new AnimationClip();
                AssetDatabase.CreateAsset(clip, path);
            }
            clip.ClearCurves();
            clip.frameRate = 30f;
            string[] rootNames = { "RootT.x", "RootT.y", "RootT.z", "RootQ.x", "RootQ.y", "RootQ.z", "RootQ.w" };
            for (int m = 0; m < muscles.Length; m++)
                if (!HumanTrait.MuscleName[m].Contains("Thumb") && !HumanTrait.MuscleName[m].Contains("Index") && !HumanTrait.MuscleName[m].Contains("Middle")
                    && !HumanTrait.MuscleName[m].Contains("Ring") && !HumanTrait.MuscleName[m].Contains("Little") && !HumanTrait.MuscleName[m].Contains("Eye") && !HumanTrait.MuscleName[m].Contains("Jaw"))
                    Write(clip, HumanTrait.MuscleName[m], muscles[m], loop);
            for (int k = 0; k < 7; k++) Write(clip, rootNames[k], root[k], loop);

            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            settings.loopBlendOrientation = settings.loopBlendPositionXZ = settings.loopBlendPositionY = true;
            settings.keepOriginalOrientation = settings.keepOriginalPositionXZ = settings.keepOriginalPositionY = true;
            settings.stopTime = length;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            EditorUtility.SetDirty(clip);
            return clip;
        }

        private static void Write(AnimationClip clip, string property, AnimationCurve curve, bool loop)
        {
            for (int i = 0; i < curve.length; i++) curve.SmoothTangents(i, 0f);
            if (loop)
            {
                // Same slope at both ends, so the loop has no hitch.
                Keyframe a = curve[0], z = curve[curve.length - 1];
                float slope = (a.outTangent + z.inTangent) * 0.5f;
                a.inTangent = a.outTangent = z.inTangent = z.outTangent = slope;
                curve.MoveKey(0, a);
                curve.MoveKey(curve.length - 1, z);
            }
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Animator), property), curve);
        }

        // For recordings: directions and turns in the body's own axes, set after Pose().
        public float LegLength => Vector3.Distance(bones["LeftUpperLeg"].position, bones["LeftLowerLeg"].position) + Vector3.Distance(bones["LeftLowerLeg"].position, bones["LeftFoot"].position);

        /// <summary>Turns a bone by an absolute amount, whatever its parents do.</summary>
        public void Whole(string bone, Quaternion turn)
        {
            string above = bones[bone].parent.name;
            Quaternion parent = whole.ContainsKey(above) ? whole[above] : Quaternion.identity;
            whole[bone] = turn;
            turns[bone] = Quaternion.Inverse(parent) * turn;
        }
        private readonly Dictionary<string, Quaternion> whole = new Dictionary<string, Quaternion>();

        public void Point(string bone, Vector3 way) => bones[bone].rotation = Aim(way) * Quaternion.Inverse(Aim(Vector3.down)) * standing[bone];
        public void Follow(string bone, string other) => bones[bone].rotation = bones[other].rotation * Quaternion.Inverse(standing[other]) * standing[bone];

        public void FootPitch(string side, float pitch)
        {
            bones[side + "Foot"].rotation = Quaternion.AngleAxis(-pitch, Vector3.right) * standing[side + "Foot"];
            bones[side + "Toes"].rotation = Quaternion.AngleAxis(-(pitch < 0f ? pitch * 0.45f : pitch), Vector3.right) * standing[side + "Toes"];
        }

        /// <summary>Moves the body so its lowest shoe touches the floor, plus some air.</summary>
        public void Ground(float air)
        {
            float low = float.MaxValue;
            foreach (string side in new[] { "Left", "Right" })
            {
                Transform foot = bones[side + "Foot"], toes = bones[side + "Toes"];
                Quaternion turn = foot.rotation * Quaternion.Inverse(standing[side + "Foot"]), toeTurn = toes.rotation * Quaternion.Inverse(standing[side + "Toes"]);
                low = Mathf.Min(low, (foot.position + turn * new Vector3(0f, -AnkleHeight, -0.075f)).y);
                low = Mathf.Min(low, (toes.position + toeTurn * new Vector3(0f, -sole, 0f)).y);
                low = Mathf.Min(low, (toes.position + toeTurn * new Vector3(0f, -sole, 0.075f)).y);
            }
            bones["Hips"].position += Vector3.up * (air - low);
        }

        /// <summary>How fast the standing foot moves back between two moments, which is how fast the body should move on.</summary>
        public float StepSpeed(float period, float from, float to) => (footTrack.Evaluate(from) - footTrack.Evaluate(to)) / ((to - from) * period);
        private AnimationCurve footTrack;

        public void Dispose()
        {
            handler.Dispose();
            UnityEngine.Object.DestroyImmediate(model);
        }
    }

    // ---------------------------------------------------------------- controller
    private static void BuildController(Dictionary<string, AnimationClip> clips)
    {
        AssetDatabase.DeleteAsset(ControllerPath);
        AnimatorController c = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        c.AddParameter("Speed", AnimatorControllerParameterType.Float);
        c.AddParameter("Turn", AnimatorControllerParameterType.Float);
        foreach (string n in new[] { "Grab", "Reach", "Point", "Shrug" }) c.AddParameter(n, AnimatorControllerParameterType.Trigger);
        foreach (string n in new[] { "Stocking", "Reporting", "Searching", "Talking", "Scared" }) c.AddParameter(n, AnimatorControllerParameterType.Bool);

        BlendTree tree;
        c.CreateBlendTreeInController("Move", out tree, 0);
        // Walking gets quicker before it turns into a jog, so there is hardly a half-walk, half-run in between.
        tree.blendType = BlendTreeType.FreeformCartesian2D;
        tree.blendParameter = "Turn";
        tree.blendParameterY = "Speed";
        void Add(string clip, float turn, float speed, float rate)
        {
            tree.AddChild(clips[clip], new Vector2(turn, speed));
            ChildMotion[] all = tree.children;
            all[all.Length - 1].timeScale = rate;
            tree.children = all;
        }
        Add("Idle", 0f, 0f, 1f);
        Add("TurnLeft", -1f, 0f, 1f);
        Add("TurnRight", 1f, 0f, 1f);
        Add("Walk", 0f, walkSpeed * 0.6f, 0.6f);
        Add("Walk", 0f, walkSpeed, 1f);
        Add("Walk", 0f, walkSpeed * 1.45f, 1.45f);
        Add("Run", 0f, runSpeed * 0.72f, 0.80f);
        Add("Run", 0f, runSpeed, 1f);

        c.AddLayer("Upper Body");
        AnimatorControllerLayer[] layers = c.layers;
        layers[0].iKPass = true;        // for turning the head to look at things
        layers[1].defaultWeight = 1f;
        layers[1].avatarMask = AssetDatabase.LoadAssetAtPath<AvatarMask>(Folder + "UpperBody.mask");
        c.layers = layers;
        AnimatorStateMachine machine = c.layers[1].stateMachine;
        AnimatorState nothing = machine.AddState("Nothing");
        machine.defaultState = nothing;
        foreach (string n in new[] { "Grab", "Reach", "Point", "Shrug" })
        {
            AnimatorState state = machine.AddState(n);
            state.motion = clips[n];
            AnimatorStateTransition go = machine.AddAnyStateTransition(state);
            go.AddCondition(AnimatorConditionMode.If, 0f, n);
            go.duration = 0.1f;
            go.canTransitionToSelf = false;
            AnimatorStateTransition done = state.AddTransition(nothing);
            done.hasExitTime = true;
            done.exitTime = 0.85f;
            done.duration = 0.2f;
        }
        foreach (string n in new[] { "Stocking", "Reporting", "Searching", "Talking", "Scared" })
        {
            AnimatorState state = machine.AddState(n);
            state.motion = clips[n];
            AnimatorStateTransition go = nothing.AddTransition(state);
            go.AddCondition(AnimatorConditionMode.If, 0f, n);
            go.duration = 0.25f;
            AnimatorStateTransition done = state.AddTransition(nothing);
            done.AddCondition(AnimatorConditionMode.IfNot, 0f, n);
            done.duration = 0.25f;
        }

        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs/GameObjects" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = PrefabUtility.LoadPrefabContents(path);
            var animator = prefab.GetComponent<Animator>();
            if (animator != null && prefab.GetComponent<NPC>() != null && prefab.name != "RobotKyle")
            {
                animator.runtimeAnimatorController = c;
                animator.applyRootMotion = false;
                PrefabUtility.SaveAsPrefabAsset(prefab, path);
            }
            PrefabUtility.UnloadPrefabContents(prefab);
        }
    }
}
