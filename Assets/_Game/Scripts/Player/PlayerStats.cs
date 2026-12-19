using UnityEngine;

namespace BlastDrive.Player
{
    public class PlayerStats : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField, Min(0f)]
        private float moveSpeed = 3f;

        [Header("Bombs")]
        [SerializeField, Min(1)]
        private int bombCapacity = 1;

        [SerializeField, Min(1)]
        private int explosionRange = 1;

        [Header("Upgrade Settings")]
        [SerializeField, Min(0.01f)]
        private float moveSpeedPerLevel = 0.5f;

        public float MoveSpeed => moveSpeed;
        public int BombCapacity => bombCapacity;
        public int ExplosionRange => explosionRange;

        public void ApplyUpgrade(ItemData item)
        {
            if (item == null || item.UpgradeLevels <= 0)
                return;

            int levels = item.UpgradeLevels;

            switch (item.EffectType)
            {
                case ItemEffectType.BombCapacity:
                    bombCapacity += levels;
                    break;

                case ItemEffectType.ExplosionRange:
                    explosionRange += levels;
                    break;

                case ItemEffectType.MovementSpeed:
                    moveSpeed += levels * moveSpeedPerLevel;
                    break;
            }

            Debug.Log(
                $"Upgrade applied: {item.DisplayName} | " +
                $"Speed: {moveSpeed} | " +
                $"Capacity: {bombCapacity} | " +
                $"Range: {explosionRange}"
            );
        }
    }
}