using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    public sealed class OpponentBatterVisual : MonoBehaviour
    {
        [SerializeField] private GameObject visualRoot;

        public void SetVisible(bool visible)
        {
            if (visualRoot != null)
                visualRoot.SetActive(visible);
            else
                gameObject.SetActive(visible);
        }
    }
}
