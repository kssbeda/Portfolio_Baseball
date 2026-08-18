using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    /// <summary>
    /// Presentation-only visibility control. Keeps the character GameObject,
    /// FielderAgent, transforms and gameplay logic active while hiding renderers.
    /// </summary>
    public sealed class ViewSelectiveCharacterVisibility : MonoBehaviour
    {
        private Renderer[] _renderers;

        private void Awake()
        {
            CacheRenderers();
        }

        public void SetVisible(bool visible)
        {
            if (_renderers == null ||
                _renderers.Length == 0)
            {
                CacheRenderers();
            }

            for (int i = 0;
                 i < _renderers.Length;
                 i++)
            {
                if (_renderers[i] != null)
                    _renderers[i].enabled = visible;
            }
        }

        private void CacheRenderers()
        {
            _renderers =
                GetComponentsInChildren<Renderer>(
                    true);
        }
    }
}
