using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 1;
    
    private Vector3 moveDir;
    private Rigidbody rigidBody;

    public void UpdateMoveDir(Vector3 movementDirection)
    {
        moveDir = movementDirection;
    }
    
    public void MovePlayer(float deltaTime)
    {
        transform.position += speed * deltaTime * moveDir;
    }
}