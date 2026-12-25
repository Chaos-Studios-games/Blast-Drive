using System.Collections.Generic;
using UnityEngine;
using BlastDrive.Player;
using BlastDrive.Bombs;
using System;

namespace BlastDrive.Match
{
    public class PlayerManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private MatchConfig config;
        [SerializeField] private PlayerSpawnManager spawnManager;
        [SerializeField] private BombManager bombManager;

        [Header("Prefabs")]
        [SerializeField] private PlayerHealth playerPrefab;
        [SerializeField] private PlayerHealth testDummyPrefab;
        [SerializeField] private Transform charactersParent;

        [Header("Testing")]
        [SerializeField, Min(1)]
        private int testPlayerCount = 4;

        private readonly List<MatchParticipant> participants = new();
        public event Action<MatchParticipant, int> ParticipantEliminated;
        private readonly Color[] playerColors =
        {
            new Color(0.38f, 0.65f, 0.98f),
            new Color(0.97f, 0.44f, 0.44f),
            new Color(0.29f, 0.87f, 0.50f),
            new Color(0.66f, 0.48f, 0.92f)
        };

        public IReadOnlyList<MatchParticipant> Participants
            => participants;

        private void Start()
        {
            SpawnTestPlayers();
        }

        private void SpawnTestPlayers()
        {
            if (config == null ||
                spawnManager == null ||
                bombManager == null ||
                playerPrefab == null ||
                testDummyPrefab == null ||
                charactersParent == null)
            {
                Debug.LogError("PlayerManager references not assigned.");
                return;
            }

            int count = Mathf.Min(
                testPlayerCount, config.MaxPlayers
            );

            Vector3[] positions = new Vector3[count];

            for (int i = 0; i < count; i++)
            {
                if (!spawnManager.TryGetSpawnPosition(
                    i, out positions[i]))
                {
                    Debug.LogError($"Invalid spawn for Player {i + 1}");
                    return;
                }
            }

            for (int i = 0; i < count; i++)
            {
                CreateParticipant(i, positions[i]);
            }

            Debug.Log($"Total participants: {participants.Count}");
        }

        private void CreateParticipant(
            int index,
            Vector3 position)
        {
            MatchParticipant participant = new(
                index + 1,
                $"Player {index + 1}"
            );

            participants.Add(participant);

            SpawnAvatar(participant, index, position);

            Debug.Log(
                $"Participant registered: {participant.DisplayName}"
            );
        }

        private void SpawnAvatar(
            MatchParticipant participant,
            int index,
            Vector3 position)
        {
            PlayerHealth selectedPrefab = index == 0
                ? playerPrefab
                : testDummyPrefab;

            PlayerHealth avatar = Instantiate(
                selectedPrefab,
                position,
                Quaternion.identity,
                charactersParent
            );

            avatar.gameObject.name = participant.DisplayName;

            PlayerBombPlacement bombPlacement =
                avatar.GetComponent<PlayerBombPlacement>();

            if (bombPlacement != null)
            {
                bombPlacement.SetBombManager(bombManager);
            }

            PlayerVisual visual =
                avatar.GetComponentInChildren<PlayerVisual>();

            if (visual != null)
            {
                visual.SetPlayerColor(
                    playerColors[index % playerColors.Length]
                );
            }

            participant.AssignAvatar(avatar);

            avatar.SetGameplayEnabled(false);

            avatar.Died += OnPlayerDied;
        }

        public bool TryResetPlayers()
        {
            Vector3[] positions =
                new Vector3[participants.Count];

            for (int i = 0; i < participants.Count; i++)
            {
                if (!spawnManager.TryGetSpawnPosition(
                    i, out positions[i]))
                {
                    Debug.LogError(
                        $"Invalid spawn for Player {i + 1}"
                    );

                    return false;
                }
            }

            foreach (MatchParticipant participant in participants)
            {
                PlayerHealth avatar = participant.Avatar;

                if (avatar == null)
                    continue;

                avatar.Died -= OnPlayerDied;

                avatar.gameObject.SetActive(false);

                Destroy(avatar.gameObject);
            }

            for (int i = 0; i < participants.Count; i++)
            {
                SpawnAvatar(
                    participants[i],
                    i,
                    positions[i]
                );
            }

            Debug.Log("All player avatars restored.");

            return true;
        }

        private void OnPlayerDied(PlayerHealth avatar)
        {
            foreach (MatchParticipant participant in participants)
            {
                if (participant.Avatar != avatar)
                    continue;

                Debug.Log(
                    $"Participant eliminated: {participant.DisplayName}"
                );

                Debug.Log($"Alive players: {GetAliveCount()}");

                ParticipantEliminated?.Invoke(
                    participant,
                    avatar.EliminatedByPlayerId
                );

                break;
            }
        }

        public int GetAliveCount()
        {
            int count = 0;

            foreach (MatchParticipant participant in participants)
            {
                if (participant.IsAlive)
                    count++;
            }

            return count;
        }

        private void OnDestroy()
        {
            foreach (MatchParticipant participant in participants)
            {
                if (participant.Avatar != null)
                {
                    participant.Avatar.Died -= OnPlayerDied;
                }
            }
        }


        public void SetGameplayEnabled(bool enabled)
        {
            foreach (MatchParticipant participant in participants)
            {
                if (!participant.IsAlive)
                    continue;

                participant.Avatar.SetGameplayEnabled(enabled);

                if (!enabled &&
                    participant.Avatar.TryGetComponent<Rigidbody2D>(
                        out Rigidbody2D rb))
                {
                    rb.linearVelocity = Vector2.zero;
                }
            }
        }
    }
}