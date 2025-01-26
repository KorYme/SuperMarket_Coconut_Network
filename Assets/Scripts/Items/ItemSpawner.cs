using System;
using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    [SerializeField] ItemType spawnerType;
    private SphereCollider sphereCollider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sphereCollider = GetComponent<SphereCollider>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Player player = other.GetComponent<Player>();
            player.CurrentSpawnerType = spawnerType;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Player player = other.GetComponent<Player>();
            if (player.CurrentSpawnerType == spawnerType)
            {
                player.CurrentSpawnerType = ItemType.NONE;

            }
        }
    }

    [Serializable]
    public enum ItemType
    {
        NONE,
        COCONUT,
        CAKE,
        CANDY,
        CEREAL,
        PIZZA,
        DONUT,
        LEEK,
        TURKEY
    }
}
