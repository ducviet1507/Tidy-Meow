using System.Collections.Generic;
using TidyMeow.Data;

namespace TidyMeow.Model
{
    public interface IConveyor
    {
        /// <summary>Boxes in belt order; index 0 is docked and the only one that accepts items.</summary>
        IReadOnlyList<Box> Queue { get; }
        Box Dock { get; }
        int Shipped { get; }
        int Total { get; }
        /// <summary>Removes the docked box for good.</summary>
        Box Ship();
        /// <summary>Sends the docked box to the back of the belt.</summary>
        Box Recycle();
    }

    public class Conveyor : IConveyor
    {
        private readonly List<Box> _queue = new List<Box>();

        public IReadOnlyList<Box> Queue => _queue;
        public Box Dock => _queue.Count > 0 ? _queue[0] : null;
        public int Shipped { get; private set; }
        public int Total { get; }

        public Conveyor(IEnumerable<BoxOrder> orders)
        {
            foreach (var order in orders) _queue.Add(new Box(_queue.Count, order));
            Total = _queue.Count;
        }

        public Box Ship()
        {
            var box = Dock;
            _queue.RemoveAt(0);
            Shipped++;
            return box;
        }

        public Box Recycle()
        {
            var box = Dock;
            _queue.RemoveAt(0);
            _queue.Add(box);
            return box;
        }
    }
}
