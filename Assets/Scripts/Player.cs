using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private Rigidbody rigidBody;
    [SerializeField] private float speed = 1;
    
    private ItemSpawner.ItemType currentSpawnerType = 0;
    private Vector3 moveDir;
    private GameObject item = null;

    #region PROPERTIES
    public GameObject Item
    {
        get => item;
        set => item = value;
    }

    public ItemSpawner.ItemType CurrentSpawnerType
    {
        get => currentSpawnerType;
        set => currentSpawnerType = value;
    }
    #endregion

    public void UpdateMoveDir(Vector2 inputsDirection)
    {
        moveDir = new Vector3(inputsDirection.x, 0, inputsDirection.y).normalized;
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

    public void ApplyPlayerBooleanInputs(bool isInteracting, bool isAttacking, bool isDashing)
    {
        if (isInteracting && currentSpawnerType != 0)
        {
            PlayersManager.Instance.AddItemToPlayer();
        }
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