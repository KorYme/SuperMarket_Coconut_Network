using UnityEngine;

/// <summary>
/// Class used to bind functions from the game to the ENetServer
/// These calls are not made in EnetServer to split network logic from game logic and keep the ENetServer as clear as possible
/// </summary>
public class ServerTickingManager : TickingManager
{
    [SerializeField] private ENetServer server;

    protected override void OnEnable()
    {
        base.OnEnable();
        
        server.OnPlayerInputPacketApplied += PlayersManager.Instance.UpdatePlayerInputs;
        server.OnClientConnected += ItemsManager.Instance.AddCashRegisterItemDependingOnPlayersNumber;
    }

    protected override void PhysicsTick(float deltaTime)
    {
        server.ApplyInputFromBuffer();
        PlayersManager.Instance.ApplyPhysicsToPlayers(deltaTime);
    }

    protected override void NetworkTick(float deltaTime)
    {
        server.NetworkTick(deltaTime);
        UpdatePlayersStatesPacketData data = PlayersManager.Instance.GetCurrentPlayerPositionData();
        server.SendPacketToAllPeers(data);
    }
    protected override void OnPacketSend(SerializablePacketData data, ENet6.PacketFlags packetFlags)
    {
        server.SendPacketToAllPeers(data, packetFlags);
    }
}