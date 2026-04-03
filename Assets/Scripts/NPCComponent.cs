using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;


public class NPCComponent : MonoBehaviour
{
    protected NPC npc;

    protected virtual void Awake()
    {
        npc = GetComponent<NPC>();
    }
}


