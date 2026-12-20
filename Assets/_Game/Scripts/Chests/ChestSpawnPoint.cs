using UnityEngine;

public class ChestSpawnPoint : MonoBehaviour
{
    [SerializeField] private ChestRarity rarity = ChestRarity.Common;

    public ChestRarity Rarity => rarity;

    private void OnDrawGizmos()
    {
        Gizmos.color = rarity == ChestRarity.Rare
            ? new Color(0.63f, 0.48f, 0.92f)
            : new Color(0.40f, 0.64f, 0.44f);

        Gizmos.DrawWireCube(
            transform.position,
            new Vector3(0.8f, 0.8f, 0.1f)
        );
    }
}