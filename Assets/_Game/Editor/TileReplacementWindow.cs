using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace BlastDrive.EditorTools
{
    public class TileReplacementWindow : EditorWindow
    {
        private Tilemap tilemap;
        private TileBase oldTile;
        private TileBase newTile;

        [MenuItem("Blast Drive/Tools/Replace Tiles")]
        public static void Open()
        {
            GetWindow<TileReplacementWindow>(
                "Replace Tiles"
            );
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField(
                "Tile Replacement",
                EditorStyles.boldLabel
            );

            tilemap = (Tilemap)EditorGUILayout.ObjectField(
                "Tilemap", tilemap, typeof(Tilemap), true
            );

            oldTile = (TileBase)EditorGUILayout.ObjectField(
                "Old Tile", oldTile, typeof(TileBase), false
            );

            newTile = (TileBase)EditorGUILayout.ObjectField(
                "New Tile", newTile, typeof(TileBase), false
            );

            bool canReplace =
                !EditorApplication.isPlaying &&
                tilemap != null &&
                oldTile != null &&
                newTile != null &&
                oldTile != newTile;

            using (new EditorGUI.DisabledScope(!canReplace))
            {
                if (GUILayout.Button("Replace Tiles"))
                {
                    ReplaceTiles();
                }
            }
        }

        private void ReplaceTiles()
        {
            if (!tilemap.ContainsTile(oldTile))
            {
                Debug.LogWarning("Old tile not found.");
                return;
            }

            Undo.RegisterCompleteObjectUndo(
                tilemap, "Replace Tiles"
            );

            tilemap.SwapTile(oldTile, newTile);

            tilemap.color = Color.white;

            EditorUtility.SetDirty(tilemap);

            EditorSceneManager.MarkSceneDirty(
                tilemap.gameObject.scene
            );

            Debug.Log($"Tiles replaced in {tilemap.name}.");
        }
    }
}