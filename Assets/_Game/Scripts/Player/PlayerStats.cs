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

        [Header("Stat Limits")]
        [SerializeField, Min(0.01f)]
        private float maxMoveSpeed = 6f;

        [SerializeField, Min(1)]
        private int maxBombCapacity = 5;

        [SerializeField, Min(1)]
        private int maxExplosionRange = 5;

        public float MoveSpeed => moveSpeed;
        public int BombCapacity => bombCapacity;
        public int ExplosionRange => explosionRange;

        private void Awake()
        {
            moveSpeed = Mathf.Clamp(
                moveSpeed, 0f, maxMoveSpeed
            );

            bombCapacity = Mathf.Clamp(
                bombCapacity, 1, maxBombCapacity
            );

            explosionRange = Mathf.Clamp(
                explosionRange, 1, maxExplosionRange
            );
        }

        public void ApplyUpgrade(ItemData item)
        {
            if (item == null || item.UpgradeLevels <= 0)
                return;

            int levels = item.UpgradeLevels;

            float previousSpeed = moveSpeed;
            int previousCapacity = bombCapacity;
            int previousRange = explosionRange;

            switch (item.EffectType)
            {
                case ItemEffectType.BombCapacity:
                    bombCapacity = Mathf.Min(
                        bombCapacity + levels,
                        maxBombCapacity
                    );
                    break;

                case ItemEffectType.ExplosionRange:
                    explosionRange = Mathf.Min(
                        explosionRange + levels,
                        maxExplosionRange
                    );
                    break;

                case ItemEffectType.MovementSpeed:
                    moveSpeed = Mathf.Min(
                        moveSpeed + levels * moveSpeedPerLevel,
                        maxMoveSpeed
                    );
                    break;
            }

            bool upgraded =
                !Mathf.Approximately(previousSpeed, moveSpeed)
                || previousCapacity != bombCapacity
                || previousRange != explosionRange;

            if (!upgraded)
            {
                Debug.Log(
                    $"Stat limit reached: {item.DisplayName}"
                );

                return;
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