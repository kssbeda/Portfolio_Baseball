using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    public sealed class GameplayViewOverlay : MonoBehaviour
    {
        [SerializeField] private GameObject offenseOverlay;
        [SerializeField] private GameObject defenseOverlay;

        public void ShowOffense()
        {
            if (offenseOverlay != null)
                offenseOverlay.SetActive(true);

            if (defenseOverlay != null)
                defenseOverlay.SetActive(false);
        }

        public void ShowDefense()
        {
            if (offenseOverlay != null)
                offenseOverlay.SetActive(false);

            if (defenseOverlay != null)
                defenseOverlay.SetActive(true);
        }
    }
}
