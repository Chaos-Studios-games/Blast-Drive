using System;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace BlastDrive.Arena
{
    public class ArenaGrid : MonoBehaviour
    {
        [SerializeField] private Tilemap groundTilemap;
        [SerializeField] private Tilemap wallsTilemap;
        [SerializeField] private Tilemap destructibleTilemap;

        public event Action<Vector3Int> BlockDestroyed;

        public Vector3Int WorldToCell(Vector3 worldPosition)
        {
            return groundTilemap.WorldToCell(worldPosition);
        }

        public Vector3 GetCellCenter(Vector3Int cell)
        {
            return groundTilemap.GetCellCenterWorld(cell);
        }

        public bool HasGround(Vector3Int cell)
        {
            return groundTilemap.HasTile(cell);
        }

        public bool HasWall(Vector3Int cell)
        {
            return wallsTilemap.HasTile(cell);
        }

        public bool HasDestructible(Vector3Int cell)
        {
            return destructibleTilemap.HasTile(cell);
        }

        public bool IsWalkable(Vector3Int cell)
        {
            return HasGround(cell)
                && !HasWall(cell)
                && !HasDestructible(cell);
        }

        public void DestroyBlock(Vector3Int cell)
        {
            if (!HasDestructible(cell))
                return;

            destructibleTilemap.SetTile(cell, null);

            BlockDestroyed?.Invoke(cell);
        }
    }
}