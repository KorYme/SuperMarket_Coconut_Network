using AYellowpaper.SerializedCollections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;


public class ItemsManager : BasicManager
{
    public static ItemsManager Instance { get; private set; }

    [SerializedDictionary("SpawnerType", "Prefab")]
    public SerializedDictionary<ItemSpawner.ItemType, GameObject> itemsPrefabs;

    // Temporarily public 
    public Dictionary<uint, CashRegister> CashRegisters = new Dictionary<uint, CashRegister>();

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
    public void SpawnItemOnPlayer(Player player)
    {
        Vector3 spawnOffset = new Vector3(0, 1, 0);
        GameObject prefab = Instantiate(itemsPrefabs[player.CurrentSpawnerType],
                                player.transform.position + spawnOffset,
                                    Quaternion.identity);
        //set player as parent of the item
        prefab.transform.SetParent(player.transform);
    }

    public void AddItemToPlayer(ItemSpawnPacketData packet)
    {
        if (PlayersManager.Instance.Players.TryGetValue(packet.PlayerId, out Player player))
        {

            Vector3 spawnOffset = new Vector3(0, 1, 0);
            GameObject prefab = Instantiate(itemsPrefabs[player.CurrentSpawnerType],
                                    player.transform.position + spawnOffset,
                                        Quaternion.identity);

            prefab.tag = "Item";
            prefab.transform.SetParent(player.transform);
            player.AlreadyHasItem = true;
            player.currentItemType = packet.ItemId;
        }
    }

    public void DestroyPlayerItemAndAssignScore(ItemDepositPacketData packet)
    {
        if (PlayersManager.Instance.Players.TryGetValue(packet.PlayerId, out Player player))
        {
            foreach (Transform child in player.transform)
            {
                if (child.CompareTag("Item"))
                {
                    Destroy(child.gameObject);
                }
            }

            if (packet.IsItemCorrect)
            {
                player.Score++;
            }

            player.AlreadyHasItem = false;
            player.CurrentItemType = ItemSpawner.ItemType.NONE;
        }
    }
    #endregion

    #region SERVER_METHODS
    public void TryDepositItem(uint cashRegisterId, uint playerId)
    {
        if (CashRegisters.TryGetValue(cashRegisterId, out CashRegister cashRegister))
        {
            if (PlayersManager.Instance.Players.TryGetValue(playerId, out Player player))
            {
                foreach (Transform child in player.transform)
                {
                    if (child.CompareTag("Item"))
                    {
                        Destroy(child.gameObject);
                    }
                }

                if (player.CurrentItemType == cashRegister.ItemToValidateSale)
                {
                    player.Score++;
                }


                ItemDepositPacketData packet = new ItemDepositPacketData()
                {
                    PlayerId = playerId,
                    IsItemCorrect = player.CurrentItemType == cashRegister.ItemToValidateSale
                };

                SendPacket(packet);

                player.AlreadyHasItem = false;
                player.CurrentItemType = ItemSpawner.ItemType.NONE;
            }
        }
    }

    public void AddItemToPlayer(ItemSpawner.ItemType type, uint playerId)
    {
        if (PlayersManager.Instance.Players.TryGetValue(playerId, out Player player))
        {
            Vector3 spawnOffset = new Vector3(0, 1, 0);
            GameObject prefab = Instantiate(itemsPrefabs[player.CurrentSpawnerType],
                                    player.transform.position + spawnOffset,
                                        Quaternion.identity);

            prefab.tag = "Item";
            prefab.transform.SetParent(player.transform);
            player.CurrentItemType = type;
        }

        ItemSpawnPacketData packet = new ItemSpawnPacketData()
        {
            PlayerId = playerId,
            ItemId = type
        };
        SendPacket(packet);
    }
    #endregion

    #region SERVER_AND_CLIENT_METHODS

    #endregion
}
