using UnityEngine;

namespace RefForSale.Players
{
    public enum Team
    {
        /// <summary>The team that paid you.</summary>
        Home,

        /// <summary>The team you must sabotage.</summary>
        Away
    }

    /// <summary>
    /// A field player. For now a simple wanderer; diving, arguing and
    /// swarming behaviors come later.
    /// </summary>
    public class PlayerAgent : MonoBehaviour
    {
        [SerializeField] private Team team = Team.Away;
        [SerializeField] private float moveSpeed = 3.5f;
        [SerializeField] private float wanderRadius = 12f;
        [SerializeField] private Vector2 idleTimeRange = new(0.5f, 2f);

        public Team Team => team;

        private Vector3 home;
        private Vector3 target;
        private float idleUntil;

        private void Start()
        {
            home = transform.position;
            PickNewTarget();
        }

        private void Update()
        {
            if (Time.time < idleUntil) return;

            Vector3 toTarget = target - transform.position;
            toTarget.y = 0f;

            if (toTarget.sqrMagnitude < 0.1f)
            {
                idleUntil = Time.time + Random.Range(idleTimeRange.x, idleTimeRange.y);
                PickNewTarget();
                return;
            }

            transform.position += toTarget.normalized * (moveSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(toTarget),
                10f * Time.deltaTime);
        }

        private void PickNewTarget()
        {
            Vector2 offset = Random.insideUnitCircle * wanderRadius;
            target = home + new Vector3(offset.x, 0f, offset.y);
        }
    }
}
