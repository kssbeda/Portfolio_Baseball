using UnityEngine;
using UnityEngine.UI;

namespace PortfolioBaseball.Gameplay
{
    /// <summary>
    /// Small visibility aid that follows the real pitched Baseball.
    /// It is only visible while PitchController owns an active pitch.
    /// </summary>
    public sealed class PitchBallIndicator : MonoBehaviour
    {
        private PitchController _pitcher;
        private Camera _camera;
        private RectTransform _canvasRect;
        private RectTransform _indicator;
        private Image _image;

        public void Configure(
            PitchController pitcher,
            Camera camera,
            RectTransform canvasRect,
            RectTransform indicator)
        {
            _pitcher = pitcher;
            _camera = camera;
            _canvasRect = canvasRect;
            _indicator = indicator;
            _image = indicator != null ? indicator.GetComponent<Image>() : null;

            SetVisible(false);
        }

        private void LateUpdate()
        {
            Baseball ball = _pitcher != null ? _pitcher.ActiveBall : null;
            if (ball == null || _camera == null || _indicator == null)
            {
                SetVisible(false);
                return;
            }

            Vector3 screen = _camera.WorldToScreenPoint(ball.transform.position);
            if (screen.z <= 0f)
            {
                SetVisible(false);
                return;
            }

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _canvasRect,
                    screen,
                    null,
                    out Vector2 local))
            {
                SetVisible(false);
                return;
            }

            _indicator.anchoredPosition = local;

            // The real ball becomes visually larger as it approaches.
            float distance = Vector3.Distance(
                _camera.transform.position,
                ball.transform.position);

            float size = Mathf.Lerp(42f, 18f, Mathf.InverseLerp(2f, 22f, distance));
            _indicator.sizeDelta = Vector2.one * size;
            SetVisible(true);
        }

        private void SetVisible(bool visible)
        {
            if (_image != null)
                _image.enabled = visible;
        }
    }
}
