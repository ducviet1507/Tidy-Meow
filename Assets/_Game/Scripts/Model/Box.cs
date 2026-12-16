using System.Collections.Generic;
using TidyMeow.Data;

namespace TidyMeow.Model
{
    /// <summary>A box with one slot per required kind.</summary>
    public class Box
    {
        public readonly int Index;
        public readonly IReadOnlyList<string> Kinds;
        private readonly ItemModel[] _slots;

        public Box(int index, BoxOrder order)
        {
            Index = index;
            Kinds = order.Kinds;
            _slots = new ItemModel[order.Kinds.Count];
        }

        public int SlotCount => _slots.Length;
        public ItemModel this[int slot] => _slots[slot];

        public bool IsFull
        {
            get
            {
                foreach (var item in _slots)
                    if (item == null) return false;
                return true;
            }
        }

        /// <summary>First empty slot accepting the item, or -1.</summary>
        public int FindSlot(ItemModel item)
        {
            for (int i = 0; i < _slots.Length; i++)
                if (_slots[i] == null && item.Matches(Kinds[i])) return i;
            return -1;
        }

        public void Put(int slot, ItemModel item)
        {
            _slots[slot] = item;
            item.Place = ItemPlace.Box;
        }

        /// <summary>Empties the box and returns what was inside.</summary>
        public List<ItemModel> TakeAll()
        {
            var items = new List<ItemModel>();
            for (int i = 0; i < _slots.Length; i++)
            {
                if (_slots[i] != null) items.Add(_slots[i]);
                _slots[i] = null;
            }
            return items;
        }
    }
}
