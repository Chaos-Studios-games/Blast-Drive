using System.Collections.Generic;
using BlastDrive.Arena;
using UnityEngine;

namespace BlastDrive.Bombs
{
    public class BombManager : MonoBehaviour
    {
        [SerializeField] private ArenaGrid arenaGrid;
        [SerializeField] private GameObject bombPrefab;

        private readonly Dictionary<Vector3Int, GameObject> bombs
            = new Dictionary<Vector3Int, GameObject>();

        public bool TryPlaceBomb(Vector3 worldPosition)
        {
            Vector3Int cell = arenaGrid.WorldToCell(worldPosition);

            if (!arenaGrid.IsWalkable(cell))
                return false;

            if (bombs.ContainsKey(cell))
                return false;

            Vector3 position = arenaGrid.GetCellCenter(cell);

            GameObject bomb = Instantiate(
                bombPrefab,
                position,
                Quaternion.identity,
                transform
            );

            bombs.Add(cell, bomb);

            return true;
        }
    }
}