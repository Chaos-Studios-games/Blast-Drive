using BlastDrive.Player;
using UnityEngine;

namespace BlastDrive.Bombs
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class ExplosionDamage : MonoBehaviour
    {
        [SerializeField, Min(1)]
        private int damage = 1;

        private int ownerPlayerId;

        public void Initialize(int sourcePlayerId)
        {
            ownerPlayerId = sourcePlayerId;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            PlayerHealth playerHealth =
                other.GetComponentInParent<PlayerHealth>();

            if (playerHealth == null)
                return;

            playerHealth.TryTakeDamage(
                damage,
                ownerPlayerId
            );
        }
    }
}