using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaRect : MonoBehaviour
    {
        private RectTransform _rect;
        private Rect _lastSafeArea;
        private Vector2Int _lastScreen;

        private void Awake()
        {
            _rect = GetComponent<RectTransform>();
            Apply();
        }

        private void Update()
        {
            Vector2Int screen =
                new Vector2Int(
                    Screen.width,
                    Screen.height);

            if (_lastSafeArea != Screen.safeArea ||
                _lastScreen != screen)
            {
                Apply();
            }
        }

        private void Apply()
        {
            if (_rect == null)
                _rect = GetComponent<RectTransform>();

            Rect safe =
                Screen.safeArea;

            float width =
                Mathf.Max(1f, Screen.width);

            float height =
                Mathf.Max(1f, Screen.height);

            Vector2 min =
                new Vector2(
                    safe.xMin / width,
                    safe.yMin / height);

            Vector2 max =
                new Vector2(
                    safe.xMax / width,
                    safe.yMax / height);

            _rect.anchorMin = min;
            _rect.anchorMax = max;
            _rect.offsetMin = Vector2.zero;
            _rect.offsetMax = Vector2.zero;

            _lastSafeArea = safe;
            _lastScreen =
                new Vector2Int(
                    Screen.width,
                    Screen.height);
        }
    }
}
