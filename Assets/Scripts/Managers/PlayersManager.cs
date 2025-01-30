using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

public class PlayersManager : BasicManager
{
    public static PlayersManager Instance { get; private set; }
    
    [SerializeField] private Player playerPrefab;
    [SerializeField] private List<Transform> playerSpawnPoints;

    [SerializeField] private List<Material> playerSkinsMaterials;
    public IReadOnlyList<Material> PlayerSkinsMaterials => playerSkinsMaterials;

    private Dictionary<uint, Player> players = new Dictionary<uint, Player>();
    public IReadOnlyDictionary<uint, Player> Players => players;

    protected override void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        base.Awake();
    }

    protected override void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
        base.OnDestroy();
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
        player.SkinMaterialId = initialStatePacket.MaterialId;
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

    public void AttackPlayer(PlayerAttackPacketData playerAttackPacket)
    {
        if (players.TryGetValue(playerAttackPacket.AttackingPlayerId, out Player attackingPlayer) && players.TryGetValue(playerAttackPacket.AttackedPlayerId, out Player attackedPlayer))
        {
            ItemSpawner.ItemType temp = attackingPlayer.CurrentItemType;
            attackingPlayer.CurrentItemType = attackedPlayer.CurrentItemType;
            attackedPlayer.CurrentItemType = temp;
        }
    }
    #endregion

    #region SERVER_METHODS
    public void UpdatePlayerInputs(PlayerInputPacketData packet)
    {
        if (players.TryGetValue(packet.PlayerId, out Player player))
        {
            player.ApplyAllPlayerInputs(packet);
        }
    }
    
    public Player AddNewPlayer(uint playerId)
    {
        if (!players.ContainsKey(playerId))
        {
            Transform spawnPoint = playerSpawnPoints[players.Count % playerSpawnPoints.Count];
            Player player = Instantiate(playerPrefab, spawnPoint.position, Quaternion.identity);
            player.PlayerID = playerId;
            player.transform.SetParent(transform);
            uint materialId = GetRandomPlayerMaterialId();
            player.SkinMaterialId = materialId;
            playerSkinsMaterials.Remove(playerSkinsMaterials[(int)materialId]);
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

    public void SendCurrentPlayerPositionData()
    {
        UpdatePlayersStatesPacketData data = new UpdatePlayersStatesPacketData();
        foreach (var kvp in players)
        {
            data.InitialStates.Add(kvp.Value.GetPlayerState());
        }
        SendPacket(data);
    }
    
    public void ApplyPhysicsToPlayers(float deltaTime)
    {
        foreach (Player player in players.Values)
        {
            player.MovePlayer(deltaTime);
        }
    }

    public void AttackPlayer(uint attackingPlayerId, uint attackedPlayerId)
    {
        if (players.TryGetValue(attackingPlayerId, out Player attackingPlayer) && players.TryGetValue(attackedPlayerId, out Player attackedPlayer))
        {
            ItemSpawner.ItemType temp = attackingPlayer.CurrentItemType;
            attackingPlayer.CurrentItemType = attackedPlayer.CurrentItemType;
            attackedPlayer.CurrentItemType = temp;
        }

        PlayerAttackPacketData packet = new PlayerAttackPacketData()
        { 
            AttackingPlayerId = attackingPlayerId,
            AttackedPlayerId = attackedPlayerId
        };

        SendPacket(packet);
    }

    private uint GetRandomPlayerMaterialId()
    {
        int randomIndex = Random.Range(0, playerSkinsMaterials.Count);
        return (uint)randomIndex;
    }

    #endregion
}
