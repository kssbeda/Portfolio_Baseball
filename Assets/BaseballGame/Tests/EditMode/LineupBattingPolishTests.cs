using NUnit.Framework;
using PortfolioBaseball.Gameplay;
using UnityEngine;

namespace PortfolioBaseball.Tests
{
    public sealed class LineupBattingPolishTests
    {
        [Test]
        public void NinePlayerLineup_ContainsBothHandedness_AndWraps()
        {
            GameObject root = new GameObject("Batter");
            GameObject box = new GameObject("BatterBox");
            GameObject bat = new GameObject("Bat");
            bat.transform.SetParent(root.transform);

            try
            {
                BattingLineupController lineup =
                    root.AddComponent<BattingLineupController>();

                lineup.Configure(
                    root,
                    box.transform,
                    bat.transform,
                    new Vector3(1.5f, 0f, 0f),
                    new Vector3(-1.5f, 0f, 0f),
                    Quaternion.identity,
                    Quaternion.Euler(0f, 180f, 0f));

                int left = 0;
                int right = 0;

                for (int order = 1;
                     order <= BattingLineupController.LineupSize;
                     order++)
                {
                    if (lineup.IsLeftHandedAtOrder(order))
                        left++;
                    else
                        right++;
                }

                Assert.Greater(left, 0);
                Assert.Greater(right, 0);
                Assert.AreEqual(1, lineup.CurrentOrder);

                for (int i = 0;
                     i < BattingLineupController.LineupSize;
                     i++)
                {
                    lineup.Advance();
                }

                Assert.AreEqual(1, lineup.CurrentOrder);
            }
            finally
            {
                Object.DestroyImmediate(root);
                Object.DestroyImmediate(box);
            }
        }
    }
}
