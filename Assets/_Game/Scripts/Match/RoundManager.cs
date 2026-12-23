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
        public float CountdownRemaining { get; private set; }

        public float RoundTimeRemaining { get; private set; }
        public event Action RoundFinished;

        public bool BeginRound(MatchConfig config)
        {
            if (State != RoundState.Waiting &&
                State != RoundState.Finished)
            {
                return false;
            }

            if (config == null ||
                playerManager == null ||
                scoreManager == null)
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

            CountdownRemaining = config.CountdownSeconds;
            RoundTimeRemaining = config.TimeLimitSeconds;

            ChangeState(RoundState.Countdown);

            return true;
        }

        [ContextMenu("Start Playing")]
        public void StartPlaying()
        {
            if (State != RoundState.Countdown)
                return;

            CountdownRemaining = 0f;

            ChangeState(RoundState.Playing);
        }

        [ContextMenu("Start Collapse")]
        public void StartCollapse()
        {
            if (State != RoundState.Playing)
                return;

            RoundTimeRemaining = 0f;

            ChangeState(RoundState.Collapse);
        }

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

        private void Update()
        {
            switch (State)
            {
                case RoundState.Countdown:

                    CountdownRemaining = Mathf.Max(
                        0f,
                        CountdownRemaining - Time.deltaTime
                    );

                    if (CountdownRemaining <= 0f)
                    {
                        StartPlaying();
                    }

                    break;

                case RoundState.Playing:

                    RoundTimeRemaining = Mathf.Max(
                        0f,
                        RoundTimeRemaining - Time.deltaTime
                    );

                    if (RoundTimeRemaining <= 0f &&
                        playerManager.GetAliveCount() > 1)
                    {
                        StartCollapse();
                    }

                    break;
            }
        }

        private void ChangeState(RoundState newState)
        {
            State = newState;

            bool gameplayEnabled =
                State == RoundState.Playing ||
                State == RoundState.Collapse;

            playerManager.SetGameplayEnabled(gameplayEnabled);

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


        [ContextMenu("Print Timer")]
        private void PrintTimer()
        {
            Debug.Log(
                $"State: {State} | " +
                $"Countdown: {CountdownRemaining:F1}s | " +
                $"Round Time: {RoundTimeRemaining:F1}s"
            );
        }
    }
}