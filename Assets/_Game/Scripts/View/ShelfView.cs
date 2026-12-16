using System;
using System.Collections.Generic;
using DG.Tweening;
using TidyMeow.Data;
using TidyMeow.Model;
using UnityEngine;

namespace TidyMeow.View
{
    /// <summary>Holding tray rebuilt from the original "Tray": rounded border + panel, one item frame per slot.</summary>
    public class ShelfView : MonoBehaviour
    {
        private const int BorderOrder = 2990;
        private const int PanelOrder = 2995;
        private const int FrameOrder = 3000;
        private const int ItemOrder = 3001;

        [SerializeField] private float _spacing = 0.337f;
        [SerializeField] private float _frameScale = 0.6485f;
        [SerializeField] private float _borderPadding = 0.2046f;
        [SerializeField] private float _borderHeight = 0.3786f;
        [SerializeField] private float _panelInset = 0.0257f;
        [SerializeField] private float _itemFill = 0.85f;

        private readonly List<Transform> _anchors = new List<Transform>();
        private readonly List<SpriteRenderer> _frames = new List<SpriteRenderer>();
        private Color _warningColor;
        private Tween _warning;
        private float _itemSize;

        /// <summary>Height of the tray in local units, for layout below it.</summary>
        public float Height => _borderHeight;

        public void Build(int capacity, GameTheme theme)
        {
            _warningColor = theme.WarningColor;
            _itemSize = theme.SlotHalf.bounds.size.y * _frameScale * _itemFill;

            float width = (capacity - 1) * _spacing + _borderPadding;
            CreateSliced("Border", theme.RoundedRect, theme.TrayBorderColor, new Vector2(width, _borderHeight), BorderOrder);
            CreateSliced("Panel", theme.RoundedRect, theme.TrayPanelColor, new Vector2(width - _panelInset, _borderHeight - _panelInset), PanelOrder);

            for (int i = 0; i < capacity; i++)
            {
                var anchor = new GameObject($"Slot{i}").transform;
                anchor.SetParent(transform, false);
                anchor.localPosition = new Vector3((i - (capacity - 1) * 0.5f) * _spacing, 0f, 0f);
                _anchors.Add(anchor);

                var frame = new GameObject("Frame").transform;
                frame.SetParent(anchor, false);
                frame.localScale = Vector3.one * _frameScale;
                _frames.Add(CreateHalf(theme.SlotHalf, frame, false));
                _frames.Add(CreateHalf(theme.SlotHalf, frame, true));
            }
        }

        /// <summary>Sends every shelved item to its slot; items already seated stay put.</summary>
        public void Layout(IReadOnlyList<ItemModel> items, Func<ItemModel, ItemView> viewOf)
        {
            for (int i = 0; i < items.Count && i < _anchors.Count; i++)
            {
                var view = viewOf(items[i]);
                if (view.transform.parent != _anchors[i])
                    view.FlyTo(_anchors[i], _itemSize, ItemOrder);
            }
            SetWarning(items.Count >= _anchors.Count - 1);
        }

        private void SetWarning(bool on)
        {
            _warning?.Kill();
            foreach (var frame in _frames) frame.color = Color.white;
            if (!on) return;

            _warning = DOTween.To(() => 0f, t =>
                {
                    var c = Color.Lerp(Color.white, _warningColor, t);
                    foreach (var frame in _frames) frame.color = c;
                }, 1f, 0.5f)
                .SetLoops(-1, LoopType.Yoyo);
        }

        private void CreateSliced(string name, Sprite sprite, Color color, Vector2 size, int order)
        {
            var sr = new GameObject(name).AddComponent<SpriteRenderer>();
            sr.transform.SetParent(transform, false);
            sr.sprite = sprite;
            sr.drawMode = SpriteDrawMode.Sliced;
            sr.size = size;
            sr.color = color;
            sr.sortingOrder = order;
        }

        private static SpriteRenderer CreateHalf(Sprite sprite, Transform parent, bool flip)
        {
            var sr = new GameObject(flip ? "Right" : "Left").AddComponent<SpriteRenderer>();
            sr.transform.SetParent(parent, false);
            sr.sprite = sprite;
            sr.flipX = flip;
            sr.sortingOrder = FrameOrder;
            return sr;
        }

        private void OnDestroy() => _warning?.Kill();
    }
}
