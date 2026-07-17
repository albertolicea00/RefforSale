using System;
using System.Collections.Generic;
using System.Linq;
using RefForSale.Core;
using RefForSale.Data;

namespace RefForSale.Systems
{
    /// <summary>Runtime progress wrapper around a MissionDefinition.</summary>
    public class MissionState
    {
        public MissionDefinition Definition { get; }
        public int Progress { get; set; }
        public bool Completed { get; set; }
        public bool Failed { get; set; }

        public MissionState(MissionDefinition definition) => Definition = definition;
    }

    /// <summary>
    /// Picks secret missions for the match, tracks their progress from
    /// referee decisions and match time, and settles the dirty money at
    /// full time.
    /// </summary>
    public class MissionManager
    {
        private const int MissionsPerMatch = 3;

        private readonly IReadOnlyList<MissionDefinition> pool;

        public IReadOnlyList<MissionState> Active => active;
        private readonly List<MissionState> active = new();

        public event Action<IReadOnlyList<MissionState>> MissionsUpdated;

        public MissionManager(IReadOnlyList<MissionDefinition> pool) => this.pool = pool;

        public void StartMatch()
        {
            active.Clear();
            active.AddRange(
                pool.OrderBy(_ => UnityEngine.Random.value)
                    .Take(MissionsPerMatch)
                    .Select(def => new MissionState(def)));
            MissionsUpdated?.Invoke(active);
        }

        public void OnMinute(int minute)
        {
            foreach (var mission in active)
            {
                if (mission.Completed || mission.Failed) continue;

                var def = mission.Definition;
                if (def.deadline > 0 && minute > def.deadline)
                {
                    // Surviving until the deadline completes deny-goals missions;
                    // every other kind fails when time runs out.
                    if (def.kind == MissionKind.DenyGoals) mission.Completed = true;
                    else mission.Failed = true;
                }
            }

            MissionsUpdated?.Invoke(active);
        }

        public void OnDecision(Decision decision)
        {
            foreach (var mission in active)
            {
                if (mission.Completed || mission.Failed) continue;

                var def = mission.Definition;
                bool matchesType = def.kind == MissionKind.Decision && def.decisionType == decision.Type;
                bool beforeDeadline = def.deadline <= 0 || decision.Minute <= def.deadline;

                if (matchesType && beforeDeadline)
                {
                    mission.Progress++;
                    if (mission.Progress >= def.count) mission.Completed = true;
                }
            }

            MissionsUpdated?.Invoke(active);
        }

        public int SettleMatch(int payoutPenalty)
        {
            int earned = active.Where(m => m.Completed).Sum(m => m.Definition.reward);
            return Math.Max(0, earned - payoutPenalty);
        }
    }
}
