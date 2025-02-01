using UnityEngine;

public class CashRegister : MonoBehaviour
{
    [SerializeField] private ItemSpawner.ItemType itemToValidateSale;
    [SerializeField] private Transform itemSpawnPoint;
    private GameObject item;

    #region PROPERTIES
    public uint CashRegisterId { get; set; }
    public ItemSpawner.ItemType ItemToValidateSale
    {
        get => itemToValidateSale;
        set
        {
            itemToValidateSale = value;
            OnItemToValidateChanged(itemToValidateSale);
        }
    }
    #endregion

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Player player = other.GetComponent<Player>();
            player.CurrentCashRegisterId = CashRegisterId;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Player player = other.GetComponent<Player>();
            if (player.CurrentCashRegisterId == CashRegisterId)
            {
                player.CurrentCashRegisterId = 0;
            }
        }
    }

    private void OnItemToValidateChanged(ItemSpawner.ItemType newItem)
    {
        if (newItem == ItemSpawner.ItemType.NONE)
        {
            //Delete item
            Destroy(item);
        }
        else
        {
            //Spawn item
            item = Instantiate(ItemsManager.Instance.ItemsPrefabs[newItem], itemSpawnPoint);
        }
    }
}
