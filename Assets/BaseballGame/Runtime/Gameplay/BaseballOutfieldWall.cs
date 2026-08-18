using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    /// <summary>
    /// Marks a collider as an outfield fence that should rebound live balls
    /// back toward the playable field.
    /// </summary>
    public sealed class BaseballOutfieldWall : MonoBehaviour
    {
        [SerializeField, Range(.2f, .9f)]
        private float rebound = .58f;

        [SerializeField, Range(.1f, 1f)]
        private float tangentialRetention = .82f;

        public float Rebound => rebound;
        public float TangentialRetention => tangentialRetention;
    }
}
