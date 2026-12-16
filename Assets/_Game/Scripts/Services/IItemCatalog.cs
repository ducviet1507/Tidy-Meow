using System.Collections.Generic;
using UnityEngine;

namespace TidyMeow.Services
{
    public class ItemShape
    {
        public Vector2[] Img;
        public Vector2[] Touch;
    }

    /// <summary>Access to room item art and shapes.</summary>
    public interface IItemCatalog
    {
        Sprite GetSprite(string id);
        /// <summary>Outline in room pixels around the sprite center, or null if unknown.</summary>
        ItemShape GetShape(string id);
        IReadOnlyList<string> GetIdsInSet(string setId);
        /// <summary>Display name of an item set ("1383" -> "Fruit"); the set id if unknown.</summary>
        string GetSetName(string setId);
    }

    public static class ItemIds
    {
        /// <summary>"1383-7" -> "1383".</summary>
        public static string SetOf(string id)
        {
            int dash = id.IndexOf('-');
            return dash < 0 ? id : id.Substring(0, dash);
        }
    }
}
