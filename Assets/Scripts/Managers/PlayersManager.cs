using ENet6;
using System.Collections.Generic;
using UnityEngine;

public class PlayersManager : MonoBehaviour
{
    public static PlayersManager Instance { get; private set; }
    
    [SerializeField] private Transform playerSpawnPoint;
    [SerializeField] private Player playerPrefab;
    private ENetClient client;

    private Dictionary<uint, Player> players = new Dictionary<uint, Player>();
    private ItemsManager itemsManager;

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

        itemsManager = ItemsManager.Instance;
    }

    private void OnEnable()
    {
        client.OnItemSpawnPacketReceived += AddItemToPlayer;
    }

    private void OnDisable()
    {
        client.OnItemSpawnPacketReceived -= AddItemToPlayer;
    }

    #region CLIENT_METHODS
    public void UpdatePlayersStates(UpdatePlayersStatesPacketData playersStatesDataPacket)
    {
        // Spawn all players from data sent by server
        foreach (PlayerStatePacketData playerStateData in playersStatesDataPacket.InitialStates)
        {
            if (players.TryGetValue(playerStateData.PlayerId, out Player player))
            {
                player.UpdateState(playerStateData);
            }
            else
            {
                SpawnNewPlayer(playerStateData);
            }
        }
    }

    public void SpawnNewPlayer(PlayerSpawnPacketData initialStatePacket)
    {
        SpawnNewPlayer(initialStatePacket.InitialState);
    }

    public void SpawnNewPlayer(PlayerStatePacketData initialStatePacket)
    {
        Player player = Instantiate(playerPrefab, transform);
        player.PlayerID = initialStatePacket.PlayerId;
        player.UpdateState(initialStatePacket);
        players.Add(initialStatePacket.PlayerId, player);
    }

    public void RemovePlayer(PlayerDisconnectionPacketData playerDisconnectionPacket)
    {
        if (players.TryGetValue(playerDisconnectionPacket.PlayerId, out Player player))
        {
            players.Remove(playerDisconnectionPacket.PlayerId);
            Destroy(player.gameObject);
        }
    }
    
    public void AddItemToPlayer(ItemSpawnPacketData packet)
    {
        if (players.TryGetValue(packet.PlayerId, out Player player))
        {
            
            
            itemsManager.SpawnItem(player);
        }
    }
    #endregion


    #region SERVER_METHODS
    public void UpdatePlayerInputs(PlayerInputPacketData packet)
    {
        if (players.TryGetValue(packet.PlayerId, out Player player))
        {
            player.UpdateMoveDir(packet);
            player.ApplyPlayerBooleanInputs(packet.IsInteracting, packet.IsAttacking, packet.IsDashing);
        }
    }
    public Player AddNewPlayer(uint playerId)
    {
        if (!players.ContainsKey(playerId))
        {
            Player player = Instantiate(playerPrefab, playerSpawnPoint.position, Quaternion.identity);
            player.PlayerID = playerId;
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

    public UpdatePlayersStatesPacketData GetCurrentPlayerPositionData()
    {
        UpdatePlayersStatesPacketData data = new UpdatePlayersStatesPacketData();
        foreach (var kvp in players)
        {
            data.InitialStates.Add(kvp.Value.GetPlayerState(kvp.Key));
        }
        return data;
    }
    
    public void ApplyPhysicsToPlayers(float deltaTime)
    {
        foreach (Player player in players.Values)
        {
            player.MovePlayer(deltaTime);
        }
    }

    public void AddItemToPlayer(ItemSpawner.ItemType type)
    {
        ItemSpawnPacketData packet = new ItemSpawnPacketData()
        {
            PlayerId = client.ClientID,
            ItemId = type
        };
        client.SendPacket(packet, PacketFlags.Reliable);
    }
    #endregion
}
