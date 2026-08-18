using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace PortfolioBaseball.Gameplay
{
    /// <summary>
    /// Broadcast-style transient batting/play feedback.
    /// Uses existing uGUI only, so there are no TMP/font asset dependencies.
    /// </summary>
    public sealed class BattingFeedbackPresenter : MonoBehaviour
    {
        private CanvasGroup _group;
        private Text _qualityText;
        private Text _detailText;
        private Text _playText;

        private Coroutine _routine;

        public void Configure(
            CanvasGroup group,
            Text qualityText,
            Text detailText,
            Text playText)
        {
            _group = group;
            _qualityText = qualityText;
            _detailText = detailText;
            _playText = playText;

            HideImmediate();
        }

        public void ShowContact(
            ContactResult contact)
        {
            string quality =
                QualityLabel(contact);

            string timing =
                TimingLabel(
                    contact.TimingOffset);

            if (_qualityText != null)
                _qualityText.text = quality;

            if (_detailText != null)
            {
                _detailText.text =
                    contact.Quality ==
                        ContactQuality.Miss
                        ? $"{timing} · 타격 위치 오차 {contact.AimError:0.00}"
                        : $"{timing}   |   {contact.DirectionLabel} · {contact.ZoneHeightLabel}   |   타구 속도 {contact.ExitVelocity:0.0} m/s ({contact.ExitVelocity * 3.6f:0} km/h)   |   발사각 {contact.LaunchAngle:0}°";
            }

            if (_playText != null)
                _playText.text = string.Empty;

            ShowFor(
                contact.Quality ==
                    ContactQuality.Perfect
                    ? 1.25f
                    : 1.0f);
        }

        public void ShowPlayResult(
            string headline,
            string detail = "")
        {
            if (_qualityText != null)
                _qualityText.text =
                    headline;

            if (_detailText != null)
                _detailText.text =
                    detail;

            if (_playText != null)
                _playText.text = string.Empty;

            ShowFor(1.25f);
        }

        public void ShowSafeOut(
            bool isOut,
            string baseName,
            OutMechanic mechanic)
        {
            if (_qualityText != null)
            {
                _qualityText.text =
                    isOut
                        ? "아웃"
                        : "세이프";
            }

            if (_detailText != null)
            {
                _detailText.text =
                    isOut
                        ? $"{baseName} · {MechanicLabel(mechanic)}"
                        : $"{baseName} 도착";
            }

            if (_playText != null)
                _playText.text = string.Empty;

            ShowFor(1.0f);
        }

        private void ShowFor(
            float duration)
        {
            if (!gameObject.activeSelf)
                gameObject.SetActive(true);

            if (!isActiveAndEnabled)
                return;

            if (_routine != null)
            {
                StopCoroutine(_routine);
                _routine = null;
            }

            _routine =
                StartCoroutine(
                    PresentRoutine(duration));
        }

        private IEnumerator PresentRoutine(
            float duration)
        {
            if (_group == null)
                yield break;

            _group.alpha = 0f;
            _group.interactable = false;
            _group.blocksRaycasts = false;

            float appear = 0f;

            while (appear < .10f)
            {
                appear +=
                    Time.unscaledDeltaTime;

                _group.alpha =
                    Mathf.Clamp01(
                        appear / .10f);

                yield return null;
            }

            _group.alpha = 1f;

            yield return new WaitForSecondsRealtime(
                duration);

            float fade = 0f;

            while (fade < .22f)
            {
                fade +=
                    Time.unscaledDeltaTime;

                _group.alpha =
                    1f -
                    Mathf.Clamp01(
                        fade / .22f);

                yield return null;
            }

            HideImmediate();
            _routine = null;
        }

        private void HideImmediate()
        {
            if (_group == null)
                return;

            // Keep the presenter active so future ShowContact/ShowPlayResult
            // calls can always start their coroutine safely.
            _group.alpha = 0f;
            _group.interactable = false;
            _group.blocksRaycasts = false;
        }

        private void OnDisable()
        {
            _routine = null;
        }

        private static string QualityLabel(
            ContactResult contact)
        {
            return contact.Quality switch
            {
                ContactQuality.Perfect =>
                    "완벽한 타격!",
                ContactQuality.Normal =>
                    "좋은 타격",
                ContactQuality.Weak =>
                    "약한 타구",
                _ =>
                    "헛스윙"
            };
        }

        private static string TimingLabel(
            float timingOffset)
        {
            float abs =
                Mathf.Abs(timingOffset);

            if (abs <= .045f)
                return "정확한 타이밍";

            return timingOffset < 0f
                ? "빠른 스윙"
                : "늦은 스윙";
        }

        private static string MechanicLabel(
            OutMechanic mechanic)
        {
            return mechanic switch
            {
                OutMechanic.Force =>
                    "포스 아웃",
                OutMechanic.Tag =>
                    "태그 아웃",
                OutMechanic.Rundown =>
                    "런다운",
                _ =>
                    "아웃"
            };
        }
    }
}
