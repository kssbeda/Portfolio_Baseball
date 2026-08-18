using UnityEngine;
using UnityEngine.UI;

namespace PortfolioBaseball.Gameplay
{
    public sealed class BaseDiamondHUD : MonoBehaviour
    {
        private Text _first;
        private Text _second;
        private Text _third;

        public void Configure(
            Text first,
            Text second,
            Text third)
        {
            _first = first;
            _second = second;
            _third = third;
            SetMask(0);
        }

        public void SetMask(int mask)
        {
            SetMarker(
                _first,
                (mask & 0b001) != 0);

            SetMarker(
                _second,
                (mask & 0b010) != 0);

            SetMarker(
                _third,
                (mask & 0b100) != 0);
        }

        private static void SetMarker(
            Text text,
            bool occupied)
        {
            if (text == null)
                return;

            text.text =
                occupied
                    ? "◆"
                    : "◇";

            text.color =
                occupied
                    ? new Color(1f, .83f, .15f, 1f)
                    : Color.white;
        }
    }
}
