using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Rebuilds and checks many places without blocking the editor: one step per tick. Results go to
/// Temp/Shots/maps/queue.txt as they come in, ending with DONE.
/// </summary>
public static class PlaceQueue
{
    private const string Report = "Temp/Shots/maps/queue.txt";
    private static readonly Queue<Action> steps = new Queue<Action>();

    public static string Start(bool build, params string[] places)
    {
        if (steps.Count > 0) return "still busy with " + steps.Count;
        Directory.CreateDirectory("Temp/Shots/maps");
        File.WriteAllText(Report, "");
        if (build) steps.Enqueue(Places.Prepare);
        foreach (string place in places)
        {
            string name = place;
            steps.Enqueue(() =>
            {
                var watch = Stopwatch.StartNew();
                string found = "";
                if (build) found = name == "Menu" ? Apartment() : PlaceCheck.BuildAndCheck(name).Trim();
                if (build && name != "Menu") found += "\n    " + PlaceCheck.Walls(name);
                found += "\n    " + PlaceCheck.Edges(name).Trim();
                File.AppendAllText(Report, found + "\n    " + (watch.ElapsedMilliseconds / 1000f).ToString("F1") + " s\n");
            });
        }
        EditorApplication.update -= Tick;
        EditorApplication.update += Tick;
        return "queued " + places.Length;
    }

    private static string Apartment()
    {
        Places.Apartment();
        return "Menu: built";
    }

    private static void Tick()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return;
        if (steps.Count == 0)
        {
            EditorApplication.update -= Tick;
            File.AppendAllText(Report, "DONE\n");
            return;
        }
        try { steps.Dequeue()(); }
        catch (Exception e) { File.AppendAllText(Report, "FAILED " + (e.InnerException ?? e) + "\n"); }
    }
}
