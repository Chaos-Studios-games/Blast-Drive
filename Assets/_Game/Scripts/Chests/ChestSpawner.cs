using UnityEngine;
using BlastDrive.Arena;

public class ChestSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ArenaGrid arenaGrid;
    [SerializeField] private Chest commonChestPrefab;
    [SerializeField] private Chest rareChestPrefab;

    [Header("Drop Settings")]
    [Range(0, 100)]
    [SerializeField] private int chestDropChance = 30;

    [Range(0, 100)]
    [SerializeField] private int rareChestChance = 15;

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

    private void OnBlockDestroyed(Vector3Int cell)
    {
        if (Random.Range(0, 100) >= chestDropChance)
            return;

        bool isRare = Random.Range(0, 100) < rareChestChance;

        Chest selectedPrefab = isRare
            ? rareChestPrefab
            : commonChestPrefab;

        if (selectedPrefab == null)
        {
            Debug.LogWarning("Chest prefab not assigned.", this);
            return;
        }

        if (!arenaGrid.IsWalkable(cell))
            return;

        Vector3 position = arenaGrid.GetCellCenter(cell);

        Instantiate(
            selectedPrefab,
            position,
            Quaternion.identity,
            transform
        );

        Debug.Log($"Chest spawned: {selectedPrefab.Rarity}");
    }
}