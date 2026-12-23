using UnityEngine;

namespace BlastDrive.Match
{
    public class PlayerSpawnPoint : MonoBehaviour
    {
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.cyan;

            Gizmos.DrawWireCube(
                transform.position,
                new Vector3(0.8f, 0.8f, 0.1f)
            );

            Gizmos.DrawWireSphere(
                transform.position,
                0.2f
            );
        }
    }
}