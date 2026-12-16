using System;
using DG.Tweening;
using TidyMeow.Model;
using UnityEngine;

namespace TidyMeow.View
{
    /// <summary>Sprite of one room item. Knows its home pose so it can fly back into the room.</summary>
    public class ItemView : MonoBehaviour
    {
        public const int RoomOrderBase = 100;
        public const int FlyingOrder = 5000;

        private SpriteRenderer _renderer;
        private Transform _home;
        private float _spriteSize;
        private Tween _move;
        private Tween _fx;

        public ItemModel Model { get; private set; }

        public static ItemView Create(ItemModel model, Sprite sprite, Transform roomContent)
        {
            var go = new GameObject($"Item_{model.Index}_{model.Id}");
            var view = go.AddComponent<ItemView>();
            view._renderer = go.AddComponent<SpriteRenderer>();
            view._renderer.sprite = sprite;
            view._spriteSize = Mathf.Max(sprite.bounds.size.x, sprite.bounds.size.y);
            view._home = roomContent;
            view.Model = model;
            view.SnapHome();
            return view;
        }

        public void SnapHome()
        {
            transform.SetParent(_home, false);
            transform.localPosition = RoomView.RoomToLocal(Model.Spawn.Position);
            transform.localRotation = Quaternion.Euler(0f, 0f, Model.Spawn.Angle);
            transform.localScale = Vector3.one * Model.Spawn.Scale;
            _renderer.sortingOrder = RoomOrderBase + Model.Spawn.Order;
            gameObject.SetActive(true);
        }

        /// <summary>Jumps into an anchor (box slot / shelf slot), sized to fit localSize in the anchor's space.</summary>
        public void FlyTo(Transform anchor, float localSize, int sortingOrder, float duration = 0.35f, Action done = null)
        {
            KillMove();
            KillFx();
            transform.SetParent(anchor, true);
            _renderer.sortingOrder = FlyingOrder;

            float parentScale = Mathf.Max(0.0001f, anchor.lossyScale.x);
            float scale = localSize / _spriteSize;

            _move = DOTween.Sequence()
                .Join(transform.DOLocalJump(Vector3.zero, 0.35f / parentScale, 1, duration))
                .Join(transform.DOScale(scale, duration).SetEase(Ease.OutQuad))
                .Join(transform.DOLocalRotate(Vector3.zero, duration))
                .OnComplete(() =>
                {
                    _renderer.sortingOrder = sortingOrder;
                    done?.Invoke();
                });
        }

        /// <summary>Dropped inside a box: gone until it flies home.</summary>
        public void Hide()
        {
            KillMove();
            gameObject.SetActive(false);
        }

        public void FlyHome(float duration = 0.45f)
        {
            KillMove();
            KillFx();
            gameObject.SetActive(true);
            transform.SetParent(_home, true);
            _renderer.sortingOrder = FlyingOrder;
            _move = DOTween.Sequence()
                .Join(transform.DOLocalJump(RoomView.RoomToLocal(Model.Spawn.Position), 0.4f, 1, duration))
                .Join(transform.DOScale(Model.Spawn.Scale, duration))
                .Join(transform.DOLocalRotate(new Vector3(0f, 0f, Model.Spawn.Angle), duration))
                .OnComplete(SnapHome);
        }

        public void PlayBlocked()
        {
            KillFx();
            _fx = transform.DOPunchRotation(new Vector3(0f, 0f, 10f), 0.35f, 10, 0.6f);
        }

        public void Flash(Color color)
        {
            KillFx();
            _renderer.color = Color.white;
            _fx = DOTween.To(() => _renderer.color, c => _renderer.color = c, color, 0.15f)
                .SetLoops(4, LoopType.Yoyo)
                .OnKill(() => _renderer.color = Color.white);
        }

        private void KillMove() => _move?.Kill();

        private void KillFx()
        {
            _fx?.Kill(true);
            _fx = null;
        }

        private void OnDestroy()
        {
            _move?.Kill();
            _fx?.Kill();
        }
    }
}
