using System.Collections.Generic;
using UnityEngine;

namespace BlastDrive.Bombs
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class BombCollision : MonoBehaviour
    {
        [SerializeField] private LayerMask playerLayer;

        private BoxCollider2D bombCollider;

        private readonly List<Collider2D> ignoredPlayers
            = new List<Collider2D>();

        private void Awake()
        {
            bombCollider = GetComponent<BoxCollider2D>();
        }

        public void Initialize()
        {
            Physics2D.SyncTransforms();

            Collider2D[] overlappingPlayers =
                Physics2D.OverlapBoxAll(
                    bombCollider.bounds.center,
                    bombCollider.bounds.size,
                    0f,
                    playerLayer
                );

            foreach (Collider2D player in overlappingPlayers)
            {
                Physics2D.IgnoreCollision(
                    bombCollider,
                    player,
                    true
                );

                ignoredPlayers.Add(player);
            }
        }

        private void FixedUpdate()
        {
            for (int i = ignoredPlayers.Count - 1; i >= 0; i--)
            {
                Collider2D player = ignoredPlayers[i];

                if (player == null ||
                    !player.isActiveAndEnabled)
                {
                    ignoredPlayers.RemoveAt(i);
                    continue;
                }

                if (!bombCollider.bounds.Intersects(player.bounds))
                {
                    Physics2D.IgnoreCollision(
                        bombCollider,
                        player,
                        false
                    );

                    ignoredPlayers.RemoveAt(i);
                }
            }
        }
    }
}