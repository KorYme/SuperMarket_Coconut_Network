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
    public enum ItemType : Byte
    {
        NONE = 0x00,
        COCONUT = 0x01,
        CAKE = 0x02,
        CANDY = 0x03,
        CEREAL = 0x04,
        PIZZA = 0x05,
        DONUT = 0x06,
        LEEK = 0x07,
        TURKEY = 0x08
    }
}
