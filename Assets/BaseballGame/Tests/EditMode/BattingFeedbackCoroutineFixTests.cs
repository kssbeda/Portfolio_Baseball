using NUnit.Framework;
using PortfolioBaseball.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace PortfolioBaseball.Tests
{
    public sealed class BattingFeedbackCoroutineFixTests
    {
        [Test]
        public void Configure_DoesNotDeactivatePresenterObject()
        {
            GameObject root =
                new GameObject(
                    "Feedback",
                    typeof(RectTransform),
                    typeof(CanvasGroup));

            GameObject qualityObject =
                new GameObject("Quality");

            GameObject detailObject =
                new GameObject("Detail");

            GameObject playObject =
                new GameObject("Play");

            try
            {
                qualityObject.transform.SetParent(root.transform);
                detailObject.transform.SetParent(root.transform);
                playObject.transform.SetParent(root.transform);

                Text quality =
                    qualityObject.AddComponent<Text>();

                Text detail =
                    detailObject.AddComponent<Text>();

                Text play =
                    playObject.AddComponent<Text>();

                BattingFeedbackPresenter presenter =
                    root.AddComponent<
                        BattingFeedbackPresenter>();

                presenter.Configure(
                    root.GetComponent<CanvasGroup>(),
                    quality,
                    detail,
                    play);

                Assert.IsTrue(
                    root.activeSelf);

                Assert.AreEqual(
                    0f,
                    root.GetComponent<CanvasGroup>()
                        .alpha);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }
    }
}
