using System.Collections.Generic;
using TidyMeow.Data;
using TidyMeow.Services;
using UnityEngine;

namespace TidyMeow.Model
{
    public interface IRoom
    {
        IReadOnlyList<ItemModel> Items { get; }
        /// <summary>Top-most item in the room under a room-pixel point, or null.</summary>
        ItemModel Pick(Vector2 roomPoint);
        bool IsBlocked(ItemModel item);
        IEnumerable<ItemModel> BlockersOf(ItemModel item);
    }

    /// <summary>Items in the room and which ones cover which. Positions never change, so covers are built once.</summary>
    public class Room : IRoom
    {
        private readonly List<ItemModel> _items = new List<ItemModel>();
        private readonly List<(ItemModel top, float share)>[] _covers;
        private readonly float _threshold;

        public IReadOnlyList<ItemModel> Items => _items;

        public Room(LevelData level, IItemCatalog catalog)
        {
            _threshold = level.Rules.CoverThreshold;
            foreach (var spawn in level.Items)
                _items.Add(new ItemModel(_items.Count, spawn, catalog.GetShape(spawn.Id)));

            _covers = new List<(ItemModel, float)>[_items.Count];
            foreach (var bottom in _items)
            {
                var list = new List<(ItemModel, float)>();
                foreach (var top in _items)
                {
                    if (top.Spawn.Order <= bottom.Spawn.Order) continue;
                    float share = Polygon.CoverShare(bottom.Shape, bottom.ShapeBounds, top.Shape, top.ShapeBounds);
                    if (share > 0f) list.Add((top, share));
                }
                _covers[bottom.Index] = list;
            }
        }

        public ItemModel Pick(Vector2 roomPoint)
        {
            ItemModel best = null;
            foreach (var item in _items)
            {
                if (!item.InRoom || !item.TouchBounds.Contains(roomPoint)) continue;
                if (best != null && item.Spawn.Order < best.Spawn.Order) continue;
                if (Polygon.Contains(item.Touch, roomPoint)) best = item;
            }
            return best;
        }

        public bool IsBlocked(ItemModel item)
        {
            float covered = 0f;
            foreach (var (top, share) in _covers[item.Index])
                if (top.InRoom) covered += share;
            return covered > _threshold;
        }

        public IEnumerable<ItemModel> BlockersOf(ItemModel item)
        {
            foreach (var (top, _) in _covers[item.Index])
                if (top.InRoom) yield return top;
        }
    }
}
