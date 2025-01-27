using UnityEngine;

/// <summary>
/// Class used to bind functions from the game to the ENetClient
/// These calls are not made in EnetClient to split network logic from game logic and keep the ENetClient as clear as possible
/// </summary>
public class ClientTickingManager : TickingManager
{
    [SerializeField] private ENetClient client;
    [SerializeField] private PlayerController playerController;
    
    
    private void OnEnable()
    {
        client.OnUpdatePlayersPositionPacketReceived += PlayersManager.Instance.UpdatePlayersStates;
        client.OnPlayerSpawnPacketReceived += PlayersManager.Instance.SpawnNewPlayer;
        client.OnPlayerDisconnectPacketReceived += PlayersManager.Instance.RemovePlayer;
        
        client.OnItemSpawnPacketReceived += PlayersManager.Instance.AddItemToPlayer;
    }
    
    private void OnDisable()
    {
        client.OnUpdatePlayersPositionPacketReceived -= PlayersManager.Instance.UpdatePlayersStates;
        client.OnPlayerSpawnPacketReceived -= PlayersManager.Instance.SpawnNewPlayer;
        client.OnPlayerDisconnectPacketReceived -= PlayersManager.Instance.RemovePlayer;
        
        client.OnItemSpawnPacketReceived -= PlayersManager.Instance.AddItemToPlayer;
    }

    protected override void PhysicsTick(float deltaTime)
    {
        playerController.PhysicsTick(deltaTime);
    }

    protected override void NetworkTick(float deltaTime)
    {
        client.PollEvents();
    }
}
