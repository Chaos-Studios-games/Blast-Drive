using BlastDrive.Bombs;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BlastDrive.Player
{
    [RequireComponent(typeof(PlayerInput))]
    public class PlayerBombPlacement : MonoBehaviour
    {
        [SerializeField] private BombManager bombManager;

        private InputAction placeBombAction;

        private void Start()
        {
            PlayerInput playerInput = GetComponent<PlayerInput>();

            placeBombAction = playerInput.actions
                .FindAction("Gameplay/PlaceBomb", true);
        }

        private void Update()
        {
            if (placeBombAction.WasPressedThisFrame())
            {
                bombManager.TryPlaceBomb(transform.position);
            }
        }
    }
}