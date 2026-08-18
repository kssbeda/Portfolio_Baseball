using System.Collections;
using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    public sealed class BaseOccupancyVisualizer : MonoBehaviour
    {
        private GameObject _first;
        private GameObject _second;
        private GameObject _third;

        private Transform _home;
        private Transform _firstBase;
        private Transform _secondBase;
        private Transform _thirdBase;

        private Coroutine _advanceRoutine;
        private Material _playerUniform;
        private Material _opponentUniform;

        public void Configure(
            GameObject first,
            GameObject second,
            GameObject third,
            Transform home,
            Transform firstBase,
            Transform secondBase,
            Transform thirdBase,
            Material playerUniform,
            Material opponentUniform)
        {
            _first = first;
            _second = second;
            _third = third;
            _home = home;
            _firstBase = firstBase;
            _secondBase = secondBase;
            _thirdBase = thirdBase;
            _playerUniform = playerUniform;
            _opponentUniform = opponentUniform;
            SetMask(0);
        }

        public void SetOffenseTeam(
            bool playerOffense)
        {
            Material uniform =
                playerOffense
                    ? _playerUniform
                    : _opponentUniform;

            ApplyUniform(
                _first,
                uniform);

            ApplyUniform(
                _second,
                uniform);

            ApplyUniform(
                _third,
                uniform);
        }

        public void SetMask(int mask)
        {
            if (_advanceRoutine != null)
            {
                StopCoroutine(_advanceRoutine);
                _advanceRoutine = null;
            }

            SnapRunner(_first, _firstBase, (mask & 0b001) != 0);
            SnapRunner(_second, _secondBase, (mask & 0b010) != 0);
            SnapRunner(_third, _thirdBase, (mask & 0b100) != 0);
        }

        public void PreviewAdvance(
            int currentMask,
            int batterBases)
        {
            if (_advanceRoutine != null)
            {
                StopCoroutine(
                    _advanceRoutine);
            }

            // Existing runners preview exactly one legal base at contact.
            // Final extra-base decisions are applied only after the play resolves.
            _advanceRoutine =
                StartCoroutine(
                    AnimateOneBaseAdvance(
                        currentMask));
        }

        private IEnumerator AnimateOneBaseAdvance(
            int mask)
        {
            GameObject[] runners =
                { _first, _second, _third };

            BaseId[] sourceBases =
            {
                BaseId.First,
                BaseId.Second,
                BaseId.Third
            };

            Vector3[] fromPositions =
                new Vector3[3];

            Vector3[] toPositions =
                new Vector3[3];

            bool[] moving =
                new bool[3];

            for (int i = 0;
                 i < runners.Length;
                 i++)
            {
                GameObject runner =
                    runners[i];

                if (runner == null)
                    continue;

                bool occupied =
                    (mask & (1 << i)) != 0;

                runner.SetActive(
                    occupied);

                if (!occupied)
                    continue;

                BaseId sourceBase =
                    sourceBases[i];

                BaseId targetBase =
                    RunnerBasePath.Next(
                        sourceBase);

                Transform source =
                    TransformForBase(
                        sourceBase);

                Transform target =
                    TransformForBase(
                        targetBase);

                if (source == null ||
                    target == null)
                    continue;

                // Explicit invariant: a runner on first can only preview toward
                // second. It can never point at home from this method.
                if (!RunnerBasePath
                    .IsLegalSingleStep(
                        sourceBase,
                        targetBase))
                {
                    continue;
                }

                fromPositions[i] =
                    source.position +
                    Vector3.up * .05f;

                toPositions[i] =
                    target.position +
                    Vector3.up * .05f;

                runner.transform.position =
                    fromPositions[i];

                moving[i] = true;
            }

            const float duration =
                .82f;

            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed +=
                    Time.deltaTime;

                float t =
                    Mathf.SmoothStep(
                        0f,
                        1f,
                        Mathf.Clamp01(
                            elapsed /
                            duration));

                for (int i = 0;
                     i < runners.Length;
                     i++)
                {
                    if (!moving[i] ||
                        runners[i] == null)
                        continue;

                    Vector3 from =
                        fromPositions[i];

                    Vector3 to =
                        toPositions[i];

                    runners[i].transform.position =
                        Vector3.Lerp(
                            from,
                            to,
                            t);

                    Vector3 direction =
                        to - from;

                    direction.y = 0f;

                    if (direction.sqrMagnitude >
                        .01f)
                    {
                        runners[i].transform.rotation =
                            Quaternion.LookRotation(
                                direction.normalized,
                                Vector3.up);
                    }
                }

                yield return null;
            }

            _advanceRoutine = null;
        }

        private Transform TransformForBase(
            BaseId baseId)
        {
            return baseId switch
            {
                BaseId.First =>
                    _firstBase,
                BaseId.Second =>
                    _secondBase,
                BaseId.Third =>
                    _thirdBase,
                BaseId.Home =>
                    _home,
                _ =>
                    null
            };
        }

        private static void ApplyUniform(
            GameObject runner,
            Material uniform)
        {
            if (runner == null ||
                uniform == null)
                return;

            string[] uniformParts =
            {
                "Body",
                "LeftArm",
                "RightArm",
                "Cap"
            };

            for (int i = 0;
                 i < uniformParts.Length;
                 i++)
            {
                Transform part =
                    runner.transform.Find(
                        $"VisualRoot/{uniformParts[i]}");

                Renderer renderer =
                    part != null
                        ? part.GetComponent<Renderer>()
                        : null;

                if (renderer != null)
                    renderer.sharedMaterial =
                        uniform;
            }
        }

        private static void SnapRunner(
            GameObject runner,
            Transform target,
            bool visible)
        {
            if (runner == null)
                return;

            runner.SetActive(visible);

            if (visible && target != null)
            {
                runner.transform.position =
                    target.position +
                    Vector3.up * .05f;
            }
        }
    }
}
