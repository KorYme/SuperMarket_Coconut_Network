using UnityEngine;
using UnityEngine.InputSystem;
using static NetworkConstants;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] InputAction movementAction;
    
    Vector2 moveInput;
    float timer;
    ENetClient enetClient;

    private void OnEnable()
    {
        movementAction.Enable();
    }

    private void OnDisable()
    {
        movementAction.Disable();
    }

    private void FixedUpdate()
    {
        moveInput = movementAction.ReadValue<Vector2>();
        transform.position += new Vector3(moveInput.x, 0, moveInput.y) * (5 * Time.deltaTime);

        timer += Time.fixedDeltaTime;
        if (timer >= SERVER_UPDATE_RATE)
        {
            PlayerPositionPacketData playerPositionPacketData = new() 
            {
                Position = transform.position
            };
            enetClient.SendPacket(playerPositionPacketData);
        }
    }

    private void Update()
    {
        //float timerThreshold = 0.5f;
        //timerThreshold += Time.deltaTime;

        //if (timerThreshold >= 0.5f)
        //{
        //    // Do something
        //}
    }

    private void SendToServer(float deltaTime)
    {
        
    }
}