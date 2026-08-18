using System.Collections;
using UnityEngine;

namespace PortfolioBaseball.Presentation
{
    /// <summary>
    /// Code-driven blocky pitching motion for the portfolio demo.
    /// Provides a visible windup and release without external animation assets.
    /// </summary>
    public sealed class PitcherMotionController : MonoBehaviour
    {
        [SerializeField] private Transform visualRoot;
        [SerializeField] private Transform throwingArm;
        [SerializeField] private Transform gloveArm;
        [SerializeField] private Transform leadLeg;
        [SerializeField] private Transform body;
        [SerializeField, Min(.1f)] private float windupSeconds = .38f;
        [SerializeField, Min(.05f)] private float releaseSeconds = .16f;
        [SerializeField, Min(.05f)] private float followThroughSeconds = .24f;

        private Coroutine _routine;

        public float ReleaseDelay => windupSeconds + releaseSeconds * .72f;

        public void Configure(
            Transform visual,
            Transform throwArm,
            Transform glove,
            Transform lead,
            Transform torso)
        {
            visualRoot = visual;
            throwingArm = throwArm;
            gloveArm = glove;
            leadLeg = lead;
            body = torso;
        }


        public void PlayPitch()
        {
            if (_routine != null)
                StopCoroutine(_routine);

            _routine = StartCoroutine(PitchRoutine());
        }

        private IEnumerator PitchRoutine()
        {
            Quaternion armStart = throwingArm != null ? throwingArm.localRotation : Quaternion.identity;
            Quaternion gloveStart = gloveArm != null ? gloveArm.localRotation : Quaternion.identity;
            Quaternion bodyStart = body != null ? body.localRotation : Quaternion.identity;
            Quaternion legStart = leadLeg != null ? leadLeg.localRotation : Quaternion.identity;

            yield return AnimatePose(
                windupSeconds,
                armStart, Quaternion.Euler(-70f, 0f, 35f),
                gloveStart, Quaternion.Euler(-30f, 0f, -35f),
                bodyStart, Quaternion.Euler(0f, -18f, 0f),
                legStart, Quaternion.Euler(-52f, 0f, 0f));

            yield return AnimatePose(
                releaseSeconds,
                Quaternion.Euler(-70f, 0f, 35f), Quaternion.Euler(72f, 0f, -18f),
                Quaternion.Euler(-30f, 0f, -35f), Quaternion.Euler(18f, 0f, 20f),
                Quaternion.Euler(0f, -18f, 0f), Quaternion.Euler(10f, 24f, 0f),
                Quaternion.Euler(-52f, 0f, 0f), Quaternion.Euler(28f, 0f, 0f));

            yield return AnimatePose(
                followThroughSeconds,
                Quaternion.Euler(72f, 0f, -18f), armStart,
                Quaternion.Euler(18f, 0f, 20f), gloveStart,
                Quaternion.Euler(10f, 24f, 0f), bodyStart,
                Quaternion.Euler(28f, 0f, 0f), legStart);

            _routine = null;
        }

        private IEnumerator AnimatePose(
            float duration,
            Quaternion armFrom, Quaternion armTo,
            Quaternion gloveFrom, Quaternion gloveTo,
            Quaternion bodyFrom, Quaternion bodyTo,
            Quaternion legFrom, Quaternion legTo)
        {
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));

                if (throwingArm != null)
                    throwingArm.localRotation = Quaternion.Slerp(armFrom, armTo, t);
                if (gloveArm != null)
                    gloveArm.localRotation = Quaternion.Slerp(gloveFrom, gloveTo, t);
                if (body != null)
                    body.localRotation = Quaternion.Slerp(bodyFrom, bodyTo, t);
                if (leadLeg != null)
                    leadLeg.localRotation = Quaternion.Slerp(legFrom, legTo, t);

                yield return null;
            }
        }
    }
}
