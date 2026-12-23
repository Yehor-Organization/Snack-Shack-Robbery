using System;
using UnityEngine;

[CreateAssetMenu(fileName = "New Mission", menuName = "SnackShackRobbery/Mission")]
public class Mission : ScriptableObject
{
    [Serializable]
    public class Objective
    {
        public Item Item;
        public int Amount = 1;
    }

    public string Title;
    [Tooltip("The scene this mission is played in. It must be in the build settings.")]
    public string Scene;
    [Tooltip("Shown on the mission card, like \"Old farm\".")]
    public string Place;
    [TextArea] public string Description;
    public Objective[] Objectives;

    [Tooltip("Seconds until the mission fails. 0 means no limit.")]
    public float TimeLimit = 0f;
    public int Reward = 20;

    [Header("People")]
    public int Guards = 1;
    public int Workers = 1;
    public int Customers = 6;
    public int Shoplifters = 0;

    [Tooltip("Places a bag in the store that adds inventory slots.")]
    public bool HasBag = false;
}
