using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    public enum BaseballGroundSurfaceKind
    {
        Grass,
        Dirt,
        Mound,
        Base,
        HomePlate
    }

    /// <summary>
    /// Only colliders with this marker can establish the first ground contact
    /// used for fair/foul. Players, walls, stands and decorative colliders
    /// cannot accidentally become a "landing".
    /// </summary>
    public sealed class BaseballGroundSurface : MonoBehaviour
    {
        [SerializeField]
        private BaseballGroundSurfaceKind kind;

        public BaseballGroundSurfaceKind Kind =>
            kind;

        public void Configure(
            BaseballGroundSurfaceKind surfaceKind)
        {
            kind = surfaceKind;
        }
    }
}
