using AYellowpaper.SerializedCollections;
using UnityEngine;


public class ItemsManager : BasicManager
{
    [SerializedDictionary("SpawnerType", "Prefab")] 
    public SerializedDictionary<ItemSpawner.ItemType, GameObject> itemsPrefabs;
    public static ItemsManager Instance { get; private set; }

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
    #endregion
}
