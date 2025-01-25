using UnityEngine;
using UnityEngine.InputSystem;
using static NetworkConstants;
using static CoconUtils;
using ENet6;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] InputAction movementAction;
    Vector2 moveInput;
    float timer = 0f;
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
        transform.position += new Vector3(moveInput.x, 0, moveInput.y) * 5 * Time.deltaTime;

        timer += Time.fixedDeltaTime;
        if (timer >= SERVER_UPDATE_RATE)
        {
            PlayerPositionPacketData playerPositionPacketData = new() 
            {
                X = transform.position.x,
                Y = transform.position.y,
                Z = transform.position.z
            };
            Packet packet = BuildPacket(playerPositionPacketData);
            if (enetClient != null && enetClient.serverPeer.HasValue && enetClient.serverPeer.Value.IsSet)
            {
                enetClient.serverPeer.Value.Send(0, ref packet);
                Debug.Log("Packet sent to server.");
            }
        }
    }

    private void Awake()
    {
        enetClient = GameObject.FindFirstObjectByType<ENetClient>();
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