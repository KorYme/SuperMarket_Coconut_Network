using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private Rigidbody rigidBody;
    [SerializeField] private float speed = 1;
    
    private ItemSpawner.ItemType currentSpawnerType = 0;
    public ItemSpawner.ItemType currentItemType;
    private Vector3 moveDir;
    private uint playerId;
    private uint currentCashRegisterId;
    private bool isInCashResgisterRange;
    public int score = 0;
    bool alreadyHasItem = false;

    #region PROPERTIES
    public int Score
    {
        get => score;
        set => score = value;
    }
    public uint CurrentCashRegisterId
    {
        get => currentCashRegisterId;
        set => currentCashRegisterId = value;
    }

    public bool IsInCashResgisterRange
    {
        get => isInCashResgisterRange;
        set => isInCashResgisterRange = value;
    }

    public ItemSpawner.ItemType CurrentSpawnerType
    {
        get => currentSpawnerType;
        set => currentSpawnerType = value;
    }

    public ItemSpawner.ItemType CurrentItemType
    {
        get => currentItemType;
        set => currentItemType = value;
    }

    public uint PlayerID
    {
        get => playerId;
        set => playerId = value;
    }

    public bool AlreadyHasItem
    {
        get => alreadyHasItem;
        set => alreadyHasItem = value;
    }
    #endregion

    public void ApplyAllPlayerInputs(PlayerInputPacketData packet)
    {
        moveDir = new Vector3(packet.Inputs.x, 0, packet.Inputs.y).normalized;

        if (packet.IsInteracting) // <--- Did not merge if statements to allow more interactions to be added
        {
            if (currentSpawnerType != ItemSpawner.ItemType.NONE && !alreadyHasItem)
            {
                ItemsManager.Instance.AddItemToPlayer(currentSpawnerType, playerId);
                alreadyHasItem = true;
            }
            else if (isInCashResgisterRange)
            {
                ItemsManager.Instance.TryDepositItem(currentCashRegisterId, playerId);
            }
        }
    }
    
    public void MovePlayer(float deltaTime)
    {
        rigidBody.linearVelocity = speed * deltaTime * moveDir;
        if (moveDir.x != 0 || moveDir.z != 0)
        {
            transform.rotation = Quaternion.LookRotation(new Vector3(moveDir.x, 0, moveDir.z));
        }
    }

    public void UpdateState(PlayerStatePacketData playerStatePacketData)
    {
        transform.position = playerStatePacketData.Position;
        transform.rotation = playerStatePacketData.Rotation;
        rigidBody.linearVelocity = playerStatePacketData.LinearVelocity;
    }


    public PlayerStatePacketData GetPlayerState()
    {
        return new PlayerStatePacketData()
        {
            PlayerId = playerId,
            Position = transform.position,
            Rotation = transform.rotation,
            LinearVelocity = rigidBody.linearVelocity,
        };
    }
}