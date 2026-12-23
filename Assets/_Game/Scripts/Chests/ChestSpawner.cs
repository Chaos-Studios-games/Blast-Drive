using System.Collections.Generic;
using UnityEngine;
using BlastDrive.Arena;

public class ChestSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ArenaGrid arenaGrid;
    [SerializeField] private Chest commonChestPrefab;
    [SerializeField] private Chest rareChestPrefab;

    [Header("Spawn Points")]
    [SerializeField] private ChestSpawnPoint[] spawnPoints;

    [Header("Drop Settings")]
    [Range(0, 100)]
    [SerializeField] private int chestDropChance = 30;

    [Range(0, 100)]
    [SerializeField] private int rareChestChance = 15;

    private readonly Dictionary<Vector3Int, Chest> activeChests = new();

    private void OnEnable()
    {
        if (arenaGrid == null)
        {
            Debug.LogError("ChestSpawner has no ArenaGrid.", this);
            return;
        }

        arenaGrid.BlockDestroyed += OnBlockDestroyed;
    }

    private void OnDisable()
    {
        if (arenaGrid != null)
        {
            arenaGrid.BlockDestroyed -= OnBlockDestroyed;
        }
    }

    private void Start()
    {
        SpawnInitialChests();
    }

    private void SpawnInitialChests()
    {
        if (arenaGrid == null || spawnPoints == null)
            return;

        foreach (ChestSpawnPoint point in spawnPoints)
        {
            if (point == null)
                continue;

            Vector3Int cell = arenaGrid.WorldToCell(
                point.transform.position
            );

            if (!TrySpawnChest(cell, point.Rarity))
            {
                Debug.LogWarning(
                    $"Invalid chest spawn point: {point.name}",
                    point
                );
            }
        }
    }

    private void OnBlockDestroyed(Vector3Int cell)
    {
        if (Random.Range(0, 100) >= chestDropChance)
            return;

        ChestRarity rarity = Random.Range(0, 100) < rareChestChance
            ? ChestRarity.Rare
            : ChestRarity.Common;

        TrySpawnChest(cell, rarity);
    }

    private bool TrySpawnChest(
        Vector3Int cell,
        ChestRarity rarity
    )
    {
        if (arenaGrid == null || !arenaGrid.IsWalkable(cell))
            return false;

        if (activeChests.TryGetValue(cell, out Chest existingChest)
            && existingChest != null)
        {
            return false;
        }

        Chest selectedPrefab = rarity == ChestRarity.Rare
            ? rareChestPrefab
            : commonChestPrefab;

        if (selectedPrefab == null)
        {
            Debug.LogWarning("Chest prefab not assigned.", this);
            return false;
        }

        Vector3 position = arenaGrid.GetCellCenter(cell);

        Chest spawnedChest = Instantiate(
            selectedPrefab,
            position,
            Quaternion.identity,
            transform
        );

        activeChests[cell] = spawnedChest;

        Debug.Log($"Chest spawned: {rarity}");

        return true;
    }


    public bool HasChestAtCell(Vector3Int cell)
    {
        return activeChests.TryGetValue(cell, out Chest chest)
            && chest != null;
    }


    public void RemoveChestAtCell(Vector3Int cell)
    {
        if (!activeChests.TryGetValue(cell, out Chest chest))
            return;

        activeChests.Remove(cell);

        if (chest == null)
            return;

        chest.gameObject.SetActive(false);

        Destroy(chest.gameObject);
    }

    public void ClearChests()
    {
        List<Vector3Int> cells = new(activeChests.Keys);

        foreach (Vector3Int cell in cells)
        {
            RemoveChestAtCell(cell);
        }
    }

    public void ResetChests()
    {
        ClearChests();

        SpawnInitialChests();
    }
}