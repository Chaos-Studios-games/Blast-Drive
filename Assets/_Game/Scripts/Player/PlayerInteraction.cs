using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using BlastDrive.Player;

[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(PlayerStats))]
[RequireComponent(typeof(PlayerHealth))]
public class PlayerInteraction : MonoBehaviour
{
    private PlayerInput playerInput;
    private PlayerStats stats;
    private PlayerHealth health;
    private InputAction interactAction;
    private readonly HashSet<Chest> nearbyChests = new();

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        stats = GetComponent<PlayerStats>();
        health = GetComponent<PlayerHealth>();
    }

    private void Start()
    {
        interactAction = playerInput.actions.FindAction(
            "Gameplay/Interact",
            false
        );

        if (interactAction == null)
        {
            Debug.LogError("Interact action not found.", this);
            enabled = false;
        }
    }

    private void Update()
    {
        if (health == null || !health.CanAct)
            return;

        if (interactAction == null)
            return;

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

        if (closestChest != null &&
            closestChest.TryOpen(out ItemData reward))
        {
            stats.ApplyUpgrade(reward);
            nearbyChests.Remove(closestChest);
        }
    }
}