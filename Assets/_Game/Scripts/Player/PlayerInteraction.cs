using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class PlayerInteraction : MonoBehaviour
{
    private PlayerInput playerInput;
    private InputAction interactAction;

    private readonly HashSet<Chest> nearbyChests = new();

    private void Start()
    {
        playerInput = GetComponent<PlayerInput>();

        interactAction = playerInput.actions.FindAction(
            "Gameplay/Interact", true
        );
    }

    private void Update()
    {
        if (interactAction.WasPressedThisFrame())
        {
            TryInteract();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<Chest>(out Chest chest))
        {
            nearbyChests.Add(chest);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent<Chest>(out Chest chest))
        {
            nearbyChests.Remove(chest);
        }
    }

    private void TryInteract()
    {
        Chest closestChest = null;
        float closestDistance = float.MaxValue;

        foreach (Chest chest in nearbyChests)
        {
            if (chest == null || chest.IsOpened)
                continue;

            float distance = (
                chest.transform.position - transform.position
            ).sqrMagnitude;

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestChest = chest;
            }
        }

        if (closestChest != null && closestChest.TryOpen())
        {
            nearbyChests.Remove(closestChest);
        }
    }
}