using UnityEngine;

public class Chest : MonoBehaviour
{
    [SerializeField] private ChestRarity rarity = ChestRarity.Common;

    private bool isOpened;

    public ChestRarity Rarity => rarity;
    public bool IsOpened => isOpened;

    public bool TryOpen()
    {
        if (isOpened)
            return false;

        isOpened = true;

        Debug.Log($"Chest opened: {rarity}");

        Destroy(gameObject);

        return true;
    }
}