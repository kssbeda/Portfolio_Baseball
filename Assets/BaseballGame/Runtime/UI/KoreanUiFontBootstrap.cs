using UnityEngine;
using UnityEngine.UI;

namespace PortfolioBaseball.Gameplay
{
    /// <summary>
    /// Applies a dynamic OS font to all legacy UI.Text labels.
    /// No TMP Essential Resources are required.
    /// </summary>
    public sealed class KoreanUiFontBootstrap : MonoBehaviour
    {
        private static readonly string[] PreferredFonts =
        {
            "Malgun Gothic",
            "Noto Sans CJK KR",
            "Noto Sans KR",
            "Apple SD Gothic Neo",
            "Arial Unicode MS"
        };

        private Font _runtimeFont;

        private void Awake()
        {
            _runtimeFont = Font.CreateDynamicFontFromOSFont(PreferredFonts, 32);

            if (_runtimeFont == null)
            {
                Debug.LogWarning(
                    "한글 시스템 폰트를 찾지 못했습니다. 기본 UI 폰트를 사용합니다.");
                return;
            }

            Text[] labels = GetComponentsInChildren<Text>(true);

            for (int i = 0; i < labels.Length; i++)
                labels[i].font = _runtimeFont;
        }
    }
}
