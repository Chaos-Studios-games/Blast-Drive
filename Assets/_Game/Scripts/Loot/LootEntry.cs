using System;
using UnityEngine;

[Serializable]
public class LootEntry
{
    [SerializeField] private ItemData item;

    [Min(1)]
    [SerializeField] private int weight = 1;

    public ItemData Item => item;
    public int Weight => weight;
}