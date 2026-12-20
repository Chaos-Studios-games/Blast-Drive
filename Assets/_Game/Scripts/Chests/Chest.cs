using UnityEngine;

public class Chest : MonoBehaviour
{
    [SerializeField] private ChestRarity rarity = ChestRarity.Common;

    [SerializeField] private LootTable lootTable;

    private bool isOpened;

    public ChestRarity Rarity => rarity;
    public bool IsOpened => isOpened;

    public bool TryOpen(out ItemData reward)
    {
        reward = null;

        if (isOpened)
            return false;

        if (lootTable == null)
        {
            Debug.LogWarning("Chest has no loot table.");
            return false;
        }

        reward = lootTable.Roll();

        if (reward == null)
        {
            Debug.LogWarning("No valid reward found.");
            return false;
        }

        isOpened = true;

        Debug.Log(
            $"Chest opened: {rarity} | " +
            $"Reward: {reward.DisplayName} | " +
            $"Levels: {reward.UpgradeLevels}"
        );

        Destroy(gameObject);

        return true;
    }
}