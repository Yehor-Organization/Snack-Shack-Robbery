using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Background sounds, generated so the game needs no audio files.</summary>
public static class Ambience
{
    private const int Rate = 22050;
    private static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();

    public static AudioClip Rain() => Get("Rain", 4f, true, (d, r) =>
    {
        float low = 0f, last = 0f;
        for (int i = 0; i < d.Length; i++)
        {
            float n = Noise(r);
            low += (n - low) * 0.35f;
            last += (low - last) * 0.9f;
            d[i] = last * 0.55f + (r.NextDouble() < 0.0018 ? Noise(r) * 0.8f : 0f);
        }
    });

    public static AudioClip Wind() => Get("Wind", 9f, true, (d, r) =>
    {
        float a = 0f, b = 0f;
        for (int i = 0; i < d.Length; i++)
        {
            float t = i / (float)d.Length, open = 0.012f + 0.02f * (0.5f + 0.5f * Mathf.Sin(t * 4f * Mathf.PI)) + 0.01f * Mathf.Sin(t * 10f * Mathf.PI);
            a += (Noise(r) - a) * open;
            b += (a - b) * open * 2f;
            d[i] = b * 7f;
        }
    });

    public static AudioClip Birds() => Get("Birds", 13f, true, (d, r) =>
    {
        for (int call = 0; call < 9; call++)
        {
            float start = (float)r.NextDouble() * 11.5f, pitch = 2300f + (float)r.NextDouble() * 2200f, bend = 400f + (float)r.NextDouble() * 900f, loud = 0.2f + 0.6f * (float)r.NextDouble();
            int notes = 2 + r.Next(5);
            for (int n = 0; n < notes; n++) Chirp(d, start + n * 0.13f, 0.08f, pitch + (n % 2) * 300f, bend * (n % 3 == 0 ? 1f : -1f), loud);
        }
    });

    public static AudioClip Crickets() => Get("Crickets", 6f, true, (d, r) =>
    {
        for (float t = 0f; t < 5.7f; t += 0.62f)
            for (int k = 0; k < 4; k++) Chirp(d, t + k * 0.045f, 0.032f, 4300f, 60f, 0.5f);
        for (float t = 0.2f; t < 5.6f; t += 0.83f)
            for (int k = 0; k < 3; k++) Chirp(d, t + k * 0.05f, 0.035f, 3750f, 40f, 0.25f);
    });

    public static AudioClip Thunder() => Get("Thunder", 4f, false, (d, r) =>
    {
        float a = 0f, b = 0f;
        for (int i = 0; i < d.Length; i++)
        {
            float t = i / (float)Rate, shape = Mathf.Min(1f, t * 14f) * Mathf.Exp(-t * 1.1f) * (0.65f + 0.35f * Mathf.Sin(t * 17f) * Mathf.Sin(t * 5f));
            a += (Noise(r) - a) * 0.045f;
            b += (a - b) * 0.12f;
            d[i] = Mathf.Clamp(b * 9f * shape, -1f, 1f);
        }
    });

    /// <summary>A lazy tune for the apartment radio.</summary>
    public static AudioClip Tune() => Get("Tune", 19.2f, true, (d, r) =>
    {
        int[][] chords = { new[] { 57, 60, 64, 67 }, new[] { 62, 65, 69, 72 }, new[] { 55, 59, 62, 65 }, new[] { 60, 64, 67, 71 } };
        int[] scale = { 72, 74, 76, 79, 81 };
        const float beat = 0.6f;
        for (int bar = 0; bar < 8; bar++)
        {
            float at = bar * 4 * beat;
            int[] chord = chords[bar % 4];
            for (int k = 0; k < 4; k++) { Pluck(d, at + k * 0.02f, 1.6f, chord[k], 0.13f); Pluck(d, at + 2.5f * beat + k * 0.02f, 0.9f, chord[k], 0.09f); }
            Pluck(d, at, 0.8f, chord[0] - 24, 0.34f); Pluck(d, at + 2f * beat, 0.6f, chord[0] - 24, 0.26f); Pluck(d, at + 3.5f * beat, 0.3f, chord[2] - 24, 0.22f);
            for (int q = 0; q < 8; q++)
            {
                float swing = q % 2 == 1 ? 0.07f : 0f;
                if (r.NextDouble() < 0.5) Pluck(d, at + q * beat * 0.5f + swing, 0.5f, scale[r.Next(scale.Length)], 0.12f);
                Hiss(d, r, at + q * beat * 0.5f + swing, 0.03f, 0.05f);
            }
            Thump(d, at); Thump(d, at + 2.5f * beat);
            Hiss(d, r, at + beat, 0.12f, 0.13f); Hiss(d, r, at + 3f * beat, 0.12f, 0.13f);
        }
    });

