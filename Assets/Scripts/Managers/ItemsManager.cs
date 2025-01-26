using AYellowpaper.SerializedCollections;
using UnityEngine;


public class ItemsManager : MonoBehaviour
{
    [SerializedDictionary("SpawnerType", "Prefab")] public SerializedDictionary<ItemSpawner.ItemType, GameObject> itemsPrefabs;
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
    public void SpawnItem()
    {
        
    }
    #endregion
}
