using BlastDrive.Player;

namespace BlastDrive.Match
{
    public class MatchParticipant
    {
        public int PlayerId { get; }
        public string DisplayName { get; }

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
        }
    }
}