using UnityEngine;
using System.Collections.Generic;

namespace BlastDrive.Match
{
    public class ScoreManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerManager playerManager;
        [SerializeField] private RoundManager roundManager;
        [Header("Scoring Rules")]
        [SerializeField, Min(0)]
        private int eliminationPoints = 1;

        [SerializeField, Min(0)]
        private int roundWinPoints = 3;

        private void OnEnable()
        {
            if (playerManager == null)
            {
                Debug.LogError(
                    "ScoreManager: PlayerManager not assigned."
                );

                return;
            }

            playerManager.ParticipantEliminated +=
                OnParticipantEliminated;
        }

        private void OnDisable()
        {
            if (playerManager != null)
            {
                playerManager.ParticipantEliminated -=
                    OnParticipantEliminated;
            }
        }

        private void OnParticipantEliminated(
            MatchParticipant victim,
            int killerId)
        {
            if (roundManager == null)
                return;

            if (roundManager.State != RoundState.Playing &&
                roundManager.State != RoundState.Collapse)
            {
                return;
            }
            if (killerId <= 0)
                return;

            if (killerId == victim.PlayerId)
                return;

            foreach (MatchParticipant participant
                in playerManager.Participants)
            {
                if (participant.PlayerId != killerId)
                    continue;

                participant.RegisterElimination(
                    eliminationPoints
                );

                Debug.Log(
                    $"{participant.DisplayName} gained " +
                    $"{eliminationPoints} point(s). " +
                    $"Total: {participant.Score}"
                );

                break;
            }
        }

        public void AwardRoundWin(MatchParticipant winner)
        {
            if (winner == null)
                return;

            winner.RegisterRoundWin(roundWinPoints);

            Debug.Log(
                $"{winner.DisplayName} won the round! " +
                $"+{roundWinPoints} points. " +
                $"Total: {winner.Score}"
            );
        }

        public void ResetScores()
        {
            foreach (MatchParticipant participant
                in playerManager.Participants)
            {
                participant.ResetScore();
            }
        }

        [ContextMenu("Print Scoreboard")]
        public void PrintScoreboard()
        {
            Debug.Log("===== SCOREBOARD =====");

            foreach (MatchParticipant participant
                in playerManager.Participants)
            {
                Debug.Log(
                    $"{participant.DisplayName} | " +
                    $"Score: {participant.Score} | " +
                    $"Eliminations: {participant.Eliminations} | " +
                    $"Round Wins: {participant.RoundWins}"
                );
            }
        }

        public void PrintMatchResult()
        {
            int highestScore = int.MinValue;

            List<string> leaders = new();

            foreach (MatchParticipant participant
                in playerManager.Participants)
            {
                if (participant.Score > highestScore)
                {
                    highestScore = participant.Score;

                    leaders.Clear();
                    leaders.Add(participant.DisplayName);
                }
                else if (participant.Score == highestScore)
                {
                    leaders.Add(participant.DisplayName);
                }
            }

            PrintScoreboard();

            if (leaders.Count == 0)
                return;

            if (leaders.Count == 1)
            {
                Debug.Log(
                    $"Match Winner: {leaders[0]} | " +
                    $"Score: {highestScore}"
                );
            }
            else
            {
                Debug.Log(
                    $"Match Draw: {string.Join(", ", leaders)} | " +
                    $"Score: {highestScore}"
                );
            }
        }
    }
}