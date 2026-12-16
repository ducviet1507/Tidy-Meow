using System;
using TidyMeow.Data;
using TMPro;
using UnityEngine;

namespace TidyMeow.View
{
    /// <summary>
    /// World-space button like the original "PlayButton" (background + frame + face, mirrored halves).
    /// Its face sits under a press-down transform that shrinks while held; click = release inside.
    /// Reads the legacy Input Manager, same as PointerInput.
    /// </summary>
    public class SpriteButton : MonoBehaviour
    {
        private const float PressedScale = 0.94f;

        private Transform _press;
        private Vector2 _halfSize;
        private Camera _camera;
        private bool _pressed;

        public event Action Clicked;
        public bool Interactable { get; set; } = true;

        /// <summary>Green pill, faceWidth = full width of the face in local units (original: 2.28).</summary>
        public static SpriteButton CreateGreen(string name, Transform parent, GameTheme theme, string label, float faceWidth, int order)
        {
            var button = new GameObject(name).AddComponent<SpriteButton>();
            button.transform.SetParent(parent, false);

            // Original sizes per half: background 1.15 x 0.95, frame 1.24 x 1.19, face 1.14 x 0.97 (face width 2.28).
            float k = faceWidth / 2.28f;
            CreateHalves("Background", button.transform, theme.ButtonBackground, new Vector2(1.15f * k, 0.95f), new Vector3(0f, 0.02f, 0f), order);
            CreateHalves("Frame", button.transform, theme.ButtonFrame, new Vector2(1.24f * k, 1.19f), Vector3.zero, order + 1);

            button._press = new GameObject("PressDownTransform").transform;
            button._press.SetParent(button.transform, false);
            CreateHalves("Face", button._press, theme.ButtonGreen, new Vector2(1.14f * k, 0.97f), new Vector3(0f, 0.02f, 0f), order + 2);
            TextFactory.CreateTmp("Label", button._press, theme.DisplayFont, theme.GreenButtonTextMaterial, label,
                new Vector3(0f, 0.04f, 0f), new Vector2(2.0f * k, 0.7f), 4.2f, Color.white, order + 3);

            button._halfSize = new Vector2(1.24f * k, 0.6f);
            return button;
        }

        private static void CreateHalves(string name, Transform parent, Sprite sprite, Vector2 halfSize, Vector3 pos, int order)
        {
            foreach (var flip in new[] { false, true })
            {
                var sr = new GameObject(name + (flip ? "Right" : "Left")).AddComponent<SpriteRenderer>();
                sr.transform.SetParent(parent, false);
                sr.transform.localPosition = pos;
                sr.sprite = sprite;
                sr.drawMode = SpriteDrawMode.Sliced;
                sr.size = halfSize;
                sr.flipX = flip;
                sr.sortingOrder = order;
            }
        }

        private void Update()
        {
            if (!Interactable) return;
            if (_camera == null) _camera = Camera.main;
            if (_camera == null) return;

            bool down, up;
            Vector2 screen;
            if (UnityEngine.Input.touchCount > 0)
            {
                var touch = UnityEngine.Input.GetTouch(0);
                screen = touch.position;
                down = touch.phase == TouchPhase.Began;
                up = touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled;
            }
            else
            {
                screen = UnityEngine.Input.mousePosition;
                down = UnityEngine.Input.GetMouseButtonDown(0);
                up = UnityEngine.Input.GetMouseButtonUp(0);
            }

            bool inside = Contains(screen);
            if (down && inside) SetPressed(true);
            if (_pressed && !up) _press.localScale = Vector3.one * (inside ? PressedScale : 1f);
            if (up && _pressed)
            {
                SetPressed(false);
                if (inside) Clicked?.Invoke();
            }
        }

        private bool Contains(Vector2 screen)
        {
            Vector2 local = transform.InverseTransformPoint(_camera.ScreenToWorldPoint(screen));
            return Mathf.Abs(local.x) <= _halfSize.x && Mathf.Abs(local.y) <= _halfSize.y;
        }

        private void SetPressed(bool pressed)
        {
            _pressed = pressed;
            _press.localScale = Vector3.one * (pressed ? PressedScale : 1f);
        }
    }
}
