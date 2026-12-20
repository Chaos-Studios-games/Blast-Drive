using UnityEngine;

[CreateAssetMenu(
    fileName = "NewLootTable",
    menuName = "Blast Drive/Loot/Loot Table"
)]
public class LootTable : ScriptableObject
{
    [SerializeField] private LootEntry[] entries;

    public ItemData Roll()
    {
        if (entries == null || entries.Length == 0)
            return null;

        int totalWeight = 0;

        foreach (LootEntry entry in entries)
        {
            if (entry == null || entry.Item == null || entry.Weight <= 0)
                continue;

            totalWeight += entry.Weight;
        }

        if (totalWeight <= 0)
            return null;

        int randomValue = Random.Range(0, totalWeight);

        foreach (LootEntry entry in entries)
        {
            if (entry == null || entry.Item == null || entry.Weight <= 0)
                continue;

            if (randomValue < entry.Weight)
            {
                return entry.Item;
            }

            randomValue -= entry.Weight;
        }

        return null;
    }
}