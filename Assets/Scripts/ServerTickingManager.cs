using ENet6;
using UnityEngine;

/// <summary>
/// Class used to bind functions from the server game to the ENetServer
/// These calls are not made in EnetServer to split network logic from game logic and keep the ENetServer as clear as possible
/// </summary>
public class ServerTickingManager : TickingManager
{
    [SerializeField] private ENetServer server;

    protected override void OnEnable()
    {
        base.OnEnable();
        
        // PlayersManager
        server.OnPlayerInputPacketApplied += PlayersManager.Instance.UpdatePlayerInputs;
    }

    protected override void PhysicsTick(float deltaTime)
    {
        server.ApplyInputFromBuffer();
        PlayersManager.Instance.ApplyPhysicsToPlayers(deltaTime);
    }

    protected override void NetworkTick(float deltaTime)
    {
        server.NetworkTick(deltaTime);
        PlayersManager.Instance.SendCurrentPlayersStatesData();
    }
    
    protected override void OnPacketSend(SerializablePacketData data, PacketFlags packetFlags = PacketFlags.Reliable)
    {
        server.SendPacketToAllPeers(data, packetFlags);
    }
}