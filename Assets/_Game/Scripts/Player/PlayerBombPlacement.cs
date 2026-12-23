using BlastDrive.Bombs;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BlastDrive.Player
{
    [RequireComponent(typeof(PlayerInput))]
    [RequireComponent(typeof(PlayerStats))]
    [RequireComponent(typeof(PlayerHealth))]
    public class PlayerBombPlacement : MonoBehaviour
    {
        [SerializeField] private BombManager bombManager;

        private PlayerStats stats;
        private PlayerHealth health;
        private InputAction placeBombAction;

        private int activeBombs;

        public int ActiveBombs => activeBombs;

        private void Awake()
        {
            stats = GetComponent<PlayerStats>();
            health = GetComponent<PlayerHealth>();
        }

        private void Start()
        {
            PlayerInput playerInput = GetComponent<PlayerInput>();

            placeBombAction = playerInput.actions
                .FindAction("Gameplay/PlaceBomb", true);
        }
        public void SetBombManager(BombManager manager)
        {
            bombManager = manager;
        }

        private void Update()
        {
            if (!health.CanAct)
                return;
            if (placeBombAction.WasPressedThisFrame())
            {
                TryPlaceBomb();
            }
        }

        private void TryPlaceBomb()
        {
            if (activeBombs >= stats.BombCapacity)
                return;
            bool placed = bombManager.TryPlaceBomb(
                transform.position,
                stats.ExplosionRange,
                health.PlayerId,
                out Bomb bomb
            );

            if (!placed)
                return;

            activeBombs++;

            bomb.Removed += OnOwnBombRemoved;
        }

        private void OnOwnBombRemoved(Bomb bomb)
        {
            bomb.Removed -= OnOwnBombRemoved;

            activeBombs = Mathf.Max(0, activeBombs - 1);
        }
    }
}