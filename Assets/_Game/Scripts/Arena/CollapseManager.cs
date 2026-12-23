using System.Collections.Generic;
using BlastDrive.Match;
using UnityEngine;
using BlastDrive.Bombs;

namespace BlastDrive.Arena
{
    public class CollapseManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private ArenaGrid arenaGrid;
        [SerializeField] private RoundManager roundManager;
        [SerializeField] private PlayerManager playerManager;
        [SerializeField] private GameObject warningVisual;
        [SerializeField] private BombManager bombManager;
        [SerializeField] private ChestSpawner chestSpawner;

        [Header("Collapse Settings")]
        [SerializeField, Min(0.1f)]
        private float warningDuration = 0.75f;

        [SerializeField, Min(0.1f)]
        private float collapseInterval = 0.25f;

        private readonly HashSet<Vector3Int> collapsedCells = new();

        private Vector3Int pendingCell;

        private bool isRunning;
        private bool hasPendingCell;
        private bool hasExhaustedCells;

        private float nextActionTime;

        private void Update()
        {
            if (arenaGrid == null ||
                roundManager == null ||
                playerManager == null ||
                warningVisual == null)
            {
                return;
            }

            if (roundManager.State != RoundState.Collapse)
            {
                if (isRunning)
                    StopCollapse();

                return;
            }

            if (!isRunning)
                BeginCollapse();

            if (!hasExhaustedCells &&
                Time.time >= nextActionTime)
            {
                if (hasPendingCell)
                {
                    CollapsePendingCell();
                }
                else
                {
                    SelectNextCell();
                }
            }

            CheckPlayers();
        }

        private void BeginCollapse()
        {
            isRunning = true;
            hasPendingCell = false;
            hasExhaustedCells = false;

            collapsedCells.Clear();

            nextActionTime = Time.time;

            Debug.Log("Arena collapse started.");
        }

        private void SelectNextCell()
        {
            List<Vector3Int> availableCells =
                arenaGrid.GetWalkableCells();

            if (availableCells.Count == 0)
            {
                hasExhaustedCells = true;
                return;
            }

            int randomIndex = Random.Range(
                0,
                availableCells.Count
            );

            pendingCell = availableCells[randomIndex];

            hasPendingCell = true;

            warningVisual.transform.position =
                arenaGrid.GetCellCenter(pendingCell);

            warningVisual.SetActive(true);

            nextActionTime =
                Time.time + warningDuration;
        }

        private void CollapsePendingCell()
        {
            warningVisual.SetActive(false);

            if (arenaGrid.TryCollapseCell(pendingCell))
            {
                collapsedCells.Add(pendingCell);

                if (bombManager != null)
                {
                    bombManager.RemoveBombAtCell(pendingCell);
                }

                if (chestSpawner != null)
                {
                    chestSpawner.RemoveChestAtCell(pendingCell);
                }
            }

            hasPendingCell = false;

            nextActionTime =
                Time.time + collapseInterval;
        }
        private void CheckPlayers()
        {
            foreach (MatchParticipant participant
                in playerManager.Participants)
            {
                if (!participant.IsAlive)
                    continue;

                Vector3Int playerCell =
                    arenaGrid.WorldToCell(
                        participant.Avatar.transform.position
                    );

                if (collapsedCells.Contains(playerCell))
                {
                    participant.Avatar.Eliminate();
                }
            }
        }

        private void StopCollapse()
        {
            isRunning = false;
            hasPendingCell = false;

            warningVisual.SetActive(false);

            Debug.Log("Arena collapse stopped.");
        }

        public void ResetCollapse()
        {
            if (isRunning)
                StopCollapse();

            collapsedCells.Clear();

            hasPendingCell = false;
            hasExhaustedCells = false;

            warningVisual.SetActive(false);
        }
    }
}