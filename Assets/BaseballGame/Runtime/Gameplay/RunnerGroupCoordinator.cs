using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    /// <summary>
    /// Phase 4 multi-runner visual coordinator.
    /// MatchModel remains the authoritative source of base occupancy.
    /// </summary>
    public sealed class RunnerGroupCoordinator : MonoBehaviour
    {
        [SerializeField] private BaseRunner[] runners;
        [SerializeField] private Transform home;
        [SerializeField] private Transform first;
        [SerializeField] private Transform second;
        [SerializeField] private Transform third;

        private readonly bool[] _inUse = new bool[4];

        public void SyncFromBaseMask(int baseMask)
        {
            for (int i = 0; i < _inUse.Length; i++)
                _inUse[i] = false;

            int nextRunner = 0;

            if ((baseMask & 0b001) != 0)
                PlaceRunner(ref nextRunner, BaseId.First, first.position);

            if ((baseMask & 0b010) != 0)
                PlaceRunner(ref nextRunner, BaseId.Second, second.position);

            if ((baseMask & 0b100) != 0)
                PlaceRunner(ref nextRunner, BaseId.Third, third.position);

            for (int i = nextRunner; i < runners.Length; i++)
            {
                runners[i].gameObject.SetActive(false);
                _inUse[i] = false;
            }
        }

        public BaseRunner RentBatterRunner()
        {
            for (int i = 0; i < runners.Length; i++)
            {
                if (_inUse[i])
                    continue;

                _inUse[i] = true;
                BaseRunner runner = runners[i];
                runner.gameObject.SetActive(true);
                runner.ResetRunner(
                    home.position,
                    home.rotation);
                return runner;
            }

            return null;
        }

        private void PlaceRunner(ref int index, BaseId baseId, Vector3 position)
        {
            if (index >= runners.Length)
                return;

            BaseRunner runner = runners[index];
            runner.gameObject.SetActive(true);
            runner.transform.position = position;
            runner.MarkSafe(baseId);
            _inUse[index] = true;
            index++;
        }
    }
}
