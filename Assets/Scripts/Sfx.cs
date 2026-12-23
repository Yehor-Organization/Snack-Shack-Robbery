using System.Collections.Generic;
using UnityEngine;

/// <summary>Small generated beeps, so the game has feedback without audio files.</summary>
public static class Sfx
{
    private static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
    private static AudioSource source;

    public static void Pickup() => Play("pickup", 0.25f, 0.08f, 700f);
    public static void Hide() => Play("hide", 0.25f, 0.08f, 500f, 350f);
    public static void Alarm() => Play("alarm", 0.12f, 0.2f, 880f, 660f);
    public static void Win() => Play("win", 0.3f, 0.14f, 523f, 659f, 784f, 1047f);
    public static void Lose() => Play("lose", 0.3f, 0.22f, 392f, 330f, 262f);

    public static void Step(float volume) => Clip(Ambience.Step(volume < 0.1f), volume * Random.Range(0.8f, 1.15f), Random.Range(0.88f, 1.12f));
    public static void Clip(AudioClip clip, float volume, float pitch = 1f)
    {
        if (steps == null) steps = new GameObject("Steps").AddComponent<AudioSource>();
        steps.pitch = pitch;
        steps.PlayOneShot(clip, volume);
    }
    private static AudioSource steps;

    private static void Play(string name, float volume, float noteLength, params float[] notes)
    {
        if (source == null)
        {
            source = new GameObject("Sfx").AddComponent<AudioSource>();
            source.spatialBlend = 0f;
        }

        if (!clips.TryGetValue(name, out AudioClip clip) || clip == null)
        {
            const int rate = 22050;
            int perNote = (int)(noteLength * rate);
            float[] data = new float[perNote * notes.Length];
            for (int i = 0; i < data.Length; i++)
            {
                float position = (i % perNote) / (float)perNote;
                float envelope = Mathf.Min(1f, position * 20f) * (1f - position);
                data[i] = Mathf.Sin(2f * Mathf.PI * notes[i / perNote] * i / rate) * envelope;
            }
            clip = AudioClip.Create(name, data.Length, 1, rate, false);
            clip.SetData(data, 0);
            clips[name] = clip;
        }

        source.PlayOneShot(clip, volume);
    }
}
