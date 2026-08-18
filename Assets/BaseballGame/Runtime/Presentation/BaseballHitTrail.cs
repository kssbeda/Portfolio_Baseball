using UnityEngine;

namespace PortfolioBaseball.Presentation
{
    [DisallowMultipleComponent]
    public sealed class BaseballHitTrail : MonoBehaviour
    {
        private TrailRenderer _trail;

        private void Awake()
        {
            EnsureTrail();
            SetActive(false);
        }

        public void Play(
            PortfolioBaseball.Gameplay.ContactQuality quality)
        {
            EnsureTrail();

            _trail.time =
                quality switch
                {
                    PortfolioBaseball.Gameplay.ContactQuality.Perfect => .22f,
                    PortfolioBaseball.Gameplay.ContactQuality.Normal => .17f,
                    PortfolioBaseball.Gameplay.ContactQuality.Weak => .11f,
                    _ => .08f
                };

            _trail.startWidth =
                quality switch
                {
                    PortfolioBaseball.Gameplay.ContactQuality.Perfect => .12f,
                    PortfolioBaseball.Gameplay.ContactQuality.Normal => .09f,
                    _ => .065f
                };

            _trail.endWidth = 0f;
            _trail.Clear();
            SetActive(true);
        }

        public void StopTrail()
        {
            if (_trail == null)
                return;

            _trail.Clear();
            SetActive(false);
        }

        private void EnsureTrail()
        {
            if (_trail != null)
                return;

            _trail =
                GetComponent<TrailRenderer>();

            if (_trail == null)
                _trail =
                    gameObject.AddComponent<TrailRenderer>();

            _trail.autodestruct = false;
            _trail.emitting = false;
            _trail.minVertexDistance = .04f;
            _trail.shadowCastingMode =
                UnityEngine.Rendering.ShadowCastingMode.Off;
            _trail.receiveShadows = false;
            _trail.alignment =
                LineAlignment.View;

            Shader shader =
                Shader.Find("Sprites/Default");

            if (shader == null)
            {
                shader =
                    Shader.Find(
                        "Universal Render Pipeline/Unlit");
            }

            if (shader != null)
            {
                Material material =
                    new Material(shader);

                material.name =
                    "Runtime_BaseballTrail";

                material.color =
                    new Color(
                        1f,
                        .96f,
                        .72f,
                        .82f);

                _trail.material =
                    material;
            }
        }

        private void SetActive(
            bool active)
        {
            if (_trail != null)
                _trail.emitting = active;
        }
    }
}
