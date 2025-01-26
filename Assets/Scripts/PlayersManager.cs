using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class PlayersManager : MonoBehaviour
{
    public static PlayersManager Instance { get; private set; }
    
    [SerializeField] private Transform playerSpawnPoint;
    [SerializeField] private Player playerPrefab;
    
    private Dictionary<uint, Player> players = new Dictionary<uint, Player>();
    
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
    
    public void UpdatePlayersPosition(UpdatePlayersPositionPacketData initialPositionsPacketDataPacket)
    {
        // Spawn all players from data sent by server
        foreach (PlayerStatePacketData playerPositionData in initialPositionsPacketDataPacket.InitialPositions)
        {
            if (players.TryGetValue(playerPositionData.PlayerId, out Player player))
            {
                player.transform.position = new Vector3(playerPositionData.Position.x, playerPrefab.transform.position.y, playerPositionData.Position.y);
            }
            else
            {
                SpawnNewPlayer(playerPositionData);
            }
        }
    }

    public void SpawnNewPlayer(PlayerSpawnPacketData initialPositionPacket)
    {
        SpawnNewPlayer(initialPositionPacket.InitialState);
    }

    public void SpawnNewPlayer(PlayerStatePacketData initialStatePacket)
    {
        Player player = Instantiate(playerPrefab, 
            new Vector3(initialStatePacket.Position.x, 1, initialStatePacket.Position.y), Quaternion.identity);
        player.transform.SetParent(transform);
        players.Add(initialStatePacket.PlayerId, player);
    }

    public Player AddNewPlayer(uint playerId)
    {
        if (!players.ContainsKey(playerId))
        {
            Player player = Instantiate(playerPrefab, playerSpawnPoint.position, Quaternion.identity);
            player.transform.SetParent(transform);
            players.Add(playerId, player);
            return player;
        }
        return null;
    }

    public bool TryRemovePlayer(uint playerId)
    {
        if (players.TryGetValue(playerId, out Player player))
        {
            players.Remove(playerId);
            Destroy(player.gameObject);
            return true;
        }
        return false;
    }

    public UpdatePlayersPositionPacketData GetCurrentPlayerPositionData()
    {
        UpdatePlayersPositionPacketData data = new UpdatePlayersPositionPacketData();
        data.InitialPositions = new List<PlayerStatePacketData>();
        foreach (var kvp in players)
        {
            data.InitialPositions.Add(new PlayerStatePacketData()
            {
                PlayerId = kvp.Key,
                Position = new Vector2(kvp.Value.transform.position.x, kvp.Value.transform.position.z)
            });
        }
        return data;
    }

    public void UpdatePlayerInputs(PlayerInputPacketData packet)
    {
        if (players.TryGetValue(packet.PlayerId, out Player player))
        {
            player.UpdateMoveDir(packet.Inputs);
        }
    }

    public void ApplyPhysicsToPlayers(float deltaTime)
    {
        foreach (Player player in players.Values)
        {
            player.MovePlayer(deltaTime);
        }
    }
}
