using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private Rigidbody rigidBody;
    [SerializeField] private float speed = 1;
    
    public ItemSpawner.ItemType currentSpawnerType = 0;
    public ItemSpawner.ItemType currentItemType;
    private Vector3 moveDir;
    private uint playerID;
    bool alreadyHasItem = false;

    #region PROPERTIES

    public ItemSpawner.ItemType CurrentSpawnerType
    {
        get => currentSpawnerType;
        set => currentSpawnerType = value;
    }

    public uint PlayerID
    {
        get => playerID;
        set => playerID = value;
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

        if (packet.IsInteracting || packet.IsAttacking || packet.IsDashing) // <--- Did not merge if statements to allow more interactions to be added
        {
            if (currentSpawnerType != ItemSpawner.ItemType.NONE && !alreadyHasItem)
            {
                PlayersManager.Instance.AddItemToPlayer(currentSpawnerType, packet.PlayerId);
                alreadyHasItem = true;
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
            PlayerId = playerID,
            Position = transform.position,
            Rotation = transform.rotation,
            LinearVelocity = rigidBody.linearVelocity,
        };
    }
}