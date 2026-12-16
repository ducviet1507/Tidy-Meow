using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TidyMeow.Input
{
    public interface IPointerInput
    {
        event Action<Vector2> Tapped;
        /// <summary>Screen delta of a one-finger drag.</summary>
        event Action<Vector2> Dragged;
        /// <summary>Zoom factor and screen pivot (pinch or mouse wheel).</summary>
        event Action<float, Vector2> Zoomed;
        bool Enabled { get; set; }
    }

    /// <summary>
    /// Touch + mouse input with a drag threshold, so panning never counts as a tap.
    /// Uses the legacy Input Manager (project setting).
    /// </summary>
    public class PointerInput : MonoBehaviour, IPointerInput
    {
        [SerializeField] private float _dragThresholdDp = 12f;
        [SerializeField] private float _wheelZoomStep = 0.1f;

        public event Action<Vector2> Tapped;
        public event Action<Vector2> Dragged;
        public event Action<float, Vector2> Zoomed;
        public bool Enabled { get; set; } = true;

        private Vector2 _downPos;
        private Vector2 _lastPos;
        private bool _pressed;
        private bool _dragging;
        private float _lastPinch;

        private float DragThreshold => _dragThresholdDp * Mathf.Max(1f, Screen.dpi / 160f);

        private void Update()
        {
            if (!Enabled)
            {
                _pressed = false;
                return;
            }

            if (UnityEngine.Input.touchCount >= 2) HandlePinch();
            else if (UnityEngine.Input.touchCount == 1) HandleTouch(UnityEngine.Input.GetTouch(0));
            else HandleMouse();
        }

        private void HandleTouch(Touch touch)
        {
            _lastPinch = 0f;
            switch (touch.phase)
            {
                case TouchPhase.Began: Press(touch.position, touch.fingerId); break;
                case TouchPhase.Moved:
                case TouchPhase.Stationary: Move(touch.position); break;
                case TouchPhase.Ended: Release(touch.position); break;
                case TouchPhase.Canceled: _pressed = false; break;
            }
        }

        private void HandleMouse()
        {
            if (UnityEngine.Input.GetMouseButtonDown(0)) Press(UnityEngine.Input.mousePosition, -1);
            else if (UnityEngine.Input.GetMouseButton(0)) Move(UnityEngine.Input.mousePosition);
            else if (UnityEngine.Input.GetMouseButtonUp(0)) Release(UnityEngine.Input.mousePosition);

            float wheel = UnityEngine.Input.mouseScrollDelta.y;
            if (Mathf.Abs(wheel) > 0.01f) Zoomed?.Invoke(1f + wheel * _wheelZoomStep, UnityEngine.Input.mousePosition);
        }

        // A second finger cancels any pending tap.
        private void HandlePinch()
        {
            _pressed = false;
            var a = UnityEngine.Input.GetTouch(0).position;
            var b = UnityEngine.Input.GetTouch(1).position;
            float distance = Vector2.Distance(a, b);
            if (_lastPinch > 0f && distance > 0f) Zoomed?.Invoke(distance / _lastPinch, (a + b) * 0.5f);
            _lastPinch = distance;
        }

        private void Press(Vector2 pos, int pointerId)
        {
            _pressed = !IsOverUi(pointerId);
            _dragging = false;
            _downPos = _lastPos = pos;
        }

        private void Move(Vector2 pos)
        {
            if (!_pressed) return;
            if (!_dragging && (pos - _downPos).magnitude > DragThreshold) _dragging = true;
            if (_dragging) Dragged?.Invoke(pos - _lastPos);
            _lastPos = pos;
        }

        private void Release(Vector2 pos)
        {
            if (_pressed && !_dragging) Tapped?.Invoke(pos);
            _pressed = false;
        }

        private static bool IsOverUi(int pointerId) =>
            EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(pointerId);
    }
}
