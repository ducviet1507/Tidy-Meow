using System.Collections.Generic;

namespace TidyMeow.Model
{
    public interface IShelf
    {
        int Capacity { get; }
        IReadOnlyList<ItemModel> Items { get; }
        bool IsFull { get; }
        void Add(ItemModel item);
        void Remove(ItemModel item);
    }

    /// <summary>Holding area for items no docked box needs. Packed left to right.</summary>
    public class Shelf : IShelf
    {
        private readonly List<ItemModel> _items = new List<ItemModel>();

        public int Capacity { get; }
        public IReadOnlyList<ItemModel> Items => _items;
        public bool IsFull => _items.Count >= Capacity;

        public Shelf(int capacity) => Capacity = capacity;

        public void Add(ItemModel item)
        {
            _items.Add(item);
            item.Place = ItemPlace.Shelf;
        }

        public void Remove(ItemModel item) => _items.Remove(item);
    }
}
