using UnityEngine;
using UnityEngine.Tilemaps;

namespace BlastDrive.Arena
{
    public class ArenaGrid : MonoBehaviour
    {
        [SerializeField] private Tilemap groundTilemap;
        [SerializeField] private Tilemap wallsTilemap;

        public Vector3Int WorldToCell(Vector3 worldPosition)
        {
            return groundTilemap.WorldToCell(worldPosition);
        }

        public Vector3 GetCellCenter(Vector3Int cell)
        {
            return groundTilemap.GetCellCenterWorld(cell);
        }

        public bool IsWalkable(Vector3Int cell)
        {
            return groundTilemap.HasTile(cell)
                && !wallsTilemap.HasTile(cell);
        }
    }
}