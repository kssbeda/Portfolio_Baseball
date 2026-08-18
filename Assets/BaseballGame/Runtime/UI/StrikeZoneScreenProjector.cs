using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    /// <summary>
    /// Keeps a screen-space RectTransform aligned with the real 3D strike zone.
    /// The rectangle therefore represents the same target area used by PitchController.
    /// </summary>
    public sealed class StrikeZoneScreenProjector : MonoBehaviour
    {
        private Camera _camera;
        private RectTransform _canvasRect;
        private RectTransform _zoneRect;
        private Transform _worldCenter;
        private float _halfWidth;
        private float _halfHeight;

        public void Configure(
            Camera camera,
            RectTransform canvasRect,
            RectTransform zoneRect,
            Transform worldCenter,
            float halfWidth,
            float halfHeight)
        {
            _camera = camera;
            _canvasRect = canvasRect;
            _zoneRect = zoneRect;
            _worldCenter = worldCenter;
            _halfWidth = halfWidth;
            _halfHeight = halfHeight;

            Refresh();
        }

        private void LateUpdate() => Refresh();

        private void Refresh()
        {
            if (_camera == null ||
                _canvasRect == null ||
                _zoneRect == null ||
                _worldCenter == null)
                return;

            Vector3 center = _worldCenter.position;

            Vector3 worldLeft = center + Vector3.left * _halfWidth;
            Vector3 worldRight = center + Vector3.right * _halfWidth;
            Vector3 worldBottom = center + Vector3.down * _halfHeight;
            Vector3 worldTop = center + Vector3.up * _halfHeight;

            Vector3 screenCenter = _camera.WorldToScreenPoint(center);
            Vector3 screenLeft = _camera.WorldToScreenPoint(worldLeft);
            Vector3 screenRight = _camera.WorldToScreenPoint(worldRight);
            Vector3 screenBottom = _camera.WorldToScreenPoint(worldBottom);
            Vector3 screenTop = _camera.WorldToScreenPoint(worldTop);

            if (screenCenter.z <= 0f)
                return;

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _canvasRect,
                    screenCenter,
                    null,
                    out Vector2 localCenter))
                return;

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _canvasRect,
                    screenLeft,
                    null,
                    out Vector2 localLeft))
                return;

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _canvasRect,
                    screenRight,
                    null,
                    out Vector2 localRight))
                return;

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _canvasRect,
                    screenBottom,
                    null,
                    out Vector2 localBottom))
                return;

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _canvasRect,
                    screenTop,
                    null,
                    out Vector2 localTop))
                return;

            _zoneRect.anchoredPosition = localCenter;
            _zoneRect.sizeDelta = new Vector2(
                Mathf.Abs(localRight.x - localLeft.x),
                Mathf.Abs(localTop.y - localBottom.y));

            RefreshBorder("Top", true, 1f);
            RefreshBorder("Bottom", true, -1f);
            RefreshBorder("Left", false, -1f);
            RefreshBorder("Right", false, 1f);
        }

        private void RefreshBorder(string name, bool horizontal, float side)
        {
            Transform child = _zoneRect.Find(name);
            if (child == null)
                return;

            RectTransform rect = child as RectTransform;
            if (rect == null)
                return;

            const float thickness = 5f;

            if (horizontal)
            {
                rect.anchoredPosition = new Vector2(
                    0f,
                    side * _zoneRect.rect.height * .5f);
                rect.sizeDelta = new Vector2(
                    _zoneRect.rect.width + thickness,
                    thickness);
            }
            else
            {
                rect.anchoredPosition = new Vector2(
                    side * _zoneRect.rect.width * .5f,
                    0f);
                rect.sizeDelta = new Vector2(
                    thickness,
                    _zoneRect.rect.height);
            }
        }
    }
}
