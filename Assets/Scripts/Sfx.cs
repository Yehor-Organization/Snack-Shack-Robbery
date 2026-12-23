using System.Collections.Generic;
using UnityEngine;

/// <summary>Short sounds, on screen or somewhere in the world. The recordings come from ArtSource/Audio/make_audio.py.</summary>
public static class Sfx
{
    private static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
    private static AudioSource flat, steps;

    public static void Click() => Play("click", 0.45f);
    public static void Hover() => Play("hover", 0.22f);
    public static void Pickup() => Play("take", 0.55f, Random.Range(0.94f, 1.08f));
    public static void Put() => Play("put", 0.5f, Random.Range(0.94f, 1.06f));
    public static void Hide() => Play("hide", 0.6f, Random.Range(0.95f, 1.05f));
    public static void Alarm() => Play("alarm", 0.16f);
    public static void Win() => Play("win", 0.7f);
    public static void Lose() => Play("lose", 0.6f);

    public static void Step(float volume) => Clip(Ambience.Step(volume < 0.1f), volume * Random.Range(0.8f, 1.15f), Random.Range(0.88f, 1.12f));

    public static void Clip(AudioClip clip, float volume, float pitch = 1f)
    {
        if (steps == null) steps = new GameObject("Steps").AddComponent<AudioSource>();
        steps.pitch = pitch;
        steps.PlayOneShot(clip, volume);
    }

    public static AudioClip Get(string name)
    {
        if (!clips.TryGetValue(name, out AudioClip clip) || clip == null) clips[name] = clip = Resources.Load<AudioClip>("Audio/" + name);
        return clip;
    }

    public static void Play(string name, float volume, float pitch = 1f)
    {
        AudioClip clip = Get(name);
        if (clip == null) return;
        if (flat == null) flat = new GameObject("Sfx").AddComponent<AudioSource>();
        flat.pitch = pitch;
        flat.PlayOneShot(clip, volume);
    }

    /// <summary>A sound that comes from a spot in the world and fades out over range metres.</summary>
    public static void At(string name, Vector3 position, float volume, float range, float pitch = 1f)
    {
        AudioClip clip = Get(name);
        if (clip == null || PlayerController.Instance == null || (PlayerController.Instance.transform.position - position).sqrMagnitude > range * range) return;
        AudioSource there = In3D(new GameObject("Sound: " + name), range);
        there.transform.position = position;
        there.pitch = pitch;
        there.PlayOneShot(clip, volume);
        Object.Destroy(there.gameObject, clip.length / Mathf.Max(0.1f, pitch) + 0.2f);
    }

    public static AudioSource In3D(GameObject on, float range)
    {
        var source = on.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 1f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.minDistance = 1.5f;
        source.maxDistance = range;
        source.dopplerLevel = 0.4f;
        return source;
    }
}
