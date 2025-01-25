using System.Collections.Generic;
using UnityEngine;

public class PlayersManager : MonoBehaviour
{
    public static PlayersManager Instance { get; private set; }
    
    [SerializeField] private Transform playerSpawnPoint;
    [SerializeField] private PlayerMovement playerMovementPrefab;
    
    private Dictionary<uint, PlayerMovement> players = new Dictionary<uint, PlayerMovement>();
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    
    
    public void SpawnInitialPlayers(ConnectionPlayersPositionPacketData initialPositionsPacketDataPacket)
    {
        // Ensure we have no player when we get this function called
        foreach (var kvp in players)
        {
            TryRemovePlayer(kvp.Key);
        }
        players.Clear();
        
        // Spawn all players from data sent by server
        foreach (ConnectionPlayersPositionPacketData.PlayerInitialPosition initialData in initialPositionsPacketDataPacket.InitialPositions)
        {
            PlayerMovement playerMovement = Instantiate(playerMovementPrefab, 
                new Vector3(initialData.Position.x, 1, initialData.Position.y), Quaternion.identity);
            playerMovement.transform.SetParent(transform);
            players.Add(initialData.PlayerId, playerMovement);
        }
    }

    public bool TryAddNewPlayer(uint playerId)
    {
        if (!players.ContainsKey(playerId))
        {
            PlayerMovement playerMovement = Instantiate(playerMovementPrefab, playerSpawnPoint.position, Quaternion.identity);
            playerMovement.transform.SetParent(transform);
            players.Add(playerId, playerMovement);
            return true;
        }
        return false;
    }

    public bool TryRemovePlayer(uint playerId)
    {
        if (players.TryGetValue(playerId, out PlayerMovement player))
        {
            players.Remove(playerId);
            Destroy(player.gameObject);
            return true;
        }
        return false;
    }

    public ConnectionPlayersPositionPacketData GetCurrentPlayerPositionData()
    {
        ConnectionPlayersPositionPacketData data = new ConnectionPlayersPositionPacketData();
        data.InitialPositions = new List<ConnectionPlayersPositionPacketData.PlayerInitialPosition>();
        foreach (var kvp in players)
        {
            data.InitialPositions.Add(new ConnectionPlayersPositionPacketData.PlayerInitialPosition()
            {
                PlayerId = kvp.Key,
                Position = new Vector2(kvp.Value.transform.position.x, kvp.Value.transform.position.z)
            });
        }
        return data;
    }

    public void ApplyPlayerInputs(PlayerInputPacketData packet)
    {
        if (players.TryGetValue(packet.PlayerId, out PlayerMovement playerMovement))
        {
            Vector3 inputToApply = new Vector3(packet.Inputs.x, 0, packet.Inputs.y);
            playerMovement.gameObject.transform.position += inputToApply * Time.fixedDeltaTime;
        }
    }
}
