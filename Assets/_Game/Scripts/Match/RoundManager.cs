using System;
using UnityEngine;

namespace BlastDrive.Match
{
    public class RoundManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerManager playerManager;
        [SerializeField] private ScoreManager scoreManager;
        public RoundState State { get; private set; }
            = RoundState.Waiting;

        public event Action RoundFinished;

        public bool BeginRound()
        {
            if (State != RoundState.Waiting &&
                State != RoundState.Finished)
            {
                return false;
            }

            if (playerManager == null || scoreManager == null)
            {
                Debug.LogError("Round references not assigned.");
                return false;
            }

            if (playerManager.Participants.Count < 2)
            {
                Debug.LogWarning("Not enough participants.");
                return false;
            }

            if (playerManager.GetAliveCount() !=
                playerManager.Participants.Count)
            {
                Debug.LogWarning("Players must be reset first.");
                return false;
            }

            ChangeState(RoundState.Countdown);

            return true;
        }

        [ContextMenu("Start Playing")]
        public void StartPlaying()
        {
            if (State != RoundState.Countdown)
                return;

            ChangeState(RoundState.Playing);
        }

        [ContextMenu("Start Collapse")]
        public void StartCollapse()
        {
            if (State != RoundState.Playing)
                return;

            ChangeState(RoundState.Collapse);
        }

        [ContextMenu("Finish Round")]
        [ContextMenu("Finish Round")]
        public void FinishRound()
        {
            if (State != RoundState.Playing &&
                State != RoundState.Collapse)
            {
                return;
            }

            ChangeState(RoundState.Finished);

            if (playerManager.GetAliveCount() == 1)
            {
                foreach (MatchParticipant participant
                    in playerManager.Participants)
                {
                    if (!participant.IsAlive)
                        continue;

                    scoreManager.AwardRoundWin(participant);

                    break;
                }
            }
            else
            {
                Debug.Log("Round finished without a winner.");
            }

            RoundFinished?.Invoke();
        }

        private void ChangeState(RoundState newState)
        {
            State = newState;

            Debug.Log($"Round State: {State}");
        }

        private void LateUpdate()
        {
            if (State != RoundState.Playing &&
                State != RoundState.Collapse)
            {
                return;
            }

            if (playerManager.GetAliveCount() <= 1)
            {
                FinishRound();
            }
        }
    }
}