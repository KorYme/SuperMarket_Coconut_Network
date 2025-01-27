using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private ENetClient client;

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

    public void PhysicsTick(float deltaTime)
    {
        PlayerInputPacketData playerInputPacketData = new PlayerInputPacketData()
        {
            PlayerId = client.ClientID,
            Inputs = moveInputAction.ReadValue<Vector2>(),
            IsInteracting = interactInputAction.ReadValue<float>() > 0,
            IsAttacking = attackInputAction.ReadValue<float>() > 0,
            IsDashing = dashInputAction.ReadValue<float>() > 0
        };

        client.SendPacket(playerInputPacketData);
    }
}
