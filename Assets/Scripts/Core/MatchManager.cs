using System;
using System.Collections;
using System.Collections.Generic;
using RefForSale.Data;
using RefForSale.Players;
using RefForSale.Systems;
using UnityEngine;

namespace RefForSale.Core
{
    /// <summary>
    /// Owns the match clock and is the single entry point for every
    /// refereeing decision. Never bypass CallDecision when adding a new
    /// corrupt action.
    /// </summary>
    public class MatchManager : MonoBehaviour
    {
        [Header("Match")]
        [SerializeField] private int matchLengthMinutes = 90;
        [SerializeField] private float realSecondsPerMatchMinute = 1.5f;

        [Tooltip("Max distance (meters) for a call to count as targeting a player.")]
        [SerializeField] private float decisionTargetRadius = 6f;

        [Tooltip("The referee — calls are targeted from this position.")]
        [SerializeField] private Transform referee;

        [Header("Content Pools")]
        [SerializeField] private List<MissionDefinition> missionPool = new();
        [SerializeField] private List<EventDefinition> eventPool = new();

        public int MatchMinute { get; private set; }
        public bool MatchRunning { get; private set; }

        public CorruptionMeter Corruption { get; private set; }
        public BriberyPressure Bribery { get; private set; }
        public MissionManager Missions { get; private set; }
        public RandomEvents Events { get; private set; }

        public event Action<int> MinuteTicked;
        public event Action<Decision> DecisionCalled;
        public event Action<MatchResult> MatchEnded;

        private PlayerAgent[] players;

        private void Awake()
        {
            Corruption = new CorruptionMeter();
            Bribery = new BriberyPressure();
            Missions = new MissionManager(missionPool);
            Events = new RandomEvents(eventPool);
        }

        private void Start()
        {
            players = FindObjectsByType<PlayerAgent>(FindObjectsSortMode.None);
            Missions.StartMatch();
            MatchRunning = true;
            StartCoroutine(MatchClock());
        }

        private IEnumerator MatchClock()
        {
            var tick = new WaitForSeconds(realSecondsPerMatchMinute);

            while (MatchMinute < matchLengthMinutes && MatchRunning)
            {
                yield return tick;

                MatchMinute++;
                MinuteTicked?.Invoke(MatchMinute);

                Corruption.CoolDown();
                Bribery.OnMinute();
                Missions.OnMinute(MatchMinute);
                Events.MaybeTrigger(MatchMinute, Corruption);

                if (Corruption.Busted)
                {
                    EndMatch();
                    yield break;
                }
            }

            if (MatchRunning) EndMatch();
        }

        /// <summary>
        /// Central hub for every refereeing decision. Finds the nearest away
        /// player to make the call "targeted", then fans the decision out to
        /// each system.
        /// </summary>
        public void CallDecision(DecisionType type)
        {
            if (!MatchRunning) return;

            var decision = new Decision(type, MatchMinute, FindNearestAwayPlayer());

            Corruption.OnDecision(decision);
            Missions.OnDecision(decision);
            Bribery.OnDecision(decision);
            DecisionCalled?.Invoke(decision);
        }

        private PlayerAgent FindNearestAwayPlayer()
        {
            PlayerAgent nearest = null;
            float best = decisionTargetRadius;

            foreach (var player in players)
            {
                if (player == null || player.Team != Team.Away) continue;

                Vector3 origin = referee != null ? referee.position : transform.position;
                float distance = Vector3.Distance(origin, player.transform.position);
                if (distance < best)
                {
                    best = distance;
                    nearest = player;
                }
            }

            return nearest;
        }

        private void EndMatch()
        {
            MatchRunning = false;
            int earnings = Missions.SettleMatch(Bribery.PayoutPenalty);
            MatchEnded?.Invoke(new MatchResult(earnings, Corruption.Busted));
        }
    }
}
