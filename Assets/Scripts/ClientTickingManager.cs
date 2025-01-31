using DefaultNamespace;
using UnityEngine;

/// <summary>
/// Class used to bind functions from the game to the ENetClient
/// These calls are not made in EnetClient to split network logic from game logic and keep the ENetClient as clear as possible
/// </summary>
public class ClientTickingManager : TickingManager
{
    [SerializeField] private ENetClient client;
    [SerializeField] private PlayerController playerController;
    
    protected override void OnEnable()
    {
        base.OnEnable();
        
        client.OnUpdatePlayersPositionPacketReceived += PlayersManager.Instance.UpdatePlayersStates;
        client.OnPlayerSpawnPacketReceived += PlayersManager.Instance.SpawnNewPlayer;
        client.OnPlayerDisconnectPacketReceived += PlayersManager.Instance.RemovePlayer;
        client.OnPlayerAttackPacketReceived += PlayersManager.Instance.AttackPlayer;
        client.OnServerStateChangePacketReceived += PlayersManager.Instance.OnServerStateChanged;
        
        client.OnItemSpawnPacketReceived += ItemsManager.Instance.AddItemToPlayer;
        client.OnItemDepositPacketReceived += ItemsManager.Instance.DestroyPlayerItemAndAssignScore;
        client.OnAddItemToCashRegisterPacketReceived += ItemsManager.Instance.AddItemToCashRegister;

        client.OnPlayerConnectPacketReceived += ReadyCanvasManager.Instance.Init;
        client.OnServerStateChangePacketReceived += ReadyCanvasManager.Instance.OnUpdateServerStatePacket;
        client.OnReadyPlayersCountPacketReceived += ReadyCanvasManager.Instance.OnPlayerReadyPacketReceived;
        
        client.OnServerStateChangePacketReceived += TimerCanvasManager.Instance.OnServerStateUpdate;

        client.OnPlaySoundPacketReceived += SoundManager.Instance.PlaySound;

        client.OnServerStateChangePacketReceived += LeaderboardCanvasManager.Instance.OnServerStateChanged;
        client.OnLeaderboardPacketReceived += LeaderboardCanvasManager.Instance.OnLeaderboardReceived;
    }

    protected override void PhysicsTick(float deltaTime)
    {
        playerController.PhysicsTick(deltaTime);
        PlayersManager.Instance.ApplyPhysicsToPlayers(deltaTime);
    }

    protected override void NetworkTick(float deltaTime)
    {
        client.NetworkTick(deltaTime);
    }

    protected override void OnPacketSend(SerializablePacketData data, ENet6.PacketFlags packetFlags)
    {
        client.SendPacket(data, packetFlags);
    }
}
