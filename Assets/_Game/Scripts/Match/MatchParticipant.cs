using BlastDrive.Player;

namespace BlastDrive.Match
{
    public class MatchParticipant
    {
        public int PlayerId { get; }
        public string DisplayName { get; }
        public int Score { get; private set; }
        public int Eliminations { get; private set; }
        public int RoundWins { get; private set; }

        public PlayerHealth Avatar { get; private set; }

        public bool IsAlive =>
            Avatar != null && Avatar.IsAlive;

        public MatchParticipant(
            int playerId,
            string displayName
        )
        {
            PlayerId = playerId;
            DisplayName = displayName;
        }

        public void AssignAvatar(PlayerHealth avatar)
        {
            Avatar = avatar;
            Avatar.SetPlayerId(PlayerId);
        }

        public void RegisterElimination(int points)
        {
            Eliminations++;
            Score += points;
        }

        public void RegisterRoundWin(int points)
        {
            RoundWins++;
            Score += points;
        }

        public void ResetScore()
        {
            Score = 0;
            Eliminations = 0;
            RoundWins = 0;
        }
    }
}