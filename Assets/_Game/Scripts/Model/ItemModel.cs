using TidyMeow.Data;
using TidyMeow.Services;
using UnityEngine;

namespace TidyMeow.Model
{
    public enum ItemPlace { Room, Box, Shelf, Shipped }

    public class ItemModel
    {
        public readonly int Index;
        public readonly string Id;
        public readonly string Set;
        public readonly ItemSpawn Spawn;
        public readonly Vector2[] Shape;
        public readonly Vector2[] Touch;
        public readonly Rect ShapeBounds;
        public readonly Rect TouchBounds;

        public ItemPlace Place = ItemPlace.Room;
        public bool InRoom => Place == ItemPlace.Room;

        public ItemModel(int index, ItemSpawn spawn, ItemShape shape)
        {
            Index = index;
            Id = spawn.Id;
            Set = ItemIds.SetOf(spawn.Id);
            Spawn = spawn;
            Shape = Polygon.Place(shape.Img, spawn.Position, spawn.Scale, spawn.Angle);
            Touch = shape.Touch != null ? Polygon.Place(shape.Touch, spawn.Position, spawn.Scale, spawn.Angle) : Shape;
            ShapeBounds = Polygon.Bounds(Shape);
            TouchBounds = Polygon.Bounds(Touch);
        }

        /// <summary>A box kind is either an exact item id or a whole set id.</summary>
        public bool Matches(string kind) => kind == Id || kind == Set;
    }
}
