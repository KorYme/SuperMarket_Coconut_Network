using AYellowpaper.SerializedCollections;
using UnityEngine;


public class ItemsManager : MonoBehaviour
{
    [SerializedDictionary("SpawnerType", "Prefab")] 
    public SerializedDictionary<ItemSpawner.ItemType, GameObject> itemsPrefabs;
    public static ItemsManager Instance { get; private set; }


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

    #region CLIENT_METHODS
    public void SpawnItem(Player player)
    {
        Vector3 spawnOffset = new Vector3(0, 5, 0);
        GameObject prefab = Instantiate(itemsPrefabs[player.CurrentSpawnerType], 
                                player.transform.position + spawnOffset, 
                                    Quaternion.identity);
        //set player as parent of the item
        prefab.transform.SetParent(player.transform);
    }
    #endregion
}
