using System;
using UnityEngine;

namespace BlastDrive.Bombs
{
    public class Bomb : MonoBehaviour
    {
        [SerializeField] private float fuseTime = 3f;

        public int ExplosionRange { get; private set; }
        public int OwnerPlayerId { get; private set; }
        public Vector3Int Cell { get; private set; }

        public event Action<Bomb> Detonated;
        public event Action<Bomb> Removed;
        private float remainingTime;
        private bool isArmed;

        public void Initialize(
            Vector3Int cell,
            int explosionRange,
            int ownerPlayerId)
        {
            Cell = cell;
            ExplosionRange = Mathf.Max(1, explosionRange);
            OwnerPlayerId = ownerPlayerId;

            remainingTime = fuseTime;
            isArmed = true;

            GetComponent<BombCollision>().Initialize();
        }

        private void Update()
        {
            if (!isArmed)
                return;

            remainingTime -= Time.deltaTime;

            if (remainingTime <= 0f)
            {
                Detonate();
            }
        }

        public void Detonate()
        {
            if (!isArmed)
                return;

            isArmed = false;

            Detonated?.Invoke(this);

            Removed?.Invoke(this);

            Destroy(gameObject);
        }

        public void Cancel()
        {
            if (!isArmed)
                return;

            isArmed = false;

            Removed?.Invoke(this);

            gameObject.SetActive(false);

            Destroy(gameObject);
        }
    }
}