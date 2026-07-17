using RefForSale.Core;
using UnityEngine;

namespace RefForSale.Players
{
    /// <summary>
    /// Third-person referee movement plus the corrupt action keys.
    /// Y = yellow card, R = red card, Space = phantom penalty, T = self-trip.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class RefereeController : MonoBehaviour
    {
        [SerializeField] private MatchManager match;
        [SerializeField] private float moveSpeed = 6f;
        [SerializeField] private float rotationSpeed = 12f;
        [SerializeField] private float gravity = -20f;

        private CharacterController controller;
        private float verticalVelocity;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        private void Update()
        {
            Move();
            HandleActions();
        }

        private void Move()
        {
            var input = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
            Vector3 move = Vector3.ClampMagnitude(input, 1f) * moveSpeed;

            verticalVelocity = controller.isGrounded ? -1f : verticalVelocity + gravity * Time.deltaTime;
            move.y = verticalVelocity;

            controller.Move(move * Time.deltaTime);

            Vector3 flat = new(move.x, 0f, move.z);
            if (flat.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(flat),
                    rotationSpeed * Time.deltaTime);
            }
        }

        private void HandleActions()
        {
            if (match == null) return;

            if (Input.GetKeyDown(KeyCode.Y)) match.CallDecision(DecisionType.YellowCard);
            if (Input.GetKeyDown(KeyCode.R)) match.CallDecision(DecisionType.RedCard);
            if (Input.GetKeyDown(KeyCode.Space)) match.CallDecision(DecisionType.PhantomPenalty);
            if (Input.GetKeyDown(KeyCode.T)) match.CallDecision(DecisionType.SelfTrip);
        }
    }
}
