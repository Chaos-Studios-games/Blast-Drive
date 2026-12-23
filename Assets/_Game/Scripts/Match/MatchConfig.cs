using UnityEngine;

namespace BlastDrive.Match
{
    [CreateAssetMenu(
        fileName = "NewMatchConfig",
        menuName = "Blast Drive/Match/Match Config"
    )]
    public class MatchConfig : ScriptableObject
    {
        [Header("General")]
        [SerializeField] private string displayName;

        [SerializeField]
        private GameModeType gameMode
            = GameModeType.ClassicBattle;

        [SerializeField]
        private MatchFormat format
            = MatchFormat.FreeForAll;

        [Header("Rules")]
        [SerializeField, Min(1)]
        private int maxPlayers = 4;

        [SerializeField, Min(1f)]
        private float timeLimitSeconds = 180f;

        [SerializeField, Min(1)]
        private int roundCount = 3;

        [SerializeField, Min(0f)]
        private float countdownSeconds = 3f;

        [SerializeField, Min(0f)]
        private float roundIntervalSeconds = 3f;

        public string DisplayName => displayName;
        public GameModeType GameMode => gameMode;
        public MatchFormat Format => format;
        public int MaxPlayers => maxPlayers;
        public float TimeLimitSeconds => timeLimitSeconds;
        public int RoundCount => roundCount;
        public float CountdownSeconds => countdownSeconds;
        public float RoundIntervalSeconds => roundIntervalSeconds;
    }
}