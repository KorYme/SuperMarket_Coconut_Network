using UnityEngine;

public class CashRegister : MonoBehaviour
{
    [SerializeField] private ItemSpawner.ItemType itemToValidateSale;
    private SphereCollider sphereCollider;
    [SerializeField] private uint cashRegisterId;

    #region PROPERTIES
    public uint CashRegisterId
    {
        get => cashRegisterId;
        set => cashRegisterId = value;
    }
    public ItemSpawner.ItemType ItemToValidateSale
    {
        get => itemToValidateSale;
        set => itemToValidateSale = value;
    }
    #endregion

    private void Start()
    {
        ItemsManager.Instance.CashRegisters.Add(this.CashRegisterId, this);
        sphereCollider = GetComponent<SphereCollider>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Player player = other.GetComponent<Player>();
            player.CurrentCashRegisterId = cashRegisterId;
            player.IsInCashResgisterRange = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Player player = other.GetComponent<Player>();
            if (player.CurrentCashRegisterId == cashRegisterId)
            {
                player.CurrentCashRegisterId = 0;
                player.IsInCashResgisterRange = false;
            }
        }
    }
}
