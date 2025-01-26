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
    
    public void UpdatePlayersPosition(SetPlayersPositionPacketData initialPositionsPacketDataPacket)
    {
        // Spawn all players from data sent by server
        foreach (PlayerPositionPacketData playerPositionData in initialPositionsPacketDataPacket.InitialPositions)
        {
            if (players.TryGetValue(playerPositionData.PlayerId, out PlayerMovement playerMovement))
            {
                playerMovement.transform.position = new Vector3(playerPositionData.Position.x, playerMovementPrefab.transform.position.y, playerPositionData.Position.y);
            }
            else
            {
                SpawnNewPlayer(playerPositionData);
            }
        }
    }

    public void SpawnNewPlayer(PlayerSpawnPacketData initialPositionPacket)
    {
        SpawnNewPlayer(initialPositionPacket.InitialPosition);
    }

    public void SpawnNewPlayer(PlayerPositionPacketData initialPositionPacket)
    {
        PlayerMovement playerMovement = Instantiate(playerMovementPrefab, 
            new Vector3(initialPositionPacket.Position.x, 1, initialPositionPacket.Position.y), Quaternion.identity);
        playerMovement.transform.SetParent(transform);
        players.Add(initialPositionPacket.PlayerId, playerMovement);
    }

    public PlayerMovement AddNewPlayer(uint playerId)
    {
        if (!players.ContainsKey(playerId))
        {
            PlayerMovement playerMovement = Instantiate(playerMovementPrefab, playerSpawnPoint.position, Quaternion.identity);
            playerMovement.transform.SetParent(transform);
            players.Add(playerId, playerMovement);
            return playerMovement;
        }
        return null;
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

    public SetPlayersPositionPacketData GetCurrentPlayerPositionData()
    {
        SetPlayersPositionPacketData data = new SetPlayersPositionPacketData();
        data.InitialPositions = new List<PlayerPositionPacketData>();
        foreach (var kvp in players)
        {
            data.InitialPositions.Add(new PlayerPositionPacketData()
            {
                PlayerId = kvp.Key,
                Position = new Vector2(kvp.Value.transform.position.x, kvp.Value.transform.position.z)
            });
        }
        return data;
    }

    public void UpdatePlayerInputs(PlayerInputPacketData packet)
    {
        if (players.TryGetValue(packet.PlayerId, out PlayerMovement playerMovement))
        {
            playerMovement.UpdateMoveDir(new Vector3(packet.Inputs.x, 0, packet.Inputs.y).normalized);
        }
    }

    public void ApplyPhysicsToPlayers(float deltaTime)
    {
        foreach (PlayerMovement playerMovement in players.Values)
        {
            playerMovement.MovePlayer(deltaTime);
        }
    }
}
