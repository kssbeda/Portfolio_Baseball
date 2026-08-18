using UnityEngine;
using UnityEngine.InputSystem;

namespace PortfolioBaseball.Gameplay
{
    public sealed class DemoKeyboardInput : MonoBehaviour
    {
        [SerializeField] private GameTurnController turnController;

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || turnController == null)
                return;

            if (keyboard.rKey.wasPressedThisFrame || keyboard.pKey.wasPressedThisFrame)
                turnController.Ready();

            if (keyboard.spaceKey.wasPressedThisFrame)
                turnController.Swing();

            if (keyboard.tKey.wasPressedThisFrame)
                turnController.ToggleTurn();
        }
    }
}
