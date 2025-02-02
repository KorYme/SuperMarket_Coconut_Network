using ENet6;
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

    [Space, Header("Debug Inputs")]
    [SerializeField] InputAction unsyncAction;
    [SerializeField] InputAction addLagAction;
    [SerializeField] InputAction removeLagAction;
    [SerializeField] InputAction addJitterAction;
    [SerializeField] InputAction removeJitterAction;
    [SerializeField] InputAction addDropAction;
    [SerializeField] InputAction removeDropAction;
    
    private bool areInputsSent;
    private uint inputIndex;

    private void OnEnable()
    {
        moveInputAction.Enable();
        interactInputAction.Enable();
        attackInputAction.Enable();
        dashInputAction.Enable();
        
#if DEBUG_NETWORK_ISSUES
        unsyncAction.Enable();
        addLagAction.Enable();
        removeLagAction.Enable();
        addJitterAction.Enable();
        removeJitterAction.Enable();
        addDropAction.Enable();
        removeDropAction.Enable();
#endif 
    }

    private void OnDisable()
    {
        moveInputAction.Disable();
        interactInputAction.Disable();
        attackInputAction.Disable();
        dashInputAction.Disable();
        
#if DEBUG_NETWORK_ISSUES
        unsyncAction.Disable();
        addLagAction.Disable();
        removeLagAction.Disable();
        addJitterAction.Disable();
        removeJitterAction.Disable();
        addDropAction.Disable();
        removeDropAction.Disable();
#endif 
    }

    public void SetPlayerController(bool isEnabled)
    {
        if (isEnabled && !areInputsSent)
        {
            inputIndex = 0;
        }
        areInputsSent = isEnabled;
    }
    
    public void SendInputs()
    {
        if (!areInputsSent) return;
        PlayerInputPacketData playerInputPacket = new PlayerInputPacketData()
        {
            PlayerId = client.ClientID,
            Inputs = moveInputAction.ReadValue<Vector2>(),
            IsInteracting = interactInputAction.IsPressed(),
            IsAttacking = attackInputAction.IsPressed(),
            IsDashing = dashInputAction.IsPressed(),
            InputIndex = ++inputIndex,
        };
        client.SendPacket(playerInputPacket, PacketFlags.None);
        // PlayersManager.Instance.ApplyPredictionOnOwnPlayer(playerInputPacket);
    }

#if DEBUG_NETWORK_ISSUES

    public void Update()
    {
        if (unsyncAction.triggered)
            client.UpdateNetworkIssue(ENetClient.NetworkIssueType.Desync);
        if (addLagAction.triggered)
            client.UpdateNetworkIssue(ENetClient.NetworkIssueType.Lag);
        if (removeLagAction.triggered)
            client.UpdateNetworkIssue(ENetClient.NetworkIssueType.Lag, false);
        if (addJitterAction.triggered)
            client.UpdateNetworkIssue(ENetClient.NetworkIssueType.Jitter);
        if (removeJitterAction.triggered)
            client.UpdateNetworkIssue(ENetClient.NetworkIssueType.Jitter, false);
        if (addDropAction.triggered)
            client.UpdateNetworkIssue(ENetClient.NetworkIssueType.Drop);
        if (removeDropAction.triggered)
            client.UpdateNetworkIssue(ENetClient.NetworkIssueType.Drop, false);
    }
#endif
}
