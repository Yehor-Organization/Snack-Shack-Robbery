using UnityEngine;

/// <summary>A place where products stand. Runs along the local X axis and can be turned any way.</summary>
public class Shelf : MonoBehaviour
{
    public float Length = 2.4f;
    [Tooltip("Heights of the boards, in metres.")]
    public float[] Levels = { 0.86f };
    [Tooltip("How far from the middle the products stand.")]
    public float Row = 0.22f;
    [Tooltip("How far from the products somebody stands to reach them.")]
    public float Reach = 1f;
    public bool Front = true;
    public bool Back = true;
    [Tooltip("What may be sold here. Every section of shelf holds one kind.")]
    public Item[] Products;
}
