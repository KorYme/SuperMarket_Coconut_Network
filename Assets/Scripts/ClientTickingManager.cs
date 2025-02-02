using ENet6;
using UnityEngine;

/// <summary>
/// Class used to bind functions from the client game to the ENetClient
/// These calls are not made in EnetClient to split network logic from game logic and keep the ENetClient as clear as possible
/// </summary>
public class ClientTickingManager : TickingManager
{
    [SerializeField] private ENetClient client;
    [SerializeField] private PlayerController playerController;
    
    protected override void OnEnable()
    {
        base.OnEnable();
        
        // ClientTickingManager
        client.OnServerStateChangePacketReceived += OnServerStateChanged;
        
        // PlayersManager
        client.OnPlayersStatesPacketApplied += PlayersManager.Instance.OnUpdatePlayersStates;
        client.OnPlayerSpawnPacketReceived += PlayersManager.Instance.SpawnNewPlayer;
        client.OnPlayerDisconnectionPacketReceived += PlayersManager.Instance.RemovePlayer;
        client.OnPlayerAttackPacketReceived += PlayersManager.Instance.AttackPlayer;
        client.OnServerStateChangePacketReceived += PlayersManager.Instance.OnServerStateChanged;
        // client.OnPlayerInitSyncPacketReceived += PlayersManager.Instance.OnClientInit;
        
        // ItemsManager
        client.OnAddItemToPlayerPacketReceived += ItemsManager.Instance.AddOnAddItemToPlayer;
        client.OnItemDepositPacketReceived += ItemsManager.Instance.DestroyPlayerItemAndAssignScore;
        client.OnAddItemToCashRegisterPacketReceived += ItemsManager.Instance.AddItemToCashRegister;

        // ReadyCanvasManager
        client.OnPlayerInitSyncPacketReceived += ReadyCanvasManager.Instance.OnPlayerInitSync;
        client.OnServerStateChangePacketReceived += ReadyCanvasManager.Instance.OnUpdateServerStatePacket;
        client.OnReadyPlayersCountPacketReceived += ReadyCanvasManager.Instance.OnPlayerReadyPacketReceived;
        
        // TimerCanvasManager
        client.OnServerStateChangePacketReceived += TimerCanvasManager.Instance.OnServerStateUpdate;

        // SoundManager
        client.OnServerStateChangePacketReceived += SoundManager.Instance.OnServerStateChanged;
        client.OnPlayerConnectionPacketReceived += SoundManager.Instance.OnPlayerConnected;
        client.OnPlayerDisconnectionPacketReceived += SoundManager.Instance.OnPlayerDisconnected;
        client.OnItemDepositPacketReceived += SoundManager.Instance.OnItemDeposit;

        // DiscordManager
        client.OnReadyPlayersCountPacketReceived += DiscordManager.Instance.UpdateActivityOnPlayerCountChange;

        // LeaderboardCanvasManager
        client.OnServerStateChangePacketReceived += LeaderboardCanvasManager.Instance.OnServerStateChanged;
        client.OnLeaderboardPacketReceived += LeaderboardCanvasManager.Instance.OnLeaderboardReceived;
    }

    private void OnServerStateChanged(ServerStateChangePacketData data)
    {
        playerController.SetPlayerController(data.CurrentServerState == ServerStateType.GameRunning);
    }

    protected override void PhysicsTick(float deltaTime)
    {
        playerController.SendInputs();
        PlayersManager.Instance.ApplyPhysicsToPlayers(deltaTime);
    }

    protected override void NetworkTick(float deltaTime)
    {
        client.ApplyStatesFromBuffer();
        client.NetworkTick(deltaTime);
    }

    protected override void OnPacketSend(SerializablePacketData data, PacketFlags packetFlags = PacketFlags.Reliable)
    {
        client.SendPacket(data, packetFlags);
    }
}
