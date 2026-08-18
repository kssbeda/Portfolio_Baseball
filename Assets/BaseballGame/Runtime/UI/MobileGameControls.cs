using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    public sealed class MobileGameControls : MonoBehaviour
    {
        [SerializeField] private GameTurnController turnController;

        public void Ready()
        {
            turnController?.Ready();
        }

        public void Swing()
        {
            turnController?.Swing();
        }

        public void ToggleTurn()
        {
            turnController?.ToggleTurn();
        }
    }
}
