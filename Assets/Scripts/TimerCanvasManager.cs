using System;
using TMPro;
using UnityEngine;

namespace DefaultNamespace
{
    public class TimerCanvasManager : BasicManager
    {
        public static TimerCanvasManager Instance;
        
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TMP_Text textComponent;

        private string format;
        private float timeElapsed;
        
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
            canvasGroup.alpha = 0;
        }
    
        protected override void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
            base.OnDestroy();
        }

        private void FixedUpdate()
        {
            if (canvasGroup.alpha > 0)
            {
                timeElapsed -= Time.fixedDeltaTime;
                if (timeElapsed >= 0)
                {
                    TimeSpan timeSpan = TimeSpan.FromSeconds(timeElapsed);
                    textComponent.text = timeSpan.ToString(format);
                }
            }
        }

        public void OnServerStateUpdate(ServerStateChangePacketData data)
        {
            canvasGroup.alpha = 1;
            switch (data.CurrentServerState)
            {
                case ServerStateType.LaunchingGame:
                case ServerStateType.GameEnded:
                    timeElapsed = NetworkConstants.LAUNCHING_TIME_SECONDS;
                    format = "ss";
                    break;
                case ServerStateType.GameRunning:
                    timeElapsed = NetworkConstants.GAME_TIME_SECONDS;
                    format = "mm':'ss";
                    break;
                default:
                    canvasGroup.alpha = 0;
                    break;
            }
        }
    }
}