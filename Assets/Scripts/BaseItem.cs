using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "BaseItem")]
public class BaseItem : ScriptableObject
{
    public Sprite sprite;
    public int width;
    public int height;
    public bool stackable;
    [Min(1)] public int maxStackSize = 99;
    public List<BaseVarying> baseVaryings;
}

[Serializable]
public struct BaseVarying
{
    public string name;
    public Vector2 valueRange;
}