using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

public class ItemsManager : BasicManager
{
    public static ItemsManager Instance { get; private set; }

    [SerializedDictionary("SpawnerType", "Prefab")]
    public SerializedDictionary<ItemSpawner.ItemType, GameObject> itemsPrefabs;

    public IReadOnlyDictionary<ItemSpawner.ItemType, GameObject> ItemsPrefabs => itemsPrefabs;

    [SerializeField] private List<CashRegister> cashRegistersInScene;
    private Dictionary<uint, CashRegister> cashRegisters = new Dictionary<uint, CashRegister>();
    
    private int cashRegistersWithOrders;
    private uint lastUpdatedCashRegisterId;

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
        for (int i = 0; i < cashRegistersInScene.Count; i++)
        {
            cashRegisters.Add((uint)(i + 1), cashRegistersInScene[i]);
            cashRegistersInScene[i].CashRegisterId = (uint)(i + 1);
        }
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

    public void AddOnAddItemToPlayer(AddItemToPlayerPacketData packet)
    {
        if (PlayersManager.Instance.Players.TryGetValue(packet.PlayerId, out Player player))
        {
            player.CurrentItemType = packet.ItemId;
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
                if (cashRegisters.TryGetValue(packet.CashRegisterRemovedFromId, out CashRegister cash))
                {
                    cash.ItemToValidateSale = ItemSpawner.ItemType.NONE;
                }
            }

            player.CurrentItemType = ItemSpawner.ItemType.NONE;
        }
    }

    public void AddItemToCashRegister(AddItemToCashRegisterPacketData packet)
    {
        UpdateCashRegister(packet.CashRegisterId, packet.ItemId);
    }
    #endregion

    #region SERVER_METHODS
    public void TryDepositItem(uint cashRegisterId, uint playerId)
    {
        if (cashRegisters.TryGetValue(cashRegisterId, out CashRegister cashRegister))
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

                ItemDepositPacketData packet = new ItemDepositPacketData()
                {
                    PlayerId = playerId,
                    IsItemCorrect = player.CurrentItemType == cashRegister.ItemToValidateSale,
                    CashRegisterRemovedFromId = cashRegisterId,
                };
                SendPacket(packet);

                if (player.CurrentItemType == cashRegister.ItemToValidateSale)
                {
                    player.Score++;

                    cashRegister.ItemToValidateSale = ItemSpawner.ItemType.NONE;
                    cashRegistersWithOrders--;

                    AddCashRegisterItemDependingOnPlayersNumber();
                }
                else
                {
                    player.Score--;
                }


                player.CurrentItemType = ItemSpawner.ItemType.NONE;
            }
        }
    }
    public void AddCashRegisterItemDependingOnPlayersNumber()
    {
        int playersCount = PlayersManager.Instance.Players.Count;
        int neededOrders;

        neededOrders = playersCount / 2;
        neededOrders = Mathf.Clamp(neededOrders, 0, 4);

        while (cashRegistersWithOrders < neededOrders)
        {
            uint newId;
            ItemSpawner.ItemType newItem;
            (newId, newItem) = GetRandomCashRegisterAndItem();

            AddItemToCashRegisterPacketData addItemToCashRegisterPacketData = new AddItemToCashRegisterPacketData()
            {
                CashRegisterId = newId,
                ItemId = newItem
            };
            
            UpdateCashRegister(addItemToCashRegisterPacketData.CashRegisterId, addItemToCashRegisterPacketData.ItemId);
            SendPacket(addItemToCashRegisterPacketData);
            cashRegistersWithOrders++;
        }
    }

    public (uint, ItemSpawner.ItemType) GetRandomCashRegisterAndItem()
    {
        uint cashRegisterId = (uint)Random.Range(1, cashRegisters.Count + 1);
        if (cashRegisters.TryGetValue(cashRegisterId, out CashRegister cash)) 
        {
            if (cash.ItemToValidateSale != ItemSpawner.ItemType.NONE || cash.CashRegisterId == lastUpdatedCashRegisterId)
            {
                return GetRandomCashRegisterAndItem();
            }
        }
        ItemSpawner.ItemType newItem = (ItemSpawner.ItemType)Random.Range(1, 16);
        lastUpdatedCashRegisterId = cashRegisterId;
        return (cashRegisterId, newItem);
    }

    public void AddItemToPlayer(ItemSpawner.ItemType type, uint playerId)
    {
        if (PlayersManager.Instance.Players.TryGetValue(playerId, out Player player))
        {
            player.CurrentItemType = type;
        }

        AddItemToPlayerPacketData packet = new AddItemToPlayerPacketData()
        {
            PlayerId = playerId,
            ItemId = type
        };
        SendPacket(packet);
    }

    #endregion

    #region SERVER_AND_CLIENT_METHODS
    private void UpdateCashRegister(uint cashRegisterId, ItemSpawner.ItemType newItem)
    {
        if (cashRegisters.TryGetValue(cashRegisterId, out CashRegister cashRegister))
        {
            cashRegister.ItemToValidateSale = newItem;
        }
    }
    #endregion
}
