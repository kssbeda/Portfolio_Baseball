using System.Collections;
using UnityEngine;
using PortfolioBaseball.Gameplay;

namespace PortfolioBaseball.Presentation
{
    public sealed class BatterSwingMotion : MonoBehaviour
    {
        private Transform _bat;
        private Coroutine _routine;
        private Quaternion _idle;
        private ContactQuality _contactQuality =
            ContactQuality.Miss;

        public void Configure(Transform bat)
        {
            _bat = bat;
            if (_bat != null)
                _idle = _bat.localRotation;
        }

        public void PlaySwing()
        {
            if (_bat == null)
                return;

            // BattingLineupController can mirror the bat when the next hitter
            // changes handedness. Capture that pose immediately before swing.
            _idle =
                _bat.localRotation;

            if (_routine != null)
                StopCoroutine(_routine);

            _contactQuality =
                ContactQuality.Miss;

            _routine =
                StartCoroutine(
                    SwingRoutine());
        }

        public void RegisterContact(
            ContactQuality quality)
        {
            _contactQuality = quality;
        }

        private IEnumerator SwingRoutine()
        {
            Quaternion backswing =
                _idle *
                Quaternion.Euler(
                    0f,
                    -22f,
                    -20f);

            Quaternion contact =
                _idle *
                Quaternion.Euler(
                    0f,
                    122f,
                    54f);

            yield return Rotate(
                .065f,
                _idle,
                backswing);

            yield return Rotate(
                .105f,
                backswing,
                contact);

            float followYaw =
                _contactQuality switch
                {
                    ContactQuality.Perfect => 205f,
                    ContactQuality.Normal => 190f,
                    ContactQuality.Weak => 168f,
                    _ => 154f
                };

            float followRoll =
                _contactQuality switch
                {
                    ContactQuality.Perfect => 86f,
                    ContactQuality.Normal => 79f,
                    ContactQuality.Weak => 70f,
                    _ => 62f
                };

            Quaternion follow =
                _idle *
                Quaternion.Euler(
                    0f,
                    followYaw,
                    followRoll);

            float followDuration =
                _contactQuality switch
                {
                    ContactQuality.Perfect => .105f,
                    ContactQuality.Normal => .125f,
                    _ => .15f
                };

            yield return Rotate(
                followDuration,
                contact,
                follow);

            yield return Rotate(
                .21f,
                follow,
                _idle);

            _contactQuality =
                ContactQuality.Miss;
            _routine = null;
        }

        private IEnumerator Rotate(float duration, Quaternion from, Quaternion to)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
                _bat.localRotation = Quaternion.Slerp(from, to, t);
                yield return null;
            }

            _bat.localRotation = to;
        }
    }
}
