using UnityEngine;
using BlastDrive.Arena;

namespace BlastDrive.Match
{
    public class PlayerSpawnManager : MonoBehaviour
    {
        [SerializeField] private ArenaGrid arenaGrid;

        [SerializeField] private PlayerSpawnPoint[] spawnPoints;

        public int SpawnPointCount => spawnPoints?.Length ?? 0;

        public bool TryGetSpawnPosition(
            int playerIndex,
            out Vector3 position
        )
        {
            position = Vector3.zero;

            if (arenaGrid == null || spawnPoints == null)
                return false;

            if (playerIndex < 0 || playerIndex >= spawnPoints.Length)
                return false;

            PlayerSpawnPoint point = spawnPoints[playerIndex];

            if (point == null)
                return false;

            Vector3Int cell = arenaGrid.WorldToCell(
                point.transform.position
            );

            if (!arenaGrid.IsWalkable(cell))
                return false;

            for (int i = 0; i < playerIndex; i++)
            {
                if (spawnPoints[i] == null)
                    continue;

                Vector3Int otherCell = arenaGrid.WorldToCell(
                    spawnPoints[i].transform.position
                );

                if (cell == otherCell)
                    return false;
            }

            position = arenaGrid.GetCellCenter(cell);

            return true;
        }

        [ContextMenu("Validate Spawn Points")]
        private void ValidateSpawnPoints()
        {
            for (int i = 0; i < SpawnPointCount; i++)
            {
                if (TryGetSpawnPosition(i, out Vector3 position))
                {
                    Debug.Log(
                        $"Player {i + 1} spawn: {position}"
                    );
                }
                else
                {
                    Debug.LogWarning(
                        $"Invalid spawn point for Player {i + 1}"
                    );
                }
            }
        }
    }
}