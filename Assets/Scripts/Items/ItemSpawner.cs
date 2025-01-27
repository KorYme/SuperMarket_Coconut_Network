using System;
using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    [SerializeField] ItemType spawnerType;
    private SphereCollider sphereCollider;

    void Start()
    {
        sphereCollider = GetComponent<SphereCollider>();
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
