using UnityEngine;

/// <summary>
/// Class used to bind functions from the game to the ENetServer
/// These calls are not made in EnetServer to split network logic from game logic and keep the ENetServer as clear as possible
/// </summary>
public class ServerTickingManager : TickingManager
{
    [SerializeField] private ENetServer server;

    private void OnEnable()
    {
        server.OnPlayerInputPacketReceived += PlayersManager.Instance.UpdatePlayerInputs;
    }
    
    private void OnDisable()
    {
        server.OnPlayerInputPacketReceived -= PlayersManager.Instance.UpdatePlayerInputs;
    }

    protected override void PhysicsTick(float deltaTime)
    {
        PlayersManager.Instance.ApplyPhysicsToPlayers(deltaTime);
    }

    protected override void NetworkTick(float deltaTime)
    {
        server.PollEvents();
        UpdatePlayersStatesPacketData data = PlayersManager.Instance.GetCurrentPlayerPositionData();
        server.SendPacketToAllPeers(data);
    }
}
