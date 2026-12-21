using BlastDrive.Bombs;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BlastDrive.Player
{
    [RequireComponent(typeof(PlayerInput))]
    [RequireComponent(typeof(PlayerStats))]
    public class PlayerBombPlacement : MonoBehaviour
    {
        [SerializeField] private BombManager bombManager;

        private PlayerStats stats;
        private InputAction placeBombAction;

        private int activeBombs;

        public int ActiveBombs => activeBombs;

        private void Awake()
        {
            stats = GetComponent<PlayerStats>();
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
                out Bomb bomb
            );

            if (!placed)
                return;

            activeBombs++;

            bomb.Detonated += OnOwnBombDetonated;
        }

        private void OnOwnBombDetonated(Bomb bomb)
        {
            bomb.Detonated -= OnOwnBombDetonated;

            activeBombs = Mathf.Max(0, activeBombs - 1);
        }
    }
}