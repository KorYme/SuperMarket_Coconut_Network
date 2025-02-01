using ENet6;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ControllerGymManager : TickingManager
{
    [SerializeField] private string sceneName;
    
    // Insert code for inputs here
    [SerializeField] InputAction moveInputAction;
    [SerializeField] InputAction interactInputAction;
    [SerializeField] InputAction attackInputAction;
    [SerializeField] InputAction dashInputAction;

    private void Awake()
    {
        SceneManager.LoadScene(sceneName, LoadSceneMode.Additive);
    }

    private void Start()
    {
        PlayersManager.Instance.AddNewPlayer(0, "Gym Manager");
    }

    protected override void OnEnable()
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

    protected override void PhysicsTick(float deltaTime)
    {
        PlayersManager.Instance.ApplyPhysicsToPlayers(deltaTime);
    }

    protected override void NetworkTick(float deltaTime)
    {
        PlayerInputPacketData playerInputPacketData = new PlayerInputPacketData()
        {
            PlayerId = 0,
            Inputs = moveInputAction.ReadValue<Vector2>(),
            IsInteracting = interactInputAction.IsPressed(),
            IsAttacking = attackInputAction.IsPressed(),
            IsDashing = dashInputAction.IsPressed(),
        };
        PlayersManager.Instance.UpdatePlayerInputs(playerInputPacketData);
    }

    protected override void OnPacketSend(SerializablePacketData data, PacketFlags packetFlags = PacketFlags.Reliable)
    {
    }
}
