using System;
using DG.Tweening;
using TidyMeow.Data;
using UnityEngine;

namespace TidyMeow.View
{
    /// <summary>
    /// End-of-level dialog rebuilt on the original LevelLoseDialog / LevelWinDialog layout (camera size 5):
    /// full-screen blackout, no card; extruded header on top, big glowing icon, one description line,
    /// one green primary button. Only controls that work are shown (no close button: there is no home screen yet).
    /// </summary>
    public class ResultPanel : MonoBehaviour
    {
        private const int BaseOrder = 6000;
        private static readonly Vector2 HeaderBox = new Vector2(4.6f, 1.3f);
        private static readonly Vector2 InfoBox = new Vector2(4.4f, 0.6f);

        private GameTheme _theme;
        private Camera _camera;
        private Transform _content;
        private SpriteButton _button;
        private Sequence _show;
        private Tween _idle;

        public event Action Retry;

        public void Init(GameTheme theme, Camera camera)
        {
            _theme = theme;
            _camera = camera;
            gameObject.SetActive(false);
        }

        public void Show(bool won, int shipped, int total)
        {
            Clear();
            transform.position = new Vector3(_camera.transform.position.x, _camera.transform.position.y, 0f);
            gameObject.SetActive(true);

            var blackout = CreateBlackout();
            _content = new GameObject("Content").transform;
            _content.SetParent(transform, false);

            if (won) BuildWin(shipped, total);
            else BuildLose();

            _button.Interactable = false;
            _button.Clicked += () => Retry?.Invoke();

            var color = blackout.color;
            blackout.color = new Color(color.r, color.g, color.b, 0f);
            _content.localScale = Vector3.one * 0.7f;
            _show = DOTween.Sequence()
                .Join(DOTween.To(() => blackout.color, c => blackout.color = c, color, 0.2f))
                .Join(_content.DOScale(1f, 0.35f).SetEase(Ease.OutBack))
                .OnComplete(() => _button.Interactable = true);
        }

        // LevelLoseDialog: header y ~3.25, icon y 1.37 (glow scale 2.95), text y -1.01, button y -2.54 at scale 1.11.
        private void BuildLose()
        {
            TextFactory.CreateHeader("Header", _content, _theme, _theme.BlueHeader, "Shelf is full!",
                new Vector3(0f, 3.25f, 0f), HeaderBox, 6.3f, BaseOrder + 10);
            var icon = CreateIcon(new Vector3(0f, 1.37f, 0f), 2.95f, _theme.LoseGlowColor);
            CreateSprite("Image", icon, _theme.LoseIcon, Vector3.zero, 1f, BaseOrder + 3);
            CreateInfo("No room left for more items", -1.01f);
            CreateButton("Try Again", new Vector3(0f, -2.54f, 0f), 1.11f);
        }

        // LevelWinDialog: header y ~3.33, reward y 0.59 (glow ~2.96), button y -2.74.
        private void BuildWin(int shipped, int total)
        {
            TextFactory.CreateHeader("Header", _content, _theme, _theme.OrangeHeader, "PERFECT!",
                new Vector3(0f, 3.33f, 0f), HeaderBox, 8f, BaseOrder + 10);
            var icon = CreateIcon(new Vector3(0f, 0.75f, 0f), 2.96f, _theme.WinGlowColor);
            CreateShippedBox(icon);
            CreateInfo(total > 0 ? $"All {total} boxes shipped!" : "All boxes shipped!", -1.01f);
            CreateButton("Continue", new Vector3(0f, -2.74f, 0f), 1.05f);
        }

        private SpriteRenderer CreateBlackout()
        {
            float height = _camera.orthographicSize * 2f + 1f;
            float width = height * Mathf.Max(1f, _camera.aspect) + 1f;
            var sr = CreateSprite("Blackout", transform, _theme.Pixel, Vector3.zero, 1f, BaseOrder);
            sr.color = _theme.BlackoutColor;
            var size = _theme.Pixel != null ? (Vector2)_theme.Pixel.bounds.size : Vector2.one;
            sr.transform.localScale = new Vector3(width / size.x, height / size.y, 1f);
            return sr;
        }

        /// <summary>Icon root with the original soft glow behind it, slowly breathing.</summary>
        private Transform CreateIcon(Vector3 pos, float glowScale, Color glowColor)
        {
            var root = new GameObject("Icon").transform;
            root.SetParent(_content, false);
            root.localPosition = pos;
            var glow = CreateSprite("Glow", root, _theme.DialogGlow, Vector3.zero, glowScale, BaseOrder + 1);
            glow.color = glowColor;
            _idle = glow.transform.DOScale(glowScale * 1.08f, 1.2f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
            return root;
        }

        // Closed blue box (body + lid halves), the thing the player just shipped.
        private void CreateShippedBox(Transform parent)
        {
            var box = new GameObject("ShippedBox").transform;
            box.SetParent(parent, false);
            box.localScale = Vector3.one * 1.5f;
            foreach (var flip in new[] { false, true })
            {
                CreateSprite("Body", box, _theme.BoxHalf, Vector3.zero, 1f, BaseOrder + 3).flipX = flip;
                CreateSprite("Lid", box, _theme.BoxCoverHalf, new Vector3(0f, 0.345f, 0f), 1f, BaseOrder + 4).flipX = flip;
            }
        }

        private void CreateInfo(string text, float y) =>
            TextFactory.CreateTmp("Info", _content, _theme.DisplayFont, _theme.InfoTextMaterial, text,
                new Vector3(0f, y, 0f), InfoBox, 3.75f, Color.white, BaseOrder + 10);

        private void CreateButton(string label, Vector3 pos, float scale)
        {
            _button = SpriteButton.CreateGreen("Button", _content, _theme, label, 2.28f, BaseOrder + 20);
            _button.transform.localPosition = pos;
            _button.transform.localScale = Vector3.one * scale;
        }

        private static SpriteRenderer CreateSprite(string name, Transform parent, Sprite sprite, Vector3 pos, float scale, int order)
        {
            var sr = new GameObject(name).AddComponent<SpriteRenderer>();
            sr.transform.SetParent(parent, false);
            sr.transform.localPosition = pos;
            sr.transform.localScale = Vector3.one * scale;
            sr.sprite = sprite;
            sr.sortingOrder = order;
            return sr;
        }

        private void Clear()
        {
            _show?.Kill();
            _idle?.Kill();
            for (int i = transform.childCount - 1; i >= 0; i--) Destroy(transform.GetChild(i).gameObject);
        }

        private void OnDestroy()
        {
            _show?.Kill();
            _idle?.Kill();
        }
    }
}
