using ENet6;
using UnityEngine;
using UnityEngine.InputSystem;
using static NetworkConstants;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private ENetClient client;
    float networkTickTimer = 0;

    // Insert code for inputs here
    [SerializeField] InputAction moveInputAction;
    [SerializeField] InputAction interactInputAction;
    [SerializeField] InputAction attackInputAction;
    [SerializeField] InputAction dashInputAction;

    private void OnEnable()
    {
        moveInputAction.Enable();
        interactInputAction.Enable();
        attackInputAction.Enable();
        dashInputAction.Enable();
    }

    private void OnDisable()
    {
        moveInputAction.Disable();
        interactInputAction.Disable();
        attackInputAction.Disable();
        dashInputAction.Disable();
    }

    private void FixedUpdate()
    {
        Vector2 moveInput = moveInputAction.ReadValue<Vector2>();
        bool isInteracting = interactInputAction.triggered;
        bool isAttacking = attackInputAction.triggered;
        bool isDashing = dashInputAction.triggered;

        networkTickTimer += Time.fixedDeltaTime;
        if (networkTickTimer >= SERVER_UPDATE_RATE)
        {
            PlayerInputPacketData playerInputPacketData = new PlayerInputPacketData()
            {
                Inputs = moveInput,
                IsInteracting = isInteracting,
                IsAttacking = isAttacking,
                IsDashing = isDashing
            };

            client.SendPacket(playerInputPacketData);
        }
    }
}
