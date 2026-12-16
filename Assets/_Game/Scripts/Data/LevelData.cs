using System;
using System.Collections.Generic;
using UnityEngine;

namespace TidyMeow.Data
{
    /// <summary>One item placed in the room. Position is in room pixels (origin = background center, y up).</summary>
    [Serializable]
    public class ItemSpawn
    {
        public string Id;
        public Vector2 Position;
        public float Scale = 1f;
        public float Angle;
        public int Order;
    }

    /// <summary>One box on the conveyor. Each kind is an item id or a set id ("1383").</summary>
    [Serializable]
    public class BoxOrder
    {
        public List<string> Kinds = new List<string>();
    }

    /// <summary>Resolved, ready-to-play level.</summary>
    public class LevelData
    {
        public string Background;
        public List<ItemSpawn> Items = new List<ItemSpawn>();
        public List<BoxOrder> Boxes = new List<BoxOrder>();
        public LevelRules Rules;
    }

    [Serializable]
    public class LevelRules
    {
        [Tooltip("Shelf slots. Shelf full = lose.")]
        public int ShelfSize = 5;
        [Tooltip("Seconds before the docked box is recycled. 0 = conveyor only moves when a box is full.")]
        public float BoxSeconds = 20f;
        [Tooltip("Boxes visible after the docked one.")]
        public int PreviewCount = 2;
        [Tooltip("Covered share (0..1) above which an item is blocked.")]
        public float CoverThreshold = 0.03f;
    }
}
