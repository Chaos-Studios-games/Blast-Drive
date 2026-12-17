using System;
using UnityEngine;

namespace BlastDrive.Player
{
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField, Min(1)]
        private int maxHealth = 2;

        [SerializeField, Min(0f)]
        private float invulnerabilityDuration = 0.6f;

        public int CurrentHealth { get; private set; }

        public bool IsAlive => CurrentHealth > 0;

        public event Action<PlayerHealth> Died;

        private float invulnerableUntil;

        private void Awake()
        {
            CurrentHealth = maxHealth;
        }

        public bool TryTakeDamage(int amount)
        {
            if (!IsAlive || amount <= 0)
                return false;

            if (Time.time < invulnerableUntil)
                return false;

            CurrentHealth = Mathf.Max(
                0,
                CurrentHealth - amount
            );

            invulnerableUntil =
                Time.time + invulnerabilityDuration;

            Debug.Log($"{name}: {CurrentHealth}/{maxHealth} HP");

            if (!IsAlive)
            {
                Die();
            }

            return true;
        }

        private void Die()
        {
            Debug.Log($"{name} was eliminated.");

            Died?.Invoke(this);

            gameObject.SetActive(false);
        }
    }
}