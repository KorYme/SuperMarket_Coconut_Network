using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ReadyCanvasManager : BasicManager
{
    public static ReadyCanvasManager Instance;

    [Serializable]
    private struct ReadyButtonState
    {
        [field: SerializeField] public string ButtonText { get; set; }
        [field: SerializeField] public Color ButtonColor { get; set; }
    }
    
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text buttonText;
    [SerializeField] private ReadyButtonState waitingState;
    [SerializeField] private ReadyButtonState readyState;
    
    public bool IsReady { get; private set; }
    private uint PlayerId = NetworkConstants.MAX_PLAYERS_NUMBER;
    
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

    public void Init(PlayerConnectionPacketData data)
    {
        canvasGroup.alpha = 1;
        PlayerId = data.PlayerId;
        switch (data.ServerStateType)
        {
            case ServerStateType.WaitingForPlayersReady:
            case ServerStateType.LaunchingGame:
                SetButton(true);
                break;
        }
    }

    public void SetButton(bool isEnabled)
    {
        IsReady = isEnabled;
        buttonText.text = !IsReady ? waitingState.ButtonText : readyState.ButtonText;
        ColorBlock cb = button.colors;
        // Colors doesn't work
        cb.normalColor = !IsReady ? waitingState.ButtonColor : readyState.ButtonColor;
        button.colors = cb;
    }
    
    public void OnClick()
    {
        SetButton(!IsReady);
        SendPacket(new PlayerReadyPacketData()
        {
            PlayerId = PlayerId,
            IsReady = this.IsReady,
        });
    }
}
