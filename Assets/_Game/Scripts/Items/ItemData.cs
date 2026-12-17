using UnityEngine;

[CreateAssetMenu(
    fileName = "NewItem",
    menuName = "Blast Drive/Items/Item Data"
)]
public class ItemData : ScriptableObject
{
    [Header("General")]
    [SerializeField] private string displayName;

    [Header("Effect")]
    [SerializeField] private ItemEffectType effectType;

    [Min(1)]
    [SerializeField] private int upgradeLevels = 1;

    public string DisplayName => displayName;
    public ItemEffectType EffectType => effectType;
    public int UpgradeLevels => upgradeLevels;
}