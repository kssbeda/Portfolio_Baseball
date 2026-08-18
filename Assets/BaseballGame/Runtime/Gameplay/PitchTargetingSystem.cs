using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    /// <summary>
    /// Converts the player's screen cursor directly into a world-space point
    /// on the strike-zone plane. This removes normalized-UI-to-world drift.
    /// </summary>
    public sealed class PitchTargetingSystem : MonoBehaviour
    {
        private Camera _camera;
        private Transform _zoneCenter;

        private float _halfWidth;
        private float _halfHeight;

        public Vector3 CurrentTarget { get; private set; }
        public Camera TargetCamera => _camera;

        public void Configure(
            Camera camera,
            Transform zoneCenter,
            float halfWidth,
            float halfHeight)
        {
            _camera = camera;
            _zoneCenter = zoneCenter;
            _halfWidth = Mathf.Max(.01f, halfWidth);
            _halfHeight = Mathf.Max(.01f, halfHeight);

            CurrentTarget =
                _zoneCenter != null
                    ? _zoneCenter.position
                    : Vector3.zero;
        }

        public bool TrySetTargetFromScreen(
            Vector2 screenPosition,
            out Vector3 target)
        {
            target = CurrentTarget;

            if (_camera == null || _zoneCenter == null)
                return false;

            Ray ray =
                _camera.ScreenPointToRay(screenPosition);

            // Pitch target plane is the vertical plate plane.
            Plane plane = new Plane(
                Vector3.forward,
                _zoneCenter.position);

            if (!plane.Raycast(ray, out float enter))
                return false;

            Vector3 raw = ray.GetPoint(enter);
            Vector3 center = _zoneCenter.position;

            raw.x = Mathf.Clamp(
                raw.x,
                center.x - _halfWidth,
                center.x + _halfWidth);

            raw.y = Mathf.Clamp(
                raw.y,
                center.y - _halfHeight,
                center.y + _halfHeight);

            raw.z = center.z;

            CurrentTarget = raw;
            target = raw;
            return true;
        }

        public Vector3 ClampTarget(Vector3 worldTarget)
        {
            if (_zoneCenter == null)
                return worldTarget;

            Vector3 center = _zoneCenter.position;

            worldTarget.x = Mathf.Clamp(
                worldTarget.x,
                center.x - _halfWidth,
                center.x + _halfWidth);

            worldTarget.y = Mathf.Clamp(
                worldTarget.y,
                center.y - _halfHeight,
                center.y + _halfHeight);

            worldTarget.z = center.z;
            return worldTarget;
        }
    }
}
