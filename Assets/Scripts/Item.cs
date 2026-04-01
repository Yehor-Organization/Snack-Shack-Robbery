#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "SnackShackRobbery/Item")]
public class Item : ScriptableObject
{
    public int ItemID;
    public string ItemName;
    public Sprite Icon;
    public int MaxAmountStacked;
}