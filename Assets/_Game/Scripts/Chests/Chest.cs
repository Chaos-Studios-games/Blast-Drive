using UnityEngine;

public class Chest : MonoBehaviour
{
    [SerializeField] private ChestRarity rarity = ChestRarity.Common;

    public ChestRarity Rarity => rarity;
}