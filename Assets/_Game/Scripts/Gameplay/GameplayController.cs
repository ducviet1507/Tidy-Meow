using System.Collections.Generic;
using DG.Tweening;
using TidyMeow.Data;
using TidyMeow.Input;
using TidyMeow.Model;
using TidyMeow.Services;
using TidyMeow.View;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TidyMeow.Gameplay
{
    /// <summary>Composition root of the gameplay scene: builds the session from a LevelConfig and binds views to its events.</summary>
    public class GameplayController : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private LevelConfig _level;
        [SerializeField] private GameTheme _theme;

        [Header("Scene")]
        [SerializeField] private Camera _camera;
        [SerializeField] private PointerInput _input;
        [SerializeField] private AudioService _audio;
        [SerializeField] private RoomView _room;
        [SerializeField] private ConveyorView _conveyor;
        [SerializeField] private ShelfView _shelf;
        [SerializeField] private HudView _hudView;
        [SerializeField] private ResultPanel _result;

        [Header("Layout (original LevelScenePrefab, camera size 5)")]
        [SerializeField] private Transform _hud;
        [SerializeField] private float _hudFromTop = 0.494f;
        [SerializeField] private Transform _top;
        [SerializeField] private float _topFromTop = 0.69f;

        private IGameSession _session;
        private Rect _viewport;
        private float _tapTop;

        private void Start()
        {
            Application.targetFrameRate = 60;

            IItemCatalog catalog = new ResourcesItemCatalog();
            ILevelProvider provider = new ProceduralLevelProvider(catalog);
            var level = provider.Build(_level);

            var room = new Room(level, catalog);
            var conveyor = new Conveyor(level.Boxes);
            var shelf = new Shelf(level.Rules.ShelfSize);
            _session = new GameSession(level.Rules, room, conveyor, shelf);

            BuildLayout();
            _room.Build(level.Background, room, catalog, _camera, _viewport);
            _conveyor.Build(conveyor, level.Rules.PreviewCount, _theme, catalog, () => _session.DockTime01, level.Rules.BoxSeconds > 0f);
            _shelf.Build(shelf.Capacity, _theme);
            _hudView.SetLevel(1);
            _hudView.SetProgress(0, conveyor.Total);
            _result.Init(_theme, _camera);
            _result.Retry += () => SceneManager.LoadScene(SceneManager.GetActiveScene().name);

            _audio.Init(_theme);
            _audio.PlayMusic(_theme.Music);

            Bind();
        }

        private void Update() => _session?.Tick(Time.deltaTime);

        private void Bind()
        {
            _input.Tapped += OnTap;
            _input.Dragged += _room.Pan;
            _input.Zoomed += _room.ZoomAround;

            _session.ItemBlocked += OnBlocked;
            _session.ItemBoxed += OnBoxed;
            _session.ItemShelved += _ => { LayoutShelf(); _audio.Play(Sfx.ToShelf); };
            _session.BoxShipped += OnShipped;
            _session.BoxRecycled += OnRecycled;
            _session.Docked += _ => _conveyor.Refresh();
            _session.Ended += OnEnded;
        }

        private void OnTap(Vector2 screen)
        {
            if (_camera.ScreenToWorldPoint(screen).y > _tapTop) return;
            var item = _session.Room.Pick(_room.ScreenToRoom(screen));
            if (item == null) return;
            _audio.Play(Sfx.Tap);
            _session.Tap(item);
        }

        private void OnBlocked(ItemModel item, IReadOnlyList<ItemModel> blockers)
        {
            _room.ViewOf(item).PlayBlocked();
            foreach (var blocker in blockers) _room.ViewOf(blocker).Flash(_theme.BlockerFlash);
            _audio.Play(Sfx.Blocked);
        }

        private void OnBoxed(ItemModel item, Box box, int slot)
        {
            var boxView = _conveyor.ViewOf(box);
            var itemView = _room.ViewOf(item);
            itemView.FlyTo(boxView.Mouth, BoxView.DropSize, ItemView.FlyingOrder, done: () =>
            {
                itemView.Hide();
                boxView.OnItemArrived();
            });
            LayoutShelf();
            _audio.Play(Sfx.ToBox);
        }

        private void OnShipped(Box box)
        {
            _conveyor.PlayShip(box);
            _hudView.SetProgress(_session.Conveyor.Shipped, _session.Conveyor.Total);
            _audio.Play(Sfx.Ship);
        }

        private void OnRecycled(Box box, IReadOnlyList<ItemModel> returned)
        {
            foreach (var item in returned) _room.ViewOf(item).FlyHome();
            _conveyor.PlayRecycle(box);
            _audio.Play(Sfx.Recycle);
        }

        private void OnEnded(SessionState state)
        {
            _input.Enabled = false;
            bool won = state == SessionState.Won;
            _audio.Play(won ? Sfx.Win : Sfx.Lose);
            DOVirtual.DelayedCall(1f, () => _result.Show(won, _session.Conveyor.Shipped, _session.Conveyor.Total));
        }

        private void LayoutShelf() => _shelf.Layout(_session.Shelf.Items, _room.ViewOf);

        // HUD pinned to the top edge like the original (its header background is off); the room covers the whole screen behind it.
        private void BuildLayout()
        {
            float halfHeight = _camera.orthographicSize;
            float halfWidth = halfHeight * _camera.aspect;
            Vector2 center = _camera.transform.position;
            float top = center.y + halfHeight;

            _viewport = new Rect(center.x - halfWidth, center.y - halfHeight, halfWidth * 2f, halfHeight * 2f);
            _hud.position = new Vector3(center.x, top - _hudFromTop, 0f);
            _top.position = new Vector3(center.x, top - _topFromTop, 0f);
            _tapTop = _shelf.transform.position.y - _shelf.Height * 0.5f * _shelf.transform.lossyScale.y;
        }
    }
}
