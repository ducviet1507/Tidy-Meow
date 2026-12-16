using System;
using System.Collections.Generic;
using System.Linq;
using TidyMeow.Data;

namespace TidyMeow.Model
{
    public enum SessionState { Playing, Won, Lost }

    public interface IGameSession
    {
        SessionState State { get; }
        IRoom Room { get; }
        IConveyor Conveyor { get; }
        IShelf Shelf { get; }
        /// <summary>1 = full time left on the docked box, 0 = about to recycle. Always 1 when the timer is off.</summary>
        float DockTime01 { get; }

        event Action<ItemModel, IReadOnlyList<ItemModel>> ItemBlocked;
        event Action<ItemModel, Box, int> ItemBoxed;
        event Action<ItemModel> ItemShelved;
        event Action<Box> BoxShipped;
        event Action<Box, IReadOnlyList<ItemModel>> BoxRecycled;
        event Action<Box> Docked;
        event Action<SessionState> Ended;

        void Tap(ItemModel item);
        void Tick(float deltaTime);
    }

    /// <summary>
    /// Find & Pack rules:
    /// tap an unblocked room item -> docked box if it needs it, otherwise the shelf (shelf full = lose);
    /// full box ships; timer out -> box items go back to the room and the box goes to the back of the belt;
    /// every new dock pulls matching items from the shelf; all boxes shipped = win.
    /// </summary>
    public class GameSession : IGameSession
    {
        private readonly LevelRules _rules;
        private float _timeLeft;

        public SessionState State { get; private set; } = SessionState.Playing;
        public IRoom Room { get; }
        public IConveyor Conveyor { get; }
        public IShelf Shelf { get; }
        public float DockTime01 => _rules.BoxSeconds > 0f ? Math.Max(0f, _timeLeft / _rules.BoxSeconds) : 1f;

        public event Action<ItemModel, IReadOnlyList<ItemModel>> ItemBlocked;
        public event Action<ItemModel, Box, int> ItemBoxed;
        public event Action<ItemModel> ItemShelved;
        public event Action<Box> BoxShipped;
        public event Action<Box, IReadOnlyList<ItemModel>> BoxRecycled;
        public event Action<Box> Docked;
        public event Action<SessionState> Ended;

        public GameSession(LevelRules rules, IRoom room, IConveyor conveyor, IShelf shelf)
        {
            _rules = rules;
            Room = room;
            Conveyor = conveyor;
            Shelf = shelf;
            _timeLeft = rules.BoxSeconds;
        }

        public void Tap(ItemModel item)
        {
            if (State != SessionState.Playing || item == null || !item.InRoom) return;

            if (Room.IsBlocked(item))
            {
                ItemBlocked?.Invoke(item, Room.BlockersOf(item).ToList());
                return;
            }

            var dock = Conveyor.Dock;
            int slot = dock != null ? dock.FindSlot(item) : -1;
            if (slot >= 0)
            {
                PutInBox(item, dock, slot);
                ShipIfFull();
                return;
            }

            Shelf.Add(item);
            ItemShelved?.Invoke(item);
            if (Shelf.IsFull) End(SessionState.Lost);
        }

        public void Tick(float deltaTime)
        {
            if (State != SessionState.Playing || _rules.BoxSeconds <= 0f || Conveyor.Dock == null) return;

            _timeLeft -= deltaTime;
            if (_timeLeft > 0f) return;

            var returned = Conveyor.Dock.TakeAll();
            foreach (var item in returned) item.Place = ItemPlace.Room;
            BoxRecycled?.Invoke(Conveyor.Recycle(), returned);
            OnDocked();
        }

        private void PutInBox(ItemModel item, Box box, int slot)
        {
            box.Put(slot, item);
            ItemBoxed?.Invoke(item, box, slot);
        }

        private void ShipIfFull()
        {
            var dock = Conveyor.Dock;
            if (dock == null || !dock.IsFull) return;

            foreach (var item in dock.TakeAll()) item.Place = ItemPlace.Shipped;
            BoxShipped?.Invoke(Conveyor.Ship());

            if (Conveyor.Shipped >= Conveyor.Total) End(SessionState.Won);
            else OnDocked();
        }

        // New dock: reset its timer and pull what it needs from the shelf.
        private void OnDocked()
        {
            _timeLeft = _rules.BoxSeconds;
            var dock = Conveyor.Dock;
            Docked?.Invoke(dock);

            foreach (var item in Shelf.Items.ToList())
            {
                int slot = dock.FindSlot(item);
                if (slot < 0) continue;
                Shelf.Remove(item);
                PutInBox(item, dock, slot);
            }
            ShipIfFull();
        }

        private void End(SessionState state)
        {
            State = state;
            Ended?.Invoke(state);
        }
    }
}
