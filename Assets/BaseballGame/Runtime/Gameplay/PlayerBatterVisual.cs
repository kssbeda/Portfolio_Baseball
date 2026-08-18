using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    public sealed class PlayerBatterVisual : MonoBehaviour
    {
        [SerializeField] private GameObject visualRoot;

        public void SetVisible(bool visible)
        {
            if (visualRoot != null)
                visualRoot.SetActive(visible);
        }
    }
}
