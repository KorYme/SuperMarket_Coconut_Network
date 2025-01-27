using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private Rigidbody rigidBody;
    [SerializeField] private float speed = 1;
    
    public ItemSpawner.ItemType currentSpawnerType = 0;
    private Vector3 moveDir;
    //private GameObject item = null;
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
        rigidBody.linearVelocity += speed * deltaTime * moveDir;
    }

    public void UpdateState(PlayerStatePacketData playerStatePacketData)
    {
        transform.position = playerStatePacketData.Position;
        rigidBody.linearVelocity = playerStatePacketData.LinearVelocity;
    }


    public PlayerStatePacketData GetPlayerState(uint playerID)
    {
        return new PlayerStatePacketData()
        {
            PlayerId = playerID,
            Position = transform.position,
            LinearVelocity = rigidBody.linearVelocity,
        };
    }
}