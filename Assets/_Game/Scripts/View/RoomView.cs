using System.Collections.Generic;
using TidyMeow.Model;
using TidyMeow.Services;
using UnityEngine;

namespace TidyMeow.View
{
    /// <summary>
    /// Background + item sprites under a pan/zoom content root (same approach as the original RoomView).
    /// Room pixels map to content-local units at the backgrounds' 156 PPU.
    /// </summary>
    public class RoomView : MonoBehaviour
    {
        public const float PixelsPerUnit = 156f;
        private const string BackgroundFolder = "roombackgrounds/";

        [SerializeField] private Transform _content;
        [SerializeField] private SpriteRenderer _background;
        [SerializeField] private float _maxZoom = 2.5f;

        private readonly Dictionary<ItemModel, ItemView> _items = new Dictionary<ItemModel, ItemView>();
        private Camera _camera;
        private Rect _viewport;
        private Vector2 _roomSize;
        private float _baseScale = 1f;
        private float _zoom = 1f;

        public Transform Content => _content;

        public static Vector3 RoomToLocal(Vector2 roomPixels) => roomPixels / PixelsPerUnit;

        public void Build(string background, IRoom room, IItemCatalog catalog, Camera cam, Rect viewport)
        {
            _camera = cam;
            _background.sprite = Resources.Load<Sprite>(BackgroundFolder + background);
            _background.sortingOrder = 0;
            _roomSize = _background.sprite != null ? (Vector2)_background.sprite.bounds.size : new Vector2(9f, 10f);

            foreach (var item in room.Items)
                _items[item] = ItemView.Create(item, catalog.GetSprite(item.Id), _content);

            SetViewport(viewport);
        }

        public ItemView ViewOf(ItemModel item) => _items[item];

        /// <summary>World rect the room covers at zoom 1 (like the original: fills the screen, pans sideways).</summary>
        public void SetViewport(Rect viewport)
        {
            _viewport = viewport;
            _baseScale = Mathf.Max(viewport.width / _roomSize.x, viewport.height / _roomSize.y);
            _content.position = new Vector3(viewport.center.x, viewport.center.y, _content.position.z);
            ApplyScale();
        }

        public Vector2 ScreenToRoom(Vector2 screen)
        {
            var world = _camera.ScreenToWorldPoint(screen);
            return (Vector2)_content.InverseTransformPoint(world) * PixelsPerUnit;
        }

        public void Pan(Vector2 screenDelta)
        {
            _content.position += (Vector3)ScreenDeltaToWorld(screenDelta);
            Clamp();
        }

        public void ZoomAround(float factor, Vector2 screenPivot)
        {
            float old = _zoom;
            _zoom = Mathf.Clamp(_zoom * factor, 1f, _maxZoom);
            if (Mathf.Approximately(old, _zoom)) return;

            Vector3 pivot = _camera.ScreenToWorldPoint(screenPivot);
            pivot.z = _content.position.z;
            _content.position = pivot + (_content.position - pivot) * (_zoom / old);
            ApplyScale();
        }

        private void ApplyScale()
        {
            _content.localScale = Vector3.one * (_baseScale * _zoom);
            Clamp();
        }

        // Keeps the room covering the viewport, or centered when smaller.
        private void Clamp()
        {
            float scale = _baseScale * _zoom;
            var half = _roomSize * scale * 0.5f;
            var pos = _content.position;
            pos.x = ClampAxis(pos.x, half.x, _viewport.xMin, _viewport.xMax);
            pos.y = ClampAxis(pos.y, half.y, _viewport.yMin, _viewport.yMax);
            _content.position = pos;
        }

        private static float ClampAxis(float value, float half, float min, float max)
        {
            if (half * 2f <= max - min) return (min + max) * 0.5f;
            return Mathf.Clamp(value, max - half, min + half);
        }

        private Vector2 ScreenDeltaToWorld(Vector2 delta) =>
            delta * (_camera.orthographicSize * 2f / Screen.height);
    }
}
