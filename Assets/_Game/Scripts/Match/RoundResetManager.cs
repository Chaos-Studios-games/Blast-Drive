using BlastDrive.Arena;
using BlastDrive.Bombs;
using UnityEngine;

namespace BlastDrive.Match
{
    public class RoundResetManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private RoundManager roundManager;
        [SerializeField] private ArenaGrid arenaGrid;
        [SerializeField] private BombManager bombManager;
        [SerializeField] private ExplosionSystem explosionSystem;
        [SerializeField] private ChestSpawner chestSpawner;
        [SerializeField] private CollapseManager collapseManager;
        [SerializeField] private PlayerManager playerManager;

        public bool StopRoundObjects()
        {
            if (roundManager == null ||
                arenaGrid == null ||
                bombManager == null ||
                explosionSystem == null ||
                chestSpawner == null ||
                collapseManager == null ||
                playerManager == null)
            {
                Debug.LogError(
                    "RoundResetManager references not assigned."
                );

                return false;
            }

            if (roundManager.State != RoundState.Finished)
                return false;

            collapseManager.ResetCollapse();

            bombManager.ClearBombs();

            explosionSystem.ClearExplosions();

            return true;
        }

        private void RestoreArenaObjects()
        {
            arenaGrid.ResetArena();

            chestSpawner.ResetChests();
        }

        [ContextMenu("Reset Arena Objects")]
        public void ResetArenaObjects()
        {
            if (!StopRoundObjects())
                return;

            RestoreArenaObjects();

            Debug.Log("Round arena reset completed.");
        }

        public bool TryResetRound()
        {
            if (!StopRoundObjects())
                return false;

            RestoreArenaObjects();

            if (!playerManager.TryResetPlayers())
                return false;

            Debug.Log("Complete round reset successful.");

            return true;
        }
    }
}