using UnityEngine;

namespace PortfolioBaseball.Presentation
{
    [CreateAssetMenu(menuName = "Portfolio Baseball/Character Visual Profile")]
    public sealed class CharacterVisualProfile : ScriptableObject
    {
        [SerializeField] private CharacterVisualStyle style;
        [SerializeField] private GameObject customPrefab;

        [Header("Blocky proportions")]
        [SerializeField] private Vector3 headScale = new(0.72f, 0.72f, 0.72f);
        [SerializeField] private Vector3 bodyScale = new(0.82f, 1.0f, 0.45f);
        [SerializeField] private Vector3 armScale = new(0.26f, 0.92f, 0.26f);
        [SerializeField] private Vector3 legScale = new(0.30f, 0.92f, 0.30f);

        [Header("Simple palette")]
        [SerializeField] private Color skinColor = new(0.84f, 0.66f, 0.50f);
        [SerializeField] private Color uniformColor = new(0.15f, 0.28f, 0.65f);
        [SerializeField] private Color pantsColor = new(0.90f, 0.90f, 0.92f);
        [SerializeField] private Color capColor = new(0.12f, 0.18f, 0.38f);

        public CharacterVisualStyle Style => style;
        public GameObject CustomPrefab => customPrefab;
        public Vector3 HeadScale => headScale;
        public Vector3 BodyScale => bodyScale;
        public Vector3 ArmScale => armScale;
        public Vector3 LegScale => legScale;
        public Color SkinColor => skinColor;
        public Color UniformColor => uniformColor;
        public Color PantsColor => pantsColor;
        public Color CapColor => capColor;
    }
}
