using UnityEngine;

namespace BlastDrive.Player
{
    public class PlayerStats : MonoBehaviour
    {
        [SerializeField, Min(0f)]
        private float moveSpeed = 3f;

        [SerializeField, Min(1)]
        private int bombCapacity = 1;

        [SerializeField, Min(1)]
        private int explosionRange = 1;

        public float MoveSpeed => moveSpeed;

        public int BombCapacity => bombCapacity;

        public int ExplosionRange => explosionRange;
    }
}