using System.Collections;
using UnityEngine;

namespace BlastDrive.Match
{
    public class MatchManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private MatchConfig config;
        [SerializeField] private RoundManager roundManager;
        [SerializeField] private ScoreManager scoreManager;
        [SerializeField] private RoundResetManager roundResetManager;

        public MatchState State { get; private set; }
            = MatchState.Waiting;

        public int CurrentRound { get; private set; }

        private Coroutine nextRoundRoutine;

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

            if (nextRoundRoutine != null)
            {
                StopCoroutine(nextRoundRoutine);

                nextRoundRoutine = null;
            }
        }

        [ContextMenu("Start Match")]
        public void StartMatch()
        {
            if (State != MatchState.Waiting)
                return;

            if (config == null ||
                roundManager == null ||
                scoreManager == null ||
                roundResetManager == null)
            {
                Debug.LogError(
                    "Match references not assigned."
                );

                return;
            }

            scoreManager.ResetScores();

            CurrentRound = 0;

            ChangeState(MatchState.Playing);

            if (!StartNextRound())
            {
                ChangeState(MatchState.Waiting);
            }
        }

        private bool StartNextRound()
        {
            if (State != MatchState.Playing)
                return false;

            if (CurrentRound >= config.RoundCount)
                return false;

            if (!roundManager.BeginRound(config))
                return false;

            CurrentRound++;

            Debug.Log(
                $"Round {CurrentRound}/{config.RoundCount}"
            );

            return true;
        }

        private void OnRoundFinished()
        {
            if (State != MatchState.Playing)
                return;

            Debug.Log($"Round {CurrentRound} finished.");

            bool cleaned =
                roundResetManager.StopRoundObjects();

            if (CurrentRound >= config.RoundCount)
            {
                ChangeState(MatchState.Finished);

                scoreManager.PrintMatchResult();

                return;
            }

            scoreManager.PrintScoreboard();

            if (!cleaned)
                return;

            if (nextRoundRoutine == null)
            {
                nextRoundRoutine = StartCoroutine(
                    PrepareNextRound()
                );
            }
        }

        private IEnumerator PrepareNextRound()
        {
            Debug.Log("Preparing next round...");

            yield return new WaitForSeconds(
                config.RoundIntervalSeconds
            );

            nextRoundRoutine = null;

            if (!roundResetManager.TryResetRound())
            {
                Debug.LogError("Round reset failed.");

                yield break;
            }

            if (!StartNextRound())
            {
                Debug.LogError("Unable to start next round.");
            }
        }

        private void ChangeState(MatchState newState)
        {
            State = newState;

            Debug.Log($"Match State: {State}");
        }
    }
}