using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private Rigidbody rigidBody;
    [SerializeField] private float speed = 1;
    
    private ItemSpawner.ItemType currentSpawnerType = 0;
    private Vector3 moveDir;
    //private GameObject item = null;
    private uint playerID;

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

    public void UpdateMoveDir(PlayerInputPacketData packet)
    {
        moveDir = new Vector3(packet.Inputs.x, 0, packet.Inputs.y).normalized;

        if (packet.IsInteracting)
        {
            //if (currentSpawnerType)
            //{

            //}
            PlayersManager.Instance.AddItemToPlayer(currentSpawnerType, packet.PlayerId);
        }
    }
    public void ApplyPlayerBooleanInputs(bool isInteracting, bool isAttacking, bool isDashing)
    {
        if (isInteracting)
        {
            
            PlayersManager.Instance.AddItemToPlayer(currentSpawnerType);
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