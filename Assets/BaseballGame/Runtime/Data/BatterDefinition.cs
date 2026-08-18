using UnityEngine;

namespace PortfolioBaseball.Data
{
    [CreateAssetMenu(menuName = "Portfolio Baseball/Batter Definition")]
    public sealed class BatterDefinition : ScriptableObject
    {
        [field: SerializeField, Range(0f, 100f)] public float Contact { get; private set; } = 70f;
        [field: SerializeField, Range(0f, 100f)] public float Power { get; private set; } = 65f;
        [field: SerializeField, Range(0f, 100f)] public float Discipline { get; private set; } = 60f;

        public void Configure(float contact, float power, float discipline)
        {
            Contact = Mathf.Clamp(contact, 0f, 100f);
            Power = Mathf.Clamp(power, 0f, 100f);
            Discipline = Mathf.Clamp(discipline, 0f, 100f);
        }
    }
}
