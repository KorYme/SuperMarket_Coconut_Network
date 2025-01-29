using System;
using ENet6;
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

    private bool isReady;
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
        isReady = isEnabled;
        buttonText.text = !isReady ? waitingState.ButtonText : readyState.ButtonText;
        ColorBlock cb = button.colors;
        // Colors doesn't seem to work
        cb.normalColor = !isReady ? waitingState.ButtonColor : readyState.ButtonColor;
        button.colors = cb;
    }
    
    public void OnClick()
    {
        SetButton(!isReady);
        SendPacket(new PlayerReadyPacketData()
        {
            PlayerId = PlayerId,
            IsReady = isReady,
        }, PacketFlags.Reliable);
    }
}
