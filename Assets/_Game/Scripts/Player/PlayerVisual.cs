using UnityEngine;

namespace BlastDrive.Player
{
    public class PlayerVisual : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private SpriteRenderer playerIndicator;

        public void SetPlayerColor(Color color)
        {
            if (playerIndicator == null)
                return;

            playerIndicator.color = color;
        }
    }
}