    public static AudioClip Step(bool soft) => Get(soft ? "Soft step" : "Step", 0.13f, false, (d, r) =>
    {
        float a = 0f;
        for (int i = 0; i < d.Length; i++)
        {
            float t = i / (float)d.Length;
            a += (Noise(r) - a) * (soft ? 0.09f : 0.20f);
            d[i] = a * Mathf.Min(1f, t * 25f) * Mathf.Pow(1f - t, 3f) * 1.7f;
        }
    });

    public static AudioClip Purr() => Get("Purr", 2.2f, false, (d, r) =>
    {
        float a = 0f;
        for (int i = 0; i < d.Length; i++)
        {
            float t = i / (float)Rate;
            a += (Noise(r) - a) * 0.06f;
            d[i] = a * 3f * Mathf.Pow(Mathf.Abs(Mathf.Sin(t * 25f * Mathf.PI)), 0.7f) * Mathf.Sin(Mathf.PI * i / d.Length);
        }
    });

    public static AudioClip Munch() => Get("Munch", 1.1f, false, (d, r) =>
    {
        for (int k = 0; k < 4; k++) Hiss(d, r, k * 0.26f, 0.13f, 0.5f);
    });

    // ------------------------------------------------------------ building blocks
    private static float Noise(System.Random r) => (float)r.NextDouble() * 2f - 1f;

    private static AudioClip Get(string name, float seconds, bool loops, Action<float[], System.Random> make)
    {
        if (clips.TryGetValue(name, out AudioClip clip) && clip != null) return clip;
        var data = new float[(int)(seconds * Rate)];
        make(data, new System.Random(name.GetHashCode()));
        if (loops)
        {
            // The end fades into the start, so the loop has no click.
            int fade = Mathf.Min(Rate / 4, data.Length / 4), length = data.Length - fade;
            for (int i = 0; i < fade; i++) data[i] = data[i] * (i / (float)fade) + data[length + i] * (1f - i / (float)fade);
            Array.Resize(ref data, length);
        }
        clip = AudioClip.Create(name, data.Length, 1, Rate, false);
        clip.SetData(data, 0);
        return clips[name] = clip;
    }

    private static void Chirp(float[] d, float start, float length, float pitch, float bend, float loud)
    {
        int from = (int)(start * Rate), n = (int)(length * Rate);
        double phase = 0;
        for (int i = 0; i < n && from + i < d.Length; i++)
        {
            float t = i / (float)n;
            phase += 2 * Math.PI * (pitch + bend * Mathf.Sin(t * Mathf.PI)) / Rate;
            d[from + i] += (float)Math.Sin(phase) * Mathf.Sin(t * Mathf.PI) * loud * 0.6f;
        }
    }

    private static void Pluck(float[] d, float start, float length, int note, float loud)
    {
        float pitch = 440f * Mathf.Pow(2f, (note - 69) / 12f);
        int from = (int)(start * Rate), n = (int)(length * Rate);
        for (int i = 0; i < n && from + i < d.Length; i++)
        {
            float t = i / (float)Rate, w = 2f * Mathf.PI * pitch * t;
            d[from + i] += (Mathf.Sin(w) + 0.3f * Mathf.Sin(2f * w) * Mathf.Exp(-t * 6f)) * Mathf.Min(1f, t * 120f) * Mathf.Exp(-t * 3.2f) * (1f - i / (float)n) * loud;
        }
    }

    private static void Thump(float[] d, float start)
    {
        int from = (int)(start * Rate);
        for (int i = 0; i < Rate / 5 && from + i < d.Length; i++)
        {
            float t = i / (float)Rate;
            d[from + i] += Mathf.Sin(2f * Mathf.PI * (48f * t + 3.2f * (1f - Mathf.Exp(-t * 32f)))) * Mathf.Exp(-t * 17f) * 0.42f;
        }
    }

    private static void Hiss(float[] d, System.Random r, float start, float length, float loud)
    {
        int from = (int)(start * Rate), n = (int)(length * Rate);
        for (int i = 0; i < n && from + i < d.Length; i++) d[from + i] += Noise(r) * Mathf.Pow(1f - i / (float)n, 2f) * loud;
    }
}
