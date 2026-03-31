using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class Item : ScriptableObject
{
    public int ItemID;
    public string ItemName;
    public Sprite Icon;
    public int MaxAmountStacked;
}
