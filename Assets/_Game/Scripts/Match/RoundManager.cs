using System;
using UnityEngine;

namespace BlastDrive.Match
{
    public class RoundManager : MonoBehaviour
    {
        public RoundState State { get; private set; }
            = RoundState.Waiting;

        public event Action RoundFinished;

        public bool BeginRound()
        {
            if (State != RoundState.Waiting &&
                State != RoundState.Finished)
            {
                return false;
            }

            ChangeState(RoundState.Countdown);

            return true;
        }

        [ContextMenu("Start Playing")]
        public void StartPlaying()
        {
            if (State != RoundState.Countdown)
                return;

            ChangeState(RoundState.Playing);
        }

        [ContextMenu("Start Collapse")]
        public void StartCollapse()
        {
            if (State != RoundState.Playing)
                return;

            ChangeState(RoundState.Collapse);
        }

        [ContextMenu("Finish Round")]
        public void FinishRound()
        {
            if (State != RoundState.Playing &&
                State != RoundState.Collapse)
            {
                return;
            }

            ChangeState(RoundState.Finished);

            RoundFinished?.Invoke();
        }

        private void ChangeState(RoundState newState)
        {
            State = newState;

            Debug.Log($"Round State: {State}");
        }
    }
}