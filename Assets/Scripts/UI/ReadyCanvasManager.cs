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
        [field: SerializeField] public string ButtonText { get; private set; }
        [field: SerializeField] public ColorBlock ButtonColorBlock { get; private set; }
    }
    
    [SerializeField] private CanvasGroup mainCanvasGroup;
    [SerializeField] private CanvasGroup readyButtonCanvasGroup;
    [SerializeField] private CanvasGroup waitingPlayersCanvasGroup;
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text buttonText;
    [SerializeField] private ReadyButtonState waitingState;
    [SerializeField] private ReadyButtonState readyState;

    private bool isReady;
    private uint PlayerId = NetworkConstants.MAX_PLAYERS_NUMBER;
    private string playerCountAndReadyPlayersText = "(0/0)";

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
        SetUIAsInteractable(false);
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
        PlayerId = data.PlayerId;
        SetButton(false);
        UpdateReadyUIWithServerState(data.ServerStateType);
    }

    public void OnUpdateServerStatePacket(ServerStateChangePacketData data)
    {
        UpdateReadyUIWithServerState(data.CurrentServerState);
    }
    
    public void UpdateReadyUIWithServerState(ServerStateType currentServerState)
    {
        SetUIAsInteractable(currentServerState != ServerStateType.GameRunning 
                            && currentServerState != ServerStateType.GameEnded);
        switch (currentServerState)
        {
            case ServerStateType.WaitingForPlayersConnection:
                SetButton(false);
                SetAsWaitingPlayersReady(false);
                break;
            case ServerStateType.WaitingForPlayersReady:
                SetAsWaitingPlayersReady(true);
                break;
            case ServerStateType.LaunchingGame:
                SetAsWaitingPlayersReady(true);
                break;
        }
    }
    
    private void SetUIAsInteractable(bool isInteractable)
    {
        mainCanvasGroup.interactable = isInteractable;
        mainCanvasGroup.alpha = isInteractable ? 1 : 0;
    }

    private void SetAsWaitingPlayersReady(bool isWaitingForReady)
    {
        readyButtonCanvasGroup.interactable = isWaitingForReady;
        readyButtonCanvasGroup.alpha = isWaitingForReady ? 1 : 0;
        waitingPlayersCanvasGroup.interactable = !isWaitingForReady;
        waitingPlayersCanvasGroup.alpha = !isWaitingForReady ? 1 : 0;
    }

    public void SetButton(bool isEnabled)
    {
        isReady = isEnabled;
        // Colors doesn't seem to work
        button.colors = !isReady ? waitingState.ButtonColorBlock : readyState.ButtonColorBlock;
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

    public void OnPlayerReadyPacketReceived(ReadyPlayersCountPacketData data)
    {
        playerCountAndReadyPlayersText = $"({data.NumberOfReadyPlayers}/{data.NumberOfPlayers})";
        buttonText.text = (!isReady ? waitingState.ButtonText : readyState.ButtonText) + playerCountAndReadyPlayersText;
        //Debug.LogError(playerCountAndReadyPlayersText);
    }
}
