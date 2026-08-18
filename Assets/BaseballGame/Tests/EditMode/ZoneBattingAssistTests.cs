using NUnit.Framework;
using PortfolioBaseball.Gameplay;
using UnityEngine;

namespace PortfolioBaseball.Tests
{
    public sealed class ZoneBattingAssistTests
    {
        [Test]
        public void SelectZone_ClampsToNineZones()
        {
            GameObject go = new GameObject("Batter");
            try
            {
                BattingController batter =
                    go.AddComponent<BattingController>();

                batter.SelectZone(99);
                Assert.AreEqual(8, batter.SelectedZone);

                batter.SelectZone(-4);
                Assert.AreEqual(0, batter.SelectedZone);

                batter.SelectZone(4);
                Assert.AreEqual(4, batter.SelectedZone);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }
    }
}
