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
        public int PlayerId { get; private set; }
        public int EliminatedByPlayerId { get; private set; }
        public bool IsAlive => CurrentHealth > 0;
        public bool CanAct { get; private set; }
        public event Action<PlayerHealth> Died;

        private float invulnerableUntil;

        private void Awake()
        {
            CurrentHealth = maxHealth;
        }

        public void SetPlayerId(int playerId)
        {
            PlayerId = playerId;
        }

        public bool TryTakeDamage(
            int amount,
            int sourcePlayerId = 0)
        {
            if (!CanAct || !IsAlive || amount <= 0)
                return false;

            if (Time.time < invulnerableUntil)
                return false;

            CurrentHealth = Mathf.Max(
                0,
                CurrentHealth - amount
            );

            invulnerableUntil =
                Time.time + invulnerabilityDuration;

            Debug.Log(
                $"{name}: {CurrentHealth}/{maxHealth} HP"
            );

            if (!IsAlive)
            {
                EliminatedByPlayerId = sourcePlayerId;

                Die();
            }

            return true;
        }

        public void SetGameplayEnabled(bool enabled)
        {
            CanAct = enabled && IsAlive;
        }

        public void Eliminate(int sourcePlayerId = 0)
        {
            if (!IsAlive)
                return;

            CurrentHealth = 0;
            EliminatedByPlayerId = sourcePlayerId;

            Die();
        }

        private void Die()
        {
            Debug.Log(
                $"{name} was eliminated by Player ID: " +
                $"{EliminatedByPlayerId}"
            );

            Died?.Invoke(this);

            gameObject.SetActive(false);
        }
    }
}