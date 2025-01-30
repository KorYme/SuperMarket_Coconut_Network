using System;
using UnityEngine;

namespace DefaultNamespace
{
    public class TimerCanvasManager : BasicManager
    {
        public static TimerCanvasManager Instance;
        
        [SerializeField] private CanvasGroup launchTimerCanvasGroup;
        [SerializeField] private CanvasGroup gameTimerCanvasGroup;
        
        protected override void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }
            base.Awake();
        }
    
        protected override void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
            base.OnDestroy();
        }

        public void OnServerStateUpdate(ServerStateChangePacketData data)
        {
            launchTimerCanvasGroup.alpha = 0;
            gameTimerCanvasGroup.alpha = 0;
            switch (data.CurrentServerState)
            {
                case ServerStateType.LaunchingGame:
                    break;
                case ServerStateType.GameRunning:
                    break;
                case ServerStateType.GameEnded:
                    // Small timer ?
                    break;
                default:
                    break;
            }
        }
    }
}