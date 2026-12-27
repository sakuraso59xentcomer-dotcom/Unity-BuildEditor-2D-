// NOT PART OF THIS REPOSITORY'S MAIN SYSTEM (Build Editor and AutoTiling).
// Example base item class. Blocks inherits from it and needs the icon and prefab fields.
// Use your own implementation in your project.

using UnityEngine;
using System;

public abstract class ItemData : ScriptableObject
{
    [Header("General Settings")] public string ItemName;
    public Sprite icon;
    public GameObject prefab;
}