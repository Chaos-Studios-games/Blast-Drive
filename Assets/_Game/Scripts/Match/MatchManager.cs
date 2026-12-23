using UnityEngine;

namespace BlastDrive.Match
{
    public class MatchManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private MatchConfig config;
        [SerializeField] private RoundManager roundManager;
        [SerializeField] private ScoreManager scoreManager;
        public MatchState State { get; private set; }
            = MatchState.Waiting;

        public int CurrentRound { get; private set; }

        private void OnEnable()
        {
            if (roundManager != null)
            {
                roundManager.RoundFinished += OnRoundFinished;
            }
        }

        private void OnDisable()
        {
            if (roundManager != null)
            {
                roundManager.RoundFinished -= OnRoundFinished;
            }
        }

        [ContextMenu("Start Match")]
        public void StartMatch()
        {
            if (config == null ||
                roundManager == null ||
                scoreManager == null)
            {
                Debug.LogError("Match references not assigned.");
                return;
            }
            if (State != MatchState.Waiting)
                return;

            if (config == null || roundManager == null)
            {
                Debug.LogError("Match references not assigned.");
                return;
            }

            scoreManager.ResetScores();
            CurrentRound = 0;

            ChangeState(MatchState.Playing);

            StartNextRound();
        }

        [ContextMenu("Start Next Round")]
        public void StartNextRound()
        {
            if (State != MatchState.Playing)
                return;

            if (CurrentRound >= config.RoundCount)
                return;

            if (!roundManager.BeginRound())
                return;

            CurrentRound++;

            Debug.Log(
                $"Round {CurrentRound}/{config.RoundCount}"
            );
        }

        private void OnRoundFinished()
        {
            if (State != MatchState.Playing)
                return;

            Debug.Log($"Round {CurrentRound} finished.");

            if (CurrentRound >= config.RoundCount)
            {
                ChangeState(MatchState.Finished);

                scoreManager.PrintMatchResult();
            }
            else
            {
                scoreManager.PrintScoreboard();

                Debug.Log("Waiting for next round.");
            }
        }

        private void ChangeState(MatchState newState)
        {
            State = newState;

            Debug.Log($"Match State: {State}");
        }
    }
}