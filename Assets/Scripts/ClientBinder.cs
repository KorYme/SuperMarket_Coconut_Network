using UnityEngine;

/// <summary>
/// Class used to bind functions from the game to the ENetClient
/// These calles are not made in EnetClient to split network logic from game logic and keep the ENetClient as clear as possible
/// </summary>
public class ClientBinder : MonoBehaviour
{
    [SerializeField] private ENetClient client;

    private void OnEnable()
    {
        client.OnConnectionPlayersPositionPacketReceived += PlayersManager.Instance.SpawnInitialPlayers;
    }
    
    private void OnDisable()
    {
        client.OnConnectionPlayersPositionPacketReceived -= PlayersManager.Instance.SpawnInitialPlayers;
    }
}
