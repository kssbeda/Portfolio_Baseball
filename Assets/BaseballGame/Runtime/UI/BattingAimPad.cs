using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PortfolioBaseball.Gameplay
{
    /// <summary>
    /// Mobile-friendly 3x3 batting selector.
    /// The player chooses an anticipated zone; BattingController applies
    /// a bounded assist instead of requiring pixel-perfect aiming.
    /// </summary>
    public sealed class BattingAimPad :
        MonoBehaviour,
        IPointerDownHandler,
        IDragHandler
    {
        private RectTransform _area;
        private RectTransform _cursor;
        private BattingController _batter;
        private Image[] _cells;

        public void Configure(
            RectTransform area,
            RectTransform cursor,
            BattingController batter)
        {
            _area = area;
            _cursor = cursor;
            _batter = batter;

            BuildGrid();
            SelectZone(4);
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
            if (_area == null)
                return;

            if (!RectTransformUtility
                .ScreenPointToLocalPointInRectangle(
                    _area,
                    eventData.position,
                    eventData.pressEventCamera,
                    out Vector2 local))
                return;

            Rect rect = _area.rect;

            float nx =
                Mathf.InverseLerp(
                    rect.xMin,
                    rect.xMax,
                    local.x);

            float ny =
                Mathf.InverseLerp(
                    rect.yMin,
                    rect.yMax,
                    local.y);

            int col =
                Mathf.Clamp(
                    Mathf.FloorToInt(nx * 3f),
                    0,
                    2);

            int rowFromBottom =
                Mathf.Clamp(
                    Mathf.FloorToInt(ny * 3f),
                    0,
                    2);

            int row =
                2 - rowFromBottom;

            SelectZone(
                row * 3 + col);
        }

        private void SelectZone(
            int zone)
        {
            zone = Mathf.Clamp(zone, 0, 8);
            _batter?.SelectZone(zone);

            if (_area != null &&
                _cursor != null)
            {
                int row = zone / 3;
                int col = zone % 3;

                Vector2 size =
                    _area.rect.size;

                _cursor.sizeDelta =
                    new Vector2(
                        size.x / 3f - 8f,
                        size.y / 3f - 8f);

                _cursor.anchoredPosition =
                    new Vector2(
                        (col - 1) *
                            size.x / 3f,
                        (1 - row) *
                            size.y / 3f);
            }

            RefreshCells(zone);
        }

        private void BuildGrid()
        {
            if (_area == null)
                return;

            _cells = new Image[9];

            for (int i = 0; i < 9; i++)
            {
                int row = i / 3;
                int col = i % 3;

                GameObject cell =
                    new GameObject(
                        $"Zone_{i + 1}",
                        typeof(RectTransform),
                        typeof(Image));

                cell.transform.SetParent(
                    _area,
                    false);

                RectTransform rect =
                    cell.GetComponent<RectTransform>();

                rect.anchorMin =
                    rect.anchorMax =
                        new Vector2(.5f, .5f);

                Vector2 size =
                    _area.rect.size;

                rect.sizeDelta =
                    new Vector2(
                        size.x / 3f - 3f,
                        size.y / 3f - 3f);

                rect.anchoredPosition =
                    new Vector2(
                        (col - 1) *
                            size.x / 3f,
                        (1 - row) *
                            size.y / 3f);

                Image image =
                    cell.GetComponent<Image>();

                image.color =
                    new Color(
                        1f,
                        1f,
                        1f,
                        .035f);

                image.raycastTarget = false;
                _cells[i] = image;
            }

            if (_cursor != null)
                _cursor.SetAsLastSibling();
        }

        private void RefreshCells(
            int selected)
        {
            if (_cells == null)
                return;

            for (int i = 0;
                 i < _cells.Length;
                 i++)
            {
                if (_cells[i] == null)
                    continue;

                _cells[i].color =
                    i == selected
                        ? new Color(
                            1f,
                            .25f,
                            .08f,
                            .20f)
                        : new Color(
                            1f,
                            1f,
                            1f,
                            .035f);
            }
        }
    }
}
