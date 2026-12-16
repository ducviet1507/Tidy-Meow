using System.Collections.Generic;
using UnityEngine;

namespace TidyMeow.Data
{
    /// <summary>Authoring input for a level. Turned into LevelData by an ILevelProvider.</summary>
    [CreateAssetMenu(menuName = "Tidy Meow/Level Config", fileName = "LevelConfig")]
    public class LevelConfig : ScriptableObject
    {
        public string Background = "cat_cafe";

        [Tooltip("Areas items can be dropped in, room pixels (origin = background center, y up).")]
        public List<Rect> Zones = new List<Rect>();

        [Tooltip("Item set ids from Resources/roomitems (e.g. 1383).")]
        public List<string> ItemSets = new List<string>();

        public int BoxCount = 8;
        public int ItemsPerBox = 3;
        public int DecoyCount = 24;
        public Vector2 ScaleRange = new Vector2(0.9f, 1.1f);
        public float MaxAngle = 12f;
        public int Seed = 1;

        public LevelRules Rules = new LevelRules();
    }
}
