using UnityEngine;

namespace PortfolioBaseball.Data
{
    public enum PitchType
    {
        FourSeam,
        Slider,
        ChangeUp,
        Curve
    }

    [CreateAssetMenu(menuName = "Portfolio Baseball/Pitch Definition")]
    public sealed class PitchDefinition : ScriptableObject
    {
        [field: SerializeField] public PitchType Type { get; private set; }
        [field: SerializeField, Range(15f, 50f)] public float Speed { get; private set; } = 38f;
        [field: SerializeField] public Vector2 Break { get; private set; }
        [field: SerializeField, Range(0f, 1f)] public float Control { get; private set; } = .8f;

        public void Configure(PitchType type, float speed, Vector2 breakAmount, float control)
        {
            Type = type;
            Speed = Mathf.Clamp(speed, 15f, 50f);
            Break = breakAmount;
            Control = Mathf.Clamp01(control);
        }
    }
}
