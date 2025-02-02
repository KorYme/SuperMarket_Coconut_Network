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
    private uint playerId = NetworkConstants.MAX_PLAYERS_NUMBER;
    private uint numberOfPlayersReady = NetworkConstants.MAX_PLAYERS_NUMBER;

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

    public void OnPlayerInitSync(PlayerInitSyncPacketData data)
    {
        playerId = data.PlayerId;
        SetButton(false);
        UpdateReadyUIWithServerState(data.ServerStateType);
        OnPlayerReadyPacketReceived(data.ReadyPlayersCount);
        numberOfPlayersReady = data.ReadyPlayersCount.NumberOfReadyPlayers;
    }

    public void OnUpdateServerStatePacket(ServerStateChangePacketData data)
    {
        if (data.PreviousServerState == ServerStateType.GameEnded)
        {
            SetButton(false);
        }
        UpdateReadyUIWithServerState(data.CurrentServerState);
    }
    
    public void UpdateReadyUIWithServerState(ServerStateType currentServerState)
    {
        SetUIAsInteractable(currentServerState != ServerStateType.GameRunning 
                            && currentServerState != ServerStateType.GameEnded);
        switch (currentServerState)
        {
            case ServerStateType.WaitingForPlayersConnection:
                SetAsWaitingPlayersReady(false);
                break;
            case ServerStateType.WaitingForPlayersReady:
                DiscordManager.Instance.UpdateActivityOnPlayerCountChange();
                SetAsWaitingPlayersReady(true);
                break;
            case ServerStateType.LaunchingGame:
                DiscordManager.Instance.UpdateActivityOnGameStarted();    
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
        button.colors = !isReady ? waitingState.ButtonColorBlock : readyState.ButtonColorBlock;
    }
    
    public void OnClick()
    {
        SetButton(!isReady);
        SendPacket(new PlayerReadyPacketData()
        {
            PlayerId = playerId,
            IsReady = isReady,
        });
    }

    public void OnPlayerReadyPacketReceived(ReadyPlayersCountPacketData data)
    {
        buttonText.text = (!isReady ? waitingState.ButtonText : readyState.ButtonText) + "  " + $"({data.NumberOfReadyPlayers}/{data.NumberOfPlayers})";
        if (numberOfPlayersReady < NetworkConstants.MAX_PLAYERS_NUMBER)
        {
            SoundManager.Instance.PlaySound(numberOfPlayersReady < data.NumberOfReadyPlayers 
                ? SoundManager.SoundType.PlayerReadySound : SoundManager.SoundType.PlayerUnreadySound);
        }
        numberOfPlayersReady = data.NumberOfReadyPlayers;
    }
}
