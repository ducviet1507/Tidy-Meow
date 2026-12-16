using System;
using System.Collections.Generic;
using DG.Tweening;
using TidyMeow.Data;
using TidyMeow.Model;
using TidyMeow.Services;
using UnityEngine;

namespace TidyMeow.View
{
    /// <summary>Belt of boxes laid on the original 3 basket spots: docked box left, previews to its right, the rest off-screen.</summary>
    public class ConveyorView : MonoBehaviour
    {
        [SerializeField] private Vector2 _dockPos = new Vector2(-0.8916f, 0f);
        [SerializeField] private float _dockScale = 0.649f;
        [SerializeField] private float _previewStartX = 0f;
        [SerializeField] private float _previewSpacing = 0.8983f;
        [SerializeField] private float _previewScale = 0.649f;
        [SerializeField] private float _offscreenX = 2.9f;
        [SerializeField] private float _moveDuration = 0.35f;
        [SerializeField] private Vector2 _timerSize = new Vector2(0.6f, 0.05f);
        [SerializeField] private float _timerY = 0.41f;
        private const float TimerSliceScale = 0.1f;

        private readonly Dictionary<Box, BoxView> _views = new Dictionary<Box, BoxView>();
        private readonly HashSet<Box> _leaving = new HashSet<Box>();
        private IConveyor _conveyor;
        private int _previewCount;
        private Func<float> _timer01;
        private SpriteRenderer _timerFill;
        private GameObject _timerRoot;

        public BoxView ViewOf(Box box) => _views[box];

        public void Build(IConveyor conveyor, int previewCount, GameTheme theme, IItemCatalog catalog, Func<float> timer01, bool showTimer)
        {
            _conveyor = conveyor;
            _previewCount = previewCount;
            _timer01 = timer01;

            foreach (var box in conveyor.Queue) _views[box] = BoxView.Create(box, theme, catalog, transform);

            _timerRoot = new GameObject("Timer");
            _timerRoot.transform.SetParent(transform, false);
            _timerRoot.transform.localPosition = new Vector3(_dockPos.x, _dockPos.y + _timerY, 0f);
            _timerRoot.transform.localScale = Vector3.one * TimerSliceScale;
            CreateBar("Back", theme.RoundedRect, theme.TrayBorderColor, BoxView.BodyOrder - 1);
            _timerFill = CreateBar("Fill", theme.RoundedRect, theme.TimerColor, BoxView.BodyOrder);
            _timerRoot.SetActive(showTimer);

            Refresh(false);
        }

        /// <summary>Moves every box to the spot matching its queue index.</summary>
        public void Refresh(bool animated = true)
        {
            var queue = _conveyor.Queue;
            for (int i = 0; i < queue.Count; i++)
            {
                if (_leaving.Contains(queue[i])) continue;
                GetSlot(i, out var pos, out var scale);
                var view = _views[queue[i]];
                if (animated) view.MoveTo(pos, scale, _moveDuration);
                else view.Place(pos, scale);
            }
        }

        public void PlayShip(Box box)
        {
            var view = _views[box];
            _leaving.Add(box);
            view.PlayShip(new Vector3(-_offscreenX, _dockPos.y, 0f), () =>
            {
                _views.Remove(box);
                _leaving.Remove(box);
                Destroy(view.gameObject);
            });
        }

        /// <summary>Docked box slides out left and re-enters from the back of the belt.</summary>
        public void PlayRecycle(Box box)
        {
            var view = _views[box];
            _leaving.Add(box);
            view.MoveTo(new Vector3(-_offscreenX, _dockPos.y, 0f), _previewScale, _moveDuration);
            DOVirtual.DelayedCall(_moveDuration, () =>
            {
                _leaving.Remove(box);
                view.Place(new Vector3(_offscreenX, _dockPos.y, 0f), _previewScale);
                view.ResetCount();
                Refresh();
            });
        }

        private void GetSlot(int index, out Vector3 pos, out float scale)
        {
            if (index == 0)
            {
                pos = _dockPos;
                scale = _dockScale;
                return;
            }
            float x = index <= _previewCount ? _previewStartX + (index - 1) * _previewSpacing : _offscreenX;
            pos = new Vector3(x, _dockPos.y - 0.06f, 0f);
            scale = _previewScale;
        }

        private void Update()
        {
            if (_timerFill == null || !_timerRoot.activeSelf) return;
            float t = _timer01 != null ? _timer01() : 1f;
            var full = _timerSize / TimerSliceScale;
            float width = Mathf.Max(full.y, full.x * t);
            _timerFill.size = new Vector2(width, full.y);
            _timerFill.transform.localPosition = new Vector3(-(full.x - width) * 0.5f, 0f, 0f);
            _timerFill.enabled = t > 0f;
        }

        // Rounded bar: sliced at 10x size, then the root is scaled down so the corners stay round.
        private SpriteRenderer CreateBar(string name, Sprite sprite, Color color, int order)
        {
            var sr = new GameObject(name).AddComponent<SpriteRenderer>();
            sr.transform.SetParent(_timerRoot.transform, false);
            sr.sprite = sprite;
            sr.drawMode = SpriteDrawMode.Sliced;
            sr.size = _timerSize / TimerSliceScale;
            sr.color = color;
            sr.sortingOrder = order;
            return sr;
        }
    }
}
