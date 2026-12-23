using System.Collections.Generic;
using BlastDrive.Arena;
using UnityEngine;

namespace BlastDrive.Bombs
{
    public class BombManager : MonoBehaviour
    {
        [SerializeField] private ArenaGrid arenaGrid;
        [SerializeField] private Bomb bombPrefab;
        [SerializeField] private ExplosionSystem explosionSystem;
        [SerializeField] private ChestSpawner chestSpawner;
        private readonly Dictionary<Vector3Int, Bomb> bombs
            = new Dictionary<Vector3Int, Bomb>();

        public bool TryPlaceBomb(
            Vector3 worldPosition,
            int explosionRange,
            int ownerPlayerId,
            out Bomb bomb)
        {
            bomb = null;

            Vector3Int cell = arenaGrid.WorldToCell(worldPosition);

            if (!arenaGrid.IsWalkable(cell))
                return false;

            if (chestSpawner != null &&
                chestSpawner.HasChestAtCell(cell))
            {
                return false;
            }

            if (bombs.ContainsKey(cell))
                return false;

            Vector3 position = arenaGrid.GetCellCenter(cell);

            bomb = Instantiate(
                bombPrefab,
                position,
                Quaternion.identity,
                transform
            );

            bomb.Initialize(
                cell,
                explosionRange,
                ownerPlayerId
            );
            bomb.Detonated += OnBombDetonated;

            bombs.Add(cell, bomb);

            return true;
        }

        private void OnBombDetonated(Bomb bomb)
        {
            bomb.Detonated -= OnBombDetonated;

            bombs.Remove(bomb.Cell);

            List<Vector3Int> affectedCells =
                explosionSystem.GetAffectedCells(
                    bomb.Cell,
                    bomb.ExplosionRange
                );

            explosionSystem.DestroyAffectedBlocks(affectedCells);

            explosionSystem.SpawnExplosions(
                affectedCells,
                bomb.OwnerPlayerId
            );

            foreach (Vector3Int cell in affectedCells)
            {
                if (bombs.TryGetValue(cell, out Bomb affectedBomb))
                {
                    affectedBomb.Detonate();
                }
            }
        }
    }
}