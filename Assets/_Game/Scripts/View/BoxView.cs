using System;
using DG.Tweening;
using TidyMeow.Data;
using TidyMeow.Model;
using TidyMeow.Services;
using TMPro;
using UnityEngine;

namespace TidyMeow.View
{
    /// <summary>
    /// Conveyor box built from the original mirrored "half" sprites: a pale plate on its face
    /// shows the wanted item set's name and a "filled/total" counter. Items drop in and disappear.
    /// </summary>
    public class BoxView : MonoBehaviour
    {
        public const int BodyOrder = 3100;
        private const int PlateOrder = 3101;
        private const int TextOrder = 3102;
        private const int CoverOrder = 3103;

        // Box-local units (the full box sprite is 1.4 x 1.04).
        private const float LidY = 0.345f;
        private static readonly Vector2 PlateSize = new Vector2(1.16f, 0.6f);
        private const float PlateY = -0.07f;
        private const float NameY = 0.06f;
        private const float NameFontSize = 2.4f;
        private const float CounterY = -0.2f;
        private const float CounterFontSize = 2.6f;
        private const float TextMaxWidth = 1.04f;
        private const float MouthY = 0.1f;

        /// <summary>Size an item shrinks to as it drops into the box.</summary>
        public const float DropSize = 0.3f;

        private Transform _mouth;
        private GameObject _cover;
        private TMP_Text _counter;
        private int _filled;
        private Tween _tween;
        private Tween _bump;

        public Box Model { get; private set; }

        public static BoxView Create(Box box, GameTheme theme, IItemCatalog catalog, Transform parent)
        {
            var view = new GameObject($"Box_{box.Index}").AddComponent<BoxView>();
            view.transform.SetParent(parent, false);
            view.Model = box;
            view.BuildBody(theme);
            view.BuildFace(theme, catalog);
            return view;
        }

        /// <summary>Where items fly to before vanishing into the box.</summary>
        public Transform Mouth => _mouth;

        public void OnItemArrived()
        {
            _filled = Mathf.Min(_filled + 1, Model.SlotCount);
            UpdateCounter();
            _bump?.Kill(true);
            _bump = _counter.transform.DOPunchScale(Vector3.one * 0.25f, 0.25f, 6);
        }

        public void ResetCount()
        {
            _filled = 0;
            UpdateCounter();
        }

        private void UpdateCounter() => _counter.text = $"{_filled}/{Model.SlotCount}";

        public void MoveTo(Vector3 localPos, float scale, float duration)
        {
            _tween?.Kill();
            _tween = DOTween.Sequence()
                .Join(transform.DOLocalMove(localPos, duration).SetEase(Ease.OutCubic))
                .Join(transform.DOScale(scale, duration));
        }

        public void Place(Vector3 localPos, float scale)
        {
            _tween?.Kill();
            transform.localPosition = localPos;
            transform.localScale = Vector3.one * scale;
        }

        /// <summary>Lid closes, then the box leaves the belt.</summary>
        public void PlayShip(Vector3 exitLocalPos, Action done)
        {
            _tween?.Kill();
            _cover.SetActive(true);
            _cover.transform.localScale = new Vector3(1f, 0f, 1f);
            _tween = DOTween.Sequence()
                .AppendInterval(0.3f)
                .Append(_cover.transform.DOScaleY(1f, 0.15f).SetEase(Ease.OutBack))
                .Append(transform.DOPunchScale(Vector3.one * 0.08f, 0.2f, 6))
                .Append(transform.DOLocalMove(exitLocalPos, 0.35f).SetEase(Ease.InBack))
                .OnComplete(() => done?.Invoke());
        }

        // "Half" sprites pivot on their inner edge (x = 1): both halves sit at 0, the right one flipped.
        private void BuildBody(GameTheme theme)
        {
            CreateHalf("BodyL", theme.BoxHalf, false, BodyOrder, transform);
            CreateHalf("BodyR", theme.BoxHalf, true, BodyOrder, transform);

            _cover = new GameObject("Cover");
            _cover.transform.SetParent(transform, false);
            _cover.transform.localPosition = new Vector3(0f, LidY, 0f);
            CreateHalf("CoverL", theme.BoxCoverHalf, false, CoverOrder, _cover.transform);
            CreateHalf("CoverR", theme.BoxCoverHalf, true, CoverOrder, _cover.transform);
            _cover.SetActive(false);

            _mouth = new GameObject("Mouth").transform;
            _mouth.SetParent(transform, false);
            _mouth.localPosition = new Vector3(0f, MouthY, 0f);
        }

        private void BuildFace(GameTheme theme, IItemCatalog catalog)
        {
            // UISprite corners are 0.1 units: build the plate at 2x and halve it for tighter corners.
            var plateRoot = new GameObject("Plate").transform;
            plateRoot.SetParent(transform, false);
            plateRoot.localPosition = new Vector3(0f, PlateY, 0f);
            plateRoot.localScale = Vector3.one * 0.5f;
            var plate = new GameObject("Fill").AddComponent<SpriteRenderer>();
            plate.transform.SetParent(plateRoot, false);
            plate.sprite = theme.RoundedRect;
            plate.drawMode = SpriteDrawMode.Sliced;
            plate.size = PlateSize * 2f;
            plate.color = theme.BoxPlateColor;
            plate.sortingOrder = PlateOrder;

            string kind = Model.Kinds.Count > 0 ? Model.Kinds[0] : "";
            TextFactory.CreateTmp("Name", transform, theme.DisplayFont, theme.BoxLabelMaterial, catalog.GetSetName(ItemIds.SetOf(kind)),
                new Vector3(0f, NameY, 0f), new Vector2(TextMaxWidth, 0.3f), NameFontSize, theme.BoxTextColor, TextOrder);
            _counter = TextFactory.CreateTmp("Counter", transform, theme.DisplayFont, theme.BoxLabelMaterial, "",
                new Vector3(0f, CounterY, 0f), new Vector2(TextMaxWidth, 0.3f), CounterFontSize, theme.BoxTextColor, TextOrder);
            UpdateCounter();
        }

        private static void CreateHalf(string name, Sprite sprite, bool flip, int order, Transform parent)
        {
            var sr = new GameObject(name).AddComponent<SpriteRenderer>();
            sr.transform.SetParent(parent, false);
            sr.sprite = sprite;
            sr.flipX = flip;
            sr.sortingOrder = order;
        }

        private void OnDestroy()
        {
            _tween?.Kill();
            _bump?.Kill();
        }
    }
}
