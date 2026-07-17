using System.Collections;
using System.Collections.Generic;
using System.Text;
using RefForSale.Core;
using RefForSale.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RefForSale.UI
{
    /// <summary>
    /// Read-only HUD. Subscribes to match and system events and renders;
    /// never mutates gameplay state.
    /// </summary>
    public class MatchHUD : MonoBehaviour
    {
        [SerializeField] private MatchManager match;

        [Header("Widgets")]
        [SerializeField] private TMP_Text clockText;
        [SerializeField] private Image corruptionFill;
        [SerializeField] private TMP_Text missionsText;
        [SerializeField] private TMP_Text sponsorMessageText;
        [SerializeField] private TMP_Text eventBannerText;
        [SerializeField] private GameObject fullTimePanel;
        [SerializeField] private TMP_Text fullTimeText;

        [Header("Corruption Colors")]
        [SerializeField] private Color calmColor = new(0.44f, 0.88f, 0f);
        [SerializeField] private Color warningColor = new(0.97f, 0.5f, 0f);
        [SerializeField] private Color dangerColor = new(0.82f, 0f, 0f);

        private Coroutine sponsorMessageRoutine;

        private void Start()
        {
            match.MinuteTicked += OnMinute;
            match.MatchEnded += OnMatchEnded;
            match.Corruption.Changed += OnCorruptionChanged;
            match.Bribery.MessageSent += OnSponsorMessage;
            match.Missions.MissionsUpdated += OnMissionsUpdated;
            match.Events.EventTriggered += def => StartCoroutine(FlashBanner(def.headline));

            fullTimePanel.SetActive(false);
            eventBannerText.text = string.Empty;
            sponsorMessageText.text = string.Empty;
            OnMissionsUpdated(match.Missions.Active);
        }

        private void OnMinute(int minute) => clockText.text = $"{minute}'";

        private void OnCorruptionChanged(float value)
        {
            float t = value / CorruptionMeter.BustThreshold;
            corruptionFill.fillAmount = t;
            corruptionFill.color = t > 0.7f ? dangerColor : t > 0.4f ? warningColor : calmColor;
        }

        private void OnMissionsUpdated(IReadOnlyList<MissionState> missions)
        {
            var sb = new StringBuilder();
            foreach (var mission in missions)
            {
                string icon = mission.Completed ? "[DONE]" : mission.Failed ? "[FAILED]" : "[ ]";
                sb.AppendLine($"{icon} {mission.Definition.description}");
            }
            missionsText.text = sb.ToString();
        }

        private void OnSponsorMessage(string message)
        {
            if (sponsorMessageRoutine != null) StopCoroutine(sponsorMessageRoutine);
            sponsorMessageRoutine = StartCoroutine(ShowSponsorMessage(message));
        }

        private IEnumerator ShowSponsorMessage(string message)
        {
            sponsorMessageText.text = $"[PHONE] {message}";
            yield return new WaitForSeconds(4f);
            sponsorMessageText.text = string.Empty;
        }

        private IEnumerator FlashBanner(string headline)
        {
            eventBannerText.text = headline;
            yield return new WaitForSeconds(2.5f);
            eventBannerText.text = string.Empty;
        }

        private void OnMatchEnded(MatchResult result)
        {
            fullTimePanel.SetActive(true);
            fullTimeText.text = result.Busted
                ? "FULL TIME\nTHE CROWD FOUND OUT. SCANDAL!"
                : $"FULL TIME\nDirty money earned: ${result.Earnings}";
        }
    }
}
