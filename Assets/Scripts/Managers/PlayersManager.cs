using System.Collections.Generic;
using ENet6;
using UnityEngine;
using Random = UnityEngine.Random;

public class PlayersManager : BasicManager
{
    public static PlayersManager Instance { get; private set; }
    
    [SerializeField] private Player playerPrefab;
    [SerializeField] private List<Transform> playerSpawnPoints;

    [SerializeField] private List<Material> playerSkinsMaterials;
    public IReadOnlyList<Material> PlayerSkinsMaterials => playerSkinsMaterials;
    private List<int> alreadyTakenMaterials = new List<int>();
    

    private Dictionary<uint, Player> players = new Dictionary<uint, Player>();
    public IReadOnlyDictionary<uint, Player> Players => players;
    
    private uint clientId = NetworkConstants.MAX_PLAYERS_NUMBER;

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
    public void OnUpdatePlayersStates(UpdatePlayersStatesPacketData playersStatesDataPacket)
    {
        foreach (PlayerStatePacketData playerStateData in playersStatesDataPacket.States)
        {
            if (players.TryGetValue(playerStateData.PlayerId, out Player player))
            {
                player.UpdateState(playerStateData);
            }
            else
            {
                Debug.LogWarning("Player not found, it might not have been spawned yet.");
            }
        }
    }

    public void OnClientInit(PlayerInitSyncPacketData data)
    {
        clientId = data.PlayerId;
    }
    
    public void ApplyPredictionOnOwnPlayer(PlayerInputPacketData data)
    {
        if (players.TryGetValue(data.PlayerId, out Player player))
        {
            player.ApplyPredictionOnPlayer(data);
        }
    }

    public void SpawnNewPlayer(PlayerSpawnPacketData data)
    {
        Player player = Instantiate(playerPrefab, transform);
        player.PlayerID = data.InitialState.PlayerId;
        player.PlayerName = data.PlayerName;
        player.UpdateState(data.InitialState);
        player.SkinMaterialId = data.MaterialId;
        players.Add(data.InitialState.PlayerId, player);
        if (data.InitialState.PlayerId == clientId)
        {
            player.SetPlayerAsPredicted();
        }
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

    public void OnServerStateChanged(ServerStateChangePacketData data)
    {
        switch (data.CurrentServerState)
        {
            case ServerStateType.GameEnded:
                DespawnAllPlayers();
                break;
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
    
    public Player AddNewPlayer(uint playerId, string playerName)
    {
        if (!players.ContainsKey(playerId))
        {
            Transform spawnPoint = playerSpawnPoints[players.Count % playerSpawnPoints.Count];
            Player player = Instantiate(playerPrefab, spawnPoint.position, Quaternion.identity);
            player.PlayerID = playerId;
            player.PlayerName = playerName;
            player.transform.SetParent(transform);
            player.SkinMaterialId = GetRandomPlayerMaterialId(playerName.ToLower().Contains("sirlynix"));
            players.Add(playerId, player);
            return player;
        }
        return null;
    }

    public bool TryRemovePlayer(uint playerId)
    {
        if (players.TryGetValue(playerId, out Player player))
        {
            alreadyTakenMaterials.Remove(player.SkinMaterialId);
            players.Remove(playerId);
            Destroy(player.gameObject);
            return true;
        }
        return false;
    }

    public List<PlayerSpawnPacketData> GetPlayersSpawnPacketData()
    {
        List<PlayerSpawnPacketData> data = new List<PlayerSpawnPacketData>();
        foreach (KeyValuePair<uint, Player> kvp in Players)
        {
            data.Add(kvp.Value.GetPlayerSpawnData());
        }
        return data;
    }
    
    public UpdatePlayersStatesPacketData GetPlayersStatesData()
    {
        UpdatePlayersStatesPacketData data = new UpdatePlayersStatesPacketData();
        foreach (var kvp in Players)
        {
            data.States.Add(kvp.Value.GetPlayerStateData());
        }
        return data;
    }
    
    public void SendCurrentPlayersStatesData()
    {
        SendPacket(GetPlayersStatesData(), PacketFlags.None);
    }
    
    public void ApplyPhysicsToPlayers(float deltaTime)
    {
        foreach (Player player in Players.Values)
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

    private int GetRandomPlayerMaterialId(bool isAhegao = false)
    {
        if (alreadyTakenMaterials.Count >= NetworkConstants.MAX_PLAYERS_NUMBER) return 0;
        
        int randomIndex = isAhegao ? playerSkinsMaterials.Count - 1 : Random.Range(0, playerSkinsMaterials.Count - 1);
        while (alreadyTakenMaterials.Contains(randomIndex))
        {
            randomIndex = (randomIndex + 1) % (playerSkinsMaterials.Count - 1);
        }
        alreadyTakenMaterials.Add(randomIndex);
        return randomIndex;
    }

    public LeaderboardPacketData GetLeaderboardData()
    {
        LeaderboardPacketData leaderboardPacketData = new LeaderboardPacketData();
        foreach (KeyValuePair<uint, Player> kvp in players)
        {
            leaderboardPacketData.PlayerScores.Add(new LeaderboardPacketData.PlayerScoreData()
            {
                PlayerName = kvp.Value.PlayerName,
                PlayerScore = kvp.Value.Score,
            });
        }
        leaderboardPacketData.PlayerScores.Sort((x, y) => -x.PlayerScore.CompareTo(y.PlayerScore));
        return leaderboardPacketData;
    }
    
    public void SendLeaderboardData()
    {
        SendPacket(GetLeaderboardData());
    }

    #endregion
    
    #region SHARED_METHODS
    public void DespawnAllPlayers()
    {
        foreach (KeyValuePair<uint, Player> player in players)
        {
            Destroy(player.Value.gameObject);
        }
        players.Clear();
        alreadyTakenMaterials.Clear();
    }
    #endregion
}
