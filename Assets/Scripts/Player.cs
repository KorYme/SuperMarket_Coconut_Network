using UnityEngine;

public class Player : MonoBehaviour
{
    public readonly int RunningBoolHash = Animator.StringToHash("RunningBool");
    
    [Header("Rigidbody parameters")]
    [SerializeField] private Rigidbody rb;
    [SerializeField, Min(0f)] private float speed = 1;
    [SerializeField] private Animator animator;
    private GameObject item;
    private ItemSpawner.ItemType currentItemType;
    // [SerializeField, Min(0f)] private float maxSpeed = 5;
    // [Tooltip("How fast the player will lose speed, this value is multiplied with velocity each physics update.")]
    // [SerializeField, Range(0f, 1f)] private float dampingFactor = 0.9f;

    private Vector3 moveDir;

    #region PROPERTIES
    public uint PlayerID { get; set; }
    public int Score { get; set; }
    
    public ItemSpawner.ItemType CurrentSpawnerType { get; set; }
    public ItemSpawner.ItemType CurrentItemType 
    { 
        get => currentItemType;
        set
        {
            currentItemType = value;
            OnCurrentItemTypeChanged(value);
        }
    }

    public bool AlreadyHasItem => CurrentItemType != ItemSpawner.ItemType.NONE;
    public uint CurrentCashRegisterId { get; set; }
    public bool IsInCashResgisterRange => CurrentCashRegisterId != 0;
    #endregion

    public void ApplyAllPlayerInputs(PlayerInputPacketData packet)
    {
        moveDir = new Vector3(packet.Inputs.x, 0, packet.Inputs.y).normalized;

        if (packet.IsInteracting) // <--- Did not merge if statements to allow more interactions to be added
        {
            if (CurrentSpawnerType != ItemSpawner.ItemType.NONE && !AlreadyHasItem)
            {
                ItemsManager.Instance.AddItemToPlayer(CurrentSpawnerType, PlayerID);
            }
            else if (IsInCashResgisterRange && AlreadyHasItem)
            {
                ItemsManager.Instance.TryDepositItem(CurrentCashRegisterId, PlayerID);
            }
        }
    }

    public void MovePlayer(float deltaTime)
    {
        transform.position += speed * deltaTime * moveDir;
        rb.angularVelocity = Vector3.zero;
        rb.linearVelocity = Vector3.zero;
        if (moveDir != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(moveDir);
        }

        if (animator.GetBool(RunningBoolHash) != (moveDir != Vector3.zero))
        {
            animator.SetBool(RunningBoolHash, moveDir != Vector3.zero);
        }
    }

    public void UpdateState(PlayerStatePacketData playerStatePacketData)
    {

        transform.position = playerStatePacketData.Position;
        transform.rotation = playerStatePacketData.Rotation;
        moveDir = playerStatePacketData.MoveDir;
        rb.angularVelocity = Vector3.zero;
        rb.linearVelocity = Vector3.zero;

        if (animator.GetBool(RunningBoolHash) != (moveDir != Vector3.zero))
        {
            animator.SetBool(RunningBoolHash, moveDir != Vector3.zero);
        }
    }

    public PlayerStatePacketData GetPlayerState()
    {
        return new PlayerStatePacketData()
        {
            PlayerId = PlayerID,
            Position = transform.position,
            Rotation = transform.rotation,
            MoveDir = moveDir,
        };
    }

    private void OnCurrentItemTypeChanged(ItemSpawner.ItemType newItem)
    {
        if (item != null)
        {
            Destroy(item);
        }
        else if (newItem != ItemSpawner.ItemType.NONE)
        {
            Vector3 spawnOffset = new Vector3(0, 1, 0);
            item = Instantiate(ItemsManager.Instance.ItemsPrefabs[newItem], transform.position + spawnOffset, Quaternion.identity);
            item.tag = "Item";
            item.transform.SetParent(transform);
        }
    }
}