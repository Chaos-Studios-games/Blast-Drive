using System;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

namespace BlastDrive.Arena
{
    public class ArenaGrid : MonoBehaviour
    {
        [SerializeField] private Tilemap groundTilemap;
        [SerializeField] private Tilemap wallsTilemap;
        [SerializeField] private Tilemap destructibleTilemap;

        private BoundsInt initialGroundBounds;
        private BoundsInt initialDestructibleBounds;

        private TileBase[] initialGroundTiles;
        private TileBase[] initialDestructibleTiles;
        public event Action<Vector3Int> BlockDestroyed;

        private void Awake()
        {
            initialGroundBounds = groundTilemap.cellBounds;

            initialGroundTiles = groundTilemap.GetTilesBlock(
                initialGroundBounds
            );

            initialDestructibleBounds =
                destructibleTilemap.cellBounds;

            initialDestructibleTiles =
                destructibleTilemap.GetTilesBlock(
                    initialDestructibleBounds
                );
        }

        public void ResetArena()
        {
            groundTilemap.ClearAllTiles();

            groundTilemap.SetTilesBlock(
                initialGroundBounds,
                initialGroundTiles
            );

            destructibleTilemap.ClearAllTiles();

            destructibleTilemap.SetTilesBlock(
                initialDestructibleBounds,
                initialDestructibleTiles
            );

            Debug.Log("Arena restored.");
        }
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

        public List<Vector3Int> GetWalkableCells()
        {
            List<Vector3Int> cells = new();

            foreach (Vector3Int cell
                in groundTilemap.cellBounds.allPositionsWithin)
            {
                if (IsWalkable(cell))
                {
                    cells.Add(cell);
                }
            }

            return cells;
        }

        public bool TryCollapseCell(Vector3Int cell)
        {
            if (!IsWalkable(cell))
                return false;

            groundTilemap.SetTile(cell, null);

            return true;
        }
    }
}