using UnityEngine;

namespace WildForge.Input
{
    /// <summary>
    /// Lightweight touch adapter for the first Android prototype.
    /// It intentionally has no UI-package dependency; production UI will replace its debug overlay.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class MobileTouchControls : MonoBehaviour
    {
        public static Vector2 Move { get; private set; }
        public static Vector2 LookDelta { get; private set; }
        public static bool JumpPressed { get; private set; }
        public static bool InteractPressed { get; private set; }
        public static bool CameraTogglePressed { get; private set; }

        [Range(50f, 180f)] public float joystickRadius = 105f;
        [Range(0.05f, 1f)] public float lookSensitivity = 0.18f;
        [Range(0.05f, 0.5f)] public float buttonWidthRatio = 0.19f;
        private int _moveFinger = -1;
        private int _lookFinger = -1;
        private Vector2 _moveOrigin;
        private Vector2 _lookPrevious;
        private Vector2 _moveScreen;
        private Vector2 _lookScreen;
        private bool _showOverlay = true;

        private void Update()
        {
            Move = Vector2.zero;
            LookDelta = Vector2.zero;
            JumpPressed = false;
            InteractPressed = false;
            CameraTogglePressed = false;

            if (!Application.isMobilePlatform)
            {
                _moveFinger = -1;
                _lookFinger = -1;
                return;
            }

            for (var i = 0; i < UnityEngine.Input.touchCount; i++)
            {
                var touch = UnityEngine.Input.GetTouch(i);
                var point = new Vector2(touch.position.x, Screen.height - touch.position.y);

                if (touch.phase == TouchPhase.Began)
                {
                    if (IsButton(point, ButtonKind.Jump)) { JumpPressed = true; continue; }
                    if (IsButton(point, ButtonKind.Interact)) { InteractPressed = true; continue; }
                    if (IsButton(point, ButtonKind.Camera)) { CameraTogglePressed = true; continue; }

                    if (point.x < Screen.width * 0.48f && _moveFinger == -1)
                    {
                        _moveFinger = touch.fingerId;
                        _moveOrigin = point;
                        _moveScreen = point;
                    }
                    else if (_lookFinger == -1)
                    {
                        _lookFinger = touch.fingerId;
                        _lookPrevious = point;
                        _lookScreen = point;
                    }
                }

                if (touch.fingerId == _moveFinger)
                {
                    if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                    {
                        _moveFinger = -1;
                        Move = Vector2.zero;
                    }
                    else
                    {
                        _moveScreen = point;
                        var delta = point - _moveOrigin;
                        Move = Vector2.ClampMagnitude(delta / joystickRadius, 1f);
                    }
                }

                if (touch.fingerId == _lookFinger)
                {
                    if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                    {
                        _lookFinger = -1;
                    }
                    else
                    {
                        LookDelta += (point - _lookPrevious) * lookSensitivity;
                        _lookPrevious = point;
                        _lookScreen = point;
                    }
                }
            }
        }

        private enum ButtonKind { Jump, Interact, Camera }

        private bool IsButton(Vector2 point, ButtonKind kind)
        {
            var width = Screen.width * buttonWidthRatio;
            var height = width * 0.72f;
            var x = Screen.width - width - 22f;
            var y = Screen.height - 34f - height;
            if (kind == ButtonKind.Jump) return new Rect(x, y - height - 12f, width, height).Contains(point);
            if (kind == ButtonKind.Interact) return new Rect(x - width - 12f, y, width, height).Contains(point);
            return new Rect(x - width - 12f, y - height - 12f, width, height).Contains(point);
        }

        private void OnGUI()
        {
            if (!Application.isMobilePlatform || !_showOverlay) return;
            var oldColor = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, 0.32f);
            var center = _moveFinger == -1 ? new Vector2(145f, Screen.height - 165f) : _moveOrigin;
            GUI.Box(new Rect(center.x - joystickRadius, center.y - joystickRadius, joystickRadius * 2f, joystickRadius * 2f), "");
            var knob = _moveFinger == -1 ? center : _moveScreen;
            GUI.Box(new Rect(knob.x - 30f, knob.y - 30f, 60f, 60f), "");
            DrawButton(ButtonKind.Jump, "JUMP");
            DrawButton(ButtonKind.Interact, "USE");
            DrawButton(ButtonKind.Camera, "VIEW");
            GUI.color = oldColor;
        }

        private void DrawButton(ButtonKind kind, string label)
        {
            var width = Screen.width * buttonWidthRatio;
            var height = width * 0.72f;
            var x = Screen.width - width - 22f;
            var y = Screen.height - 34f - height;
            if (kind == ButtonKind.Jump) y -= height + 12f;
            else if (kind == ButtonKind.Interact) x -= width + 12f;
            else { x -= width + 12f; y -= height + 12f; }
            GUI.Box(new Rect(x, y, width, height), label);
        }
    }
}