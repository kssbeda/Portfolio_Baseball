using UnityEngine;
using UnityEngine.EventSystems;

namespace PortfolioBaseball.Gameplay
{
    public sealed class DefensePitchAimPad :
        MonoBehaviour,
        IPointerDownHandler,
        IDragHandler
    {
        private RectTransform _area;
        private RectTransform _cursor;
        private ReadyToPlayGameController _game;
        private PitchTargetingSystem _targeting;

        public void Configure(
            RectTransform area,
            RectTransform cursor,
            ReadyToPlayGameController game,
            PitchTargetingSystem targeting)
        {
            _area = area;
            _cursor = cursor;
            _game = game;
            _targeting = targeting;

            if (_targeting != null)
            {
                _game?.SetDefenseTarget(
                    _targeting.CurrentTarget);

                UpdateCursorFromWorld(
                    _targeting.CurrentTarget);
            }
        }

        public void OnPointerDown(
            PointerEventData eventData)
        {
            UpdateFromPointer(eventData);
        }

        public void OnDrag(
            PointerEventData eventData)
        {
            UpdateFromPointer(eventData);
        }

        private void UpdateFromPointer(
            PointerEventData eventData)
        {
            if (_targeting == null)
                return;

            if (!_targeting.TrySetTargetFromScreen(
                    eventData.position,
                    out Vector3 target))
                return;

            _game?.SetDefenseTarget(target);
            UpdateCursorFromWorld(target);
        }

        private void UpdateCursorFromWorld(
            Vector3 worldTarget)
        {
            if (_cursor == null ||
                _area == null ||
                _targeting == null ||
                _targeting.TargetCamera == null)
                return;

            Vector3 screen =
                _targeting.TargetCamera
                    .WorldToScreenPoint(
                        worldTarget);

            if (!RectTransformUtility
                    .ScreenPointToLocalPointInRectangle(
                        _area,
                        screen,
                        null,
                        out Vector2 local))
                return;

            _cursor.anchoredPosition = local;
        }
    }
}
