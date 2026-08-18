using UnityEngine;

namespace PortfolioBaseball.Presentation
{
    /// <summary>
    /// Lightweight voxel/block-inspired baseball character made only from cubes.
    /// It intentionally does not copy Minecraft textures, skins, proportions, or assets.
    /// </summary>
    public sealed class BlockyCharacterVisual : MonoBehaviour
    {
        [SerializeField] private Transform head;
        [SerializeField] private Transform body;
        [SerializeField] private Transform leftArm;
        [SerializeField] private Transform rightArm;
        [SerializeField] private Transform leftLeg;
        [SerializeField] private Transform rightLeg;
        [SerializeField] private Transform cap;

        private Renderer[] _skinRenderers;
        private Renderer[] _uniformRenderers;
        private Renderer[] _pantsRenderers;
        private Renderer[] _capRenderers;

        public void Configure(CharacterVisualProfile profile)
        {
            if (profile == null)
                return;

            head.localScale = profile.HeadScale;
            body.localScale = profile.BodyScale;
            leftArm.localScale = profile.ArmScale;
            rightArm.localScale = profile.ArmScale;
            leftLeg.localScale = profile.LegScale;
            rightLeg.localScale = profile.LegScale;

            ApplyColor(_skinRenderers, profile.SkinColor);
            ApplyColor(_uniformRenderers, profile.UniformColor);
            ApplyColor(_pantsRenderers, profile.PantsColor);
            ApplyColor(_capRenderers, profile.CapColor);
        }

        public void CacheRenderers()
        {
            _skinRenderers = new[]
            {
                head.GetComponent<Renderer>()
            };

            _uniformRenderers = new[]
            {
                body.GetComponent<Renderer>(),
                leftArm.GetComponent<Renderer>(),
                rightArm.GetComponent<Renderer>()
            };

            _pantsRenderers = new[]
            {
                leftLeg.GetComponent<Renderer>(),
                rightLeg.GetComponent<Renderer>()
            };

            _capRenderers = new[]
            {
                cap.GetComponent<Renderer>()
            };
        }

        private static void ApplyColor(Renderer[] renderers, Color color)
        {
            if (renderers == null)
                return;

            // MaterialPropertyBlock avoids creating unique material instances per character.
            var block = new MaterialPropertyBlock();

            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer target = renderers[i];
                if (target == null)
                    continue;

                target.GetPropertyBlock(block);
                block.SetColor("_BaseColor", color);
                block.SetColor("_Color", color); // Built-in/legacy fallback
                target.SetPropertyBlock(block);
            }
        }
    }
}
