using UnityEngine;
using UnityEngine.InputSystem;

namespace BlastDrive.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(PlayerInput))]
    [RequireComponent(typeof(PlayerStats))]
    [RequireComponent(typeof(PlayerHealth))]
    public class PlayerMovement : MonoBehaviour
    {
        private PlayerStats stats;
        private PlayerHealth health;
        private Rigidbody2D rb;
        private InputAction moveAction;
        private Vector2 moveInput;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            stats = GetComponent<PlayerStats>();
            health = GetComponent<PlayerHealth>();
        }

        private void Start()
        {
            PlayerInput playerInput = GetComponent<PlayerInput>();

            moveAction = playerInput.actions.FindAction("Gameplay/Move", true);
        }

        private void Update()
        {
            moveInput = health.CanAct
                ? moveAction.ReadValue<Vector2>()
                : Vector2.zero;
        }

        private void FixedUpdate()
        {
            rb.linearVelocity = health.CanAct
                ? moveInput * stats.MoveSpeed
                : Vector2.zero;
        }

        private void OnDisable()
        {
            moveInput = Vector2.zero;
            rb.linearVelocity = Vector2.zero;
        }
    }
}